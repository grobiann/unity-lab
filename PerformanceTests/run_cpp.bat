@echo off
setlocal

set SCRIPT_DIR=%~dp0
set BUILD_DIR=%SCRIPT_DIR%CPP\build
set EXE_MSVC=%BUILD_DIR%\Release\CppBenchmarks.exe
set EXE_MINGW=%BUILD_DIR%\CppBenchmarks.exe

if not exist "%EXE_MSVC%" if not exist "%EXE_MINGW%" (
    echo === Building C++ project... ===
    cmake -S "%SCRIPT_DIR%CPP" -B "%BUILD_DIR%" -DCMAKE_BUILD_TYPE=Release -DCMAKE_TOOLCHAIN_FILE=C:/vcpkg/scripts/buildsystems/vcpkg.cmake
    cmake --build "%BUILD_DIR%" --config Release -j %NUMBER_OF_PROCESSORS%
    if errorlevel 1 (
        echo Build failed.
        exit /b 1
    )
)

echo === C++ Google Benchmark: vector vs unordered_map ===

if exist "%EXE_MSVC%" (
    "%EXE_MSVC%" --benchmark_format=console
) else (
    "%EXE_MINGW%" --benchmark_format=console
)

pause
