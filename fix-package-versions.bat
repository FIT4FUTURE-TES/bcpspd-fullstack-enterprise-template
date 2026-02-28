@echo off
echo ==========================================
echo Fixing Package Version Mismatch
echo ==========================================
echo.

cd /d "%~dp0services\api"

echo Step 1: Removing old packages from Infrastructure...
cd EnterpriseApp.Infrastructure
dotnet remove package Microsoft.EntityFrameworkCore.Design
dotnet remove package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet remove package Microsoft.EntityFrameworkCore
echo.

echo Step 2: Installing latest EF Core 9.0.9 packages...
dotnet add package Microsoft.EntityFrameworkCore --version 9.0.9
dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.0.9
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 9.0.2
echo.

echo Step 3: Adding packages to WebAPI project...
cd ..\EnterpriseApp.WebAPI
dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.0.9
echo.

echo Step 4: Restoring solution...
cd ..
dotnet restore
echo.

echo Step 5: Building solution...
dotnet build
echo.

echo ==========================================
echo Package versions fixed!
echo Run build-and-migrate.bat again.
echo ==========================================
pause
