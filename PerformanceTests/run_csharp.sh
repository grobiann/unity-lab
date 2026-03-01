#!/usr/bin/env bash
set -e
cd "$(dirname "$0")/CSharp"

echo "=== C# BenchmarkDotNet: List vs Dictionary ==="
dotnet run -c Release
