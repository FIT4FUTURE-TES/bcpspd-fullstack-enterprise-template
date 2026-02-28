# ðŸ³ DOCKER-FIRST SELF-HOSTED SETUP GUIDE
## Budget-Friendly Enterprise Architecture

**Target**: Run entire application stack on repurposed PC/laptop  
**Cost**: $0/month (100% open source)  
**Resource Requirements**: 4GB RAM minimum, 8GB recommended

---

## ðŸ“¦ COMPLETE DOCKER STACK

### Architecture Overview
```
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚                     NGINX (API Gateway)                     â”‚
â”‚                  Ports: 80, 443 (SSL)                       â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
             â”‚
     â”Œâ”€â”€â”€â”€â”€â”€â”€â”´â”€â”€â”€â”€â”€â”€â”€â”€â”
     â–¼                â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”    â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚ Frontend â”‚    â”‚ Backend  â”‚
â”‚ Angular  â”‚    â”‚ .NET API â”‚
â”‚ :4200    â”‚    â”‚ :5000    â”‚
â””â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”˜    â””â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”˜
     â”‚               â”‚
     â”‚     â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”´â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
     â”‚     â–¼                   â–¼          â–¼         â–¼
     â”‚  â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”    â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”  â”Œâ”€â”€â”€â”€â”€â”  â”Œâ”€â”€â”€â”€â”€â”€â”
     â”‚  â”‚PostgreSQLâ”‚    â”‚  MinIO   â”‚  â”‚Redisâ”‚  â”‚Jaegerâ”‚
     â”‚  â”‚  :5432   â”‚    â”‚  :9000   â”‚  â”‚:6379â”‚  â”‚:16686â”‚
     â”‚  â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜    â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜  â””â”€â”€â”€â”€â”€â”˜  â””â”€â”€â”€â”€â”€â”€â”˜
     â”‚
     â””â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
         â–¼               â–¼               â–¼            â–¼
    â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”    â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”    â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”  â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”
    â”‚Prometheus    â”‚ Grafana â”‚    â”‚  Loki   â”‚  â”‚Promtail â”‚
    â”‚  :9090  â”‚    â”‚  :3000  â”‚    â”‚  :3100  â”‚  â”‚  logs   â”‚
    â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜    â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜    â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜  â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
```

---

## ðŸš€ DOCKER COMPOSE CONFIGURATION

### File: `infra/docker-compose.yml`

