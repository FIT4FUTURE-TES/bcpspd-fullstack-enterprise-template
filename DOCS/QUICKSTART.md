# ðŸš€ Quick Start Guide - ENTERPRISEAPP Enterprise App

## Get Running in 2 Minutes

### Terminal 1: Start Backend
```bash
cd services\api\MyEnterpriseApi.WebAPI
dotnet restore
dotnet run
```
âœ… Backend running on: **https://localhost:32768**

### Terminal 2: Start Frontend
```bash
cd web
npm install
ng serve
```
âœ… Frontend running on: **http://localhost:4200**

---

## Access Points

| Component | URL | Purpose |
|-----------|-----|---------|
| **Frontend App** | http://localhost:4200 | Your Angular application |
| **Backend API** | https://localhost:32768/api/v1 | REST API endpoints |
| **API Docs** | https://localhost:32768/swagger/index.html | Swagger UI for API testing |

---

## How They Connect

1. **Frontend** (localhost:4200) automatically calls **Backend** (localhost:32768)
2. Base URL is configured in: `web/src/app/core/services/base-http.service.ts`
3. All API calls go to: `https://localhost:32768/api/v1/{endpoint}`

---

## Troubleshooting

### Backend won't start on port 32768?
```bash
# Port might be in use, check what's using it:
netstat -ano | findstr :32768

# Or just use a different port in appsettings.Development.json
```

### Frontend can't connect to backend?
1. Make sure backend is running first âœ“
2. Check browser DevTools Network tab for actual error
3. Verify HTTPS certificate is trusted (dotnet dev-certs https --trust)

### Dependencies issues?
```bash
# Backend
cd services\api\MyEnterpriseApi.WebAPI
dotnet clean && dotnet restore

# Frontend
cd web
rm -r node_modules package-lock.json
npm install
```

---

## Full Documentation

- **[DEVELOPMENT.md](./DEVELOPMENT.md)** - Detailed setup & troubleshooting
- **[.env.example](./.env.example)** - All configuration options
- **[DOCS/ARCHITECTURE.md](./DOCS/ARCHITECTURE.md)** - System design

---

## Folder Structure

```
.
â”œâ”€â”€ services/api/MyEnterpriseApi.WebAPI/  â† Backend (.NET)
â”œâ”€â”€ web/                                   â† Frontend (Angular)
â”œâ”€â”€ infra/                                 â† Docker & deployment
â”œâ”€â”€ database/                              â† DB schemas
â””â”€â”€ DEVELOPMENT.md                         â† Full setup guide
```

---

**That's it!** You're ready to develop. Happy coding! ðŸŽ‰
