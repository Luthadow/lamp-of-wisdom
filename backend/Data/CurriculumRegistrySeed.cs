namespace LampOfWisdom.Backend.Data;

public static class CurriculumRegistrySeed
{
    private static readonly (string Code, string Iso3, string Name)[] AfricanCountries =
    [
        ("DZ", "DZA", "Algeria"), ("AO", "AGO", "Angola"), ("BJ", "BEN", "Benin"),
        ("BW", "BWA", "Botswana"), ("BF", "BFA", "Burkina Faso"), ("BI", "BDI", "Burundi"),
        ("CV", "CPV", "Cabo Verde"), ("CM", "CMR", "Cameroon"), ("CF", "CAF", "Central African Republic"),
        ("TD", "TCD", "Chad"), ("KM", "COM", "Comoros"), ("CG", "COG", "Republic of the Congo"),
        ("CD", "COD", "Democratic Republic of the Congo"), ("CI", "CIV", "Cote d'Ivoire"),
        ("DJ", "DJI", "Djibouti"), ("EG", "EGY", "Egypt"), ("GQ", "GNQ", "Equatorial Guinea"),
        ("ER", "ERI", "Eritrea"), ("SZ", "SWZ", "Eswatini"), ("ET", "ETH", "Ethiopia"),
        ("GA", "GAB", "Gabon"), ("GM", "GMB", "The Gambia"), ("GH", "GHA", "Ghana"),
        ("GN", "GIN", "Guinea"), ("GW", "GNB", "Guinea-Bissau"), ("KE", "KEN", "Kenya"),
        ("LS", "LSO", "Lesotho"), ("LR", "LBR", "Liberia"), ("LY", "LBY", "Libya"),
        ("MG", "MDG", "Madagascar"), ("MW", "MWI", "Malawi"), ("ML", "MLI", "Mali"),
        ("MR", "MRT", "Mauritania"), ("MU", "MUS", "Mauritius"), ("MA", "MAR", "Morocco"),
        ("MZ", "MOZ", "Mozambique"), ("NA", "NAM", "Namibia"), ("NE", "NER", "Niger"),
        ("NG", "NGA", "Nigeria"), ("RW", "RWA", "Rwanda"), ("ST", "STP", "Sao Tome and Principe"),
        ("SN", "SEN", "Senegal"), ("SC", "SYC", "Seychelles"), ("SL", "SLE", "Sierra Leone"),
        ("SO", "SOM", "Somalia"), ("ZA", "ZAF", "South Africa"), ("SS", "SSD", "South Sudan"),
        ("SD", "SDN", "Sudan"), ("TZ", "TZA", "Tanzania"), ("TG", "TGO", "Togo"),
        ("TN", "TUN", "Tunisia"), ("UG", "UGA", "Uganda"), ("ZM", "ZMB", "Zambia"),
        ("ZW", "ZWE", "Zimbabwe")
    ];

    public static IReadOnlyList<CurriculumJurisdictionEntity> Jurisdictions { get; } =
        AfricanCountries
            .Append((Code: "GB", Iso3: "GBR", Name: "United Kingdom"))
            .Append((Code: "US", Iso3: "USA", Name: "United States"))
            .Select(country => new CurriculumJurisdictionEntity
            {
                CountryCode = country.Code,
                Iso3Code = country.Iso3,
                CountryName = country.Name,
                Region = country.Code is "GB" or "US" ? "OTHER" : "AFRICA"
            })
            .ToArray();

    public static IReadOnlyList<CurriculumFrameworkEntity> Frameworks { get; } = CreateFrameworks();

    public static IReadOnlyList<CurriculumStageEntity> Stages { get; } = CreateCapsStages();

