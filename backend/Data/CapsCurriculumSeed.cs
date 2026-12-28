namespace LampOfWisdom.Backend.Data;

public static class CapsCurriculumSeed
{
    private const string Country = "South Africa";
    private const string EducationSystem = "South African National Curriculum Statement (NCS)";
    private const string Curriculum = "CAPS";
    private const string CurriculumVersion = "2026.CAPS.1";
    private const string PolicyVersion = "2026.NSC.1";
    private const string IntermediateUrl = "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSIntermediate.aspx";
    private const string SeniorUrl = "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx";
    private const string FetUrl = "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx";

    private static readonly (string Code, string Name)[] SouthAfricanLanguages =
    [
        ("afrikaans", "Afrikaans"),
        ("english", "English"),
        ("isindebele", "isiNdebele"),
        ("isixhosa", "isiXhosa"),
        ("isizulu", "isiZulu"),
        ("sepedi", "Sepedi"),
        ("sesotho", "Sesotho"),
        ("setswana", "Setswana"),
        ("siswati", "siSwati"),
        ("tshivenda", "Tshivenda"),
        ("itsonga", "Xitsonga")
    ];

    public static IReadOnlyList<CurriculumSubjectRecordEntity> Subjects { get; } = CreateSubjects();
    public static IReadOnlyList<CurriculumPolicyRuleEntity> PolicyRules { get; } = CreatePolicyRules();

    private static List<CurriculumSubjectRecordEntity> CreateSubjects()
    {
        var records = new List<CurriculumSubjectRecordEntity>();
        var phaseSubjectIds = new Dictionary<(int Grade, string Code), string>();

        for (var grade = 4; grade <= 6; grade++)
        {
            AddPhaseSubjects(records, phaseSubjectIds, grade, "Intermediate", IntermediateUrl,
            [
                ("mathematics", "Mathematics", "Mathematics", "intermediate_core"),
                ("natural_sciences_and_technology", "Natural Sciences and Technology", "Natural Sciences and Technology", "intermediate_core"),
                ("social_sciences", "Social Sciences", "Social Sciences", "intermediate_core"),
                ("life_skills", "Life Skills", "Life Skills", "intermediate_core")
            ]);
            AddLanguagePathways(records, grade, "Intermediate", IntermediateUrl,
                includeSecondAdditional: false, includeSignLanguageHome: true);
            AddLearningAreas(records, grade, "Intermediate", IntermediateUrl, "life_skills",
            [
                ("personal_and_social_wellbeing", "Personal and Social Well-being"),
                ("physical_education", "Physical Education"),
                ("creative_arts", "Creative Arts")
            ]);
        }

        for (var grade = 7; grade <= 9; grade++)
        {
            AddPhaseSubjects(records, phaseSubjectIds, grade, "Senior", SeniorUrl,
            [
                ("mathematics", "Mathematics", "Mathematics", "senior_core"),
                ("natural_sciences", "Natural Sciences", "Natural Sciences", "senior_core"),
                ("social_sciences", "Social Sciences", "Social Sciences", "senior_core"),
                ("technology", "Technology", "Technology", "senior_core"),
                ("economic_and_management_sciences", "Economic and Management Sciences", "Economic and Management Sciences", "senior_core"),
                ("life_orientation", "Life Orientation", "Life Orientation", "senior_core"),
                ("arts_and_culture", "Arts and Culture", "Arts and Culture", "senior_core")
            ]);
            AddLanguagePathways(records, grade, "Senior", SeniorUrl,
                includeSecondAdditional: false, includeSignLanguageHome: true);
            AddLearningAreas(records, grade, "Senior", SeniorUrl, "social_sciences",
            [
                ("geography", "Geography"),
                ("history", "History")
            ]);
            AddLearningAreas(records, grade, "Senior", SeniorUrl, "arts_and_culture",
            [
                ("visual_arts", "Visual Arts"),
                ("music", "Music"),
                ("dance", "Dance"),
                ("drama", "Drama")
            ]);
        }

        for (var grade = 10; grade <= 12; grade++)
        {
            AddPhaseSubjects(records, phaseSubjectIds, grade, "FET", FetUrl,
            [
                ("life_orientation", "Life Orientation", "Life Orientation", "fet_life_orientation"),
                ("mathematics", "Mathematics", "Mathematics", "fet_mathematics_choice"),
                ("mathematical_literacy", "Mathematical Literacy", "Mathematical Literacy", "fet_mathematics_choice"),
                ("technical_mathematics", "Technical Mathematics", "Technical Mathematics", "fet_mathematics_choice")
            ],
            isFet: true);
            AddLanguagePathways(records, grade, "FET", FetUrl,
                includeSecondAdditional: true, includeSignLanguageHome: true, isFet: true);
            AddFetElectives(records, phaseSubjectIds, grade);
            AddTechnicalStreams(records, phaseSubjectIds, grade);
        }

        return records;
    }

