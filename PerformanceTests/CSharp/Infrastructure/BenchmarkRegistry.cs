using System.Reflection;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Toolchains.InProcess.Emit;
using Perfolizer.Horology;

/// <summary>
/// [BenchmarkSuite] 특성이 붙은 모든 클래스를 어셈블리에서 자동 탐색
/// BenchmarkConfigurations에서 각 벤치마크의 실행 설정을 조회하여 메뉴 항목 생성
/// </summary>
public static class BenchmarkRegistry
{
    // InProcessEmitToolchain: 벤치마크마다 별도 프로세스를 띄우지 않고 단일 프로세스에서 실행
    // RunStrategy.Throughput: iteration당 목표 시간을 채우도록 invocation 수 자동 스케일
    private static IConfig MakeConfig(int warmup, int iterations, int iterationTime) =>
        ManualConfig.CreateEmpty()
            .WithOptions(ConfigOptions.DisableOptimizationsValidator)
            .AddJob(Job.Default
                .WithToolchain(InProcessEmitToolchain.Instance)
                .WithLaunchCount(1)
                .WithWarmupCount(warmup)
                .WithIterationCount(iterations)
                .WithIterationTime(TimeInterval.FromMilliseconds(iterationTime)))
            .AddLogger(ConsoleLogger.Default)
            .AddColumnProvider(DefaultColumnProviders.Instance);

    public static (string Name, Type Type, IConfig Config)[] Discover() =>
        Assembly.GetExecutingAssembly()
            .GetTypes()
            .Select(t => (Type: t, Attr: t.GetCustomAttribute<BenchmarkSuiteAttribute>()))
            .Where(x => x.Attr != null)
            .OrderBy(x => x.Attr!.Order)
            .Select(x =>
            {
                var config = BenchmarkConfigurations.GetConfiguration(x.Type);
                return (x.Attr!.Name, x.Type, MakeConfig(config.Warmup, config.Iterations, config.IterationTime));
            })
            .ToArray();
}