    public static IReadOnlyList<CurriculumCanonicalSubjectEntity> CanonicalSubjects { get; } =
        CapsCurriculumSeed.Subjects
            .GroupBy(subject => subject.CanonicalSubjectId, StringComparer.Ordinal)
            .Select(group => new CurriculumCanonicalSubjectEntity
            {
                CanonicalSubjectId = group.Key,
                DisplayName = group.First().SubjectName,
                Description = "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.",
                VerificationStatus = group.All(subject => subject.ApprovedForSelection)
                    ? "APPROVED_FOR_USE"
                    : "PENDING_VERIFICATION",
                ApprovedForCrossFrameworkEquivalence = false
            })
            .ToArray();

    private static IReadOnlyList<CurriculumFrameworkEntity> CreateFrameworks()
    {
        var frameworks = new List<CurriculumFrameworkEntity>();

        foreach (var country in AfricanCountries.Where(country => country.Code != "ZA"))
        {
            var (authority, authorityUrl, sourceDocument, sourceUrl, notes) = country.Code switch
            {
                "LS" =>
                    ("Lesotho Ministry of Education and Training", "https://www.education.gov.ls/",
                        "Official Ministry of Education and Training portal; curriculum documents not yet verified",
                        "https://www.education.gov.ls/",
                        "Authority portal identified. Obtain and approve the applicable curriculum, stage, subject and assessment documents before enabling official enrolment."),
                "CD" =>
                    ("Democratic Republic of the Congo national education authority (title requires confirmation)",
                        null, null, null,
                        "This is a jurisdiction-specific candidate only. Confirm the current authority title and obtain its official curriculum documents before enabling official enrolment."),
                "CG" =>
                    ("Republic of the Congo national education authority (title requires confirmation)",
                        null, null, null,
                        "This is a separate jurisdiction from the Democratic Republic of the Congo. Confirm the current authority title and obtain its official curriculum documents before enabling official enrolment."),
                _ =>
                    (null, null, null, null,
                        "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.")
            };

            frameworks.Add(CreateFramework(
                $"{country.Code.ToLowerInvariant()}.national",
                country.Code,
                "national",
                $"{country.Name} national pathway (awaiting verification)",
                "NATIONAL",
                false,
                authority,
                authorityUrl,
                sourceDocument,
                sourceUrl,
                notes));
        }

        frameworks.Add(CreateFramework(
            "za.caps", "ZA", "CAPS", "South African National Curriculum Statement (CAPS)",
            "NATIONAL", false, "South African Department of Basic Education",
            "https://www.education.gov.za/",
            "CAPS subject structures for Intermediate, Senior and FET phases",
            "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx",
            "South African CAPS subject structures Grades 4-12 are available. School-offered electives and institution mappings remain separately verifiable.",
            "South African National Curriculum Statement (NCS)",
            true));
        frameworks.Add(CreateFramework(
            "za.ieb", "ZA", "IEB", "Independent Examinations Board pathway",
            "INDEPENDENT_ASSESSMENT", false, "Independent Examinations Board",
            "https://www.ieb.co.za/",
            "IEB official portal; programme-specific curriculum documents not yet reviewed",
            "https://www.ieb.co.za/",
            "The IEB portal identifies the assessment authority. Do not infer IEB subject equivalence from CAPS; verify the applicable school programme and subject documents before approval."));

        frameworks.Add(CreateFramework(
            "international.cambridge", null, "CAMBRIDGE", "Cambridge International pathway",
            "INTERNATIONAL", true, "Cambridge International Education",
            "https://www.cambridgeinternational.org/",
            "Cambridge International official programme portal; subject syllabus documents not yet reviewed",
            "https://www.cambridgeinternational.org/",
            "Framework metadata only. A learner's actual school programme, syllabus code, stage, version and assessment pathway must be verified before official enrolment."));
        frameworks.Add(CreateFramework(
            "international.ib", null, "IB", "International Baccalaureate pathway",
            "INTERNATIONAL", true, "International Baccalaureate Organization",
            "https://www.ibo.org/",
            null, null,
            "Framework metadata only. Programme, subject group, level, version and assessment requirements require authoritative document review and approval."));
        frameworks.Add(CreateFramework(
            "international.gcse", null, "GCSE", "GCSE pathway (jurisdiction and awarding-body specific)",
            "INTERNATIONAL_QUALIFICATION", true,
            "UK qualification regulators and awarding organisations vary by nation and qualification",
            null, null, null,
            "Do not treat GCSE as a single universal curriculum. Identify jurisdiction and awarding body, then verify the exact specification and effective version."));
        frameworks.Add(CreateFramework(
            "international.a-level", null, "A_LEVEL", "A-Level pathway (jurisdiction and awarding-body specific)",
            "INTERNATIONAL_QUALIFICATION", true,
            "UK qualification regulators and awarding organisations vary by nation and qualification",
            null, null, null,
            "Do not treat A-Level as a single universal curriculum. Identify jurisdiction and awarding body, then verify the exact specification and effective version."));
        frameworks.Add(CreateFramework(
            "international.american", null, "AMERICAN", "American school programme (state and school specific)",
            "INTERNATIONAL", true,
            "Education standards and graduation requirements vary by U.S. state and school",
            null, null, null,
            "There is no single national U.S. school curriculum. Verify the learner's state, school programme, standards and assessment documents."));
        frameworks.Add(CreateFramework(
            "international.ap", null, "AP", "Advanced Placement (AP) programme",
            "INTERNATIONAL_QUALIFICATION", true, "College Board",
            "https://apcentral.collegeboard.org/",
            null, null,
            "AP course and exam subject specifications are not yet onboarded. Verify the current official course and exam description before enabling subject enrolment."));

        return frameworks;
    }

