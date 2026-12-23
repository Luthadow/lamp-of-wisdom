namespace LampOfWisdom.Backend.Models;

public static class PlatformRoleCodes
{
    public const string Tutor = "tutor";
    public const string Teacher = "teacher";
    public const string Learner = "learner";
    public const string ParentGuardian = "parent_guardian";
    public const string Principal = "principal";
    public const string SchoolAdministrator = "school_administrator";
    public const string DistrictAdministrator = "district_administrator";
    public const string EducationGovernanceOfficial = "education_governance_official";
    public const string PlatformOwner = "platform_owner";
    public const string DepartmentAdministrator = "department_administrator";
    public const string PlatformOperations = "platform_operations";
    public const string PlatformSupport = "platform_support";

    public static readonly IReadOnlyDictionary<string, string> LegacyRoleMappings =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["tutor"] = Tutor,
            ["teacher"] = Teacher,
            ["learner"] = Learner,
            ["parent"] = ParentGuardian,
            ["parent_guardian"] = ParentGuardian,
            ["principal"] = Principal,
            ["school_admin"] = SchoolAdministrator,
            ["school_administrator"] = SchoolAdministrator,
            ["district_admin"] = DistrictAdministrator,
            ["district_user"] = DistrictAdministrator,
            ["district_administrator"] = DistrictAdministrator,
            ["education_governance_official"] = EducationGovernanceOfficial,
            ["owner"] = PlatformOwner,
            ["admin"] = PlatformOwner,
            ["super_admin"] = PlatformOwner,
            ["platform_owner"] = PlatformOwner,
            ["department_administrator"] = DepartmentAdministrator,
            ["platform_operations"] = PlatformOperations,
            ["platform_support"] = PlatformSupport
        };
}

public static class IdentityCatalog
{
    private static readonly IReadOnlyDictionary<string, Guid> RoleIds =
        new Dictionary<string, Guid>(StringComparer.Ordinal)
        {
            [PlatformRoleCodes.Tutor] = Guid.Parse("10000000-0000-0000-0000-000000000001"),
            [PlatformRoleCodes.Teacher] = Guid.Parse("10000000-0000-0000-0000-000000000002"),
            [PlatformRoleCodes.Learner] = Guid.Parse("10000000-0000-0000-0000-000000000003"),
            [PlatformRoleCodes.ParentGuardian] = Guid.Parse("10000000-0000-0000-0000-000000000004"),
            [PlatformRoleCodes.Principal] = Guid.Parse("10000000-0000-0000-0000-000000000005"),
            [PlatformRoleCodes.SchoolAdministrator] = Guid.Parse("10000000-0000-0000-0000-000000000006"),
            [PlatformRoleCodes.DistrictAdministrator] = Guid.Parse("10000000-0000-0000-0000-000000000007"),
            [PlatformRoleCodes.EducationGovernanceOfficial] = Guid.Parse("10000000-0000-0000-0000-000000000008"),
            [PlatformRoleCodes.PlatformOwner] = Guid.Parse("10000000-0000-0000-0000-000000000009"),
            [PlatformRoleCodes.DepartmentAdministrator] = Guid.Parse("10000000-0000-0000-0000-000000000010"),
            [PlatformRoleCodes.PlatformOperations] = Guid.Parse("10000000-0000-0000-0000-000000000011"),
            [PlatformRoleCodes.PlatformSupport] = Guid.Parse("10000000-0000-0000-0000-000000000012")
        };

