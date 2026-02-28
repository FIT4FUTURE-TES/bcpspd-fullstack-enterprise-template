@echo off
echo ==========================================
echo Reconfiguring PostgreSQL Ports
echo ==========================================
echo.

echo Step 1: Stopping Docker containers...
cd /d "%~dp0infra"
docker-compose down
echo.

echo Step 2: Restarting with new port (5433)...
docker-compose up -d postgres redis minio
echo.

echo Waiting for services to start...
timeout /t 10 /nobreak
echo.

echo Step 3: Checking status...
docker-compose ps
echo.

echo ==========================================
echo PostgreSQL is now on port 5433
echo Redis is still on port 6379
echo MinIO is still on ports 9000/9001
echo ==========================================
echo.

echo DBeaver connection settings:
echo   Host: localhost
echo   Port: 5433 (CHANGED!)
echo   Database: ENTERPRISEAPP_db
echo   User: postgres
echo   Password: postgres123
echo ==========================================
pause
