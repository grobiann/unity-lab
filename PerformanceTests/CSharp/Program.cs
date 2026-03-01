using BenchmarkDotNet.Running;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Reports;

var config = DefaultConfig.Instance;
BenchmarkRunner.Run<ListVsDictionaryBenchmark>(config);
