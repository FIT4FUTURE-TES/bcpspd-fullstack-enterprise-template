@echo off
echo ==========================================
echo Building Angular Frontend
echo ==========================================
cd /d "%~dp0..\web"
call npm run build -- --configuration development
echo ==========================================
echo Build complete. Review output above.
echo ==========================================
pause
