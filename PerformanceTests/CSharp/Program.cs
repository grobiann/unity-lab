using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.InProcess.Emit;
using Perfolizer.Horology;

// InProcessEmitToolchain: 벤치마크마다 별도 프로세스를 띄우지 않고 단일 프로세스에서 실행
// RunStrategy.Throughput: iteration당 목표 시간(100ms)을 채우도록 invocation 수 자동 스케일
static IConfig MakeConfig(int warmup, int iterations, int iterationTime = 500) =>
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

// 벤치마크 목록 - 새 벤치마크 추가 시 여기에만 등록하면 됨
var benchmarks = new (string Name, Type Type, IConfig Config)[]
{
    ("FindById (int key)    : Array / Dictionary / BinarySearch 탐색 속도", typeof(ListVsDictionaryBenchmark), MakeConfig(warmup: 2, iterations: 4)),
    ("Container Memory      : 컨테이너 힙 할당량 측정",                     typeof(ContainerMemoryBenchmark),  MakeConfig(warmup: 1, iterations: 2, iterationTime: 1)),
};

// 커맨드라인 인자로 번호가 지정된 경우 1회 실행 후 종료
if (args.Length > 0 && int.TryParse(args[0], out int argChoice))
{
    if (argChoice < 1 || argChoice > benchmarks.Length)
    {
        Console.WriteLine($"유효하지 않은 번호입니다. 1~{benchmarks.Length} 사이의 값을 입력하세요.");
        return;
    }
    Console.WriteLine($"\n>>> {benchmarks[argChoice - 1].Name}\n");
    BenchmarkRunner.Run(benchmarks[argChoice - 1].Type, benchmarks[argChoice - 1].Config);
    return;
}

// 대화형 루프: 0 입력 시 종료
while (true)
{
    Console.WriteLine("\n=== C# Performance Benchmarks ===\n");
    for (int i = 0; i < benchmarks.Length; i++)
        Console.WriteLine($"  {i + 1}. {benchmarks[i].Name}");
    Console.WriteLine("  0. 종료");
    Console.Write("\n번호를 입력하세요: ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("잘못된 입력입니다.");
        continue;
    }

    if (choice == 0) break;

    if (choice < 1 || choice > benchmarks.Length)
    {
        Console.WriteLine($"유효하지 않은 번호입니다. 1~{benchmarks.Length} 사이의 값을 입력하세요.");
        continue;
    }

    Console.WriteLine($"\n>>> {benchmarks[choice - 1].Name}\n");
    BenchmarkRunner.Run(benchmarks[choice - 1].Type, benchmarks[choice - 1].Config);
}
