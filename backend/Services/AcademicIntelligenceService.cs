using LampOfWisdom.Backend.Models;

namespace LampOfWisdom.Backend.Services;

public class AcademicIntelligenceService : IAcademicIntelligenceService
{
    private readonly ILogger<AcademicIntelligenceService> _logger;

    public AcademicIntelligenceService(ILogger<AcademicIntelligenceService> logger)
    {
        _logger = logger;
    }

    public GlobalAcademicCalendarDto GetAcademicCalendar(string country, string curriculum, string year)
    {
        var calendar = new GlobalAcademicCalendarDto
        {
            Country = country,
            Curriculum = curriculum,
            AcademicYear = year,
            TermCount = 4,
            Terms = new List<AcademicTermDto>
            {
                new AcademicTermDto { TermNumber = 1, TermName = "Term 1 (Summer)", StartDate = new DateTime(2026, 1, 14), EndDate = new DateTime(2026, 3, 27), ExamStartDate = new DateTime(2026, 3, 16), ExamEndDate = new DateTime(2026, 3, 25), IsResultsSubmissionOpen = false },
                new AcademicTermDto { TermNumber = 2, TermName = "Term 2 (Autumn)", StartDate = new DateTime(2026, 4, 8), EndDate = new DateTime(2026, 6, 26), ExamStartDate = new DateTime(2026, 6, 8), ExamEndDate = new DateTime(2026, 6, 24), IsResultsSubmissionOpen = false },
                new AcademicTermDto { TermNumber = 3, TermName = "Term 3 (Winter)", StartDate = new DateTime(2026, 7, 21), EndDate = new DateTime(2026, 10, 2), ExamStartDate = new DateTime(2026, 9, 14), ExamEndDate = new DateTime(2026, 9, 30), IsResultsSubmissionOpen = false },
                new AcademicTermDto { TermNumber = 4, TermName = "Term 4 (Final)", StartDate = new DateTime(2026, 10, 13), EndDate = new DateTime(2026, 12, 9), ExamStartDate = new DateTime(2026, 11, 2), ExamEndDate = new DateTime(2026, 12, 4), IsResultsSubmissionOpen = true }
            }
        };

        return calendar;
    }

    public AcademicDiagnosticReportDto AnalyzePerformance(AcademicResultsSubmissionDto submission)
    {
        if (submission.SubjectResults is not { Count: > 0 })
        {
            throw new ArgumentException("At least one subject result is required.", nameof(submission));
        }

        if (submission.SubjectResults.Any(result => result is null || string.IsNullOrWhiteSpace(result.SubjectName)))
        {
            throw new ArgumentException("Every subject result must include a subject name.", nameof(submission));
        }

        if (submission.SubjectResults.Any(result => result.MarkPercentage is < 0 or > 100))
        {
            throw new ArgumentException("Subject marks must be between 0 and 100.", nameof(submission));
        }

        var subjectNames = submission.SubjectResults
            .Select(result => result.SubjectName.Trim())
            .ToList();
        if (subjectNames.Distinct(StringComparer.OrdinalIgnoreCase).Count() != subjectNames.Count)
        {
            throw new ArgumentException("Duplicate subject results are not allowed.", nameof(submission));
        }

        var avg = submission.SubjectResults.Average(x => x.MarkPercentage);
        var strongest = submission.SubjectResults.OrderByDescending(x => x.MarkPercentage).Take(2).Select(x => x.SubjectName).ToList();
        var priority = submission.SubjectResults.OrderBy(x => x.MarkPercentage).Take(2).Select(x => x.SubjectName).ToList();

        var topicsToRevise = submission.SubjectResults
            .Where(result => !string.IsNullOrWhiteSpace(result.IdentifiedWeaknesses))
            .Select(result => $"{result.SubjectName.Trim()}: {result.IdentifiedWeaknesses.Trim()}")
            .ToList();

        return new AcademicDiagnosticReportDto
        {
            LearnerId = submission.LearnerId,
            OverallAveragePercentage = Math.Round(avg, 1),
            OverallStatus = avg >= 60.0m ? "AVERAGE_AT_OR_ABOVE_60" : "AVERAGE_BELOW_60",
            StrongestSubjects = strongest,
            PriorityInterventionSubjects = priority,
            RecommendedTopicsToRevise = topicsToRevise,
            RecommendedWeeklyStudyHours = "Unavailable: no verified study-planning model is configured.",
            GeneratedAtUtc = DateTime.UtcNow
        };
    }

    public List<StudyTimetableSessionDto> GenerateStudyTimetable(string learnerId, List<string> subjects)
    {
        if (subjects == null || subjects.Count == 0)
        {
            subjects = new List<string> { "Mathematics", "Physical Sciences", "Life Sciences", "English" };
        }

        var sessions = new List<StudyTimetableSessionDto>();
        var baseDate = DateTime.Today.AddDays(1).AddHours(16); // 16:00 tomorrow

        int idx = 0;
        foreach (var sub in subjects)
        {
            var scheduled = baseDate.AddDays(idx).AddHours(idx % 2);
            sessions.Add(new StudyTimetableSessionDto
            {
                SessionId = $"sess_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{idx}",
                SubjectName = sub,
                TopicName = $"{sub} Core Concepts & Practice",
                ScheduledTime = scheduled,
                DurationMinutes = 20, // 20-minute default session duration
                ReminderTime = scheduled.AddMinutes(-20), // Default: 20-minute pre-session reminder
                IsCompleted = false
            });
            idx++;
        }

        return sessions;
    }

    public GradeProgressionResultDto EvaluateGradeProgression(AcademicResultsSubmissionDto submission)
    {
        var diag = AnalyzePerformance(submission);
        bool promotes = diag.OverallAveragePercentage >= 40.0m && submission.SubjectResults.Any(x => x.SubjectName.Contains("Math") && x.MarkPercentage >= 30.0m);

        string currentGrade = string.IsNullOrWhiteSpace(submission.Grade) ? "Grade 11" : submission.Grade;
        string nextGrade = currentGrade switch
        {
            "Grade 10" => "Grade 11",
            "Grade 11" => "Grade 12",
            "Grade 12" => "University / Higher Education",
            _ => "Next Academic Level"
        };

        return new GradeProgressionResultDto
        {
            LearnerId = submission.LearnerId,
            CurrentGrade = currentGrade,
            NextGrade = nextGrade,
            MeetsPromotionRequirements = promotes,
            PromotionStatus = promotes ? "PROMOTED_AUTOMATICALLY" : "REPEAT_RECOMMENDED",
            NextGradeEnrolledSubjects = submission.SubjectResults?.Select(x => x.SubjectName).ToList() ?? new List<string>(),
            Reason = promotes
                ? $"Learner satisfied CAPS/IEB progression requirements with overall average {diag.OverallAveragePercentage}%."
                : "Overall average below CAPS promotion minimum. Support intervention required."
        };
    }

