# ✅ Setup Verification Checklist

Use this checklist to verify everything is working correctly.

---

## Pre-Flight Checks

- [ ] **.NET SDK installed**: Run `dotnet --version` (should be 8.0 or higher)
- [ ] **Node.js installed**: Run `node --version` (should be 18+ and `npm --version`)
- [ ] **Angular CLI**: Run `ng version`
- [ ] **Git**: Run `git status` (confirm repo initialized)

---

## Backend Setup Verification

### 1. Navigate & Check Structure
```bash
cd services\api\MyEnterpriseApi.WebAPI
```

- [ ] `MyEnterpriseApi.WebAPI.sln` exists
- [ ] `MyEnterpriseApi.WebAPI/` folder exists
- [ ] `MyEnterpriseApi.Application/` folder exists
- [ ] `MyEnterpriseApi.Core/` folder exists
- [ ] `MyEnterpriseApi.Infrastructure/` folder exists
- [ ] `appsettings.json` exists
- [ ] `appsettings.Development.json` exists

### 2. Restore & Build
```bash
dotnet restore
```

- [ ] No restore errors
- [ ] NuGet packages downloaded successfully

```bash
dotnet build
```

- [ ] Build succeeds (0 errors)
- [ ] May have warnings (ok for now)

### 3. Run Backend
```bash
dotnet run
```

- [ ] App starts without errors
- [ ] See: `Now listening on: https://localhost:32768`
- [ ] See: `Application started. Press Ctrl+C to shut down.`

### 4. Test Backend API
In browser or Postman:
```
https://localhost:32768/swagger/index.html
```

- [ ] Swagger UI loads
- [ ] Can see API endpoints
- [ ] API responds (may return 401/403 due to auth, that's ok)

**✅ Backend Verified**

---

## Frontend Setup Verification

### 1. Navigate & Check Structure
```bash
cd web
```

- [ ] `package.json` exists
- [ ] `angular.json` exists
- [ ] `src/app/` folder exists
- [ ] `src/app/core/services/base-http.service.ts` exists

### 2. Check Backend Configuration
Open `src/app/core/services/base-http.service.ts`:

```typescript
// Should contain:
protected API_BASE_URL = this.getApiBaseUrl();

private getApiBaseUrl(): string {
  const isDev = !this.isProduction();
  return isDev ? 'https://localhost:32768/api/v1' : 'https://api.enterprise-gateway.com/api/v1';
}
```

- [ ] Backend URL configured correctly
- [ ] Environment detection logic present

### 3. Install Dependencies
```bash
npm install
```

- [ ] No critical errors
- [ ] `node_modules/` folder created
- [ ] `package-lock.json` updated

### 4. Run Frontend
```bash
ng serve
```

- [ ] App compiles successfully
- [ ] See: `✔ Compiled successfully.`
- [ ] See: `✔ Built successfully.`
- [ ] See: `Application bundle generation complete.`
- [ ] See: `Local: http://localhost:4200/`

### 5. Test Frontend
In browser:
```
http://localhost:4200
```

- [ ] Page loads
- [ ] No console errors (red text)
- [ ] App renders (not blank/broken)

**✅ Frontend Verified**

---

## Frontend-Backend Connectivity Verification

### 1. Both Services Running
```bash
# Terminal 1: Backend
cd services\api\MyEnterpriseApi.WebAPI
dotnet run

# Terminal 2: Frontend  
cd web
ng serve
```

- [ ] Backend running on port 32768 ✓
- [ ] Frontend running on port 4200 ✓

### 2. Test API Call
In browser (http://localhost:4200):

1. Open **Developer Tools** (F12)
2. Go to **Network tab**
3. Perform an action that calls the API (e.g., login, fetch data)
4. Look for network request

- [ ] Request appears in Network tab
- [ ] URL shows: `https://localhost:32768/api/v1/...`
- [ ] Status is not "Failed to fetch" or "CORS error"

### 3. Check Console
In **Developer Tools** → **Console tab**:

- [ ] No red errors about CORS
- [ ] No "Cannot reach backend" messages
- [ ] No network connection refused errors

**✅ Connectivity Verified**

---

## Documentation Verification

- [ ] `QUICKSTART.md` exists and is readable
- [ ] `DEVELOPMENT.md` exists and is readable
- [ ] `SETUP_SUMMARY.md` exists and is readable
- [ ] `FOLDER_STRUCTURE.md` exists and is readable
- [ ] `.env.example` exists with config examples

**✅ Documentation Verified**

---

## Cleanup

If old folders still exist and you want to clean up:

- [ ] Delete `BACKEND/` folder (content is in `services/api/`)
- [ ] Delete `FRONTEND/` folder (content is in `web/`)

**Note**: Do this only after confirming everything works above.

---

## Final Status

If all checkboxes above are ✅, your setup is complete!

### You should be able to:

✅ Run backend independently: `dotnet run`
✅ Run frontend independently: `ng serve`
✅ Frontend automatically connects to backend
✅ Make API calls from frontend to backend
✅ Access both at: http://localhost:4200 and https://localhost:32768

---

## Troubleshooting Quick Links

- **Backend won't build?** → See `DEVELOPMENT.md` → Troubleshooting
- **Frontend won't start?** → See `DEVELOPMENT.md` → Troubleshooting
- **Can't connect?** → See `DEVELOPMENT.md` → Troubleshooting
- **Port already in use?** → See `DEVELOPMENT.md` → Troubleshooting

---

## Next Steps

1. **Verify** all items above ✅
2. **Run services** (see QUICKSTART.md)
3. **Test connectivity** (see above)
4. **Start building** your features!

---

**Congratulations!** Your enterprise application is ready. 🎉
