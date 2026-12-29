namespace LampOfWisdom.Backend.Models;

public sealed record LearnerOfficialSubjectDto(
    string SubjectId,
    string CanonicalSubjectId,
    string? FrameworkId,
    string? StageId,
    string SubjectName,
    string Country,
    string EducationSystem,
    string Curriculum,
    string CurriculumVersion,
    string PolicyVersion,
    string Phase,
    int Grade,
    string? LanguageLevel,
    int AcademicYear);

public class GlobalAcademicCalendarDto
{
    public string Country { get; set; } = "South Africa";
    public string Curriculum { get; set; } = "CAPS";
    public string AcademicYear { get; set; } = "2026";
    public int TermCount { get; set; } = 4;
    public List<AcademicTermDto> Terms { get; set; } = new();
}

public class AcademicTermDto
{
    public int TermNumber { get; set; }
    public string TermName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime ExamStartDate { get; set; }
    public DateTime ExamEndDate { get; set; }
    public bool IsResultsSubmissionOpen { get; set; }
}

public class LearnerSubjectResultDto
{
    public string SubjectName { get; set; } = string.Empty;
    public decimal MarkPercentage { get; set; }
    public string AchievementLevel { get; set; } = "Level 5"; // Level 1 (0-29%) to Level 7 (80-100%)
    public string Strengths { get; set; } = string.Empty;
    public string IdentifiedWeaknesses { get; set; } = string.Empty;
}

public class AcademicResultsSubmissionDto
{
    public string LearnerId { get; set; } = string.Empty;
    public string Country { get; set; } = "South Africa";
    public string Curriculum { get; set; } = "CAPS";
    public string Grade { get; set; } = "Grade 11";
    public string AcademicYear { get; set; } = "2026";
    public int TermNumber { get; set; } = 4;
    public List<LearnerSubjectResultDto> SubjectResults { get; set; } = new();
}

public class ApsCalculationRequestDto
{
    public string LearnerId { get; set; } = string.Empty;
    public List<ApsSubjectResultInputDto>? SubjectResults { get; set; } = new();
}

public class ApsSubjectResultInputDto
{
    public string? SubjectName { get; set; }
    public decimal? MarkPercentage { get; set; }
}

public class AcademicDiagnosticReportDto
{
    public string LearnerId { get; set; } = string.Empty;
    public decimal OverallAveragePercentage { get; set; }
    public string OverallStatus { get; set; } = "GOOD_STANDING";
    public List<string> StrongestSubjects { get; set; } = new();
    public List<string> PriorityInterventionSubjects { get; set; } = new();
    public List<string> RecommendedTopicsToRevise { get; set; } = new();
    public string RecommendedWeeklyStudyHours { get; set; } = "14 hours/week";
    public DateTime GeneratedAtUtc { get; set; } = DateTime.UtcNow;
}