    public static IReadOnlyList<RoleEntity> Roles { get; } = new[]
    {
        new RoleEntity { RoleId = RoleIds[PlatformRoleCodes.Tutor], Code = PlatformRoleCodes.Tutor, DisplayName = "Tutor" },
        new RoleEntity { RoleId = RoleIds[PlatformRoleCodes.Teacher], Code = PlatformRoleCodes.Teacher, DisplayName = "Teacher" },
        new RoleEntity { RoleId = RoleIds[PlatformRoleCodes.Learner], Code = PlatformRoleCodes.Learner, DisplayName = "Learner" },
        new RoleEntity { RoleId = RoleIds[PlatformRoleCodes.ParentGuardian], Code = PlatformRoleCodes.ParentGuardian, DisplayName = "Parent / Guardian" },
        new RoleEntity { RoleId = RoleIds[PlatformRoleCodes.Principal], Code = PlatformRoleCodes.Principal, DisplayName = "Principal", IsPrivileged = true },
        new RoleEntity { RoleId = RoleIds[PlatformRoleCodes.SchoolAdministrator], Code = PlatformRoleCodes.SchoolAdministrator, DisplayName = "School Administrator", IsPrivileged = true },
        new RoleEntity { RoleId = RoleIds[PlatformRoleCodes.DistrictAdministrator], Code = PlatformRoleCodes.DistrictAdministrator, DisplayName = "District Administrator", IsPrivileged = true },
        new RoleEntity { RoleId = RoleIds[PlatformRoleCodes.EducationGovernanceOfficial], Code = PlatformRoleCodes.EducationGovernanceOfficial, DisplayName = "Education Governance Official", IsPrivileged = true },
        new RoleEntity { RoleId = RoleIds[PlatformRoleCodes.PlatformOwner], Code = PlatformRoleCodes.PlatformOwner, DisplayName = "Platform Owner", IsPrivileged = true },
        new RoleEntity { RoleId = RoleIds[PlatformRoleCodes.DepartmentAdministrator], Code = PlatformRoleCodes.DepartmentAdministrator, DisplayName = "Department Administrator", IsPrivileged = true },
        new RoleEntity { RoleId = RoleIds[PlatformRoleCodes.PlatformOperations], Code = PlatformRoleCodes.PlatformOperations, DisplayName = "Platform Operations", IsPrivileged = true },
        new RoleEntity { RoleId = RoleIds[PlatformRoleCodes.PlatformSupport], Code = PlatformRoleCodes.PlatformSupport, DisplayName = "Platform Support", IsPrivileged = true }
    };

    public static IReadOnlyList<PermissionEntity> Permissions { get; } = new[]
    {
        new PermissionEntity { PermissionId = Guid.Parse("20000000-0000-0000-0000-000000000001"), Code = "learner.self.access", Description = "Access the user's own learner workspace." },
        new PermissionEntity { PermissionId = Guid.Parse("20000000-0000-0000-0000-000000000002"), Code = "parent.linked_learner.access", Description = "Access verified linked learner information." },
        new PermissionEntity { PermissionId = Guid.Parse("20000000-0000-0000-0000-000000000003"), Code = "tutor.own_workspace.access", Description = "Access the user's approved tutor workspace." },
        new PermissionEntity { PermissionId = Guid.Parse("20000000-0000-0000-0000-000000000004"), Code = "teacher.assigned_resources.access", Description = "Access explicitly assigned teaching resources." },
        new PermissionEntity { PermissionId = Guid.Parse("20000000-0000-0000-0000-000000000005"), Code = "institution.assigned_scope.access", Description = "Access an explicitly assigned institution." },
        new PermissionEntity { PermissionId = Guid.Parse("20000000-0000-0000-0000-000000000006"), Code = "district.assigned_scope.access", Description = "Access an explicitly assigned district." },
        new PermissionEntity { PermissionId = Guid.Parse("20000000-0000-0000-0000-000000000007"), Code = "governance.delegated_scope.access", Description = "Access explicitly delegated governance resources." },
        new PermissionEntity { PermissionId = Guid.Parse("20000000-0000-0000-0000-000000000008"), Code = "platform.owner.manage", Description = "Manage platform-level governance." },
        new PermissionEntity { PermissionId = Guid.Parse("20000000-0000-0000-0000-000000000009"), Code = "platform.department.manage", Description = "Manage the assigned platform department." },
        new PermissionEntity { PermissionId = Guid.Parse("20000000-0000-0000-0000-000000000010"), Code = "platform.operations.execute", Description = "Perform explicitly authorised platform operations." },
        new PermissionEntity { PermissionId = Guid.Parse("20000000-0000-0000-0000-000000000011"), Code = "platform.support.execute", Description = "Perform permitted account support actions." }
    };

    public static IReadOnlyList<RolePermissionEntity> RolePermissions { get; } =
        new Dictionary<string, string[]>
        {
            [PlatformRoleCodes.Learner] = new[] { "learner.self.access" },
            [PlatformRoleCodes.ParentGuardian] = new[] { "parent.linked_learner.access" },
            [PlatformRoleCodes.Tutor] = new[] { "tutor.own_workspace.access" },
            [PlatformRoleCodes.Teacher] = new[] { "teacher.assigned_resources.access" },
            [PlatformRoleCodes.Principal] = new[] { "institution.assigned_scope.access" },
            [PlatformRoleCodes.SchoolAdministrator] = new[] { "institution.assigned_scope.access" },
            [PlatformRoleCodes.DistrictAdministrator] = new[] { "district.assigned_scope.access" },
            [PlatformRoleCodes.EducationGovernanceOfficial] = new[] { "governance.delegated_scope.access" },
            [PlatformRoleCodes.PlatformOwner] = new[] { "platform.owner.manage" },
            [PlatformRoleCodes.DepartmentAdministrator] = new[] { "platform.department.manage" },
            [PlatformRoleCodes.PlatformOperations] = new[] { "platform.operations.execute" },
            [PlatformRoleCodes.PlatformSupport] = new[] { "platform.support.execute" }
        }
        .SelectMany(role => role.Value.Select(permission => new RolePermissionEntity
        {
            RoleId = RoleIds[role.Key],
            PermissionId = Permissions.Single(item => item.Code == permission).PermissionId
        }))
        .ToArray();

