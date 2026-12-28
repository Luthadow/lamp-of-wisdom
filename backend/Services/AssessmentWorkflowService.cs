using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Services;

public sealed class AssessmentWorkflowException : Exception
{
    public AssessmentWorkflowException(int statusCode, string code, string message)
        : base(message)
    {
        StatusCode = statusCode;
        Code = code;
    }

    public int StatusCode { get; }
    public string Code { get; }
}

public interface IAssessmentWorkflowService
{
    Task<IReadOnlyList<AssessmentInstitutionOptionDto>> GetEducatorInstitutionsAsync(string actorId, CancellationToken cancellationToken);
    Task<IReadOnlyList<AssessmentMapOptionDto>> GetAvailableMapsAsync(string actorId, Guid institutionId, int academicYear, CancellationToken cancellationToken);
    Task<IReadOnlyList<AssessmentPaperDto>> ListForModerationAsync(string actorId, CancellationToken cancellationToken);
    Task<AssessmentPaperDto> GenerateAsync(string actorId, PaperGenerationRequestDto request, CancellationToken cancellationToken);
    Task<AssessmentPaperDto> ApproveAsync(string actorId, Guid paperId, string notes, CancellationToken cancellationToken);
    Task<AssessmentPaperDto> PublishAsync(string actorId, Guid paperId, CancellationToken cancellationToken);
    Task<AssessmentPaperDto?> GetPaperAsync(string actorId, bool isEducator, Guid paperId, CancellationToken cancellationToken);
    Task<IReadOnlyList<AssessmentPaperDto>> ListForSubjectAsync(string actorId, bool isEducator, string subjectId, CancellationToken cancellationToken);
    Task<AssessmentAttemptDto> StartAttemptAsync(string learnerId, Guid paperId, CancellationToken cancellationToken);
    Task<AssessmentAttemptDetailsDto> GetAttemptAsync(string learnerId, Guid attemptId, CancellationToken cancellationToken);
    Task<IReadOnlyList<AssessmentAttemptReviewDto>> ListAttemptsForReviewAsync(string educatorId, Guid paperId, CancellationToken cancellationToken);
    Task<AssessmentAiMarkingProposalDto> SuggestMarkingAsync(string educatorId, Guid attemptId, string questionId, CancellationToken cancellationToken);
    Task<AssessmentAttemptDto> SaveAttemptAnswersAsync(string learnerId, Guid attemptId, SubmitAssessmentAttemptRequestDto request, CancellationToken cancellationToken);
    Task<AssessmentAttemptResultDto> SubmitAttemptAsync(string learnerId, Guid attemptId, SubmitAssessmentAttemptRequestDto request, CancellationToken cancellationToken);
    Task<AssessmentAttemptDto> ReviewAttemptAsync(string educatorId, Guid attemptId, ReviewAssessmentAttemptRequestDto request, CancellationToken cancellationToken);
    Task<AssessmentMemorandumDto?> GetMemorandumAsync(string actorId, bool isEducator, Guid paperId, Guid? attemptId, CancellationToken cancellationToken);
    Task<AssessmentDocumentDto?> GetDocumentAsync(string actorId, bool isEducator, Guid paperId, Guid? attemptId, string documentType, CancellationToken cancellationToken);
}