public class StudyTimetableSessionDto
{
    public string SessionId { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string TopicName { get; set; } = string.Empty;
    public DateTime ScheduledTime { get; set; }
    public int DurationMinutes { get; set; } = 20; // 20-minute default study session
    public DateTime ReminderTime { get; set; } // Default: 20 minutes before session
    public bool IsCompleted { get; set; }
}

public class GradeProgressionResultDto
{
    public string LearnerId { get; set; } = string.Empty;
    public string CurrentGrade { get; set; } = "Grade 11";
    public string NextGrade { get; set; } = "Grade 12";
    public bool MeetsPromotionRequirements { get; set; }
    public string PromotionStatus { get; set; } = "PROMOTED_AUTOMATICALLY"; // PROMOTED_AUTOMATICALLY, BORDERLINE_REVIEW, REPEAT_RECOMMENDED
    public List<string> NextGradeEnrolledSubjects { get; set; } = new();
    public string Reason { get; set; } = string.Empty;
}

public class ApsCareerPathwayDto
{
    public string LearnerId { get; set; } = string.Empty;
    public int CalculatedApsScore { get; set; }
    public List<UniversityCourseEligibilityDto> EligibleCourses { get; set; } = new();
    public List<string> RecommendedCareerPathways { get; set; } = new();
    public string AdmissionDisclaimer { get; set; } = "Meeting APS and subject checks does not guarantee admission. Final decisions belong to each institution.";
}

public class UniversityCourseEligibilityDto
{
    public string UniversityName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public int MinimumApsRequired { get; set; }
    public bool MeetsMinimumAps { get; set; }
    public bool MeetsSubjectPrerequisites { get; set; }
    public bool IsEligible { get; set; }
    public List<string> FailedPrerequisites { get; set; } = new();
    public string PrerequisiteSubjectNotes { get; set; } = string.Empty;
}

public class GlobalCareerGuidanceRequestDto
{
    public string LearnerId { get; set; } = "learner_001";
    public string HomeCountry { get; set; } = "South Africa";
    public string DestinationCountry { get; set; } = "United Kingdom";
    public string Curriculum { get; set; } = "CAPS";
    public string QualificationFramework { get; set; } = "NSC_APS";
    public List<LearnerSubjectResultDto> SubjectResults { get; set; } = new();
}

public class GlobalCareerGuidanceResponseDto
{
    public string LearnerId { get; set; } = string.Empty;
    public string HomeCountry { get; set; } = "South Africa";
    public string DestinationCountry { get; set; } = "United Kingdom";
    public string PrimaryQualificationScore { get; set; } = "36 APS / 3 A-Level AAA";
    public string ScoringFrameworkUsed { get; set; } = "UCAS / South African APS";
    public List<InternationalUniversityCourseDto> EligibleUniversities { get; set; } = new();
    public List<string> RecommendedCareerPathways { get; set; } = new();
}

public class InternationalUniversityCourseDto
{
    public string Country { get; set; } = string.Empty;
    public string UniversityName { get; set; } = string.Empty;
    public string QualificationDegree { get; set; } = string.Empty;
    public string AdmissionRequirementSummary { get; set; } = string.Empty;
    public bool IsEligible { get; set; }
    public string RequiredSubjectNotes { get; set; } = string.Empty;
}

public class SubjectCatalogueItemDto
{
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string Category { get; set; } = "Core STEM"; // Core STEM, Languages, Technical, Vocational, Commercial
    public string Country { get; set; } = "South Africa";
    public string Curriculum { get; set; } = "CAPS";
    public List<string> MinimumGrades { get; set; } = new();
    public bool HasPracticalAssessment { get; set; }
    public bool HasSvgVisuals { get; set; }
}

public class EducationalContentGenerationRequestDto
{
    public string LearnerId { get; set; } = "learner_001";
    public string ContentType { get; set; } = "learning_material"; // learning_material, lesson_plan, study_notes, worksheet, exam_paper, memorandum, revision_guide
    public string Country { get; set; } = "South Africa";
    public string Curriculum { get; set; } = "CAPS";
    public string Grade { get; set; } = "Grade 11";
    public string Subject { get; set; } = "Geography";
    public string Topic { get; set; } = "Geomorphology & Mapwork";
    public string Subtopic { get; set; } = "Fluvial Processes & Contour Analysis";
    public int TargetDurationMinutes { get; set; } = 45;
    public int TotalMarks { get; set; } = 50;
    public string DifficultyLevel { get; set; } = "medium";
    public string Language { get; set; } = "English";
}

public class EducationalContentGenerationResponseDto
{
    public string ContentId { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string Curriculum { get; set; } = "CAPS";
    public string GeneratedMarkdownBody { get; set; } = string.Empty;
    public string MemorandumMarkdown { get; set; } = string.Empty;
    public List<string> LearningObjectives { get; set; } = new();
    public List<string> Misconceptions { get; set; } = new();
    public string VisualSvgMarkup { get; set; } = string.Empty;
    public string Status { get; set; } = "APPROVED"; // DRAFT, TECHNICAL_VALIDATION, MODERATION, APPROVED, PUBLISHED
    public int QualityScore { get; set; } = 95;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class GlobalLanguageRegistryItemDto
{
    public string LanguageCode { get; set; } = string.Empty;
    public string LanguageName { get; set; } = string.Empty;
    public string NativeName { get; set; } = string.Empty;
    public string ScriptDirection { get; set; } = "ltr"; // ltr, rtl
    public bool IsSouthAfricanOfficial { get; set; }
    public bool IsSignLanguage { get; set; }
    public bool SupportsTextToSpeech { get; set; }
    public bool SupportsSpeechRecognition { get; set; }
}

public class LearnerMultilingualPreferencesDto
{
    public string LearnerId { get; set; } = "learner_001";
    public string InterfaceLanguage { get; set; } = "en-ZA";
    public string PreferredTeachingLanguage { get; set; } = "isiZulu";
    public string SubjectLanguage { get; set; } = "English";
    public string ExaminationLanguage { get; set; } = "English";
    public bool EnableSaslVisualAccessibility { get; set; } = false;
}

public class TutorQualificationDto
{
    public string QualificationId { get; set; } = string.Empty;
    public string TutorId { get; set; } = string.Empty;
    public string Country { get; set; } = "South Africa";
    public string Curriculum { get; set; } = "CAPS";
    public string Grade { get; set; } = "Grade 12";
    public string Subject { get; set; } = "Mathematics";
    public string TeachingLanguage { get; set; } = "English";
    public decimal ScorePercentage { get; set; }
    public string QualificationStatus { get; set; } = "QUALIFIED";
    public bool IsEligibleToTeach { get; set; }
    public DateTime QualifiedAtUtc { get; set; } = DateTime.UtcNow;
}

public class TutorOnboardingInitiationDto
{
    public string TutorId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal AmountZAR { get; set; } = 99.00m;
    public string PaymentStatus { get; set; } = "PAYMENT_CONFIRMED";
}

public class TutorAssessmentSubmissionDto
{
    public string TutorId { get; set; } = string.Empty;
    public string Country { get; set; } = "South Africa";
    public string Curriculum { get; set; } = "CAPS";
    public string Grade { get; set; } = "Grade 12";
    public string Subject { get; set; } = "Mathematics";
    public string TeachingLanguage { get; set; } = "English";
    public decimal MarksObtained { get; set; }
    public decimal TotalPossibleMarks { get; set; } = 100.00m;
}

public class TutorTaxAcknowledgementDto
{
    public string AcknowledgementId { get; set; } = string.Empty;
    public string TutorId { get; set; } = string.Empty;
    public string PolicyId { get; set; } = "TUTOR_TAX_POLICY_SA_v1";
    public string PolicyVersion { get; set; } = "1.0.0";
    public bool HasAcknowledgedTaxPolicy { get; set; } = true;
    public string AcceptanceReferenceHash { get; set; } = string.Empty;
    public DateTime ServerTimestampUtc { get; set; } = DateTime.UtcNow;
}

public class TutorWalletDto
{
    public string TutorId { get; set; } = string.Empty;
    public string CompensationTier { get; set; } = "Elite";
    public decimal PerLearnerRateZAR { get; set; } = 8.00m;
    public decimal AvailableBalanceZAR { get; set; }
    public decimal PendingEarningsZAR { get; set; }
    public decimal ReservedWithdrawalZAR { get; set; }
    public decimal LifetimeGrossEarningsZAR { get; set; }
    public DateTime NextWednesdayPayoutDate { get; set; } = DateTime.Today.AddDays(5);
}

public class TutorSessionEarningDto
{
    public string SessionId { get; set; } = string.Empty;
    public string TutorId { get; set; } = string.Empty;
    public string Subject { get; set; } = "Mathematics";
    public string Grade { get; set; } = "Grade 12";
    public string CompensationTier { get; set; } = "Elite";
    public decimal PerLearnerRateZAR { get; set; } = 8.00m;
    public int VerifiedAttendeeCount { get; set; } = 18;
    public decimal GrossEarningZAR { get; set; } = 144.00m;
    public DateTime SessionCompletedAtUtc { get; set; } = DateTime.UtcNow;
}

public class TutorWithdrawalRequestDto
{
    public string WithdrawalId { get; set; } = string.Empty;
    public string TutorId { get; set; } = string.Empty;
    public decimal RequestedAmountZAR { get; set; }
    public string Status { get; set; } = "RESERVED";
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
}

public class TutorPayoutBatchDto
{
    public string BatchId { get; set; } = string.Empty;
    public int TutorCount { get; set; } = 1;
    public decimal TotalPayoutAmountZAR { get; set; } = 1500.00m;
    public string PayoutStatus { get; set; } = "SCHEDULED_FOR_WEDNESDAY";
    public DateTime ScheduledWednesdayDate { get; set; } = DateTime.Today.AddDays(5);
}

public class OwnerFinancialIntelligenceDto
{
    public decimal TotalSettledSubscriptionRevenueZAR { get; set; } = 125000.00m;
    public decimal TotalVatCollectedZAR { get; set; } = 16304.35m;
    public decimal TotalTutorLiabilitiesZAR { get; set; } = 28400.00m;
    public decimal TotalAiAndApiCostZAR { get; set; } = 4250.00m;
    public decimal RingFencedTreasuryReserveZAR { get; set; } = 48954.35m;
    public decimal UnrestrictedOperatingCashZAR { get; set; } = 76045.65m;
    public decimal EstimatedContributionMarginPercentage { get; set; } = 73.88m;
}

public class PdfDocumentExportRequestDto
{
    public string ContentId { get; set; } = string.Empty;
    public string DocumentType { get; set; } = "question_paper";
    public string Title { get; set; } = "Grade 11 Mathematics Final Examination";
    public string Subject { get; set; } = "Mathematics";
    public string Grade { get; set; } = "Grade 11";
    public string Curriculum { get; set; } = "CAPS";
    public int TotalMarks { get; set; } = 100;
    public int TargetDurationMinutes { get; set; } = 120;
}

public class PdfDocumentExportResponseDto
{
    public string DocumentReference { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string OfficialLogoAssetUrl { get; set; } = "https://www.lampofwisdom.com/assets/logo.png";
    public string BrandHeaderHtml { get; set; } = string.Empty;
    public string FormattedDocumentHtml { get; set; } = string.Empty;
    public string ContentIntegrityHash { get; set; } = string.Empty;
    public DateTime ExportedAtUtc { get; set; } = DateTime.UtcNow;
}

public class DualPdfZipExportResponseDto
{
    public string ZipArchiveReference { get; set; } = string.Empty;
    public string QuestionPaperPdfReference { get; set; } = string.Empty;
    public string MemorandumPdfReference { get; set; } = string.Empty;
    public int FileCount { get; set; } = 2;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class LibraryBookDto
{
    public string BookId { get; set; } = string.Empty;
    public string CanonicalSubjectId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Publisher { get; set; } = "Lamp of Wisdom Publishing";
    public string Isbn { get; set; } = string.Empty;
    public string Subject { get; set; } = "Mathematics";
    public string Grade { get; set; } = "Grade 12";
    public int GradeNumber { get; set; } = 12;
    public string Curriculum { get; set; } = "CAPS";
    public decimal AnnualPriceZAR { get; set; } = 150.00m;
    public string CoverImageUrl { get; set; } = "https://images.unsplash.com/photo-1544716278-ca5e3f4abd8c?auto=format&fit=crop&q=80&w=300";
    public string Description { get; set; } = string.Empty;
    public int PageCount { get; set; } = 280;
    public bool IsDownloadablePdf { get; set; } = false;
}

public class LibraryBookSubscriptionDto
{
    public string SubscriptionId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string BookId { get; set; } = string.Empty;
    public decimal AmountPaidZAR { get; set; } = 150.00m;
    public DateTime AccessStartDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime AccessExpiryDateUtc { get; set; } = DateTime.UtcNow.AddYears(1);
    public bool IsActive { get; set; } = true;
}

public class LibraryReadingContentDto
{
    public string BookId { get; set; } = string.Empty;
    public string ChapterTitle { get; set; } = string.Empty;
    public string ReadingContentHtml { get; set; } = string.Empty;
    public string DynamicSecurityWatermark { get; set; } = string.Empty;
    public bool IsDownloadable { get; set; } = false;
}

public class LibraryPublisherRoyaltyDto
{
    public string PublisherId { get; set; } = string.Empty;
    public string PublisherName { get; set; } = string.Empty;
    public int TotalSubscriptionsSold { get; set; }
    public decimal TotalGrossRevenueZAR { get; set; }
    public decimal AccruedRoyaltyZAR { get; set; }
}

public class LearnerAcademicProfileDto
{
    public string LearnerId { get; set; } = "learner_001";
    public string Country { get; set; } = "South Africa";
    public string CountryCode { get; set; } = "ZA";
    public string Curriculum { get; set; } = "CAPS";
    public string FrameworkId { get; set; } = "za.caps";
    public string Grade { get; set; } = "Grade 12";
    public string? StageId { get; set; } = "za.caps.grade12";
    public int AcademicYear { get; set; } = 2026;
    public string AcademicPathway { get; set; } = "ACADEMIC";
    public Guid? InstitutionId { get; set; }
    public string? InstitutionName { get; set; }
    public string InstitutionVerificationStatus { get; set; } = "NOT_VERIFIED";
    public List<string> SelectedSubjects { get; set; } = new() { "Mathematics", "Physical Sciences", "Life Sciences", "English Home Language", "Afrikaans First Additional Language" };
    public List<string> SubjectIds { get; set; } = new();
    public string HomeLanguage { get; set; } = "English";
    public string FirstAdditionalLanguage { get; set; } = "Afrikaans";
    public string? HomeLanguageSubjectId { get; set; }
    public string? FirstAdditionalLanguageSubjectId { get; set; }
    public string PreferredCommunicationLanguage { get; set; } = "English";
    public string ProfileStatus { get; set; } = "LEARNER_SELECTED";
    public Guid? ActiveSelectionId { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class ResearchSourceDto
{
    public string SourceType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Url { get; set; }
    public string? PublicationDate { get; set; }
    public string? PassageOrSection { get; set; }
    public string VerificationStatus { get; set; } = "UNVERIFIED";
}

public sealed class LearnerResearchNotebookRequest
{
    public string SubjectId { get; set; } = string.Empty;
    public Guid? TopicId { get; set; }
    public int AcademicYear { get; set; } = DateTime.UtcNow.Year;
    public string Title { get; set; } = string.Empty;
    public string UnderstandingNotes { get; set; } = string.Empty;
    public string InterestsNotes { get; set; } = string.Empty;
    public string ChallengesNotes { get; set; } = string.Empty;
    public string QuestionsNotes { get; set; } = string.Empty;
    public List<ResearchSourceDto> Sources { get; set; } = new();
}

public sealed class AcademicIndependenceEvidenceRequest
{
    public string SubjectId { get; set; } = string.Empty;
    public Guid? TopicId { get; set; }
    public int AcademicYear { get; set; } = DateTime.UtcNow.Year;
    public string ServiceName { get; set; } = string.Empty;
    public string ActivityType { get; set; } = string.Empty;
    public string AssistanceLevel { get; set; } = "INDEPENDENT";
    public bool IndependentlyExplained { get; set; }
    public bool IndependentlySolved { get; set; }
    public Dictionary<string, object?> Evidence { get; set; } = new();
}

public class GlobalCurriculumFrameworkDto
{
    public string CurriculumId { get; set; } = string.Empty;
    public string OfficialName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string JurisdictionAuthority { get; set; } = string.Empty;
    public List<string> AvailableGrades { get; set; } = new();
    public List<string> CoreSubjects { get; set; } = new();
    public List<string> SupportedLanguages { get; set; } = new();
}

public class GroupStudyGroupDto
{
    public string GroupId { get; set; } = string.Empty;
    public string GroupCode { get; set; } = "MATH2024";
    public string Name { get; set; } = "Mathematics Study Group";
    public string Description { get; set; } = "Calculus & Derivatives Collaborative Study Group";
    public string Subject { get; set; } = "Mathematics";
    public string Grade { get; set; } = "Grade 12";
    public string Curriculum { get; set; } = "CAPS";
    public string Topic { get; set; } = "Calculus - Derivatives";
    public string OwnerUserId { get; set; } = "learner_001";
    public int MemberCount { get; set; } = 3;
    public int MaxCapacity { get; set; } = 20;
    public string Status { get; set; } = "ACTIVE";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class GroupStudyMembershipDto
{
    public string MembershipId { get; set; } = string.Empty;
    public string GroupId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Role { get; set; } = "MEMBER";
    public DateTime JoinedAtUtc { get; set; } = DateTime.UtcNow;
}

public class GroupStudyMessageDto
{
    public string MessageId { get; set; } = string.Empty;
    public string GroupId { get; set; } = string.Empty;
    public string SenderUserId { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string MessageContent { get; set; } = string.Empty;
    public DateTime SentAtUtc { get; set; } = DateTime.UtcNow;
}

public class GroupStudyQuizDto
{
    public string QuizId { get; set; } = string.Empty;
    public string GroupId { get; set; } = string.Empty;
    public string Title { get; set; } = "Group Calculus Practice Quiz";
    public int TotalMarks { get; set; } = 30;
    public int TimeLimitSeconds { get; set; } = 900;
    public string Status { get; set; } = "PUBLISHED";
    public DateTime PublishedAtUtc { get; set; } = DateTime.UtcNow;
}

public class LearnerDashboardOverviewDto
{
    public string LearnerId { get; set; } = "learner_001";
    public string LearnerName { get; set; } = "Demo Student";
    public string AcademicLevel { get; set; } = "Grade 12 (CAPS)";
    public int ApsScore { get; set; } = 34;
    public decimal AcademicAveragePercentage { get; set; } = 70.00m;
    public decimal StudyHours { get; set; } = 1.3m;
    public int CompletedTopics { get; set; } = 1;
    public int StudyStreakDays { get; set; } = 4;
    public int AvgSessionMinutes { get; set; } = 38;
    public int ArenaLevel { get; set; } = 12;
    public int TotalXp { get; set; } = 3850;
    public int MatchPoints { get; set; } = 2450;
    public int WinStreak { get; set; } = 8;
    public int ActiveGroupsCount { get; set; } = 2;
    public string RecommendedCareer { get; set; } = "Global Financial Engineering & Actuarial Analysis";
    public DateTime SummaryGeneratedAtUtc { get; set; } = DateTime.UtcNow;
}

public class LearnerAcademicBaselineDto
{
    public string BaselineId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string Subject { get; set; } = "Mathematics";
    public string Grade { get; set; } = "Grade 11";
    public string Curriculum { get; set; } = "CAPS";
    public decimal StartingPercentage { get; set; } = 55.00m;
    public string MasteryLevel { get; set; } = "EMERGING";
    public List<string> InitialKnowledgeGaps { get; set; } = new();
    public DateTime EstablishedAtUtc { get; set; } = DateTime.UtcNow;
}

public class ParentLessonFeedbackDto
{
    public string FeedbackId { get; set; } = string.Empty;
    public string ParentId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string TutorId { get; set; } = string.Empty;
    public string LessonId { get; set; } = string.Empty;
    public int StarRating { get; set; } = 5;
    public string Comments { get; set; } = string.Empty;
    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;
}

public class ParentQualityComplaintDto
{
    public string ComplaintId { get; set; } = string.Empty;
    public string ParentId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string TutorId { get; set; } = string.Empty;
    public string Category { get; set; } = "Academic Quality";
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "SUBMITTED";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class TutorPerformanceSnapshotDto
{
    public string TutorId { get; set; } = string.Empty;
    public decimal AcademicCompetenceScore { get; set; } = 92.00m;
    public decimal PunctualityRate { get; set; } = 98.50m;
    public decimal LearnerProgressDeltaPercentage { get; set; } = +14.50m;
    public decimal AverageParentRating { get; set; } = 4.80m;
    public string QualityStatus { get; set; } = "NORMAL_MONITORING";
}

public class LearnerAiCreditAccountDto
{
    public string LearnerId { get; set; } = "learner_001";
    public string PlanId { get; set; } = "premium";
    public int TotalIncludedCredits { get; set; } = 1000;
    public int CreditsConsumed { get; set; } = 350;
    public int ReservedCredits { get; set; } = 50;
    public int RemainingCredits { get; set; } = 600;
    public decimal EstimatedMonthlyProviderCostZAR { get; set; } = 18.50m;
    public string UsageStatus { get; set; } = "GOOD_STANDING";
}

public class AiUsageForecastDto
{
    public string LearnerId { get; set; } = "learner_001";
    public int ProjectedDailyCredits { get; set; } = 25;
    public int ProjectedWeeklyCredits { get; set; } = 175;
    public int ProjectedMonthlyCredits { get; set; } = 750;
    public string ProjectedExhaustionDate { get; set; } = "2026-12-28";
    public decimal ProjectedProviderCostZAR { get; set; } = 22.50m;
    public string ForecastConfidence { get; set; } = "HIGH";
}

public class AiCreditThresholdAlertDto
{
    public string AlertId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public int ThresholdPercentage { get; set; } = 75;
    public string AlertType { get; set; } = "USAGE_WARNING";
    public string Message { get; set; } = string.Empty;
    public bool EmailNotificationQueued { get; set; } = true;
    public DateTime AlertTimestampUtc { get; set; } = DateTime.UtcNow;
}

public class AcademicCompetitionGenerationRequestDto
{
    public string LearnerId { get; set; } = "learner_001";
    public string CompetitionFormat { get; set; } = "Mathematical Reasoning Battle";
    public string Country { get; set; } = "South Africa";
    public string Curriculum { get; set; } = "CAPS";
    public string Grade { get; set; } = "Grade 11";
    public string Subject { get; set; } = "Mathematics";
    public string Topic { get; set; } = "Algebra & Functions";
    public string DifficultyLevel { get; set; } = "CHAMPIONSHIP";
    public int TargetDurationMinutes { get; set; } = 30;
    public int QuestionCount { get; set; } = 10;
}

public class AcademicCompetitionResponseDto
{
    public string CompetitionId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string CompetitionFormat { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string Curriculum { get; set; } = string.Empty;
    public List<CompetitionQuestionDto> Questions { get; set; } = new();
    public int TotalPossibleMarks { get; set; } = 100;
    public int TimeLimitSeconds { get; set; } = 1800;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class CompetitionQuestionDto
{
    public string QuestionId { get; set; } = string.Empty;
    public string QuestionText { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new();
    public int Points { get; set; } = 10;
    public string Difficulty { get; set; } = "CHAMPIONSHIP";
    public string VisualSvgMarkup { get; set; } = string.Empty;
}

public class CompetitionSubmissionDto
{
    public string CompetitionId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public Dictionary<string, string> SubmittedAnswers { get; set; } = new();
    public int TimeTakenSeconds { get; set; } = 1200;
}

public class CompetitionResultDto
{
    public string ResultId { get; set; } = string.Empty;
    public string CompetitionId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public decimal AccuracyPercentage { get; set; }
    public int WeightedScore { get; set; }
    public string RankingPosition { get; set; } = "1st Place (Gold Champion)";
    public bool QualifiedForNextRound { get; set; } = true;
    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;
}
