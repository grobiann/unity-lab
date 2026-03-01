using BenchmarkDotNet.Running;

// 벤치마크 목록 - 새 벤치마크 추가 시 여기에만 등록하면 됨
var benchmarks = new (string Name, Type Type)[]
{
    ("List vs Dictionary (FindById + Container Memory)", typeof(ListVsDictionaryBenchmark)),
};

int choice;

if (args.Length > 0 && int.TryParse(args[0], out int argChoice))
{
    choice = argChoice;
}
else
{
    Console.WriteLine("=== C# Performance Benchmarks ===\n");
    for (int i = 0; i < benchmarks.Length; i++)
        Console.WriteLine($"  {i + 1}. {benchmarks[i].Name}");
    Console.Write("\n번호를 입력하세요: ");

    if (!int.TryParse(Console.ReadLine(), out choice))
    {
        Console.WriteLine("잘못된 입력입니다.");
        return;
    }
}

if (choice < 1 || choice > benchmarks.Length)
{
    Console.WriteLine($"유효하지 않은 번호입니다. 1~{benchmarks.Length} 사이의 값을 입력하세요.");
    return;
}

Console.WriteLine($"\n>>> {benchmarks[choice - 1].Name}\n");
BenchmarkRunner.Run(benchmarks[choice - 1].Type);
