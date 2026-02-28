@echo off
echo ==========================================
echo Checking Package Versions
echo ==========================================
echo.

cd /d "%~dp0services\api\EnterpriseApp.Infrastructure"

echo Current packages in Infrastructure project:
dotnet list package
echo.

echo ==========================================
echo Checking WebAPI packages:
echo ==========================================
cd ..\EnterpriseApp.WebAPI
dotnet list package
echo.

pause
