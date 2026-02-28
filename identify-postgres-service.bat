@echo off
echo ==========================================
echo Identifying PostgreSQL Services
echo ==========================================
echo.

echo All PostgreSQL-related services:
sc query state=all | findstr /I "postgres"
echo.

echo ==========================================
echo Checking which process is using port 5432:
echo ==========================================
netstat -ano | findstr :5432
echo.

echo PID 9092 details:
tasklist /FI "PID eq 9092" /FO LIST /V
echo.

echo ==========================================
echo To stop the Windows PostgreSQL service:
echo   1. Note the service name above
echo   2. Run: net stop [SERVICE_NAME]
echo   3. Or use Services GUI (services.msc)
echo ==========================================
pause
