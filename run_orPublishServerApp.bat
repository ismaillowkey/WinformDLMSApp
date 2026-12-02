@echo off
title DLMS Server Simulator
cd /d "%~dp0"

where dotnet >nul 2>&1
if errorlevel 1 goto :no_dotnet

if not exist "%~dp0DlmsServerSimulator\DlmsServerSimulator.csproj" goto :no_project

echo ==========================================
echo   DLMS Server Simulator
echo ==========================================
echo [1] Build ^& Run
echo [2] Publish x86
echo.
choice /c 12 /n /m "Pilih menu (1/2): "
if errorlevel 2 goto :publish_x86
if errorlevel 1 goto :build_run
goto :end

:build_run
echo.
echo Menyiapkan DLMS Server Simulator...
dotnet build "%~dp0DlmsServerSimulator\DlmsServerSimulator.csproj" --configuration Debug
if errorlevel 1 goto :build_error

if not exist "%~dp0DlmsServerSimulator\bin\Debug\net472\DlmsServerSimulator.exe" goto :no_exe

echo.
echo Membuka DLMS Server Simulator...
start "" "%~dp0DlmsServerSimulator\bin\Debug\net472\DlmsServerSimulator.exe"
if errorlevel 1 goto :run_error

exit /b 0

:publish_x86
echo.
echo Melakukan Publish x86 DLMS Server Simulator...
dotnet publish "%~dp0DlmsServerSimulator\DlmsServerSimulator.csproj" --configuration Release -r win-x86 -o "%~dp0output\ServerApp"
if errorlevel 1 goto :publish_error

echo.
echo ==========================================
echo   Publish x86 selesai!
echo   Lokasi: "%~dp0output\ServerApp"
echo ==========================================
echo.
pause
exit /b 0

:no_dotnet
echo [ERROR] Perintah "dotnet" tidak ditemukan di PATH sistem.
echo Pastikan .NET SDK sudah terpasang dengan benar.
echo.
pause
exit /b 1

:no_project
echo [ERROR] File proyek tidak ditemukan:
echo "%~dp0DlmsServerSimulator\DlmsServerSimulator.csproj"
echo.
pause
exit /b 1

:build_error
echo.
echo [ERROR] Gagal melakukan kompilasi DLMS Server Simulator.
echo Periksa pesan error di atas untuk detailnya.
echo.
pause
exit /b 1

:publish_error
echo.
echo [ERROR] Gagal melakukan publish x86 DLMS Server Simulator.
echo Periksa pesan error di atas untuk detailnya.
echo.
pause
exit /b 1

:no_exe
echo.
echo [ERROR] File executable tidak ditemukan setelah kompilasi:
echo "%~dp0DlmsServerSimulator\bin\Debug\net472\DlmsServerSimulator.exe"
echo.
pause
exit /b 1

:run_error
echo.
echo [ERROR] Gagal membuka aplikasi DLMS Server Simulator.
echo.
pause
exit /b 1

:end
pause
exit /b 0