    private static List<CurriculumPolicyRuleEntity> CreatePolicyRules() =>
    [
        CreateApprovedPolicyRule(
            "caps.za.intermediate.selection-structure",
            4,
            6,
            "CAPS Intermediate Phase landing page",
            IntermediateUrl,
            "[{\"SelectionGroup\":\"home_language\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"first_additional_language\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"intermediate_core\",\"Minimum\":4,\"Maximum\":4}]",
            "Six-subject programme: one Home Language, one First Additional Language and four prescribed intermediate subjects."),
        CreateApprovedPolicyRule(
            "caps.za.senior.selection-structure",
            7,
            9,
            "CAPS Senior Phase landing page",
            SeniorUrl,
            "[{\"SelectionGroup\":\"home_language\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"first_additional_language\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"senior_core\",\"Minimum\":7,\"Maximum\":7}]",
            "Nine-subject programme: one Home Language, one First Additional Language and seven prescribed senior subjects."),
        CreateApprovedPolicyRule(
            "caps.za.fet.nsc-subject-combinations",
            10,
            12,
            "CAPS FET (Grades 10-12) landing page",
            FetUrl,
            "[{\"SelectionGroup\":\"fet_home_language\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"fet_first_additional_language\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"fet_life_orientation\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"fet_mathematics_choice\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"fet_elective\",\"Minimum\":3,\"Maximum\":3}]",
            "Seven-subject NSC programme: Home Language, First Additional Language, one Mathematics pathway, Life Orientation and exactly three electives.")
    ];

    private static CurriculumPolicyRuleEntity CreateApprovedPolicyRule(
        string ruleId,
        int minimumGrade,
        int maximumGrade,
        string sourceDocument,
        string sourceUrl,
        string ruleDefinitionJson,
        string verificationNotes) =>
        new()
        {
            RuleId = ruleId,
            Country = Country,
            EducationSystem = EducationSystem,
            Curriculum = Curriculum,
            CurriculumVersion = CurriculumVersion,
            PolicyVersion = PolicyVersion,
            MinimumGrade = minimumGrade,
            MaximumGrade = maximumGrade,
            RuleType = "SELECTION_GROUP_COUNTS",
            RuleDefinitionJson = ruleDefinitionJson,
            SourceAuthority = "South African Department of Basic Education",
            SourceDocument = sourceDocument,
            SourceUrl = sourceUrl,
            VerificationStatus = "APPROVED_FOR_USE",
            EffectiveFrom = new DateOnly(2026, 1, 1),
            EffectiveTo = null,
            LastVerifiedAtUtc = DateTime.UtcNow,
            ApprovedForUse = true,
            IsActive = true,
            VerificationNotes = verificationNotes
        };

