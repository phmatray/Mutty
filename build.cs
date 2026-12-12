#:package Isotope.DotNet@0.3.1
// Mutty's build (ADR 0039): CI and the release run `dotnet run build.cs -- <targets>`,
// e.g. `dotnet run build.cs -- test validate`.
using System.Xml.Linq;
using Isotope;

return await new RepoBuild(args).Run();

internal partial class RepoBuild(string[] args) : IsotopeBuild(args)
{
    private const string Solution = "Mutty.sln";
    private const string Library = "src/library/Mutty/Mutty.csproj";
    private const string PackageOutput = "artifacts/pkg";

    private string Configuration => Option("Release");   // --configuration

    [Target]
    private Cmd Restore() => DotNet.Restore(Solution);

    [Target, After(nameof(Restore))]
    private Cmd Compile() => DotNet.Build(Solution, Configuration, noRestore: true);

    [Target, After(nameof(Compile))]
    private Cmd Test() => DotNet.Test(Solution, Configuration, noBuild: true);

    [Target, After(nameof(Compile))]
    private Cmd Pack() => DotNet.Pack(Library, Configuration, noBuild: true, output: PackageOutput);

    // Meziantou's validator (dotnet-tools.json): deterministic paths, Source Link reachable, metadata.
    // The package name comes from <Version>, which release-please rewrites, so no glob is needed.
    [Target, After(nameof(Pack))]
    private Cmd[] Validate() =>
    [
        new("dotnet", "tool", "restore"),
        new("dotnet", "tool", "run", "meziantou.validate-nuget-package", Path.Combine(PackageOutput, $"Mutty.{Version()}.nupkg")),
    ];

    private static string Version() =>
        XDocument.Load(Library).Descendants("Version").Single().Value;
}
