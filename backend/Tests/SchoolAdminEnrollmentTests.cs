using System.Security.Claims;
using LampOfWisdom.Backend.Controllers;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Tests;

public static class SchoolAdminEnrollmentTests
{
    public static async Task RunAllTestsAsync()
    {
        await AuthorizedSchoolAdminEnrollsTeacherAndPersistsAssignments();
        await DuplicateEnrolmentIsRejected();
        await UnapprovedSubjectIsRejected();
        await SubjectNotOfferedByInstitutionIsRejected();
        await MissingInstitutionScopeIsRejected();
        await MissingInstitutionMembershipIsRejected();
        Console.WriteLine("School administration enrolment checks passed (6).");
    }

    private static async Task AuthorizedSchoolAdminEnrollsTeacherAndPersistsAssignments()
    {
        await using var fixture = await TestFixture.CreateAsync();
        var controller = fixture.CreateController();
        var result = await controller.EnrollStaff(fixture.ValidRequest(), CancellationToken.None);

        Assert(result is CreatedAtActionResult, "An authorized principal should receive a created response.");
        Assert(await fixture.Db.UserRoleAssignments.CountAsync(item =>
            item.UserId == fixture.Teacher.Id &&
            item.RoleId == IdentityCatalog.RoleIdFor(PlatformRoleCodes.Teacher) &&
            item.OrganisationId == fixture.Organisation.OrganisationId &&
            item.Status == IdentityStatusCodes.Active) == 1, "The teacher role must be persisted without changing other role assignments.");
        var roleAssignment = await fixture.Db.UserRoleAssignments.SingleAsync(item =>
            item.UserId == fixture.Teacher.Id && item.RoleId == IdentityCatalog.RoleIdFor(PlatformRoleCodes.Teacher));
        Assert(await fixture.Db.InstitutionMemberships.AnyAsync(item =>
            item.UserId == fixture.Teacher.Id &&
            item.InstitutionId == fixture.Institution.InstitutionId &&
            item.RoleAssignmentId == roleAssignment.AssignmentId &&
            item.Status == IdentityStatusCodes.Active), "An active institution membership must be persisted.");
        Assert(await fixture.Db.ResourceAssignments.AnyAsync(item =>
            item.UserId == fixture.Teacher.Id &&
            item.RoleAssignmentId == roleAssignment.AssignmentId &&
            item.ResourceType == "teacher_subject_grade_9" &&
            item.ResourceId == "math-g9" &&
            item.Status == IdentityStatusCodes.Active), "The approved subject and grade assignment must be persisted.");
        Assert(await fixture.Db.RoleAssignmentHistory.AnyAsync(item =>
            item.AssignmentId == roleAssignment.AssignmentId && item.Action == "APPROVED"), "Role assignment history must be recorded.");
        Assert(await fixture.Db.MembershipHistory.AnyAsync(item =>
            item.InstitutionMembershipId != null && item.ActorUserId == fixture.Admin.Id), "Institution membership history must be recorded.");
        Assert(await fixture.Db.SecurityAuditEvents.AnyAsync(item =>
            item.Action == "institution.teacher.enrollment" &&
            item.TargetUserId == fixture.Teacher.Id &&
            item.OrganisationId == fixture.Organisation.OrganisationId), "The enrolment must be recorded in the security audit log.");
        var workspaces = await new RoleAssignmentService(fixture.Db, TimeProvider.System)
            .GetAvailableWorkspacesAsync(fixture.Teacher.Id);
        Assert(workspaces.Any(workspace =>
            workspace.RoleCode == PlatformRoleCodes.Teacher &&
            workspace.OrganisationId == fixture.Organisation.OrganisationId),
            "The persisted membership should make the teacher workspace available after authorization.");

        var rosterResult = await fixture.CreateController().GetStaff(CancellationToken.None);
        Assert(rosterResult is OkObjectResult { Value: IReadOnlyList<SchoolStaffMemberResponse> roster } &&
               roster.Count == 1 &&
               roster[0].Assignments.Single().SubjectName == "Mathematics",
            "The roster endpoint should return the persisted staff and approved subject assignment.");
    }

