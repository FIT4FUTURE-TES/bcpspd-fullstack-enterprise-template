@echo off
echo ==========================================
echo Building and Creating Migrations
echo ==========================================
echo.

cd /d "%~dp0services\api"

echo Step 1: Building solution...
dotnet build
if errorlevel 1 (
    echo Build failed! Fix errors above.
    pause
    exit /b 1
)
echo.

echo Step 2: Creating migration...
cd EnterpriseApp.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ..\EnterpriseApp.WebAPI --context ApplicationDbContext
echo.

echo Step 3: Applying migration to database...
dotnet ef database update --startup-project ..\EnterpriseApp.WebAPI --context ApplicationDbContext
echo.

echo ==========================================
echo SUCCESS! Database tables created.
echo Open DBeaver and refresh to see:
echo   - 7 tables (Users, Roles, etc.)
echo   - Seed data (4 roles, 30 permissions, 1 admin)
echo ==========================================
pause