    public static Guid RoleIdFor(string code) =>
        RoleIds.TryGetValue(code, out var roleId)
            ? roleId
            : throw new ArgumentOutOfRangeException(nameof(code), code, "The role code is not in the identity catalogue.");
}

public static class IdentityStatusCodes
{
    public const string PendingVerification = "PENDING_VERIFICATION";
    public const string Active = "ACTIVE";
    public const string PendingApproval = "PENDING_APPROVAL";
    public const string Suspended = "SUSPENDED";
    public const string Locked = "LOCKED";
    public const string Disabled = "DISABLED";
    public const string Revoked = "REVOKED";
    public const string Deactivated = "DEACTIVATED";
    public const string Expired = "EXPIRED";
}

public sealed class RoleEntity
{
    public Guid RoleId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public bool IsPrivileged { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class PermissionEntity
{
    public Guid PermissionId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public sealed class RolePermissionEntity
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
}

public sealed class UserRoleAssignmentEntity
{
    public Guid AssignmentId { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = string.Empty;
    public Guid RoleId { get; set; }
    public string Status { get; set; } = IdentityStatusCodes.PendingApproval;
    public Guid? OrganisationId { get; set; }
    public Guid? OrganisationUnitId { get; set; }
    public DateTime EffectiveAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAtUtc { get; set; }
    public string? AssignedByUserId { get; set; }
    public string? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public string? RevocationReason { get; set; }
    public string? LegacyRoleCode { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class UserPermissionOverrideEntity
{
    public Guid OverrideId { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = string.Empty;
    public Guid PermissionId { get; set; }
    public Guid? OrganisationId { get; set; }
    public Guid? OrganisationUnitId { get; set; }
    public bool IsGranted { get; set; }
    public string Status { get; set; } = IdentityStatusCodes.PendingApproval;
    public string Reason { get; set; } = string.Empty;
    public string AssignedByUserId { get; set; } = string.Empty;
    public string? ApprovedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
}

public sealed class RoleAssignmentApprovalEntity
{
    public Guid ApprovalId { get; set; } = Guid.NewGuid();
    public Guid AssignmentId { get; set; }
    public string RequestedByUserId { get; set; } = string.Empty;
    public string? DecidedByUserId { get; set; }
    public string Status { get; set; } = IdentityStatusCodes.PendingApproval;
    public string? DecisionReason { get; set; }
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? DecidedAtUtc { get; set; }
}

public sealed class RoleAssignmentHistoryEntity
{
    public Guid HistoryId { get; set; } = Guid.NewGuid();
    public Guid AssignmentId { get; set; }
    public string ActorUserId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CorrelationId { get; set; } = string.Empty;
}

public sealed class OrganisationTypeEntity
{
    public Guid OrganisationTypeId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}

public static class OrganisationTypeCodes
{
    public static IReadOnlyList<OrganisationTypeEntity> All { get; } = new[]
    {
        new OrganisationTypeEntity { OrganisationTypeId = Guid.Parse("30000000-0000-0000-0000-000000000001"), Code = "PLATFORM", DisplayName = "Lamp of Wisdom Platform" },
        new OrganisationTypeEntity { OrganisationTypeId = Guid.Parse("30000000-0000-0000-0000-000000000002"), Code = "EDUCATION_AUTHORITY", DisplayName = "Education Authority" },
        new OrganisationTypeEntity { OrganisationTypeId = Guid.Parse("30000000-0000-0000-0000-000000000003"), Code = "DISTRICT", DisplayName = "District" },
        new OrganisationTypeEntity { OrganisationTypeId = Guid.Parse("30000000-0000-0000-0000-000000000004"), Code = "INSTITUTION", DisplayName = "Institution" },
        new OrganisationTypeEntity { OrganisationTypeId = Guid.Parse("30000000-0000-0000-0000-000000000005"), Code = "OTHER", DisplayName = "Other authorised organisation" }
    };
}

public sealed class OrganisationEntity
{
    public Guid OrganisationId { get; set; } = Guid.NewGuid();
    public Guid OrganisationTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = IdentityStatusCodes.Active;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string? CreatedByUserId { get; set; }
}

public sealed class OrganisationRelationshipEntity
{
    public Guid RelationshipId { get; set; } = Guid.NewGuid();
    public Guid ParentOrganisationId { get; set; }
    public Guid ChildOrganisationId { get; set; }
    public string RelationshipType { get; set; } = string.Empty;
    public string Status { get; set; } = IdentityStatusCodes.Active;
    public DateTime EffectiveAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAtUtc { get; set; }
}

public sealed class DistrictEntity
{
    public Guid DistrictId { get; set; } = Guid.NewGuid();
    public Guid OrganisationId { get; set; }
}

public sealed class InstitutionEntity
{
    public Guid InstitutionId { get; set; } = Guid.NewGuid();
    public Guid OrganisationId { get; set; }
    public string InstitutionType { get; set; } = string.Empty;
    public string? RegistrationNumber { get; set; }
}

public sealed class DistrictMembershipEntity
{
    public Guid MembershipId { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = string.Empty;
    public Guid DistrictId { get; set; }
    public Guid RoleAssignmentId { get; set; }
    public string Responsibility { get; set; } = string.Empty;
    public string Status { get; set; } = IdentityStatusCodes.PendingApproval;
    public DateTime EffectiveAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAtUtc { get; set; }
    public string AssignedByUserId { get; set; } = string.Empty;
    public string? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public string? RevocationReason { get; set; }
}

public sealed class InstitutionMembershipEntity
{
    public Guid MembershipId { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = string.Empty;
    public Guid InstitutionId { get; set; }
    public Guid RoleAssignmentId { get; set; }
    public string Responsibility { get; set; } = string.Empty;
    public string Status { get; set; } = IdentityStatusCodes.PendingApproval;
    public DateTime EffectiveAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAtUtc { get; set; }
    public string AssignedByUserId { get; set; } = string.Empty;
    public string? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public string? RevocationReason { get; set; }
}

public sealed class OrganisationUnitEntity
{
    public Guid OrganisationUnitId { get; set; } = Guid.NewGuid();
    public Guid OrganisationId { get; set; }
    public Guid? ParentUnitId { get; set; }
    public string UnitType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = IdentityStatusCodes.Active;
}

public sealed class InstitutionDepartmentEntity
{
    public Guid DepartmentId { get; set; } = Guid.NewGuid();
    public Guid InstitutionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = IdentityStatusCodes.Active;
}

public sealed class PlatformDepartmentEntity
{
    public Guid DepartmentId { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = IdentityStatusCodes.Active;
}

public sealed class DepartmentAssignmentEntity
{
    public Guid AssignmentId { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = string.Empty;
    public Guid RoleAssignmentId { get; set; }
    public Guid? PlatformDepartmentId { get; set; }
    public Guid? InstitutionDepartmentId { get; set; }
    public string Status { get; set; } = IdentityStatusCodes.PendingApproval;
    public DateTime EffectiveAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAtUtc { get; set; }
    public string AssignedByUserId { get; set; } = string.Empty;
    public string? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public string? RevocationReason { get; set; }
}

public sealed class ResourceAssignmentEntity
{
    public Guid ResourceAssignmentId { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = string.Empty;
    public Guid RoleAssignmentId { get; set; }
    public string ResourceType { get; set; } = string.Empty;
    public string ResourceId { get; set; } = string.Empty;
    public string Status { get; set; } = IdentityStatusCodes.Active;
    public DateTime EffectiveAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAtUtc { get; set; }
    public string AssignedByUserId { get; set; } = string.Empty;
}

public sealed class MembershipHistoryEntity
{
    public Guid HistoryId { get; set; } = Guid.NewGuid();
    public Guid? DistrictMembershipId { get; set; }
    public Guid? InstitutionMembershipId { get; set; }
    public Guid? DepartmentAssignmentId { get; set; }
    public string ActorUserId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class SecurityAuditEventEntity
{
    public Guid EventId { get; set; } = Guid.NewGuid();
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
    public string? ActorUserId { get; set; }
    public string? TargetUserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Result { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
    public string SourceContext { get; set; } = string.Empty;
    public Guid? OrganisationId { get; set; }
    public string? ResourceType { get; set; }
    public string? ResourceId { get; set; }
    public string? Reason { get; set; }
}

public sealed class UserSessionEntity
{
    public Guid SessionId { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = string.Empty;
    public bool RememberDevice { get; set; }
    public string Status { get; set; } = IdentityStatusCodes.Active;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? MfaVerifiedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public string? RevocationReason { get; set; }
}