    private static async Task DuplicateEnrolmentIsRejected()
    {
        await using var fixture = await TestFixture.CreateAsync();
        var controller = fixture.CreateController();
        Assert(await controller.EnrollStaff(fixture.ValidRequest(), CancellationToken.None) is CreatedAtActionResult,
            "The initial enrolment should succeed.");

        var duplicate = await fixture.CreateController().EnrollStaff(fixture.ValidRequest(), CancellationToken.None);
        Assert(duplicate is ConflictObjectResult, "A second active teacher role for the same institution must be rejected.");
        Assert(await fixture.Db.UserRoleAssignments.CountAsync(item =>
            item.UserId == fixture.Teacher.Id && item.RoleId == IdentityCatalog.RoleIdFor(PlatformRoleCodes.Teacher)) == 1,
            "A duplicate request must not create another role assignment.");
    }

    private static async Task UnapprovedSubjectIsRejected()
    {
        await using var fixture = await TestFixture.CreateAsync();
        var request = fixture.ValidRequest();
        request.Assignments[0].SubjectId = "candidate-subject";
        var result = await fixture.CreateController().EnrollStaff(request, CancellationToken.None);

        Assert(result is ConflictObjectResult, "Unapproved subjects must not be assigned.");
        Assert(await fixture.Db.UserRoleAssignments.CountAsync(item => item.UserId == fixture.Teacher.Id) == 0,
            "Rejected subject assignments must not create a role assignment.");
    }

    private static async Task SubjectNotOfferedByInstitutionIsRejected()
    {
        await using var fixture = await TestFixture.CreateAsync();
        fixture.Db.InstitutionSubjectOfferings.Add(new InstitutionSubjectOfferingEntity
        {
            InstitutionId = fixture.Institution.InstitutionId,
            SubjectId = "math-g9",
            AcademicYear = DateTime.UtcNow.Year,
            SourceAuthority = "Test authority",
            SourceDocument = "Test document",
            SourceUrl = "https://example.org/offerings",
            VerificationStatus = "PENDING_VERIFICATION",
            ApprovedForUse = false
        });
        await fixture.Db.SaveChangesAsync();

        var result = await fixture.CreateController().EnrollStaff(fixture.ValidRequest(), CancellationToken.None);

        Assert(result is ConflictObjectResult, "A subject listed in unapproved institution offerings must be rejected.");
        Assert(await fixture.Db.UserRoleAssignments.CountAsync(item => item.UserId == fixture.Teacher.Id) == 0,
            "Rejected institution offerings must not create a teacher role.");
    }

    private static async Task MissingInstitutionScopeIsRejected()
    {
        await using var fixture = await TestFixture.CreateAsync();
        var result = await fixture.CreateController(includeActiveRoleClaim: false)
            .EnrollStaff(fixture.ValidRequest(), CancellationToken.None);

        Assert(result is ForbidResult, "Requests without an active institution role assignment must be denied.");
        Assert(await fixture.Db.UserRoleAssignments.CountAsync(item => item.UserId == fixture.Teacher.Id) == 0,
            "Unauthorized enrolment must not persist a teacher role.");
    }

