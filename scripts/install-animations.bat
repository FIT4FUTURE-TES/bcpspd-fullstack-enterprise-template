@echo off
echo Installing Angular Animations...
cd /d "%~dp0..\web"
call npm install @angular/animations@21.1.3
echo Done.
pause
