using System;
using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Configs;
using System.IO;

// ========================================
// Task 19 - Shipment text benchmark
// ========================================

// Verify that all three methods return identical text.
for (int size = 10; size <= 1000; size *= 10)
{
    ShipmentListBenchmarks verification =
        new ShipmentListBenchmarks
        {
            Lines = size
        };

    string expected = verification.StringConcat();

    if (expected != verification.Builder()
        || expected != verification.BuilderWithCapacity())
    {
        Console.WriteLine(
            "Benchmark methods returned different results.");

        return;
    }
}

// Avoid the .NET SDK intermediate-output conflict in BenchmarkDotNet.
Environment.SetEnvironmentVariable(
    "UseArtifactsIntermediateOutput",
    "false");

// Store generated benchmark files outside the repository.
string artifactsPath = Path.Combine(
    Path.GetTempPath(),
    "ShipmentBenchmarks");

var config = ManualConfig
    .Create(DefaultConfig.Instance)
    .WithArtifactsPath(artifactsPath);

BenchmarkRunner.Run<ShipmentListBenchmarks>(config);


[MemoryDiagnoser]
[KeepBenchmarkFiles]

public class ShipmentListBenchmarks
{
    private static readonly string Line =
        "SH-1001 | Ahmed Mostafa | Berlin to Cairo | Delivered Late"
        + Environment.NewLine;

    [Params(10, 100, 1000)]
    public int Lines { get; set; }


    // Method A - Normal string concatenation
    [Benchmark(Baseline = true)]
    public string StringConcat()
    {
        string result = string.Empty;

        for (int i = 0; i < Lines; i++)
        {
            result += Line;
        }

        return result;
    }


    // Method B - Standard StringBuilder
    [Benchmark]
    public string Builder()
    {
        StringBuilder builder = new StringBuilder();

        for (int i = 0; i < Lines; i++)
        {
            builder.Append(Line);
        }

        return builder.ToString();
    }


    // Method C - StringBuilder with initial capacity
    [Benchmark]
    public string BuilderWithCapacity()
    {
        int requiredCapacity = Line.Length * Lines;

        StringBuilder builder =
            new StringBuilder(requiredCapacity);

        for (int i = 0; i < Lines; i++)
        {
            builder.Append(Line);
        }

        return builder.ToString();
    }
}