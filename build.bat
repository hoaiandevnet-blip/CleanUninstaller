@echo off
setlocal
echo ========================================================
echo        Building CleanUninstaller Pro (Glass Edition)
echo ========================================================

set CSC="C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set WPF="C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"

if not exist build mkdir build

echo [1/3] Compiling CleanUninstaller.exe (with Admin Manifest)...
%CSC% /target:winexe /out:"build\CleanUninstaller.exe" /win32icon:"app.ico" /win32manifest:"src\app.manifest" /r:"System.dll" /r:"System.Core.dll" /r:"System.Drawing.dll" /r:"System.Windows.Forms.dll" /r:"Microsoft.CSharp.dll" /r:%WPF%\WindowsBase.dll /r:%WPF%\PresentationCore.dll /r:%WPF%\PresentationFramework.dll /r:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Xaml.dll" /recurse:"src\*.cs"
if %ERRORLEVEL% neq 0 (
    echo [ERROR] Failed to compile CleanUninstaller.exe
    pause
    exit /b %ERRORLEVEL%
)

echo [2/3] Compiling Uninstall.exe...
%CSC% /target:winexe /out:"build\Uninstall.exe" /win32icon:"app.ico" /r:"System.dll" /r:"System.Windows.Forms.dll" "uninstaller\UninstallProgram.cs"
if %ERRORLEVEL% neq 0 (
    echo [ERROR] Failed to compile Uninstall.exe
    pause
    exit /b %ERRORLEVEL%
)

echo [3/3] Compiling Setup_CleanUninstaller.exe (with Admin Manifest)...
%CSC% /target:winexe /out:"Setup_CleanUninstaller.exe" /win32icon:"app.ico" /win32manifest:"installer\app.manifest" /resource:"build\CleanUninstaller.exe,CleanUninstaller.exe" /resource:"build\Uninstall.exe,Uninstall.exe" /resource:"app.ico,app.ico" /r:"System.dll" /r:"System.Core.dll" /r:"System.Drawing.dll" /r:"System.Windows.Forms.dll" /r:"Microsoft.CSharp.dll" /r:%WPF%\WindowsBase.dll /r:%WPF%\PresentationCore.dll /r:%WPF%\PresentationFramework.dll /r:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Xaml.dll" /recurse:"installer\*.cs"
if %ERRORLEVEL% neq 0 (
    echo [ERROR] Failed to compile Setup_CleanUninstaller.exe
    pause
    exit /b %ERRORLEVEL%
)

echo ========================================================
echo   BUILD SUCCESSFUL!
echo   Setup file: Setup_CleanUninstaller.exe
echo   Portable app: build\CleanUninstaller.exe
echo ========================================================
pause