```yaml
version: '3.9'

services:
  # ==================== DATABASES ====================
  
  postgres:
    image: postgres:16-alpine
    container_name: ENTERPRISEAPP-postgres
    restart: unless-stopped
    environment:
      POSTGRES_DB: ENTERPRISEAPP_db
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD:-changeme123}
      POSTGRES_HOST_AUTH_METHOD: scram-sha-256
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data
      - ../database/schemas:/docker-entrypoint-initdb.d
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres"]
      interval: 10s
      timeout: 5s
      retries: 5
    networks:
      - app-network

  redis:
    image: redis:7-alpine
    container_name: ENTERPRISEAPP-redis
    restart: unless-stopped
    command: redis-server --appendonly yes --requirepass ${REDIS_PASSWORD:-changeme456}
    ports:
      - "6379:6379"
    volumes:
      - redis_data:/data
    healthcheck:
      test: ["CMD", "redis-cli", "ping"]
      interval: 10s
      timeout: 5s
      retries: 5
    networks:
      - app-network

  # ==================== OBJECT STORAGE ====================
  
  minio:
    image: minio/minio:latest
    container_name: ENTERPRISEAPP-minio
    restart: unless-stopped
    command: server /data --console-address ":9001"
    environment:
      MINIO_ROOT_USER: ${MINIO_ROOT_USER:-minioadmin}
      MINIO_ROOT_PASSWORD: ${MINIO_ROOT_PASSWORD:-minioadmin123}
    ports:
      - "9000:9000"  # API
      - "9001:9001"  # Console
    volumes:
      - minio_data:/data
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:9000/minio/health/live"]
      interval: 30s
      timeout: 20s
      retries: 3
    networks:
      - app-network

  # ==================== BACKEND API ====================
  
  api:
    build:
      context: ../services/api
      dockerfile: Dockerfile
    container_name: ENTERPRISEAPP-api
    restart: unless-stopped
    environment:
      ASPNETCORE_ENVIRONMENT: ${ENVIRONMENT:-Development}
      ASPNETCORE_URLS: http://+:5000
      ConnectionStrings__PostgreSqlConnection: Host=postgres;Database=ENTERPRISEAPP_db;Username=postgres;Password=${POSTGRES_PASSWORD:-changeme123}
      ConnectionStrings__RedisConnection: redis:6379,password=${REDIS_PASSWORD:-changeme456}
      MinIO__Endpoint: minio:9000
      MinIO__AccessKey: ${MINIO_ROOT_USER:-minioadmin}
      MinIO__SecretKey: ${MINIO_ROOT_PASSWORD:-minioadmin123}
      MinIO__UseSsl: "false"
      Jwt__SecretKey: ${JWT_SECRET:-YourSuperSecretKeyMinimum32CharactersLong!}
      Jwt__Issuer: https://ENTERPRISEAPP-api.local
      Jwt__Audience: https://ENTERPRISEAPP-web.local
    ports:
      - "5000:5000"
    depends_on:
      postgres:
        condition: service_healthy
      redis:
        condition: service_healthy
      minio:
        condition: service_healthy
    volumes:
      - api_logs:/app/logs
    networks:
      - app-network

  # ==================== FRONTEND ====================
  
  web:
    build:
      context: ../web
      dockerfile: Dockerfile
    container_name: ENTERPRISEAPP-web
    restart: unless-stopped
    environment:
      API_BASE_URL: http://api:5000/api/v1
    ports:
      - "4200:80"
    depends_on:
      - api
    networks:
      - app-network

  # ==================== API GATEWAY ====================
  
  nginx:
    image: nginx:alpine
    container_name: ENTERPRISEAPP-nginx
    restart: unless-stopped
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - ./nginx/nginx.conf:/etc/nginx/nginx.conf:ro
      - ./nginx/ssl:/etc/nginx/ssl:ro
      - nginx_logs:/var/log/nginx
    depends_on:
      - api
      - web
    networks:
      - app-network

  # ==================== MONITORING & LOGGING ====================
  
  prometheus:
    image: prom/prometheus:latest
    container_name: ENTERPRISEAPP-prometheus
    restart: unless-stopped
    command:
      - '--config.file=/etc/prometheus/prometheus.yml'
      - '--storage.tsdb.path=/prometheus'
      - '--storage.tsdb.retention.time=30d'
    ports:
      - "9090:9090"
    volumes:
      - ./prometheus/prometheus.yml:/etc/prometheus/prometheus.yml:ro
      - prometheus_data:/prometheus
    networks:
      - app-network

  grafana:
    image: grafana/grafana:latest
    container_name: ENTERPRISEAPP-grafana
    restart: unless-stopped
    environment:
      GF_SECURITY_ADMIN_USER: ${GRAFANA_USER:-admin}
      GF_SECURITY_ADMIN_PASSWORD: ${GRAFANA_PASSWORD:-admin123}
      GF_USERS_ALLOW_SIGN_UP: "false"
    ports:
      - "3000:3000"
    volumes:
      - grafana_data:/var/lib/grafana
      - ./grafana/provisioning:/etc/grafana/provisioning:ro
    depends_on:
      - prometheus
      - loki
    networks:
      - app-network

  loki:
    image: grafana/loki:latest
    container_name: ENTERPRISEAPP-loki
    restart: unless-stopped
    command: -config.file=/etc/loki/loki-config.yml
    ports:
      - "3100:3100"
    volumes:
      - ./loki/loki-config.yml:/etc/loki/loki-config.yml:ro
      - loki_data:/loki
    networks:
      - app-network

  promtail:
    image: grafana/promtail:latest
    container_name: ENTERPRISEAPP-promtail
    restart: unless-stopped
    command: -config.file=/etc/promtail/promtail-config.yml
    volumes:
      - ./promtail/promtail-config.yml:/etc/promtail/promtail-config.yml:ro
      - api_logs:/var/log/api:ro
      - nginx_logs:/var/log/nginx:ro
      - /var/lib/docker/containers:/var/lib/docker/containers:ro
    depends_on:
      - loki
    networks:
      - app-network

  jaeger:
    image: jaegertracing/all-in-one:latest
    container_name: ENTERPRISEAPP-jaeger
    restart: unless-stopped
    environment:
      COLLECTOR_OTLP_ENABLED: "true"
    ports:
      - "6831:6831/udp"  # Accept jaeger.thrift over Compact thrift protocol
      - "16686:16686"     # Serve frontend
      - "4317:4317"       # OpenTelemetry gRPC
      - "4318:4318"       # OpenTelemetry HTTP
    networks:
      - app-network

# ==================== VOLUMES ====================

volumes:
  postgres_data:
    driver: local
  redis_data:
    driver: local
  minio_data:
    driver: local
  prometheus_data:
    driver: local
  grafana_data:
    driver: local
  loki_data:
    driver: local
  api_logs:
    driver: local
  nginx_logs:
    driver: local

# ==================== NETWORKS ====================

networks:
  app-network:
    driver: bridge
    ipam:
      config:
        - subnet: 172.20.0.0/16
```

