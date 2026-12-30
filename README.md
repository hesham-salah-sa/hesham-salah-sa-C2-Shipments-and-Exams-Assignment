# hesham-salah-sa-C2-Shipments-and-Exams-Assignment
Assignment repo for assignment/1-21 ([C2] Shipments and Exams Assignment)



# Business Systems

**Simulation Academy - .NET Diploma, Cycle 1**

## Overview

This assignment contains two console applications and one BenchmarkDotNet performance project. The applications implement the shipment-management and exam-management requirements, while the benchmark project compares three approaches to building shipment text.

## Projects

### ShipmentManagement

Implements tasks 01-09:

- Shipment reference validation.
- Customer name normalization.
- Route and category validation.
- Local registration time validation.
- Shipment dispatch calculation.
- Delivery deadline calculation.
- Shipment status and actual trip duration.
- Formatted shipment reports.
- End-of-day shipment statistics.

### ExamManagement

Implements tasks 10-18:

- Exam configuration and UTC scheduling.
- Answer key validation.
- Candidate registration.
- Local exam time display.
- Login validation.
- Submission validation.
- Answer marking and grading.
- Formatted exam results.
- Certificate generation.
- End-of-day candidate statistics.

### ShipmentBenchmarks

Implements task 19 using BenchmarkDotNet.

The project compares three approaches to building shipment text:

1. Normal string concatenation (`StringConcat`).
2. `StringBuilder` with its default capacity (`Builder`).
3. `StringBuilder` with a preallocated capacity (`BuilderWithCapacity`).

Each method is benchmarked with 10, 100, and 1,000 lines. Before running the benchmarks, the program verifies that all three methods produce identical output for each input size. `MemoryDiagnoser` records managed memory allocations and garbage-collection activity.

The benchmark configuration stores generated files in a `ShipmentBenchmarks` directory under the system temporary directory. It also disables the SDK's artifacts-based intermediate-output layout for the generated BenchmarkDotNet project to avoid an intermediate-output path conflict on the development machine.

## Requirements

- .NET 10 SDK.
- Git.
- NuGet access to restore the project dependencies.

BenchmarkDotNet is referenced by the `ShipmentBenchmarks` project and is restored automatically by `dotnet restore` or `dotnet build`.

## Build

From the repository root:

```bash
dotnet build
```

## Run Shipment Management

```bash
dotnet run --project ShipmentManagement
```

## Run Exam Management

```bash
dotnet run --project ExamManagement
```

## Run Benchmarks

Run the benchmark project in Release mode:

```bash
dotnet run --project ShipmentBenchmarks -c Release
```

BenchmarkDotNet performs multiple warmup and measurement iterations. Execution can take several minutes. The generated CSV, HTML, and Markdown reports are written to the system temporary directory under `ShipmentBenchmarks`.


## Benchmark Environment

The following environment was reported by BenchmarkDotNet during the recorded run:

| Item | Value |
|---|---|
| Operating system | Windows 11 (10.0.22631.6199, 23H2) |
| Processor | Intel Core i5-3320M @ 2.60 GHz |
| .NET SDK | 10.0.405 |
| .NET runtime | .NET 10.0.16, X64 RyuJIT |
| BenchmarkDotNet | 0.15.8 |
| Build configuration | Release |
| Diagnoser | MemoryDiagnoser |

## BenchmarkDotNet Results

The following is the complete summary table from the successful run. Times and allocation values are measurements from the machine described above; they may differ on other hardware or under different system conditions.

| Method | Lines | Mean | Error | StdDev | Median | Ratio | RatioSD | Gen0 | Gen1 | Gen2 | Allocated | Alloc Ratio |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| StringConcat | 10 | 1,593.2 ns | 80.60 ns | 237.66 ns | 1,670.9 ns | 1.03 | 0.23 | 4.2686 | 0 | 0 | 6.54 KB | 1.00 |
| Builder | 10 | 1,033.6 ns | 59.50 ns | 175.45 ns | 1,147.8 ns | 0.67 | 0.16 | 2.2793 | 0 | 0 | 3.49 KB | 0.53 |
| BuilderWithCapacity | 10 | 632.8 ns | 30.10 ns | 88.74 ns | 690.3 ns | 0.41 | 0.09 | 1.5907 | 0 | 0 | 2.44 KB | 0.37 |
| StringConcat | 100 | 150,756.5 ns | 8,343.33 ns | 24,600.51 ns | 162,581.3 ns | 1.03 | 0.27 | 387.6953 | 0 | 0 | 594 KB | 1.00 |
| Builder | 100 | 7,018.5 ns | 361.33 ns | 1,065.38 ns | 7,500.4 ns | 0.05 | 0.01 | 17.8528 | 0 | 0 | 27.38 KB | 0.05 |
| BuilderWithCapacity | 100 | 5,652.4 ns | 333.83 ns | 984.30 ns | 6,277.0 ns | 0.04 | 0.01 | 15.2664 | 0 | 0 | 23.53 KB | 0.04 |
| StringConcat | 1,000 | 18,517,415.6 ns | 664,141.05 ns | 1,958,235.01 ns | 19,428,810.9 ns | 1.01 | 0.16 | 27,343.7500 | 9,343.7500 | 9,343.7500 | 58,678.71 KB | 1.000 |
| Builder | 1,000 | 188,338.8 ns | 5,840.02 ns | 17,219.42 ns | 197,736.8 ns | 0.01 | 0.00 | 73.9746 | 36.8652 | 36.8652 | 242.10 KB | 0.004 |
| BuilderWithCapacity | 1,000 | 195,709.7 ns | 5,703.28 ns | 16,816.24 ns | 200,949.0 ns | 0.01 | 0.00 | 73.9746 | 73.9746 | 73.9746 | 234.49 KB | 0.004 |

