/// <summary>
/// 벤치마크 클래스에 붙이는 메타데이터 (이름과 메뉴 순서만 포함)
/// 실행 설정(warmup, iterations 등)은 BenchmarkConfigurations에서 별도 관리
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class BenchmarkSuiteAttribute : Attribute
{
    public string Name { get; }
    public int    Order { get; }

    public BenchmarkSuiteAttribute(string name, int order = 0)
    {
        Name = name;
        Order = order;
    }
}
