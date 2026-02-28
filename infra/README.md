# ==========================================
# ENTERPRISEAPP Infrastructure - Quick Start Guide
# ==========================================

## Prerequisites
1. Docker Desktop for Windows installed
2. Git installed
3. At least 4GB RAM allocated to Docker

## Quick Start (5 minutes)

### Step 1: Setup Environment
```bash
# Run the setup script
setup-infra.bat

# Edit the .env file with secure passwords
notepad infra\.env
```

### Step 2: Start Core Services (Databases Only)
```bash
cd infra
docker-compose up -d postgres redis minio
```

Wait 30 seconds, then verify:
```bash
docker-compose ps
```

All services should show "healthy" or "running".

### Step 3: Test Database Connections

**PostgreSQL**:
```bash
docker exec -it ENTERPRISEAPP-postgres psql -U postgres -d ENTERPRISEAPP_db
# Type \l to list databases
# Type \q to exit
```

**Redis**:
```bash
docker exec -it ENTERPRISEAPP-redis redis-cli -a changeme456
# Type PING (should return PONG)
# Type exit to quit
```

**MinIO**:
Open browser: http://localhost:9001
Login: minioadmin / minioadmin123

### Step 4: Build and Start API + Frontend
```bash
# Build custom images (takes 5-10 minutes first time)
docker-compose build api web

# Start all services
docker-compose up -d
```

### Step 5: Verify Everything Works
```bash
# Check all containers are running
docker-compose ps

# View logs
docker-compose logs -f api
```

### Step 6: Access Applications

| Service | URL | Credentials |
|---------|-----|-------------|
| **Frontend** | http://localhost:4200 | - |
| **API Swagger** | http://localhost:5000/swagger | - |
| **Grafana** | http://localhost:3000 | admin / admin123 |
| **Prometheus** | http://localhost:9090 | - |
| **MinIO Console** | http://localhost:9001 | minioadmin / minioadmin123 |
| **Jaeger UI** | http://localhost:16686 | - |

## Common Commands

```bash
# Start all services
docker-compose up -d

# Stop all services
docker-compose down

# View all logs
docker-compose logs -f

# View specific service logs
docker-compose logs -f api

# Restart a service
docker-compose restart api

# Rebuild a service
docker-compose build --no-cache api
docker-compose up -d api

# Check resource usage
docker stats

# Clean up (CAREFUL: removes volumes!)
docker-compose down -v
```

## Troubleshooting

### Port already in use
```bash
# Check what's using the port (e.g., 5432)
netstat -ano | findstr :5432

# Stop the service or change port in .env file
```

### Service won't start
```bash
# Check logs
docker-compose logs service-name

# Check disk space
docker system df

# Clean up unused resources
docker system prune -a
```

### Database connection failed
```bash
# Ensure database is healthy
docker-compose ps postgres

# Check logs
docker-compose logs postgres

# Restart database
docker-compose restart postgres
```

## Next Steps

1. **Week 1, Day 3**: Implement JWT authentication
2. **Week 1, Day 4**: Create database schema (Users, Roles, Permissions)
3. **Week 2, Day 1**: Add authentication endpoints
4. **Week 2, Day 2**: Create login UI

See `implementation-timeline.md` in session folder for complete roadmap.

## Need Help?

Check the session documentation:
- `enterprise-architecture-analysis.md` - Technical deep-dive
- `docker-setup-guide.md` - Detailed Docker guide
- `implementation-timeline.md` - Week-by-week plan
