# 📅 REVISED IMPLEMENTATION TIMELINE
## Budget-Constrained Docker-First Approach

**Duration**: 6-8 weeks  
**Budget**: $0/month (self-hosted)  
**Target**: Production-ready on repurposed hardware

---

## 🎯 IMPLEMENTATION STRATEGY

### Core Principle: "Infrastructure First, Features Second"
Build the complete Docker infrastructure before coding features. This ensures:
- ✅ CI/CD testing works from day one
- ✅ Scalability is baked in
- ✅ Cloud migration is just config changes
- ✅ Development = Production (no surprises)

---

## WEEK 1: DOCKER INFRASTRUCTURE & DATABASES

### Day 1-2: Docker Environment Setup
**Goal**: Complete Docker stack running locally

- [ ] **Docker Setup** (Windows Development Machine)
  - [ ] Install Docker Desktop for Windows
  - [ ] Enable WSL 2 backend
  - [ ] Allocate 4-6GB RAM to Docker
  - [ ] Test with `docker run hello-world`

- [ ] **Repository Structure**
  - [ ] Create `infra/docker-compose.yml`
  - [ ] Create `infra/.env.example` template
  - [ ] Create `infra/.env` with secure passwords (gitignored)
  - [ ] Create config folders: `nginx/`, `prometheus/`, `loki/`, `grafana/`

- [ ] **Database Containers**
  - [ ] PostgreSQL 16 Alpine container
  - [ ] Redis 7 Alpine container
  - [ ] MinIO for S3-compatible storage
  - [ ] Test connections from host machine

**Deliverable**: `docker-compose up` starts all databases  
**Time**: 8-12 hours

---

### Day 3-4: Backend Containerization
**Goal**: API running in Docker, connected to databases

- [ ] **Dockerfile for .NET API**
  - [ ] Multi-stage build (build → publish → runtime)
  - [ ] Use `mcr.microsoft.com/dotnet/sdk:8.0-alpine`
  - [ ] Optimize layer caching
  - [ ] Healthcheck endpoint

- [ ] **Database Connection**
  - [ ] Update appsettings.json for Docker networking
  - [ ] Connection string uses container names (postgres, redis)
  - [ ] Test Entity Framework migrations in container

- [ ] **MinIO Integration**
  - [ ] Add Minio.AspNetCore NuGet package
  - [ ] Configure S3-compatible client
  - [ ] Test file upload/download

**Deliverable**: API container talks to all databases  
**Time**: 10-14 hours

---

### Day 5: Frontend Containerization
**Goal**: Angular app in Docker, talking to API

- [ ] **Dockerfile for Angular**
  - [ ] Multi-stage build (node build → nginx runtime)
  - [ ] Use `node:21-alpine` for build
  - [ ] Use `nginx:alpine` for serving
  - [ ] Custom nginx.conf for SPA routing

- [ ] **Environment Configuration**
  - [ ] API URL reads from environment variable
  - [ ] Build-time vs runtime config strategy
  - [ ] Test hot reload (optional dev setup)

**Deliverable**: Frontend container loads in browser  
**Time**: 6-8 hours

---

### Day 6-7: API Gateway & Networking
**Goal**: Complete service mesh with NGINX

- [ ] **NGINX Container**
  - [ ] Reverse proxy configuration
  - [ ] Route `/api/*` → backend
  - [ ] Route `/*` → frontend
  - [ ] Rate limiting rules
  - [ ] Security headers

- [ ] **Docker Networking**
  - [ ] Custom bridge network
  - [ ] Internal vs external ports
  - [ ] Service discovery (container names as DNS)

- [ ] **Testing**
  - [ ] Access via http://localhost (through NGINX)
  - [ ] API calls work from frontend
  - [ ] No CORS issues
  - [ ] Rate limiting works

**Deliverable**: Full stack accessible via http://localhost  
**Time**: 8-10 hours

---

## WEEK 2: MONITORING & SECURITY FOUNDATION

### Day 8-9: Observability Stack
**Goal**: Complete monitoring and logging

- [ ] **Prometheus + Grafana**
  - [ ] Prometheus container scraping API metrics
  - [ ] Add `prometheus-net` to .NET API
  - [ ] Grafana container with datasources
  - [ ] Import pre-built dashboards (Docker, .NET)

- [ ] **Loki + Promtail**
  - [ ] Loki for log aggregation
  - [ ] Promtail scraping Docker logs
  - [ ] Structured logging in API (Serilog)
  - [ ] Log queries in Grafana

