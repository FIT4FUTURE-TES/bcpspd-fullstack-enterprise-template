-- ==========================================
-- ENTERPRISEAPP Enterprise Template
-- PostgreSQL Schema - Authentication System
-- ==========================================
-- This is a REFERENCE script showing the table structure
-- In practice, we use EF Core migrations to create these tables
-- ==========================================

-- Drop tables if they exist (for clean reinstall)
DROP TABLE IF EXISTS "AuditLogs" CASCADE;
DROP TABLE IF EXISTS "RefreshTokens" CASCADE;
DROP TABLE IF EXISTS "RolePermissions" CASCADE;
DROP TABLE IF EXISTS "Permissions" CASCADE;
DROP TABLE IF EXISTS "UserRoles" CASCADE;
DROP TABLE IF EXISTS "Roles" CASCADE;
DROP TABLE IF EXISTS "Users" CASCADE;

-- ==================== USERS TABLE ====================
CREATE TABLE "Users" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "Email" VARCHAR(255) NOT NULL UNIQUE,
    "PasswordHash" VARCHAR(255) NOT NULL,
    "FirstName" VARCHAR(100) NOT NULL,
    "LastName" VARCHAR(100) NOT NULL,
    "PhoneNumber" VARCHAR(20),
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "EmailVerified" BOOLEAN NOT NULL DEFAULT FALSE,
    "EmailVerifiedAt" TIMESTAMP,
    "PhoneVerified" BOOLEAN NOT NULL DEFAULT FALSE,
    "PhoneVerifiedAt" TIMESTAMP,
    "TwoFactorEnabled" BOOLEAN NOT NULL DEFAULT FALSE,
    "FailedLoginAttempts" INTEGER NOT NULL DEFAULT 0,
    "LockedOutUntil" TIMESTAMP,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMP,
    "CreatedBy" UUID,
    "UpdatedBy" UUID
);

CREATE INDEX "IX_Users_Email" ON "Users" ("Email");
CREATE INDEX "IX_Users_IsActive" ON "Users" ("IsActive");

-- ==================== ROLES TABLE ====================
CREATE TABLE "Roles" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "Name" VARCHAR(50) NOT NULL UNIQUE,
    "Description" VARCHAR(255),
    "IsSystemRole" BOOLEAN NOT NULL DEFAULT FALSE,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMP
);

CREATE INDEX "IX_Roles_Name" ON "Roles" ("Name");

-- ==================== USER ROLES (Many-to-Many) ====================
CREATE TABLE "UserRoles" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "UserId" UUID NOT NULL,
    "RoleId" UUID NOT NULL,
    "AssignedAt" TIMESTAMP NOT NULL DEFAULT NOW(),
    "AssignedBy" UUID,
    FOREIGN KEY ("UserId") REFERENCES "Users"("Id") ON DELETE CASCADE,
    FOREIGN KEY ("RoleId") REFERENCES "Roles"("Id") ON DELETE CASCADE,
    UNIQUE ("UserId", "RoleId")
);

CREATE INDEX "IX_UserRoles_UserId" ON "UserRoles" ("UserId");
CREATE INDEX "IX_UserRoles_RoleId" ON "UserRoles" ("RoleId");

-- ==================== PERMISSIONS TABLE ====================
CREATE TABLE "Permissions" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "Name" VARCHAR(100) NOT NULL,
    "Description" VARCHAR(255),
    "Resource" VARCHAR(50) NOT NULL,
    "Action" VARCHAR(50) NOT NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT NOW(),
    UNIQUE ("Resource", "Action")
);

CREATE INDEX "IX_Permissions_Resource_Action" ON "Permissions" ("Resource", "Action");

-- ==================== ROLE PERMISSIONS (Many-to-Many) ====================
CREATE TABLE "RolePermissions" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "RoleId" UUID NOT NULL,
    "PermissionId" UUID NOT NULL,
    "AssignedAt" TIMESTAMP NOT NULL DEFAULT NOW(),
    "AssignedBy" UUID,
    FOREIGN KEY ("RoleId") REFERENCES "Roles"("Id") ON DELETE CASCADE,
    FOREIGN KEY ("PermissionId") REFERENCES "Permissions"("Id") ON DELETE CASCADE,
    UNIQUE ("RoleId", "PermissionId")
);