    private static async Task MissingInstitutionMembershipIsRejected()
    {
        await using var fixture = await TestFixture.CreateAsync();
        var membership = await fixture.Db.InstitutionMemberships.SingleAsync(item => item.UserId == fixture.Admin.Id);
        membership.Status = IdentityStatusCodes.Revoked;
        await fixture.Db.SaveChangesAsync();

        var result = await fixture.CreateController().EnrollStaff(fixture.ValidRequest(), CancellationToken.None);

        Assert(result is ForbidResult, "A school role without an active institution membership must be denied.");
        Assert(await fixture.Db.UserRoleAssignments.CountAsync(item => item.UserId == fixture.Teacher.Id) == 0,
            "Requests without a valid institution membership must not persist a teacher role.");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException($"School administration test failed: {message}");
        }
    }

    private sealed class TestFixture : IAsyncDisposable
    {
        private readonly ServiceProvider _provider;
        private readonly AsyncServiceScope _scope;
        private readonly IRoleAssignmentService _roleAssignmentService;
        private readonly TimeProvider _timeProvider = TimeProvider.System;

        private TestFixture(ServiceProvider provider, AsyncServiceScope scope)
        {
            _provider = provider;
            _scope = scope;
            Db = scope.ServiceProvider.GetRequiredService<LampDbContext>();
            UserManager = scope.ServiceProvider.GetRequiredService<UserManager<LampUser>>();
            Admin = new LampUser
            {
                Id = "principal-user",
                UserName = "principal@example.org",
                NormalizedUserName = "PRINCIPAL@EXAMPLE.ORG",
                Email = "principal@example.org",
                NormalizedEmail = "PRINCIPAL@EXAMPLE.ORG",
                EmailConfirmed = true,
                DisplayName = "Principal",
                AccountStatus = IdentityStatusCodes.Active
            };
            Teacher = new LampUser
            {
                Id = "teacher-user",
                UserName = "teacher@example.org",
                NormalizedUserName = "TEACHER@EXAMPLE.ORG",
                Email = "teacher@example.org",
                NormalizedEmail = "TEACHER@EXAMPLE.ORG",
                EmailConfirmed = true,
                DisplayName = "Teacher",
                AccountStatus = IdentityStatusCodes.Active
            };

            var institutionType = new OrganisationTypeEntity
            {
                OrganisationTypeId = Guid.Parse("30000000-0000-0000-0000-000000000004"),
                Code = "INSTITUTION",
                DisplayName = "Institution"
            };
            var principalRole = new RoleEntity
            {
                RoleId = IdentityCatalog.RoleIdFor(PlatformRoleCodes.Principal),
                Code = PlatformRoleCodes.Principal,
                DisplayName = "Principal",
                IsActive = true
            };
            var teacherRole = new RoleEntity
            {
                RoleId = IdentityCatalog.RoleIdFor(PlatformRoleCodes.Teacher),
                Code = PlatformRoleCodes.Teacher,
                DisplayName = "Teacher",
                IsActive = true
            };
            Db.OrganisationTypes.Add(institutionType);
            Db.PlatformRoles.AddRange(principalRole, teacherRole);
            Db.Users.AddRange(Admin, Teacher);

            Organisation = new OrganisationEntity
            {
                OrganisationTypeId = institutionType.OrganisationTypeId,
                Name = "Test School",
                Status = IdentityStatusCodes.Active
            };
            Institution = new InstitutionEntity
            {
                OrganisationId = Organisation.OrganisationId,
                InstitutionType = "SCHOOL"
            };
            var adminAssignment = new UserRoleAssignmentEntity
            {
                UserId = Admin.Id,
                RoleId = principalRole.RoleId,
                Status = IdentityStatusCodes.Active,
                OrganisationId = Organisation.OrganisationId,
                EffectiveAtUtc = DateTime.UtcNow,
                AssignedByUserId = Admin.Id,
                ApprovedByUserId = Admin.Id,
                ApprovedAtUtc = DateTime.UtcNow
            };
            ActiveRoleAssignment = adminAssignment;

            Db.Organisations.Add(Organisation);
            Db.Institutions.Add(Institution);
            Db.UserRoleAssignments.Add(adminAssignment);
            Db.InstitutionMemberships.Add(new InstitutionMembershipEntity
            {
                UserId = Admin.Id,
                InstitutionId = Institution.InstitutionId,
                RoleAssignmentId = adminAssignment.AssignmentId,
                Responsibility = "PRINCIPAL",
                Status = IdentityStatusCodes.Active,
                AssignedByUserId = Admin.Id,
                ApprovedByUserId = Admin.Id,
                ApprovedAtUtc = DateTime.UtcNow
            });
            Db.CurriculumSubjectRecords.Add(new CurriculumSubjectRecordEntity
            {
                SubjectId = "math-g9",
                CanonicalSubjectId = "math-g9",
                Country = "South Africa",
                EducationSystem = "South African National Curriculum Statement (NCS)",
                Curriculum = "CAPS",
                CurriculumVersion = "test",
                PolicyVersion = "test",
                Grade = 9,
                Phase = "Senior",
                SubjectName = "Mathematics",
                Category = "Core",
                Classification = "CORE",
                SelectionGroup = "core",
                IsSelectable = true,
                SourceAuthority = "Test authority",
                SourceDocument = "Test document",
                SourceUrl = "https://example.org/curriculum",
                VerificationStatus = "APPROVED_FOR_USE",
                ApprovedForSelection = true
            });
            _roleAssignmentService = new TestRoleAssignmentService(adminAssignment);
        }

        public LampDbContext Db { get; }
        public UserManager<LampUser> UserManager { get; }
        public LampUser Admin { get; }
        public LampUser Teacher { get; }
        public OrganisationEntity Organisation { get; }
        public InstitutionEntity Institution { get; }
        public UserRoleAssignmentEntity ActiveRoleAssignment { get; }

        public static async Task<TestFixture> CreateAsync()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddDbContext<LampDbContext>(options =>
                options.UseInMemoryDatabase($"school-enrollment-{Guid.NewGuid():N}"));
            services.AddIdentityCore<LampUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<LampDbContext>();
            var provider = services.BuildServiceProvider();
            var scope = provider.CreateAsyncScope();
            var fixture = new TestFixture(provider, scope);
            await fixture.Db.SaveChangesAsync();
            return fixture;
        }

        public StaffEnrollmentRequest ValidRequest() => new()
        {
            TeacherEmail = Teacher.Email!,
            Country = "South Africa",
            EducationSystem = "South African National Curriculum Statement (NCS)",
            Curriculum = "CAPS",
            Assignments = new List<StaffTeachingAssignmentRequest>
            {
                new() { SubjectId = "math-g9", Grade = 9 }
            }
        };

        public SchoolAdminController CreateController(bool includeActiveRoleClaim = true)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, Admin.Id),
                new("role", PlatformRoleCodes.Principal)
            };
            if (includeActiveRoleClaim)
            {
                claims.Add(new Claim("role_assignment_id", ActiveRoleAssignment.AssignmentId.ToString("D")));
            }

            var httpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test"))
            };
            httpContext.Request.Path = "/api/v1/school/staff/enroll";
            var audit = new SecurityAuditService(
                Db,
                new HttpContextAccessor { HttpContext = httpContext },
                _timeProvider);
            var controller = new SchoolAdminController(
                Db,
                UserManager,
                _roleAssignmentService,
                audit,
                _timeProvider,
                NullLogger<SchoolAdminController>.Instance)
            {
                ControllerContext = new ControllerContext { HttpContext = httpContext }
            };
            return controller;
        }

        public async ValueTask DisposeAsync()
        {
            await _scope.DisposeAsync();
            await _provider.DisposeAsync();
        }
    }

    private sealed class TestRoleAssignmentService(UserRoleAssignmentEntity activeAssignment) : IRoleAssignmentService
    {
        public Task<IReadOnlyList<RoleWorkspace>> GetAvailableWorkspacesAsync(
            string userId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<RoleWorkspace>>(Array.Empty<RoleWorkspace>());

        public Task<UserRoleAssignmentEntity?> GetActiveAssignmentAsync(
            string userId,
            Guid assignmentId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<UserRoleAssignmentEntity?>(
                userId == activeAssignment.UserId && assignmentId == activeAssignment.AssignmentId
                    ? activeAssignment
                    : null);

        public Task<bool> IsAssignmentCurrentAsync(
            string userId,
            Guid assignmentId,
            string roleCode,
            DateTime? mfaVerifiedAtUtc,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(false);

        public Task<UserRoleAssignmentEntity> GrantTutorRoleAsync(
            string userId,
            string reviewerUserId,
            CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }
}
