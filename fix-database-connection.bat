@echo off
REM ==========================================
REM Fix .env Files and Reset PostgreSQL
REM ==========================================

echo Cleaning up .env files...

cd D:\WYLD_TECH\EnterpriseApp\infra

REM Delete temp file
if exist .env.temp del .env.temp

REM Backup current .env
if exist .env copy .env .env.backup

REM Stop and remove PostgreSQL
echo Stopping PostgreSQL...
docker-compose stop postgres
docker-compose rm -f postgres
docker volume rm -f ENTERPRISEAPP_postgres_data

echo.
echo Creating clean .env file with simple password...
echo.

REM Create new .env file with simple password
(
echo # ENTERPRISEAPP Environment Configuration
echo ENVIRONMENT=Production
echo COMPOSE_PROJECT_NAME=ENTERPRISEAPP
echo.
echo # PostgreSQL Database
echo POSTGRES_DB=ENTERPRISEAPP_db
echo POSTGRES_USER=postgres
echo POSTGRES_PASSWORD=postgres123
echo POSTGRES_HOST=postgres
echo POSTGRES_PORT=5432
echo.
echo # Redis Cache
echo REDIS_PASSWORD=redis123
echo REDIS_HOST=redis
echo REDIS_PORT=6379
echo.
echo # MinIO
echo MINIO_ROOT_USER=admin
echo MINIO_ROOT_PASSWORD=minio123
echo MINIO_ENDPOINT=minio:9000
echo MINIO_USE_SSL=false
echo MINIO_DEFAULT_BUCKET=ENTERPRISEAPP-files
echo.
echo # JWT
echo JWT_SECRET=YourSecureJWTSecretKeyMustBeAtLeast32CharactersLongForSecurity
echo JWT_ISSUER=https://ENTERPRISEAPP-api.local
echo JWT_AUDIENCE=https://ENTERPRISEAPP-web.local
echo JWT_ACCESS_TOKEN_EXPIRY_MINUTES=15
echo JWT_REFRESH_TOKEN_EXPIRY_DAYS=7
echo.
echo # Monitoring
echo GRAFANA_USER=admin
echo GRAFANA_PASSWORD=admin123
echo GRAFANA_PORT=3000
echo PROMETHEUS_PORT=9090
echo LOKI_PORT=3100
echo JAEGER_UI_PORT=16686
echo.
echo # Ports
echo POSTGRES_EXTERNAL_PORT=5432
echo REDIS_EXTERNAL_PORT=6379
echo MINIO_API_PORT=9000
echo MINIO_CONSOLE_PORT=9001
echo API_EXTERNAL_PORT=5000
echo WEB_EXTERNAL_PORT=4200
) > .env

echo .env file created with simple passwords!
echo.
echo Starting PostgreSQL with new password...
docker-compose up -d postgres

echo.
echo Waiting 30 seconds for PostgreSQL to start...
timeout /t 30 /nobreak

echo.
echo Checking PostgreSQL status...
docker-compose ps postgres

echo.
echo ==========================================
echo DONE!
echo ==========================================
echo.
echo DBeaver Connection Settings:
echo   Host: localhost
echo   Port: 5432
echo   Database: ENTERPRISEAPP_db
echo   Username: postgres
echo   Password: postgres123
echo.
echo ==========================================
pause
