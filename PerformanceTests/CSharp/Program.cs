using BenchmarkDotNet.Running;

// [BenchmarkSuite] 특성이 붙은 클래스를 자동 탐색
var benchmarks = BenchmarkRegistry.Discover();

// 커맨드라인 인자로 번호가 지정된 경우 1회 실행 후 대화형 루프로 진입
if (args.Length > 0 && int.TryParse(args[0], out int argChoice) && argChoice >= 1 && argChoice <= benchmarks.Length)
{
    Console.WriteLine($"\n>>> {benchmarks[argChoice - 1].Name}\n");
    BenchmarkRunner.Run(benchmarks[argChoice - 1].Type, benchmarks[argChoice - 1].Config);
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
