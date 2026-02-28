# TROUBLESHOOTING: PostgreSQL Password Authentication

## Run these commands to diagnose:

### 1. Check if .env file exists in infra folder
```cmd
cd D:\WYLD_TECH\EnterpriseApp\infra
dir .env
```

Should show `.env` file (not `.env.example`)

---

### 2. Check what password Docker is using
```cmd
docker inspect ENTERPRISEAPP-postgres | findstr POSTGRES_PASSWORD
```

This shows the ACTUAL password the container is using.

---

### 3. Check container logs for password errors
```cmd
docker-compose logs postgres | findstr -i password
```

---

### 4. Try connecting with default password
The container might be using the default password from docker-compose.yml:
- Default: `changeme123`

Try DBeaver with:
- Password: `changeme123`

---

## SOLUTION OPTIONS:

### Option A: Use Simple Password (Easiest)
1. Stop and remove container:
```cmd
docker-compose stop postgres
docker-compose rm -f postgres
docker volume rm ENTERPRISEAPP_postgres_data
```

2. Edit `.env` file, change to simple password:
```
POSTGRES_PASSWORD=postgres123
```

3. Restart:
```cmd
docker-compose up -d postgres
```

4. Connect with password: `postgres123`

---

### Option B: Set Password Explicitly
1. Stop container:
```cmd
docker-compose stop postgres
docker-compose rm -f postgres
docker volume rm ENTERPRISEAPP_postgres_data
```

2. Start with explicit environment variable:
```cmd
docker-compose up -d postgres -e POSTGRES_PASSWORD=postgres123
```

OR manually:
```cmd
docker run -d --name ENTERPRISEAPP-postgres ^
  -e POSTGRES_DB=ENTERPRISEAPP_db ^
  -e POSTGRES_USER=postgres ^
  -e POSTGRES_PASSWORD=postgres123 ^
  -p 5432:5432 ^
  postgres:16-alpine
```

---

### Option C: Connect from Command Line to Test
```cmd
docker exec -it ENTERPRISEAPP-postgres psql -U postgres -d ENTERPRISEAPP_db
```

If this works, the password issue is DBeaver-specific.
If this asks for password, try: `changeme123` or `postgres123`

---

## NEXT STEPS:

Run these commands and tell me the results:

1. `dir D:\WYLD_TECH\EnterpriseApp\infra\.env`
2. `docker inspect ENTERPRISEAPP-postgres | findstr POSTGRES_PASSWORD`
3. Try DBeaver with password: `changeme123`

Let me know what you see!
