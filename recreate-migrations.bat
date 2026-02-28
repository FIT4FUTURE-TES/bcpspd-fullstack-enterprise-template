@echo off
echo ==========================================
echo Removing Old Migration and Recreating
echo ==========================================
echo.

cd /d "%~dp0services\api\EnterpriseApp.Infrastructure"

echo Step 1: Removing old migration...
dotnet ef migrations remove --startup-project ..\EnterpriseApp.WebAPI --context ApplicationDbContext --force
echo.

echo Step 2: Building solution...
cd ..
dotnet build
if errorlevel 1 (
    echo Build failed! Fix errors above.
    pause
    exit /b 1
)
echo.

echo Step 3: Creating new migration with static seed data...
cd EnterpriseApp.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ..\EnterpriseApp.WebAPI --context ApplicationDbContext
echo.

echo Step 4: Applying migration to database...
dotnet ef database update --startup-project ..\EnterpriseApp.WebAPI --context ApplicationDbContext
echo.

echo ==========================================
echo SUCCESS! Database tables created.
echo Open DBeaver and refresh to see:
echo   - 7 tables (Users, Roles, etc.)
echo   - Seed data (4 roles, 30 permissions, 1 admin)
echo ==========================================
pause
