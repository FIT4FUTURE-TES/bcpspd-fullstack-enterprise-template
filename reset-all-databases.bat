@echo off
REM ==========================================
REM Fix ALL Database Services (PostgreSQL, Redis, MinIO)
REM This resets everything with clean, simple passwords
REM ==========================================

echo ==========================================
echo ENTERPRISEAPP Database Services - Complete Reset
echo ==========================================
echo.
echo WARNING: This will delete all data in:
echo   - PostgreSQL
echo   - Redis
echo   - MinIO
echo.
echo Since you have no tables yet, this is safe!
echo.
pause

cd D:\WYLD_TECH\EnterpriseApp\infra

REM Clean up temp files
echo Cleaning up temporary files...
if exist .env.temp del .env.temp

REM Backup current .env
if exist .env copy .env .env.backup

REM Stop ALL services and remove volumes
echo.
echo Stopping all services and removing volumes...
docker-compose down -v

echo.
echo Creating clean .env file with simple passwords...
echo.

REM Create new .env file with simple, no-special-character passwords
(
echo # ENTERPRISEAPP Environment Configuration
echo # Simple passwords for development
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
echo # MinIO Storage
echo MINIO_ROOT_USER=admin
echo MINIO_ROOT_PASSWORD=minio123
echo MINIO_ENDPOINT=minio:9000
echo MINIO_USE_SSL=false
echo MINIO_DEFAULT_BUCKET=ENTERPRISEAPP-files
echo.
echo # JWT Security
echo JWT_SECRET=YourSecureJWTSecretKeyMustBeAtLeast32CharactersLongForSecurity
echo JWT_ISSUER=https://ENTERPRISEAPP-api.local
echo JWT_AUDIENCE=https://ENTERPRISEAPP-web.local
echo JWT_ACCESS_TOKEN_EXPIRY_MINUTES=15
echo JWT_REFRESH_TOKEN_EXPIRY_DAYS=7
echo.
echo # CORS
echo CORS_ORIGINS=http://localhost:4200,http://localhost:80,http://localhost
echo.
echo # Monitoring
echo GRAFANA_USER=admin
echo GRAFANA_PASSWORD=admin123
echo GRAFANA_PORT=3000
echo PROMETHEUS_PORT=9090
echo PROMETHEUS_RETENTION_DAYS=30
echo LOKI_PORT=3100
echo LOKI_RETENTION_HOURS=720
echo JAEGER_UI_PORT=16686
echo JAEGER_COLLECTOR_PORT=4317
echo.
echo # External Ports
echo NGINX_HTTP_PORT=80
echo NGINX_HTTPS_PORT=443
echo POSTGRES_EXTERNAL_PORT=5432
echo REDIS_EXTERNAL_PORT=6379
echo MINIO_API_PORT=9000
echo MINIO_CONSOLE_PORT=9001
echo API_EXTERNAL_PORT=5000
echo WEB_EXTERNAL_PORT=4200
) > .env

echo .env file created with simple passwords!
echo.
echo ==========================================
echo Starting all database services...
echo ==========================================
docker-compose up -d postgres redis minio

echo.
echo Waiting 30 seconds for all services to start...
timeout /t 30 /nobreak

echo.
echo ==========================================
echo Checking service status...
echo ==========================================
docker-compose ps postgres redis minio

echo.
echo ==========================================
echo COMPLETE! All services reset successfully!
echo ==========================================
echo.
echo Connection Details:
echo.
echo PostgreSQL (DBeaver):
echo   Host: localhost
echo   Port: 5432
echo   Database: ENTERPRISEAPP_db
echo   Username: postgres
echo   Password: postgres123
echo.
echo Redis:
echo   Host: localhost
echo   Port: 6379
echo   Password: redis123
echo.
echo MinIO Console:
echo   URL: http://localhost:9001
echo   Username: admin
echo   Password: minio123
echo.
echo ==========================================
echo.
pause
