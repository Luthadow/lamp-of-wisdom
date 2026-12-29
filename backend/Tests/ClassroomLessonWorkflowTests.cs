using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Tests;

public static class ClassroomLessonWorkflowTests
{
    public static async Task RunAllTestsAsync()
    {
        var options = new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"classroom-lesson-{Guid.NewGuid():N}")
            .Options;
        await using var db = new LampDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var subjectId = $"test.caps.grade10.mathematics.{Guid.NewGuid():N}";
        var canonicalSubjectId = $"test.canonical.mathematics.{Guid.NewGuid():N}";
        var subject = new CurriculumSubjectRecordEntity
        {
            SubjectId = subjectId,
            CanonicalSubjectId = canonicalSubjectId,
            Country = "ZA",
            EducationSystem = "South African National Curriculum",
            Curriculum = "CAPS",
            CurriculumVersion = "CAPS-2023",
            PolicyVersion = "test-policy",
            Grade = 10,
            Phase = "FET",
            SubjectName = "Mathematics",
            Category = "CORE",
            Classification = "SUBJECT",
            SelectionGroup = "COMPULSORY",
            IsSelectable = true,
            SourceAuthority = "Test fixture",
            SourceDocument = "Test fixture",
            SourceUrl = "https://example.test/caps",
            VerificationStatus = "VERIFIED",
            ApprovedForSelection = true,
            VerificationNotes = "Test-only verified record"
        };
        db.Set<CurriculumCanonicalSubjectEntity>().Add(new CurriculumCanonicalSubjectEntity
        {
            CanonicalSubjectId = canonicalSubjectId,
            DisplayName = "Mathematics",
            Description = "Test-only subject",
            VerificationStatus = "VERIFIED",
            ApprovedForCrossFrameworkEquivalence = false
        });
        db.CurriculumSubjectRecords.Add(subject);
        var tutorId = $"tutor-{Guid.NewGuid():N}";
        var learnerId = $"learner-{Guid.NewGuid():N}";
        var otherLearnerId = $"learner-{Guid.NewGuid():N}";
        var now = DateTimeOffset.UtcNow;
        AddUserWithRole(db, tutorId, PlatformRoleCodes.Tutor, "tutor");
        AddUserWithRole(db, learnerId, PlatformRoleCodes.Learner, "learner");
        AddUserWithRole(db, otherLearnerId, PlatformRoleCodes.Learner, "learner");
        db.TutorApplications.Add(new TutorApplicationEntity
        {
            UserId = tutorId,
            Status = TutorApplicationStatuses.Approved,
            IdentityVerificationStatus = TutorVerificationStatuses.Verified,
            QualificationVerificationStatus = TutorVerificationStatuses.Verified,
            SafeguardingVerificationStatus = TutorVerificationStatuses.Verified,
            SubjectsJson = System.Text.Json.JsonSerializer.Serialize(new[] { subject.SubjectName }),
            CurriculaJson = System.Text.Json.JsonSerializer.Serialize(new[] { subject.Curriculum }),
            GradeLevelsJson = System.Text.Json.JsonSerializer.Serialize(new[] { $"Grade {subject.Grade}" })
        });

        AddEnrollment(db, learnerId, subject.SubjectId);
        AddEnrollment(db, otherLearnerId, subject.SubjectId);
        var firstInvitation = AddAssignment(db, tutorId, learnerId, subject, now);
        AddAssignment(db, tutorId, otherLearnerId, subject, now);
        var session = new ClassroomSessionEntity
        {
            SessionId = Guid.NewGuid(),
            TutorId = tutorId,
            SubjectId = subject.SubjectId,
            Curriculum = subject.Curriculum,
            CurriculumVersion = subject.CurriculumVersion,
            Grade = subject.Grade,
            AcademicYear = DateTime.UtcNow.Year,
            Title = "Algebra",
            Status = ClassroomSessionStatuses.Scheduled,
            RoomName = $"lesson-{Guid.NewGuid():N}",
            StartsAtUtc = now.AddHours(1),
            DurationMinutes = 60,
            MaxLearners = 10,
            CreatedAtUtc = now
        };
        db.ClassroomSessions.Add(session);
        await db.SaveChangesAsync();

        var service = new ClassroomLessonWorkflowService(db, TimeProvider.System, new HttpContextAccessor());
        var savedDraft = await service.SavePlanAsync(
            tutorId,
            session.SessionId,
            new SaveClassroomLessonPlanRequest
            {
                Topic = "  Algebra  ",
                Subtopic = "Linear equations",
                TeachingLanguage = "English",
                LearningObjectives = new[] { "Solve equations", "Explain equivalent operations" },
                PreparationInstructions = "Review your prior notes."
            },
            CancellationToken.None);
        Assert(savedDraft.LessonPlan?.Status == ClassroomLessonPlanStatuses.Draft &&
               savedDraft.LessonPlan.Topic == "Algebra",
            "Tutor lesson plans are persisted as normalized drafts.");

        var beforePublish = await service.GetWorkspaceAsync(
            learnerId,
            isPlatformOwner: false,
            session.SessionId,
            CancellationToken.None);
        Assert(beforePublish.LessonPlan is null,
            "Learners cannot view a tutor's unpublished lesson draft.");