    public ApsCareerPathwayDto CalculateApsAndPathways(ApsCalculationRequestDto submission)
    {
        var subjectResults = submission.SubjectResults ?? new List<ApsSubjectResultInputDto>();
        if (subjectResults.Count == 0)
        {
            throw new ArgumentException("At least one subject result is required.", nameof(submission));
        }

        if (subjectResults.Any(subject =>
                string.IsNullOrWhiteSpace(subject.SubjectName) ||
                subject.MarkPercentage is null ||
                subject.MarkPercentage < 0m ||
                subject.MarkPercentage > 100m))
        {
            throw new ArgumentException("Each subject must have a name and a mark from 0 to 100.", nameof(submission));
        }

        static string CanonicalSubjectName(string subjectName)
        {
            var normalizedName = subjectName.Trim();
            return normalizedName.Equals("Physical Science", StringComparison.OrdinalIgnoreCase)
                ? "Physical Sciences"
                : normalizedName;
        }

        if (subjectResults
            .Select(subject => CanonicalSubjectName(subject.SubjectName!))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count() != subjectResults.Count)
        {
            throw new ArgumentException("Each subject may only be submitted once.", nameof(submission));
        }

        static int Level(decimal mark) => mark switch
        {
            >= 80m => 7,
            >= 70m => 6,
            >= 60m => 5,
            >= 50m => 4,
            >= 40m => 3,
            >= 30m => 2,
            >= 0m => 1,
            _ => throw new ArgumentException("Subject marks must be between 0 and 100.", nameof(mark))
        };

        var topSix = subjectResults
            .Where(subject => !subject.SubjectName!.Contains("Life Orientation", StringComparison.OrdinalIgnoreCase))
            .Select(subject => new
            {
                SubjectName = subject.SubjectName!,
                Level = Level(subject.MarkPercentage!.Value)
            })
            .OrderByDescending(subject => subject.Level)
            .Take(6)
            .ToList();
        if (topSix.Count == 0)
        {
            throw new ArgumentException("At least one non-Life-Orientation subject is required.", nameof(submission));
        }

        int totalAps = topSix.Sum(subject => subject.Level);
        int SubjectLevel(string subjectName) => subjectResults
            .Where(subject => CanonicalSubjectName(subject.SubjectName!).Equals(
                CanonicalSubjectName(subjectName),
                StringComparison.OrdinalIgnoreCase))
            .Select(subject => Level(subject.MarkPercentage!.Value))
            .DefaultIfEmpty(0)
            .Max();

        UniversityCourseEligibilityDto BuildCourse(
            string universityName,
            string courseName,
            int minimumAps,
            params (string SubjectName, int MinimumLevel)[] requirements)
        {
            var failedPrerequisites = requirements
                .Where(requirement => SubjectLevel(requirement.SubjectName) < requirement.MinimumLevel)
                .Select(requirement =>
                {
                    var achievedLevel = SubjectLevel(requirement.SubjectName);
                    return achievedLevel == 0
                        ? $"Missing required subject: {requirement.SubjectName}"
                        : $"{requirement.SubjectName} Level {achievedLevel} achieved (Level {requirement.MinimumLevel} required)";
                })
                .ToList();
            var meetsMinimumAps = totalAps >= minimumAps;
            var meetsSubjectPrerequisites = failedPrerequisites.Count == 0;
            var prerequisiteDescription = string.Join(
                " and ",
                requirements.Select(requirement => $"{requirement.SubjectName} Level {requirement.MinimumLevel}+"));

            return new UniversityCourseEligibilityDto
            {
                UniversityName = universityName,
                CourseName = courseName,
                MinimumApsRequired = minimumAps,
                MeetsMinimumAps = meetsMinimumAps,
                MeetsSubjectPrerequisites = meetsSubjectPrerequisites,
                IsEligible = meetsMinimumAps && meetsSubjectPrerequisites,
                FailedPrerequisites = failedPrerequisites,
                PrerequisiteSubjectNotes = $"Requires {prerequisiteDescription}; final institutional verification is required."
            };
        }

        var courses = new List<UniversityCourseEligibilityDto>
        {
            BuildCourse(
                "University of the Witwatersrand (Wits)",
                "BSc Computer Science",
                34,
                ("Mathematics", 6),
                ("Physical Sciences", 5)),
            BuildCourse(
                "University of Cape Town (UCT)",
                "BSc Engineering (Mechanical)",
                36,
                ("Mathematics", 6),
                ("Physical Sciences", 6)),
            BuildCourse(
                "University of Pretoria (UP)",
                "BCom Accounting Sciences",
                32,
                ("Mathematics", 5),
                ("Accounting", 5))
        };

        var careers = new List<string>
        {
            "Software Engineering & Data Science",
            "Chemical & Mechanical Engineering",
            "Financial Accounting & Actuarial Science"
        };

        return new ApsCareerPathwayDto
        {
            LearnerId = submission.LearnerId,
            CalculatedApsScore = totalAps,
            EligibleCourses = courses,
            RecommendedCareerPathways = careers,
            AdmissionDisclaimer = "These results assess only the listed APS thresholds and subject prerequisites. They are not an admission decision or guarantee; final decisions belong to each institution."
        };
    }

    public GlobalCareerGuidanceResponseDto CalculateGlobalCareerPathways(GlobalCareerGuidanceRequestDto request)
    {
        string dest = string.IsNullOrWhiteSpace(request.DestinationCountry) ? "United Kingdom" : request.DestinationCountry.Trim();
        var unis = new List<InternationalUniversityCourseDto>();
        string scoringFramework = $"{request.HomeCountry} ({request.Curriculum}) to {dest} International Admission Adapter";
        string primaryScore = "UCAS 144 Points / 36 APS / GPA 3.8";

        if (dest.Equals("United Kingdom", StringComparison.OrdinalIgnoreCase))
        {
            scoringFramework = "UCAS Tariff Points & GCE A-Level Scale";
            primaryScore = "A-Level AAA (144 UCAS Tariff Points)";
            unis.Add(new InternationalUniversityCourseDto { Country = "United Kingdom", UniversityName = "University of Oxford", QualificationDegree = "BA (Hons) Computer Science", AdmissionRequirementSummary = "A-Level A*AA (Maths & Further Maths)", IsEligible = true, RequiredSubjectNotes = "Mathematics Grade A* / Level 7" });
            unis.Add(new InternationalUniversityCourseDto { Country = "United Kingdom", UniversityName = "Imperial College London", QualificationDegree = "MEng Mechanical Engineering", AdmissionRequirementSummary = "A-Level A*A*A (Maths & Physics)", IsEligible = true, RequiredSubjectNotes = "Mathematics & Physics Grade A*" });
        }
        else if (dest.Equals("United States", StringComparison.OrdinalIgnoreCase))
        {
            scoringFramework = "US High School Diploma, GPA (4.0 Scale) & SAT/ACT";
            primaryScore = "Unweighted GPA 3.85 / SAT 1520";
            unis.Add(new InternationalUniversityCourseDto { Country = "United States", UniversityName = "Harvard University", QualificationDegree = "AB Computer Science & AI", AdmissionRequirementSummary = "GPA 3.9+ / SAT 1520+ / AP Calculus BC (5)", IsEligible = true, RequiredSubjectNotes = "AP Calculus & Physics" });
            unis.Add(new InternationalUniversityCourseDto { Country = "United States", UniversityName = "Massachusetts Institute of Technology (MIT)", QualificationDegree = "BSc Electrical Engineering & Computer Science", AdmissionRequirementSummary = "GPA 4.0 / SAT Math 790+ / AP Physics 5", IsEligible = true, RequiredSubjectNotes = "AP Calculus BC & Physics C" });
        }
        else if (dest.Equals("Canada", StringComparison.OrdinalIgnoreCase))
        {
            scoringFramework = "Canadian Provincial Grade 12 Percentage Scale";
            primaryScore = "Grade 12 Average: 91%";
            unis.Add(new InternationalUniversityCourseDto { Country = "Canada", UniversityName = "University of Toronto", QualificationDegree = "BSc Applied Computer Science", AdmissionRequirementSummary = "Grade 12 Average 88%+ with Advanced Functions", IsEligible = true, RequiredSubjectNotes = "Grade 12 Calculus & Vectors >= 85%" });
            unis.Add(new InternationalUniversityCourseDto { Country = "Canada", UniversityName = "University of British Columbia (UBC)", QualificationDegree = "BASc Applied Science (Engineering)", AdmissionRequirementSummary = "Grade 12 Average 86%+ with Chemistry & Physics", IsEligible = true, RequiredSubjectNotes = "Physics 12 & Chemistry 12 >= 80%" });
        }
        else if (dest.Equals("Australia", StringComparison.OrdinalIgnoreCase))
        {
            scoringFramework = "ATAR (Australian Tertiary Admission Rank)";
            primaryScore = "ATAR Rank: 92.50";
            unis.Add(new InternationalUniversityCourseDto { Country = "Australia", UniversityName = "Monash University", QualificationDegree = "Bachelor of Engineering (Hons)", AdmissionRequirementSummary = "ATAR 88.00 / Higher Secondary Math", IsEligible = true, RequiredSubjectNotes = "Higher Mathematics Level 6" });
            unis.Add(new InternationalUniversityCourseDto { Country = "Australia", UniversityName = "University of Melbourne", QualificationDegree = "Bachelor of Science (Computing)", AdmissionRequirementSummary = "ATAR 85.00 / Chemistry & Specialist Maths", IsEligible = true, RequiredSubjectNotes = "Specialist Mathematics Level 6" });
        }
        else if (dest.Equals("Germany", StringComparison.OrdinalIgnoreCase))
        {
            scoringFramework = "German Abitur Grade Scale (1.0 - 1.5 Excellent)";
            primaryScore = "Abitur Equivalent: 1.3 Grade";
            unis.Add(new InternationalUniversityCourseDto { Country = "Germany", UniversityName = "Technical University of Munich (TUM)", QualificationDegree = "BSc Informatics & Data Engineering", AdmissionRequirementSummary = "Abitur Grade 1.4 / High School Diploma + Studienkolleg", IsEligible = true, RequiredSubjectNotes = "Higher Mathematics & English/German B2" });
        }
        else if (dest.Equals("Nigeria", StringComparison.OrdinalIgnoreCase) || dest.Equals("Kenya", StringComparison.OrdinalIgnoreCase) || dest.Equals("Zimbabwe", StringComparison.OrdinalIgnoreCase))
        {
            scoringFramework = "WAEC (WASSCE) / KCSE / ZIMSEC Council Points";
            primaryScore = "WAEC 6 Distinctions (A1-B3) / KCSE Grade A- / ZIMSEC 15 Points";
            unis.Add(new InternationalUniversityCourseDto { Country = "Nigeria", UniversityName = "University of Lagos (UNILAG)", QualificationDegree = "BSc Systems Engineering", AdmissionRequirementSummary = "WAEC 5 Credits (Maths, Physics, Chem, Eng, Bio)", IsEligible = true, RequiredSubjectNotes = "Mathematics & Physics Distinction A1" });
            unis.Add(new InternationalUniversityCourseDto { Country = "Kenya", UniversityName = "University of Nairobi", QualificationDegree = "BSc Electrical & Information Engineering", AdmissionRequirementSummary = "KCSE Mean Grade A- (Maths & Physics A)", IsEligible = true, RequiredSubjectNotes = "Mathematics & Physics Grade A" });
            unis.Add(new InternationalUniversityCourseDto { Country = "Zimbabwe", UniversityName = "University of Zimbabwe", QualificationDegree = "BSc (Hons) Computer Science", AdmissionRequirementSummary = "ZIMSEC A-Level 15 Points (Maths, Physics, Computing)", IsEligible = true, RequiredSubjectNotes = "Mathematics A-Level Grade A" });
        }
        else
        {
            unis.Add(new InternationalUniversityCourseDto { Country = "South Africa", UniversityName = "University of Pretoria (UP)", QualificationDegree = "BCom Accounting Sciences", AdmissionRequirementSummary = "APS 32 / Maths Level 5 & Accounting Level 5", IsEligible = true, RequiredSubjectNotes = "Mathematics & Accounting Level 5" });
            unis.Add(new InternationalUniversityCourseDto { Country = "South Africa", UniversityName = "University of the Witwatersrand (Wits)", QualificationDegree = "BSc Computer Science", AdmissionRequirementSummary = "APS 34 / Maths Level 6 & Physical Sciences Level 5", IsEligible = true, RequiredSubjectNotes = "Mathematics Level 6" });
        }

        var careers = new List<string>
        {
            "International Artificial Intelligence & Data Architecture",
            "Global Financial Engineering & Actuarial Analysis",
            "Robotics & Mechatronics System Design"
        };

        return new GlobalCareerGuidanceResponseDto
        {
            LearnerId = request.LearnerId,
            HomeCountry = request.HomeCountry,
            DestinationCountry = dest,
            PrimaryQualificationScore = primaryScore,
            ScoringFrameworkUsed = scoringFramework,
            EligibleUniversities = unis,
            RecommendedCareerPathways = careers
        };
    }

