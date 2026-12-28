using System.Text.Json;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Services;

public sealed record CurriculumSubjectRecordDto(
    string SubjectId,
    string CanonicalSubjectId,
    string? FrameworkId,
    string? StageId,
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
    string? TeachingLanguage,
    string? AssessmentPathway,
    string PrerequisitesJson,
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

public sealed record CurriculumJurisdictionDto(
    string CountryCode,
    string Iso3Code,
    string CountryName,
    string Region,
    bool HasVerifiedFramework);

public sealed record CurriculumFrameworkDto(
    string FrameworkId,
    string? CountryCode,
    string FrameworkCode,
    string FrameworkName,
    string FrameworkKind,
    bool IsInternational,
    string? AuthorityName,
    string? AuthorityUrl,
    string? SourceDocument,
    string? SourceUrl,
    string CurriculumVersion,
    string VerificationStatus,
    bool ApprovedForEnrollment,
    string VerificationNotes);

public sealed record CurriculumStageDto(
    string StageId,
    string FrameworkId,
    string StageCode,
    string StageName,
    string LocalGradeLabel,
    int? NormalizedGrade,
    int SortOrder,
    string? SourceDocument,
    string? SourceUrl,
    string VerificationStatus,
    bool ApprovedForEnrollment);

public sealed record CurriculumFrameworkCatalogueDto(
    CurriculumFrameworkDto Framework,
    CurriculumStageDto Stage,
    bool OfficialEnrollmentAvailable,
    IReadOnlyList<CurriculumSubjectRecordDto> Subjects);

public sealed record CurriculumPathwayResolution(
    bool IsValid,
    string ErrorCode,
    string Message,
    CurriculumJurisdictionEntity? Jurisdiction,
    CurriculumFrameworkEntity? Framework,
    CurriculumStageEntity? Stage,
    bool OfficialEnrollmentAvailable);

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
    Task<IReadOnlyList<CurriculumJurisdictionDto>> GetJurisdictionsAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CurriculumFrameworkDto>> GetFrameworksAsync(
        string countryCode,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CurriculumStageDto>> GetStagesAsync(
        string frameworkId,
        CancellationToken cancellationToken = default);

    Task<CurriculumFrameworkCatalogueDto?> GetFrameworkCatalogueAsync(
        string frameworkId,
        string stageId,
        CancellationToken cancellationToken = default);

    Task<CurriculumPathwayResolution> ValidatePathwayAsync(
        string countryCode,
        string frameworkId,
        string? stageId,
        string localGradeLabel,
        int academicYear,
        Guid? institutionId,
        CancellationToken cancellationToken = default);

    Task<SubjectEnrollmentValidation> ValidateFrameworkSelectionAsync(
        CurriculumPathwayResolution pathway,
        int academicYear,
        IReadOnlyCollection<string> subjectIds,
        Guid? institutionId,
        CancellationToken cancellationToken = default);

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

    public async Task<IReadOnlyList<CurriculumJurisdictionDto>> GetJurisdictionsAsync(
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        var verifiedFrameworkCountryCodes = await _db.Set<CurriculumFrameworkEntity>()
            .AsNoTracking()
            .Where(framework =>
                framework.ApprovedForEnrollment &&
                framework.VerificationStatus == "APPROVED_FOR_USE" &&
                (framework.EffectiveFrom == null || framework.EffectiveFrom <= today) &&
                (framework.EffectiveTo == null || framework.EffectiveTo >= today) &&
                framework.CountryCode != null)
            .Select(framework => framework.CountryCode!)
            .Distinct()
            .ToListAsync(cancellationToken);

        var jurisdictions = await _db.Set<CurriculumJurisdictionEntity>()
            .AsNoTracking()
            .OrderBy(jurisdiction => jurisdiction.CountryName)
            .ToListAsync(cancellationToken);
        return jurisdictions.Select(jurisdiction => new CurriculumJurisdictionDto(
            jurisdiction.CountryCode,
            jurisdiction.Iso3Code,
            jurisdiction.CountryName,
            jurisdiction.Region,
            verifiedFrameworkCountryCodes.Contains(jurisdiction.CountryCode)))
            .ToArray();
    }

    public async Task<IReadOnlyList<CurriculumFrameworkDto>> GetFrameworksAsync(
        string countryCode,
        CancellationToken cancellationToken = default)
    {
        var normalizedCountryCode = countryCode.Trim().ToUpperInvariant();
        if (normalizedCountryCode.Length != 2)
        {
            return Array.Empty<CurriculumFrameworkDto>();
        }

        var frameworks = await _db.Set<CurriculumFrameworkEntity>()
            .AsNoTracking()
            .Where(framework =>
                framework.CountryCode == normalizedCountryCode ||
                (framework.IsInternational && framework.CountryCode == null))
            .OrderBy(framework => framework.CountryCode == normalizedCountryCode ? 0 : 1)
            .ThenBy(framework => framework.FrameworkName)
            .ToListAsync(cancellationToken);
        return frameworks.Select(ToFrameworkDto).ToArray();
    }

    public async Task<IReadOnlyList<CurriculumStageDto>> GetStagesAsync(
        string frameworkId,
        CancellationToken cancellationToken = default)
    {
        var stages = await _db.Set<CurriculumStageEntity>()
            .AsNoTracking()
            .Where(stage => stage.FrameworkId == frameworkId)
            .OrderBy(stage => stage.SortOrder)
            .ThenBy(stage => stage.LocalGradeLabel)
            .ToListAsync(cancellationToken);
        return stages.Select(ToStageDto).ToArray();
    }

    public async Task<CurriculumFrameworkCatalogueDto?> GetFrameworkCatalogueAsync(
        string frameworkId,
        string stageId,
        CancellationToken cancellationToken = default)
    {
        var framework = await _db.Set<CurriculumFrameworkEntity>()
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.FrameworkId == frameworkId, cancellationToken);
        var stage = await _db.Set<CurriculumStageEntity>()
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.StageId == stageId && item.FrameworkId == frameworkId, cancellationToken);
        if (framework is null || stage is null)
        {
            return null;
        }

        var subjectRecords = await _db.CurriculumSubjectRecords
            .AsNoTracking()
            .Where(subject => subject.FrameworkId == frameworkId && subject.StageId == stageId)
            .OrderBy(subject => subject.Category)
            .ThenBy(subject => subject.SubjectName)
            .ToListAsync(cancellationToken);
        var subjects = subjectRecords.Select(ToSubjectDto).ToArray();

        return new CurriculumFrameworkCatalogueDto(
            ToFrameworkDto(framework),
            ToStageDto(stage),
            IsApproved(framework, today: DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime)) &&
            IsApproved(stage, today: DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime)) &&
            subjects.Any(subject =>
                subject.IsSelectable && subject.ApprovedForSelection &&
                subject.VerificationStatus == "APPROVED_FOR_USE"),
            subjects);
    }

    public async Task<CurriculumPathwayResolution> ValidatePathwayAsync(
        string countryCode,
        string frameworkId,
        string? stageId,
        string localGradeLabel,
        int academicYear,
        Guid? institutionId,
        CancellationToken cancellationToken = default)
    {
        if (academicYear is < 2000 or > 2100 ||
            string.IsNullOrWhiteSpace(localGradeLabel) ||
            localGradeLabel.Trim().Length > 100)
        {
            return InvalidPathway("INVALID_ACADEMIC_CONFIGURATION",
                "Provide a local grade or stage label and a supported academic year.");
        }

        var normalizedCountryCode = countryCode.Trim().ToUpperInvariant();
        var jurisdiction = await _db.Set<CurriculumJurisdictionEntity>()
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.CountryCode == normalizedCountryCode, cancellationToken);
        if (jurisdiction is null)
        {
            return InvalidPathway("COUNTRY_NOT_ONBOARDED",
                "This school-attendance country is not yet in the jurisdiction directory.");
        }

        var framework = await _db.Set<CurriculumFrameworkEntity>()
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.FrameworkId == frameworkId, cancellationToken);
        if (framework is null)
        {
            return InvalidPathway("FRAMEWORK_NOT_ONBOARDED",
                "This curriculum framework is not in the verified framework directory. It cannot be replaced by another framework.");
        }

        if (framework.CountryCode != normalizedCountryCode &&
            !(framework.CountryCode is null && framework.IsInternational))
        {
            return InvalidPathway("FRAMEWORK_NOT_AVAILABLE_IN_COUNTRY",
                "The selected framework does not apply to the learner's school-attendance country.");
        }

        CurriculumStageEntity? stage = null;
        if (!string.IsNullOrWhiteSpace(stageId))
        {
            stage = await _db.Set<CurriculumStageEntity>()
                .AsNoTracking()
                .SingleOrDefaultAsync(item =>
                    item.StageId == stageId && item.FrameworkId == frameworkId, cancellationToken);
            if (stage is null)
            {
                return InvalidPathway("STAGE_NOT_IN_FRAMEWORK",
                    "The selected local grade or stage is not registered for this framework.");
            }
        }

        if (institutionId is not null &&
            !await _db.Institutions.AnyAsync(item => item.InstitutionId == institutionId, cancellationToken))
        {
            return InvalidPathway("INSTITUTION_NOT_FOUND",
                "The selected institution could not be verified.");
        }

        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        var officialEnrollmentAvailable =
            IsApproved(framework, today) &&
            stage is not null &&
            IsApproved(stage, today);
        if (officialEnrollmentAvailable && institutionId is not null)
        {
            officialEnrollmentAvailable = await _db.Set<InstitutionCurriculumFrameworkEntity>()
                .AnyAsync(mapping =>
                    mapping.InstitutionId == institutionId &&
                    mapping.FrameworkId == frameworkId &&
                    mapping.ApprovedForUse &&
                    mapping.VerificationStatus == "APPROVED_FOR_USE" &&
                    (mapping.EffectiveFrom == null || mapping.EffectiveFrom <= today) &&
                    (mapping.EffectiveTo == null || mapping.EffectiveTo >= today),
                    cancellationToken);
        }

        return new CurriculumPathwayResolution(
            true,
            string.Empty,
            string.Empty,
            jurisdiction,
            framework,
            stage,
            officialEnrollmentAvailable);
    }

    public async Task<SubjectEnrollmentValidation> ValidateFrameworkSelectionAsync(
        CurriculumPathwayResolution pathway,
        int academicYear,
        IReadOnlyCollection<string> subjectIds,
        Guid? institutionId,
        CancellationToken cancellationToken = default)
    {
        if (!pathway.IsValid ||
            pathway.Jurisdiction is null ||
            pathway.Framework is null ||
            pathway.Stage is null ||
            !pathway.OfficialEnrollmentAvailable ||
            pathway.Stage.NormalizedGrade is null)
        {
            return Invalid("CURRICULUM_NOT_VERIFIED",
                "Official subject enrolment is unavailable until this framework and local stage are verified and approved.");
        }

        var selection = await ValidateOfficialSelectionAsync(
            pathway.Jurisdiction.CountryName,
            pathway.Framework.EducationSystem,
            pathway.Framework.FrameworkCode,
            pathway.Stage.NormalizedGrade.Value,
            academicYear,
            subjectIds,
            institutionId,
            cancellationToken);
        if (!selection.IsValid)
        {
            return selection;
        }

        if (selection.Subjects.Any(subject =>
                subject.FrameworkId != pathway.Framework.FrameworkId ||
                subject.StageId != pathway.Stage.StageId))
        {
            return Invalid("SUBJECT_NOT_IN_FRAMEWORK_STAGE",
                "One or more selected subjects do not belong to the approved framework stage.");
        }

        return selection;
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

        var records = await _db.CurriculumSubjectRecords
            .AsNoTracking()
            .Where(subject =>
                subject.Country == country &&
                subject.EducationSystem == educationSystem &&
                subject.Curriculum == curriculum &&
                subject.Grade == grade)
            .OrderBy(subject => subject.Category)
            .ThenBy(subject => subject.SubjectName)
            .ToListAsync(cancellationToken);
        return records.Select(ToSubjectDto).ToArray();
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
        if (grade is < 1 or > 20 || academicYear is < 2000 or > 2100)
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

        if (curriculum.Equals("CAPS", StringComparison.OrdinalIgnoreCase) &&
            grade is >= 10 and <= 12)
        {
            var selectedCanonicalIds = records
                .Select(subject => subject.CanonicalSubjectId)
                .ToHashSet(StringComparer.Ordinal);

            var hasMathematicalLiteracy = selectedCanonicalIds.Contains("caps.za.ncs.mathematical_literacy");
            var hasTechnicalMathematics = selectedCanonicalIds.Contains("caps.za.ncs.technical_mathematics");
            var hasMathematics = selectedCanonicalIds.Contains("caps.za.ncs.mathematics");

            if (selectedCanonicalIds.Count(canonicalId =>
                    canonicalId is "caps.za.ncs.mathematics" or
                    "caps.za.ncs.mathematical_literacy" or
                    "caps.za.ncs.technical_mathematics") != 1)
            {
                return Invalid("MATHEMATICS_PATHWAY_NOT_ALLOWED",
                    "Choose exactly one of Mathematics, Mathematical Literacy or Technical Mathematics for the CAPS FET programme.");
            }

            if (hasMathematicalLiteracy && hasTechnicalMathematics)
            {
                return Invalid("MATHEMATICS_PATHWAY_NOT_ALLOWED",
                    "Mathematical Literacy and Technical Mathematics cannot be combined.");
            }

            var technicalOnlySubjects = new[]
            {
                "caps.za.ncs.technical_science",
                "caps.za.ncs.civil_technology",
                "caps.za.ncs.electrical_technology",
                "caps.za.ncs.mechanical_technology",
                "caps.za.ncs.civil_technology_specialisation",
                "caps.za.ncs.electrical_technology_specialisation",
                "caps.za.ncs.mechanical_technology_specialisation"
            };
            if (hasMathematicalLiteracy &&
                selectedCanonicalIds.Any(id => technicalOnlySubjects.Contains(id, StringComparer.Ordinal)))
            {
                return Invalid("TECHNICAL_SUBJECT_COMBINATION_NOT_ALLOWED",
                    "Mathematical Literacy cannot be combined with technical-only CAPS subjects.");
            }

            if (hasTechnicalMathematics && hasMathematics)
            {
                return Invalid("MATHEMATICS_PATHWAY_NOT_ALLOWED",
                    "Technical Mathematics and Mathematics cannot be combined.");
            }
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
        var pathway = await GetCurrentPathwayAsync(learnerId, academicYear, today, cancellationToken);
        if (pathway is not null && pathway.Status != "ACTIVE")
        {
            return Array.Empty<string>();
        }

        var subjects =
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
            select subject;

        if (pathway is not null)
        {
            subjects = subjects.Where(subject =>
                subject.FrameworkId == pathway.FrameworkId &&
                subject.StageId == pathway.StageId);
        }

        return await subjects
            .OrderBy(subject => subject.SubjectName)
            .Select(subject => subject.SubjectName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LearnerOfficialSubjectDto>> GetLearnerOfficialSubjectRecordsAsync(
        string learnerId,
        int academicYear,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        var pathway = await GetCurrentPathwayAsync(learnerId, academicYear, today, cancellationToken);
        if (pathway is not null && pathway.Status != "ACTIVE")
        {
            return Array.Empty<LearnerOfficialSubjectDto>();
        }

        var subjects =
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
                subject.FrameworkId,
                subject.StageId,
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
            };

        if (pathway is not null)
        {
            subjects = subjects.Where(subject =>
                subject.FrameworkId == pathway.FrameworkId &&
                subject.StageId == pathway.StageId);
        }

        return await subjects
            .Distinct()
            .Select(subject => new LearnerOfficialSubjectDto(
                subject.SubjectId,
                subject.CanonicalSubjectId,
                subject.FrameworkId,
                subject.StageId,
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

    private async Task<LearnerCurriculumPathwayEntity?> GetCurrentPathwayAsync(
        string learnerId,
        int academicYear,
        DateOnly today,
        CancellationToken cancellationToken) =>
        await _db.Set<LearnerCurriculumPathwayEntity>()
            .AsNoTracking()
            .SingleOrDefaultAsync(pathway =>
                pathway.LearnerId == learnerId &&
                pathway.AcademicYear == academicYear &&
                (pathway.Status == "ACTIVE" || pathway.Status == "PENDING_VERIFICATION") &&
                pathway.EffectiveFrom <= today &&
                (pathway.EffectiveTo == null || pathway.EffectiveTo >= today),
                cancellationToken);

    private CurriculumFrameworkDto ToFrameworkDto(CurriculumFrameworkEntity framework) =>
        new(
            framework.FrameworkId,
            framework.CountryCode,
            framework.FrameworkCode,
            framework.FrameworkName,
            framework.FrameworkKind,
            framework.IsInternational,
            framework.AuthorityName,
            framework.AuthorityUrl,
            framework.SourceDocument,
            framework.SourceUrl,
            framework.CurriculumVersion,
            framework.VerificationStatus,
            IsApproved(framework, DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime)),
            framework.VerificationNotes);

    private CurriculumStageDto ToStageDto(CurriculumStageEntity stage) =>
        new(
            stage.StageId,
            stage.FrameworkId,
            stage.StageCode,
            stage.StageName,
            stage.LocalGradeLabel,
            stage.NormalizedGrade,
            stage.SortOrder,
            stage.SourceDocument,
            stage.SourceUrl,
            stage.VerificationStatus,
            IsApproved(stage, DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime)));

    private static CurriculumSubjectRecordDto ToSubjectDto(CurriculumSubjectRecordEntity subject) =>
        new(
            subject.SubjectId,
            subject.CanonicalSubjectId,
            subject.FrameworkId,
            subject.StageId,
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
            subject.TeachingLanguage,
            subject.AssessmentPathway,
            subject.PrerequisitesJson,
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
            subject.VerificationNotes);

    private static bool IsApproved(CurriculumFrameworkEntity framework, DateOnly today) =>
        framework.ApprovedForEnrollment &&
        framework.VerificationStatus == "APPROVED_FOR_USE" &&
        IsEffective(framework.EffectiveFrom, framework.EffectiveTo, today);

    private static bool IsApproved(CurriculumStageEntity stage, DateOnly today) =>
        stage.ApprovedForEnrollment &&
        stage.VerificationStatus == "APPROVED_FOR_USE" &&
        IsEffective(stage.EffectiveFrom, stage.EffectiveTo, today);

    private static CurriculumPathwayResolution InvalidPathway(string errorCode, string message) =>
        new(false, errorCode, message, null, null, null, false);

    private static SubjectEnrollmentValidation Invalid(string errorCode, string message) =>
        new(false, errorCode, message, Array.Empty<CurriculumSubjectRecordEntity>());

    private sealed record SelectionGroupRequirement(string SelectionGroup, int Minimum, int Maximum);
    private sealed record AllowedSubjectCombination(List<string> SubjectIds);
    private sealed record SubjectDependency(
        string SubjectId,
        List<string> RequiredSubjectIds,
        List<string> AnyRequiredSubjectIds);
}
