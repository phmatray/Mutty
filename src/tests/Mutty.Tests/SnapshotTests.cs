// Copyright (c) 2020-2024 Atypical Consulting SRL. All rights reserved.
// Atypical Consulting SRL licenses this file to you under the Apache 2.0 license.
// See the LICENSE file in the project root for full license information.

using Mutty.Tests.Setup;
using NUnit.Framework;
using Shouldly;

namespace Mutty.Tests;

/// <summary>
/// Snapshot tests for generated code output compared to approved .verified.txt baselines.
/// These tests capture the actual generated .g.cs output and compare against approved baselines.
/// This provides regression protection against unintended code generation changes.
/// </summary>
[TestFixture]
public class SnapshotTests : GeneratorTests
{
    /// <summary>
    /// Helper to extract mutable class code from generated output.
    /// </summary>
    private static string GetMutableCode(string[] generated, string recordName)
    {
        var mutableClassName = $"class Mutable{recordName}";
        var match = generated.FirstOrDefault(x => x.Contains(mutableClassName));

        if (match == null)
        {
            // Provide detailed diagnostics if the expected class wasn't generated
            System.Text.StringBuilder sb = new();
            sb.AppendLine($"ERROR: Could not find '{mutableClassName}' in generated output.");
            sb.AppendLine($"Generated {generated.Length} file(s):");
            for (int i = 0; i < generated.Length; i++)
            {
                var preview = generated[i].Length > 100
                    ? generated[i].Substring(0, 100) + "..."
                    : generated[i];
                sb.AppendLine($"  File {i}: {preview.Replace("\n", " ")}");
            }

            return sb.ToString();
        }

        return match;
    }

    /// <summary>
    /// Test: Basic record with primitive types
    /// Verifies code generation for a simple record with string and int properties.
    /// </summary>
    [Test]
    public void GeneratesCorrectCodeForBasicRecord()
    {
        string source = CreateInput("""
            public record Person(string Name, int Age);
            """);

        string[] generated = GetGeneratedOutput(source);

        Snapshot.Match(GetMutableCode(generated, "Person"), "BasicRecord");
    }

    /// <summary>
    /// Test: Record with ImmutableList collection
    /// Verifies proper handling of ImmutableList properties.
    /// </summary>
    [Test]
    public void GeneratesCorrectCodeForRecordWithImmutableList()
    {
        string source = CreateInput("""
            public record Team(string Name, ImmutableList<string> Members);
            """);

        string[] generated = GetGeneratedOutput(source);

        Snapshot.Match(GetMutableCode(generated, "Team"), "RecordWithImmutableList");
    }

    /// <summary>
    /// Test: Record with ImmutableDictionary collection
    /// Verifies proper handling of ImmutableDictionary properties.
    /// </summary>
    [Test]
    public void GeneratesCorrectCodeForRecordWithImmutableDictionary()
    {
        string source = CreateInput("""
            public record Configuration(string Name, ImmutableDictionary<string, string> Settings);
            """);

        string[] generated = GetGeneratedOutput(source);

        Snapshot.Match(GetMutableCode(generated, "Configuration"), "RecordWithImmutableDictionary");
    }

    /// <summary>
    /// Test: Record with multiple collection types
    /// Verifies handling of records with both ImmutableList and ImmutableDictionary.
    /// </summary>
    [Test]
    public void GeneratesCorrectCodeForRecordWithMultipleCollections()
    {
        string source = CreateInput("""
            public record DataSet(
                string Name,
                ImmutableList<int> Numbers,
                ImmutableDictionary<string, double> Metrics);
            """);

        string[] generated = GetGeneratedOutput(source);

        Snapshot.Match(GetMutableCode(generated, "DataSet"), "RecordWithMultipleCollections");
    }

    /// <summary>
    /// Test: Nested record (record containing another mutable record property)
    /// Verifies proper handling of nested mutable records.
    /// </summary>
    [Test]
    public void GeneratesCorrectCodeForNestedRecord()
    {
        // Each record needs its own [MutableGeneration] attribute
        string source = """
            using System.Collections.Immutable;
            using Mutty;
            using Mutty.Tests.Setup;

            namespace Mutty.Tests;

            [MutableGeneration]
            public record Address(string Street, string City);

            [MutableGeneration]
            public record Person(string Name, Address HomeAddress);
            """;

        string[] generated = GetGeneratedOutput(source);

        // Should generate mutable classes for both Address and Person
        // (may also generate other files like extensions and attribute)
        generated.Length.ShouldBeGreaterThanOrEqualTo(2);

        Snapshot.Match(GetMutableCode(generated, "Address"), "NestedRecord.Address");
        Snapshot.Match(GetMutableCode(generated, "Person"), "NestedRecord.Person");
    }