public sealed class AssessmentWorkflowService : IAssessmentWorkflowService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private const string AssessmentSystemPrompt =
        "You create accurate South African CAPS assessment questions strictly from the verified curriculum map supplied by the user. " +
        "Do not add topics, facts, outcomes, or claims absent from that map. Return only valid JSON matching the requested schema. " +
        "Use CAPS-appropriate objective or rubric-marked question types. Ensure marks sum exactly to the requested total. " +
        "For each non-objective question include a criterion-based rubric whose points sum to the question marks. " +
        "Never invent source material or claim that a generated question has been human-verified.";

    private static readonly HashSet<string> SupportedQuestionTypes = new(StringComparer.Ordinal)
    {
        "MULTIPLE_CHOICE",
        "NUMERIC",
        "SHORT_ANSWER",
        "MULTI_SELECT",
        "TRUE_FALSE_JUSTIFICATION",
        "FILL_IN_GAP",
        "MATCHING",
        "ORDERING",
        "TABLE_INTERPRETATION",
        "GRAPH_INTERPRETATION",
        "DIAGRAM_LABEL",
        "SOURCE_BASED",
        "CASE_STUDY",
        "ESSAY",
        "PROOF",
        "PRACTICAL_DRAWING",
        "EXTENDED_RESPONSE"
    };

    private static readonly HashSet<string> AutoMarkedQuestionTypes = new(StringComparer.Ordinal)
    {
        "MULTIPLE_CHOICE",
        "NUMERIC",
        "SHORT_ANSWER",
        "MULTI_SELECT",
        "FILL_IN_GAP"
    };

    private readonly LampDbContext _db;
    private readonly IOpenAiService _openAiService;
    private readonly IAiCostGovernanceService _costGovernance;
    private readonly TimeProvider _timeProvider;
    private readonly string _model;

    public AssessmentWorkflowService(
        LampDbContext db,
        IOpenAiService openAiService,
        IAiCostGovernanceService costGovernance,
        TimeProvider timeProvider,
        IOptions<AiOptions>? aiOptions = null)
    {
        _db = db;
        _openAiService = openAiService;
        _costGovernance = costGovernance;
        _timeProvider = timeProvider;
        _model = aiOptions?.Value.DefaultModel ?? "gpt-4o-mini";
    }

    public async Task<IReadOnlyList<AssessmentInstitutionOptionDto>> GetEducatorInstitutionsAsync(
        string actorId,
        CancellationToken cancellationToken)
    {
        EnsureActor(actorId);
        var institutionIds = await ActiveEducatorInstitutionIds(actorId)
            .Distinct()
            .ToListAsync(cancellationToken);
        return await (
            from institution in _db.Institutions.AsNoTracking()
            join organisation in _db.Organisations.AsNoTracking()
                on institution.OrganisationId equals organisation.OrganisationId
            where institutionIds.Contains(institution.InstitutionId)
            orderby organisation.Name
            select new AssessmentInstitutionOptionDto(institution.InstitutionId, organisation.Name))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AssessmentMapOptionDto>> GetAvailableMapsAsync(
        string actorId,
        Guid institutionId,
        int academicYear,
        CancellationToken cancellationToken)
    {
        EnsureActor(actorId);
        if (institutionId == Guid.Empty || academicYear is < 2020 or > 2100)
        {
            throw Invalid("A valid institution and academic year are required.");
        }
        await EnsureEducatorMembershipAsync(actorId, institutionId, cancellationToken);

        var currentDate = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        var offeredSubjectIds = await _db.InstitutionSubjectOfferings
            .AsNoTracking()
            .Where(item =>
                item.InstitutionId == institutionId &&
                item.AcademicYear == academicYear &&
                item.ApprovedForUse &&
                item.VerificationStatus == "APPROVED_FOR_USE" &&
                (item.EffectiveFrom == null || item.EffectiveFrom <= currentDate) &&
                (item.EffectiveTo == null || item.EffectiveTo >= currentDate))
            .Select(item => item.SubjectId)
            .Distinct()
            .ToListAsync(cancellationToken);
        var maps = await _db.CurriculumLearningMaps
            .AsNoTracking()
            .Where(map =>
                offeredSubjectIds.Contains(map.SubjectId) &&
                map.Country == "South Africa" &&
                map.Curriculum == "CAPS" &&
                map.Status == "APPROVED_FOR_USE")
            .OrderBy(map => map.Grade)
            .ThenBy(map => map.Title)
            .ToListAsync(cancellationToken);
        if (maps.Count == 0)
        {
            return [];
        }

        var subjectIds = maps.Select(map => map.SubjectId).Distinct().ToList();
        var subjects = await _db.CurriculumSubjectRecords
            .AsNoTracking()
            .Where(subject =>
                subjectIds.Contains(subject.SubjectId) &&
                subject.ApprovedForSelection &&
                subject.VerificationStatus == "APPROVED_FOR_USE")
            .ToDictionaryAsync(subject => subject.SubjectId, cancellationToken);
        var mapIds = maps.Select(map => map.LearningMapId).ToList();
        var topics = await _db.CurriculumTopics
            .AsNoTracking()
            .Where(topic => mapIds.Contains(topic.LearningMapId) && topic.Status == "APPROVED_FOR_USE")
            .ToListAsync(cancellationToken);
        var topicIds = topics.Select(topic => topic.TopicId).ToList();
        var outcomes = await _db.CurriculumLearningOutcomes
            .AsNoTracking()
            .Where(outcome => topicIds.Contains(outcome.TopicId) && outcome.Status == "APPROVED_FOR_USE")
            .OrderBy(outcome => outcome.SortOrder)
            .ToListAsync(cancellationToken);

        return maps
            .Where(map => subjects.ContainsKey(map.SubjectId))
            .Select(map => new AssessmentMapOptionDto(
                map.LearningMapId,
                map.SubjectId,
                subjects[map.SubjectId].SubjectName,
                map.Grade,
                map.CurriculumVersion,
                map.Title,
                map.SourceDocument,
                outcomes
                    .Where(outcome => topics.Any(topic =>
                        topic.TopicId == outcome.TopicId &&
                        topic.LearningMapId == map.LearningMapId))
                    .Select(outcome => new AssessmentOutcomeOptionDto(
                        outcome.OutcomeId,
                        outcome.OutcomeCode,
                        outcome.Description))
                    .ToList()))
            .Where(map => map.Outcomes.Count > 0)
            .ToList();
    }

    public async Task<IReadOnlyList<AssessmentPaperDto>> ListForModerationAsync(
        string actorId,
        CancellationToken cancellationToken)
    {
        EnsureActor(actorId);
        var institutionIds = await ActiveEducatorInstitutionIds(actorId)
            .Distinct()
            .ToListAsync(cancellationToken);
        var papers = await _db.AssessmentPapers
            .AsNoTracking()
            .Where(item =>
                institutionIds.Contains(item.InstitutionId) &&
                (item.Status == "DRAFT" || item.Status == "APPROVED" || item.Status == "PUBLISHED"))
            .OrderByDescending(item => item.CreatedAtUtc)
            .Take(100)
            .ToListAsync(cancellationToken);
        return papers.Select(ToPaperDto).ToList();
    }

    public async Task<AssessmentPaperDto> GenerateAsync(
        string actorId,
        PaperGenerationRequestDto request,
        CancellationToken cancellationToken)
    {
        EnsureActor(actorId);
        ValidateGenerationRequest(request);
        await EnsureEducatorMembershipAsync(actorId, request.InstitutionId, cancellationToken);

        var subject = await _db.CurriculumSubjectRecords
            .AsNoTracking()
            .SingleOrDefaultAsync(item =>
                item.SubjectId == request.SubjectId &&
                item.Country == "South Africa" &&
                item.Curriculum == "CAPS" &&
                item.ApprovedForSelection &&
                item.VerificationStatus == "APPROVED_FOR_USE",
                cancellationToken);
        if (subject is null)
        {
            throw MissingVerifiedMap();
        }

        var offering = await _db.InstitutionSubjectOfferings
            .AsNoTracking()
            .AnyAsync(item =>
                item.InstitutionId == request.InstitutionId &&
                item.SubjectId == request.SubjectId &&
                item.AcademicYear == request.AcademicYear &&
                item.ApprovedForUse &&
                item.VerificationStatus == "APPROVED_FOR_USE" &&
                (item.EffectiveFrom == null || item.EffectiveFrom <= DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime)) &&
                (item.EffectiveTo == null || item.EffectiveTo >= DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime)),
                cancellationToken);
        if (!offering)
        {
            throw Forbidden("The institution does not have a verified offering for this subject and academic year.");
        }

        var map = await _db.CurriculumLearningMaps
            .AsNoTracking()
            .SingleOrDefaultAsync(item =>
                item.LearningMapId == request.LearningMapId &&
                item.SubjectId == request.SubjectId &&
                item.Grade == subject.Grade &&
                item.CurriculumVersion == subject.CurriculumVersion &&
                item.Status == "APPROVED_FOR_USE",
                cancellationToken);
        if (map is null)
        {
            throw MissingVerifiedMap();
        }

        var topics = await _db.CurriculumTopics
            .AsNoTracking()
            .Where(item => item.LearningMapId == map.LearningMapId && item.Status == "APPROVED_FOR_USE")
            .ToListAsync(cancellationToken);
        var topicIds = topics.Select(item => item.TopicId).ToList();
        var allOutcomes = await _db.CurriculumLearningOutcomes
            .AsNoTracking()
            .Where(item => topicIds.Contains(item.TopicId) && item.Status == "APPROVED_FOR_USE")
            .OrderBy(item => item.SortOrder)
            .ToListAsync(cancellationToken);
        var requestedOutcomeIds = request.OutcomeIds.ToHashSet();
        var outcomes = allOutcomes.Where(item => requestedOutcomeIds.Contains(item.OutcomeId)).ToList();
        if (outcomes.Count != request.OutcomeIds.Distinct().Count() || outcomes.Count == 0)
        {
            throw Invalid("Every selected outcome must belong to this approved learning map.");
        }

        if (!_openAiService.IsConfigured())
        {
            throw new AssessmentWorkflowException(
                StatusCodes.Status503ServiceUnavailable,
                "ASSESSMENT_GENERATION_UNAVAILABLE",
                "Assessment generation is unavailable because the AI provider is not configured.");
        }

        var topicById = topics.ToDictionary(item => item.TopicId);
        var verifiedContext = string.Join(
            "\n",
            outcomes.Select(outcome =>
                $"- Outcome {outcome.OutcomeCode}: {outcome.Description} " +
                $"(Topic: {topicById[outcome.TopicId].Title}; cognitive level: {outcome.CognitiveLevel})"));
        var mapFingerprint = ComputeMapFingerprint(map, allOutcomes, topics);
        var prompt = $$"""
            Create a {{request.TotalMarks}}-mark CAPS Grade {{subject.Grade}} assessment.
            Subject: {{subject.SubjectName}}
            Title: {{request.Title.Trim()}}
            Curriculum version: {{map.CurriculumVersion}}
            Difficulty: {{request.Difficulty.Trim()}}
            Assessment type: {{request.AssessmentType}}
            Duration: {{request.DurationMinutes}} minutes
            Each question must reference exactly one supplied outcome ID and use the exact outcome ID value.
            Supported question types: {{string.Join(", ", SupportedQuestionTypes.OrderBy(item => item, StringComparer.Ordinal))}}.
            Use stimulus for any supplied source, data table or context required to answer. Never create an unvalidated visual.
            Include options for MULTIPLE_CHOICE and MULTI_SELECT questions.
            For MULTIPLE_CHOICE, NUMERIC, SHORT_ANSWER, MULTI_SELECT and FILL_IN_GAP provide an exact correctAnswer and no rubric.
            For NUMERIC answers use the exact numeric value, optionally appended as "|tolerance=0.01|unit=cm".
            For MULTI_SELECT use a JSON array of the exact option texts in correctAnswer.
            For all other types provide an empty correctAnswer and a rubric with unique criterionId values;
            rubric criterion marks must sum exactly to the question marks.
            Return JSON with this shape:
            {"questions":[{"questionId":"Q1","outcomeId":"<guid>","questionType":"MULTIPLE_CHOICE|NUMERIC|SHORT_ANSWER|MULTI_SELECT|TRUE_FALSE_JUSTIFICATION|FILL_IN_GAP|MATCHING|ORDERING|TABLE_INTERPRETATION|GRAPH_INTERPRETATION|DIAGRAM_LABEL|SOURCE_BASED|CASE_STUDY|ESSAY|PROOF|PRACTICAL_DRAWING|EXTENDED_RESPONSE","prompt":"...","stimulus":"","options":["..."],"correctAnswer":"","explanation":"...","marks":1,"rubric":[{"criterionId":"C1","description":"...","marks":1}] }]}
            The sum of question marks must equal {{request.TotalMarks}}.

            Verified source: {{map.SourceAuthority}}, {{map.SourceDocument}}, {{map.SourceUrl}}.
            Verified learning-map content:
            {{verifiedContext}}
            """;

        var model = _model;
        var reservation = _costGovernance.ReserveBudget(
            actorId,
            model,
            estimatedInputTokens: Math.Max(100, prompt.Length / 4),
            estimatedMaxOutputTokens: Math.Min(4000, Math.Max(800, request.TotalMarks * 35)),
            tier: "plus");
        if (!reservation.Allowed)
        {
            throw new AssessmentWorkflowException(
                StatusCodes.Status429TooManyRequests,
                "AI_BUDGET_EXCEEDED",
                reservation.Reason);
        }

        var completion = await _openAiService.GenerateControlledCompletionAsync(new AiCompletionRequestDto
        {
            Prompt = prompt,
            LearnerId = actorId,
            ServiceName = "ASSESSMENT_PAPER_GENERATION",
            MaxTokens = Math.Min(4000, Math.Max(800, request.TotalMarks * 35)),
            Model = model,
            IdempotencyKey = $"assessment:{Guid.NewGuid():N}",
            SystemPromptOverride = AssessmentSystemPrompt,
            ResponseSchemaName = "caps_assessment_paper_v1",
            ResponseJsonSchema = CreateAssessmentQuestionSchema()
        }, reservation.ReservationId, cancellationToken);
        if (!completion.Success || string.IsNullOrWhiteSpace(completion.GeneratedText))
        {
            throw new AssessmentWorkflowException(
                StatusCodes.Status503ServiceUnavailable,
                "ASSESSMENT_GENERATION_FAILED",
                completion.Error ?? "The assessment provider did not return a usable paper.");
        }

        var generated = ParseGeneratedPayload(completion.GeneratedText);
        ValidateGeneratedPayload(generated, request, outcomes);
        await RejectNearDuplicateQuestionsAsync(generated, request.SubjectId, request.AcademicYear, cancellationToken);
        var publicQuestions = generated.Questions.Select(question => new AssessmentQuestionDto(
            question.QuestionId.Trim(),
            question.OutcomeId,
            question.QuestionType.Trim().ToUpperInvariant(),
            question.Prompt.Trim(),
            question.Options.Select(option => option.Trim()).ToList(),
            question.Marks,
            question.Stimulus.Trim(),
            question.Rubric ?? [])).ToList();
        var memorandum = generated.Questions.Select(question => new AssessmentQuestionMarkDto(
            question.QuestionId.Trim(),
            question.CorrectAnswer?.Trim() ?? string.Empty,
            question.Explanation.Trim(),
            question.Marks,
            question.Rubric ?? [])).ToList();

        var paper = new AssessmentPaperEntity
        {
            InstitutionId = request.InstitutionId,
            CreatedByUserId = actorId,
            SubjectId = request.SubjectId,
            LearningMapId = map.LearningMapId,
            MapContentFingerprint = mapFingerprint,
            OutcomeIdsJson = JsonSerializer.Serialize(outcomes.Select(item => item.OutcomeId), JsonOptions),
            CurriculumVersion = map.CurriculumVersion,
            AcademicYear = request.AcademicYear,
            Title = request.Title.Trim(),
            QuestionsJson = JsonSerializer.Serialize(publicQuestions, JsonOptions),
            MemorandumJson = JsonSerializer.Serialize(memorandum, JsonOptions),
            Status = "DRAFT",
            TotalMarks = request.TotalMarks,
            DurationMinutes = request.DurationMinutes,
            AssessmentType = request.AssessmentType.Trim().ToUpperInvariant(),
            MemorandumMinimumScorePercentage = request.MemorandumMinimumScorePercentage ??
                (request.AssessmentType.Equals("PRACTICE", StringComparison.OrdinalIgnoreCase) ? 60 : null),
            MemorandumReleaseDelayMinutes = request.MemorandumReleaseDelayMinutes,
            CreatedAtUtc = _timeProvider.GetUtcNow().UtcDateTime
        };
        _db.AssessmentPapers.Add(paper);
        await SaveWorkflowChangesAsync(cancellationToken);
        return ToPaperDto(paper);
    }

    public async Task<AssessmentPaperDto> ApproveAsync(
        string actorId,
        Guid paperId,
        string notes,
        CancellationToken cancellationToken)
    {
        EnsureActor(actorId);
        if (string.IsNullOrWhiteSpace(notes) || notes.Trim().Length > 2000)
        {
            throw Invalid("Moderation notes are required and must be 2,000 characters or fewer.");
        }

        var paper = await FindPaperAsync(paperId, cancellationToken);
        await EnsureEducatorMembershipAsync(actorId, paper.InstitutionId, cancellationToken);
        if (string.Equals(paper.CreatedByUserId, actorId, StringComparison.Ordinal))
        {
            throw Forbidden("The paper author cannot approve their own paper.");
        }
        if (paper.Status != "DRAFT")
        {
            throw Conflict("Only draft papers can be approved.");
        }
        await EnsureMapFingerprintCurrentAsync(paper, cancellationToken);

        paper.Status = "APPROVED";
        paper.ModerationNotes = notes.Trim();
        paper.ApprovedByUserId = actorId;
        paper.ApprovedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;
        await SaveWorkflowChangesAsync(cancellationToken);
        return ToPaperDto(paper);
    }

    public async Task<AssessmentPaperDto> PublishAsync(
        string actorId,
        Guid paperId,
        CancellationToken cancellationToken)
    {
        EnsureActor(actorId);
        var paper = await FindPaperAsync(paperId, cancellationToken);
        await EnsureEducatorMembershipAsync(actorId, paper.InstitutionId, cancellationToken);
        if (paper.Status != "APPROVED" || paper.ApprovedAtUtc is null)
        {
            throw Conflict("A paper must be independently approved before it can be published.");
        }
        await EnsureMapFingerprintCurrentAsync(paper, cancellationToken);

        paper.Status = "PUBLISHED";
        paper.PublishedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;
        await SaveWorkflowChangesAsync(cancellationToken);
        return ToPaperDto(paper);
    }

    public async Task<AssessmentPaperDto?> GetPaperAsync(
        string actorId,
        bool isEducator,
        Guid paperId,
        CancellationToken cancellationToken)
    {
        EnsureActor(actorId);
        var paper = await _db.AssessmentPapers
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.PaperId == paperId, cancellationToken);
        if (paper is null)
        {
            return null;
        }

        if (isEducator)
        {
            await EnsureEducatorMembershipAsync(actorId, paper.InstitutionId, cancellationToken);
        }
        else
        {
            await EnsureLearnerEnrolledAsync(actorId, paper, cancellationToken);
            if (paper.Status != "PUBLISHED")
            {
                return null;
            }
        }
        return ToPaperDto(paper);
    }

    public async Task<IReadOnlyList<AssessmentPaperDto>> ListForSubjectAsync(
        string actorId,
        bool isEducator,
        string subjectId,
        CancellationToken cancellationToken)
    {
        EnsureActor(actorId);
        if (string.IsNullOrWhiteSpace(subjectId))
        {
            throw Invalid("A subject ID is required.");
        }

        var papers = await _db.AssessmentPapers
            .AsNoTracking()
            .Where(item => item.SubjectId == subjectId && item.Status == "PUBLISHED")
            .OrderByDescending(item => item.PublishedAtUtc)
            .Take(100)
            .ToListAsync(cancellationToken);
        if (isEducator)
        {
            var institutionIds = await ActiveEducatorInstitutionIds(actorId)
                .ToListAsync(cancellationToken);
            return papers
                .Where(item => institutionIds.Contains(item.InstitutionId))
                .Select(ToPaperDto)
                .ToList();
        }

        var enrollments = await _db.LearnerSubjectEnrollments
            .AsNoTracking()
            .Where(item =>
                item.LearnerId == actorId &&
                item.SubjectId == subjectId &&
                item.Status == "ACTIVE")
            .Select(item => new { item.InstitutionId, item.AcademicYear, item.EffectiveFrom, item.EffectiveTo })
            .ToListAsync(cancellationToken);
        return papers
            .Where(paper => enrollments.Any(enrollment =>
                enrollment.InstitutionId == paper.InstitutionId &&
                enrollment.AcademicYear == paper.AcademicYear &&
                enrollment.EffectiveFrom <= DateOnly.FromDateTime((paper.PublishedAtUtc ?? paper.CreatedAtUtc).Date) &&
                (enrollment.EffectiveTo == null ||
                 enrollment.EffectiveTo >= DateOnly.FromDateTime((paper.PublishedAtUtc ?? paper.CreatedAtUtc).Date))))
            .Select(ToPaperDto)
            .ToList();
    }

    public async Task<AssessmentAttemptDto> StartAttemptAsync(
        string learnerId,
        Guid paperId,
        CancellationToken cancellationToken)
    {
        EnsureActor(learnerId);
        var paper = await FindPaperAsync(paperId, cancellationToken);
        if (paper.Status != "PUBLISHED")
        {
            throw NotFound();
        }
        await EnsureLearnerEnrolledAsync(learnerId, paper, cancellationToken);

        var existing = await _db.AssessmentAttempts
            .SingleOrDefaultAsync(item => item.PaperId == paperId && item.LearnerId == learnerId, cancellationToken);
        if (existing is not null)
        {
            return ToAttemptDto(existing, paper.TotalMarks);
        }

        var attempt = new AssessmentAttemptEntity
        {
            PaperId = paperId,
            LearnerId = learnerId,
            StartedAtUtc = _timeProvider.GetUtcNow().UtcDateTime
        };
        _db.AssessmentAttempts.Add(attempt);
        await SaveWorkflowChangesAsync(cancellationToken);
        return ToAttemptDto(attempt, paper.TotalMarks);
    }

    public async Task<AssessmentAttemptDetailsDto> GetAttemptAsync(
        string learnerId,
        Guid attemptId,
        CancellationToken cancellationToken)
    {
        EnsureActor(learnerId);
        var attempt = await _db.AssessmentAttempts
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.AttemptId == attemptId && item.LearnerId == learnerId, cancellationToken);
        if (attempt is null)
        {
            throw NotFound();
        }
        var paper = await FindPaperAsync(attempt.PaperId, cancellationToken);
        await EnsureLearnerEnrolledAsync(learnerId, paper, cancellationToken);
        var answers = DeserializeRequired<Dictionary<string, string>>(attempt.AnswersJson, "Stored answers are invalid.");
        var marking = (attempt.Status is "SUBMITTED" or "TIMED_OUT" or "AWAITING_REVIEW" or "MARKED")
            ? DeserializeRequired<List<AssessmentQuestionMarkingResultDto>>(attempt.MarkingJson, "Stored marking data is invalid.")
            : [];
        return new AssessmentAttemptDetailsDto(ToAttemptDto(attempt, paper.TotalMarks), answers, marking);
    }

    public async Task<IReadOnlyList<AssessmentAttemptReviewDto>> ListAttemptsForReviewAsync(
        string educatorId,
        Guid paperId,
        CancellationToken cancellationToken)
    {
        EnsureActor(educatorId);
        var paper = await FindPaperAsync(paperId, cancellationToken);
        await EnsureEducatorMembershipAsync(educatorId, paper.InstitutionId, cancellationToken);
        var attempts = await _db.AssessmentAttempts
            .AsNoTracking()
            .Where(item =>
                item.PaperId == paperId &&
                (item.Status == "AWAITING_REVIEW" || item.Status == "MARKED"))
            .OrderBy(item => item.SubmittedAtUtc)
            .Take(100)
            .ToListAsync(cancellationToken);

        return attempts.Select(attempt => new AssessmentAttemptReviewDto(
            attempt.LearnerId,
            new AssessmentAttemptDetailsDto(
                ToAttemptDto(attempt, paper.TotalMarks),
                DeserializeRequired<Dictionary<string, string>>(attempt.AnswersJson, "Stored answers are invalid."),
                DeserializeRequired<List<AssessmentQuestionMarkingResultDto>>(attempt.MarkingJson, "Stored marking data is invalid.")),
            DeserializeRequired<Dictionary<string, AssessmentAiMarkingProposalDto>>(
                    attempt.AiMarkingProposalsJson,
                    "Stored AI marking proposals are invalid.")
                .Values
                .ToList()))
            .ToList();
    }

    public async Task<AssessmentAiMarkingProposalDto> SuggestMarkingAsync(
        string educatorId,
        Guid attemptId,
        string questionId,
        CancellationToken cancellationToken)
    {
        EnsureActor(educatorId);
        if (string.IsNullOrWhiteSpace(questionId) || questionId.Length > 80)
        {
            throw Invalid("A valid question ID is required.");
        }

        var attempt = await _db.AssessmentAttempts
            .SingleOrDefaultAsync(item => item.AttemptId == attemptId, cancellationToken);
        if (attempt is null)
        {
            throw NotFound();
        }
        if (attempt.Status != "AWAITING_REVIEW")
        {
            throw Conflict("AI marking assistance is available only for submitted attempts awaiting educator review.");
        }

        var paper = await FindPaperAsync(attempt.PaperId, cancellationToken);
        await EnsureEducatorMembershipAsync(educatorId, paper.InstitutionId, cancellationToken);
        var proposals = DeserializeRequired<Dictionary<string, AssessmentAiMarkingProposalDto>>(
            attempt.AiMarkingProposalsJson,
            "Stored AI marking proposals are invalid.");
        if (proposals.TryGetValue(questionId, out var existingProposal))
        {
            return existingProposal;
        }

        var questions = DeserializeRequired<List<AssessmentQuestionDto>>(paper.QuestionsJson, "Stored paper questions are invalid.");
        var question = questions.SingleOrDefault(item => item.QuestionId == questionId);
        var results = DeserializeRequired<List<AssessmentQuestionMarkingResultDto>>(attempt.MarkingJson, "Stored marking data is invalid.");
        if (question is null ||
            !results.Any(item =>
                item.QuestionId == questionId &&
                item.MarkingStatus == "PENDING_EDUCATOR_REVIEW"))
        {
            throw Conflict("AI marking assistance is available only for questions pending human marking.");
        }

        var answer = DeserializeRequired<Dictionary<string, string>>(attempt.AnswersJson, "Stored answers are invalid.")
            .GetValueOrDefault(questionId, string.Empty);
        var rubric = DeserializeRequired<List<AssessmentQuestionMarkDto>>(paper.MemorandumJson, "Stored memorandum is invalid.")
            .Single(item => item.QuestionId == questionId)
            .Rubric ?? [];
        if (rubric.Count == 0)
        {
            throw Conflict("This question has no approved marking rubric for AI assistance.");
        }

        if (!_openAiService.IsConfigured())
        {
            throw new AssessmentWorkflowException(
                StatusCodes.Status503ServiceUnavailable,
                "ASSESSMENT_MARKING_UNAVAILABLE",
                "AI marking assistance is unavailable because the provider is not configured.");
        }

        var prompt = $$"""
            Propose a provisional rubric-based mark for the learner response below.
            Do not reveal or infer a hidden answer key. Assess only the supplied rubric and response.
            Return one proposed score for every criterion ID, never exceeding its available marks.
            The educator, not the AI, makes the final marking decision.

            Question: {{question.Prompt}}
            Stimulus: {{question.Stimulus}}
            Learner response: {{answer}}
            Rubric:
            {{JsonSerializer.Serialize(rubric, JsonOptions)}}
            """;
        var model = _model;
        var reservation = _costGovernance.ReserveBudget(
            educatorId,
            model,
            estimatedInputTokens: Math.Max(100, prompt.Length / 4),
            estimatedMaxOutputTokens: 700,
            tier: "plus");
        if (!reservation.Allowed)
        {
            throw new AssessmentWorkflowException(
                StatusCodes.Status429TooManyRequests,
                "AI_BUDGET_EXCEEDED",
                reservation.Reason);
        }

        var completion = await _openAiService.GenerateControlledCompletionAsync(new AiCompletionRequestDto
        {
            Prompt = prompt,
            LearnerId = educatorId,
            ServiceName = "ASSESSMENT_AI_MARKING_PROPOSAL",
            MaxTokens = 700,
            Model = model,
            IdempotencyKey = $"assessment-marking:{attemptId:N}:{questionId}",
            SystemPromptOverride =
                "You are a provisional marking assistant. Return only rubric-based JSON scores. " +
                "Do not finalize marks, expose answer keys, or override the educator.",
            ResponseSchemaName = "caps_assessment_marking_proposal_v1",
            ResponseJsonSchema = CreateAssessmentMarkingSchema()
        }, reservation.ReservationId, cancellationToken);
        if (!completion.Success || string.IsNullOrWhiteSpace(completion.GeneratedText))
        {
            throw new AssessmentWorkflowException(
                StatusCodes.Status503ServiceUnavailable,
                "ASSESSMENT_MARKING_FAILED",
                completion.Error ?? "The AI provider did not return a usable marking proposal.");
        }

        GeneratedAssessmentMarkingPayload generated;
        try
        {
            generated = JsonSerializer.Deserialize<GeneratedAssessmentMarkingPayload>(completion.GeneratedText, JsonOptions)
                ?? throw InvalidGeneratedPaper();
        }
        catch (JsonException)
        {
            throw new AssessmentWorkflowException(
                StatusCodes.Status502BadGateway,
                "INVALID_AI_MARKING_PROPOSAL",
                "The AI provider returned an invalid marking proposal.");
        }

        var rubricById = rubric.ToDictionary(item => item.CriterionId, StringComparer.Ordinal);
        if (generated.Confidence is < 0 or > 1 ||
            string.IsNullOrWhiteSpace(generated.Rationale) ||
            generated.Rationale.Length > 2000 ||
            generated.Criteria is null ||
            generated.Criteria.Any(item =>
                item is null ||
                !rubricById.TryGetValue(item.CriterionId, out var criterion) ||
                item.MarksAwarded < 0 ||
                item.MarksAwarded > criterion.Marks ||
                item.Feedback is null ||
                item.Feedback.Length > 500) ||
            generated.Criteria.Select(item => item.CriterionId).Distinct(StringComparer.Ordinal).Count() != rubric.Count ||
            generated.Criteria.Count != rubric.Count)
        {
            throw new AssessmentWorkflowException(
                StatusCodes.Status502BadGateway,
                "INVALID_AI_MARKING_PROPOSAL",
                "The AI marking proposal failed rubric and score validation.");
        }

        var proposal = new AssessmentAiMarkingProposalDto(
            questionId,
            "OpenAI",
            completion.ModelUsed,
            _timeProvider.GetUtcNow().UtcDateTime,
            generated.Confidence,
            generated.Rationale.Trim(),
            generated.Criteria.Sum(item => item.MarksAwarded),
            generated.Criteria.Select(item => new AssessmentCriterionScoreResultDto(
                item.CriterionId,
                item.MarksAwarded,
                item.Feedback.Trim())).ToList());
        proposals[questionId] = proposal;
        attempt.AiMarkingProposalsJson = JsonSerializer.Serialize(proposals, JsonOptions);
        await SaveWorkflowChangesAsync(cancellationToken);
        return proposal;
    }

    public async Task<AssessmentAttemptDto> SaveAttemptAnswersAsync(
        string learnerId,
        Guid attemptId,
        SubmitAssessmentAttemptRequestDto request,
        CancellationToken cancellationToken)
    {
        EnsureActor(learnerId);
        var attempt = await _db.AssessmentAttempts
            .SingleOrDefaultAsync(item => item.AttemptId == attemptId && item.LearnerId == learnerId, cancellationToken);
        if (attempt is null)
        {
            throw NotFound();
        }
        if (attempt.Status != "IN_PROGRESS")
        {
            throw Conflict("Answers can only be saved while the attempt is in progress.");
        }

        var paper = await FindPaperAsync(attempt.PaperId, cancellationToken);
        await EnsureLearnerEnrolledAsync(learnerId, paper, cancellationToken);
        if (_timeProvider.GetUtcNow().UtcDateTime >= attempt.StartedAtUtc.AddMinutes(paper.DurationMinutes))
        {
            var savedAnswers = DeserializeRequired<Dictionary<string, string>>(attempt.AnswersJson, "Stored answers are invalid.");
            var results = MarkAnswers(paper, savedAnswers);
            attempt.MarkingJson = JsonSerializer.Serialize(results, JsonOptions);
            attempt.Score = results.Sum(item => item.MarksAwarded);
            attempt.Status = results.Any(item => item.MarkingStatus == "PENDING_EDUCATOR_REVIEW")
                ? "AWAITING_REVIEW"
                : "TIMED_OUT";
            attempt.SubmittedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;
            await SaveWorkflowChangesAsync(cancellationToken);
            return ToAttemptDto(attempt, paper.TotalMarks);
        }
        ValidateAnswers(request, paper);
        attempt.AnswersJson = JsonSerializer.Serialize(request.Answers, JsonOptions);
        await SaveWorkflowChangesAsync(cancellationToken);
        return ToAttemptDto(attempt, paper.TotalMarks);
    }

    public async Task<AssessmentAttemptResultDto> SubmitAttemptAsync(
        string learnerId,
        Guid attemptId,
        SubmitAssessmentAttemptRequestDto request,
        CancellationToken cancellationToken)
    {
        EnsureActor(learnerId);
        var attempt = await _db.AssessmentAttempts
            .SingleOrDefaultAsync(item => item.AttemptId == attemptId && item.LearnerId == learnerId, cancellationToken);
        if (attempt is null)
        {
            throw NotFound();
        }
        var paper = await FindPaperAsync(attempt.PaperId, cancellationToken);
        await EnsureLearnerEnrolledAsync(learnerId, paper, cancellationToken);
        if (attempt.Status != "IN_PROGRESS")
        {
            if (attempt.SubmittedAtUtc is not null &&
                attempt.Status is "SUBMITTED" or "TIMED_OUT" or "AWAITING_REVIEW" or "MARKED")
            {
                var existingResults = DeserializeRequired<List<AssessmentQuestionMarkingResultDto>>(
                    attempt.MarkingJson,
                    "Stored marking data is invalid.");
                return new AssessmentAttemptResultDto(
                    ToAttemptDto(attempt, paper.TotalMarks),
                    existingResults,
                    MemorandumUnlocked: CanReleaseMemorandum(paper, attempt));
            }
            throw Conflict("This assessment attempt has already been submitted.");
        }

        var timedOut = _timeProvider.GetUtcNow().UtcDateTime >= attempt.StartedAtUtc.AddMinutes(paper.DurationMinutes);
        Dictionary<string, string> answerSet;
        if (timedOut)
        {
            answerSet = DeserializeRequired<Dictionary<string, string>>(attempt.AnswersJson, "Stored answers are invalid.");
        }
        else
        {
            ValidateAnswers(request, paper);
            answerSet = request.Answers;
        }
        if (answerSet.Count == 0 || answerSet.Values.All(string.IsNullOrWhiteSpace))
        {
            throw Invalid("A blank assessment submission cannot be used to unlock a memorandum.");
        }
        var results = MarkAnswers(paper, answerSet);

        attempt.AnswersJson = JsonSerializer.Serialize(answerSet, JsonOptions);
        attempt.MarkingJson = JsonSerializer.Serialize(results, JsonOptions);
        attempt.Score = results.Sum(item => item.MarksAwarded);
        attempt.Status = results.Any(item => item.MarkingStatus == "PENDING_EDUCATOR_REVIEW")
            ? "AWAITING_REVIEW"
            : timedOut ? "TIMED_OUT" : "SUBMITTED";
        attempt.SubmittedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;
        await SaveWorkflowChangesAsync(cancellationToken);
        return new AssessmentAttemptResultDto(
            ToAttemptDto(attempt, paper.TotalMarks),
            results,
            MemorandumUnlocked: CanReleaseMemorandum(paper, attempt));
    }

    public async Task<AssessmentAttemptDto> ReviewAttemptAsync(
        string educatorId,
        Guid attemptId,
        ReviewAssessmentAttemptRequestDto request,
        CancellationToken cancellationToken)
    {
        EnsureActor(educatorId);
        if (request?.Questions is null || request.Questions.Count == 0)
        {
            throw Invalid("At least one question review is required.");
        }

        var attempt = await _db.AssessmentAttempts
            .SingleOrDefaultAsync(item => item.AttemptId == attemptId, cancellationToken);
        if (attempt is null)
        {
            throw NotFound();
        }
        if (attempt.Status != "AWAITING_REVIEW")
        {
            throw Conflict("Only submitted attempts awaiting educator review can be marked.");
        }

        var paper = await FindPaperAsync(attempt.PaperId, cancellationToken);
        await EnsureEducatorMembershipAsync(educatorId, paper.InstitutionId, cancellationToken);
        var questions = DeserializeRequired<List<AssessmentQuestionDto>>(paper.QuestionsJson, "Stored paper questions are invalid.");
        var memorandum = DeserializeRequired<List<AssessmentQuestionMarkDto>>(paper.MemorandumJson, "Stored memorandum is invalid.")
            .ToDictionary(item => item.QuestionId, StringComparer.Ordinal);
        var results = DeserializeRequired<List<AssessmentQuestionMarkingResultDto>>(attempt.MarkingJson, "Stored marking data is invalid.");
        var pendingIds = results
            .Where(item => item.MarkingStatus == "PENDING_EDUCATOR_REVIEW")
            .Select(item => item.QuestionId)
            .ToHashSet(StringComparer.Ordinal);
        if (request.Questions.Any(item => item is null || string.IsNullOrWhiteSpace(item.QuestionId)) ||
            request.Questions.Select(item => item.QuestionId).Distinct(StringComparer.Ordinal).Count() != request.Questions.Count ||
            request.Questions.Count != pendingIds.Count ||
            request.Questions.Any(item => !pendingIds.Contains(item.QuestionId)))
        {
            throw Invalid("Submit exactly one review for every question awaiting educator marking.");
        }

        var reviews = request.Questions.ToDictionary(item => item.QuestionId, StringComparer.Ordinal);
        foreach (var question in questions.Where(item => pendingIds.Contains(item.QuestionId)))
        {
            var review = reviews[question.QuestionId];
            var mark = memorandum[question.QuestionId];
            var rubric = mark.Rubric ?? [];
            if (review.Criteria is null ||
                review.Criteria.Any(item => item is null) ||
                review.Criteria.Select(item => item.CriterionId).Distinct(StringComparer.Ordinal).Count() != review.Criteria.Count ||
                review.Criteria.Count != rubric.Count ||
                review.Criteria.Any(item =>
                    string.IsNullOrWhiteSpace(item.CriterionId) ||
                    item.MarksAwarded < 0 ||
                    item.Feedback is null ||
                    item.Feedback.Length > 500) ||
                review.Feedback is null ||
                review.Feedback.Length > 2000)
            {
                throw Invalid($"The rubric review for {question.QuestionId} is incomplete or invalid.");
            }

            var rubricById = rubric.ToDictionary(item => item.CriterionId, StringComparer.Ordinal);
            if (review.Criteria.Any(item =>
                    !rubricById.TryGetValue(item.CriterionId, out var criterion) ||
                    item.MarksAwarded > criterion.Marks))
            {
                throw Invalid($"The rubric review for {question.QuestionId} exceeds its approved criteria.");
            }

            var criterionScores = review.Criteria.Select(item => new AssessmentCriterionScoreResultDto(
                item.CriterionId,
                item.MarksAwarded,
                item.Feedback?.Trim() ?? string.Empty)).ToList();
            var awarded = criterionScores.Sum(item => item.MarksAwarded);
            var resultIndex = results.FindIndex(item => item.QuestionId == question.QuestionId);
            results[resultIndex] = results[resultIndex] with
            {
                MarksAwarded = awarded,
                MarkingStatus = "EDUCATOR_REVIEWED",
                Feedback = review.Feedback?.Trim() ?? string.Empty,
                RubricScores = criterionScores
            };
        }

        attempt.MarkingJson = JsonSerializer.Serialize(results, JsonOptions);
        attempt.Score = results.Sum(item => item.MarksAwarded);
        attempt.Status = "MARKED";
        attempt.MarkedByUserId = educatorId;
        attempt.MarkedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;
        await SaveWorkflowChangesAsync(cancellationToken);
        return ToAttemptDto(attempt, paper.TotalMarks);
    }

    public async Task<AssessmentDocumentDto?> GetDocumentAsync(
        string actorId,
        bool isEducator,
        Guid paperId,
        Guid? attemptId,
        string documentType,
        CancellationToken cancellationToken)
    {
        EnsureActor(actorId);
        if (string.IsNullOrWhiteSpace(documentType))
        {
            throw Invalid("A document type is required.");
        }
        var paper = await _db.AssessmentPapers
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.PaperId == paperId, cancellationToken);
        if (paper is null || paper.Status != "PUBLISHED")
        {
            return null;
        }
        if (isEducator)
        {
            await EnsureEducatorMembershipAsync(actorId, paper.InstitutionId, cancellationToken);
        }
        else
        {
            await EnsureLearnerEnrolledAsync(actorId, paper, cancellationToken);
        }

        var type = documentType.Trim().ToUpperInvariant();
        if (type is not ("QUESTION_PAPER" or "MEMORANDUM" or "MARKED_PAPER" or "LEARNER_FEEDBACK" or "EDUCATOR_REPORT"))
        {
            throw Invalid("The requested PDF document type is not supported.");
        }

        IReadOnlyList<string> lines =
        [
            "Lamp of Wisdom",
            paper.Title,
            $"Subject: {paper.SubjectId}",
            $"Curriculum: CAPS {paper.CurriculumVersion}",
            $"Academic year: {paper.AcademicYear}",
            $"Paper reference: {paper.PaperId}",
            $"Total marks: {paper.TotalMarks}",
            $"Duration: {paper.DurationMinutes} minutes",
            ""
        ];

        if (type == "QUESTION_PAPER")
        {
            var questions = DeserializeRequired<List<AssessmentQuestionDto>>(paper.QuestionsJson, "Stored paper questions are invalid.");
            lines = lines.Concat(questions.SelectMany(question =>
                new[]
                {
                    $"{question.QuestionId}  {question.Prompt}",
                    question.Stimulus,
                    $"[{question.Marks} marks]",
                    ""
                })).ToList();
        }
        else if (type == "MEMORANDUM")
        {
            var memorandum = await GetMemorandumAsync(actorId, isEducator, paperId, attemptId, cancellationToken)
                ?? throw NotFound();
            lines = lines.Concat(memorandum.Questions.SelectMany(question =>
            {
                var result = new List<string>
                {
                    $"{question.QuestionId}",
                    string.IsNullOrWhiteSpace(question.ExpectedAnswer)
                        ? "Apply approved rubric:"
                        : $"Answer: {question.ExpectedAnswer}",
                    question.Explanation,
                    $"[{question.Marks} marks]",
                    ""
                };
                if (question.Rubric is not null)
                {
                    result.AddRange(question.Rubric.Select(rubric =>
                        $"- {rubric.Description} [{rubric.Marks} marks]"));
                }
                return result;
            })).ToList();
        }
        else
        {
            if (attemptId is null)
            {
                throw Forbidden("A submitted attempt is required for this learner document.");
            }
            var attempt = await _db.AssessmentAttempts
                .AsNoTracking()
                .SingleOrDefaultAsync(item =>
                    item.AttemptId == attemptId &&
                    item.PaperId == paperId &&
                    (isEducator || item.LearnerId == actorId),
                    cancellationToken);
            if (attempt is null ||
                attempt.Status is not ("SUBMITTED" or "TIMED_OUT" or "AWAITING_REVIEW" or "MARKED"))
            {
                throw Forbidden("The requested marked document is not available.");
            }
            var marking = DeserializeRequired<List<AssessmentQuestionMarkingResultDto>>(
                attempt.MarkingJson,
                "Stored marking data is invalid.");
            lines = lines.Concat(marking.SelectMany(result =>
                new[]
                {
                    $"{result.QuestionId}",
                    $"Learner answer: {result.LearnerAnswer}",
                    $"Marks: {result.MarksAwarded}/{result.MarksAvailable}",
                    $"Status: {result.MarkingStatus}",
                    $"Feedback: {result.Feedback}",
                    ""
                })).ToList();
        }

        var pdf = BuildPdf(lines);
        var sha256 = Convert.ToHexString(SHA256.HashData(pdf)).ToLowerInvariant();
        var fileName = $"{paper.PaperId:N}-{type.ToLowerInvariant()}.pdf";
        return new AssessmentDocumentDto(fileName, "application/pdf", pdf, sha256);
    }

    private static byte[] BuildPdf(IReadOnlyList<string> lines)
    {
        var objects = new List<byte[]>();
        objects.Add(Encoding.ASCII.GetBytes("<< /Type /Catalog /Pages 2 0 R >>"));
        objects.Add(Encoding.ASCII.GetBytes("<< /Type /Pages /Kids [5 0 R] /Count 1 >>"));
        objects.Add(Encoding.ASCII.GetBytes("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>"));

        var streamLines = new List<string> { "BT", "/F1 11 Tf", "50 790 Td", "14 TL" };
        foreach (var line in lines.Take(42))
        {
            var safe = EscapePdfText(line ?? string.Empty);
            streamLines.Add($"({safe}) Tj");
            streamLines.Add("T*");
        }
        streamLines.Add("ET");
        var stream = Encoding.ASCII.GetBytes(string.Join("\n", streamLines));
        objects.Add([
            .. Encoding.ASCII.GetBytes($"<< /Length {stream.Length} >>\nstream\n"),
            .. stream,
            .. Encoding.ASCII.GetBytes("\nendstream")
        ]);
        objects.Add(Encoding.ASCII.GetBytes("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 3 0 R >> >> /Contents 4 0 R >>"));

        using var output = new MemoryStream();
        var header = Encoding.ASCII.GetBytes("%PDF-1.4\n%\xE2\xE3\xCF\xD3\n");
        output.Write(header);
        var offsets = new int[objects.Count + 1];
        for (var index = 0; index < objects.Count; index++)
        {
            offsets[index + 1] = (int)output.Length;
            var objectHeader = Encoding.ASCII.GetBytes($"{index + 1} 0 obj\n");
            output.Write(objectHeader);
            output.Write(objects[index]);
            output.Write(Encoding.ASCII.GetBytes("\nendobj\n"));
        }
        var xrefOffset = (int)output.Length;
        var xref = new StringBuilder($"xref\n0 {objects.Count + 1}\n0000000000 65535 f \n");
        for (var index = 1; index <= objects.Count; index++)
        {
            xref.Append($"{offsets[index]:0000000000} 00000 n \n");
        }
        xref.Append($"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xrefOffset}\n%%EOF\n");
        output.Write(Encoding.ASCII.GetBytes(xref.ToString()));
        return output.ToArray();
    }

    private static string EscapePdfText(string text)
    {
        var ascii = Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(text));
        return ascii.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("(", "\\(", StringComparison.Ordinal)
            .Replace(")", "\\)", StringComparison.Ordinal);
    }

    public async Task<AssessmentMemorandumDto?> GetMemorandumAsync(
        string actorId,
        bool isEducator,
        Guid paperId,
        Guid? attemptId,
        CancellationToken cancellationToken)
    {
        EnsureActor(actorId);
        var paper = await _db.AssessmentPapers
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.PaperId == paperId, cancellationToken);
        if (paper is null || paper.Status != "PUBLISHED")
        {
            return null;
        }

        if (isEducator)
        {
            await EnsureEducatorMembershipAsync(actorId, paper.InstitutionId, cancellationToken);
        }
        else
        {
            if (attemptId is null)
            {
                throw Forbidden("A submitted attempt is required to unlock the memorandum.");
            }
            var submittedAttempt = await _db.AssessmentAttempts
                .AsNoTracking()
                .SingleOrDefaultAsync(item =>
                    item.AttemptId == attemptId &&
                    item.PaperId == paperId &&
                    item.LearnerId == actorId,
                    cancellationToken);
            if (submittedAttempt is null ||
                submittedAttempt.Status is not ("SUBMITTED" or "TIMED_OUT" or "MARKED") ||
                !CanReleaseMemorandum(paper, submittedAttempt))
            {
                throw Forbidden("The memorandum is not yet available under this assessment's release policy.");
            }
            await EnsureLearnerEnrolledAsync(actorId, paper, cancellationToken);
        }

        var questions = DeserializeRequired<List<AssessmentQuestionMarkDto>>(paper.MemorandumJson, "Stored memorandum is invalid.");
        return new AssessmentMemorandumDto(paper.PaperId, paper.Title, paper.TotalMarks, questions);
    }

    private async Task EnsureEducatorMembershipAsync(string userId, Guid institutionId, CancellationToken cancellationToken)
    {
        var activeMember = await ActiveEducatorInstitutionIds(userId)
            .AnyAsync(item => item == institutionId, cancellationToken);
        if (!activeMember)
        {
            throw Forbidden("An active membership in this institution is required.");
        }
    }

    private IQueryable<Guid> ActiveEducatorInstitutionIds(string userId)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        return
            from membership in _db.InstitutionMemberships.AsNoTracking()
            join assignment in _db.UserRoleAssignments.AsNoTracking()
                on membership.RoleAssignmentId equals assignment.AssignmentId
            join role in _db.PlatformRoles.AsNoTracking()
                on assignment.RoleId equals role.RoleId
            where membership.UserId == userId &&
                  membership.Status == IdentityStatusCodes.Active &&
                  membership.RevokedAtUtc == null &&
                  (membership.ExpiresAtUtc == null || membership.ExpiresAtUtc > now) &&
                  assignment.UserId == userId &&
                  assignment.Status == IdentityStatusCodes.Active &&
                  assignment.RevokedAtUtc == null &&
                  assignment.EffectiveAtUtc <= now &&
                  (assignment.ExpiresAtUtc == null || assignment.ExpiresAtUtc > now) &&
                  (role.Code == PlatformRoleCodes.Teacher ||
                   role.Code == PlatformRoleCodes.Principal ||
                   role.Code == PlatformRoleCodes.SchoolAdministrator) &&
                  role.IsActive
            select membership.InstitutionId;
    }

    private async Task EnsureLearnerEnrolledAsync(
        string learnerId,
        AssessmentPaperEntity paper,
        CancellationToken cancellationToken)
    {
        var enrollment = await _db.LearnerSubjectEnrollments
            .AsNoTracking()
            .AnyAsync(item =>
                item.LearnerId == learnerId &&
                item.SubjectId == paper.SubjectId &&
                item.InstitutionId == paper.InstitutionId &&
                item.AcademicYear == paper.AcademicYear &&
                item.Status == "ACTIVE" &&
                item.EffectiveFrom <= DateOnly.FromDateTime((paper.PublishedAtUtc ?? paper.CreatedAtUtc).Date) &&
                (item.EffectiveTo == null || item.EffectiveTo >= DateOnly.FromDateTime((paper.PublishedAtUtc ?? paper.CreatedAtUtc).Date)),
                cancellationToken);
        if (!enrollment)
        {
            throw Forbidden("An active official subject enrolment at this institution is required.");
        }
    }

    private async Task EnsureMapFingerprintCurrentAsync(AssessmentPaperEntity paper, CancellationToken cancellationToken)
    {
        var map = await _db.CurriculumLearningMaps
            .AsNoTracking()
            .SingleOrDefaultAsync(item =>
                item.LearningMapId == paper.LearningMapId &&
                item.Status == "APPROVED_FOR_USE" &&
                item.SubjectId == paper.SubjectId &&
                item.CurriculumVersion == paper.CurriculumVersion,
                cancellationToken);
        if (map is null)
        {
            throw MissingVerifiedMap();
        }

        var topicIds = await _db.CurriculumTopics
            .AsNoTracking()
            .Where(item => item.LearningMapId == map.LearningMapId && item.Status == "APPROVED_FOR_USE")
            .Select(item => item.TopicId)
            .ToListAsync(cancellationToken);
        var selectedIds = DeserializeRequired<List<Guid>>(paper.OutcomeIdsJson, "Stored outcome references are invalid.");
        var allOutcomes = await _db.CurriculumLearningOutcomes
            .AsNoTracking()
            .Where(item => topicIds.Contains(item.TopicId) && item.Status == "APPROVED_FOR_USE")
            .OrderBy(item => item.SortOrder)
            .ToListAsync(cancellationToken);
        if (selectedIds.Any(id => allOutcomes.All(outcome => outcome.OutcomeId != id)) ||
            ComputeMapFingerprint(map, allOutcomes, await _db.CurriculumTopics
                .AsNoTracking()
                .Where(item => topicIds.Contains(item.TopicId))
                .ToListAsync(cancellationToken)) != paper.MapContentFingerprint)
        {
            throw Conflict("The approved map content has changed since this paper was generated.");
        }
    }

    private async Task<AssessmentPaperEntity> FindPaperAsync(Guid paperId, CancellationToken cancellationToken)
    {
        var paper = await _db.AssessmentPapers.SingleOrDefaultAsync(item => item.PaperId == paperId, cancellationToken);
        return paper ?? throw NotFound();
    }

    private async Task SaveWorkflowChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw Conflict("This assessment changed in another request. Reload it and try again.");
        }
    }

    private static string ComputeMapFingerprint(
        CurriculumLearningMapEntity map,
        IReadOnlyList<CurriculumLearningOutcomeEntity> outcomes,
        IReadOnlyList<CurriculumTopicEntity> topics)
    {
        var topicTitles = topics.ToDictionary(item => item.TopicId, item => item.Title);
        var content = string.Join(
            "\n",
            map.LearningMapId,
            map.SubjectId,
            map.Grade,
            map.Title,
            map.CurriculumVersion,
            map.PolicyVersion,
            map.SourceAuthority,
            map.SourceDocument,
            map.SourceUrl,
            string.Join("\n", topics
                .OrderBy(item => item.SortOrder)
                .Select(item => $"{item.TopicId}|{item.Title}|{item.Description}")),
            string.Join("\n", outcomes
                .OrderBy(item => item.SortOrder)
                .Select(item => $"{item.OutcomeId}|{item.OutcomeCode}|{item.Description}|{item.CognitiveLevel}|{topicTitles.GetValueOrDefault(item.TopicId)}")));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(content)));
    }

    private static GeneratedAssessmentPayload ParseGeneratedPayload(string generatedText)
    {
        var json = generatedText.Trim();
        if (json.StartsWith("```", StringComparison.Ordinal))
        {
            var firstNewLine = json.IndexOf('\n');
            var lastFence = json.LastIndexOf("```", StringComparison.Ordinal);
            if (firstNewLine >= 0 && lastFence > firstNewLine)
            {
                json = json[(firstNewLine + 1)..lastFence].Trim();
            }
        }

        try
        {
            return JsonSerializer.Deserialize<GeneratedAssessmentPayload>(json, JsonOptions)
                ?? throw Invalid("The assessment provider returned empty question data.");
        }
        catch (JsonException)
        {
            throw new AssessmentWorkflowException(
                StatusCodes.Status502BadGateway,
                "INVALID_GENERATED_ASSESSMENT",
                "The assessment provider returned invalid structured paper data.");
        }
    }

    private static JsonElement CreateAssessmentQuestionSchema() =>
        JsonSerializer.SerializeToElement(new
        {
            type = "object",
            properties = new
            {
                questions = new
                {
                    type = "array",
                    items = new
                    {
                        type = "object",
                        properties = new
                        {
                            questionId = new { type = "string" },
                            outcomeId = new { type = "string" },
                            questionType = new
                            {
                                type = "string",
                                @enum = SupportedQuestionTypes.OrderBy(item => item, StringComparer.Ordinal).ToArray()
                            },
                            prompt = new { type = "string" },
                            stimulus = new { type = "string" },
                            options = new { type = "array", items = new { type = "string" } },
                            correctAnswer = new { type = "string" },
                            explanation = new { type = "string" },
                            marks = new { type = "integer" },
                            rubric = new
                            {
                                type = "array",
                                items = new
                                {
                                    type = "object",
                                    properties = new
                                    {
                                        criterionId = new { type = "string" },
                                        description = new { type = "string" },
                                        marks = new { type = "integer" }
                                    },
                                    required = new[] { "criterionId", "description", "marks" },
                                    additionalProperties = false
                                }
                            }
                        },
                        required = new[]
                        {
                            "questionId", "outcomeId", "questionType", "prompt", "stimulus",
                            "options", "correctAnswer", "explanation", "marks", "rubric"
                        },
                        additionalProperties = false
                    }
                }
            },
            required = new[] { "questions" },
            additionalProperties = false
        });

    private static JsonElement CreateAssessmentMarkingSchema() =>
        JsonSerializer.SerializeToElement(new
        {
            type = "object",
            properties = new
            {
                confidence = new { type = "number" },
                rationale = new { type = "string" },
                criteria = new
                {
                    type = "array",
                    items = new
                    {
                        type = "object",
                        properties = new
                        {
                            criterionId = new { type = "string" },
                            marksAwarded = new { type = "integer" },
                            feedback = new { type = "string" }
                        },
                        required = new[] { "criterionId", "marksAwarded", "feedback" },
                        additionalProperties = false
                    }
                }
            },
            required = new[] { "confidence", "rationale", "criteria" },
            additionalProperties = false
        });

    private static void ValidateGeneratedPayload(
        GeneratedAssessmentPayload payload,
        PaperGenerationRequestDto request,
        IReadOnlyList<CurriculumLearningOutcomeEntity> outcomes)
    {
        var outcomeIds = outcomes.Select(item => item.OutcomeId).ToHashSet();
        if (payload.Questions is null ||
            payload.Questions.Any(question => question is null) ||
            payload.Questions.Count == 0 ||
            payload.Questions.Count > 100 ||
            payload.Questions.Sum(question => question.Marks) != request.TotalMarks)
        {
            throw InvalidGeneratedPaper();
        }

        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var question in payload.Questions)
        {
            if (question is null ||
                string.IsNullOrWhiteSpace(question.QuestionType) ||
                question.Options is null ||
                question.Rubric is null ||
                question.Stimulus is null)
            {
                throw InvalidGeneratedPaper();
            }
            var type = question.QuestionType.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(question.QuestionId) ||
                question.QuestionId.Trim().Length > 80 ||
                !ids.Add(question.QuestionId.Trim()) ||
                !outcomeIds.Contains(question.OutcomeId) ||
                question.Marks <= 0 ||
                question.Marks > request.TotalMarks ||
                string.IsNullOrWhiteSpace(question.Prompt) ||
                question.Prompt.Length > 4000 ||
                question.Stimulus.Length > 5000 ||
                string.IsNullOrWhiteSpace(question.Explanation) ||
                question.Explanation.Length > 2000 ||
                !SupportedQuestionTypes.Contains(type))
            {
                throw InvalidGeneratedPaper();
            }

            if (AutoMarkedQuestionTypes.Contains(type))
            {
                if (string.IsNullOrWhiteSpace(question.CorrectAnswer) ||
                    question.Rubric.Count != 0)
                {
                    throw InvalidGeneratedPaper();
                }
                if (type == "MULTIPLE_CHOICE" &&
                    (question.Options.Count < 2 ||
                     question.Options.Count > 8 ||
                     question.Options.Any(string.IsNullOrWhiteSpace) ||
                     !question.Options.Contains(question.CorrectAnswer, StringComparer.Ordinal)))
                {
                    throw InvalidGeneratedPaper();
                }
                if (type == "MULTI_SELECT")
                {
                    if (question.Options.Count < 2 ||
                        question.Options.Count > 12 ||
                        question.Options.Any(string.IsNullOrWhiteSpace))
                    {
                        throw InvalidGeneratedPaper();
                    }
                    try
                    {
                        var selected = JsonSerializer.Deserialize<List<string>>(question.CorrectAnswer, JsonOptions);
                        if (selected is null ||
                            selected.Count is < 1 or > 12 ||
                            selected.Any(item => !question.Options.Contains(item, StringComparer.Ordinal)) ||
                            selected.Distinct(StringComparer.Ordinal).Count() != selected.Count)
                        {
                            throw InvalidGeneratedPaper();
                        }
                    }
                    catch (JsonException)
                    {
                        throw InvalidGeneratedPaper();
                    }
                }
                if ((type is "NUMERIC" or "SHORT_ANSWER" or "FILL_IN_GAP") &&
                    question.Options.Count != 0)
                {
                    throw InvalidGeneratedPaper();
                }
            }
            else if (!string.IsNullOrWhiteSpace(question.CorrectAnswer) ||
                     question.Options.Count != 0 ||
                     question.Rubric.Count == 0 ||
                     question.Rubric.Any(item =>
                         item is null ||
                         string.IsNullOrWhiteSpace(item.CriterionId) ||
                         item.CriterionId.Length > 80 ||
                         string.IsNullOrWhiteSpace(item.Description) ||
                         item.Description.Length > 1000 ||
                         item.Marks <= 0) ||
                     question.Rubric.Select(item => item.CriterionId)
                         .Distinct(StringComparer.Ordinal).Count() != question.Rubric.Count ||
                     question.Rubric.Sum(item => item.Marks) != question.Marks)
            {
                throw InvalidGeneratedPaper();
            }
        }
    }

    private static bool IsAnswerCorrect(string questionType, string answer, string expectedAnswer)
    {
        if (string.IsNullOrWhiteSpace(answer))
        {
            return false;
        }
        var normalizedAnswer = NormalizeAnswer(answer);
        var normalizedExpected = NormalizeAnswer(expectedAnswer);
        if (questionType.Equals("NUMERIC", StringComparison.OrdinalIgnoreCase))
        {
            var expectedParts = expectedAnswer.Split('|', StringSplitOptions.TrimEntries);
            var numericExpected = expectedParts[0];
            if (!decimal.TryParse(normalizedAnswer, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var answerNumber) ||
                !decimal.TryParse(numericExpected, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var expectedNumber))
            {
                return false;
            }
            var tolerance = 0m;
            foreach (var part in expectedParts.Skip(1))
            {
                if (part.StartsWith("tolerance=", StringComparison.OrdinalIgnoreCase) &&
                    decimal.TryParse(part["tolerance=".Length..], System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var configuredTolerance))
                {
                    tolerance = configuredTolerance;
                }
            }
            return Math.Abs(answerNumber - expectedNumber) <= tolerance;
        }
        if (questionType.Equals("MULTI_SELECT", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                var answerItems = JsonSerializer.Deserialize<List<string>>(answer, JsonOptions) ??
                    NormalizeAnswer(answer).Split(',', StringSplitOptions.TrimEntries).ToList();
                var expectedItems = JsonSerializer.Deserialize<List<string>>(expectedAnswer, JsonOptions) ?? [];
                return expectedItems.Count > 0 &&
                    answerItems.Count == expectedItems.Count &&
                    answerItems.Distinct(StringComparer.Ordinal).Count() == answerItems.Count &&
                    expectedItems.All(item => answerItems.Contains(item, StringComparer.Ordinal));
            }
            catch (JsonException)
            {
                return false;
            }
        }
        return string.Equals(normalizedAnswer, normalizedExpected, StringComparison.Ordinal);
    }

    private bool CanReleaseMemorandum(AssessmentPaperEntity paper, AssessmentAttemptEntity attempt)
    {
        if (attempt.Status is not ("SUBMITTED" or "TIMED_OUT" or "MARKED") ||
            attempt.SubmittedAtUtc is null ||
            _timeProvider.GetUtcNow().UtcDateTime <
                attempt.SubmittedAtUtc.Value.AddMinutes(paper.MemorandumReleaseDelayMinutes))
        {
            return false;
        }

        var marking = DeserializeRequired<List<AssessmentQuestionMarkingResultDto>>(
            attempt.MarkingJson,
            "Stored marking data is invalid.");
        if (marking.Any(item => item.MarkingStatus == "PENDING_EDUCATOR_REVIEW"))
        {
            return false;
        }

        if (paper.MemorandumMinimumScorePercentage is not { } minimumPercentage)
        {
            return true;
        }

        return attempt.Score is { } score &&
               score * 100 >= paper.TotalMarks * minimumPercentage;
    }

    private static List<AssessmentQuestionMarkingResultDto> MarkAnswers(
        AssessmentPaperEntity paper,
        IReadOnlyDictionary<string, string> answers)
    {
        var questions = DeserializeRequired<List<AssessmentQuestionDto>>(paper.QuestionsJson, "Stored paper questions are invalid.");
        var memorandum = DeserializeRequired<List<AssessmentQuestionMarkDto>>(paper.MemorandumJson, "Stored memorandum is invalid.")
            .ToDictionary(item => item.QuestionId, StringComparer.Ordinal);
        return questions.Select(question =>
        {
            var answer = answers.GetValueOrDefault(question.QuestionId, string.Empty).Trim();
            var mark = memorandum[question.QuestionId];
            if (!AutoMarkedQuestionTypes.Contains(question.QuestionType))
            {
                return new AssessmentQuestionMarkingResultDto(
                    question.QuestionId,
                    answer,
                    IsCorrect: null,
                    MarksAwarded: 0,
                    MarksAvailable: question.Marks,
                    MarkingStatus: "PENDING_EDUCATOR_REVIEW",
                    Feedback: "Awaiting educator review.",
                    RubricScores: []);
            }

            var correct = IsAnswerCorrect(question.QuestionType, answer, mark.ExpectedAnswer);
            return new AssessmentQuestionMarkingResultDto(
                question.QuestionId,
                answer,
                correct,
                correct ? question.Marks : 0,
                question.Marks,
                "AUTO_MARKED",
                mark.Explanation,
                []);
        }).ToList();
    }

    private async Task RejectNearDuplicateQuestionsAsync(
        GeneratedAssessmentPayload generated,
        string subjectId,
        int academicYear,
        CancellationToken cancellationToken)
    {
        var existingPapers = await _db.AssessmentPapers
            .AsNoTracking()
            .Where(item =>
                item.SubjectId == subjectId &&
                item.AcademicYear == academicYear &&
                item.Status != "REJECTED")
            .Take(500)
            .ToListAsync(cancellationToken);

        var existingQuestions = existingPapers
            .SelectMany(paper => DeserializeRequired<List<AssessmentQuestionDto>>(paper.QuestionsJson, "Stored paper questions are invalid."));
        foreach (var candidate in generated.Questions)
        {
            var candidateFingerprint = NormalizeComparisonText(candidate.Prompt);
            var candidateTokens = ComparisonTokens(candidateFingerprint);
            foreach (var existing in existingQuestions)
            {
                var existingFingerprint = NormalizeComparisonText(existing.Prompt);
                if (candidateFingerprint.Equals(existingFingerprint, StringComparison.Ordinal) ||
                    (candidateTokens.Count > 0 &&
                     JaccardSimilarity(candidateTokens, ComparisonTokens(existingFingerprint)) >= 0.82 &&
                     candidate.OutcomeId == existing.OutcomeId))
                {
                    throw new AssessmentWorkflowException(
                        StatusCodes.Status409Conflict,
                        "NEAR_DUPLICATE_ASSESSMENT_CONTENT",
                        "The provider returned a question that is too similar to existing assessment content for this subject and year.");
                }
            }
        }
    }

    private static string NormalizeComparisonText(string text)
    {
        var normalized = NormalizeAnswer(text);
        return string.Concat(normalized.Where(character =>
            char.IsLetterOrDigit(character) || char.IsWhiteSpace(character)));
    }

    private static HashSet<string> ComparisonTokens(string text) =>
        text.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToHashSet(StringComparer.Ordinal);

    private static double JaccardSimilarity(IReadOnlySet<string> left, IReadOnlySet<string> right)
    {
        if (left.Count == 0 || right.Count == 0)
        {
            return 0;
        }
        var union = left.Union(right).Count();
        return union == 0 ? 0 : (double)left.Intersect(right).Count() / union;
    }

    private static string NormalizeAnswer(string answer) =>
        string.Join(" ", answer.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).ToUpperInvariant();

    private static void ValidateAnswers(SubmitAssessmentAttemptRequestDto request, AssessmentPaperEntity paper)
    {
        if (request.Answers is null)
        {
            throw Invalid("Answer data is required.");
        }
        var questions = DeserializeRequired<List<AssessmentQuestionDto>>(paper.QuestionsJson, "Stored paper questions are invalid.");
        var questionIds = questions.Select(question => question.QuestionId).ToHashSet(StringComparer.Ordinal);
        if (request.Answers.Keys.Any(key => !questionIds.Contains(key)))
        {
            throw Invalid("Answers contain a question ID that is not part of this paper.");
        }
        if (request.Answers.Count > questions.Count || request.Answers.Any(item => item.Value is null || item.Value.Length > 10_000))
        {
            throw Invalid("Answer data exceeds the supported size.");
        }
    }

    private static AssessmentPaperDto ToPaperDto(AssessmentPaperEntity paper)
    {
        var questions = DeserializeRequired<List<AssessmentQuestionDto>>(paper.QuestionsJson, "Stored paper questions are invalid.");
        return new AssessmentPaperDto(
            paper.PaperId,
            paper.InstitutionId,
            paper.SubjectId,
            paper.LearningMapId,
            paper.CurriculumVersion,
            paper.AcademicYear,
            paper.Title,
            paper.CreatedByUserId,
            paper.Status,
            paper.TotalMarks,
            paper.DurationMinutes,
            paper.AssessmentType,
            questions,
            paper.CreatedAtUtc,
            paper.PublishedAtUtc);
    }

    private static AssessmentAttemptDto ToAttemptDto(AssessmentAttemptEntity attempt, int totalMarks) =>
        new(attempt.AttemptId, attempt.PaperId, attempt.Status, attempt.Score, totalMarks, attempt.StartedAtUtc, attempt.SubmittedAtUtc);

    private static T DeserializeRequired<T>(string json, string message)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonOptions) ?? throw Invalid(message);
        }
        catch (JsonException)
        {
            throw new AssessmentWorkflowException(StatusCodes.Status500InternalServerError, "ASSESSMENT_DATA_INVALID", message);
        }
    }

    private static void ValidateGenerationRequest(PaperGenerationRequestDto request)
    {
        if (request.OutcomeIds is null ||
            request.InstitutionId == Guid.Empty ||
            string.IsNullOrWhiteSpace(request.SubjectId) ||
            request.LearningMapId == Guid.Empty ||
            request.OutcomeIds.Count == 0 ||
            request.AcademicYear < 2020 ||
            request.AcademicYear > 2100 ||
            string.IsNullOrWhiteSpace(request.Title) ||
            request.Title.Trim().Length > 240 ||
            request.DurationMinutes is < 10 or > 360 ||
            request.TotalMarks is < 1 or > 300 ||
            string.IsNullOrWhiteSpace(request.Difficulty) ||
            request.Difficulty.Trim().Length > 40 ||
            string.IsNullOrWhiteSpace(request.AssessmentType) ||
            request.AssessmentType.Trim().ToUpperInvariant() is not
                ("PRACTICE" or "DIAGNOSTIC" or "REVISION" or "FORMAL_EXAM" or "TUTOR_ASSIGNED" or "HOMEWORK" or "ADAPTIVE") ||
            request.MemorandumMinimumScorePercentage is < 0 or > 100 ||
            request.MemorandumReleaseDelayMinutes is < 0 or > 10080)
        {
            throw Invalid("The assessment request is incomplete or outside supported limits.");
        }
    }

    private static AssessmentWorkflowException InvalidGeneratedPaper() =>
        new(StatusCodes.Status502BadGateway, "INVALID_GENERATED_ASSESSMENT", "Generated questions failed validation against the approved map and paper requirements.");

    private static AssessmentWorkflowException MissingVerifiedMap() =>
        new(StatusCodes.Status409Conflict, "VERIFIED_MAP_REQUIRED", "Paper generation requires an independently approved CAPS map and approved outcomes for this official subject.");

    private static void EnsureActor(string actorId)
    {
        if (string.IsNullOrWhiteSpace(actorId))
        {
            throw new AssessmentWorkflowException(StatusCodes.Status401Unauthorized, "AUTHENTICATION_REQUIRED", "Authentication is required.");
        }
    }

    private static AssessmentWorkflowException Invalid(string message) =>
        new(StatusCodes.Status400BadRequest, "INVALID_ASSESSMENT_REQUEST", message);

    private static AssessmentWorkflowException Forbidden(string message) =>
        new(StatusCodes.Status403Forbidden, "ASSESSMENT_ACCESS_DENIED", message);

    private static AssessmentWorkflowException NotFound() =>
        new(StatusCodes.Status404NotFound, "ASSESSMENT_NOT_FOUND", "The requested assessment resource was not found.");

    private static AssessmentWorkflowException Conflict(string message) =>
        new(StatusCodes.Status409Conflict, "ASSESSMENT_STATE_CONFLICT", message);
}
