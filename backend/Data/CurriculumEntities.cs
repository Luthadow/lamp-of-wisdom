namespace LampOfWisdom.Backend.Data;

public sealed class CurriculumSubjectRecordEntity
{
    public string SubjectId { get; set; } = string.Empty;
    public string CanonicalSubjectId { get; set; } = string.Empty;
    public string? FrameworkId { get; set; }
    public string Country { get; set; } = string.Empty;
    public string EducationSystem { get; set; } = string.Empty;
    public string Curriculum { get; set; } = string.Empty;
    public string CurriculumVersion { get; set; } = string.Empty;
    public string PolicyVersion { get; set; } = string.Empty;
    public int Grade { get; set; }
    public string? StageId { get; set; }
    public string Phase { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string? TeachingLanguage { get; set; }
    public string? AssessmentPathway { get; set; }
    public string PrerequisitesJson { get; set; } = "[]";
    public string Category { get; set; } = string.Empty;
    public string Classification { get; set; } = string.Empty;
    public string SelectionGroup { get; set; } = string.Empty;
    public string? LanguageLevel { get; set; }
    public string? ParentSubjectId { get; set; }
    public string? OfficialSubjectCode { get; set; }
    public bool IsSelectable { get; set; }
    public string SourceAuthority { get; set; } = string.Empty;
    public string SourceDocument { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string VerificationStatus { get; set; } = string.Empty;
    public DateOnly? EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public DateTime? LastVerifiedAtUtc { get; set; }
    public bool ApprovedForSelection { get; set; }
    public string VerificationNotes { get; set; } = string.Empty;
}

public sealed class CurriculumPolicyRuleEntity
{
    public string RuleId { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string EducationSystem { get; set; } = string.Empty;
    public string Curriculum { get; set; } = string.Empty;
    public string CurriculumVersion { get; set; } = string.Empty;
    public string PolicyVersion { get; set; } = string.Empty;
    public int MinimumGrade { get; set; }
    public int MaximumGrade { get; set; }
    public string RuleType { get; set; } = string.Empty;
    public string RuleDefinitionJson { get; set; } = "{}";
    public string SourceAuthority { get; set; } = string.Empty;
    public string SourceDocument { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string VerificationStatus { get; set; } = string.Empty;
    public DateOnly? EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public DateTime? LastVerifiedAtUtc { get; set; }
    public bool ApprovedForUse { get; set; }
    public bool IsActive { get; set; }
    public string VerificationNotes { get; set; } = string.Empty;
}

public sealed class CurriculumLearningNodeEntity
{
    public string NodeId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public string? ParentNodeId { get; set; }
    public string NodeType { get; set; } = string.Empty;
    public string? OfficialCode { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SourceAuthority { get; set; } = string.Empty;
    public string SourceDocument { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string CurriculumVersion { get; set; } = string.Empty;
    public string PolicyVersion { get; set; } = string.Empty;
    public string VerificationStatus { get; set; } = string.Empty;
    public DateOnly? EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public DateTime? LastVerifiedAtUtc { get; set; }
    public bool ApprovedForUse { get; set; }
    public string VerificationNotes { get; set; } = string.Empty;
}

public sealed class CurriculumAssessmentRequirementEntity
{
    public Guid RequirementId { get; set; } = Guid.NewGuid();
    public string SubjectId { get; set; } = string.Empty;
    public string? NodeId { get; set; }
    public string AssessmentType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal? WeightPercentage { get; set; }
    public string SourceAuthority { get; set; } = string.Empty;
    public string SourceDocument { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string CurriculumVersion { get; set; } = string.Empty;
    public string PolicyVersion { get; set; } = string.Empty;
    public string VerificationStatus { get; set; } = string.Empty;
    public DateOnly? EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public DateTime? LastVerifiedAtUtc { get; set; }
    public bool ApprovedForUse { get; set; }
    public string VerificationNotes { get; set; } = string.Empty;
}

public sealed class InstitutionSubjectOfferingEntity
{
    public Guid OfferingId { get; set; } = Guid.NewGuid();
    public Guid InstitutionId { get; set; }
    public string SubjectId { get; set; } = string.Empty;
    public int AcademicYear { get; set; }
    public string SourceAuthority { get; set; } = string.Empty;
    public string SourceDocument { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string VerificationStatus { get; set; } = string.Empty;
    public DateOnly? EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public DateTime? LastVerifiedAtUtc { get; set; }
    public bool ApprovedForUse { get; set; }
    public string VerificationNotes { get; set; } = string.Empty;
}

public sealed class LearnerSubjectEnrollmentEntity
{
    public Guid EnrollmentId { get; set; } = Guid.NewGuid();
    public string LearnerId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public Guid? InstitutionId { get; set; }
    public int AcademicYear { get; set; }
    public string Status { get; set; } = "ACTIVE";
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class LearnerAdditionalSubjectInterestEntity
{
    public Guid InterestId { get; set; } = Guid.NewGuid();
    public string LearnerId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class CurriculumJurisdictionEntity
{
    public string CountryCode { get; set; } = string.Empty;
    public string Iso3Code { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string VerificationStatus { get; set; } = "COUNTRY_IDENTITY_VERIFIED";
    public string SourceAuthority { get; set; } = "International Organization for Standardization";
    public string SourceDocument { get; set; } = "ISO 3166 country codes";
    public string SourceUrl { get; set; } = "https://www.iso.org/iso-3166-country-codes.html";
}

public sealed class CurriculumFrameworkEntity
{
    public string FrameworkId { get; set; } = string.Empty;
    public string? CountryCode { get; set; }
    public string FrameworkCode { get; set; } = string.Empty;
    public string FrameworkName { get; set; } = string.Empty;
    public string FrameworkKind { get; set; } = string.Empty;
    public string EducationSystem { get; set; } = string.Empty;
    public bool IsInternational { get; set; }
    public string? AuthorityName { get; set; }
    public string? AuthorityUrl { get; set; }
    public string? SourceDocument { get; set; }
    public string? SourceUrl { get; set; }
    public string CurriculumVersion { get; set; } = "UNVERIFIED";
    public DateOnly? EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public string VerificationStatus { get; set; } = "PENDING_VERIFICATION";
    public bool ApprovedForEnrollment { get; set; }
    public string VerificationNotes { get; set; } = string.Empty;
}

public sealed class CurriculumStageEntity
{
    public string StageId { get; set; } = string.Empty;
    public string FrameworkId { get; set; } = string.Empty;
    public string StageCode { get; set; } = string.Empty;
    public string StageName { get; set; } = string.Empty;
    public string LocalGradeLabel { get; set; } = string.Empty;
    public int? NormalizedGrade { get; set; }
    public int SortOrder { get; set; }
    public string? SourceDocument { get; set; }
    public string? SourceUrl { get; set; }
    public string VerificationStatus { get; set; } = "PENDING_VERIFICATION";
    public bool ApprovedForEnrollment { get; set; }
    public DateOnly? EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
}

public sealed class CurriculumCanonicalSubjectEntity
{
    public string CanonicalSubjectId { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string VerificationStatus { get; set; } = "PENDING_VERIFICATION";
    public bool ApprovedForCrossFrameworkEquivalence { get; set; }
}

public sealed class InstitutionCurriculumFrameworkEntity
{
    public Guid MappingId { get; set; } = Guid.NewGuid();
    public Guid InstitutionId { get; set; }
    public string FrameworkId { get; set; } = string.Empty;
    public string VerificationStatus { get; set; } = "PENDING_VERIFICATION";
    public string SourceAuthority { get; set; } = string.Empty;
    public string SourceDocument { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public bool ApprovedForUse { get; set; }
    public DateOnly? EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
}

public sealed class CurriculumApprovalHistoryEntity
{
    public Guid ApprovalId { get; set; } = Guid.NewGuid();
    public string RecordType { get; set; } = string.Empty;
    public string RecordId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string ApprovingAuthority { get; set; } = string.Empty;
    public string ApproverUserId { get; set; } = string.Empty;
    public string SourceDocument { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public DateTime RecordedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class LearnerCurriculumPathwayEntity
{
    public Guid PathwayId { get; set; } = Guid.NewGuid();
    public string LearnerId { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public Guid? InstitutionId { get; set; }
    public string FrameworkId { get; set; } = string.Empty;
    public string? StageId { get; set; }
    public string LocalGradeLabel { get; set; } = string.Empty;
    public int AcademicYear { get; set; }
    public string CurriculumVersion { get; set; } = "UNVERIFIED";
    public string Status { get; set; } = "PENDING_VERIFICATION";
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public Guid? PreviousPathwayId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class LearnerSubjectSelectionEntity
{
    public Guid SelectionId { get; set; } = Guid.NewGuid();
    public string LearnerId { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public Guid? InstitutionId { get; set; }
    public string? InstitutionName { get; set; }
    public string FrameworkId { get; set; } = string.Empty;
    public string? StageId { get; set; }
    public string AcademicPathway { get; set; } = "GENERAL";
    public int AcademicYear { get; set; }
    public string SubjectIdsJson { get; set; } = "[]";
    public string? HomeLanguageSubjectId { get; set; }
    public string? FirstAdditionalLanguageSubjectId { get; set; }
    public string PreferredCommunicationLanguage { get; set; } = "English";
    public string Status { get; set; } = "LEARNER_SELECTED";
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public Guid? PreviousSelectionId { get; set; }
    public string? ConfirmedByUserId { get; set; }
    public DateTime? ConfirmedAtUtc { get; set; }
    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class LearnerAcademicProfileEntity
{
    public Guid ProfileId { get; set; } = Guid.NewGuid();
    public string LearnerId { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public Guid? InstitutionId { get; set; }
    public string? InstitutionName { get; set; }
    public string InstitutionVerificationStatus { get; set; } = "NOT_VERIFIED";
    public string FrameworkId { get; set; } = string.Empty;
    public string? StageId { get; set; }
    public string AcademicPathway { get; set; } = "GENERAL";
    public int AcademicYear { get; set; }
    public string HomeLanguageSubjectId { get; set; } = string.Empty;
    public string FirstAdditionalLanguageSubjectId { get; set; } = string.Empty;
    public string PreferredCommunicationLanguage { get; set; } = "English";
    public string Status { get; set; } = "LEARNER_SELECTED";
    public Guid? ActiveSelectionId { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class CurriculumLearningMapEntity
{
    public Guid LearningMapId { get; set; } = Guid.NewGuid();
    public string SubjectId { get; set; } = string.Empty;
    public string Country { get; set; } = "South Africa";
    public string EducationSystem { get; set; } = string.Empty;
    public string Curriculum { get; set; } = string.Empty;
    public string CurriculumVersion { get; set; } = string.Empty;
    public string PolicyVersion { get; set; } = string.Empty;
    public int Grade { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDING_VERIFICATION";
    public string SourceAuthority { get; set; } = string.Empty;
    public string SourceDocument { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string SourceDocumentVersion { get; set; } = string.Empty;
    public string RightsBasis { get; set; } = string.Empty;
    public string SourceContentSha256 { get; set; } = string.Empty;
    public string ExtractionProvider { get; set; } = string.Empty;
    public string ExtractionModel { get; set; } = string.Empty;
    public DateTime? ExtractedAtUtc { get; set; }
    public DateOnly? EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class CurriculumTopicEntity
{
    public Guid TopicId { get; set; } = Guid.NewGuid();
    public Guid LearningMapId { get; set; }
    public string ParentTopicId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public string Status { get; set; } = "PENDING_VERIFICATION";
}

public sealed class CurriculumLearningOutcomeEntity
{
    public Guid OutcomeId { get; set; } = Guid.NewGuid();
    public Guid TopicId { get; set; }
    public string OutcomeCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CognitiveLevel { get; set; } = "UNDERSTANDING";
    public int SortOrder { get; set; }
    public string Status { get; set; } = "PENDING_VERIFICATION";
    public string EvidenceReference { get; set; } = string.Empty;
    public decimal? ExtractionConfidence { get; set; }
}

public sealed class LearnerResearchNotebookEntity
{
    public Guid NotebookEntryId { get; set; } = Guid.NewGuid();
    public string LearnerId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public Guid? TopicId { get; set; }
    public int AcademicYear { get; set; }
    public string Title { get; set; } = string.Empty;
    public string UnderstandingNotes { get; set; } = string.Empty;
    public string InterestsNotes { get; set; } = string.Empty;
    public string ChallengesNotes { get; set; } = string.Empty;
    public string QuestionsNotes { get; set; } = string.Empty;
    public string SourcesJson { get; set; } = "[]";
    public string AiAssistanceJson { get; set; } = "[]";
    public string Status { get; set; } = "DRAFT";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class AcademicIndependenceEvidenceEntity
{
    public Guid EvidenceId { get; set; } = Guid.NewGuid();
    public string LearnerId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public Guid? TopicId { get; set; }
    public int AcademicYear { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string ActivityType { get; set; } = string.Empty;
    public string AssistanceLevel { get; set; } = "INDEPENDENT";
    public bool IndependentlyExplained { get; set; }
    public bool IndependentlySolved { get; set; }
    public string EvidenceStatus { get; set; } = "RECORDED";
    public string EvidenceJson { get; set; } = "{}";
    public DateTime RecordedAtUtc { get; set; } = DateTime.UtcNow;
}
