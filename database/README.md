# Database Folder - README

## ðŸ“ Folder Structure

```
database/
â”œâ”€â”€ schemas/          # Table definitions (SQL DDL)
â”œâ”€â”€ migrations/       # Version-controlled schema changes
â”œâ”€â”€ seeds/           # Initial/sample data (SQL DML)
â””â”€â”€ README.md        # This file
```

---

## ðŸŽ¯ Purpose

This folder contains **reference SQL scripts** for documentation and manual database operations.

**Primary Development Approach**: We use **Entity Framework Core migrations** (C# files in `Infrastructure/Migrations/`).

**This folder provides**:
- SQL reference for DBAs
- Manual deployment scripts
- Quick database recreation
- Documentation for non-.NET developers

---

## ðŸ“Š Current Contents

### Schemas (DDL - Data Definition Language)
- `001_authentication_schema.sql` - Users, Roles, Permissions tables

### Seeds (DML - Data Manipulation Language)
- `001_seed_auth_data.sql` - Default roles, permissions, admin user

---

## ðŸš€ How to Use

### Option 1: EF Core Migrations (Recommended)
```bash
cd services/api/EnterpriseApp.WebAPI
dotnet ef migrations add InitialCreate --project ../EnterpriseApp.Infrastructure
dotnet ef database update
```

### Option 2: Manual SQL Execution
```bash
# Connect to PostgreSQL
psql -h localhost -U postgres -d ENTERPRISEAPP_db

# Run schema
\i database/schemas/001_authentication_schema.sql

# Run seeds
\i database/seeds/001_seed_auth_data.sql
```

### Option 3: Docker Init
Place scripts in `database/schemas/` and they'll run automatically on first container startup:
```yaml
volumes:
  - ../database/schemas:/docker-entrypoint-initdb.d:ro
```

---

## ðŸ“ When to Add Files Here

### Add Schema Files When:
- Creating new tables manually
- Documenting complex database structures
- Providing reference for team members
- Deploying to environments without EF Core

### Add Seed Files When:
- Initial data is needed (roles, settings, etc.)
- Sample data for testing
- Reference data (countries, currencies, etc.)
- Demo data for development

### Add Migration Files When:
- Schema changes need manual control
- Deploying to production without EF tools
- Creating database backups/restore points

---

## ðŸ”„ Keeping Files in Sync

**After creating EF Core migrations**:
1. Generate SQL script: `dotnet ef migrations script -o database/migrations/001_ef_migration.sql`
2. This keeps SQL and C# migrations synchronized
3. Useful for production deployments

---

## ðŸŽ¨ Template Strategy

**For Generic Template**:
- Keep only authentication-related schemas/seeds
- Remove business-specific tables

**For Business Projects**:
- Clone template
- Add business-specific schemas
- Add custom seed data

---

## ðŸ› ï¸ Useful Commands

```bash
# View current database schema
psql -h localhost -U postgres -d ENTERPRISEAPP_db -c "\dt"

# Backup database
pg_dump -h localhost -U postgres ENTERPRISEAPP_db > backup.sql

# Restore database
psql -h localhost -U postgres ENTERPRISEAPP_db < backup.sql

# Execute single script
psql -h localhost -U postgres -d ENTERPRISEAPP_db -f database/schemas/001_authentication_schema.sql
```

---

## ðŸ“š Further Reading

- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [EF Core Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [Database Seeding Best Practices](https://learn.microsoft.com/en-us/ef/core/modeling/data-seeding)