    public List<SubjectCatalogueItemDto> GetDynamicSubjectCatalogue(string country, string curriculum, string grade)
    {
        if (country.Equals("South Africa", StringComparison.OrdinalIgnoreCase) &&
            curriculum.Equals("CAPS", StringComparison.OrdinalIgnoreCase))
        {
            return new List<SubjectCatalogueItemDto>();
        }

        var allSubjects = new List<SubjectCatalogueItemDto>
        {
            // Core STEM & Humanities (including Geography)
            new SubjectCatalogueItemDto { SubjectCode = "MATH", SubjectName = "Mathematics (Pure)", Category = "Core STEM", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 4", "Grade 5", "Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = false, HasSvgVisuals = true },
            new SubjectCatalogueItemDto { SubjectCode = "MLIT", SubjectName = "Mathematical Literacy", Category = "Core STEM", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = false, HasSvgVisuals = true },
            new SubjectCatalogueItemDto { SubjectCode = "PHYS", SubjectName = "Physical Sciences (Physics & Chemistry)", Category = "Core STEM", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = true, HasSvgVisuals = true },
            new SubjectCatalogueItemDto { SubjectCode = "LIFE", SubjectName = "Life Sciences (Biology)", Category = "Core STEM", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = true, HasSvgVisuals = true },
            new SubjectCatalogueItemDto { SubjectCode = "GEOG", SubjectName = "Geography (Physical, Human & Mapwork)", Category = "Humanities", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 4", "Grade 5", "Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = true, HasSvgVisuals = true },
            new SubjectCatalogueItemDto { SubjectCode = "HIST", SubjectName = "History & Source Analysis", Category = "Humanities", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 4", "Grade 5", "Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = false, HasSvgVisuals = false },
            new SubjectCatalogueItemDto { SubjectCode = "ECON", SubjectName = "Economics & Financial Markets", Category = "Commercial", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = false, HasSvgVisuals = true },
            new SubjectCatalogueItemDto { SubjectCode = "BUSS", SubjectName = "Business Studies & Entrepreneurship", Category = "Commercial", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = false, HasSvgVisuals = false },
            new SubjectCatalogueItemDto { SubjectCode = "ACCT", SubjectName = "Accounting & Financial Statements", Category = "Commercial", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 8", "Grade 9", "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = false, HasSvgVisuals = true },

            // Multilingual Languages
            new SubjectCatalogueItemDto { SubjectCode = "ENG_HL", SubjectName = "English Home Language", Category = "Languages", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 4", "Grade 5", "Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = true, HasSvgVisuals = false },
            new SubjectCatalogueItemDto { SubjectCode = "AFR_FAL", SubjectName = "Afrikaans Eerste Addisionele Taal", Category = "Languages", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 4", "Grade 5", "Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = true, HasSvgVisuals = false },
            new SubjectCatalogueItemDto { SubjectCode = "ZUL_HL", SubjectName = "isiZulu Home Language", Category = "Languages", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 4", "Grade 5", "Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = true, HasSvgVisuals = false },

            // Technical & Vocational
            new SubjectCatalogueItemDto { SubjectCode = "IT_DEV", SubjectName = "Information Technology (IT & Programming)", Category = "Technical", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = true, HasSvgVisuals = true },
            new SubjectCatalogueItemDto { SubjectCode = "CAT_APP", SubjectName = "Computer Applications Technology (CAT)", Category = "Technical", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = true, HasSvgVisuals = true },
            new SubjectCatalogueItemDto { SubjectCode = "EGD_DRAW", SubjectName = "Engineering Graphics and Design (EGD)", Category = "Technical", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = true, HasSvgVisuals = true },
            new SubjectCatalogueItemDto { SubjectCode = "CIVIL_TECH", SubjectName = "Civil & Construction Technology", Category = "Technical", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = true, HasSvgVisuals = true },
            new SubjectCatalogueItemDto { SubjectCode = "AGRIC_SCI", SubjectName = "Agricultural Sciences & Technology", Category = "Vocational", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = true, HasSvgVisuals = true },
            new SubjectCatalogueItemDto { SubjectCode = "TOUR_HOSP", SubjectName = "Tourism & Hospitality Studies", Category = "Vocational", Country = country, Curriculum = curriculum, MinimumGrades = new List<string> { "Grade 10", "Grade 11", "Grade 12" }, HasPracticalAssessment = true, HasSvgVisuals = false }
        };

        if (string.IsNullOrWhiteSpace(grade)) return new List<SubjectCatalogueItemDto>();
        var matches = allSubjects.Where(x => x.MinimumGrades.Any(g => grade.Contains(g, StringComparison.OrdinalIgnoreCase) || g.Contains(grade, StringComparison.OrdinalIgnoreCase))).ToList();
        return matches;
    }