    private static void AddPhaseSubjects(
        ICollection<CurriculumSubjectRecordEntity> records,
        IDictionary<(int Grade, string Code), string> ids,
        int grade,
        string phase,
        string sourceUrl,
        IEnumerable<(string Code, string Name, string Category, string SelectionGroup)> subjects,
        bool isFet = false)
    {
        foreach (var (code, name, category, selectionGroup) in subjects)
        {
            var subjectId = $"{Curriculum.ToLowerInvariant()}.za.grade{grade}.{code}";
            ids[(grade, code)] = subjectId;
            records.Add(CreateRecord(
                subjectId,
                $"caps.za.ncs.{code}",
                grade,
                phase,
                name,
                category,
                isFet ? $"PROVISIONAL_{(selectionGroup == "fet_life_orientation" ? "COMPULSORY" : "COMPULSORY_CHOICE")}_CANDIDATE" : "PROVISIONAL_PRESCRIBED",
                selectionGroup,
                sourceUrl,
                true));
        }
    }

    private static void AddLanguagePathways(
        ICollection<CurriculumSubjectRecordEntity> records,
        int grade,
        string phase,
        string sourceUrl,
        bool includeSecondAdditional,
        bool includeSignLanguageHome,
        bool isFet = false)
    {
        foreach (var language in SouthAfricanLanguages)
        {
            AddLanguage(records, grade, phase, sourceUrl, language.Code, language.Name, "Home Language",
                isFet ? "fet_home_language" : "home_language", "PROVISIONAL_COMPULSORY_CANDIDATE");
            AddLanguage(records, grade, phase, sourceUrl, language.Code, language.Name, "First Additional Language",
                isFet ? "fet_first_additional_language" : "first_additional_language", "PROVISIONAL_COMPULSORY_CANDIDATE");
            if (includeSecondAdditional)
            {
                AddLanguage(records, grade, phase, sourceUrl, language.Code, language.Name, "Second Additional Language",
                    "fet_second_additional_language", "PROVISIONAL_ELECTIVE_CANDIDATE");
            }
        }

        if (includeSignLanguageHome)
        {
            AddLanguage(records, grade, phase, sourceUrl, "sasl", "South African Sign Language", "Home Language",
                isFet ? "fet_home_language" : "home_language", "PROVISIONAL_COMPULSORY_CANDIDATE");
        }

        if (includeSecondAdditional)
        {
            AddLanguage(records, grade, phase, sourceUrl, "french", "French", "Second Additional Language",
                "fet_second_additional_language", "PROVISIONAL_ELECTIVE_CANDIDATE");
            AddLanguage(records, grade, phase, sourceUrl, "mandarin", "Mandarin", "Second Additional Language",
                "fet_second_additional_language", "PROVISIONAL_ELECTIVE_CANDIDATE");
            foreach (var (code, name) in new[]
            {
                ("arabic", "Arabic"),
                ("german", "German"),
                ("gujarati", "Gujarati"),
                ("hebrew", "Hebrew"),
                ("hindi", "Hindi"),
                ("italian", "Italian"),
                ("latin", "Latin"),
                ("modern_greek", "Modern Greek"),
                ("portuguese", "Portuguese"),
                ("serbian", "Serbian"),
                ("spanish", "Spanish"),
                ("tamil", "Tamil"),
                ("telugu", "Telugu"),
                ("urdu", "Urdu")
            })
            {
                AddLanguage(records, grade, phase, sourceUrl, code, name, "Second Additional Language",
                    "fet_second_additional_language", "PROVISIONAL_ELECTIVE_CANDIDATE");
            }
        }
    }

    private static void AddLanguage(
        ICollection<CurriculumSubjectRecordEntity> records,
        int grade,
        string phase,
        string sourceUrl,
        string languageCode,
        string languageName,
        string languageLevel,
        string selectionGroup,
        string classification)
    {
        var levelCode = languageLevel.ToLowerInvariant().Replace(' ', '_');
        var canonicalId = $"caps.za.ncs.language.{languageCode}.{levelCode}";
        var subjectId = $"{Curriculum.ToLowerInvariant()}.za.grade{grade}.language.{languageCode}.{levelCode}";
        records.Add(CreateRecord(
            subjectId,
            canonicalId,
            grade,
            phase,
            $"{languageName} {languageLevel}",
            "Language",
            classification,
            selectionGroup,
            sourceUrl,
            true,
            languageLevel));
    }

