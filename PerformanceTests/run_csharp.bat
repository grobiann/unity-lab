@echo off
setlocal

cd /d "%~dp0CSharp"

echo === C# BenchmarkDotNet: List vs Dictionary ===
dotnet run -c Release

pause
