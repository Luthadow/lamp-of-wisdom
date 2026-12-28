using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace LampOfWisdom.Backend.Services;

public sealed class CurriculumMapGovernanceException : Exception
{
    public CurriculumMapGovernanceException(int statusCode, string code, string message)
        : base(message)
    {
        StatusCode = statusCode;
        Code = code;
    }

    public int StatusCode { get; }
    public string Code { get; }
}

public interface ICurriculumMapGovernanceService
{
    Task<IReadOnlyList<CurriculumMapSubjectOptionDto>> GetApprovedSubjectsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<CurriculumMapCoverageDto>> GetCoverageAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<CurriculumMapSummaryDto>> ListAsync(string? status, CancellationToken cancellationToken);
    Task<CurriculumMapDetailDto?> GetAsync(Guid learningMapId, CancellationToken cancellationToken);
    Task<CurriculumMapDetailDto> ExtractDraftAsync(string actorUserId, CurriculumMapExtractionRequest request, CancellationToken cancellationToken);
    Task<CurriculumMapDetailDto> ImportDraftAsync(string actorUserId, CurriculumMapImportRequest request, CancellationToken cancellationToken);
    Task<CurriculumMapDetailDto> UpdateDraftAsync(string actorUserId, Guid learningMapId, CurriculumMapImportRequest request, CancellationToken cancellationToken);
    Task<CurriculumMapDetailDto> SubmitAsync(string actorUserId, Guid learningMapId, CancellationToken cancellationToken);
    Task<CurriculumMapDetailDto> ReviewAsync(string actorUserId, Guid learningMapId, CurriculumMapReviewRequest request, CancellationToken cancellationToken);
}

public sealed class CurriculumMapGovernanceService : ICurriculumMapGovernanceService
{
    private const string SourceAuthority = "Department of Basic Education";
    private const string ResourceType = "CURRICULUM_LEARNING_MAP";
    private static readonly HashSet<string> CognitiveLevels = new(StringComparer.OrdinalIgnoreCase)
    {
        "REMEMBER",
        "UNDERSTANDING",
        "APPLYING",
        "ANALYSING",
        "EVALUATING",
        "CREATING"
    };

    private readonly LampDbContext _db;
    private readonly TimeProvider _timeProvider;
    private readonly IOpenAiService? _openAiService;
    private readonly IAiCostGovernanceService? _costGovernance;
    private readonly string _model;

    public CurriculumMapGovernanceService(
        LampDbContext db,
        TimeProvider timeProvider,
        IOpenAiService? openAiService = null,
        IAiCostGovernanceService? costGovernance = null,
        IOptions<AiOptions>? aiOptions = null)
    {
        _db = db;
        _timeProvider = timeProvider;
        _openAiService = openAiService;
        _costGovernance = costGovernance;
        _model = aiOptions?.Value.DefaultModel ?? "gpt-4o-mini";
    }

    public async Task<IReadOnlyList<CurriculumMapSubjectOptionDto>> GetApprovedSubjectsAsync(
        CancellationToken cancellationToken)
    {
        return await _db.CurriculumSubjectRecords
            .AsNoTracking()
            .Where(subject =>
                subject.Country == "South Africa" &&
                subject.Curriculum == "CAPS" &&
                subject.ApprovedForSelection &&
                subject.VerificationStatus == "APPROVED_FOR_USE" &&
                subject.Grade >= 4 &&
                subject.Grade <= 12)
            .OrderBy(subject => subject.Grade)
            .ThenBy(subject => subject.SubjectName)
            .Select(subject => new CurriculumMapSubjectOptionDto(
                subject.SubjectId,
                subject.SubjectName,
                subject.Grade,
                subject.CurriculumVersion))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CurriculumMapCoverageDto>> GetCoverageAsync(
        CancellationToken cancellationToken)
    {
        var subjects = await _db.CurriculumSubjectRecords
            .AsNoTracking()
            .Where(subject =>
                subject.Country == "South Africa" &&
                subject.Curriculum == "CAPS" &&
                subject.Grade >= 4 &&
                subject.Grade <= 12)
            .OrderBy(subject => subject.Grade)
            .ThenBy(subject => subject.SubjectName)
            .ToListAsync(cancellationToken);
        var subjectIds = subjects.Select(subject => subject.SubjectId).ToList();
        var maps = await _db.CurriculumLearningMaps
            .AsNoTracking()
            .Where(map => subjectIds.Contains(map.SubjectId))
            .ToListAsync(cancellationToken);
        var mapIds = maps.Select(map => map.LearningMapId).ToList();
        var topics = await _db.CurriculumTopics
            .AsNoTracking()
            .Where(topic => mapIds.Contains(topic.LearningMapId))
            .ToListAsync(cancellationToken);
        var topicIds = topics.Select(topic => topic.TopicId).ToList();
        var outcomes = await _db.CurriculumLearningOutcomes
            .AsNoTracking()
            .Where(outcome => topicIds.Contains(outcome.TopicId))
            .ToListAsync(cancellationToken);

        return subjects.Select(subject =>
        {
            var map = maps.SingleOrDefault(candidate =>
                candidate.SubjectId == subject.SubjectId &&
                candidate.Grade == subject.Grade &&
                candidate.CurriculumVersion == subject.CurriculumVersion);
            List<CurriculumTopicEntity> mapTopics = map is null
                ? []
                : topics.Where(topic => topic.LearningMapId == map.LearningMapId).ToList();
            var mapTopicIds = mapTopics.Select(topic => topic.TopicId).ToHashSet();
            var mapOutcomes = outcomes.Where(outcome => mapTopicIds.Contains(outcome.TopicId)).ToList();
            var evidenceCount = mapOutcomes.Count(outcome => !string.IsNullOrWhiteSpace(outcome.EvidenceReference));
            var status = map is null
                ? "MISSING_MAP"
                : map.Status switch
                {
                    "APPROVED_FOR_USE" when mapTopics.Count == 0 || mapOutcomes.Count == 0 => "INCOMPLETE_MAP",
                    "APPROVED_FOR_USE" when evidenceCount != mapOutcomes.Count => "MISSING_EVIDENCE",
                    "APPROVED_FOR_USE" => "VERIFIED",
                    "CANDIDATE" => "CANDIDATE_REVIEW",
                    "PENDING_VERIFICATION" => "PENDING_REVIEW",
                    "REJECTED" => "REJECTED",
                    _ => "DRAFT"
                };

            return new CurriculumMapCoverageDto(
                subject.SubjectId,
                subject.SubjectName,
                subject.Grade,
                subject.CurriculumVersion,
                status,
                map?.LearningMapId,
                mapTopics.Count,
                mapOutcomes.Count,
                evidenceCount);
        }).ToList();
    }

    public async Task<IReadOnlyList<CurriculumMapSummaryDto>> ListAsync(
        string? status,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(status) && !IsKnownStatus(status))
        {
            throw Invalid("INVALID_MAP_STATUS", "The requested map status is not recognised.");
        }

        var mapsQuery = _db.CurriculumLearningMaps.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(status))
        {
            mapsQuery = mapsQuery.Where(map => map.Status == status);
        }

