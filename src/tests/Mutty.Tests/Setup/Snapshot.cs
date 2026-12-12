// Copyright (c) 2020-2024 Atypical Consulting SRL. All rights reserved.
// Atypical Consulting SRL licenses this file to you under the Apache 2.0 license.
// See the LICENSE file in the project root for full license information.

using System.Reflection;
using NUnit.Framework;
using Shouldly;

namespace Mutty.Tests.Setup;

/// <summary>
/// Minimal snapshot assertion: compares a string to <c>SnapshotTests.{name}.verified.txt</c> next to
/// the test sources. On mismatch (or missing baseline) the actual output is written to
/// <c>SnapshotTests.{name}.received.txt</c>; review it and rename it to <c>.verified.txt</c> to approve.
/// </summary>
internal static class Snapshot
{
    // Baked in by the csproj; not [CallerFilePath], which CI's PathMap rewrites to "/_/".
    private static readonly string Directory = typeof(Snapshot).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .Single(static a => a.Key == "SnapshotDirectory").Value!;

    public static void Match(string actual, string name)
    {
        string verifiedPath = Path.Combine(Directory, $"SnapshotTests.{name}.verified.txt");
        string receivedPath = Path.Combine(Directory, $"SnapshotTests.{name}.received.txt");
        actual = Normalize(actual);

        if (File.Exists(verifiedPath) && Normalize(File.ReadAllText(verifiedPath)) == actual)
        {
            File.Delete(receivedPath);
            return;
        }

        File.WriteAllText(receivedPath, actual + "\n");
        if (!File.Exists(verifiedPath))
        {
            Assert.Fail($"No snapshot baseline. Review {receivedPath} and rename it to .verified.txt.");
        }

        actual.ShouldBe(Normalize(File.ReadAllText(verifiedPath)), $"Snapshot mismatch, see {receivedPath}");
    }

    private static string Normalize(string text) => text.Replace("\r\n", "\n").TrimEnd();
}
