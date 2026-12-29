using System.Text.Json;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Services;

public interface IClassroomLessonWorkflowService
{
    Task<ClassroomLessonWorkspaceResponse> GetWorkspaceAsync(
        string userId,
        bool isPlatformOwner,
        Guid sessionId,
        CancellationToken cancellationToken);

    Task<ClassroomLessonWorkspaceResponse> SavePlanAsync(
        string tutorId,
        Guid sessionId,
        SaveClassroomLessonPlanRequest request,
        CancellationToken cancellationToken);

    Task<ClassroomLessonWorkspaceResponse> PublishPlanAsync(
        string tutorId,
        Guid sessionId,
        CancellationToken cancellationToken);

    Task<ClassroomLessonWorkspaceResponse> SubmitQuestionAsync(
        string learnerId,
        Guid sessionId,
        SubmitClassroomLessonQuestionRequest request,
        CancellationToken cancellationToken);
}

public sealed class ClassroomLessonWorkflowService : IClassroomLessonWorkflowService
{
    private readonly LampDbContext _db;
    private readonly TimeProvider _timeProvider;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ClassroomLessonWorkflowService(
        LampDbContext db,
        TimeProvider timeProvider,
        IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _timeProvider = timeProvider;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<ClassroomLessonWorkspaceResponse> GetWorkspaceAsync(
        string userId,
        bool isPlatformOwner,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var session = await GetAuthorizedSessionAsync(
            userId,
            isPlatformOwner,
            sessionId,
            cancellationToken);
        var subject = await _db.CurriculumSubjectRecords.AsNoTracking()
            .SingleAsync(item => item.SubjectId == session.SubjectId, cancellationToken);
        var plan = await _db.ClassroomLessonPlans.AsNoTracking()
            .SingleOrDefaultAsync(item => item.SessionId == sessionId, cancellationToken);
        if (plan?.Status != ClassroomLessonPlanStatuses.Published &&
            session.TutorId != userId &&
            !isPlatformOwner)
        {
            plan = null;
        }

        var questionsQuery = _db.ClassroomLessonQuestions.AsNoTracking()
            .Where(item => item.SessionId == sessionId);
        if (session.TutorId != userId && !isPlatformOwner)
        {
            questionsQuery = questionsQuery.Where(item => item.LearnerId == userId);
        }

        var questions = await questionsQuery
            .OrderBy(item => item.CreatedAtUtc)
            .Select(item => new ClassroomLessonQuestionResponse(
                item.QuestionId,
                item.LearnerId,
                item.QuestionText,
                item.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return ToWorkspace(session, subject.CanonicalSubjectId, plan, questions);
    }

    public async Task<ClassroomLessonWorkspaceResponse> SavePlanAsync(
        string tutorId,
        Guid sessionId,
        SaveClassroomLessonPlanRequest request,
        CancellationToken cancellationToken)
    {
        var session = await GetAuthorizedSessionAsync(tutorId, false, sessionId, cancellationToken);
        EnsureTutorOwnsSession(session, tutorId);
        EnsurePlanEditable(session);

        if (string.IsNullOrWhiteSpace(request.Topic) ||
            request.Topic.Trim().Length > 180 ||
            string.IsNullOrWhiteSpace(request.TeachingLanguage) ||
            request.TeachingLanguage.Trim().Length > 80 ||
            (request.Subtopic?.Length ?? 0) > 180 ||
            (request.PreparationInstructions?.Length ?? 0) > 4000 ||
            request.LearningObjectives is null)
        {
            throw BadRequest("Provide a topic, teaching language, valid optional text, and one to ten learning objectives.");
        }

        var objectives = request.LearningObjectives
            .Select(item => item?.Trim() ?? string.Empty)
            .ToArray();
        if (objectives.Length is < 1 or > 10 || objectives.Any(string.IsNullOrWhiteSpace))
        {
            throw BadRequest("Provide between one and ten non-empty learning objectives.");
        }

        var now = _timeProvider.GetUtcNow();
        var plan = await _db.ClassroomLessonPlans
            .SingleOrDefaultAsync(item => item.SessionId == sessionId, cancellationToken);
        if (plan?.Status == ClassroomLessonPlanStatuses.Published)
        {
            throw Conflict("A published lesson plan cannot be silently replaced. Contact support if it needs correction.");
        }

        if (plan is null)
        {
            plan = new ClassroomLessonPlanEntity
            {
                SessionId = sessionId,
                CreatedAtUtc = now
            };
            _db.ClassroomLessonPlans.Add(plan);
        }
        else
        {
            plan.Revision++;
        }

        plan.Topic = request.Topic.Trim();
        plan.Subtopic = request.Subtopic?.Trim() ?? string.Empty;
        plan.TeachingLanguage = request.TeachingLanguage.Trim();
        plan.LearningObjectivesJson = JsonSerializer.Serialize(objectives);
        plan.PreparationInstructions = request.PreparationInstructions?.Trim() ?? string.Empty;
        plan.Status = ClassroomLessonPlanStatuses.Draft;
        plan.UpdatedAtUtc = now;
        AddAudit(tutorId, "classroom.lesson.plan.save", "classroom_lesson_plan", sessionId);

        await SaveChangesAsync(cancellationToken);
        return await GetWorkspaceAsync(tutorId, false, sessionId, cancellationToken);
    }

    public async Task<ClassroomLessonWorkspaceResponse> PublishPlanAsync(
        string tutorId,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var session = await GetAuthorizedSessionAsync(tutorId, false, sessionId, cancellationToken);
        EnsureTutorOwnsSession(session, tutorId);
        EnsurePlanEditable(session);

        var plan = await _db.ClassroomLessonPlans
            .SingleOrDefaultAsync(item => item.SessionId == sessionId, cancellationToken);
        if (plan is null || plan.Status != ClassroomLessonPlanStatuses.Draft)
        {
            throw Conflict("Save a draft lesson plan before publishing it.");
        }

        plan.Status = ClassroomLessonPlanStatuses.Published;
        plan.PublishedAtUtc = _timeProvider.GetUtcNow();
        plan.UpdatedAtUtc = plan.PublishedAtUtc.Value;
        plan.Revision++;
        AddAudit(tutorId, "classroom.lesson.plan.publish", "classroom_lesson_plan", sessionId);
        await SaveChangesAsync(cancellationToken);
        return await GetWorkspaceAsync(tutorId, false, sessionId, cancellationToken);
    }

    public async Task<ClassroomLessonWorkspaceResponse> SubmitQuestionAsync(
        string learnerId,
        Guid sessionId,
        SubmitClassroomLessonQuestionRequest request,
        CancellationToken cancellationToken)
    {
        var session = await GetAuthorizedSessionAsync(learnerId, false, sessionId, cancellationToken);
        if (session.TutorId == learnerId)
        {
            throw Forbidden("Only an assigned learner can submit a learner question.");
        }
        if (session.Status is not (ClassroomSessionStatuses.Scheduled or ClassroomSessionStatuses.Live))
        {
            throw Conflict("Pre-lesson questions are closed for this classroom.");
        }
        if (string.IsNullOrWhiteSpace(request.QuestionText) ||
            request.QuestionText.Trim().Length is < 3 or > 2000)
        {
            throw BadRequest("The question must contain between 3 and 2000 characters.");
        }

        var planIsPublished = await _db.ClassroomLessonPlans.AsNoTracking()
            .AnyAsync(item =>
                item.SessionId == sessionId &&
                item.Status == ClassroomLessonPlanStatuses.Published,
                cancellationToken);
        if (!planIsPublished)
        {
            throw Conflict("The tutor must publish the lesson plan before learners can submit preparation questions.");
        }
        if (request.QuestionId == Guid.Empty)
        {
            throw BadRequest("A unique question request ID is required.");
        }

        var existingQuestion = await _db.ClassroomLessonQuestions.AsNoTracking()
            .SingleOrDefaultAsync(item => item.QuestionId == request.QuestionId, cancellationToken);
        if (existingQuestion is not null)
        {
            if (existingQuestion.SessionId == sessionId &&
                existingQuestion.LearnerId == learnerId &&
                existingQuestion.QuestionText == request.QuestionText.Trim())
            {
                return await GetWorkspaceAsync(learnerId, false, sessionId, cancellationToken);
            }
            throw Conflict("This question request ID was already used for a different request.");
        }

        _db.ClassroomLessonQuestions.Add(new ClassroomLessonQuestionEntity
        {
            QuestionId = request.QuestionId,
            SessionId = sessionId,
            LearnerId = learnerId,
            QuestionText = request.QuestionText.Trim(),
            CreatedAtUtc = _timeProvider.GetUtcNow()
        });
        AddAudit(
            learnerId,
            "classroom.lesson.question.submit",
            "classroom_lesson_question",
            sessionId,
            session.TutorId,
            "Learner submitted a question for the shared lesson.");
        await SaveChangesAsync(cancellationToken);
        return await GetWorkspaceAsync(learnerId, false, sessionId, cancellationToken);
    }

    private async Task<ClassroomSessionEntity> GetAuthorizedSessionAsync(
        string userId,
        bool isPlatformOwner,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var session = await _db.ClassroomSessions.AsNoTracking()
            .SingleOrDefaultAsync(item => item.SessionId == sessionId, cancellationToken);
        if (session is null)
        {
            throw NotFound("The classroom was not found.");
        }
        if (isPlatformOwner)
        {
            return session;
        }

        if (session.TutorId == userId)
        {
            await EnsureActiveRoleAsync(userId, PlatformRoleCodes.Tutor, cancellationToken);
            var application = await _db.TutorApplications.AsNoTracking()
                .SingleOrDefaultAsync(item => item.UserId == userId, cancellationToken);
            var subject = await _db.CurriculumSubjectRecords.AsNoTracking()
                .SingleOrDefaultAsync(item => item.SubjectId == session.SubjectId, cancellationToken);
            if (application is null || subject is null ||
                !SubjectMatchesSession(subject, session) ||
                !IsSubjectApproved(subject, _timeProvider.GetUtcNow()) ||
                application.Status != TutorApplicationStatuses.Approved ||
                application.IdentityVerificationStatus != TutorVerificationStatuses.Verified ||
                application.QualificationVerificationStatus != TutorVerificationStatuses.Verified ||
                application.SafeguardingVerificationStatus != TutorVerificationStatuses.Verified ||
                !Contains(application.SubjectsJson, subject.SubjectName) ||
                !Contains(application.CurriculaJson, subject.Curriculum) ||
                !Contains(application.GradeLevelsJson, $"Grade {subject.Grade}"))
            {
                throw NotFound("The classroom was not found.");
            }
            return session;
        }

        await EnsureActiveRoleAsync(userId, PlatformRoleCodes.Learner, cancellationToken);
        var now = _timeProvider.GetUtcNow();
        var assignment = await _db.TutorLearnerAssignments.AsNoTracking()
            .AnyAsync(item =>
                item.TutorId == session.TutorId &&
                item.LearnerId == userId &&
                item.SubjectId == session.SubjectId &&
                item.Curriculum == session.Curriculum &&
                item.CurriculumVersion == session.CurriculumVersion &&
                item.Grade == session.Grade &&
                item.AcademicYear == session.AcademicYear &&
                item.Status == TutorLearnerAssignmentStatuses.Active &&
                item.EffectiveAtUtc <= now &&
                (item.ExpiresAtUtc == null || item.ExpiresAtUtc > now),
                cancellationToken);
        var today = DateOnly.FromDateTime(now.UtcDateTime);
        var enrolled = await _db.LearnerSubjectEnrollments.AsNoTracking()
            .AnyAsync(item =>
                item.LearnerId == userId &&
                item.SubjectId == session.SubjectId &&
                item.AcademicYear == session.AcademicYear &&
                item.Status == "ACTIVE" &&
                item.EffectiveFrom <= today &&
                (item.EffectiveTo == null || item.EffectiveTo >= today),
                cancellationToken);
        var currentSubject = await _db.CurriculumSubjectRecords.AsNoTracking()
            .SingleOrDefaultAsync(item => item.SubjectId == session.SubjectId, cancellationToken);
        if (!assignment || !enrolled || currentSubject is null ||
            !SubjectMatchesSession(currentSubject, session) ||
            !IsSubjectApproved(currentSubject, now))
        {
            throw NotFound("The classroom was not found.");
        }
        return session;
    }

    private async Task EnsureActiveRoleAsync(
        string userId,
        string roleCode,
        CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var roleId = IdentityCatalog.RoleIdFor(roleCode);
        var activeRole = await _db.UserRoleAssignments.AsNoTracking()
            .AnyAsync(item =>
                item.UserId == userId &&
                item.RoleId == roleId &&
                item.Status == IdentityStatusCodes.Active &&
                item.RevokedAtUtc == null &&
                item.EffectiveAtUtc <= now &&
                (item.ExpiresAtUtc == null || item.ExpiresAtUtc > now),
                cancellationToken);
        var activeAccount = await _db.Users.AsNoTracking()
            .AnyAsync(item => item.Id == userId && item.AccountStatus == IdentityStatusCodes.Active, cancellationToken);
        if (!activeRole || !activeAccount)
        {
            throw Forbidden("An active account and role assignment are required.");
        }
    }

    private async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw Conflict("The lesson plan changed while it was being updated. Reload the lesson and try again.");
        }
    }

    private void AddAudit(
        string actorId,
        string action,
        string resourceType,
        Guid resourceId,
        string? targetUserId = null,
        string? reason = null)
    {
        _db.SecurityAuditEvents.Add(new SecurityAuditEventEntity
        {
            OccurredAtUtc = _timeProvider.GetUtcNow().UtcDateTime,
            ActorUserId = actorId,
            TargetUserId = targetUserId,
            Action = action,
            Result = "SUCCEEDED",
            CorrelationId = _httpContextAccessor.HttpContext?.TraceIdentifier ?? Guid.NewGuid().ToString("N"),
            SourceContext = _httpContextAccessor.HttpContext?.Request.Path.Value ?? "classroom.lesson",
            ResourceType = resourceType,
            ResourceId = resourceId.ToString(),
            Reason = reason
        });
    }

    private static void EnsureTutorOwnsSession(ClassroomSessionEntity session, string tutorId)
    {
        if (session.TutorId != tutorId)
        {
            throw NotFound("The classroom was not found.");
        }
    }

    private static void EnsurePlanEditable(ClassroomSessionEntity session)
    {
        if (session.Status != ClassroomSessionStatuses.Scheduled)
        {
            throw Conflict("The lesson plan can only be edited or published before the classroom starts.");
        }
    }

    private static bool Contains(string json, string expected)
    {
        try
        {
            return JsonSerializer.Deserialize<string[]>(json)?.Any(item =>
                string.Equals(item.Trim(), expected, StringComparison.OrdinalIgnoreCase)) == true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static bool SubjectMatchesSession(
        CurriculumSubjectRecordEntity subject,
        ClassroomSessionEntity session) =>
        subject.SubjectId == session.SubjectId &&
        subject.Curriculum == session.Curriculum &&
        subject.CurriculumVersion == session.CurriculumVersion &&
        subject.Grade == session.Grade;

    private static bool IsSubjectApproved(CurriculumSubjectRecordEntity subject, DateTimeOffset now)
    {
        var today = DateOnly.FromDateTime(now.UtcDateTime);
        return subject.IsSelectable &&
               subject.ApprovedForSelection &&
               string.Equals(subject.VerificationStatus, "VERIFIED", StringComparison.OrdinalIgnoreCase) &&
               (subject.EffectiveFrom is null || subject.EffectiveFrom <= today) &&
               (subject.EffectiveTo is null || subject.EffectiveTo >= today);
    }

    private static ClassroomLessonWorkspaceResponse ToWorkspace(
        ClassroomSessionEntity session,
        string canonicalSubjectId,
        ClassroomLessonPlanEntity? plan,
        IReadOnlyList<ClassroomLessonQuestionResponse> questions)
    {
        ClassroomLessonPlanResponse? planResponse = null;
        if (plan is not null)
        {
            var objectives = JsonSerializer.Deserialize<string[]>(plan.LearningObjectivesJson)
                ?? throw new InvalidOperationException("The saved lesson plan has invalid learning objective data.");
            planResponse = new ClassroomLessonPlanResponse(
                plan.Topic,
                plan.Subtopic,
                plan.TeachingLanguage,
                objectives,
                plan.PreparationInstructions,
                plan.Status,
                plan.UpdatedAtUtc,
                plan.PublishedAtUtc);
        }

        return new ClassroomLessonWorkspaceResponse(
            session.SessionId,
            session.Title,
            session.SubjectId,
            canonicalSubjectId,
            session.Curriculum,
            session.CurriculumVersion,
            session.Grade,
            session.AcademicYear,
            session.Status,
            session.StartsAtUtc,
            session.DurationMinutes,
            planResponse,
            questions);
    }

    private static ClassroomWorkflowException BadRequest(string message) =>
        new(StatusCodes.Status400BadRequest, "Invalid lesson plan", message);

    private static ClassroomWorkflowException Forbidden(string message) =>
        new(StatusCodes.Status403Forbidden, "Lesson access denied", message);

    private static ClassroomWorkflowException NotFound(string message) =>
        new(StatusCodes.Status404NotFound, "Lesson not found", message);

    private static ClassroomWorkflowException Conflict(string message) =>
        new(StatusCodes.Status409Conflict, "Lesson workflow conflict", message);
}