---

## ðŸ“ CONFIGURATION FILES

### 1. Environment Variables (`.env` file)
Create `infra/.env`:

```bash
# Database
POSTGRES_PASSWORD=YourStrongPassword123!
REDIS_PASSWORD=YourRedisPassword456!

# MinIO (S3-compatible storage)
MINIO_ROOT_USER=admin
MINIO_ROOT_PASSWORD=AdminPassword789!

# JWT Security
JWT_SECRET=YourJWTSecretKeyMustBeAtLeast32CharactersLongForHS256!

# Monitoring
GRAFANA_USER=admin
GRAFANA_PASSWORD=GrafanaPass123!

# Environment
ENVIRONMENT=Production
```

### 2. NGINX Configuration
Create `infra/nginx/nginx.conf`:

```nginx
events {
    worker_connections 1024;
}

http {
    upstream api {
        server api:5000;
    }

    upstream web {
        server web:80;
    }

    # Rate limiting
    limit_req_zone $binary_remote_addr zone=api_limit:10m rate=100r/m;
    limit_req_zone $binary_remote_addr zone=web_limit:10m rate=200r/m;

    server {
        listen 80;
        server_name localhost;

        # Security headers
        add_header X-Frame-Options "SAMEORIGIN" always;
        add_header X-Content-Type-Options "nosniff" always;
        add_header X-XSS-Protection "1; mode=block" always;

        # API routes
        location /api/ {
            limit_req zone=api_limit burst=20 nodelay;
            proxy_pass http://api/api/;
            proxy_http_version 1.1;
            proxy_set_header Upgrade $http_upgrade;
            proxy_set_header Connection keep-alive;
            proxy_set_header Host $host;
            proxy_cache_bypass $http_upgrade;
            proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
            proxy_set_header X-Forwarded-Proto $scheme;
            proxy_set_header X-Real-IP $remote_addr;
        }

        # Frontend routes
        location / {
            limit_req zone=web_limit burst=50 nodelay;
            proxy_pass http://web/;
            proxy_http_version 1.1;
            proxy_set_header Upgrade $http_upgrade;
            proxy_set_header Connection keep-alive;
            proxy_set_header Host $host;
            proxy_cache_bypass $http_upgrade;
        }

        # Health check endpoint
        location /health {
            access_log off;
            return 200 "healthy\n";
            add_header Content-Type text/plain;
        }
    }
}
```

### 3. Prometheus Configuration
Create `infra/prometheus/prometheus.yml`:

```yaml
global:
  scrape_interval: 15s
  evaluation_interval: 15s

scrape_configs:
  - job_name: 'prometheus'
    static_configs:
      - targets: ['localhost:9090']

  - job_name: 'dotnet-api'
    static_configs:
      - targets: ['api:5000']
    metrics_path: '/metrics'

  - job_name: 'postgres'
    static_configs:
      - targets: ['postgres:5432']

  - job_name: 'redis'
    static_configs:
      - targets: ['redis:6379']

  - job_name: 'minio'
    static_configs:
      - targets: ['minio:9000']
```

### 4. Loki Configuration
Create `infra/loki/loki-config.yml`:

```yaml
auth_enabled: false

server:
  http_listen_port: 3100

ingester:
  lifecycler:
    address: 127.0.0.1
    ring:
      kvstore:
        store: inmemory
      replication_factor: 1
  chunk_idle_period: 15m
  chunk_retain_period: 30s

schema_config:
  configs:
    - from: 2024-01-01
      store: boltdb
      object_store: filesystem
      schema: v11
      index:
        prefix: index_
        period: 168h

storage_config:
  boltdb:
    directory: /loki/index
  filesystem:
    directory: /loki/chunks

limits_config:
  enforce_metric_name: false
  reject_old_samples: true
  reject_old_samples_max_age: 168h
  retention_period: 720h  # 30 days

chunk_store_config:
  max_look_back_period: 720h

table_manager:
  retention_deletes_enabled: true
  retention_period: 720h
```

