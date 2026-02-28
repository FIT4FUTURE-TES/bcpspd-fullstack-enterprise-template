# ========================================
# PATH A: INFRASTRUCTURE FIRST - TESTING GUIDE
# ========================================

## STEP 1: Run Setup Script (2 minutes)

1. Open File Explorer
2. Navigate to: D:\WYLD_TECH\EnterpriseApp
3. Double-click: setup-infra.bat
4. Wait for it to complete
5. Press any key when prompted

This creates all necessary folders and copies .env.example to .env

## STEP 2: Edit Environment Variables (3 minutes)

1. Open: D:\WYLD_TECH\EnterpriseApp\infra\.env
2. Change ONLY these passwords (leave everything else):

```
POSTGRES_PASSWORD=YourSecurePassword123!
REDIS_PASSWORD=YourRedisPassword456!
MINIO_ROOT_PASSWORD=YourMinioPassword789!
JWT_SECRET=YourJWTSecretMustBeAtLeast32CharactersLongForSecurity!
GRAFANA_PASSWORD=YourGrafanaPassword123!
```

3. Save and close

## STEP 3: Verify Docker Desktop (1 minute)

1. Check Docker Desktop is running (whale icon in system tray)
2. Right-click whale icon â†’ Dashboard
3. Verify Docker is running (green indicator)

If not installed:
- Download: https://www.docker.com/products/docker-desktop/
- Install and restart computer
- Configure: Settings â†’ Resources â†’ Memory â†’ 4-6GB

## STEP 4: Start Database Containers (3 minutes)

1. Open Command Prompt or PowerShell
2. Run these commands:

```cmd
cd D:\WYLD_TECH\EnterpriseApp\infra
docker-compose up -d postgres redis minio
```

3. Wait 30-60 seconds for containers to start and become healthy

## STEP 5: Check Container Status (1 minute)

```cmd
docker-compose ps
```

You should see:
```
NAME                STATUS              PORTS
ENTERPRISEAPP-postgres     Up (healthy)        0.0.0.0:5432->5432/tcp
ENTERPRISEAPP-redis        Up (healthy)        0.0.0.0:6379->6379/tcp
ENTERPRISEAPP-minio        Up (healthy)        0.0.0.0:9000-9001->9000-9001/tcp
```

If status shows "starting", wait another 30 seconds and check again.

## STEP 6: Test PostgreSQL (2 minutes)

```cmd
docker exec -it ENTERPRISEAPP-postgres psql -U postgres -d ENTERPRISEAPP_db
```

You should see:
```
psql (16.x)
Type "help" for help.

ENTERPRISEAPP_db=#
```

Now type:
```sql
\dt
```

Expected output: "Did not find any relations."
This is CORRECT - the database exists but has no tables yet!

Type: `\q` to exit

## STEP 7: Test Redis (1 minute)

```cmd
docker exec -it ENTERPRISEAPP-redis redis-cli -a YourRedisPassword456!
```

Replace `YourRedisPassword456!` with your actual password from .env

You should see:
```
127.0.0.1:6379>
```

Type: `PING`
Expected response: `PONG`

Type: `exit` to quit

## STEP 8: Test MinIO (1 minute)

1. Open browser
2. Go to: http://localhost:9001
3. Login with:
   - Username: admin
   - Password: (your MINIO_ROOT_PASSWORD from .env)

You should see the MinIO console with no buckets (empty - that's correct!)

## STEP 9: View Container Logs (Optional)

```cmd
# View all logs
docker-compose logs

# View specific service logs
docker-compose logs postgres
docker-compose logs redis
docker-compose logs minio

# Follow logs in real-time (Ctrl+C to stop)
docker-compose logs -f postgres
```

## STEP 10: Check Resource Usage (Optional)

```cmd
docker stats
```

This shows CPU, Memory, Network usage for each container.
Press Ctrl+C to stop monitoring.

---

## âœ… SUCCESS CRITERIA

If all these work, you've successfully completed Infrastructure Testing! âœ…

- [x] PostgreSQL is running and accessible (empty database)
- [x] Redis is running and responding to PING
- [x] MinIO is running and console is accessible
- [x] All containers show "healthy" status

---

## ðŸŽ¯ NEXT STEP

Once confirmed working, tell me and we'll move to:

**STEP 11: Design Database Schema**
- Create Users, Roles, Permissions tables
- Define relationships
- Create EF Core entities
- Generate migrations

---

## ðŸ†˜ TROUBLESHOOTING

### "Port already in use"
```cmd
# Find what's using port 5432 (PostgreSQL)
netstat -ano | findstr :5432

# Either:
# A) Stop the conflicting service
# B) Change port in .env (POSTGRES_EXTERNAL_PORT=5433)
```

### "Docker daemon not running"
- Start Docker Desktop
- Wait for green indicator (bottom-left)
- Try again

### "Container exits immediately"
```cmd
# Check logs for errors
docker-compose logs postgres

# Common fix: Remove old volumes and restart
docker-compose down -v
docker-compose up -d postgres redis minio
```

### "Cannot connect to PostgreSQL"
```cmd
# Wait longer (can take up to 60 seconds)
docker-compose ps

# If still not healthy, check logs:
docker-compose logs postgres
```

---

## ðŸ“ VERIFICATION CHECKLIST

Before proceeding to database schema design:

- [ ] setup-infra.bat completed successfully
- [ ] .env file edited with secure passwords
- [ ] Docker Desktop is running
- [ ] All 3 containers started: `docker-compose up -d postgres redis minio`
- [ ] All containers show "healthy": `docker-compose ps`
- [ ] PostgreSQL connection works (empty database is OK)
- [ ] Redis responds to PING
- [ ] MinIO console accessible

**Once all checkboxes are ticked, you're ready for database schema design!** ðŸš€
