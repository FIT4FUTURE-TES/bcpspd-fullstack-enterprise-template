# Local Development Setup Guide

## Overview
This guide covers running the **Frontend** (Angular) and **Backend** (.NET) independently on your local machine using the **Direct CLI approach** (recommended for faster development).

---

## Prerequisites

### Backend Requirements
- **.NET 8 SDK** or later ([Download](https://dotnet.microsoft.com/download))
- **Visual Studio 2022** or **VS Code** (optional but recommended)
- **SQL Server** (local or Docker)
- **PostgreSQL** (local or Docker)

### Frontend Requirements
- **Node.js 18+** ([Download](https://nodejs.org/))
- **Angular CLI** (`npm install -g @angular/cli`)

---

## Quick Start (Direct CLI)

### 1. Backend Setup & Run

```bash
# Navigate to backend
cd services/api/MyEnterpriseApi.WebAPI

# Restore NuGet packages
dotnet restore

# Run in development mode
dotnet run

# Expected Output:
# Now listening on: https://localhost:32768
# Application started. Press Ctrl+C to shut down.
```

**Access Swagger UI**: https://localhost:32768/swagger/index.html

### 2. Frontend Setup & Run

```bash
# Navigate to frontend (from project root)
cd web

# Install dependencies
npm install

# Start development server
ng serve

# Expected Output:
# âœ” Compiled successfully.
# â ‹ Building...
# âœ” Built successfully.
# Application bundle generation complete.
# Local: http://localhost:4200/
```

**Access Angular App**: http://localhost:4200

---

## Frontend-Backend Connectivity

### How It Works
1. **Frontend** makes API calls to **Backend** at `https://localhost:32768/api/v1`
2. **Base HTTP Service** (`src/app/core/services/base-http.service.ts`) automatically:
   - Detects development vs. production environment
   - Routes to localhost in development
   - Routes to production gateway in production

### Configuration

**Development** (Automatic):
```typescript
// Detected automatically in base-http.service.ts
API_BASE_URL = 'https://localhost:32768/api/v1'
```

**Production** (via environment):
```typescript
API_BASE_URL = 'https://api.enterprise-gateway.com/api/v1'
```

---

## Verify Connectivity

### Test Backend
```bash
# In your browser or Postman:
https://localhost:32768/swagger/index.html

# Or via curl (ignore SSL cert warning in dev):
curl -k https://localhost:32768/api/v1/health
```

### Test Frontend â†’ Backend
1. Open **http://localhost:4200**
2. Open **Browser DevTools** (F12)
3. Go to **Network tab**
4. Trigger an API call (e.g., click a button that fetches data)
5. Check the request URL: should be `https://localhost:32768/api/v1/...`

---

## Environment Configuration

### .env.example
See `.env.example` in the project root for all available environment variables:
- `FRONTEND_API_BASE_URL`
- `BACKEND_PORT`
- `SQL_SERVER_CONNECTION`
- `POSTGRES_CONNECTION`
- `FIREBASE_CREDENTIALS`

---

## Troubleshooting

### Backend Port Already in Use
```bash
# Find process using port 32768
netstat -ano | findstr :32768

# Kill process (replace PID with actual process ID)
taskkill /PID <PID> /F

# Or use a different port in appsettings.json
```

### Frontend Can't Connect to Backend
1. **Ensure CORS is enabled** in Backend (`Program.cs`):
   ```csharp
   app.UseCors("AllowSpecificOrigin");
   ```
2. **Check HTTPS certificate** (dev certificates are self-signed):
   ```bash
   # Trust .NET dev certificates
   dotnet dev-certs https --trust
   ```
3. **Check Network tab** in DevTools for exact error message

### Hot Reload Not Working
```bash
# Restart Angular dev server
ng serve

# Or use file watcher
ng build --watch --configuration development
```

---

## Running Tests

### Backend Tests
```bash
cd services/api/MyEnterpriseApi.WebAPI
dotnet test
```

### Frontend Tests
```bash
cd web
ng test
```

---

## Building for Production

### Backend
```bash
cd services/api/MyEnterpriseApi.WebAPI
dotnet publish -c Release -o ./bin/Release/publish
```

### Frontend
```bash
cd web
ng build --configuration production
```

---

## Project Structure

```
EnterpriseApp/
â”œâ”€â”€ services/api/MyEnterpriseApi.WebAPI/    â† Backend (.NET)
â”œâ”€â”€ web/                                     â† Frontend (Angular)
â”œâ”€â”€ infra/                                   â† Docker configs
â”œâ”€â”€ database/                                â† DB schemas & migrations
â””â”€â”€ .env.example                             â† Environment config reference
```

---

## Next Steps

1. **[ARCHITECTURE.md](./DOCS/ARCHITECTURE.md)** - Understand system design
2. **[API.md](./DOCS/API.md)** - API specification
3. **[DEPLOYMENT.md](./DOCS/DEPLOYMENT.md)** - How to deploy to production
