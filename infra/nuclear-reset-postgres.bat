@echo off
REM ==========================================
REM Complete PostgreSQL Reset - Nuclear Option
REM ==========================================

echo ==========================================
echo STEP 1: Check for conflicting PostgreSQL instances
echo ==========================================
echo.
echo Checking if any other PostgreSQL is running on port 5432...
netstat -ano | findstr :5432
echo.
echo If you see any entries above, another PostgreSQL might be running!
echo.
pause

echo ==========================================
echo STEP 2: Stop ALL Docker containers
echo ==========================================
cd D:\WYLD_TECH\EnterpriseApp\infra
docker-compose down -v
docker stop ENTERPRISEAPP-postgres 2>nul
docker rm ENTERPRISEAPP-postgres 2>nul
docker volume rm ENTERPRISEAPP_postgres_data 2>nul

echo.
echo ==========================================
echo STEP 3: Create FRESH PostgreSQL (no Docker Compose)
echo ==========================================
echo Starting PostgreSQL with trust authentication (no password)...
docker run -d ^
  --name ENTERPRISEAPP-postgres-test ^
  -e POSTGRES_DB=ENTERPRISEAPP_db ^
  -e POSTGRES_USER=postgres ^
  -e POSTGRES_HOST_AUTH_METHOD=trust ^
  -p 5432:5432 ^
  postgres:16-alpine

echo Waiting 20 seconds for startup...
timeout /t 20

echo.
echo ==========================================
echo STEP 4: Set password AFTER startup
echo ==========================================
docker exec -it ENTERPRISEAPP-postgres-test psql -U postgres -c "ALTER USER postgres WITH PASSWORD 'postgres123';"

echo.
echo ==========================================
echo STEP 5: Update pg_hba.conf for external connections
echo ==========================================
docker exec -it ENTERPRISEAPP-postgres-test sh -c "echo 'host all all 0.0.0.0/0 md5' >> /var/lib/postgresql/data/pg_hba.conf"
docker exec -it ENTERPRISEAPP-postgres-test psql -U postgres -c "SELECT pg_reload_conf();"

echo.
echo ==========================================
echo STEP 6: Test connection
echo ==========================================
echo Container status:
docker ps | findstr postgres

echo.
echo ==========================================
echo COMPLETE!
echo ==========================================
echo.
echo DBeaver Settings:
echo   Host: 127.0.0.1
echo   Port: 5432
echo   Database: ENTERPRISEAPP_db
echo   Username: postgres
echo   Password: postgres123
echo.
echo If this STILL doesn't work, the issue is with DBeaver itself!
echo.
pause