- [ ] **Jaeger Tracing**
  - [ ] Jaeger all-in-one container
  - [ ] OpenTelemetry SDK in .NET
  - [ ] Trace context propagation
  - [ ] View traces in Jaeger UI

**Deliverable**: Full observability dashboard  
**Time**: 10-12 hours

---

### Day 10-12: Authentication & Authorization
**Goal**: Complete JWT + RBAC system

- [ ] **JWT Implementation**
  - [ ] Install Microsoft.AspNetCore.Authentication.JwtBearer
  - [ ] Token generation service (Access + Refresh)
  - [ ] Token validation middleware
  - [ ] Refresh token endpoint
  - [ ] Store refresh tokens in PostgreSQL

- [ ] **Database Schema**
  - [ ] Users table
  - [ ] Roles table
  - [ ] UserRoles junction table
  - [ ] Permissions table
  - [ ] RolePermissions junction table
  - [ ] RefreshTokens table
  - [ ] AuditLogs table

- [ ] **EF Core Migrations**
  - [ ] Initial migration: 001_CreateIdentityTables
  - [ ] Seed migration: 002_SeedDefaultRoles
  - [ ] Run migrations in Docker on startup

- [ ] **API Endpoints**
  - [ ] POST /api/v1/auth/register
  - [ ] POST /api/v1/auth/login
  - [ ] POST /api/v1/auth/refresh
  - [ ] POST /api/v1/auth/logout
  - [ ] GET /api/v1/auth/me (current user)

- [ ] **Authorization Attributes**
  - [ ] `[Authorize]` attribute working
  - [ ] `[Authorize(Roles = "Admin")]`
  - [ ] Custom policy-based authorization
  - [ ] Permission-based authorization

**Deliverable**: Working authentication system  
**Time**: 16-20 hours

---

### Day 13-14: API Security Hardening
**Goal**: Production-ready security

- [ ] **Input Validation**
  - [ ] FluentValidation on all DTOs
  - [ ] Model binding validation
  - [ ] SQL injection prevention (parameterized queries)
  - [ ] XSS prevention (output encoding)

- [ ] **Rate Limiting**
  - [ ] AspNetCoreRateLimit middleware
  - [ ] Redis-backed distributed limiting
  - [ ] Different limits: per-user, per-IP, per-endpoint

- [ ] **Security Headers**
  - [ ] Helmet-style middleware
  - [ ] HSTS, CSP, X-Frame-Options, etc.
  - [ ] CORS configured properly

- [ ] **Secrets Management**
  - [ ] All secrets in .env file
  - [ ] Docker secrets for production
  - [ ] No secrets in code or appsettings.json

**Deliverable**: OWASP Top 10 protections implemented  
**Time**: 10-12 hours

---

## WEEK 3: FILE STORAGE & CI/CD PIPELINE

### Day 15-16: File Upload System
**Goal**: Complete document management

- [ ] **MinIO Service Layer**
  - [ ] Upload service (single file)
  - [ ] Upload service (chunked, large files)
  - [ ] Download service (presigned URLs)
  - [ ] Delete service

- [ ] **File Validation**
  - [ ] MIME type whitelist
  - [ ] File size limits
  - [ ] Filename sanitization
  - [ ] Virus scanning (ClamAV container - optional)

- [ ] **API Endpoints**
  - [ ] POST /api/v1/files/upload
  - [ ] GET /api/v1/files/{id}
  - [ ] DELETE /api/v1/files/{id}
  - [ ] GET /api/v1/files/{id}/download

- [ ] **Database Schema**
  - [ ] Documents table (metadata)
  - [ ] DocumentVersions table
  - [ ] Link documents to MinIO object keys

**Deliverable**: File upload/download working  
**Time**: 12-14 hours

---

### Day 17-19: CI/CD Pipeline (GitHub Actions)
**Goal**: Automated testing and deployment

- [ ] **Backend CI Workflow**
  ```yaml
  name: Backend CI
  on: [push, pull_request]
  jobs:
    build:
      - Checkout code
      - Setup .NET 8
      - Restore dependencies
      - Build solution
      - Run unit tests
      - Code coverage report
      - Build Docker image
      - Push to Docker Hub (on main branch)
  ```