        var maps = await mapsQuery
            .OrderByDescending(map => map.CreatedAtUtc)
            .Take(250)
            .ToListAsync(cancellationToken);
        if (maps.Count == 0)
        {
            return [];
        }

        var subjectIds = maps.Select(map => map.SubjectId).Distinct().ToList();
        var subjects = await _db.CurriculumSubjectRecords
            .AsNoTracking()
            .Where(subject => subjectIds.Contains(subject.SubjectId))
            .ToDictionaryAsync(subject => subject.SubjectId, cancellationToken);
        var mapIds = maps.Select(map => map.LearningMapId).ToList();
        var topics = await _db.CurriculumTopics
            .AsNoTracking()
            .Where(topic => mapIds.Contains(topic.LearningMapId))
            .ToListAsync(cancellationToken);
        var topicIds = topics.Select(topic => topic.TopicId).ToList();
        var outcomeCounts = await _db.CurriculumLearningOutcomes
            .AsNoTracking()
            .Where(outcome => topicIds.Contains(outcome.TopicId))
            .GroupBy(outcome => outcome.TopicId)
            .Select(group => new { TopicId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.TopicId, item => item.Count, cancellationToken);

        return maps.Select(map =>
        {
            var subjectName = subjects.TryGetValue(map.SubjectId, out var subject)
                ? subject.SubjectName
                : map.SubjectId;
            var mapTopics = topics.Where(topic => topic.LearningMapId == map.LearningMapId).ToList();
            return new CurriculumMapSummaryDto(
                map.LearningMapId,
                map.SubjectId,
                subjectName,
                map.Grade,
                map.CurriculumVersion,
                map.Title,
                map.Status,
                map.SourceDocument,
                map.SourceUrl,
                mapTopics.Count,
                mapTopics.Sum(topic => outcomeCounts.GetValueOrDefault(topic.TopicId)),
                map.CreatedAtUtc);
        }).ToList();
    }

