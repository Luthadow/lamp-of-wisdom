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
        if (submission.SubjectResults == null || submission.SubjectResults.Count == 0)
        {
            // Default baseline results
            submission.SubjectResults = new List<LearnerSubjectResultDto>
            {
                new LearnerSubjectResultDto { SubjectName = "Mathematics", MarkPercentage = 62.0m, AchievementLevel = "Level 5", IdentifiedWeaknesses = "Functions & Differential Calculus" },
                new LearnerSubjectResultDto { SubjectName = "Physical Sciences", MarkPercentage = 58.0m, AchievementLevel = "Level 4", IdentifiedWeaknesses = "Stoichiometry & Newton's Laws" },
                new LearnerSubjectResultDto { SubjectName = "English Home Language", MarkPercentage = 78.0m, AchievementLevel = "Level 6", Strengths = "Essay Writing & Shakespeare" },
                new LearnerSubjectResultDto { SubjectName = "Life Sciences", MarkPercentage = 71.0m, AchievementLevel = "Level 6", Strengths = "Genetics & DNA Replication" }
            };
        }

        var avg = submission.SubjectResults.Average(x => x.MarkPercentage);
        var strongest = submission.SubjectResults.OrderByDescending(x => x.MarkPercentage).Take(2).Select(x => x.SubjectName).ToList();
        var priority = submission.SubjectResults.OrderBy(x => x.MarkPercentage).Take(2).Select(x => x.SubjectName).ToList();

        var topicsToRevise = new List<string>
        {
            "Mathematics: Grade 11 Functions & Trigonometry",
            "Physical Sciences: Stoichiometry & Organic Chemistry",
            "Exam Paper Practice: 2024 November CAPS Past Papers"
        };

        return new AcademicDiagnosticReportDto
        {
            LearnerId = submission.LearnerId,
            OverallAveragePercentage = Math.Round(avg, 1),
            OverallStatus = avg >= 60.0m ? "EXCELLENT_PROGRESS" : "INTERVENTION_RECOMMENDED",
            StrongestSubjects = strongest,
            PriorityInterventionSubjects = priority,
            RecommendedTopicsToRevise = topicsToRevise,
            RecommendedWeeklyStudyHours = avg < 60m ? "16 hours/week" : "12 hours/week",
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

    public ApsCareerPathwayDto CalculateApsAndPathways(AcademicResultsSubmissionDto submission)
    {
        if (submission.SubjectResults == null || submission.SubjectResults.Count == 0)
        {
            submission = new AcademicResultsSubmissionDto
            {
                LearnerId = submission.LearnerId,
                SubjectResults = new List<LearnerSubjectResultDto>
                {
                    new LearnerSubjectResultDto { SubjectName = "Mathematics", MarkPercentage = 68m },
                    new LearnerSubjectResultDto { SubjectName = "Physical Sciences", MarkPercentage = 65m },
                    new LearnerSubjectResultDto { SubjectName = "English Home Language", MarkPercentage = 75m },
                    new LearnerSubjectResultDto { SubjectName = "Life Sciences", MarkPercentage = 72m },
                    new LearnerSubjectResultDto { SubjectName = "Accounting", MarkPercentage = 70m },
                    new LearnerSubjectResultDto { SubjectName = "Life Orientation", MarkPercentage = 82m }
                }
            };
        }

        // Calculate South African APS Score (Level 1 to 7 per subject, max 42 excl LO)
        int totalAps = 0;
        foreach (var sub in submission.SubjectResults)
        {
            if (sub.SubjectName.Equals("Life Orientation", StringComparison.OrdinalIgnoreCase)) continue; // LO excluded in South African APS calculation
            int level = sub.MarkPercentage switch
            {
                >= 80m => 7,
                >= 70m => 6,
                >= 60m => 5,
                >= 50m => 4,
                >= 40m => 3,
                >= 30m => 2,
                _ => 1
            };
            totalAps += level;
        }

        var courses = new List<UniversityCourseEligibilityDto>
        {
            new UniversityCourseEligibilityDto { UniversityName = "University of the Witwatersrand (Wits)", CourseName = "BSc Computer Science", MinimumApsRequired = 34, IsEligible = totalAps >= 34, PrerequisiteSubjectNotes = "Maths >= Level 6 & Physical Sciences >= Level 5" },
            new UniversityCourseEligibilityDto { UniversityName = "University of Cape Town (UCT)", CourseName = "BSc Engineering (Mechanical)", MinimumApsRequired = 36, IsEligible = totalAps >= 36, PrerequisiteSubjectNotes = "Maths >= Level 6 & Physical Sciences >= Level 6" },
            new UniversityCourseEligibilityDto { UniversityName = "University of Pretoria (UP)", CourseName = "BCom Accounting Sciences", MinimumApsRequired = 32, IsEligible = totalAps >= 32, PrerequisiteSubjectNotes = "Maths >= Level 5 & Accounting >= Level 5" }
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
            RecommendedCareerPathways = careers
        };
    }

    public GlobalCareerGuidanceResponseDto CalculateGlobalCareerPathways(GlobalCareerGuidanceRequestDto request)
    {
        string dest = string.IsNullOrWhiteSpace(request.DestinationCountry) ? "United Kingdom" : request.DestinationCountry;
        var unis = new List<InternationalUniversityCourseDto>();

        if (dest.Equals("United Kingdom", StringComparison.OrdinalIgnoreCase))
        {
            unis.Add(new InternationalUniversityCourseDto { Country = "United Kingdom", UniversityName = "University of Oxford", QualificationDegree = "BA (Hons) Computer Science", AdmissionRequirementSummary = "A-Level A*AA (Maths & Further Maths)", IsEligible = true, RequiredSubjectNotes = "Mathematics Level 7 / Grade A*" });
            unis.Add(new InternationalUniversityCourseDto { Country = "United Kingdom", UniversityName = "Imperial College London", QualificationDegree = "MEng Mechanical Engineering", AdmissionRequirementSummary = "A-Level A*A*A (Maths & Physics)", IsEligible = true, RequiredSubjectNotes = "Mathematics & Physics Grade A*" });
        }
        else if (dest.Equals("United States", StringComparison.OrdinalIgnoreCase) || dest.Equals("Canada", StringComparison.OrdinalIgnoreCase))
        {
            unis.Add(new InternationalUniversityCourseDto { Country = dest, UniversityName = "University of Toronto", QualificationDegree = "BSc Applied Computer Science", AdmissionRequirementSummary = "Grade 12 GPA 3.8 / 90% Calc", IsEligible = true, RequiredSubjectNotes = "Calculus & English Grade 12" });
            unis.Add(new InternationalUniversityCourseDto { Country = dest, UniversityName = "Harvard University", QualificationDegree = "AB Computer Science & AI", AdmissionRequirementSummary = "SAT 1520+ / AP Calculus BC 5", IsEligible = true, RequiredSubjectNotes = "AP Calculus & Physics" });
        }
        else
        {
            unis.Add(new InternationalUniversityCourseDto { Country = dest, UniversityName = "Monash University (Australia)", QualificationDegree = "Bachelor of Engineering (Hons)", AdmissionRequirementSummary = "ATAR 88.0 / Higher Secondary Math", IsEligible = true, RequiredSubjectNotes = "Higher Mathematics Level 6" });
            unis.Add(new InternationalUniversityCourseDto { Country = dest, UniversityName = "TU Munich (Germany)", QualificationDegree = "BSc Informatics & Data Science", AdmissionRequirementSummary = "Abitur / High School Diploma 1.4", IsEligible = true, RequiredSubjectNotes = "Mathematics & German / English B2" });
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
            PrimaryQualificationScore = "UCAS 144 Points / 36 APS / GPA 3.8",
            ScoringFrameworkUsed = $"{request.HomeCountry} to {dest} International Admission Adapter",
            EligibleUniversities = unis,
            RecommendedCareerPathways = careers
        };
    }
}
