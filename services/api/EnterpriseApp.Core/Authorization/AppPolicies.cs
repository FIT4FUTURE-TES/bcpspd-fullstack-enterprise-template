namespace EnterpriseApp.Core.Authorization;

/// <summary>
/// Named authorization policy constants used with [Authorize(Policy = AppPolicies.XXX)].
///
/// Hierarchy (each level includes all roles above it):
///   SysAdmin > Admin > Manager > User > ReadOnly
///
///   SysAdmin  â€” infrastructure config, system settings, environment variables, audit logs
///   Admin     â€” user management, role assignment, all business operations
///   Manager   â€” team oversight, approvals, cross-user data access, reports
///   User      â€” own records, assigned tasks, standard day-to-day workflows
///   ReadOnly  â€” view-only (auditors, legacy AngularJS integrations, RAG chatbot)
/// </summary>
public static class AppPolicies
{
    /// <summary>SysAdmin only â€” infrastructure and system configuration.</summary>
    public const string SysAdminOnly = "SysAdminOnly";

    /// <summary>Admin and above â€” user management and full business operations.</summary>
    public const string AdminPlus = "AdminPlus";

    /// <summary>Manager and above â€” team oversight and cross-user data.</summary>
    public const string ManagerPlus = "ManagerPlus";

    /// <summary>User and above â€” standard authenticated user access.</summary>
    public const string UserPlus = "UserPlus";

    /// <summary>Any authenticated user including ReadOnly â€” broadest protected access.</summary>
    public const string ReadOnlyPlus = "ReadOnlyPlus";
}
