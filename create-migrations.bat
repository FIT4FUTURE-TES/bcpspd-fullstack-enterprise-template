@echo off
echo ==========================================
echo Creating Initial Database Migration
echo ==========================================
echo.

cd /d "%~dp0services\api\EnterpriseApp.Infrastructure"

echo Step 1: Creating migration...
dotnet ef migrations add InitialCreate --startup-project ..\EnterpriseApp.WebAPI --context ApplicationDbContext
echo.

echo Step 2: Updating database (creating tables)...
dotnet ef database update --startup-project ..\EnterpriseApp.WebAPI --context ApplicationDbContext
echo.

echo ==========================================
echo Migration complete!
echo Check DBeaver to see:
echo   - 7 tables (Users, Roles, UserRoles, etc.)
echo   - Seed data (4 roles, 30 permissions, 1 admin)
echo ==========================================
pause