    private static void AddLearningAreas(
        ICollection<CurriculumSubjectRecordEntity> records,
        int grade,
        string phase,
        string sourceUrl,
        string parentCode,
        IEnumerable<(string Code, string Name)> learningAreas)
    {
        var parentId = $"{Curriculum.ToLowerInvariant()}.za.grade{grade}.{parentCode}";
        foreach (var (code, name) in learningAreas)
        {
            records.Add(CreateRecord(
                $"{parentId}.{code}",
                $"caps.za.ncs.learning_area.{code}",
                grade,
                phase,
                name,
                "Learning Area",
                "PROVISIONAL_COMPONENT",
                string.Empty,
                sourceUrl,
                false,
                parentSubjectId: parentId));
        }
    }

    private static void AddFetElectives(
        ICollection<CurriculumSubjectRecordEntity> records,
        IDictionary<(int Grade, string Code), string> ids,
        int grade)
    {
        (string Code, string Name, string Category)[] electives =
        [
            ("agricultural_sciences", "Agricultural Sciences", "Agriculture"),
            ("agricultural_management_practices", "Agricultural Management Practices", "Agriculture"),
            ("agricultural_technology", "Agricultural Technology", "Agriculture"),
            ("accounting", "Accounting", "Business and Commerce"),
            ("business_studies", "Business Studies", "Business and Commerce"),
            ("economics", "Economics", "Business and Commerce"),
            ("dance_studies", "Dance Studies", "Arts and Culture"),
            ("design", "Design", "Arts and Culture"),
            ("dramatic_arts", "Dramatic Arts", "Arts and Culture"),
            ("music", "Music", "Arts and Culture"),
            ("visual_arts", "Visual Arts", "Arts and Culture"),
            ("engineering_graphics_and_design", "Engineering Graphics and Design", "Engineering and Technology"),
            ("civil_technology", "Civil Technology", "Engineering and Technology"),
            ("electrical_technology", "Electrical Technology", "Engineering and Technology"),
            ("mechanical_technology", "Mechanical Technology", "Engineering and Technology"),
            ("civil_technology_specialisation", "Civil Technology (Specialisation)", "Engineering and Technology"),
            ("electrical_technology_specialisation", "Electrical Technology (Specialisation)", "Engineering and Technology"),
            ("mechanical_technology_specialisation", "Mechanical Technology (Specialisation)", "Engineering and Technology"),
            ("computer_applications_technology", "Computer Applications Technology", "Computer Studies"),
            ("information_technology", "Information Technology", "Computer Studies"),
            ("life_sciences", "Life Sciences", "Natural and Life Sciences"),
            ("physical_sciences", "Physical Sciences", "Natural and Life Sciences"),
            ("technical_science", "Technical Science", "Natural and Life Sciences"),
            ("geography", "Geography", "Humanities"),
            ("history", "History", "Humanities"),
            ("religion_studies", "Religion Studies", "Humanities"),
            ("consumer_studies", "Consumer Studies", "Services"),
            ("hospitality_studies", "Hospitality Studies", "Services"),
            ("tourism", "Tourism", "Services")
        ];

        foreach (var (code, name, category) in electives)
        {
            var subjectId = $"{Curriculum.ToLowerInvariant()}.za.grade{grade}.{code}";
            ids[(grade, code)] = subjectId;
            records.Add(CreateRecord(
                subjectId,
                $"caps.za.ncs.{code}",
                grade,
                "FET",
                name,
                category,
                "PROVISIONAL_ELECTIVE_CANDIDATE",
                "fet_elective",
                FetUrl,
                true));
        }
    }