### 5. Promtail Configuration
Create `infra/promtail/promtail-config.yml`:

```yaml
server:
  http_listen_port: 9080
  grpc_listen_port: 0

positions:
  filename: /tmp/positions.yaml

clients:
  - url: http://loki:3100/loki/api/v1/push

scrape_configs:
  - job_name: api-logs
    static_configs:
      - targets:
          - localhost
        labels:
          job: api
          __path__: /var/log/api/*.log

  - job_name: nginx-logs
    static_configs:
      - targets:
          - localhost
        labels:
          job: nginx
          __path__: /var/log/nginx/*.log

  - job_name: docker-logs
    docker_sd_configs:
      - host: unix:///var/run/docker.sock
        refresh_interval: 5s
    relabel_configs:
      - source_labels: ['__meta_docker_container_name']
        regex: '/(.*)'
        target_label: 'container'
```

---

## ðŸš€ QUICK START COMMANDS

### Initial Setup
```bash
# 1. Navigate to infra folder
cd D:\WYLD_TECH\EnterpriseApp\infra

# 2. Create .env file (use template above)
# Edit .env with your secure passwords

# 3. Pull all images (one-time, ~2GB download)
docker-compose pull

# 4. Build custom images (API + Frontend)
docker-compose build

# 5. Start all services
docker-compose up -d

# 6. Check status
docker-compose ps

# 7. View logs
docker-compose logs -f
```

### Daily Operations
```bash
# Start all services
docker-compose up -d

# Stop all services
docker-compose down

# Restart a specific service
docker-compose restart api

# View logs for specific service
docker-compose logs -f api

# Check resource usage
docker stats

# Clean up (removes containers, keeps data)
docker-compose down

# Nuclear clean (removes everything including volumes)
docker-compose down -v
```

### Database Operations
```bash
# Access PostgreSQL
docker exec -it ENTERPRISEAPP-postgres psql -U postgres -d ENTERPRISEAPP_db

# Backup database
docker exec ENTERPRISEAPP-postgres pg_dump -U postgres ENTERPRISEAPP_db > backup.sql

# Restore database
cat backup.sql | docker exec -i ENTERPRISEAPP-postgres psql -U postgres ENTERPRISEAPP_db

# Access Redis CLI
docker exec -it ENTERPRISEAPP-redis redis-cli -a changeme456
```

---

## ðŸ”§ LINUX SERVER SETUP (Ubuntu 22.04 LTS)

### 1. Install Ubuntu Server
```bash
# Download: https://ubuntu.com/download/server
# Use USB boot drive (Rufus on Windows)
# Install with minimal packages
# Enable SSH during installation
```

### 2. Initial Server Configuration
```bash
# Update system
sudo apt update && sudo apt upgrade -y

# Install essential tools
sudo apt install -y git curl wget vim htop net-tools ufw

# Configure firewall
sudo ufw allow 22/tcp    # SSH
sudo ufw allow 80/tcp    # HTTP
sudo ufw allow 443/tcp   # HTTPS
sudo ufw enable

# Create non-root user
sudo adduser ENTERPRISEAPP
sudo usermod -aG sudo ENTERPRISEAPP
```

### 3. Install Docker & Docker Compose
```bash
# Install Docker
curl -fsSL https://get.docker.com -o get-docker.sh
sudo sh get-docker.sh

# Add user to docker group
sudo usermod -aG docker $USER
newgrp docker

# Install Docker Compose
sudo apt install docker-compose-plugin

# Verify installation
docker --version
docker compose version
```

### 4. Clone Repository & Deploy
```bash
# Clone repository
git clone https://github.com/yourusername/EnterpriseApp.git
cd EnterpriseApp/infra

# Copy environment template
cp .env.example .env
nano .env  # Edit with secure passwords

# Start services
docker compose up -d

# Check logs
docker compose logs -f
```

### 5. Configure Domain & SSL (Optional - Free)
```bash
# Install Certbot
sudo apt install certbot python3-certbot-nginx

# Get SSL certificate (if you have a domain)
sudo certbot --nginx -d yourdomain.com

# Auto-renewal is configured automatically

# Alternative: Use DynamicDNS (free)
# Services: DuckDNS, No-IP, FreeDNS
```