- [ ] **Frontend CI Workflow**
  ```yaml
  name: Frontend CI
  on: [push, pull_request]
  jobs:
    build:
      - Checkout code
      - Setup Node.js 21
      - npm install
      - ESLint + Prettier
      - Build Angular app
      - Run tests (Karma)
      - Build Docker image
      - Push to Docker Hub (on main branch)
  ```

- [ ] **Docker Compose CI**
  - [ ] Test workflow: spin up entire stack
  - [ ] Run integration tests
  - [ ] Smoke tests (health checks)
  - [ ] Teardown

- [ ] **Quality Gates**
  - [ ] All tests must pass
  - [ ] Code coverage > 80%
  - [ ] No linting errors
  - [ ] Docker builds successfully

**Deliverable**: Automated CI on every push  
**Time**: 14-16 hours

---

### Day 20-21: Testing Infrastructure
**Goal**: Comprehensive test suite

- [ ] **Backend Unit Tests**
  - [ ] xUnit test project
  - [ ] Test: AuthService (JWT generation)
  - [ ] Test: UserService (CRUD)
  - [ ] Test: FileService (upload/download)
  - [ ] Mock: DbContext, MinIO, Redis

- [ ] **Backend Integration Tests**
  - [ ] WebApplicationFactory setup
  - [ ] Test database (Testcontainers or in-memory)
  - [ ] API endpoint tests
  - [ ] Authentication flow tests

- [ ] **Frontend Unit Tests**
  - [ ] Jasmine/Karma setup (already configured)
  - [ ] Component tests
  - [ ] Service tests (HTTP mocks)

- [ ] **E2E Tests (Cypress)**
  - [ ] Install Cypress
  - [ ] Test: User registration
  - [ ] Test: Login flow
  - [ ] Test: File upload
  - [ ] Run in CI pipeline

**Deliverable**: 80%+ code coverage  
**Time**: 12-16 hours

---

## WEEK 4: FRONTEND FEATURES & UX

### Day 22-24: Authentication UI
**Goal**: Complete auth pages

- [ ] **Login Page**
  - [ ] Email/password form (reactive forms)
  - [ ] Validation (email format, min length)
  - [ ] "Remember me" checkbox
  - [ ] Error handling (invalid credentials)
  - [ ] Loading spinner
  - [ ] Redirect to dashboard on success

- [ ] **Registration Page**
  - [ ] Form with validation
  - [ ] Password strength indicator
  - [ ] Confirm password field
  - [ ] Terms of service checkbox
  - [ ] Success message

- [ ] **Password Reset Flow**
  - [ ] Forgot password page
  - [ ] Email sent confirmation
  - [ ] Reset password page (with token)

- [ ] **Profile Management**
  - [ ] View profile
  - [ ] Edit profile (name, email)
  - [ ] Change password
  - [ ] Upload avatar (to MinIO)

**Deliverable**: Complete auth UI  
**Time**: 14-16 hours

---

### Day 25-26: Role-Based UI
**Goal**: Dynamic UI based on permissions

- [ ] **Auth Guard**
  - [ ] Route guard (CanActivate)
  - [ ] Check JWT token
  - [ ] Redirect to login if not authenticated

- [ ] **Role Guard**
  - [ ] Admin-only routes
  - [ ] Permission-based route access

- [ ] **Navigation**
  - [ ] Dynamic menu based on roles
  - [ ] Show/hide features by permission
  - [ ] Breadcrumb navigation

- [ ] **Unauthorized Handling**
  - [ ] 401 redirect to login
  - [ ] 403 forbidden page
  - [ ] Error messages

**Deliverable**: RBAC in UI  
**Time**: 10-12 hours

---

### Day 27-28: File Management UI
**Goal**: Upload and manage documents

- [ ] **File Upload Component**
  - [ ] Drag-and-drop zone
  - [ ] File selection dialog
  - [ ] Upload progress bar
  - [ ] Multiple file upload
  - [ ] File preview (images)

- [ ] **File List Component**
  - [ ] Table/grid view
  - [ ] File metadata (name, size, date)
  - [ ] Download button
  - [ ] Delete button (with confirmation)
  - [ ] Pagination

- [ ] **File Viewer**
  - [ ] Image viewer
  - [ ] PDF viewer (ng2-pdf-viewer)
  - [ ] Video player (HTML5)

**Deliverable**: Complete file management  
**Time**: 12-14 hours

---

## WEEK 5-6: DATA MIGRATION & LEGACY INTEGRATION

### Day 29-33: Google Sheets Migration
**Goal**: Import data from Google Sheets