    private static void AddTechnicalStreams(
        ICollection<CurriculumSubjectRecordEntity> records,
        IDictionary<(int Grade, string Code), string> ids,
        int grade)
    {
        var streams = new Dictionary<string, (string Code, string Name)[]>
        {
            ["civil_technology"] =
            [
                ("construction", "Construction"),
                ("woodworking", "Woodworking"),
                ("civil_services", "Civil Services")
            ],
            ["electrical_technology"] =
            [
                ("power_systems", "Power Systems"),
                ("electronics", "Electronics"),
                ("digital_systems", "Digital Systems")
            ],
            ["mechanical_technology"] =
            [
                ("automotive", "Automotive"),
                ("fitting_and_machining", "Fitting and Machining"),
                ("welding_and_metalwork", "Welding and Metalwork")
            ]
        };

        foreach (var (parentCode, streamsForSubject) in streams)
        {
            if (!ids.TryGetValue((grade, parentCode), out var parentId))
            {
                continue;
            }

            foreach (var (streamCode, streamName) in streamsForSubject)
            {
                records.Add(CreateRecord(
                    $"{parentId}.{streamCode}",
                    $"caps.za.ncs.technical_stream.{parentCode}.{streamCode}",
                    grade,
                    "FET",
                    $"{streamName} Stream",
                    "Technical Stream",
                    "PROVISIONAL_COMPONENT",
                    string.Empty,
                    FetUrl,
                    false,
                    parentSubjectId: parentId));
            }
        }
    }

    private static CurriculumSubjectRecordEntity CreateRecord(
        string subjectId,
        string canonicalSubjectId,
        int grade,
        string phase,
        string name,
        string category,
        string classification,
        string selectionGroup,
        string sourceUrl,
        bool isSelectable,
        string? languageLevel = null,
        string? parentSubjectId = null)
    {
        var approvedClassification = classification switch
        {
            "PROVISIONAL_PRESCRIBED" => "PRESCRIBED",
            "PROVISIONAL_COMPULSORY_CANDIDATE" => "COMPULSORY",
            "PROVISIONAL_ELECTIVE_CANDIDATE" => "ELECTIVE",
            "PROVISIONAL_COMPONENT" => "COMPONENT",
            _ => classification
        };
        var (sourceDocument, verificationNotes) = phase switch
        {
            "Intermediate" =>
                ("CAPS Intermediate Phase landing page",
                    "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation."),
            "Senior" =>
                ("CAPS Senior Phase landing page",
                    "Approved for grade-based subject selection from the supplied CAPS structure."),
            _ =>
                ("CAPS FET (Grades 10-12) landing page",
                    "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.")
        };

        return new CurriculumSubjectRecordEntity
        {
            SubjectId = subjectId,
            CanonicalSubjectId = canonicalSubjectId,
            FrameworkId = "za.caps",
            Country = Country,
            EducationSystem = EducationSystem,
            Curriculum = Curriculum,
            CurriculumVersion = CurriculumVersion,
            PolicyVersion = PolicyVersion,
            Grade = grade,
            StageId = $"za.caps.grade{grade}",
            Phase = phase,
            SubjectName = name,
            Category = category,
            Classification = approvedClassification,
            SelectionGroup = selectionGroup,
            LanguageLevel = languageLevel,
            ParentSubjectId = parentSubjectId,
            OfficialSubjectCode = null,
            IsSelectable = isSelectable,
            SourceAuthority = "South African Department of Basic Education",
            SourceDocument = sourceDocument,
            SourceUrl = sourceUrl,
            VerificationStatus = isSelectable ? "APPROVED_FOR_USE" : "PENDING_VERIFICATION",
            EffectiveFrom = isSelectable ? new DateOnly(2026, 1, 1) : null,
            EffectiveTo = null,
            LastVerifiedAtUtc = isSelectable ? DateTime.UtcNow : null,
            ApprovedForSelection = isSelectable,
            VerificationNotes = verificationNotes
        };
    }
}