    private static CurriculumFrameworkEntity CreateFramework(
        string frameworkId,
        string? countryCode,
        string frameworkCode,
        string frameworkName,
        string frameworkKind,
        bool isInternational,
        string? authorityName,
        string? authorityUrl,
        string? sourceDocument,
        string? sourceUrl,
        string verificationNotes,
        string? educationSystem = null,
        bool approved = false) =>
        new()
        {
            FrameworkId = frameworkId,
            CountryCode = countryCode,
            FrameworkCode = frameworkCode,
            FrameworkName = frameworkName,
            FrameworkKind = frameworkKind,
            IsInternational = isInternational,
            EducationSystem = educationSystem ?? frameworkName,
            AuthorityName = authorityName,
            AuthorityUrl = authorityUrl,
            SourceDocument = sourceDocument,
            SourceUrl = sourceUrl,
            CurriculumVersion = approved ? "2026.CAPS.1" : "UNVERIFIED",
            EffectiveFrom = approved ? new DateOnly(2026, 1, 1) : null,
            VerificationStatus = approved ? "APPROVED_FOR_USE" : "PENDING_VERIFICATION",
            ApprovedForEnrollment = approved,
            VerificationNotes = verificationNotes
        };

    private static IReadOnlyList<CurriculumStageEntity> CreateCapsStages()
    {
        var stages = new List<CurriculumStageEntity>();
        foreach (var grade in Enumerable.Range(4, 9))
        {
            var phase = grade <= 6 ? "Intermediate Phase" : grade <= 9 ? "Senior Phase" : "Further Education and Training";
            var sourceUrl = grade <= 6
                ? "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSIntermediate.aspx"
                : grade <= 9
                    ? "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx"
                    : "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx";

            stages.Add(new CurriculumStageEntity
            {
                StageId = $"za.caps.grade{grade}",
                FrameworkId = "za.caps",
                StageCode = $"grade-{grade}",
                StageName = phase,
                LocalGradeLabel = $"Grade {grade}",
                NormalizedGrade = grade,
                SortOrder = grade,
                SourceDocument = $"{phase} CAPS grade {grade} subject structure",
                SourceUrl = sourceUrl,
                EffectiveFrom = new DateOnly(2026, 1, 1),
                VerificationStatus = "APPROVED_FOR_USE",
                ApprovedForEnrollment = true
            });
        }

        return stages;
    }
}