- [ ] **Google Sheets API Setup**
  - [ ] Create Google Cloud project
  - [ ] Enable Sheets API
  - [ ] OAuth2 credentials
  - [ ] Service account for automation

- [ ] **Data Extraction**
  - [ ] Connect to Google Sheets
  - [ ] Read all sheets in workbook
  - [ ] Parse data (handle merged cells, formulas)
  - [ ] Export to JSON/CSV

- [ ] **Data Transformation**
  - [ ] Clean data (trim, normalize)
  - [ ] Map Google Sheets columns → database tables
  - [ ] Handle relationships (foreign keys)
  - [ ] Validate data integrity

- [ ] **Data Import**
  - [ ] Bulk insert into PostgreSQL
  - [ ] Handle duplicates
  - [ ] Error logging
  - [ ] Progress tracking
  - [ ] Rollback on failure

- [ ] **Verification**
  - [ ] Compare record counts
  - [ ] Spot check critical data
  - [ ] Generate migration report

**Deliverable**: All Google Sheets data in PostgreSQL  
**Time**: 20-24 hours

---

### Day 34-38: AngularJS Integration (If Needed)
**Goal**: Bridge old and new systems

- [ ] **Integration Strategy Decision**
  - [ ] Option A: iframe wrapper (easiest)
  - [ ] Option B: hybrid app (complex)
  - [ ] Option C: rewrite legacy features (time-consuming)

- [ ] **Shared Authentication**
  - [ ] Pass JWT token to AngularJS app
  - [ ] PostMessage communication
  - [ ] Shared session management

- [ ] **API Compatibility Layer**
  - [ ] Legacy endpoint wrappers
  - [ ] Data format transformers
  - [ ] Versioned API (v1 for new, v0 for legacy)

**Deliverable**: Legacy system accessible  
**Time**: 16-20 hours (if needed)

---

## WEEK 6-7: LINUX SERVER DEPLOYMENT

### Day 39-41: Server Setup
**Goal**: Production server ready

- [ ] **Ubuntu Server 22.04 Installation**
  - [ ] Install on old PC/laptop
  - [ ] Configure static IP
  - [ ] Enable SSH
  - [ ] Set up firewall (UFW)

- [ ] **Docker Installation**
  - [ ] Install Docker Engine
  - [ ] Install Docker Compose
  - [ ] Configure Docker logging

- [ ] **Security Hardening**
  - [ ] Disable root login
  - [ ] SSH key authentication only
  - [ ] Install fail2ban
  - [ ] Configure automatic security updates

- [ ] **Monitoring Tools**
  - [ ] Install htop, iotop, iftop
  - [ ] Configure email alerts (optional)

**Deliverable**: Server ready for deployment  
**Time**: 12-14 hours

---

### Day 42-44: Production Deployment
**Goal**: Application running on server

- [ ] **Code Deployment**
  - [ ] Clone repository
  - [ ] Configure production .env
  - [ ] Build Docker images locally

- [ ] **Database Setup**
  - [ ] Run migrations
  - [ ] Seed production data
  - [ ] Test connections

- [ ] **Service Startup**
  - [ ] `docker compose up -d`
  - [ ] Verify all containers running
  - [ ] Check logs for errors

- [ ] **Networking**
  - [ ] Port forwarding (router config)
  - [ ] Dynamic DNS setup (DuckDNS/No-IP)
  - [ ] Firewall rules

- [ ] **SSL/HTTPS (Optional)**
  - [ ] Domain registration (if budget allows)
  - [ ] Let's Encrypt certificate
  - [ ] Auto-renewal cron job

- [ ] **Backup Configuration**
  - [ ] Automated backup script
  - [ ] Cron job (daily at 2 AM)
  - [ ] Test restore process

**Deliverable**: Application accessible from internet  
**Time**: 14-16 hours

---

### Day 45-49: Performance Optimization
**Goal**: Fast, efficient system

- [ ] **Database Optimization**
  - [ ] Create indexes on foreign keys
  - [ ] Query optimization (analyze slow queries)
  - [ ] Connection pooling tuning

- [ ] **Caching Strategy**
  - [ ] Redis caching for expensive queries
  - [ ] Response caching (OutputCache)
  - [ ] Static asset caching (NGINX)

- [ ] **Frontend Optimization**
  - [ ] Lazy loading modules
  - [ ] Image optimization
  - [ ] Bundle size reduction
  - [ ] Service worker (PWA)