    /// <summary>
    /// Test: Generic records are unsupported.
    /// The generator must skip generic records (the analyzer reports MUTTY002) rather than emit a
    /// malformed wrapper. No Mutable wrapper class should be generated for them.
    /// </summary>
    [Test]
    public void GenericRecord_IsSkipped_NoWrapperGenerated()
    {
        string[] container = GetGeneratedOutput(CreateInput("public record Container<T>(T Value, string Label);"));
        container.ShouldNotContain(static x => x.Contains("class MutableContainer"));

        string[] repository = GetGeneratedOutput(
            CreateInput("public record Repository<T>(T Entity, int Id) where T : class;"));
        repository.ShouldNotContain(static x => x.Contains("class MutableRepository"));
    }

    /// <summary>
    /// Test: Record with nullable reference types
    /// Verifies proper handling of nullable annotations (string? vs string).
    /// </summary>
    [Test]
    public void GeneratesCorrectCodeForNullableReferenceTypes()
    {
        string source = CreateInput("""
            #nullable enable
            public record User(string Name, string? MiddleName, string? Email);
            """);

        string[] generated = GetGeneratedOutput(source);

        Snapshot.Match(GetMutableCode(generated, "User"), "NullableReferenceTypes");
    }

    /// <summary>
    /// Test: Record with nullable value types
    /// Verifies proper handling of nullable value types (int? vs int).
    /// </summary>
    [Test]
    public void GeneratesCorrectCodeForNullableValueTypes()
    {
        string source = CreateInput("""
            public record Stats(int Score, int? OptionalScore, double? Rating);
            """);

        string[] generated = GetGeneratedOutput(source);

        Snapshot.Match(GetMutableCode(generated, "Stats"), "NullableValueTypes");
    }

    /// <summary>
    /// Test: Complex nested generic with collections
    /// Verifies handling of complex type combinations.
    /// </summary>
    [Test]
    public void GeneratesCorrectCodeForComplexNestedGeneric()
    {
        string source = CreateInput("""
            public record ComplexData(
                string Name,
                ImmutableList<ImmutableDictionary<string, int>> NestedData);
            """);

        string[] generated = GetGeneratedOutput(source);

        Snapshot.Match(GetMutableCode(generated, "ComplexData"), "ComplexNestedGeneric");
    }

    /// <summary>
    /// Test: Record with all primitive types
    /// Verifies generation for records covering all built-in types.
    /// </summary>
    [Test]
    public void GeneratesCorrectCodeForAllPrimitiveTypes()
    {
        string source = CreateInput("""
            public record AllTypes(
                bool BoolValue,
                byte ByteValue,
                sbyte SByteValue,
                char CharValue,
                short ShortValue,
                ushort UShortValue,
                int IntValue,
                uint UIntValue,
                long LongValue,
                ulong ULongValue,
                float FloatValue,
                double DoubleValue,
                decimal DecimalValue,
                string StringValue);
            """);

        string[] generated = GetGeneratedOutput(source);

        Snapshot.Match(GetMutableCode(generated, "AllTypes"), "AllPrimitiveTypes");
    }

    /// <summary>
    /// Test: Record with mixed collection types and basic types
    /// Regression test for Issue #86 - ImmutableList with BasicType CS1929 error
    /// </summary>
    [Test]
    public void GeneratesCorrectCodeForMixedCollectionsWithBasicTypes()
    {
        string source = CreateInput("""
            public record MixedData(
                ImmutableList<int> Numbers,
                ImmutableList<string> Names,
                ImmutableDictionary<string, int> Mapping);
            """);

        string[] generated = GetGeneratedOutput(source);

        Snapshot.Match(GetMutableCode(generated, "MixedData"), "MixedCollectionsWithBasicTypes");
    }
}
