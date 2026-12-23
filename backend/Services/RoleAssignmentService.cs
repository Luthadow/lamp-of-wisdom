using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Services;

public sealed record RoleWorkspace(
    Guid AssignmentId,
    string RoleCode,
    string DisplayName,
    Guid? OrganisationId,
    Guid? OrganisationUnitId,
    bool RequiresMfa);

public interface IRoleAssignmentService
{
    Task<IReadOnlyList<RoleWorkspace>> GetAvailableWorkspacesAsync(string userId, CancellationToken cancellationToken = default);
    Task<UserRoleAssignmentEntity?> GetActiveAssignmentAsync(string userId, Guid assignmentId, CancellationToken cancellationToken = default);
    Task<bool> IsAssignmentCurrentAsync(
        string userId,
        Guid assignmentId,
        string roleCode,
        DateTime? mfaVerifiedAtUtc,
        CancellationToken cancellationToken = default);
    Task<UserRoleAssignmentEntity> GrantTutorRoleAsync(string userId, string reviewerUserId, CancellationToken cancellationToken = default);
}

public sealed class RoleAssignmentService : IRoleAssignmentService
{
    private readonly LampDbContext _db;
    private readonly TimeProvider _timeProvider;

    public RoleAssignmentService(LampDbContext db, TimeProvider timeProvider)
    {
        _db = db;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<RoleWorkspace>> GetAvailableWorkspacesAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var user = await _db.Users.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == userId, cancellationToken);
        if (user is null || user.AccountStatus != IdentityStatusCodes.Active)
        {
            return Array.Empty<RoleWorkspace>();
        }

        var assignments = await (
            from assignment in _db.UserRoleAssignments.AsNoTracking()
            join role in _db.PlatformRoles.AsNoTracking() on assignment.RoleId equals role.RoleId
            where assignment.UserId == userId &&
                  assignment.Status == IdentityStatusCodes.Active &&
                  assignment.EffectiveAtUtc <= now &&
                  (assignment.ExpiresAtUtc == null || assignment.ExpiresAtUtc > now) &&
                  role.IsActive
            orderby role.DisplayName
            select new { assignment, role })
            .ToListAsync(cancellationToken);

        var workspaces = new List<RoleWorkspace>(assignments.Count);
        foreach (var item in assignments)
        {
            if (await HasRequiredMembershipAsync(user, item.assignment, item.role.Code, now, cancellationToken) &&
                item.role.IsActive)
            {
                workspaces.Add(new RoleWorkspace(
                    item.assignment.AssignmentId,
                    item.role.Code,
                    item.role.DisplayName,
                    item.assignment.OrganisationId,
                    item.assignment.OrganisationUnitId,
                    item.role.IsPrivileged));
            }
        }