CREATE INDEX "IX_RolePermissions_RoleId" ON "RolePermissions" ("RoleId");
CREATE INDEX "IX_RolePermissions_PermissionId" ON "RolePermissions" ("PermissionId");

-- ==================== REFRESH TOKENS TABLE ====================
CREATE TABLE "RefreshTokens" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "UserId" UUID NOT NULL,
    "Token" VARCHAR(500) NOT NULL,
    "ExpiresAt" TIMESTAMP NOT NULL,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT NOW(),
    "IsRevoked" BOOLEAN NOT NULL DEFAULT FALSE,
    "RevokedAt" TIMESTAMP,
    "RevokedBy" UUID,
    "IpAddress" VARCHAR(100),
    "UserAgent" VARCHAR(500),
    "ReplacedByTokenId" UUID,
    FOREIGN KEY ("UserId") REFERENCES "Users"("Id") ON DELETE CASCADE
);

CREATE INDEX "IX_RefreshTokens_UserId" ON "RefreshTokens" ("UserId");
CREATE INDEX "IX_RefreshTokens_Token" ON "RefreshTokens" ("Token");

-- ==================== AUDIT LOGS TABLE ====================
CREATE TABLE "AuditLogs" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "UserId" UUID,
    "Action" VARCHAR(100) NOT NULL,
    "Resource" VARCHAR(100) NOT NULL,
    "ResourceId" VARCHAR(100),
    "Timestamp" TIMESTAMP NOT NULL DEFAULT NOW(),
    "IpAddress" VARCHAR(100),
    "UserAgent" VARCHAR(500),
    "Details" JSONB,
    "Severity" VARCHAR(50),
    "Success" BOOLEAN NOT NULL DEFAULT TRUE,
    "ErrorMessage" VARCHAR(500),
    FOREIGN KEY ("UserId") REFERENCES "Users"("Id") ON DELETE SET NULL
);

CREATE INDEX "IX_AuditLogs_UserId" ON "AuditLogs" ("UserId");
CREATE INDEX "IX_AuditLogs_Timestamp" ON "AuditLogs" ("Timestamp");
CREATE INDEX "IX_AuditLogs_Resource_Action" ON "AuditLogs" ("Resource", "Action");

-- ==========================================
-- COMMENTS FOR DOCUMENTATION
-- ==========================================

COMMENT ON TABLE "Users" IS 'Application users with authentication and profile information';
COMMENT ON TABLE "Roles" IS 'User roles for role-based access control (RBAC)';
COMMENT ON TABLE "UserRoles" IS 'Junction table linking users to roles (many-to-many)';
COMMENT ON TABLE "Permissions" IS 'Granular permissions for resource actions';
COMMENT ON TABLE "RolePermissions" IS 'Junction table linking roles to permissions (many-to-many)';
COMMENT ON TABLE "RefreshTokens" IS 'JWT refresh tokens for maintaining user sessions';
COMMENT ON TABLE "AuditLogs" IS 'Immutable audit trail of security-critical actions';

COMMENT ON COLUMN "Users"."PasswordHash" IS 'BCrypt hashed password (never store plain text!)';
COMMENT ON COLUMN "Users"."FailedLoginAttempts" IS 'Counter for brute force protection';
COMMENT ON COLUMN "Users"."LockedOutUntil" IS 'Account locked until this timestamp (NULL = not locked)';
COMMENT ON COLUMN "Permissions"."Resource" IS 'Resource type: Users, Documents, Reports, etc.';
COMMENT ON COLUMN "Permissions"."Action" IS 'Action type: Create, Read, Update, Delete, Execute';
COMMENT ON COLUMN "AuditLogs"."Details" IS 'JSONB field for additional structured data';
