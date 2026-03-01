#!/usr/bin/env bash
set -e
cd "$(dirname "$0")/CSharp"

echo "=== C# Performance Benchmarks ==="
dotnet run -c Release -- "$@"
