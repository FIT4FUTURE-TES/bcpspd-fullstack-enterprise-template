@echo off
REM ==========================================
REM ENTERPRISEAPP Infrastructure Setup Script
REM Creates all necessary directories and files
REM ==========================================

echo ========================================
echo ENTERPRISEAPP Infrastructure Setup
echo ========================================
echo.

REM Create base infra directories
echo Creating directory structure...
mkdir infra\nginx\ssl 2>nul
mkdir infra\prometheus 2>nul
mkdir infra\loki 2>nul
mkdir infra\promtail 2>nul
mkdir infra\grafana\provisioning\datasources 2>nul
mkdir infra\grafana\provisioning\dashboards 2>nul

echo Directory structure created!
echo.

REM Copy .env.example to .env if it doesn't exist
if not exist "infra\.env" (
    echo Creating .env file from template...
    copy "infra\.env.example" "infra\.env" >nul
    echo .env file created! Please edit it with your secure passwords.
) else (
    echo .env file already exists, skipping...
)

echo.
echo ========================================
echo Setup Complete!
echo ========================================
echo.
echo Next steps:
echo 1. Edit infra\.env with secure passwords
echo 2. Run: cd infra
echo 3. Run: docker-compose pull
echo 4. Run: docker-compose up -d
echo.
pause