### 6. Setup Automatic Backups
```bash
# Create backup script
cat > ~/backup.sh << 'EOF'
#!/bin/bash
BACKUP_DIR="/home/ENTERPRISEAPP/backups"
DATE=$(date +%Y%m%d_%H%M%S)

mkdir -p $BACKUP_DIR

# Backup PostgreSQL
docker exec ENTERPRISEAPP-postgres pg_dump -U postgres ENTERPRISEAPP_db | gzip > $BACKUP_DIR/db_$DATE.sql.gz

# Backup MinIO data
docker exec ENTERPRISEAPP-minio tar czf - /data > $BACKUP_DIR/minio_$DATE.tar.gz

# Delete backups older than 30 days
find $BACKUP_DIR -name "*.gz" -mtime +30 -delete
EOF

chmod +x ~/backup.sh

# Add to crontab (runs daily at 2 AM)
crontab -e
# Add: 0 2 * * * /home/ENTERPRISEAPP/backup.sh
```

---

## ðŸ“Š RESOURCE MONITORING

### Access Monitoring Dashboards
- **Grafana**: http://localhost:3000 (admin/admin123)
- **Prometheus**: http://localhost:9090
- **Jaeger**: http://localhost:16686
- **MinIO Console**: http://localhost:9001

### System Monitoring Commands
```bash
# Docker resource usage
docker stats

# System resources
htop

# Disk usage
df -h

# Check logs
docker compose logs -f --tail=100 api
```

---

## ðŸ”’ SECURITY CHECKLIST

- [ ] Change all default passwords in .env file
- [ ] Enable UFW firewall (Ubuntu)
- [ ] Configure fail2ban for SSH brute-force protection
- [ ] Set up automatic security updates
- [ ] Use strong JWT secret (min 32 characters)
- [ ] Enable HTTPS with Let's Encrypt
- [ ] Regular backups (automated)
- [ ] Monitor Grafana alerts
- [ ] Keep Docker images updated

---

## ðŸ’° COST ANALYSIS

### Current Setup (Self-Hosted)
- **Hardware**: Old PC/laptop (already owned) = $0
- **Software**: 100% open source = $0
- **Domain**: Optional, ~$10/year
- **Electricity**: ~$10-20/month (depends on power costs)
- **TOTAL**: $0-30/month

### Future Migration Options
1. **Afrihost VPS (South Africa)**:
   - 2GB RAM, 50GB SSD: ~R150/month ($8)
   - 4GB RAM, 100GB SSD: ~R300/month ($16)

2. **Hetzner (Europe, good latency to SA)**:
   - CX21 (2 vCPU, 4GB RAM): â‚¬5.83/month
   - CX31 (2 vCPU, 8GB RAM): â‚¬11.59/month

3. **DigitalOcean Droplets**:
   - Basic (2GB RAM): $12/month
   - Standard (4GB RAM): $24/month

**Migration Path**: Docker Compose works identically on VPS, just `git pull` and `docker compose up`!

---

## ðŸŽ¯ TESTING CI/CD LOCALLY

### GitHub Actions Local Testing
```bash
# Install act (GitHub Actions local runner)
curl https://raw.githubusercontent.com/nektos/act/master/install.sh | sudo bash

# Run workflows locally
cd D:\WYLD_TECH\EnterpriseApp
act push  # Simulates push event

# Test specific workflow
act -W .github/workflows/backend-build.yml
```

### Local CI/CD Pipeline
```bash
# Simulate full CI/CD
docker compose -f docker-compose.ci.yml up --build --abort-on-container-exit

# This will:
# 1. Build images
# 2. Run tests
# 3. Create artifacts
# 4. Generate reports
```

---

## ðŸ“š TROUBLESHOOTING

### Service won't start
```bash
# Check logs
docker compose logs service-name

# Check disk space
df -h

# Check memory
free -h

# Restart service
docker compose restart service-name
```

### Database connection issues
```bash
# Verify PostgreSQL is running
docker exec ENTERPRISEAPP-postgres pg_isready

# Check connection string in API
docker compose logs api | grep -i connection
```

### Out of memory
```bash
# Check memory usage
docker stats

# Reduce services (disable monitoring temporarily)
docker compose stop grafana prometheus jaeger

# Or add swap space (Linux)
sudo fallocate -l 4G /swapfile
sudo chmod 600 /swapfile
sudo mkswap /swapfile
sudo swapon /swapfile
```

---

**Next Steps**: Ready to implement this? I can help you:
1. Create the actual Docker Compose files in your infra folder
2. Write the Dockerfiles for API and Frontend
3. Set up the NGINX configuration
4. Configure monitoring dashboards
5. Help with Linux server installation

What would you like to tackle first?