`Gen0`, `Gen1`, and `Gen2` are garbage collections per 1,000 operations. A dash indicates that no collections were recorded for that generation in the corresponding result.

## Ranking Tables

The rankings below are ordered by mean execution time, from fastest to slowest. The memory and GC columns are included to make the trade-offs visible.

### 10 lines

| Rank | Method | Mean | Allocated | Gen0 | Gen1 | Gen2 |
|---:|---|---:|---:|---:|---:|---:|
| 1 | BuilderWithCapacity | 632.8 ns | 2.44 KB | 1.5907 | 0 | 0 |
| 2 | Builder | 1,033.6 ns | 3.49 KB | 2.2793 | 0 | 0 |
| 3 | StringConcat | 1,593.2 ns | 6.54 KB | 4.2686 | 0 | 0 |

### 100 lines

| Rank | Method | Mean | Allocated | Gen0 | Gen1 | Gen2 |
|---:|---|---:|---:|---:|---:|---:|
| 1 | BuilderWithCapacity | 5,652.4 ns | 23.53 KB | 15.2664 | 0 | 0 |
| 2 | Builder | 7,018.5 ns | 27.38 KB | 17.8528 | 0 | 0 |
| 3 | StringConcat | 150,756.5 ns | 594 KB | 387.6953 | 0 | 0 |

### 1,000 lines

| Rank | Method | Mean | Allocated | Gen0 | Gen1 | Gen2 |
|---:|---|---:|---:|---:|---:|---:|
| 1 | Builder | 188,338.8 ns | 242.10 KB | 73.9746 | 36.8652 | 36.8652 |
| 2 | BuilderWithCapacity | 195,709.7 ns | 234.49 KB | 73.9746 | 73.9746 | 73.9746 |
| 3 | StringConcat | 18,517,415.6 ns | 58,678.71 KB | 27,343.7500 | 9,343.7500 | 9,343.7500 |

### Winners

"Least GC" is based on the lowest combined Gen0, Gen1, and Gen2 collection counts per 1,000 operations.

| Lines | Fastest | Least memory | Least GC |
|---:|---|---|---|
| 10 | BuilderWithCapacity | BuilderWithCapacity | BuilderWithCapacity |
| 100 | BuilderWithCapacity | BuilderWithCapacity | BuilderWithCapacity |
| 1,000 | Builder | BuilderWithCapacity | Builder |

## Benchmark Questions

### 1. With 1,000 lines, which way is the fastest, and how many times faster than A?

`Builder` is the fastest method in the 1,000-line benchmark, with a mean execution time of **188,338.8 ns** (approximately **188.34 µs**). `StringConcat` takes **18,517,415.6 ns** (approximately **18.52 ms**).

Speedup = StringConcat mean / Builder mean.

18,517,415.6 / 188,338.8 = approximately **98.32**.

Therefore, `Builder` was approximately **98.32 times faster** than `StringConcat` in this run.

### 2. Which way uses the most memory and gives the GC the most work? Why?

`StringConcat` allocated the most memory at 1,000 lines: **58,678.71 KB**. It also recorded the highest GC activity:

- Gen0: 27,343.7500 collections per 1,000 operations.
- Gen1: 9,343.7500 collections per 1,000 operations.
- Gen2: 9,343.7500 collections per 1,000 operations.

Strings are immutable. Repeated concatenation creates new string instances and copies the previously accumulated content into them. As the result grows, this produces substantial temporary allocations and additional garbage-collection work.

### 3. What is the difference between B and C? Why?

`Builder` uses the default `StringBuilder` capacity. `BuilderWithCapacity` calculates the expected final text length (`Line.Length * Lines`) and supplies that value as the initial capacity.

For 1,000 lines:

- `Builder` mean: **188,338.8 ns**; allocated: **242.10 KB**.
- `BuilderWithCapacity` mean: **195,709.7 ns**; allocated: **234.49 KB**.

In this run, preallocating capacity reduced allocation by **7.61 KB** (approximately **3.14%**) but was approximately **3.91% slower**. Preallocation can avoid internal buffer expansions and reduce allocation, but it does not guarantee a faster measured execution time in every run. Benchmark results can vary with runtime and system conditions.

### 4. Which way will you use in task 09?

I would use the standard `StringBuilder` in Task 09 because the number of shipments and the total length of the generated report are not known in advance. It performed substantially better than repeated string concatenation in the benchmark and does not require estimating the final capacity.

When the expected output size is known reliably, I can use `StringBuilder` with an initial capacity to reduce buffer growth and memory allocation. The results show that this can reduce allocation, although it did not produce the fastest 1,000-line result in this particular run.

## Version Control

**Assignment integration branch:** `assignment/1-21`

The assignment was developed using separate feature branches for related task groups. Each group was implemented, tested, committed, and then integrated into the assignment branch.

## References

- [BenchmarkDotNet - Getting Started](https://benchmarkdotnet.org/articles/guides/getting-started.html)
- [BenchmarkDotNet - Diagnosers](https://benchmarkdotnet.org/articles/configs/diagnosers.html)
- [BenchmarkDotNet - Parameterization](https://benchmarkdotnet.org/articles/features/parameterization.html)
