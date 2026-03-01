#!/usr/bin/env bash
set -e
SCRIPT_DIR="$(dirname "$0")"
BUILD_DIR="$SCRIPT_DIR/CPP/build"

echo "=== Building C++ project... ==="
cmake -S "$SCRIPT_DIR/CPP" -B "$BUILD_DIR" -DCMAKE_BUILD_TYPE=Release -Wno-dev
cmake --build "$BUILD_DIR" --config Release -j"$(nproc 2>/dev/null || sysctl -n hw.logicalcpu 2>/dev/null || echo 4)"

echo ""
"$BUILD_DIR/CppBenchmarks" --benchmark_format=console "$@"
