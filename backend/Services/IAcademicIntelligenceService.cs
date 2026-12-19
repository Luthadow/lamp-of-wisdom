using LampOfWisdom.Backend.Models;

namespace LampOfWisdom.Backend.Services;

public interface IAcademicIntelligenceService
{
    GlobalAcademicCalendarDto GetAcademicCalendar(string country, string curriculum, string year);
    AcademicDiagnosticReportDto AnalyzePerformance(AcademicResultsSubmissionDto submission);
    List<StudyTimetableSessionDto> GenerateStudyTimetable(string learnerId, List<string> subjects);
    GradeProgressionResultDto EvaluateGradeProgression(AcademicResultsSubmissionDto submission);
    ApsCareerPathwayDto CalculateApsAndPathways(AcademicResultsSubmissionDto submission);
    GlobalCareerGuidanceResponseDto CalculateGlobalCareerPathways(GlobalCareerGuidanceRequestDto request);
    List<SubjectCatalogueItemDto> GetDynamicSubjectCatalogue(string country, string curriculum, string grade);
    EducationalContentGenerationResponseDto GenerateSubjectAwareContent(EducationalContentGenerationRequestDto request);
    List<GlobalLanguageRegistryItemDto> GetGlobalLanguageRegistry();
    TutorOnboardingInitiationDto InitiateTutorOnboarding(string tutorId, string fullName, string email);
    TutorQualificationDto EvaluateTutorQualification(TutorAssessmentSubmissionDto submission);
    List<TutorQualificationDto> GetTutorQualifications(string tutorId);
    LearnerAcademicBaselineDto CreateLearnerBaseline(string learnerId, string subject, string grade, string curriculum);
    ParentQualityComplaintDto SubmitParentComplaint(ParentQualityComplaintDto complaint);
    TutorPerformanceSnapshotDto GetTutorPerformanceSnapshot(string tutorId);
    LearnerAiCreditAccountDto GetLearnerAiCreditAccount(string learnerId);
    AiUsageForecastDto GetLearnerAiUsageForecast(string learnerId);
    AiCreditThresholdAlertDto EvaluateAiCreditThresholds(string learnerId, int newConsumedCredits);
    AcademicCompetitionResponseDto GenerateAiCompetition(AcademicCompetitionGenerationRequestDto request);
    CompetitionResultDto SubmitCompetitionAnswers(CompetitionSubmissionDto submission);
    TutorTaxAcknowledgementDto AcknowledgeTaxPolicy(TutorTaxAcknowledgementDto request);
    TutorTaxAcknowledgementDto GetTaxAcknowledgementStatus(string tutorId);
    TutorWalletDto GetTutorWallet(string tutorId);
    TutorSessionEarningDto RecordSessionEarning(string tutorId, string subject, string grade, int verifiedAttendees);
    TutorWithdrawalRequestDto RequestTutorWithdrawal(string tutorId, decimal amountZAR);
    TutorPayoutBatchDto GenerateWednesdayPayoutBatch();
    OwnerFinancialIntelligenceDto GetOwnerFinancialIntelligence();
    PdfDocumentExportResponseDto GenerateBrandedPdfExport(PdfDocumentExportRequestDto request);
    DualPdfZipExportResponseDto GenerateDualPdfZipExport(PdfDocumentExportRequestDto request);
    List<LibraryBookDto> GetDigitalLibraryCatalogue();
    LibraryBookSubscriptionDto PurchaseAnnualBookAccess(string learnerId, string bookId);
    List<LibraryBookDto> GetLearnerBooks(string learnerId);
    LibraryReadingContentDto GetSecureReadingContent(string learnerId, string bookId);
    List<GlobalCurriculumFrameworkDto> GetGlobalCurriculaFrameworks();
    LearnerAcademicProfileDto SaveLearnerAcademicProfile(LearnerAcademicProfileDto profile);
    LearnerAcademicProfileDto GetLearnerAcademicProfile(string learnerId);
    List<GroupStudyGroupDto> GetLearnerStudyGroups(string learnerId);
    GroupStudyGroupDto CreateGroupStudyGroup(GroupStudyGroupDto request);
    GroupStudyMembershipDto JoinGroupStudyGroup(string learnerId, string groupCode);
    GroupStudyMessageDto SendGroupMessage(string groupId, string senderUserId, string content);
    GroupStudyQuizDto GenerateGroupQuiz(string groupId, string topic, int totalMarks);
    LearnerDashboardOverviewDto GetLearnerDashboardOverview(string learnerId);
}
