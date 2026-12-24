using System.Text.Json;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Services;

public sealed record CurriculumSubjectRecordDto(
    string SubjectId,
    string CanonicalSubjectId,
    string Country,
    string EducationSystem,
    string Curriculum,
    string SubjectName,
    string Category,
    string Classification,
    string SelectionGroup,
    string Phase,
    int Grade,
    string? LanguageLevel,
    string? ParentSubjectId,
    string? OfficialSubjectCode,
    bool IsSelectable,
    string SourceAuthority,
    string SourceDocument,
    string SourceUrl,
    string CurriculumVersion,
    string PolicyVersion,
    string VerificationStatus,
    DateOnly? EffectiveFrom,
    DateOnly? EffectiveTo,
    DateTime? LastVerifiedAtUtc,
    bool ApprovedForSelection,
    string VerificationNotes);

public sealed record CurriculumPolicyRuleDto(
    string RuleId,
    string RuleType,
    string RuleDefinitionJson,
    int MinimumGrade,
    int MaximumGrade,
    string Country,
    string EducationSystem,
    string Curriculum,
    string SourceAuthority,
    string SourceDocument,
    string SourceUrl,
    string CurriculumVersion,
    string PolicyVersion,
    string VerificationStatus,
    DateOnly? EffectiveFrom,
    DateOnly? EffectiveTo,
    DateTime? LastVerifiedAtUtc,
    bool ApprovedForUse,
    bool IsActive,
    string VerificationNotes);

public sealed record SubjectEnrollmentValidation(
    bool IsValid,
    string ErrorCode,
    string Message,
    IReadOnlyList<CurriculumSubjectRecordEntity> Subjects);