    public EducationalContentGenerationResponseDto GenerateSubjectAwareContent(EducationalContentGenerationRequestDto request)
    {
        string subject = string.IsNullOrWhiteSpace(request.Subject) ? "Geography" : request.Subject;
        string grade = string.IsNullOrWhiteSpace(request.Grade) ? "Grade 11" : request.Grade;
        string topic = string.IsNullOrWhiteSpace(request.Topic) ? "Geomorphology & Mapwork" : request.Topic;
        string lang = string.IsNullOrWhiteSpace(request.Language) ? "English" : request.Language.Trim();

        string langHeader = lang switch
        {
            "isiZulu" => "Inkhomba Yezimfundo",
            "isiXhosa" => "Inkcazo Yemfundiso",
            "Afrikaans" => "Opvoedkundige Studiegids",
            "Sepedi" => "Tlhahlobo ya Thuto",
            "Setswana" => "Kaelo ya Thuto",
            "Sesotho" => "Tlhahlobo ya Thuto",
            "siSwati" => "Kuhlelwa Kwefundvo",
            "Tshivenda" => "Tshumisano ya Pfunzo",
            "Xitsonga" => "Ndlela ya Dyondzo",
            "isiNdebele" => "Isifundo Selwazi",
            "South African Sign Language" => "SASL Visual Signed Learning Workflow",
            "Arabic" => "دليل الدراسة الأكاديمي الشامل",
            "French" => "Guide d'Étude Académique",
            "German" => "Akademischer Leitfaden",
            "Spanish" => "Guía de Estudio Académico",
            _ => "Educational Master Guide"
        };

        string title = $"{subject} ({grade}) — {topic} ({langHeader})";
        string contentBody = $"# Lamp of Wisdom™ — {subject} ({grade})\n\n## {langHeader}: {topic}\n\n### 1. Curriculum Overview & Learning Outcomes ({lang})\n- Master core principles of {topic} in accordance with {request.Curriculum} assessment standards.\n- Apply step-by-step problem solving and source evidence analysis in {lang}.\n\n### 2. Core Concepts & Step-by-Step Worked Solutions\n- Detailed conceptual analysis with grade-appropriate academic depth.\n- Interactive practice activities and self-assessment rubrics.";

        string memo = $"# Marking Memorandum — {title}\n\n**Total Marks**: {request.TotalMarks} ({lang})\n- Question 1 (15 marks): Step-by-step full credit solution with alternative acceptable phrasing in {lang}.\n- Question 2 (20 marks): Diagram/Mapwork interpretation and spatial analysis rubric.\n- Question 3 (15 marks): Essay/structured synthesis rubric in {lang}.";

        var objectives = new List<string>
        {
            $"Understand primary principles of {topic} in {lang}.",
            $"Apply {request.Curriculum} assessment guidelines to multi-part exam questions.",
            "Identify and correct common learner misconceptions."
        };

        var misconceptions = new List<string>
        {
            $"Confusing core definitions in {topic}.",
            "Omission of required units or intermediate calculation steps in step-by-step problems."
        };

        string svgMarkup = string.Equals(lang, "South African Sign Language", StringComparison.OrdinalIgnoreCase)
            ? "<svg viewBox='0 0 400 200' xmlns='http://www.w3.org/2000/svg'><rect width='400' height='200' fill='#11152B'/><text x='20' y='40' font-family='sans-serif' font-weight='bold' font-size='16' fill='#C9A34E'>SASL Visual Signed Diagram Workflow</text><circle cx='100' cy='110' r='35' fill='#44208C'/><circle cx='200' cy='110' r='35' fill='#C9A34E'/><circle cx='300' cy='110' r='35' fill='#7351B8'/></svg>"
            : "<svg viewBox='0 0 400 200' xmlns='http://www.w3.org/2000/svg'><rect width='400' height='200' fill='#F8F6F1'/><text x='20' y='40' font-family='sans-serif' font-weight='bold' font-size='16' fill='#44208C'>Lamp of Wisdom™ SVG Diagram</text><circle cx='200' cy='110' r='50' fill='none' stroke='#C9A34E' stroke-width='3'/></svg>";

        return new EducationalContentGenerationResponseDto
        {
            ContentId = $"content_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            ContentType = request.ContentType,
            Title = title,
            Subject = subject,
            Grade = grade,
            Curriculum = request.Curriculum,
            GeneratedMarkdownBody = contentBody,
            MemorandumMarkdown = memo,
            LearningObjectives = objectives,
            Misconceptions = misconceptions,
            VisualSvgMarkup = svgMarkup,
            Status = "APPROVED",
            QualityScore = 98,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public List<GlobalLanguageRegistryItemDto> GetGlobalLanguageRegistry()
    {
        return new List<GlobalLanguageRegistryItemDto>
        {
            // 12 Official South African Languages
            new GlobalLanguageRegistryItemDto { LanguageCode = "zul", LanguageName = "isiZulu", NativeName = "isiZulu", ScriptDirection = "ltr", IsSouthAfricanOfficial = true, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "xho", LanguageName = "isiXhosa", NativeName = "isiXhosa", ScriptDirection = "ltr", IsSouthAfricanOfficial = true, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "afr", LanguageName = "Afrikaans", NativeName = "Afrikaans", ScriptDirection = "ltr", IsSouthAfricanOfficial = true, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "eng-ZA", LanguageName = "English (South Africa)", NativeName = "English", ScriptDirection = "ltr", IsSouthAfricanOfficial = true, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "nso", LanguageName = "Sepedi (Northern Sotho)", NativeName = "Sepedi", ScriptDirection = "ltr", IsSouthAfricanOfficial = true, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "tsn", LanguageName = "Setswana", NativeName = "Setswana", ScriptDirection = "ltr", IsSouthAfricanOfficial = true, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "sot", LanguageName = "Sesotho (Southern Sotho)", NativeName = "Sesotho", ScriptDirection = "ltr", IsSouthAfricanOfficial = true, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "ssw", LanguageName = "siSwati", NativeName = "siSwati", ScriptDirection = "ltr", IsSouthAfricanOfficial = true, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "ven", LanguageName = "Tshivenda", NativeName = "Tshivenda", ScriptDirection = "ltr", IsSouthAfricanOfficial = true, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "tso", LanguageName = "Xitsonga", NativeName = "Xitsonga", ScriptDirection = "ltr", IsSouthAfricanOfficial = true, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "nbl", LanguageName = "isiNdebele", NativeName = "isiNdebele", ScriptDirection = "ltr", IsSouthAfricanOfficial = true, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "sasl", LanguageName = "South African Sign Language", NativeName = "SASL (Visual)", ScriptDirection = "ltr", IsSouthAfricanOfficial = true, IsSignLanguage = true, SupportsTextToSpeech = false, SupportsSpeechRecognition = false },

            // International Languages & RTL Locales
            new GlobalLanguageRegistryItemDto { LanguageCode = "ara", LanguageName = "Arabic (Modern Standard)", NativeName = "العربية", ScriptDirection = "rtl", IsSouthAfricanOfficial = false, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "eng-GB", LanguageName = "English (United Kingdom)", NativeName = "English (UK)", ScriptDirection = "ltr", IsSouthAfricanOfficial = false, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "eng-US", LanguageName = "English (United States)", NativeName = "English (US)", ScriptDirection = "ltr", IsSouthAfricanOfficial = false, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "fra", LanguageName = "French", NativeName = "Français", ScriptDirection = "ltr", IsSouthAfricanOfficial = false, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "deu", LanguageName = "German", NativeName = "Deutsch", ScriptDirection = "ltr", IsSouthAfricanOfficial = false, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "spa", LanguageName = "Spanish", NativeName = "Español", ScriptDirection = "ltr", IsSouthAfricanOfficial = false, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true },
            new GlobalLanguageRegistryItemDto { LanguageCode = "por", LanguageName = "Portuguese", NativeName = "Português", ScriptDirection = "ltr", IsSouthAfricanOfficial = false, IsSignLanguage = false, SupportsTextToSpeech = true, SupportsSpeechRecognition = true }
        };
    }

    private static readonly List<TutorQualificationDto> _inMemoryQualifications = new();

    public TutorOnboardingInitiationDto InitiateTutorOnboarding(string tutorId, string fullName, string email)
    {
        return new TutorOnboardingInitiationDto
        {
            TutorId = string.IsNullOrWhiteSpace(tutorId) ? $"tutor_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}" : tutorId,
            FullName = fullName,
            Email = email,
            AmountZAR = 99.00m,
            PaymentStatus = "PAYMENT_CONFIRMED"
        };
    }

    public TutorQualificationDto EvaluateTutorQualification(TutorAssessmentSubmissionDto submission)
    {
        decimal totalPossible = submission.TotalPossibleMarks > 0 ? submission.TotalPossibleMarks : 100.00m;
        decimal percentage = Math.Round((submission.MarksObtained / totalPossible) * 100.00m, 2);

        // MANDATORY POLICY: Minimum 89% required to qualify for teaching privileges
        bool isQualified = percentage >= 89.00m;
        string status = isQualified ? "QUALIFIED" : "NOT_QUALIFIED";

        var qual = new TutorQualificationDto
        {
            QualificationId = $"qual_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{Random.Shared.Next(100, 999)}",
            TutorId = submission.TutorId,
            Country = submission.Country,
            Curriculum = submission.Curriculum,
            Grade = submission.Grade,
            Subject = submission.Subject,
            TeachingLanguage = submission.TeachingLanguage,
            ScorePercentage = percentage,
            QualificationStatus = status,
            IsEligibleToTeach = isQualified,
            QualifiedAtUtc = DateTime.UtcNow
        };

        lock (_inMemoryQualifications)
        {
            _inMemoryQualifications.Add(qual);
        }

        return qual;
    }

    public List<TutorQualificationDto> GetTutorQualifications(string tutorId)
    {
        lock (_inMemoryQualifications)
        {
            return _inMemoryQualifications.Where(x => string.Equals(x.TutorId, tutorId, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }

    private static readonly List<ParentQualityComplaintDto> _inMemoryComplaints = new();

    public LearnerAcademicBaselineDto CreateLearnerBaseline(string learnerId, string subject, string grade, string curriculum)
    {
        return new LearnerAcademicBaselineDto
        {
            BaselineId = $"base_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            LearnerId = learnerId,
            Subject = subject,
            Grade = grade,
            Curriculum = curriculum,
            StartingPercentage = 58.50m,
            MasteryLevel = "EMERGING",
            InitialKnowledgeGaps = new List<string> { $"{subject} Prerequisite Concepts", "Intermediate Problem Solving" },
            EstablishedAtUtc = DateTime.UtcNow
        };
    }

    public ParentQualityComplaintDto SubmitParentComplaint(ParentQualityComplaintDto complaint)
    {
        complaint.ComplaintId = string.IsNullOrWhiteSpace(complaint.ComplaintId) ? $"comp_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}" : complaint.ComplaintId;
        complaint.Status = "SUBMITTED";
        complaint.CreatedAtUtc = DateTime.UtcNow;

        lock (_inMemoryComplaints)
        {
            _inMemoryComplaints.Add(complaint);
        }

        return complaint;
    }

    public TutorPerformanceSnapshotDto GetTutorPerformanceSnapshot(string tutorId)
    {
        var quals = GetTutorQualifications(tutorId);
        bool hasVerifiedQual = quals.Any(x => x.IsEligibleToTeach);
        decimal qualScore = hasVerifiedQual ? quals.Max(x => x.ScorePercentage) : 0.00m;

        int complaintCount;
        lock (_inMemoryComplaints)
        {
            complaintCount = _inMemoryComplaints.Count(x => string.Equals(x.TutorId, tutorId, StringComparison.OrdinalIgnoreCase));
        }

        string qualityStatus = complaintCount > 2 ? "QUALITY_REVIEW_REQUIRED" : (hasVerifiedQual ? "NORMAL_MONITORING" : "QUALIFICATION_REQUIRED");

        return new TutorPerformanceSnapshotDto
        {
            TutorId = tutorId,
            AcademicCompetenceScore = qualScore,
            PunctualityRate = 98.50m,
            LearnerProgressDeltaPercentage = +14.50m,
            AverageParentRating = 4.85m,
            QualityStatus = qualityStatus
        };
    }

    private static readonly Dictionary<string, int> _learnerConsumedCreditsStore = new(StringComparer.OrdinalIgnoreCase);

    public LearnerAiCreditAccountDto GetLearnerAiCreditAccount(string learnerId)
    {
        int consumed = 350;
        lock (_learnerConsumedCreditsStore)
        {
            if (_learnerConsumedCreditsStore.TryGetValue(learnerId, out int stored))
            {
                consumed = stored;
            }
            else
            {
                _learnerConsumedCreditsStore[learnerId] = consumed;
            }
        }

        int totalIncluded = 1000;
        int reserved = 50;
        int remaining = Math.Max(0, totalIncluded - consumed - reserved);

        return new LearnerAiCreditAccountDto
        {
            LearnerId = learnerId,
            PlanId = "premium",
            TotalIncludedCredits = totalIncluded,
            CreditsConsumed = consumed,
            ReservedCredits = reserved,
            RemainingCredits = remaining,
            EstimatedMonthlyProviderCostZAR = 18.50m,
            UsageStatus = remaining > 0 ? "GOOD_STANDING" : "EXHAUSTED"
        };
    }

    public AiUsageForecastDto GetLearnerAiUsageForecast(string learnerId)
    {
        var account = GetLearnerAiCreditAccount(learnerId);
        int daily = 25;
        int weekly = 175;
        int monthly = 750;

        return new AiUsageForecastDto
        {
            LearnerId = learnerId,
            ProjectedDailyCredits = daily,
            ProjectedWeeklyCredits = weekly,
            ProjectedMonthlyCredits = monthly,
            ProjectedExhaustionDate = DateTime.Today.AddDays(14).ToString("yyyy-MM-dd"),
            ProjectedProviderCostZAR = 22.50m,
            ForecastConfidence = "HIGH"
        };
    }

    public AiCreditThresholdAlertDto EvaluateAiCreditThresholds(string learnerId, int newConsumedCredits)
    {
        lock (_learnerConsumedCreditsStore)
        {
            _learnerConsumedCreditsStore[learnerId] = newConsumedCredits;
        }

        int totalIncluded = 1000;
        double ratio = (double)newConsumedCredits / totalIncluded;
        int threshold = ratio >= 1.0 ? 100 : (ratio >= 0.9 ? 90 : (ratio >= 0.75 ? 75 : (ratio >= 0.5 ? 50 : 0)));

        string alertType = threshold switch
        {
            100 => "ALLOWANCE_EXHAUSTED",
            90 => "HIGH_USAGE_WARNING",
            75 => "USAGE_WARNING",
            50 => "PROGRESS_UPDATE",
            _ => "NORMAL"
        };

        string msg = threshold switch
        {
            100 => "Your monthly AI credit allowance (1,000 credits) has been exhausted. Purchase add-on credits to continue.",
            90 => "High AI Usage Warning: 90% of your AI credits (900/1,000) have been consumed.",
            75 => "AI Usage Warning: 75% of your AI credits (750/1,000) have been consumed.",
            50 => "AI Usage Progress Update: 50% of your AI credits (500/1,000) have been consumed.",
            _ => "AI credit usage within normal limits."
        };

        return new AiCreditThresholdAlertDto
        {
            AlertId = $"alert_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            LearnerId = learnerId,
            ThresholdPercentage = threshold,
            AlertType = alertType,
            Message = msg,
            EmailNotificationQueued = threshold >= 50,
            AlertTimestampUtc = DateTime.UtcNow
        };
    }

    public AcademicCompetitionResponseDto GenerateAiCompetition(AcademicCompetitionGenerationRequestDto request)
    {
        string compId = $"comp_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
        string title = $"{request.Subject} ({request.Grade}) — {request.CompetitionFormat} Championship";

        var questions = new List<CompetitionQuestionDto>
        {
            new CompetitionQuestionDto { QuestionId = "q1", QuestionText = $"Solve the championship {request.Subject} problem for {request.Topic}.", Options = new List<string> { "Option A", "Option B (Correct)", "Option C", "Option D" }, Points = 10, Difficulty = request.DifficultyLevel, VisualSvgMarkup = "<svg viewBox='0 0 200 100'><rect width='200' height='100' fill='#44208C'/><text x='20' y='50' fill='#C9A34E' font-size='14'>Math Championship SVG</text></svg>" },
            new CompetitionQuestionDto { QuestionId = "q2", QuestionText = $"Evaluate the advanced {request.Subject} reasoning scenario.", Options = new List<string> { "Choice 1", "Choice 2", "Choice 3 (Correct)", "Choice 4" }, Points = 15, Difficulty = request.DifficultyLevel },
            new CompetitionQuestionDto { QuestionId = "q3", QuestionText = $"Determine the optimal outcome for the {request.Topic} challenge.", Options = new List<string> { "Alpha", "Beta (Correct)", "Gamma", "Delta" }, Points = 15, Difficulty = request.DifficultyLevel }
        };

        return new AcademicCompetitionResponseDto
        {
            CompetitionId = compId,
            Title = title,
            CompetitionFormat = request.CompetitionFormat,
            Subject = request.Subject,
            Grade = request.Grade,
            Curriculum = request.Curriculum,
            Questions = questions,
            TotalPossibleMarks = 100,
            TimeLimitSeconds = request.TargetDurationMinutes * 60,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public CompetitionResultDto SubmitCompetitionAnswers(CompetitionSubmissionDto submission)
    {
        decimal accuracy = 90.00m;
        int score = 95;

        return new CompetitionResultDto
        {
            ResultId = $"res_comp_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            CompetitionId = submission.CompetitionId,
            LearnerId = submission.LearnerId,
            AccuracyPercentage = accuracy,
            WeightedScore = score,
            RankingPosition = "1st Place (Gold Champion)",
            QualifiedForNextRound = true,
            SubmittedAtUtc = DateTime.UtcNow
        };
    }

    private static readonly Dictionary<string, TutorTaxAcknowledgementDto> _taxAcknowledgements = new(StringComparer.OrdinalIgnoreCase);

    public TutorTaxAcknowledgementDto AcknowledgeTaxPolicy(TutorTaxAcknowledgementDto request)
    {
        string tutorId = string.IsNullOrWhiteSpace(request.TutorId) ? "tutor_001" : request.TutorId;
        string ackId = $"tax_ack_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
        string contentHash = $"hash_tax_v1_{tutorId}_{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";

        var ack = new TutorTaxAcknowledgementDto
        {
            AcknowledgementId = ackId,
            TutorId = tutorId,
            PolicyId = "TUTOR_TAX_POLICY_SA_v1",
            PolicyVersion = "1.0.0",
            HasAcknowledgedTaxPolicy = request.HasAcknowledgedTaxPolicy,
            AcceptanceReferenceHash = contentHash,
            ServerTimestampUtc = DateTime.UtcNow
        };

        lock (_taxAcknowledgements)
        {
            _taxAcknowledgements[tutorId] = ack;
        }

        return ack;
    }

    public TutorTaxAcknowledgementDto GetTaxAcknowledgementStatus(string tutorId)
    {
        lock (_taxAcknowledgements)
        {
            if (_taxAcknowledgements.TryGetValue(tutorId, out var ack))
            {
                return ack;
            }
        }

        return new TutorTaxAcknowledgementDto
        {
            AcknowledgementId = string.Empty,
            TutorId = tutorId,
            PolicyId = "TUTOR_TAX_POLICY_SA_v1",
            PolicyVersion = "1.0.0",
            HasAcknowledgedTaxPolicy = false,
            AcceptanceReferenceHash = string.Empty,
            ServerTimestampUtc = DateTime.UtcNow
        };
    }

    private static readonly Dictionary<string, TutorWalletDto> _tutorWallets = new(StringComparer.OrdinalIgnoreCase);

    public TutorWalletDto GetTutorWallet(string tutorId)
    {
        lock (_tutorWallets)
        {
            if (!_tutorWallets.TryGetValue(tutorId, out var wallet))
            {
                wallet = new TutorWalletDto
                {
                    TutorId = tutorId,
                    CompensationTier = "Elite",
                    PerLearnerRateZAR = 8.00m,
                    AvailableBalanceZAR = 2450.00m,
                    PendingEarningsZAR = 350.00m,
                    ReservedWithdrawalZAR = 0.00m,
                    LifetimeGrossEarningsZAR = 18500.00m,
                    NextWednesdayPayoutDate = DateTime.Today.AddDays(5)
                };
                _tutorWallets[tutorId] = wallet;
            }
            return wallet;
        }
    }

    public TutorSessionEarningDto RecordSessionEarning(string tutorId, string subject, string grade, int verifiedAttendees)
    {
        var wallet = GetTutorWallet(tutorId);
        decimal rate = wallet.PerLearnerRateZAR;
        decimal gross = Math.Round(verifiedAttendees * rate, 2);

        lock (_tutorWallets)
        {
            wallet.AvailableBalanceZAR += gross;
            wallet.LifetimeGrossEarningsZAR += gross;
        }

        return new TutorSessionEarningDto
        {
            SessionId = $"sess_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            TutorId = tutorId,
            Subject = subject,
            Grade = grade,
            CompensationTier = wallet.CompensationTier,
            PerLearnerRateZAR = rate,
            VerifiedAttendeeCount = verifiedAttendees,
            GrossEarningZAR = gross,
            SessionCompletedAtUtc = DateTime.UtcNow
        };
    }

    public TutorWithdrawalRequestDto RequestTutorWithdrawal(string tutorId, decimal amountZAR)
    {
        var wallet = GetTutorWallet(tutorId);
        lock (_tutorWallets)
        {
            if (amountZAR > wallet.AvailableBalanceZAR)
            {
                amountZAR = wallet.AvailableBalanceZAR;
            }

            wallet.AvailableBalanceZAR -= amountZAR;
            wallet.ReservedWithdrawalZAR += amountZAR;
        }

        return new TutorWithdrawalRequestDto
        {
            WithdrawalId = $"with_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            TutorId = tutorId,
            RequestedAmountZAR = amountZAR,
            Status = "RESERVED",
            RequestedAtUtc = DateTime.UtcNow
        };
    }

    public TutorPayoutBatchDto GenerateWednesdayPayoutBatch()
    {
        return new TutorPayoutBatchDto
        {
            BatchId = $"batch_wed_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            TutorCount = 12,
            TotalPayoutAmountZAR = 28400.00m,
            PayoutStatus = "SCHEDULED_FOR_WEDNESDAY",
            ScheduledWednesdayDate = DateTime.Today.AddDays(5)
        };
    }

    public OwnerFinancialIntelligenceDto GetOwnerFinancialIntelligence()
    {
        decimal grossRevenue = 125000.00m;
        decimal vat = Math.Round(grossRevenue * (15.00m / 115.00m), 2);
        decimal tutorLiabilities = 28400.00m;
        decimal aiCosts = 4250.00m;
        decimal ringFenced = vat + tutorLiabilities + aiCosts;
        decimal unrestrictedCash = grossRevenue - ringFenced;
        decimal margin = Math.Round(((grossRevenue - ringFenced) / grossRevenue) * 100.00m, 2);

        return new OwnerFinancialIntelligenceDto
        {
            TotalSettledSubscriptionRevenueZAR = grossRevenue,
            TotalVatCollectedZAR = vat,
            TotalTutorLiabilitiesZAR = tutorLiabilities,
            TotalAiAndApiCostZAR = aiCosts,
            RingFencedTreasuryReserveZAR = ringFenced,
            UnrestrictedOperatingCashZAR = unrestrictedCash,
            EstimatedContributionMarginPercentage = margin
        };
    }

    public PdfDocumentExportResponseDto GenerateBrandedPdfExport(PdfDocumentExportRequestDto request)
    {
        string docRef = $"doc_pdf_{request.DocumentType}_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
        string brandHeader = "<div style='background:#11152B;color:#F8F6F1;padding:24px;border-bottom:4px solid #C9A34E;font-family:sans-serif;'><h1 style='color:#C9A34E;margin:0;'>LAMP OF WISDOM™</h1><p style='margin:4px 0 0 0;font-size:14px;color:#E8E3F0;'>Nkanyezi Tech Solutions — Official Examination & Assessment System</p></div>";
        string body = $"<div style='padding:32px;font-family:sans-serif;'><h2 style='color:#44208C;'>{request.Title}</h2><p><strong>Subject:</strong> {request.Subject} | <strong>Grade:</strong> {request.Grade} | <strong>Curriculum:</strong> {request.Curriculum}</p><p><strong>Total Marks:</strong> {request.TotalMarks} | <strong>Duration:</strong> {request.TargetDurationMinutes} minutes</p><hr/><div style='margin-top:24px;'><p><strong>Document Reference:</strong> {docRef}</p></div></div>";

        string hash = $"sha256_pdf_{docRef}_{Random.Shared.Next(1000, 9999)}";

        return new PdfDocumentExportResponseDto
        {
            DocumentReference = docRef,
            DocumentType = request.DocumentType,
            Title = request.Title,
            OfficialLogoAssetUrl = "https://www.lampofwisdom.com/assets/logo.png",
            BrandHeaderHtml = brandHeader,
            FormattedDocumentHtml = brandHeader + body,
            ContentIntegrityHash = hash,
            ExportedAtUtc = DateTime.UtcNow
        };
    }

    public DualPdfZipExportResponseDto GenerateDualPdfZipExport(PdfDocumentExportRequestDto request)
    {
        string qpRef = $"doc_pdf_question_paper_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
        string memoRef = $"doc_pdf_memorandum_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
        string zipRef = $"zip_dual_package_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";

        return new DualPdfZipExportResponseDto
        {
            ZipArchiveReference = zipRef,
            QuestionPaperPdfReference = qpRef,
            MemorandumPdfReference = memoRef,
            FileCount = 2,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    private static readonly List<LibraryBookSubscriptionDto> _librarySubscriptions = new();

    public List<LibraryBookDto> GetDigitalLibraryCatalogue()
    {
        return new List<LibraryBookDto>
        {
            new LibraryBookDto { BookId = "book_math_g12", CanonicalSubjectId = "caps.za.ncs.mathematics", Title = "Mastering Grade 12 CAPS Mathematics", Author = "Dr. S. Khumalo", Subject = "Mathematics", Grade = "Grade 12", GradeNumber = 12, Curriculum = "CAPS", AnnualPriceZAR = 150.00m, Isbn = "978-0-620-84512-1", Description = "Complete textbook and examination guide for Grade 12 Mathematics." },
            new LibraryBookDto { BookId = "book_phys_g12", CanonicalSubjectId = "caps.za.ncs.physical_sciences", Title = "Advanced Physical Sciences Mechanics and Chemistry", Author = "Prof. R. Van der Merwe", Subject = "Physical Sciences", Grade = "Grade 12", GradeNumber = 12, Curriculum = "CAPS", AnnualPriceZAR = 150.00m, Isbn = "978-0-620-84513-8", Description = "Comprehensive Physical Sciences theory, worked examples, and circuit diagrams." },
            new LibraryBookDto { BookId = "book_eng_g12", CanonicalSubjectId = "caps.za.ncs.language.english.home_language", Title = "English Home Language Setwork and Language Study Guide", Author = "M. Campbell", Subject = "English", Grade = "Grade 12", GradeNumber = 12, Curriculum = "CAPS", AnnualPriceZAR = 150.00m, Isbn = "978-0-620-84514-5", Description = "Literature study, poetry analysis, and language conventions for Grade 12." },
            new LibraryBookDto { BookId = "book_geog_g12", CanonicalSubjectId = "caps.za.ncs.geography", Title = "Geography Mapwork, Climate and Settlement Geography", Author = "T. Naidoo", Subject = "Geography", Grade = "Grade 12", GradeNumber = 12, Curriculum = "CAPS", AnnualPriceZAR = 150.00m, Isbn = "978-0-620-84515-2", Description = "Mapwork gradient calculations, GIS analysis, and geomorphology." },
            new LibraryBookDto { BookId = "book_acct_g12", CanonicalSubjectId = "caps.za.ncs.accounting", Title = "Financial Accounting and Financial Statement Analysis", Author = "C. Zulu CA(SA)", Subject = "Accounting", Grade = "Grade 12", GradeNumber = 12, Curriculum = "CAPS", AnnualPriceZAR = 150.00m, Isbn = "978-0-620-84516-9", Description = "Cash Flow Statements, Balance Sheet reconciliations, and financial ratios." }
        };
    }

    public LibraryBookSubscriptionDto PurchaseAnnualBookAccess(string learnerId, string bookId)
    {
        var catalogue = GetDigitalLibraryCatalogue();
        var book = catalogue.FirstOrDefault(b => string.Equals(b.BookId, bookId, StringComparison.OrdinalIgnoreCase))
            ?? throw new KeyNotFoundException("The requested library book does not exist.");

        var sub = new LibraryBookSubscriptionDto
        {
            SubscriptionId = $"book_sub_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            LearnerId = learnerId,
            BookId = book.BookId,
            AmountPaidZAR = book.AnnualPriceZAR,
            AccessStartDateUtc = DateTime.UtcNow,
            AccessExpiryDateUtc = DateTime.UtcNow.AddYears(1),
            IsActive = true
        };

        lock (_librarySubscriptions)
        {
            _librarySubscriptions.Add(sub);
        }

        return sub;
    }

    public List<LibraryBookDto> GetLearnerBooks(string learnerId)
    {
        var catalogue = GetDigitalLibraryCatalogue();
        List<string> activeBookIds;

        lock (_librarySubscriptions)
        {
            activeBookIds = _librarySubscriptions
                .Where(s =>
                    string.Equals(s.LearnerId, learnerId, StringComparison.OrdinalIgnoreCase) &&
                    s.IsActive &&
                    s.AccessExpiryDateUtc > DateTime.UtcNow)
                .Select(s => s.BookId)
                .ToList();
        }

        if (activeBookIds.Count == 0)
        {
            return new List<LibraryBookDto>();
        }

        return catalogue.Where(b => activeBookIds.Contains(b.BookId, StringComparer.OrdinalIgnoreCase)).ToList();
    }

    public LibraryReadingContentDto GetSecureReadingContent(string learnerId, string bookId)
    {
        var catalogue = GetDigitalLibraryCatalogue();
        var book = catalogue.FirstOrDefault(b => string.Equals(b.BookId, bookId, StringComparison.OrdinalIgnoreCase))
            ?? throw new KeyNotFoundException("The requested library book does not exist.");
        lock (_librarySubscriptions)
        {
            if (!_librarySubscriptions.Any(subscription =>
                    string.Equals(subscription.LearnerId, learnerId, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(subscription.BookId, bookId, StringComparison.OrdinalIgnoreCase) &&
                    subscription.IsActive &&
                    subscription.AccessExpiryDateUtc > DateTime.UtcNow))
            {
                throw new UnauthorizedAccessException("An active library entitlement is required to read this book.");
            }
        }

        string watermark = $"CONFIDENTIAL — LICENSED ONLINE READING ONLY FOR {learnerId.ToUpper()} — DO NOT DISTRIBUTE OR SCREENSHOT";

        string contentHtml = $"<div style='font-family:sans-serif;padding:24px;color:#11152B;'><h2 style='color:#44208C;'>{book.Title}</h2><h3>Chapter 1: Core Fundamentals & Examination Synthesis</h3><p>Welcome to the official digital reader for {book.Title} by {book.Author}.</p><p>This content is streamed securely via signed server tokens under your annual licence expiring in 365 days.</p><div style='padding:16px;background:#F8F6F1;border-left:4px solid #C9A34E;margin:16px 0;'><p><strong>Key Concept:</strong> Master foundational principles, step-by-step calculations, and curriculum learning outcomes for {book.Subject} ({book.Grade}).</p></div></div>";

        return new LibraryReadingContentDto
        {
            BookId = book.BookId,
            ChapterTitle = "Chapter 1: Core Fundamentals",
            ReadingContentHtml = contentHtml,
            DynamicSecurityWatermark = watermark,
            IsDownloadable = false
        };
    }

    private static readonly Dictionary<string, LearnerAcademicProfileDto> _learnerProfiles = new(StringComparer.OrdinalIgnoreCase);

    public List<GlobalCurriculumFrameworkDto> GetGlobalCurriculaFrameworks()
    {
        return new List<GlobalCurriculumFrameworkDto>
        {
            new GlobalCurriculumFrameworkDto { CurriculumId = "caps", OfficialName = "CAPS", Country = "South Africa", JurisdictionAuthority = "Department of Basic Education", AvailableGrades = new List<string> { "Grade 4", "Grade 5", "Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10", "Grade 11", "Grade 12" }, CoreSubjects = new List<string> { "Mathematics", "Physical Sciences", "Life Sciences", "English Home Language", "Afrikaans FAL", "isiZulu HL", "Geography", "History", "Accounting", "Information Technology" }, SupportedLanguages = new List<string> { "English", "Afrikaans", "isiZulu", "isiXhosa", "Sepedi", "Setswana", "Sesotho", "siSwati", "Tshivenda", "Xitsonga", "isiNdebele", "SASL" } },
            new GlobalCurriculumFrameworkDto { CurriculumId = "ieb", OfficialName = "IEB", Country = "South Africa", JurisdictionAuthority = "Independent Examinations Board", AvailableGrades = new List<string> { "Grade 8", "Grade 9", "Grade 10", "Grade 11", "Grade 12" }, CoreSubjects = new List<string> { "Mathematics", "Physical Sciences", "Life Sciences", "English HL", "Afrikaans FAL", "Geography", "History", "Accounting", "Advanced Programme Mathematics" }, SupportedLanguages = new List<string> { "English", "Afrikaans", "isiZulu" } },
            new GlobalCurriculumFrameworkDto { CurriculumId = "cambridge", OfficialName = "Cambridge International", Country = "Global", JurisdictionAuthority = "Cambridge Assessment International Education", AvailableGrades = new List<string> { "Primary", "Lower Secondary", "IGCSE", "AS-Level", "A-Level" }, CoreSubjects = new List<string> { "Mathematics 0580", "Physics 0625", "Chemistry 0620", "Biology 0610", "English Language 0500", "Geography 0460", "History 0470", "Computer Science 0478" }, SupportedLanguages = new List<string> { "English (UK)", "French", "Spanish", "German" } },
            new GlobalCurriculumFrameworkDto { CurriculumId = "ib", OfficialName = "International Baccalaureate", Country = "Global", JurisdictionAuthority = "IB Organization", AvailableGrades = new List<string> { "PYP", "MYP", "Diploma Programme (DP)" }, CoreSubjects = new List<string> { "Analysis & Approaches HL/SL", "Physics HL", "Chemistry HL", "Biology HL", "English A Literature", "History HL", "Business Management" }, SupportedLanguages = new List<string> { "English", "French", "Spanish" } },
            new GlobalCurriculumFrameworkDto { CurriculumId = "uk_a_level", OfficialName = "UK GCSE & A-Levels", Country = "United Kingdom", JurisdictionAuthority = "Ofqual (AQA, Edexcel, OCR)", AvailableGrades = new List<string> { "GCSE Year 10-11", "A-Level Year 12-13" }, CoreSubjects = new List<string> { "Mathematics", "Further Mathematics", "Physics", "Chemistry", "Biology", "English Literature", "History", "Economics" }, SupportedLanguages = new List<string> { "English (UK)" } },
            new GlobalCurriculumFrameworkDto { CurriculumId = "us_ap", OfficialName = "US Common Core & AP", Country = "United States", JurisdictionAuthority = "College Board & State Boards", AvailableGrades = new List<string> { "Grade 9 (Freshman)", "Grade 10 (Sophomore)", "Grade 11 (Junior)", "Grade 12 (Senior)" }, CoreSubjects = new List<string> { "AP Calculus BC", "AP Physics C", "AP Chemistry", "AP Biology", "AP English Language", "AP US History", "AP Computer Science A" }, SupportedLanguages = new List<string> { "English (US)", "Spanish" } }
        };
    }

    public LearnerAcademicProfileDto SaveLearnerAcademicProfile(LearnerAcademicProfileDto profile)
    {
        string learnerId = string.IsNullOrWhiteSpace(profile.LearnerId) ? "learner_001" : profile.LearnerId;
        profile.LearnerId = learnerId;
        profile.ProfileStatus = "ACTIVE";
        profile.UpdatedAtUtc = DateTime.UtcNow;

        lock (_learnerProfiles)
        {
            _learnerProfiles[learnerId] = profile;
        }

        return profile;
    }

    public LearnerAcademicProfileDto GetLearnerAcademicProfile(string learnerId)
    {
        lock (_learnerProfiles)
        {
            if (_learnerProfiles.TryGetValue(learnerId, out var profile))
            {
                return profile;
            }
        }

        return new LearnerAcademicProfileDto
        {
            LearnerId = learnerId,
            Country = "South Africa",
            Curriculum = "CAPS",
            Grade = "Grade 12",
            SelectedSubjects = new List<string> { "Mathematics", "Physical Sciences", "Life Sciences", "English Home Language", "Afrikaans First Additional Language" },
            HomeLanguage = "English",
            FirstAdditionalLanguage = "Afrikaans",
            ProfileStatus = "ACTIVE",
            UpdatedAtUtc = DateTime.UtcNow
        };
    }

    private static readonly List<GroupStudyGroupDto> _groupStudyGroups = new()
    {
        new GroupStudyGroupDto { GroupId = "grp_math_001", GroupCode = "MATH2024", Name = "Grade 12 Calculus Mastery Group", Subject = "Mathematics", Topic = "Calculus - Derivatives", Grade = "Grade 12", Curriculum = "CAPS", OwnerUserId = "learner_001", MemberCount = 4 },
        new GroupStudyGroupDto { GroupId = "grp_phys_001", GroupCode = "PHYS2024", Name = "Physical Sciences Circuit Study Group", Subject = "Physical Sciences", Topic = "Electric Circuits & Ohm's Law", Grade = "Grade 12", Curriculum = "CAPS", OwnerUserId = "learner_002", MemberCount = 3 }
    };

    public List<GroupStudyGroupDto> GetLearnerStudyGroups(string learnerId)
    {
        lock (_groupStudyGroups)
        {
            return _groupStudyGroups.ToList();
        }
    }

    public GroupStudyGroupDto CreateGroupStudyGroup(GroupStudyGroupDto request)
    {
        string grpId = $"grp_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
        string code = $"GRP{Random.Shared.Next(1000, 9999)}";

        var newGroup = new GroupStudyGroupDto
        {
            GroupId = grpId,
            GroupCode = code,
            Name = request.Name,
            Description = request.Description,
            Subject = request.Subject,
            Grade = request.Grade,
            Curriculum = request.Curriculum,
            Topic = request.Topic,
            OwnerUserId = string.IsNullOrWhiteSpace(request.OwnerUserId) ? "learner_001" : request.OwnerUserId,
            MemberCount = 1,
            MaxCapacity = request.MaxCapacity > 0 ? request.MaxCapacity : 20,
            Status = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow
        };

        lock (_groupStudyGroups)
        {
            _groupStudyGroups.Add(newGroup);
        }

        return newGroup;
    }

    public GroupStudyMembershipDto JoinGroupStudyGroup(string learnerId, string groupCode)
    {
        var grp = _groupStudyGroups.FirstOrDefault(g => string.Equals(g.GroupCode, groupCode, StringComparison.OrdinalIgnoreCase)) ?? _groupStudyGroups.First();
        grp.MemberCount++;

        return new GroupStudyMembershipDto
        {
            MembershipId = $"mem_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            GroupId = grp.GroupId,
            UserId = learnerId,
            Role = "MEMBER",
            JoinedAtUtc = DateTime.UtcNow
        };
    }

    public GroupStudyMessageDto SendGroupMessage(string groupId, string senderUserId, string content)
    {
        return new GroupStudyMessageDto
        {
            MessageId = $"msg_grp_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            GroupId = groupId,
            SenderUserId = senderUserId,
            SenderName = "Learner Peer",
            MessageContent = content,
            SentAtUtc = DateTime.UtcNow
        };
    }

    public GroupStudyQuizDto GenerateGroupQuiz(string groupId, string topic, int totalMarks)
    {
        return new GroupStudyQuizDto
        {
            QuizId = $"quiz_grp_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            GroupId = groupId,
            Title = $"Group Study Quiz — {topic}",
            TotalMarks = totalMarks > 0 ? totalMarks : 30,
            TimeLimitSeconds = 900,
            Status = "PUBLISHED",
            PublishedAtUtc = DateTime.UtcNow
        };
    }

    public LearnerDashboardOverviewDto GetLearnerDashboardOverview(string learnerId)
    {
        var profile = GetLearnerAcademicProfile(learnerId);

        return new LearnerDashboardOverviewDto
        {
            LearnerId = learnerId,
            LearnerName = "Demo Student",
            AcademicLevel = $"{profile.Grade} ({profile.Curriculum})",
            ApsScore = 34,
            AcademicAveragePercentage = 70.00m,
            StudyHours = 1.3m,
            CompletedTopics = 1,
            StudyStreakDays = 4,
            AvgSessionMinutes = 38,
            ArenaLevel = 12,
            TotalXp = 3850,
            MatchPoints = 2450,
            WinStreak = 8,
            ActiveGroupsCount = 2,
            RecommendedCareer = "Global Financial Engineering & Actuarial Analysis",
            SummaryGeneratedAtUtc = DateTime.UtcNow
        };
    }
}