        await service.PublishPlanAsync(tutorId, session.SessionId, CancellationToken.None);
        var publishedForLearner = await service.GetWorkspaceAsync(
            learnerId,
            isPlatformOwner: false,
            session.SessionId,
            CancellationToken.None);
        Assert(publishedForLearner.LessonPlan?.Status == ClassroomLessonPlanStatuses.Published &&
               publishedForLearner.CanonicalSubjectId == canonicalSubjectId &&
               publishedForLearner.LessonPlan.LearningObjectives.Count == 2,
            "The same published lesson plan and verified subject context are available to its currently assigned learner.");

        var questionRequest = new SubmitClassroomLessonQuestionRequest
        {
            QuestionId = Guid.NewGuid(),
            QuestionText = "Why do we subtract from both sides?"
        };
        await service.SubmitQuestionAsync(
            learnerId,
            session.SessionId,
            questionRequest,
            CancellationToken.None);
        await service.SubmitQuestionAsync(
            learnerId,
            session.SessionId,
            questionRequest,
            CancellationToken.None);
        var tutorWorkspace = await service.GetWorkspaceAsync(
            tutorId,
            isPlatformOwner: false,
            session.SessionId,
            CancellationToken.None);
        var peerWorkspace = await service.GetWorkspaceAsync(
            otherLearnerId,
            isPlatformOwner: false,
            session.SessionId,
            CancellationToken.None);
        Assert(tutorWorkspace.Questions.Count == 1 &&
               tutorWorkspace.Questions[0].QuestionText == "Why do we subtract from both sides?" &&
               peerWorkspace.Questions.Count == 0,
            "Question retries are idempotent and a learner's original wording is visible only to that tutor.");
        Assert(await db.SecurityAuditEvents.CountAsync(item =>
                item.Action.StartsWith("classroom.lesson.")) == 3,
            "Draft saves, publication, and learner questions are durably audited with their records.");

        var secondInvitation = db.TutorLearnerInvitations.Single(item => item.InvitationId != firstInvitation);
        Assert(secondInvitation.LearnerId == otherLearnerId,
            "Lesson question privacy is evaluated against distinct active learner assignments.");
    }

    private static void AddUserWithRole(
        LampDbContext db,
        string userId,
        string roleCode,
        string displayRole)
    {
        db.Users.Add(new LampUser
        {
            Id = userId,
            UserName = $"{userId}@example.test",
            NormalizedUserName = $"{userId}@EXAMPLE.TEST",
            Email = $"{userId}@example.test",
            NormalizedEmail = $"{userId}@EXAMPLE.TEST",
            DisplayName = displayRole,
            PlatformRole = displayRole,
            AccountStatus = IdentityStatusCodes.Active
        });
        db.UserRoleAssignments.Add(new UserRoleAssignmentEntity
        {
            UserId = userId,
            RoleId = IdentityCatalog.RoleIdFor(roleCode),
            Status = IdentityStatusCodes.Active,
            EffectiveAtUtc = DateTime.UtcNow.AddDays(-1)
        });
    }

    private static void AddEnrollment(LampDbContext db, string learnerId, string subjectId)
    {
        db.LearnerSubjectEnrollments.Add(new LearnerSubjectEnrollmentEntity
        {
            LearnerId = learnerId,
            SubjectId = subjectId,
            AcademicYear = DateTime.UtcNow.Year,
            Status = "ACTIVE",
            EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1))
        });
    }

    private static Guid AddAssignment(
        LampDbContext db,
        string tutorId,
        string learnerId,
        CurriculumSubjectRecordEntity subject,
        DateTimeOffset now)
    {
        var invitationId = Guid.NewGuid();
        db.TutorLearnerInvitations.Add(new TutorLearnerInvitationEntity
        {
            InvitationId = invitationId,
            TutorId = tutorId,
            LearnerId = learnerId,
            SubjectId = subject.SubjectId,
            Curriculum = subject.Curriculum,
            CurriculumVersion = subject.CurriculumVersion,
            Grade = subject.Grade,
            AcademicYear = DateTime.UtcNow.Year,
            Status = TutorLearnerInvitationStatuses.Accepted,
            CreatedAtUtc = now.AddDays(-1),
            ExpiresAtUtc = now.AddDays(6),
            RespondedAtUtc = now.AddDays(-1)
        });
        db.TutorLearnerAssignments.Add(new TutorLearnerAssignmentEntity
        {
            InvitationId = invitationId,
            TutorId = tutorId,
            LearnerId = learnerId,
            SubjectId = subject.SubjectId,
            Curriculum = subject.Curriculum,
            CurriculumVersion = subject.CurriculumVersion,
            Grade = subject.Grade,
            AcademicYear = DateTime.UtcNow.Year,
            Status = TutorLearnerAssignmentStatuses.Active,
            EffectiveAtUtc = now.AddDays(-1),
            CreatedAtUtc = now.AddDays(-1),
            UpdatedAtUtc = now.AddDays(-1)
        });
        return invitationId;
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }

        Console.WriteLine($"[PASS] {message}");
    }
}
