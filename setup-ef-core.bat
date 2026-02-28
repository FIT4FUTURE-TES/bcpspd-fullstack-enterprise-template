@echo off
echo ==========================================
echo Setting Up EF Core Migrations
echo ==========================================
echo.

cd /d "%~dp0services\api"

echo Step 1: Installing EF Core Tools (if not already installed)...
dotnet tool install --global dotnet-ef 2>nul
if errorlevel 1 (
    echo EF Core tools already installed.
) else (
    echo EF Core tools installed successfully.
)
echo.

echo Step 2: Adding required NuGet packages to Infrastructure project...
cd EnterpriseApp.Infrastructure
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 8.0.0
echo.

echo Step 3: Restoring all packages...
cd ..
dotnet restore
echo.

echo ==========================================
echo Setup complete! Ready for migrations.
echo Next: Run create-migrations.bat
echo ==========================================
pause
