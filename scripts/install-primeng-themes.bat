@echo off
echo Installing PrimeNG themes package...
cd /d "%~dp0..\web"
call npm install @primeng/themes
echo Done.
pause