        return workspaces;
    }

    public async Task<UserRoleAssignmentEntity?> GetActiveAssignmentAsync(
        string userId,
        Guid assignmentId,
        CancellationToken cancellationToken = default)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        return await _db.UserRoleAssignments
            .SingleOrDefaultAsync(item =>
                item.UserId == userId &&
                item.AssignmentId == assignmentId &&
                item.Status == IdentityStatusCodes.Active &&
                item.EffectiveAtUtc <= now &&
                (item.ExpiresAtUtc == null || item.ExpiresAtUtc > now), cancellationToken);
    }

    public async Task<bool> IsAssignmentCurrentAsync(
        string userId,
        Guid assignmentId,
        string roleCode,
        DateTime? mfaVerifiedAtUtc,
        CancellationToken cancellationToken = default)
    {
        var assignment = await GetActiveAssignmentAsync(userId, assignmentId, cancellationToken);
        if (assignment is null)
        {
            return false;
        }

        var role = await _db.PlatformRoles.AsNoTracking()
            .SingleOrDefaultAsync(item => item.RoleId == assignment.RoleId && item.Code == roleCode && item.IsActive, cancellationToken);
        if (role is null)
        {
            return false;
        }

        var user = await _db.Users.AsNoTracking().SingleOrDefaultAsync(item => item.Id == userId, cancellationToken);
        return user is not null &&
            user.AccountStatus == IdentityStatusCodes.Active &&
            (!role.IsPrivileged ||
             (user.TwoFactorEnabled &&
              mfaVerifiedAtUtc is not null &&
              mfaVerifiedAtUtc.Value >= _timeProvider.GetUtcNow().UtcDateTime.AddHours(-8))) &&
            await HasRequiredMembershipAsync(
                user,
                assignment,
                role.Code,
                _timeProvider.GetUtcNow().UtcDateTime,
                cancellationToken);
    }

    public async Task<UserRoleAssignmentEntity> GrantTutorRoleAsync(
        string userId,
        string reviewerUserId,
        CancellationToken cancellationToken = default)
    {
        var roleId = IdentityCatalog.RoleIdFor(PlatformRoleCodes.Tutor);
        var existing = await _db.UserRoleAssignments
            .SingleOrDefaultAsync(item => item.UserId == userId && item.RoleId == roleId && item.OrganisationId == null &&
                                          item.OrganisationUnitId == null && item.Status == IdentityStatusCodes.Active,
                cancellationToken);
        if (existing is not null)
        {
            return existing;
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var assignment = new UserRoleAssignmentEntity
        {
            UserId = userId,
            RoleId = roleId,
            Status = IdentityStatusCodes.Active,
            AssignedByUserId = reviewerUserId,
            ApprovedByUserId = reviewerUserId,
            ApprovedAtUtc = now,
            EffectiveAtUtc = now,
            LegacyRoleCode = "tutor"
        };
        _db.UserRoleAssignments.Add(assignment);
        _db.RoleAssignmentApprovals.Add(new RoleAssignmentApprovalEntity
        {
            AssignmentId = assignment.AssignmentId,
            RequestedByUserId = reviewerUserId,
            DecidedByUserId = reviewerUserId,
            Status = IdentityStatusCodes.Active,
            DecisionReason = "Tutor application approved after required verification.",
            RequestedAtUtc = now,
            DecidedAtUtc = now
        });
        _db.RoleAssignmentHistory.Add(new RoleAssignmentHistoryEntity
        {
            AssignmentId = assignment.AssignmentId,
            ActorUserId = reviewerUserId,
            Action = "APPROVED",
            Reason = "Tutor application approved after required verification.",
            CorrelationId = Guid.NewGuid().ToString("N"),
            CreatedAtUtc = now
        });
        return assignment;
    }

    private async Task<bool> HasRequiredMembershipAsync(
        LampUser user,
        UserRoleAssignmentEntity assignment,
        string roleCode,
        DateTime now,
        CancellationToken cancellationToken)
    {
        switch (roleCode)
        {
            case PlatformRoleCodes.Learner:
                return true;
            case PlatformRoleCodes.ParentGuardian:
                return await _db.ParentLearnerLinks.AsNoTracking().AnyAsync(link =>
                    link.ParentId == user.Id &&
                    link.Status == "ACTIVE" &&
                    link.RevokedAtUtc == null, cancellationToken);
            case PlatformRoleCodes.Tutor:
                return await _db.TutorApplications.AsNoTracking().AnyAsync(application =>
                    application.UserId == user.Id &&
                    application.Status == TutorApplicationStatuses.Approved &&
                    application.IdentityVerificationStatus == TutorVerificationStatuses.Verified &&
                    application.QualificationVerificationStatus == TutorVerificationStatuses.Verified &&
                    application.SafeguardingVerificationStatus == TutorVerificationStatuses.Verified,
                    cancellationToken);
            case PlatformRoleCodes.Teacher:
            case PlatformRoleCodes.Principal:
            case PlatformRoleCodes.SchoolAdministrator:
                return await _db.InstitutionMemberships.AsNoTracking().AnyAsync(membership =>
                    membership.UserId == user.Id &&
                    membership.RoleAssignmentId == assignment.AssignmentId &&
                    membership.Status == IdentityStatusCodes.Active &&
                    membership.EffectiveAtUtc <= now &&
                    (membership.ExpiresAtUtc == null || membership.ExpiresAtUtc > now) &&
                    (assignment.OrganisationId == null ||
                     _db.Institutions.Any(institution =>
                         institution.InstitutionId == membership.InstitutionId &&
                         institution.OrganisationId == assignment.OrganisationId) &&
                     _db.Organisations.Any(organisation =>
                         organisation.OrganisationId == assignment.OrganisationId &&
                         organisation.Status == IdentityStatusCodes.Active)),
                    cancellationToken);
            case PlatformRoleCodes.DistrictAdministrator:
            case PlatformRoleCodes.EducationGovernanceOfficial:
                return await _db.DistrictMemberships.AsNoTracking().AnyAsync(membership =>
                    membership.UserId == user.Id &&
                    membership.RoleAssignmentId == assignment.AssignmentId &&
                    membership.Status == IdentityStatusCodes.Active &&
                    membership.EffectiveAtUtc <= now &&
                    (membership.ExpiresAtUtc == null || membership.ExpiresAtUtc > now) &&
                    (assignment.OrganisationId == null ||
                     _db.Districts.Any(district =>
                         district.DistrictId == membership.DistrictId &&
                         district.OrganisationId == assignment.OrganisationId) &&
                     _db.Organisations.Any(organisation =>
                         organisation.OrganisationId == assignment.OrganisationId &&
                         organisation.Status == IdentityStatusCodes.Active)),
                    cancellationToken);
            case PlatformRoleCodes.DepartmentAdministrator:
                return await _db.DepartmentAssignments.AsNoTracking().AnyAsync(assignmentRecord =>
                    assignmentRecord.UserId == user.Id &&
                    assignmentRecord.RoleAssignmentId == assignment.AssignmentId &&
                    assignmentRecord.PlatformDepartmentId != null &&
                    assignmentRecord.Status == IdentityStatusCodes.Active &&
                    assignmentRecord.EffectiveAtUtc <= now &&
                    (assignmentRecord.ExpiresAtUtc == null || assignmentRecord.ExpiresAtUtc > now) &&
                    _db.PlatformDepartments.Any(department =>
                        department.DepartmentId == assignmentRecord.PlatformDepartmentId &&
                        department.Status == IdentityStatusCodes.Active),
                    cancellationToken);
            default:
                return roleCode is PlatformRoleCodes.PlatformOwner or
                    PlatformRoleCodes.PlatformOperations or
                    PlatformRoleCodes.PlatformSupport;
        }
    }
}