- [ ] **Load Testing**
  - [ ] k6 load tests
  - [ ] Identify bottlenecks
  - [ ] Optimize hot paths

**Deliverable**: < 200ms response times  
**Time**: 16-20 hours

---

## WEEK 8+: AI/RAG CHATBOT (OPTIONAL)

### Phase 1: Infrastructure
- [ ] pgvector extension in PostgreSQL
- [ ] Embedding generation service
- [ ] Vector index optimization

### Phase 2: RAG Pipeline
- [ ] Document ingestion (PDF, Word, Excel)
- [ ] Text chunking strategy
- [ ] Embedding storage
- [ ] Semantic search

### Phase 3: LLM Integration
- [ ] OpenAI API (pay-per-use, ~$0.50/1M tokens)
- [ ] Prompt engineering
- [ ] Context window management
- [ ] Response streaming

### Phase 4: Chat UI
- [ ] Chat interface component
- [ ] Message history
- [ ] Source citations
- [ ] Markdown rendering

**Deliverable**: Working AI chatbot  
**Time**: 30-40 hours (multiple weeks)

---

## 📊 RESOURCE ALLOCATION

### Time Breakdown (6 weeks, 40 hours/week = 240 hours)
- **Week 1**: Infrastructure (40 hours)
- **Week 2**: Security & Monitoring (40 hours)
- **Week 3**: Storage & CI/CD (40 hours)
- **Week 4**: Frontend Features (40 hours)
- **Week 5-6**: Migration & Deployment (80 hours)

### Hardware Requirements
- **Development Machine (Windows)**:
  - Docker Desktop: 4-6GB RAM allocated
  - IDE: Visual Studio + VS Code
  - ~50GB disk space

- **Production Server (Linux)**:
  - Min: 4GB RAM, 2 CPU cores, 100GB disk
  - Recommended: 8GB RAM, 4 CPU cores, 200GB SSD
  - Network: 10Mbps upload minimum

### Costs
- **Development**: $0 (existing hardware)
- **Production**: $0-20/month (electricity + domain)
- **Future VPS**: $8-16/month (Afrihost/Hetzner)
- **AI/RAG**: $0-50/month (OpenAI API usage)

---

## 🎯 MILESTONES & CHECKPOINTS

### Milestone 1: Week 1 Complete
✅ Docker stack running  
✅ All databases accessible  
✅ API + Frontend containerized  
✅ NGINX routing working

### Milestone 2: Week 2 Complete
✅ JWT authentication working  
✅ RBAC system functional  
✅ Monitoring dashboards live  
✅ Security hardening complete

### Milestone 3: Week 3 Complete
✅ File upload/download working  
✅ CI/CD pipeline green  
✅ Tests passing (80% coverage)

### Milestone 4: Week 4 Complete
✅ Login/registration UI  
✅ Role-based navigation  
✅ File management UI

### Milestone 5: Week 6 Complete
✅ Data migrated from Google Sheets  
✅ Production deployment successful  
✅ Application accessible online  
✅ Backups configured

---

## 🚨 RISK MITIGATION

### Risk 1: Hardware Failure
- **Mitigation**: Daily automated backups to external drive
- **Recovery**: Restore to new hardware or VPS within 2 hours

### Risk 2: Internet Outage
- **Mitigation**: Mobile hotspot backup (phone tethering)
- **Recovery**: Switch network, update DNS

### Risk 3: Security Breach
- **Mitigation**: Fail2ban, strong passwords, regular updates
- **Recovery**: Shut down server, analyze logs, restore from backup

### Risk 4: Performance Issues
- **Mitigation**: Load testing before production
- **Recovery**: Vertical scaling (add RAM), enable more aggressive caching

---

## ✅ DEFINITION OF DONE

### MVP Requirements (End of Week 6)
- [ ] Users can register and login
- [ ] RBAC controls access to features
- [ ] Users can upload/download documents
- [ ] Google Sheets data is accessible
- [ ] System is monitored (Grafana dashboards)
- [ ] Automated backups running
- [ ] CI/CD pipeline green
- [ ] Accessible from internet (via DynamicDNS)

### Production Ready (End of Week 7)
- [ ] All MVP requirements met
- [ ] Performance optimized (< 200ms response time)
- [ ] Security hardened (OWASP Top 10)
- [ ] Documentation complete
- [ ] Disaster recovery plan tested

---

**NEXT STEP**: Start Week 1, Day 1 - Docker setup!

Would you like me to begin implementing the Docker infrastructure now?