    public async Task<CurriculumMapDetailDto?> GetAsync(Guid learningMapId, CancellationToken cancellationToken)
    {
        var map = await _db.CurriculumLearningMaps
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.LearningMapId == learningMapId, cancellationToken);
        return map is null ? null : await ToDetailAsync(map, cancellationToken);
    }

    public async Task<CurriculumMapDetailDto> ExtractDraftAsync(
        string actorUserId,
        CurriculumMapExtractionRequest request,
        CancellationToken cancellationToken)
    {
        EnsureActor(actorUserId);
        if (request is null ||
            !request.RightsConfirmed ||
            string.IsNullOrWhiteSpace(request.SourceText) ||
            request.SourceText.Length > 100_000)
        {
            throw Invalid("INVALID_EXTRACTION_REQUEST", "Rights confirmation and source text are required for AI extraction.");
        }
        if (_openAiService is null || !_openAiService.IsConfigured())
        {
            throw new CurriculumMapGovernanceException(
                StatusCodes.Status503ServiceUnavailable,
                "CURRICULUM_EXTRACTION_UNAVAILABLE",
                "Curriculum extraction is unavailable because the configured AI provider is not available.");
        }

        var subject = await GetApprovedCapsSubjectAsync(request.SubjectId, cancellationToken);
        ValidateExtractionMetadata(request);
        var existingMap = await _db.CurriculumLearningMaps.AnyAsync(map =>
            map.SubjectId == subject.SubjectId &&
            map.Grade == subject.Grade &&
            map.CurriculumVersion == subject.CurriculumVersion,
            cancellationToken);
        if (existingMap)
        {
            throw Conflict("MAP_VERSION_ALREADY_EXISTS", "A map for this subject, grade and curriculum version already exists.");
        }

        var prompt = $$"""
            Extract a candidate CAPS Grade {{subject.Grade}} curriculum map for {{subject.SubjectName}}.
            Use only supplied source text. Do not add official claims absent from the text.
            For every topic and outcome, provide a page or section evidence reference.
            Classify cognitive levels only as: REMEMBER, UNDERSTANDING, APPLYING, ANALYSING, EVALUATING, CREATING.
            Return candidate content only. It must not be represented as independently verified.

            Source title: {{request.SourceDocument}}
            Source version: {{request.SourceDocumentVersion}}
            Source text:
            {{request.SourceText}}
            """;
        var model = _model;
        ReservationResultDto? reservation = null;
        if (_costGovernance is not null)
        {
            reservation = _costGovernance.ReserveBudget(
                actorUserId,
                model,
                estimatedInputTokens: Math.Max(200, prompt.Length / 4),
                estimatedMaxOutputTokens: 4000,
                tier: "plus");
            if (!reservation.Allowed)
            {
                throw new CurriculumMapGovernanceException(
                    StatusCodes.Status429TooManyRequests,
                    "AI_BUDGET_EXCEEDED",
                    reservation.Reason);
            }
        }

        var completion = await _openAiService.GenerateControlledCompletionAsync(new AiCompletionRequestDto
        {
            Prompt = prompt,
            LearnerId = actorUserId,
            ServiceName = "CURRICULUM_MAP_EXTRACTION",
            MaxTokens = 4000,
            Model = model,
            IdempotencyKey = $"curriculum-extraction:{ComputeSha256(request.SourceText)}",
            SystemPromptOverride =
                "Extract evidence-backed curriculum data. Never fabricate missing source evidence. " +
                "Return candidate data only and never claim approval.",
            ResponseSchemaName = "caps_curriculum_extraction_v1",
            ResponseJsonSchema = CreateCurriculumExtractionSchema()
        }, reservation?.ReservationId, cancellationToken);
        if (!completion.Success || string.IsNullOrWhiteSpace(completion.GeneratedText))
        {
            throw new CurriculumMapGovernanceException(
                StatusCodes.Status503ServiceUnavailable,
                "CURRICULUM_EXTRACTION_FAILED",
                completion.Error ?? "The AI provider did not return usable curriculum content.");
        }

        GeneratedCurriculumMapPayload generated;
        try
        {
            generated = JsonSerializer.Deserialize<GeneratedCurriculumMapPayload>(
                completion.GeneratedText,
                new JsonSerializerOptions(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true })
                ?? throw new InvalidOperationException();
        }
        catch (JsonException)
        {
            throw new CurriculumMapGovernanceException(
                StatusCodes.Status502BadGateway,
                "INVALID_CURRICULUM_EXTRACTION",
                "The AI provider returned invalid curriculum extraction JSON.");
        }

        var importTopics = generated.Topics?.Select(topic => new CurriculumMapTopicImportRequest
        {
            ParentTopicId = topic.ParentTopicId,
            Title = topic.Title,
            Description = topic.Description,
            SortOrder = topic.SortOrder,
            Outcomes = topic.Outcomes?.Select(outcome => new CurriculumMapOutcomeImportRequest
            {
                OutcomeCode = outcome.OutcomeCode,
                Description = outcome.Description,
                CognitiveLevel = outcome.CognitiveLevel,
                SortOrder = outcome.SortOrder,
                EvidenceReference = outcome.EvidenceReference,
                ExtractionConfidence = outcome.Confidence
            }).ToList() ?? []
        }).ToList() ?? [];
        ValidateExtractedTopics(importTopics);

        var map = CreateMap(subject, new CurriculumMapImportRequest
        {
            SubjectId = subject.SubjectId,
            Title = string.IsNullOrWhiteSpace(generated.Title) ? request.Title : generated.Title,
            SourceDocument = request.SourceDocument,
            SourceUrl = request.SourceUrl,
            SourceDocumentVersion = request.SourceDocumentVersion,
            RightsBasis = request.RightsBasis,
            EffectiveFrom = request.EffectiveFrom,
            EffectiveTo = request.EffectiveTo
        });
        map.SourceDocumentVersion = request.SourceDocumentVersion.Trim();
        map.RightsBasis = request.RightsBasis.Trim();
        map.SourceContentSha256 = ComputeSha256(request.SourceText);
        map.ExtractionProvider = "OpenAI";
        map.ExtractionModel = completion.ModelUsed;
        map.ExtractedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;
        map.Status = "CANDIDATE";
        AddTopics(map, importTopics, "CANDIDATE");
        _db.CurriculumLearningMaps.Add(map);
        AddAuditEvent(actorUserId, "CURRICULUM_MAP_AI_EXTRACTED", "CANDIDATE", map, "AI candidate content retained pending independent educator review.");
        await _db.SaveChangesAsync(cancellationToken);
        return await ToDetailAsync(map, cancellationToken);
    }

    public async Task<CurriculumMapDetailDto> ImportDraftAsync(
        string actorUserId,
        CurriculumMapImportRequest request,
        CancellationToken cancellationToken)
    {
        EnsureActor(actorUserId);
        ValidateRequest(request);
        var subject = await GetApprovedCapsSubjectAsync(request.SubjectId, cancellationToken);
        ValidateSource(request);

        var existingMap = await _db.CurriculumLearningMaps.AnyAsync(map =>
            map.SubjectId == subject.SubjectId &&
            map.Grade == subject.Grade &&
            map.CurriculumVersion == subject.CurriculumVersion,
            cancellationToken);
        if (existingMap)
        {
            throw Conflict("MAP_VERSION_ALREADY_EXISTS", "A map for this subject, grade and curriculum version already exists. Edit its draft or rejected version.");
        }

        var map = CreateMap(subject, request);
        AddTopics(map, request.Topics, "DRAFT");
        _db.CurriculumLearningMaps.Add(map);
        AddAuditEvent(actorUserId, "CURRICULUM_MAP_IMPORTED", "DRAFT", map, request.SourceDocument);
        await _db.SaveChangesAsync(cancellationToken);
        return await ToDetailAsync(map, cancellationToken);
    }

    public async Task<CurriculumMapDetailDto> UpdateDraftAsync(
        string actorUserId,
        Guid learningMapId,
        CurriculumMapImportRequest request,
        CancellationToken cancellationToken)
    {
        EnsureActor(actorUserId);
        ValidateRequest(request);
        ValidateSource(request);

        var map = await _db.CurriculumLearningMaps
            .SingleOrDefaultAsync(item => item.LearningMapId == learningMapId, cancellationToken);
        if (map is null)
        {
            throw NotFound();
        }
        if (map.Status is not ("DRAFT" or "CANDIDATE" or "REJECTED"))
        {
            throw Conflict("MAP_NOT_EDITABLE", "Only draft or rejected maps can be edited.");
        }
        if (!string.Equals(map.SubjectId, request.SubjectId, StringComparison.Ordinal))
        {
            throw Invalid("MAP_SUBJECT_IMMUTABLE", "A map's subject cannot be changed after import.");
        }

        var subject = await GetApprovedCapsSubjectAsync(map.SubjectId, cancellationToken);
        if (subject.Grade != map.Grade || subject.CurriculumVersion != map.CurriculumVersion)
        {
            throw Conflict("SUBJECT_VERSION_CHANGED", "The approved subject record no longer matches this map version.");
        }

        map.Title = request.Title.Trim();
        map.SourceDocument = request.SourceDocument.Trim();
        map.SourceUrl = request.SourceUrl.Trim();
        map.EffectiveFrom = request.EffectiveFrom;
        map.EffectiveTo = request.EffectiveTo;
        map.Status = "DRAFT";

        var oldTopics = await _db.CurriculumTopics
            .Where(topic => topic.LearningMapId == learningMapId)
            .ToListAsync(cancellationToken);
        var oldTopicIds = oldTopics.Select(topic => topic.TopicId).ToList();
        var oldOutcomes = await _db.CurriculumLearningOutcomes
            .Where(outcome => oldTopicIds.Contains(outcome.TopicId))
            .ToListAsync(cancellationToken);
        _db.CurriculumLearningOutcomes.RemoveRange(oldOutcomes);
        _db.CurriculumTopics.RemoveRange(oldTopics);
        AddTopics(map, request.Topics, "DRAFT");
        AddAuditEvent(actorUserId, "CURRICULUM_MAP_UPDATED", "DRAFT", map, request.SourceDocument);
        await _db.SaveChangesAsync(cancellationToken);
        return await ToDetailAsync(map, cancellationToken);
    }

    public async Task<CurriculumMapDetailDto> SubmitAsync(
        string actorUserId,
        Guid learningMapId,
        CancellationToken cancellationToken)
    {
        EnsureActor(actorUserId);
        var map = await _db.CurriculumLearningMaps
            .SingleOrDefaultAsync(item => item.LearningMapId == learningMapId, cancellationToken);
        if (map is null)
        {
            throw NotFound();
        }
        if (map.Status is not ("DRAFT" or "CANDIDATE" or "REJECTED"))
        {
            throw Conflict("MAP_NOT_SUBMITTABLE", "Only draft or rejected maps can be submitted for review.");
        }

        await ValidateStoredMapAsync(map, cancellationToken);
        map.Status = "PENDING_VERIFICATION";
        await SetChildStatusesAsync(map.LearningMapId, "PENDING_VERIFICATION", cancellationToken);
        AddAuditEvent(actorUserId, "CURRICULUM_MAP_SUBMITTED", "PENDING_VERIFICATION", map, "Submitted for independent review.");
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw Conflict("MAP_CONCURRENTLY_CHANGED", "The map changed while it was being submitted. Reload it and try again.");
        }
        return await ToDetailAsync(map, cancellationToken);
    }

    public async Task<CurriculumMapDetailDto> ReviewAsync(
        string actorUserId,
        Guid learningMapId,
        CurriculumMapReviewRequest request,
        CancellationToken cancellationToken)
    {
        EnsureActor(actorUserId);
        if (request is null ||
            request.Decision is not ("APPROVE" or "REJECT") ||
            string.IsNullOrWhiteSpace(request.Notes) ||
            request.Notes.Trim().Length > 800 ||
            string.IsNullOrWhiteSpace(request.ContentFingerprint))
        {
            throw Invalid("INVALID_MAP_REVIEW", "Choose APPROVE or REJECT, provide review notes of at most 800 characters, and include the fingerprint of the map content reviewed.");
        }

        var map = await _db.CurriculumLearningMaps
            .SingleOrDefaultAsync(item => item.LearningMapId == learningMapId, cancellationToken);
        if (map is null)
        {
            throw NotFound();
        }
        if (map.Status != "PENDING_VERIFICATION")
        {
            throw Conflict("MAP_NOT_AWAITING_REVIEW", "Only maps pending verification can be reviewed.");
        }
        var currentMapDetail = await ToDetailAsync(map, cancellationToken);
        if (!string.Equals(currentMapDetail.ContentFingerprint, request.ContentFingerprint, StringComparison.Ordinal))
        {
            throw Conflict("MAP_CONTENT_CHANGED", "The map changed after it was inspected. Reload the latest map before reviewing it.");
        }

        var submitterId = await _db.SecurityAuditEvents
            .AsNoTracking()
            .Where(eventRecord =>
                eventRecord.ResourceType == ResourceType &&
                eventRecord.ResourceId == learningMapId.ToString() &&
                eventRecord.Action == "CURRICULUM_MAP_SUBMITTED")
            .OrderByDescending(eventRecord => eventRecord.OccurredAtUtc)
            .Select(eventRecord => eventRecord.ActorUserId)
            .FirstOrDefaultAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(submitterId))
        {
            throw Conflict("MAP_SUBMISSION_AUDIT_MISSING", "The submission audit record is missing; the map cannot be approved.");
        }
        if (string.Equals(submitterId, actorUserId, StringComparison.Ordinal))
        {
            throw Conflict("INDEPENDENT_REVIEW_REQUIRED", "The person who submitted the map cannot review or approve it.");
        }

        if (request.Decision == "APPROVE")
        {
            if (!request.SourceVerified || !request.ContentVerified)
            {
                throw Invalid("MAP_VERIFICATION_REQUIRED", "Approval requires explicit confirmation that the official source and topic/outcome content were checked.");
            }
            await ValidateStoredMapAsync(map, cancellationToken);
            map.Status = "APPROVED_FOR_USE";
            await SetChildStatusesAsync(map.LearningMapId, "APPROVED_FOR_USE", cancellationToken);
        }
        else
        {
            map.Status = "REJECTED";
            await SetChildStatusesAsync(map.LearningMapId, "REJECTED", cancellationToken);
        }

        var reviewAuditReason =
            $"fingerprint={currentMapDetail.ContentFingerprint}; sourceVerified={request.SourceVerified}; " +
            $"contentVerified={request.ContentVerified}; notes={request.Notes.Trim()}";
        AddAuditEvent(actorUserId, "CURRICULUM_MAP_REVIEWED", request.Decision, map, reviewAuditReason);
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw Conflict("MAP_CONCURRENTLY_CHANGED", "Another administrator changed this map while it was being reviewed.");
        }
        return await ToDetailAsync(map, cancellationToken);
    }

    private async Task<CurriculumSubjectRecordEntity> GetApprovedCapsSubjectAsync(
        string subjectId,
        CancellationToken cancellationToken)
    {
        var subject = await _db.CurriculumSubjectRecords
            .SingleOrDefaultAsync(item => item.SubjectId == subjectId, cancellationToken);
        if (subject is null ||
            subject.Country != "South Africa" ||
            subject.Curriculum != "CAPS" ||
            !subject.ApprovedForSelection ||
            subject.VerificationStatus != "APPROVED_FOR_USE" ||
            subject.Grade is < 4 or > 12)
        {
            throw Invalid("UNVERIFIED_CAPS_SUBJECT", "Maps can only be imported for an approved South African CAPS subject in Grades 4 through 12.");
        }
        return subject;
    }

    private async Task ValidateStoredMapAsync(CurriculumLearningMapEntity map, CancellationToken cancellationToken)
    {
        var subject = await GetApprovedCapsSubjectAsync(map.SubjectId, cancellationToken);
        if (subject.Grade != map.Grade ||
            subject.CurriculumVersion != map.CurriculumVersion ||
            subject.PolicyVersion != map.PolicyVersion)
        {
            throw Conflict("MAP_SUBJECT_VERSION_MISMATCH", "The map does not match the current approved subject and policy version.");
        }
        ValidateSource(map.SourceAuthority, map.SourceDocument, map.SourceUrl);

        var topics = await _db.CurriculumTopics
            .Where(topic => topic.LearningMapId == map.LearningMapId)
            .OrderBy(topic => topic.SortOrder)
            .ToListAsync(cancellationToken);
        if (topics.Count == 0)
        {
            throw Invalid("MAP_HAS_NO_TOPICS", "A map needs at least one topic before it can be approved.");
        }
        var outcomes = await _db.CurriculumLearningOutcomes
            .Where(outcome => topics.Select(topic => topic.TopicId).Contains(outcome.TopicId))
            .ToListAsync(cancellationToken);
        ValidateTopics(topics.Select(topic => new CurriculumMapTopicImportRequest
        {
            ParentTopicId = topic.ParentTopicId,
            Title = topic.Title,
            Description = topic.Description,
            SortOrder = topic.SortOrder,
            Outcomes = outcomes.Where(outcome => outcome.TopicId == topic.TopicId)
                .Select(outcome => new CurriculumMapOutcomeImportRequest
                {
                    OutcomeCode = outcome.OutcomeCode,
                    Description = outcome.Description,
                    CognitiveLevel = outcome.CognitiveLevel,
                    SortOrder = outcome.SortOrder
                }).ToList()
        }).ToList());
    }

    private static void ValidateRequest(CurriculumMapImportRequest request)
    {
        if (request is null ||
            string.IsNullOrWhiteSpace(request.SubjectId) ||
            request.SubjectId.Length > 180 ||
            string.IsNullOrWhiteSpace(request.Title) ||
            request.Title.Trim().Length > 180 ||
            string.IsNullOrWhiteSpace(request.SourceDocument) ||
            request.SourceDocument.Trim().Length > 300 ||
            string.IsNullOrWhiteSpace(request.SourceDocumentVersion) ||
            request.SourceDocumentVersion.Trim().Length > 80 ||
            string.IsNullOrWhiteSpace(request.RightsBasis) ||
            request.RightsBasis.Trim().Length > 64 ||
            request.EffectiveFrom is not null &&
            request.EffectiveTo is not null &&
            request.EffectiveTo < request.EffectiveFrom)
        {
            throw Invalid("INVALID_MAP_METADATA", "Provide a subject, title, source document, document version, rights basis and valid effective dates.");
        }
        ValidateTopics(request.Topics);
    }

    private static void ValidateTopics(IReadOnlyCollection<CurriculumMapTopicImportRequest>? topics)
    {
        if (topics is null || topics.Count is < 1 or > 200)
        {
            throw Invalid("INVALID_MAP_TOPICS", "A map must contain between 1 and 200 topics.");
        }

        if (topics.Any(topic =>
                topic is null ||
                string.IsNullOrWhiteSpace(topic.Title) ||
                topic.Title.Trim().Length > 180 ||
                (topic.Description?.Length ?? 0) > 2000 ||
                topic.ParentTopicId is null ||
                topic.ParentTopicId.Length > 100 ||
                topic.SortOrder < 0 ||
                topic.Outcomes is null ||
                topic.Outcomes.Count is < 1 or > 100) ||
            topics.Select(topic => topic.SortOrder).Distinct().Count() != topics.Count)
        {
            throw Invalid("INVALID_MAP_TOPICS", "Each topic needs a unique non-negative order, a title, and 1 to 100 outcomes.");
        }

        if (topics.Sum(topic => topic.Outcomes.Count) > 1000)
        {
            throw Invalid("INVALID_MAP_OUTCOMES", "A map cannot contain more than 1000 learning outcomes.");
        }

        var outcomes = topics.SelectMany(topic => topic.Outcomes).ToList();
        if (outcomes.Any(outcome =>
                outcome is null ||
                string.IsNullOrWhiteSpace(outcome.OutcomeCode) ||
                outcome.OutcomeCode.Trim().Length > 100 ||
                string.IsNullOrWhiteSpace(outcome.Description) ||
                outcome.Description.Trim().Length > 2000 ||
                string.IsNullOrWhiteSpace(outcome.CognitiveLevel) ||
                !CognitiveLevels.Contains(outcome.CognitiveLevel) ||
                outcome.SortOrder < 0) ||
            outcomes.Select(outcome => outcome.OutcomeCode.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() != outcomes.Count ||
            topics.Any(topic => topic.Outcomes.Select(outcome => outcome.SortOrder).Distinct().Count() != topic.Outcomes.Count))
        {
            throw Invalid("INVALID_MAP_OUTCOMES", "Outcomes need unique codes, descriptions, recognised cognitive levels and unique non-negative order within each topic.");
        }
    }

    private static void ValidateSource(CurriculumMapImportRequest request) =>
        ValidateSource(SourceAuthority, request.SourceDocument, request.SourceUrl);

    private void ValidateExtractionMetadata(CurriculumMapExtractionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) ||
            request.Title.Trim().Length > 180 ||
            string.IsNullOrWhiteSpace(request.SourceDocument) ||
            request.SourceDocument.Trim().Length > 300 ||
            string.IsNullOrWhiteSpace(request.SourceDocumentVersion) ||
            request.SourceDocumentVersion.Trim().Length > 80 ||
            string.IsNullOrWhiteSpace(request.RightsBasis) ||
            request.RightsBasis.Trim().Length > 64 ||
            string.IsNullOrWhiteSpace(request.SourceUrl) ||
            request.SourceUrl.Length > 2048 ||
            !Uri.TryCreate(request.SourceUrl, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps ||
            !(uri.Host.Equals("education.gov.za", StringComparison.OrdinalIgnoreCase) ||
              uri.Host.EndsWith(".education.gov.za", StringComparison.OrdinalIgnoreCase)))
        {
            throw Invalid("UNVERIFIED_EXTRACTION_SOURCE", "Extraction requires a title, document version, rights basis and an HTTPS DBE source.");
        }
        if (request.EffectiveFrom is not null &&
            request.EffectiveTo is not null &&
            request.EffectiveTo < request.EffectiveFrom)
        {
            throw Invalid("INVALID_EXTRACTION_DATES", "The effective date range is invalid.");
        }
    }

    private static void ValidateExtractedTopics(IReadOnlyCollection<CurriculumMapTopicImportRequest>? topics)
    {
        ValidateTopics(topics);
        if (topics is null)
        {
            return;
        }
        foreach (var topic in topics)
        {
            foreach (var outcome in topic.Outcomes)
            {
                if (string.IsNullOrWhiteSpace(outcome.EvidenceReference) ||
                    outcome.EvidenceReference.Trim().Length > 500 ||
                    outcome.ExtractionConfidence is < 0 or > 1)
                {
                    throw new CurriculumMapGovernanceException(
                        StatusCodes.Status502BadGateway,
                        "INVALID_CURRICULUM_EXTRACTION",
                        "Every extracted candidate outcome requires evidence and a confidence from 0 to 1.");
                }
            }
        }
    }

    private static JsonElement CreateCurriculumExtractionSchema() =>
        JsonSerializer.SerializeToElement(new
        {
            type = "object",
            properties = new
            {
                title = new { type = "string" },
                topics = new
                {
                    type = "array",
                    items = new
                    {
                        type = "object",
                        properties = new
                        {
                            parentTopicId = new { type = "string" },
                            title = new { type = "string" },
                            description = new { type = "string" },
                            sortOrder = new { type = "integer" },
                            outcomes = new
                            {
                                type = "array",
                                items = new
                                {
                                    type = "object",
                                    properties = new
                                    {
                                        outcomeCode = new { type = "string" },
                                        description = new { type = "string" },
                                        cognitiveLevel = new
                                        {
                                            type = "string",
                                            @enum = CognitiveLevels.OrderBy(item => item, StringComparer.Ordinal).ToArray()
                                        },
                                        sortOrder = new { type = "integer" },
                                        evidenceReference = new { type = "string" },
                                        confidence = new { type = "number" }
                                    },
                                    required = new[]
                                    {
                                        "outcomeCode", "description", "cognitiveLevel", "sortOrder",
                                        "evidenceReference", "confidence"
                                    },
                                    additionalProperties = false
                                }
                            }
                        },
                        required = new[] { "parentTopicId", "title", "description", "sortOrder", "outcomes" },
                        additionalProperties = false
                    }
                }
            },
            required = new[] { "title", "topics" },
            additionalProperties = false
        });

    private static string ComputeSha256(string content) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(content)));

    private static void ValidateSource(string authority, string document, string sourceUrl)
    {
        if (!string.Equals(authority, SourceAuthority, StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(document) ||
            document.Trim().Length > 300 ||
            string.IsNullOrWhiteSpace(sourceUrl) ||
            sourceUrl.Length > 2048 ||
            !Uri.TryCreate(sourceUrl, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps ||
            !(uri.Host.Equals("education.gov.za", StringComparison.OrdinalIgnoreCase) ||
              uri.Host.EndsWith(".education.gov.za", StringComparison.OrdinalIgnoreCase)))
        {
            throw Invalid("UNVERIFIED_MAP_SOURCE", "CAPS map sources must be HTTPS documents hosted by the South African Department of Basic Education.");
        }
    }

    private CurriculumLearningMapEntity CreateMap(
        CurriculumSubjectRecordEntity subject,
        CurriculumMapImportRequest request) =>
        new()
        {
            LearningMapId = Guid.NewGuid(),
            SubjectId = subject.SubjectId,
            Country = subject.Country,
            EducationSystem = subject.EducationSystem,
            Curriculum = subject.Curriculum,
            CurriculumVersion = subject.CurriculumVersion,
            PolicyVersion = subject.PolicyVersion,
            Grade = subject.Grade,
            Title = request.Title.Trim(),
            Status = "DRAFT",
            SourceAuthority = SourceAuthority,
            SourceDocument = request.SourceDocument.Trim(),
            SourceUrl = request.SourceUrl.Trim(),
            SourceDocumentVersion = request.SourceDocumentVersion.Trim(),
            RightsBasis = request.RightsBasis.Trim(),
            EffectiveFrom = request.EffectiveFrom,
            EffectiveTo = request.EffectiveTo,
            CreatedAtUtc = _timeProvider.GetUtcNow().UtcDateTime
        };

    private void AddTopics(
        CurriculumLearningMapEntity map,
        IEnumerable<CurriculumMapTopicImportRequest> topics,
        string status)
    {
        foreach (var topicRequest in topics)
        {
            var topic = new CurriculumTopicEntity
            {
                TopicId = Guid.NewGuid(),
                LearningMapId = map.LearningMapId,
                ParentTopicId = topicRequest.ParentTopicId.Trim(),
                Title = topicRequest.Title.Trim(),
                Description = topicRequest.Description?.Trim(),
                SortOrder = topicRequest.SortOrder,
                Status = status
            };
            foreach (var outcomeRequest in topicRequest.Outcomes)
            {
                _db.CurriculumLearningOutcomes.Add(new CurriculumLearningOutcomeEntity
                {
                    OutcomeId = Guid.NewGuid(),
                    TopicId = topic.TopicId,
                    OutcomeCode = outcomeRequest.OutcomeCode.Trim(),
                    Description = outcomeRequest.Description.Trim(),
                    CognitiveLevel = outcomeRequest.CognitiveLevel.Trim().ToUpperInvariant(),
                    SortOrder = outcomeRequest.SortOrder,
                    Status = status,
                    EvidenceReference = outcomeRequest.EvidenceReference?.Trim() ?? string.Empty,
                    ExtractionConfidence = outcomeRequest.ExtractionConfidence
                });
            }
            _db.CurriculumTopics.Add(topic);
        }
    }

    private async Task SetChildStatusesAsync(
        Guid learningMapId,
        string status,
        CancellationToken cancellationToken)
    {
        var topics = await _db.CurriculumTopics
            .Where(topic => topic.LearningMapId == learningMapId)
            .ToListAsync(cancellationToken);
        var topicIds = topics.Select(topic => topic.TopicId).ToList();
        var outcomes = await _db.CurriculumLearningOutcomes
            .Where(outcome => topicIds.Contains(outcome.TopicId))
            .ToListAsync(cancellationToken);
        foreach (var topic in topics)
        {
            topic.Status = status;
        }
        foreach (var outcome in outcomes)
        {
            outcome.Status = status;
        }
    }

    private void AddAuditEvent(string actorUserId, string action, string result, CurriculumLearningMapEntity map, string reason)
    {
        _db.SecurityAuditEvents.Add(new SecurityAuditEventEntity
        {
            OccurredAtUtc = _timeProvider.GetUtcNow().UtcDateTime,
            ActorUserId = actorUserId,
            Action = action,
            Result = result,
            CorrelationId = Guid.NewGuid().ToString("N"),
            SourceContext = "Curriculum map governance",
            ResourceType = ResourceType,
            ResourceId = map.LearningMapId.ToString(),
            Reason = reason.Length > 1000 ? reason[..1000] : reason
        });
    }

    private async Task<CurriculumMapDetailDto> ToDetailAsync(
        CurriculumLearningMapEntity map,
        CancellationToken cancellationToken)
    {
        var subjectName = await _db.CurriculumSubjectRecords
            .Where(subject => subject.SubjectId == map.SubjectId)
            .Select(subject => subject.SubjectName)
            .SingleOrDefaultAsync(cancellationToken) ?? map.SubjectId;
        var topics = await _db.CurriculumTopics
            .AsNoTracking()
            .Where(topic => topic.LearningMapId == map.LearningMapId)
            .OrderBy(topic => topic.SortOrder)
            .ToListAsync(cancellationToken);
        var topicIds = topics.Select(topic => topic.TopicId).ToList();
        var outcomes = await _db.CurriculumLearningOutcomes
            .AsNoTracking()
            .Where(outcome => topicIds.Contains(outcome.TopicId))
            .OrderBy(outcome => outcome.SortOrder)
            .ToListAsync(cancellationToken);
        var topicDtos = topics.Select(topic => new CurriculumMapTopicDto(
            topic.TopicId,
            topic.ParentTopicId,
            topic.Title,
            topic.Description,
            topic.SortOrder,
            topic.Status,
            outcomes.Where(outcome => outcome.TopicId == topic.TopicId)
                .OrderBy(outcome => outcome.SortOrder)
                .Select(outcome => new CurriculumMapOutcomeDto(
                    outcome.OutcomeId,
                    outcome.OutcomeCode,
                    outcome.Description,
                    outcome.CognitiveLevel,
                    outcome.SortOrder,
                    outcome.Status,
                    outcome.EvidenceReference,
                    outcome.ExtractionConfidence))
                .ToList()))
            .ToList();
        return new CurriculumMapDetailDto(
            map.LearningMapId,
            map.SubjectId,
            subjectName,
            map.Grade,
            map.CurriculumVersion,
            map.PolicyVersion,
            map.Title,
            map.Status,
            map.SourceAuthority,
            map.SourceDocument,
            map.SourceUrl,
            map.SourceDocumentVersion,
            map.RightsBasis,
            map.SourceContentSha256,
            map.ExtractionProvider,
            map.ExtractionModel,
            map.ExtractedAtUtc,
            map.EffectiveFrom,
            map.EffectiveTo,
            map.CreatedAtUtc,
            CreateContentFingerprint(map, topicDtos),
            topicDtos);
    }

    private static string CreateContentFingerprint(
        CurriculumLearningMapEntity map,
        IReadOnlyList<CurriculumMapTopicDto> topics)
    {
        var content = new
        {
            map.SubjectId,
            map.Grade,
            map.CurriculumVersion,
            map.PolicyVersion,
            map.Title,
            map.SourceAuthority,
            map.SourceDocument,
            map.SourceUrl,
            map.EffectiveFrom,
            map.EffectiveTo,
            Topics = topics.Select(topic => new
            {
                topic.ParentTopicId,
                topic.Title,
                topic.Description,
                topic.SortOrder,
                Outcomes = topic.Outcomes.Select(outcome => new
                {
                    outcome.OutcomeCode,
                    outcome.Description,
                    outcome.CognitiveLevel,
                    outcome.SortOrder
                }).ToList()
            }).ToList()
        };
        var serialized = JsonSerializer.Serialize(content);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(serialized)));
    }

    private static void EnsureActor(string actorUserId)
    {
        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            throw new CurriculumMapGovernanceException(401, "AUTHENTICATED_ACTOR_REQUIRED", "An authenticated administrator is required.");
        }
    }

    private static bool IsKnownStatus(string status) =>
        status is "DRAFT" or "CANDIDATE" or "PENDING_VERIFICATION" or "APPROVED_FOR_USE" or "REJECTED";

    private static CurriculumMapGovernanceException Invalid(string code, string message) =>
        new(400, code, message);

    private static CurriculumMapGovernanceException NotFound() =>
        new(404, "CURRICULUM_MAP_NOT_FOUND", "The curriculum map was not found.");

    private static CurriculumMapGovernanceException Conflict(string code, string message) =>
        new(409, code, message);
}