public interface ICurriculumCatalogueService
{
    Task<IReadOnlyList<CurriculumSubjectRecordDto>> GetSubjectsAsync(
        string country,
        string educationSystem,
        string curriculum,
        int grade,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CurriculumPolicyRuleDto>> GetPolicyRulesAsync(
        string country,
        string educationSystem,
        string curriculum,
        int grade,
        CancellationToken cancellationToken = default);

    Task<SubjectEnrollmentValidation> ValidateOfficialSelectionAsync(
        string country,
        string educationSystem,
        string curriculum,
        int grade,
        int academicYear,
        IReadOnlyCollection<string> subjectIds,
        Guid? institutionId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetLearnerOfficialSubjectsAsync(
        string learnerId,
        int academicYear,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LearnerOfficialSubjectDto>> GetLearnerOfficialSubjectRecordsAsync(
        string learnerId,
        int academicYear,
        CancellationToken cancellationToken = default);
}

public sealed class CurriculumCatalogueService : ICurriculumCatalogueService
{
    private readonly LampDbContext _db;
    private readonly TimeProvider _timeProvider;

    public CurriculumCatalogueService(LampDbContext db, TimeProvider timeProvider)
    {
        _db = db;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<CurriculumSubjectRecordDto>> GetSubjectsAsync(
        string country,
        string educationSystem,
        string curriculum,
        int grade,
        CancellationToken cancellationToken = default)
    {
        if (grade is < 4 or > 12)
        {
            return Array.Empty<CurriculumSubjectRecordDto>();
        }

        return await _db.CurriculumSubjectRecords
            .AsNoTracking()
            .Where(subject =>
                subject.Country == country &&
                subject.EducationSystem == educationSystem &&
                subject.Curriculum == curriculum &&
                subject.Grade == grade)
            .OrderBy(subject => subject.Category)
            .ThenBy(subject => subject.SubjectName)
            .Select(subject => new CurriculumSubjectRecordDto(
                subject.SubjectId,
                subject.CanonicalSubjectId,
                subject.Country,
                subject.EducationSystem,
                subject.Curriculum,
                subject.SubjectName,
                subject.Category,
                subject.Classification,
                subject.SelectionGroup,
                subject.Phase,
                subject.Grade,
                subject.LanguageLevel,
                subject.ParentSubjectId,
                subject.OfficialSubjectCode,
                subject.IsSelectable,
                subject.SourceAuthority,
                subject.SourceDocument,
                subject.SourceUrl,
                subject.CurriculumVersion,
                subject.PolicyVersion,
                subject.VerificationStatus,
                subject.EffectiveFrom,
                subject.EffectiveTo,
                subject.LastVerifiedAtUtc,
                subject.ApprovedForSelection,
                subject.VerificationNotes))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CurriculumPolicyRuleDto>> GetPolicyRulesAsync(
        string country,
        string educationSystem,
        string curriculum,
        int grade,
        CancellationToken cancellationToken = default)
    {
        return await _db.CurriculumPolicyRules
            .AsNoTracking()
            .Where(rule =>
                rule.Country == country &&
                rule.EducationSystem == educationSystem &&
                rule.Curriculum == curriculum &&
                rule.MinimumGrade <= grade &&
                rule.MaximumGrade >= grade)
            .OrderBy(rule => rule.RuleId)
            .Select(rule => new CurriculumPolicyRuleDto(
                rule.RuleId,
                rule.RuleType,
                rule.RuleDefinitionJson,
                rule.MinimumGrade,
                rule.MaximumGrade,
                rule.Country,
                rule.EducationSystem,
                rule.Curriculum,
                rule.SourceAuthority,
                rule.SourceDocument,
                rule.SourceUrl,
                rule.CurriculumVersion,
                rule.PolicyVersion,
                rule.VerificationStatus,
                rule.EffectiveFrom,
                rule.EffectiveTo,
                rule.LastVerifiedAtUtc,
                rule.ApprovedForUse,
                rule.IsActive,
                rule.VerificationNotes))
            .ToListAsync(cancellationToken);
    }

    public async Task<SubjectEnrollmentValidation> ValidateOfficialSelectionAsync(
        string country,
        string educationSystem,
        string curriculum,
        int grade,
        int academicYear,
        IReadOnlyCollection<string> subjectIds,
        Guid? institutionId,
        CancellationToken cancellationToken = default)
    {
        if (grade is < 4 or > 12 || academicYear is < 2000 or > 2100)
        {
            return Invalid("INVALID_ACADEMIC_CONFIGURATION", "Select a supported grade and academic year.");
        }

        if (subjectIds is null || subjectIds.Count == 0 || subjectIds.Count > 20 ||
            subjectIds.Any(string.IsNullOrWhiteSpace) ||
            subjectIds.Distinct(StringComparer.Ordinal).Count() != subjectIds.Count)
        {
            return Invalid("INVALID_SUBJECT_SELECTION", "Select distinct curriculum subject records for official enrolment.");
        }

        var records = await _db.CurriculumSubjectRecords
            .Where(subject =>
                subjectIds.Contains(subject.SubjectId) &&
                subject.Country == country &&
                subject.EducationSystem == educationSystem &&
                subject.Curriculum == curriculum &&
                subject.Grade == grade)
            .ToListAsync(cancellationToken);

        if (records.Count != subjectIds.Count)
        {
            return Invalid("SUBJECT_NOT_IN_CURRICULUM", "One or more selected subjects are not available for this country, curriculum, and grade.");
        }

        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        if (records.Any(subject =>
                !subject.IsSelectable ||
                !subject.ApprovedForSelection ||
                subject.VerificationStatus != "APPROVED_FOR_USE" ||
                !IsEffective(subject.EffectiveFrom, subject.EffectiveTo, today)))
        {
            return Invalid("SUBJECT_NOT_APPROVED", "Provisional or unverified subjects cannot be used for official learner enrolment.");
        }

        if (records.Select(subject => (subject.CurriculumVersion, subject.PolicyVersion)).Distinct().Count() != 1)
        {
            return Invalid("MIXED_CURRICULUM_VERSIONS", "Selected subjects must belong to the same effective curriculum and policy version.");
        }

        if (institutionId is not null)
        {
            var offeredSubjectIds = await _db.InstitutionSubjectOfferings
                .Where(offering =>
                    offering.InstitutionId == institutionId &&
                    offering.AcademicYear == academicYear &&
                    offering.ApprovedForUse &&
                    offering.VerificationStatus == "APPROVED_FOR_USE" &&
                    (offering.EffectiveFrom == null || offering.EffectiveFrom <= today) &&
                    (offering.EffectiveTo == null || offering.EffectiveTo >= today))
                .Select(offering => offering.SubjectId)
                .ToListAsync(cancellationToken);

            if (records.Any(subject => !offeredSubjectIds.Contains(subject.SubjectId, StringComparer.Ordinal)))
            {
                return Invalid("SUBJECT_NOT_OFFERED_BY_INSTITUTION", "A selected subject is not verified as offered by the selected institution for this academic year.");
            }
        }

        var rules = await _db.CurriculumPolicyRules
            .Where(rule =>
                rule.Country == country &&
                rule.EducationSystem == educationSystem &&
                rule.Curriculum == curriculum &&
                rule.CurriculumVersion == records[0].CurriculumVersion &&
                rule.PolicyVersion == records[0].PolicyVersion &&
                rule.MinimumGrade <= grade &&
                rule.MaximumGrade >= grade &&
                rule.IsActive &&
                rule.ApprovedForUse &&
                rule.VerificationStatus == "APPROVED_FOR_USE")
            .ToListAsync(cancellationToken);

        rules = rules.Where(rule => IsEffective(rule.EffectiveFrom, rule.EffectiveTo, today)).ToList();
        if (rules.Count == 0)
        {
            return Invalid("CURRICULUM_POLICY_NOT_VERIFIED", "Official subject selection is unavailable because the applicable curriculum rules have not been verified and approved.");
        }

        foreach (var rule in rules)
        {
            if (rule.RuleType is not ("SELECTION_GROUP_COUNTS" or "ALLOWED_SUBJECT_COMBINATIONS" or "SUBJECT_DEPENDENCIES"))
            {
                return Invalid("UNSUPPORTED_CURRICULUM_POLICY", "An approved curriculum policy rule cannot be safely evaluated by this version of the platform.");
            }

            var ruleIsValid = rule.RuleType switch
            {
                "SELECTION_GROUP_COUNTS" => ValidateSelectionGroupCounts(rule.RuleDefinitionJson, records),
                "ALLOWED_SUBJECT_COMBINATIONS" => ValidateAllowedCombinations(rule.RuleDefinitionJson, records),
                "SUBJECT_DEPENDENCIES" => ValidateSubjectDependencies(rule.RuleDefinitionJson, records),
                _ => false
            };
            if (!ruleIsValid)
            {
                return Invalid("SUBJECT_COMBINATION_NOT_ALLOWED", "The selected subjects do not satisfy the approved curriculum subject-selection rules.");
            }
        }

        return new SubjectEnrollmentValidation(true, string.Empty, string.Empty, records);
    }

    public async Task<IReadOnlyList<string>> GetLearnerOfficialSubjectsAsync(
        string learnerId,
        int academicYear,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        return await (
                from enrollment in _db.LearnerSubjectEnrollments.AsNoTracking()
                join subject in _db.CurriculumSubjectRecords.AsNoTracking()
                    on enrollment.SubjectId equals subject.SubjectId
                where enrollment.LearnerId == learnerId &&
                      enrollment.AcademicYear == academicYear &&
                      enrollment.Status == "ACTIVE" &&
                      subject.ApprovedForSelection &&
                      subject.VerificationStatus == "APPROVED_FOR_USE" &&
                      (subject.EffectiveFrom == null || subject.EffectiveFrom <= today) &&
                      (subject.EffectiveTo == null || subject.EffectiveTo >= today)
                orderby subject.SubjectName
                select subject.SubjectName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LearnerOfficialSubjectDto>> GetLearnerOfficialSubjectRecordsAsync(
        string learnerId,
        int academicYear,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        return await (
                from enrollment in _db.LearnerSubjectEnrollments.AsNoTracking()
                join subject in _db.CurriculumSubjectRecords.AsNoTracking()
                    on enrollment.SubjectId equals subject.SubjectId
                where enrollment.LearnerId == learnerId &&
                      enrollment.AcademicYear == academicYear &&
                      enrollment.Status == "ACTIVE" &&
                      enrollment.EffectiveFrom <= today &&
                      (enrollment.EffectiveTo == null || enrollment.EffectiveTo >= today) &&
                      subject.ApprovedForSelection &&
                      subject.VerificationStatus == "APPROVED_FOR_USE" &&
                      (subject.EffectiveFrom == null || subject.EffectiveFrom <= today) &&
                      (subject.EffectiveTo == null || subject.EffectiveTo >= today)
                select new
                {
                    subject.SubjectId,
                    subject.CanonicalSubjectId,
                    subject.SubjectName,
                    subject.Country,
                    subject.EducationSystem,
                    subject.Curriculum,
                    subject.CurriculumVersion,
                    subject.PolicyVersion,
                    subject.Phase,
                    subject.Grade,
                    subject.LanguageLevel,
                    enrollment.AcademicYear
                })
            .Distinct()
            .Select(subject => new LearnerOfficialSubjectDto(
                subject.SubjectId,
                subject.CanonicalSubjectId,
                subject.SubjectName,
                subject.Country,
                subject.EducationSystem,
                subject.Curriculum,
                subject.CurriculumVersion,
                subject.PolicyVersion,
                subject.Phase,
                subject.Grade,
                subject.LanguageLevel,
                subject.AcademicYear))
            .ToListAsync(cancellationToken);
    }

    private static bool ValidateSelectionGroupCounts(
        string definitionJson,
        IReadOnlyCollection<CurriculumSubjectRecordEntity> subjects)
    {
        var requirements = JsonSerializer.Deserialize<List<SelectionGroupRequirement>>(definitionJson);
        if (requirements is null || requirements.Count == 0)
        {
            return false;
        }

        if (requirements.Select(requirement => requirement.SelectionGroup)
                .Distinct(StringComparer.Ordinal)
                .Count() != requirements.Count ||
            subjects.Any(subject => !requirements.Any(requirement => requirement.SelectionGroup == subject.SelectionGroup)))
        {
            return false;
        }

        return requirements.All(requirement =>
        {
            if (string.IsNullOrWhiteSpace(requirement.SelectionGroup) ||
                requirement.Minimum < 0 ||
                requirement.Maximum < requirement.Minimum)
            {
                return false;
            }

            var count = subjects.Count(subject => subject.SelectionGroup == requirement.SelectionGroup);
            return count >= requirement.Minimum && count <= requirement.Maximum;
        });
    }

    private static bool ValidateAllowedCombinations(
        string definitionJson,
        IReadOnlyCollection<CurriculumSubjectRecordEntity> subjects)
    {
        var combinations = JsonSerializer.Deserialize<List<AllowedSubjectCombination>>(definitionJson);
        if (combinations is null || combinations.Count == 0)
        {
            return false;
        }

        var selectedIds = subjects.Select(subject => subject.SubjectId).ToHashSet(StringComparer.Ordinal);
        return combinations.Any(combination =>
            combination.SubjectIds.Count == selectedIds.Count &&
            combination.SubjectIds.ToHashSet(StringComparer.Ordinal).SetEquals(selectedIds));
    }

    private static bool ValidateSubjectDependencies(
        string definitionJson,
        IReadOnlyCollection<CurriculumSubjectRecordEntity> subjects)
    {
        var dependencies = JsonSerializer.Deserialize<List<SubjectDependency>>(definitionJson);
        if (dependencies is null || dependencies.Count == 0)
        {
            return false;
        }

        var selectedIds = subjects.Select(subject => subject.SubjectId).ToHashSet(StringComparer.Ordinal);
        return dependencies.All(dependency =>
            !selectedIds.Contains(dependency.SubjectId) ||
            (dependency.RequiredSubjectIds.All(selectedIds.Contains) &&
             (dependency.AnyRequiredSubjectIds.Count == 0 ||
              dependency.AnyRequiredSubjectIds.Any(selectedIds.Contains))));
    }

    private static bool IsEffective(DateOnly? effectiveFrom, DateOnly? effectiveTo, DateOnly today) =>
        (effectiveFrom is null || effectiveFrom <= today) &&
        (effectiveTo is null || effectiveTo >= today);

    private static SubjectEnrollmentValidation Invalid(string errorCode, string message) =>
        new(false, errorCode, message, Array.Empty<CurriculumSubjectRecordEntity>());

    private sealed record SelectionGroupRequirement(string SelectionGroup, int Minimum, int Maximum);
    private sealed record AllowedSubjectCombination(List<string> SubjectIds);
    private sealed record SubjectDependency(
        string SubjectId,
        List<string> RequiredSubjectIds,
        List<string> AnyRequiredSubjectIds);
}
