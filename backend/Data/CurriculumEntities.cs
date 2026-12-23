namespace LampOfWisdom.Backend.Data;

public sealed class CurriculumSubjectRecordEntity
{
    public string SubjectId { get; set; } = string.Empty;
    public string CanonicalSubjectId { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string EducationSystem { get; set; } = string.Empty;
    public string Curriculum { get; set; } = string.Empty;
    public string CurriculumVersion { get; set; } = string.Empty;
    public string PolicyVersion { get; set; } = string.Empty;
    public int Grade { get; set; }
    public string Phase { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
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
