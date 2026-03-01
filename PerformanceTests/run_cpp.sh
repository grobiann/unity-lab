#!/usr/bin/env bash
set -e
SCRIPT_DIR="$(dirname "$0")"
BUILD_DIR="$SCRIPT_DIR/CPP/build"

if [ ! -f "$BUILD_DIR/CppBenchmarks" ]; then
    echo "=== Building C++ project... ==="
    cmake -S "$SCRIPT_DIR/CPP" -B "$BUILD_DIR" -DCMAKE_BUILD_TYPE=Release
    cmake --build "$BUILD_DIR" --config Release -j"$(sysctl -n hw.logicalcpu)"
fi

echo "=== C++ Google Benchmark: vector vs unordered_map ==="
"$BUILD_DIR/CppBenchmarks" --benchmark_format=console
