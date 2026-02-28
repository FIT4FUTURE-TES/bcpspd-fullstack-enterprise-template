@echo off
REM ==========================================
REM Check Actual PostgreSQL Password
REM ==========================================

echo Checking what password PostgreSQL is actually using...
echo.

docker inspect ENTERPRISEAPP-postgres --format="{{range .Config.Env}}{{println .}}{{end}}" | findstr POSTGRES

echo.
echo ==========================================
echo Testing direct connection (no password needed from host)
echo ==========================================
docker exec -it ENTERPRISEAPP-postgres psql -U postgres -d ENTERPRISEAPP_db -c "SELECT version();"

echo.
echo If the above worked, PostgreSQL is running fine.
echo The issue is with the password authentication.
echo.
pause
