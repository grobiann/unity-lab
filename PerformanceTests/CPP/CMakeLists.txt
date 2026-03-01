cmake_minimum_required(VERSION 3.16)
project(CppBenchmarks CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

# Release 빌드 강제 (벤치마크는 반드시 최적화 빌드에서 실행)
if(NOT CMAKE_BUILD_TYPE)
  set(CMAKE_BUILD_TYPE Release)
endif()

# Google Benchmark 탐색
find_package(benchmark REQUIRED)

add_executable(CppBenchmarks
    main.cpp
    benchmarks/list_vs_map_benchmark.cpp
)

# benchmark_main 은 제거 - 커스텀 main() 을 main.cpp 에서 직접 제공
target_link_libraries(CppBenchmarks
    PRIVATE
    benchmark::benchmark
)

# 컴파일러별 최적화 플래그
if(CMAKE_CXX_COMPILER_ID MATCHES "Clang|GNU")
    target_compile_options(CppBenchmarks PRIVATE -O3 -march=native)
elseif(MSVC)
    target_compile_options(CppBenchmarks PRIVATE /O2)
endif()
