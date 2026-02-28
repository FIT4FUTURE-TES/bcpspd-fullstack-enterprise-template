using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ENTERPRISEAPPTESHEET.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Resource = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Action = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    IsSystemRole = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    EmailVerified = table.Column<bool>(type: "boolean", nullable: false),
                    EmailVerifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PhoneVerified = table.Column<bool>(type: "boolean", nullable: false),
                    PhoneVerifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    FailedLoginAttempts = table.Column<int>(type: "integer", nullable: false),
                    LockedOutUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    PermissionId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AssignedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Resource = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ResourceId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IpAddress = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Details = table.Column<string>(type: "jsonb", nullable: true),
                    Severity = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Success = table.Column<bool>(type: "boolean", nullable: false),
                    ErrorMessage = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Token = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsRevoked = table.Column<bool>(type: "boolean", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RevokedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    IpAddress = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ReplacedByTokenId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AssignedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Action", "CreatedAt", "Description", "IsActive", "Name", "Resource" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), "Create", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to create users", true, "Create Users", "Users" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), "Read", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to read users", true, "Read Users", "Users" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), "Update", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to update users", true, "Update Users", "Users" },
                    { new Guid("00000000-0000-0000-0000-000000000004"), "Delete", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to delete users", true, "Delete Users", "Users" },
                    { new Guid("00000000-0000-0000-0000-000000000005"), "Execute", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to execute users", true, "Execute Users", "Users" },
                    { new Guid("00000000-0000-0000-0000-000000000006"), "Create", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to create roles", true, "Create Roles", "Roles" },
                    { new Guid("00000000-0000-0000-0000-000000000007"), "Read", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to read roles", true, "Read Roles", "Roles" },
                    { new Guid("00000000-0000-0000-0000-000000000008"), "Update", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to update roles", true, "Update Roles", "Roles" },
                    { new Guid("00000000-0000-0000-0000-000000000009"), "Delete", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to delete roles", true, "Delete Roles", "Roles" },
                    { new Guid("00000000-0000-0000-0000-000000000010"), "Execute", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to execute roles", true, "Execute Roles", "Roles" },
                    { new Guid("00000000-0000-0000-0000-000000000011"), "Create", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to create permissions", true, "Create Permissions", "Permissions" },
                    { new Guid("00000000-0000-0000-0000-000000000012"), "Read", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to read permissions", true, "Read Permissions", "Permissions" },
                    { new Guid("00000000-0000-0000-0000-000000000013"), "Update", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to update permissions", true, "Update Permissions", "Permissions" },
                    { new Guid("00000000-0000-0000-0000-000000000014"), "Delete", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to delete permissions", true, "Delete Permissions", "Permissions" },
                    { new Guid("00000000-0000-0000-0000-000000000015"), "Execute", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to execute permissions", true, "Execute Permissions", "Permissions" },
                    { new Guid("00000000-0000-0000-0000-000000000016"), "Create", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to create documents", true, "Create Documents", "Documents" },
                    { new Guid("00000000-0000-0000-0000-000000000017"), "Read", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to read documents", true, "Read Documents", "Documents" },
                    { new Guid("00000000-0000-0000-0000-000000000018"), "Update", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to update documents", true, "Update Documents", "Documents" },
                    { new Guid("00000000-0000-0000-0000-000000000019"), "Delete", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to delete documents", true, "Delete Documents", "Documents" },
                    { new Guid("00000000-0000-0000-0000-000000000020"), "Execute", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to execute documents", true, "Execute Documents", "Documents" },
                    { new Guid("00000000-0000-0000-0000-000000000021"), "Create", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to create reports", true, "Create Reports", "Reports" },
                    { new Guid("00000000-0000-0000-0000-000000000022"), "Read", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to read reports", true, "Read Reports", "Reports" },
                    { new Guid("00000000-0000-0000-0000-000000000023"), "Update", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to update reports", true, "Update Reports", "Reports" },
                    { new Guid("00000000-0000-0000-0000-000000000024"), "Delete", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to delete reports", true, "Delete Reports", "Reports" },
                    { new Guid("00000000-0000-0000-0000-000000000025"), "Execute", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to execute reports", true, "Execute Reports", "Reports" },
                    { new Guid("00000000-0000-0000-0000-000000000026"), "Create", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to create settings", true, "Create Settings", "Settings" },
                    { new Guid("00000000-0000-0000-0000-000000000027"), "Read", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to read settings", true, "Read Settings", "Settings" },
                    { new Guid("00000000-0000-0000-0000-000000000028"), "Update", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to update settings", true, "Update Settings", "Settings" },
                    { new Guid("00000000-0000-0000-0000-000000000029"), "Delete", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to delete settings", true, "Delete Settings", "Settings" },
                    { new Guid("00000000-0000-0000-0000-000000000030"), "Execute", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Permission to execute settings", true, "Execute Settings", "Settings" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "Description", "IsActive", "IsSystemRole", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Full system access with all permissions", true, true, "Admin", null },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Manage users and content, limited system access", true, true, "Manager", null },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Standard user with basic permissions", true, true, "User", null },
                    { new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "View-only access, cannot modify data", true, true, "ReadOnly", null }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Email", "EmailVerified", "EmailVerifiedAt", "FailedLoginAttempts", "FirstName", "IsActive", "LastName", "LockedOutUntil", "PasswordHash", "PhoneNumber", "PhoneVerified", "PhoneVerifiedAt", "TwoFactorEnabled", "UpdatedAt", "UpdatedBy" },
                values: new object[] { new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "admin@ENTERPRISEAPP.local", true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "System", true, "Administrator", null, "$2a$11$xQdQ5ZXzZxZxZxZxZxZxZOZxZxZxZxZxZxZxZxZxZxZxZxZxZx", null, false, null, false, null, null });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "Id", "AssignedAt", "AssignedBy", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { new Guid("01538947-fbc5-4e1e-b90e-fe0dae8d05ee"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1581), null, new Guid("00000000-0000-0000-0000-000000000016"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("0b1b0a01-0238-4ed0-866a-9268555fe9fe"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1709), null, new Guid("00000000-0000-0000-0000-000000000020"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("0e1a97a9-2a72-46a7-929d-124350b0c33e"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1858), null, new Guid("00000000-0000-0000-0000-000000000028"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("0faabffe-f517-4230-8055-eb3685cab61c"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1433), null, new Guid("00000000-0000-0000-0000-000000000008"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("12b0929c-8e8a-4294-958f-b457f1ea20b6"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1302), null, new Guid("00000000-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("16a5d866-e205-4fa0-b12e-c573d2364e0c"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(997), null, new Guid("00000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("1bd75830-b514-4097-913a-bb7bed19d32b"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1840), null, new Guid("00000000-0000-0000-0000-000000000027"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("242a66dc-93c0-4ec5-91ef-9212ec9438f7"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1393), null, new Guid("00000000-0000-0000-0000-000000000006"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("30dfec22-9d24-4595-8080-10d8ac69f3ac"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1368), null, new Guid("00000000-0000-0000-0000-000000000005"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("36fca88b-52c4-49b4-a597-8b1de881ef33"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1896), null, new Guid("00000000-0000-0000-0000-000000000030"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("555139d9-38fc-4beb-b926-108bcddd04f3"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1802), null, new Guid("00000000-0000-0000-0000-000000000025"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("56429744-c31f-4ee3-8352-9615a951c517"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1876), null, new Guid("00000000-0000-0000-0000-000000000029"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("5f6f701d-c26d-4009-af51-f8638e991d61"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1564), null, new Guid("00000000-0000-0000-0000-000000000015"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("64568cf1-f2db-437c-a879-a922cb134196"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1451), null, new Guid("00000000-0000-0000-0000-000000000009"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("6fabc6c6-6752-4323-a773-92473c9703b9"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1414), null, new Guid("00000000-0000-0000-0000-000000000007"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("757d27e1-aa1f-456b-a66d-464074948a86"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1509), null, new Guid("00000000-0000-0000-0000-000000000012"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("7a2f44aa-4a85-4a52-8c4d-3c97f8ed8bdc"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1728), null, new Guid("00000000-0000-0000-0000-000000000021"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("7b7e217e-c32e-45cd-9254-7a03c3a279be"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1491), null, new Guid("00000000-0000-0000-0000-000000000011"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("7c272612-55cd-47d2-83c7-fca319523032"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1638), null, new Guid("00000000-0000-0000-0000-000000000019"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("7ed13296-5aa5-4e5f-94b5-147b9be3a0aa"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1784), null, new Guid("00000000-0000-0000-0000-000000000024"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("85ae8227-d9db-4ef1-b52e-4e8cbdc4c136"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1527), null, new Guid("00000000-0000-0000-0000-000000000013"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("a8fe9daa-e9b2-4165-bb02-7f369bd8c751"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1600), null, new Guid("00000000-0000-0000-0000-000000000017"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("b77c9632-8924-4b79-94dd-b36123249119"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1619), null, new Guid("00000000-0000-0000-0000-000000000018"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("b8de4608-19ab-43d4-8be3-e87d09043857"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1348), null, new Guid("00000000-0000-0000-0000-000000000004"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("bb971c75-5a89-413e-9dab-00a25e942667"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1768), null, new Guid("00000000-0000-0000-0000-000000000023"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("be1d71ad-6f42-4696-8f07-213eb0ba13fe"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1547), null, new Guid("00000000-0000-0000-0000-000000000014"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("de13fccf-990e-49b0-babc-9c5605d9e91a"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1472), null, new Guid("00000000-0000-0000-0000-000000000010"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("e1de803d-d47a-4335-96af-e78820eefef4"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1750), null, new Guid("00000000-0000-0000-0000-000000000022"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("fd332411-3800-44ab-b877-0255d2fb96ff"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1822), null, new Guid("00000000-0000-0000-0000-000000000026"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("fed05a25-56bf-4865-bbf1-30cbecfac4c2"), new DateTime(2026, 2, 8, 14, 50, 11, 809, DateTimeKind.Utc).AddTicks(1328), null, new Guid("00000000-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111111") }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "Id", "AssignedAt", "AssignedBy", "RoleId", "UserId" },
                values: new object[] { new Guid("88888888-8888-8888-8888-888888888888"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new Guid("11111111-1111-1111-1111-111111111111"), new Guid("99999999-9999-9999-9999-999999999999") });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Resource_Action",
                table: "AuditLogs",
                columns: new[] { "Resource", "Action" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Timestamp",
                table: "AuditLogs",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Resource_Action",
                table: "Permissions",
                columns: new[] { "Resource", "Action" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_Token",
                table: "RefreshTokens",
                column: "Token");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_RoleId_PermissionId",
                table: "RolePermissions",
                columns: new[] { "RoleId", "PermissionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_UserId_RoleId",
                table: "UserRoles",
                columns: new[] { "UserId", "RoleId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
