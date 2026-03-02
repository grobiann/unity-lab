/// <summary>
/// 각 벤치마크의 실행 설정 (warmup, iterations, iteration time) 관리
/// 벤치마크 로직과 실행 방식을 분리하여, 설정만 수정해서 다양한 조건으로 테스트 가능
/// </summary>
public static class BenchmarkConfigurations
{
    public record Configuration(int Warmup, int Iterations, int IterationTime);

    public static Configuration GetConfiguration(Type benchmarkType) =>
        benchmarkType.Name switch
        {
            nameof(ListVsDictionaryBenchmark) => new Configuration(Warmup: 2, Iterations: 4, IterationTime: 500),
            nameof(ContainerMemoryBenchmark) => new Configuration(Warmup: 1, Iterations: 2, IterationTime: 1),
            _ => new Configuration(Warmup: 2, Iterations: 4, IterationTime: 500),  // 기본값
        };
}
