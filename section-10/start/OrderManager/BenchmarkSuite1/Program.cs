// -----------------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
// -----------------------------------------------------------------------

using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.InProcess.Emit;

namespace BenchmarkSuite1;

internal class Program
{
    static void Main(string[] args)
    {
        // BenchmarkDotNet 0.15.8's external SDK validator doesn't recognize .NET 11.
        var job = Job.Default.WithToolchain(InProcessEmitToolchain.Instance);
        var config = DefaultConfig.Instance.AddJob(job);
        BenchmarkRunner.Run(typeof(Program).Assembly, config, args);
    }
}
