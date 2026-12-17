@echo off
chcp 65001 >nul
set "EXE_PATH=%~dp0Seprays.I18nTool\bin\Debug\Seprays.I18nTool.exe"
if not exist "%EXE_PATH%" set "EXE_PATH=%~dp0Seprays.I18nTool\bin\Release\Seprays.I18nTool.exe"
if not exist "%EXE_PATH%" (
    echo [提示] 正在首次编译多语言自动翻译工具...
    if exist "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" (
        "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" "%~dp0Seprays.I18nTool\Seprays.I18nTool.csproj" /p:Configuration=Debug /t:Build /v:minimal /nologo
    ) else (
        echo 未找到已编译的 Seprays.I18nTool.exe，请先使用 Visual Studio / MSBuild 编译 Tools\Seprays.I18nTool\Seprays.I18nTool.csproj。
        pause
        exit /b 1
    )
)
start "" "%EXE_PATH%"
