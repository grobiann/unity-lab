#include <benchmark/benchmark.h>

#include <iostream>
#include <string>
#include <vector>

// Windows: Console UTF-8 setup
#ifdef _WIN32
#include <windows.h>
#endif

// Custom reporter: inserts blank line when N value changes
// Groups same N values for easier comparison
class GroupedConsoleReporter : public benchmark::ConsoleReporter
{
public:
    void ReportRuns(const std::vector<Run>& reports) override
    {
        if (!reports.empty())
        {
            // Name format: "FuncName/N" -> extract N after '/'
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

// List of benchmark suites - register new suites here only
// filter: regex pattern to pass to Google Benchmark --benchmark_filter (function name prefix)
struct Suite
{
    const char* name;
    const char* filter;
};

static const Suite kSuites[] = {
    {"FindById (int key) : Array / UnorderedMap / BinarySearch lookup speed", "FindById_"},
};

static const int kSuiteCount = static_cast<int>(sizeof(kSuites) / sizeof(kSuites[0]));

int main(int argc, char** argv)
{
    // Windows: Set console code page to UTF-8
#ifdef _WIN32
    SetConsoleOutputCP(CP_UTF8);
#endif

    // Parse first non-flag argument as choice number, pass rest to benchmark
    int arg_choice = -1;
    std::vector<char*> bm_base_argv;
    bm_base_argv.push_back(argv[0]);

    for (int i = 1; i < argc; ++i)
    {
        std::string arg(argv[i]);
        if (arg_choice == -1 && !arg.empty() && arg[0] != '-')
        {
            try { arg_choice = std::stoi(arg); } catch (...) {}
        }
        else
        {
            bm_base_argv.push_back(argv[i]);
        }
    }

    // Run first benchmark with command-line argument, then enter interactive loop
    if (arg_choice >= 1 && arg_choice <= kSuiteCount)
    {
        std::cout << "\n>>> " << kSuites[arg_choice - 1].name << "\n\n";

        std::string filter_arg = std::string("--benchmark_filter=") + kSuites[arg_choice - 1].filter;
        std::vector<char*> bm_argv = bm_base_argv;
        bm_argv.push_back(filter_arg.data());

        int bm_argc = static_cast<int>(bm_argv.size());
        benchmark::Initialize(&bm_argc, bm_argv.data());
        if (benchmark::ReportUnrecognizedArguments(bm_argc, bm_argv.data()))
            return 1;

        GroupedConsoleReporter reporter;
        benchmark::RunSpecifiedBenchmarks(&reporter);
        benchmark::Shutdown();

        // After command-line argument execution, enter interactive loop
    }

    // Interactive loop: exit on 0 input
    while (true)
    {
        std::cout << "\n=== C++ Performance Benchmarks ===\n\n";
        for (int i = 0; i < kSuiteCount; ++i)
            std::cout << "  " << (i + 1) << ". " << kSuites[i].name << "\n";
        std::cout << "  0. Exit\n";
        std::cout << "\nEnter choice: ";

        int choice;
        if (!(std::cin >> choice))
        {
            std::cin.clear();
            std::cin.ignore(1024, '\n');
            std::cout << "Invalid input.\n";
            continue;
        }

        if (choice == 0)
            break;

        if (choice < 1 || choice > kSuiteCount)
        {
            std::cout << "Invalid choice. Enter a value between 1 and " << kSuiteCount << ".\n";
            continue;
        }

        std::cout << "\n>>> " << kSuites[choice - 1].name << "\n\n";

        // Inject filter to run only selected suite
        std::string filter_arg = std::string("--benchmark_filter=") + kSuites[choice - 1].filter;
        std::vector<char*> bm_argv = bm_base_argv;
        bm_argv.push_back(filter_arg.data());

        int bm_argc = static_cast<int>(bm_argv.size());
        benchmark::Initialize(&bm_argc, bm_argv.data());
        if (benchmark::ReportUnrecognizedArguments(bm_argc, bm_argv.data()))
            return 1;

        GroupedConsoleReporter reporter;
        benchmark::RunSpecifiedBenchmarks(&reporter);
        benchmark::Shutdown();
    }

    return 0;
}
