#include <benchmark/benchmark.h>

#include <iostream>
#include <string>
#include <vector>

// N값이 바뀔 때마다 빈 줄을 삽입하는 커스텀 리포터
// 같은 N끼리 묶어서 보여주므로 비교하기 편함
class GroupedConsoleReporter : public benchmark::ConsoleReporter
{
public:
    void ReportRuns(const std::vector<Run>& reports) override
    {
        if (!reports.empty())
        {
            // 이름 형식: "FuncName/N" → '/' 뒤를 N으로 추출
            const std::string name = reports[0].benchmark_name();
            const auto pos = name.rfind('/');
            const std::string n_str = (pos != std::string::npos) ? name.substr(pos + 1) : "";

            if (!last_n_.empty() && n_str != last_n_)
                std::cout << "\n";
            last_n_ = n_str;
        }
        benchmark::ConsoleReporter::ReportRuns(reports);
    }

private:
    std::string last_n_;
};

// 벤치마크 스위트 목록 - 새 스위트 추가 시 여기에만 등록하면 됨
// filter: Google Benchmark --benchmark_filter 에 넘길 정규식 (함수명 prefix)
struct Suite
{
    const char* name;
    const char* filter;
};

static const Suite kSuites[] = {
    {"Vector vs UnorderedMap vs BinarySearch (FindById)", "FindById_"},
};

static const int kSuiteCount = static_cast<int>(sizeof(kSuites) / sizeof(kSuites[0]));

int main(int argc, char** argv)
{
    // 첫 번째 비플래그 인자를 선택 번호로 해석, 나머지는 benchmark 에 넘김
    int choice = -1;
    std::vector<char*> bm_argv;
    bm_argv.push_back(argv[0]);

    for (int i = 1; i < argc; ++i)
    {
        std::string arg(argv[i]);
        if (choice == -1 && !arg.empty() && arg[0] != '-')
        {
            try { choice = std::stoi(arg); } catch (...) {}
        }
        else
        {
            bm_argv.push_back(argv[i]);
        }
    }

    if (choice == -1)
    {
        std::cout << "=== C++ Performance Benchmarks ===\n\n";
        for (int i = 0; i < kSuiteCount; ++i)
            std::cout << "  " << (i + 1) << ". " << kSuites[i].name << "\n";
        std::cout << "\n번호를 입력하세요: ";
        std::cin >> choice;
    }

    if (choice < 1 || choice > kSuiteCount)
    {
        std::cerr << "유효하지 않은 번호입니다. 1~" << kSuiteCount << " 사이의 값을 입력하세요.\n";
        return 1;
    }

    std::cout << "\n>>> " << kSuites[choice - 1].name << "\n\n";

    // 선택한 스위트만 실행되도록 필터 주입
    std::string filter_arg = std::string("--benchmark_filter=") + kSuites[choice - 1].filter;
    bm_argv.push_back(filter_arg.data());

    int bm_argc = static_cast<int>(bm_argv.size());
    benchmark::Initialize(&bm_argc, bm_argv.data());
    if (benchmark::ReportUnrecognizedArguments(bm_argc, bm_argv.data()))
        return 1;

    GroupedConsoleReporter reporter;
    benchmark::RunSpecifiedBenchmarks(&reporter);
    benchmark::Shutdown();
    return 0;
}
