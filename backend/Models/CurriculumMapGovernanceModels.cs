namespace LampOfWisdom.Backend.Models;

public sealed class CurriculumMapImportRequest
{
    public string SubjectId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string SourceDocument { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string SourceDocumentVersion { get; set; } = string.Empty;
    public string RightsBasis { get; set; } = string.Empty;
    public DateOnly? EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public List<CurriculumMapTopicImportRequest> Topics { get; set; } = [];
}

public sealed class CurriculumMapExtractionRequest
{
    public string SubjectId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string SourceDocument { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string SourceDocumentVersion { get; set; } = string.Empty;
    public string RightsBasis { get; set; } = string.Empty;
    public bool RightsConfirmed { get; set; }
    public DateOnly? EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public string SourceText { get; set; } = string.Empty;
}

public sealed class CurriculumMapTopicImportRequest
{
    public string ParentTopicId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public List<CurriculumMapOutcomeImportRequest> Outcomes { get; set; } = [];
}

public sealed class CurriculumMapOutcomeImportRequest
{
    public string OutcomeCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CognitiveLevel { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string EvidenceReference { get; set; } = string.Empty;
    public decimal? ExtractionConfidence { get; set; }
}

public sealed class CurriculumMapReviewRequest
{
    public string Decision { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string ContentFingerprint { get; set; } = string.Empty;
    public bool SourceVerified { get; set; }
    public bool ContentVerified { get; set; }
}

public sealed record CurriculumMapSummaryDto(
    Guid LearningMapId,
    string SubjectId,
    string SubjectName,
    int Grade,
    string CurriculumVersion,
    string Title,
    string Status,
    string SourceDocument,
    string SourceUrl,
    int TopicCount,
    int OutcomeCount,
    DateTime CreatedAtUtc);

public sealed record CurriculumMapSubjectOptionDto(
    string SubjectId,
    string SubjectName,
    int Grade,
    string CurriculumVersion);

public sealed record CurriculumMapDetailDto(
    Guid LearningMapId,
    string SubjectId,
    string SubjectName,
    int Grade,
    string CurriculumVersion,
    string PolicyVersion,
    string Title,
    string Status,
    string SourceAuthority,
    string SourceDocument,
    string SourceUrl,
    string SourceDocumentVersion,
    string RightsBasis,
    string SourceContentSha256,
    string ExtractionProvider,
    string ExtractionModel,
    DateTime? ExtractedAtUtc,
    DateOnly? EffectiveFrom,
    DateOnly? EffectiveTo,
    DateTime CreatedAtUtc,
    string ContentFingerprint,
    IReadOnlyList<CurriculumMapTopicDto> Topics);

public sealed record CurriculumMapTopicDto(
    Guid TopicId,
    string ParentTopicId,
    string Title,
    string? Description,
    int SortOrder,
    string Status,
    IReadOnlyList<CurriculumMapOutcomeDto> Outcomes);

public sealed record CurriculumMapOutcomeDto(
    Guid OutcomeId,
    string OutcomeCode,
    string Description,
    string CognitiveLevel,
    int SortOrder,
    string Status,
    string EvidenceReference,
    decimal? ExtractionConfidence);

public sealed record CurriculumMapCoverageDto(
    string SubjectId,
    string SubjectName,
    int Grade,
    string CurriculumVersion,
    string CoverageStatus,
    Guid? LearningMapId,
    int TopicCount,
    int OutcomeCount,
    int EvidenceBackedOutcomeCount);

public sealed class GeneratedCurriculumMapPayload
{
    public string Title { get; set; } = string.Empty;
    public List<GeneratedCurriculumMapTopic> Topics { get; set; } = [];
}

public sealed class GeneratedCurriculumMapTopic
{
    public string ParentTopicId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public List<GeneratedCurriculumMapOutcome> Outcomes { get; set; } = [];
}

public sealed class GeneratedCurriculumMapOutcome
{
    public string OutcomeCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CognitiveLevel { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string EvidenceReference { get; set; } = string.Empty;
    public decimal Confidence { get; set; }
}
