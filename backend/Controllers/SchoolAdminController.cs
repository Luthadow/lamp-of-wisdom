using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Authorize(Roles = PlatformRoleCodes.Principal + "," + PlatformRoleCodes.SchoolAdministrator)]
[Route("api/v1/school")]
public sealed class SchoolAdminController : ControllerBase
{
    private const string TeachingAssignmentResourcePrefix = "teacher_subject_grade_";
    private readonly LampDbContext _db;
    private readonly UserManager<LampUser> _userManager;
    private readonly IRoleAssignmentService _roleAssignments;
    private readonly ISecurityAuditService _securityAudit;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<SchoolAdminController> _logger;

    public SchoolAdminController(
        LampDbContext db,
        UserManager<LampUser> userManager,
        IRoleAssignmentService roleAssignments,
        ISecurityAuditService securityAudit,
        TimeProvider timeProvider,
        ILogger<SchoolAdminController> logger)
    {
        _db = db;
        _userManager = userManager;
        _roleAssignments = roleAssignments;
        _securityAudit = securityAudit;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    [HttpGet("staff")]
    [ProducesResponseType(typeof(IReadOnlyList<SchoolStaffMemberResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStaff(CancellationToken cancellationToken)
    {
        var scope = await ResolveInstitutionScopeAsync(cancellationToken);
        if (scope is null)
        {
            return Forbid();
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var teacherRoleId = IdentityCatalog.RoleIdFor(PlatformRoleCodes.Teacher);
        var staff = await (
            from membership in _db.InstitutionMemberships.AsNoTracking()
            join assignment in _db.UserRoleAssignments.AsNoTracking()
                on membership.RoleAssignmentId equals assignment.AssignmentId
            join user in _userManager.Users.AsNoTracking()
                on membership.UserId equals user.Id
            where membership.InstitutionId == scope.Institution.InstitutionId &&
                  membership.Status == IdentityStatusCodes.Active &&
                  membership.EffectiveAtUtc <= now &&
                  (membership.ExpiresAtUtc == null || membership.ExpiresAtUtc > now) &&
                  assignment.RoleId == teacherRoleId &&
                  assignment.Status == IdentityStatusCodes.Active &&
                  assignment.OrganisationId == scope.Institution.OrganisationId &&
                  assignment.OrganisationUnitId == null &&
                  assignment.EffectiveAtUtc <= now &&
                  (assignment.ExpiresAtUtc == null || assignment.ExpiresAtUtc > now)
            orderby user.DisplayName, user.Email
            select new
            {
                user.Id,
                user.DisplayName,
                user.Email,
                assignment.AssignmentId
            })
            .ToListAsync(cancellationToken);

        var assignmentIds = staff.Select(item => item.AssignmentId).ToArray();
        var resources = await _db.ResourceAssignments.AsNoTracking()
            .Where(resource =>
                assignmentIds.Contains(resource.RoleAssignmentId) &&
                resource.Status == IdentityStatusCodes.Active &&
                resource.EffectiveAtUtc <= now &&
                (resource.ExpiresAtUtc == null || resource.ExpiresAtUtc > now) &&
                resource.ResourceType.StartsWith(TeachingAssignmentResourcePrefix))
            .ToListAsync(cancellationToken);

        var parsedAssignments = resources
            .Select(resource => TryParseTeachingAssignment(resource, out var grade)
                ? new { Resource = resource, Grade = grade }
                : null)
            .Where(item => item is not null)
            .Select(item => item!)
            .ToArray();
        var subjectIds = parsedAssignments
            .Select(item => item.Resource.ResourceId)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        var subjectNames = await _db.CurriculumSubjectRecords.AsNoTracking()
            .Where(subject => subjectIds.Contains(subject.SubjectId))
            .ToDictionaryAsync(subject => subject.SubjectId, subject => subject.SubjectName, cancellationToken);

        var response = staff.Select(item => new SchoolStaffMemberResponse(
            item.Id,
            item.DisplayName,
            item.Email ?? string.Empty,
            parsedAssignments
                .Where(assignment => assignment.Resource.RoleAssignmentId == item.AssignmentId)
                .Select(assignment => new SchoolStaffTeachingAssignmentResponse(
                    assignment.Resource.ResourceId,
                    subjectNames.GetValueOrDefault(assignment.Resource.ResourceId) ?? "Catalogue record unavailable",
                    assignment.Grade))
                .OrderBy(assignment => assignment.Grade)
                .ThenBy(assignment => assignment.SubjectName, StringComparer.Ordinal)
                .ToArray()))
            .ToArray();

        return Ok(response);
    }

    [HttpPost("staff/enroll")]
    [ProducesResponseType(typeof(SchoolStaffMemberResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> EnrollStaff(
        [FromBody] StaffEnrollmentRequest request,
        CancellationToken cancellationToken)
    {
        var scope = await ResolveInstitutionScopeAsync(cancellationToken);
        if (scope is null)
        {
            return Forbid();
        }

        if (string.IsNullOrWhiteSpace(request.TeacherEmail) ||
            request.Assignments is null ||
            request.Assignments.Count == 0 ||
            request.Assignments.Any(item =>
                string.IsNullOrWhiteSpace(item.SubjectId) ||
                item.SubjectId.Length > 180 ||
                item.Grade is < 4 or > 12) ||
            request.Assignments
                .Select(item => (item.SubjectId, item.Grade))
                .Distinct()
                .Count() != request.Assignments.Count)
        {
            return BadRequest(new
            {
                code = "INVALID_TEACHING_ASSIGNMENTS",
                message = "Provide distinct subject and grade assignments for grades 4 through 12."
            });
        }

        var teacher = await _userManager.FindByEmailAsync(request.TeacherEmail.Trim());
        if (teacher is null)
        {
            return NotFound(new
            {
                code = "VERIFIED_TEACHER_ACCOUNT_REQUIRED",
                message = "The teacher must first create an account and verify its email address."
            });
        }

        if (!teacher.EmailConfirmed || teacher.AccountStatus != IdentityStatusCodes.Active)
        {
            return Conflict(new
            {
                code = "VERIFIED_TEACHER_ACCOUNT_REQUIRED",
                message = "The teacher must verify and activate their account before school enrolment."
            });
        }

        var country = request.Country.Trim();
        var educationSystem = request.EducationSystem.Trim();
        var curriculum = request.Curriculum.Trim();
        var requestedSubjects = request.Assignments.Select(item => item.SubjectId).Distinct(StringComparer.Ordinal).ToArray();
        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        var officialRecords = await _db.CurriculumSubjectRecords.AsNoTracking()
            .Where(subject =>
                requestedSubjects.Contains(subject.SubjectId) &&
                subject.Country == country &&
                subject.EducationSystem == educationSystem &&
                subject.Curriculum == curriculum &&
                subject.IsSelectable &&
                subject.ApprovedForSelection &&
                subject.VerificationStatus == "APPROVED_FOR_USE" &&
                (subject.EffectiveFrom == null || subject.EffectiveFrom <= today) &&
                (subject.EffectiveTo == null || subject.EffectiveTo >= today))
            .Select(subject => new { subject.SubjectId, subject.SubjectName, subject.Grade })
            .ToListAsync(cancellationToken);

        var officialPairs = officialRecords
            .Select(item => (item.SubjectId, item.Grade))
            .ToHashSet();
        if (request.Assignments.Any(item => !officialPairs.Contains((item.SubjectId, item.Grade))))
        {
            return Conflict(new
            {
                code = "TEACHING_SUBJECT_NOT_APPROVED",
                message = "Every teaching assignment must match a selectable, currently effective, approved subject for the selected jurisdiction, framework, and grade."
            });
        }

        var currentOfferings = await _db.InstitutionSubjectOfferings.AsNoTracking()
            .Where(offering =>
                offering.InstitutionId == scope.Institution.InstitutionId &&
                offering.AcademicYear == today.Year)
            .Select(offering => new
            {
                offering.SubjectId,
                offering.ApprovedForUse,
                offering.VerificationStatus,
                offering.EffectiveFrom,
                offering.EffectiveTo
            })
            .ToListAsync(cancellationToken);
        if (currentOfferings.Count > 0)
        {
            var approvedOfferings = currentOfferings
                .Where(offering =>
                    offering.ApprovedForUse &&
                    offering.VerificationStatus == "APPROVED_FOR_USE" &&
                    (offering.EffectiveFrom == null || offering.EffectiveFrom <= today) &&
                    (offering.EffectiveTo == null || offering.EffectiveTo >= today))
                .Select(offering => offering.SubjectId)
                .ToHashSet(StringComparer.Ordinal);
            if (request.Assignments.Any(item => !approvedOfferings.Contains(item.SubjectId)))
            {
                return Conflict(new
                {
                    code = "TEACHING_SUBJECT_NOT_OFFERED",
                    message = "A teaching subject is not verified as offered by this institution for the current academic year."
                });
            }
        }

        var teacherRoleId = IdentityCatalog.RoleIdFor(PlatformRoleCodes.Teacher);
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var roleAssignmentId = Guid.NewGuid();
        var enrollmentCreated = false;
        var duplicateEnrollment = false;

        try
        {
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                _db.ChangeTracker.Clear();
                await using var transaction = _db.Database.IsRelational()
                    ? await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancellationToken)
                    : null;

                var existingAssignment = await _db.UserRoleAssignments
                    .SingleOrDefaultAsync(assignment =>
                        assignment.UserId == teacher.Id &&
                        assignment.RoleId == teacherRoleId &&
                        assignment.OrganisationId == scope.Institution.OrganisationId &&
                        assignment.OrganisationUnitId == null &&
                        (assignment.Status == IdentityStatusCodes.Active ||
                         assignment.Status == IdentityStatusCodes.PendingApproval),
                        cancellationToken);
                if (existingAssignment is not null)
                {
                    duplicateEnrollment = existingAssignment.AssignmentId != roleAssignmentId;
                    enrollmentCreated = !duplicateEnrollment;
                    return;
                }

                var roleAssignment = new UserRoleAssignmentEntity
                {
                    AssignmentId = roleAssignmentId,
                    UserId = teacher.Id,
                    RoleId = teacherRoleId,
                    Status = IdentityStatusCodes.Active,
                    OrganisationId = scope.Institution.OrganisationId,
                    AssignedByUserId = scope.ActorUserId,
                    ApprovedByUserId = scope.ActorUserId,
                    ApprovedAtUtc = now,
                    EffectiveAtUtc = now,
                    LegacyRoleCode = PlatformRoleCodes.Teacher
                };
                var membership = new InstitutionMembershipEntity
                {
                    UserId = teacher.Id,
                    InstitutionId = scope.Institution.InstitutionId,
                    RoleAssignmentId = roleAssignment.AssignmentId,
                    Responsibility = "TEACHER",
                    Status = IdentityStatusCodes.Active,
                    EffectiveAtUtc = now,
                    AssignedByUserId = scope.ActorUserId,
                    ApprovedByUserId = scope.ActorUserId,
                    ApprovedAtUtc = now
                };

                _db.UserRoleAssignments.Add(roleAssignment);
                _db.RoleAssignmentApprovals.Add(new RoleAssignmentApprovalEntity
                {
                    AssignmentId = roleAssignment.AssignmentId,
                    RequestedByUserId = scope.ActorUserId,
                    DecidedByUserId = scope.ActorUserId,
                    Status = IdentityStatusCodes.Active,
                    DecisionReason = "Teacher enrolled by an authorised institution administrator.",
                    RequestedAtUtc = now,
                    DecidedAtUtc = now
                });
                _db.RoleAssignmentHistory.Add(new RoleAssignmentHistoryEntity
                {
                    AssignmentId = roleAssignment.AssignmentId,
                    ActorUserId = scope.ActorUserId,
                    Action = "APPROVED",
                    Reason = "Teacher enrolled by an authorised institution administrator.",
                    CorrelationId = HttpContext.TraceIdentifier,
                    CreatedAtUtc = now
                });
                _db.InstitutionMemberships.Add(membership);
                _db.MembershipHistory.Add(new MembershipHistoryEntity
                {
                    InstitutionMembershipId = membership.MembershipId,
                    ActorUserId = scope.ActorUserId,
                    Action = "CREATED",
                    Reason = "Teacher enrolled by an authorised institution administrator.",
                    CorrelationId = HttpContext.TraceIdentifier,
                    CreatedAtUtc = now
                });
                _db.ResourceAssignments.AddRange(request.Assignments.Select(item => new ResourceAssignmentEntity
                {
                    UserId = teacher.Id,
                    RoleAssignmentId = roleAssignment.AssignmentId,
                    ResourceType = $"{TeachingAssignmentResourcePrefix}{item.Grade}",
                    ResourceId = item.SubjectId,
                    Status = IdentityStatusCodes.Active,
                    EffectiveAtUtc = now,
                    AssignedByUserId = scope.ActorUserId
                }));

                await _securityAudit.RecordAsync(
                    "institution.teacher.enrollment",
                    "SUCCEEDED",
                    Request.Path.Value ?? "api/v1/school/staff/enroll",
                    actorUserId: scope.ActorUserId,
                    targetUserId: teacher.Id,
                    organisationId: scope.Institution.OrganisationId,
                    resourceType: "teacher_role_assignment",
                    resourceId: roleAssignment.AssignmentId.ToString("D"),
                    cancellationToken: cancellationToken);

                if (transaction is not null)
                {
                    await transaction.CommitAsync(cancellationToken);
                }

                enrollmentCreated = true;
            });

            if (duplicateEnrollment)
            {
                return Conflict(new
                {
                    code = "TEACHER_ALREADY_ENROLLED",
                    message = "This account already has a teacher role assignment for this institution."
                });
            }

            if (!enrollmentCreated)
            {
                throw new InvalidOperationException("Teacher enrolment completed without a confirmed database assignment.");
            }

            var assignments = officialRecords
                .Where(subject => request.Assignments.Any(item =>
                    item.SubjectId == subject.SubjectId && item.Grade == subject.Grade))
                .Select(subject => new SchoolStaffTeachingAssignmentResponse(
                    subject.SubjectId,
                    subject.SubjectName,
                    subject.Grade))
                .ToArray();
            return CreatedAtAction(
                nameof(GetStaff),
                null,
                new SchoolStaffMemberResponse(
                    teacher.Id,
                    teacher.DisplayName,
                    teacher.Email ?? string.Empty,
                    assignments));
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            _logger.LogInformation(
                exception,
                "Concurrent duplicate teacher enrolment rejected for institution {InstitutionId}.",
                scope.Institution.InstitutionId);
            return Conflict(new
            {
                code = "TEACHER_ALREADY_ENROLLED",
                message = "This account was enrolled by another request. Refresh the staff roster."
            });
        }
    }

    private async Task<InstitutionScope?> ResolveInstitutionScopeAsync(CancellationToken cancellationToken)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (string.IsNullOrWhiteSpace(actorUserId) ||
            !Guid.TryParse(User.FindFirstValue("role_assignment_id"), out var activeAssignmentId))
        {
            return null;
        }

        var assignment = await _roleAssignments.GetActiveAssignmentAsync(
            actorUserId,
            activeAssignmentId,
            cancellationToken);
        if (assignment is null ||
            assignment.OrganisationId is null ||
            assignment.OrganisationUnitId is not null)
        {
            return null;
        }

        var roleCode = await _db.PlatformRoles.AsNoTracking()
            .Where(role => role.RoleId == assignment.RoleId)
            .Select(role => role.Code)
            .SingleOrDefaultAsync(cancellationToken);
        if (roleCode is not (PlatformRoleCodes.Principal or PlatformRoleCodes.SchoolAdministrator))
        {
            return null;
        }

        var institution = await _db.Institutions.AsNoTracking()
            .SingleOrDefaultAsync(item => item.OrganisationId == assignment.OrganisationId, cancellationToken);
        if (institution is null ||
            !await _db.Organisations.AsNoTracking().AnyAsync(
                organisation =>
                    organisation.OrganisationId == assignment.OrganisationId &&
                    organisation.Status == IdentityStatusCodes.Active,
                cancellationToken) ||
            !await _db.InstitutionMemberships.AsNoTracking().AnyAsync(membership =>
                membership.UserId == actorUserId &&
                membership.InstitutionId == institution.InstitutionId &&
                membership.RoleAssignmentId == assignment.AssignmentId &&
                membership.Status == IdentityStatusCodes.Active &&
                membership.EffectiveAtUtc <= _timeProvider.GetUtcNow().UtcDateTime &&
                (membership.ExpiresAtUtc == null || membership.ExpiresAtUtc > _timeProvider.GetUtcNow().UtcDateTime),
                cancellationToken))
        {
            return null;
        }

        return new InstitutionScope(actorUserId, institution);
    }

    private static bool TryParseTeachingAssignment(ResourceAssignmentEntity resource, out int grade)
    {
        grade = 0;
        return resource.ResourceType.StartsWith(TeachingAssignmentResourcePrefix, StringComparison.Ordinal) &&
               int.TryParse(resource.ResourceType.AsSpan(TeachingAssignmentResourcePrefix.Length), out grade) &&
               grade is >= 4 and <= 12;
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (current is PostgresException postgresException &&
                postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                return true;
            }
        }

        return false;
    }

    private sealed record InstitutionScope(string ActorUserId, InstitutionEntity Institution);
}

public sealed class StaffEnrollmentRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(320)]
    public string TeacherEmail { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Country { get; set; } = string.Empty;

    [Required]
    [MaxLength(160)]
    public string EducationSystem { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Curriculum { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    [MaxLength(40)]
    public List<StaffTeachingAssignmentRequest> Assignments { get; set; } = new();
}

public sealed class StaffTeachingAssignmentRequest
{
    [Required]
    [MaxLength(180)]
    public string SubjectId { get; set; } = string.Empty;

    [Range(4, 12)]
    public int Grade { get; set; }
}

public sealed record SchoolStaffMemberResponse(
    string UserId,
    string DisplayName,
    string Email,
    IReadOnlyList<SchoolStaffTeachingAssignmentResponse> Assignments);

public sealed record SchoolStaffTeachingAssignmentResponse(
    string SubjectId,
    string SubjectName,
    int Grade);
