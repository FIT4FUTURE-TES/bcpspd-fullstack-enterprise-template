@echo off
echo Installing JWT and BCrypt packages...
cd /d "%~dp0..\services\api"

cd EnterpriseApp.Infrastructure
dotnet add package BCrypt.Net-Next --version 4.0.3
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.0.0
dotnet add package System.IdentityModel.Tokens.Jwt --version 8.0.0

cd ..\EnterpriseApp.WebAPI
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.0.0

cd ..
dotnet restore
echo Done. Run build-api.bat to verify.
pause
