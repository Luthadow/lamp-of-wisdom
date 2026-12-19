using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/academic")]
public class AcademicController : ControllerBase
{
    private readonly IAcademicIntelligenceService _academicService;
    private readonly ILogger<AcademicController> _logger;

    public AcademicController(
        IAcademicIntelligenceService academicService,
        ILogger<AcademicController> logger)
    {
        _academicService = academicService;
        _logger = logger;
    }

    /// <summary>
    /// Returns global academic calendar and term intelligence for country, curriculum, and year.
    /// </summary>
    [HttpGet("calendar")]
    [ProducesResponseType(typeof(GlobalAcademicCalendarDto), StatusCodes.Status200OK)]
    public IActionResult GetCalendar([FromQuery] string country = "South Africa", [FromQuery] string curriculum = "CAPS", [FromQuery] string year = "2026")
    {
        var calendar = _academicService.GetAcademicCalendar(country, curriculum, year);
        return Ok(calendar);
    }

    /// <summary>
    /// Returns dynamic, extensible subject catalogue filtered by country, curriculum, and grade level.
    /// </summary>
    [HttpGet("subjects")]
    [ProducesResponseType(typeof(List<SubjectCatalogueItemDto>), StatusCodes.Status200OK)]
    public IActionResult GetSubjects([FromQuery] string country = "South Africa", [FromQuery] string curriculum = "CAPS", [FromQuery] string? grade = null)
    {
        var subjects = _academicService.GetDynamicSubjectCatalogue(country, curriculum, grade);
        return Ok(subjects);
    }

    /// <summary>
    /// Submits learner academic term results and generates diagnostic performance analysis.
    /// </summary>
    [HttpPost("results/submit")]
    [ProducesResponseType(typeof(AcademicDiagnosticReportDto), StatusCodes.Status200OK)]
    public IActionResult SubmitResults([FromBody] AcademicResultsSubmissionDto submission)
    {
        var report = _academicService.AnalyzePerformance(submission);
        return Ok(report);
    }

    /// <summary>
    /// Generates intelligent personal study timetable with default 20-minute study session reminders.
    /// </summary>
    [HttpPost("timetable/generate")]
    [ProducesResponseType(typeof(List<StudyTimetableSessionDto>), StatusCodes.Status200OK)]
    public IActionResult GenerateTimetable([FromBody] CartCalculationRequestDto request)
    {
        var subjects = new List<string> { "Mathematics", "Physical Sciences", "Life Sciences", "English" };
        var sessions = _academicService.GenerateStudyTimetable(request.LearnerId, subjects);
        return Ok(sessions);
    }

    /// <summary>
    /// Evaluates curriculum-specific end-of-year grade promotion requirements.
    /// </summary>
    [HttpPost("progression/evaluate")]
    [ProducesResponseType(typeof(GradeProgressionResultDto), StatusCodes.Status200OK)]
    public IActionResult EvaluateProgression([FromBody] AcademicResultsSubmissionDto submission)
    {
        var result = _academicService.EvaluateGradeProgression(submission);
        return Ok(result);
    }

    /// <summary>
    /// Calculates South African APS score and matches university course eligibility & career pathways.
    /// </summary>
    [HttpPost("aps/calculate")]
    [ProducesResponseType(typeof(ApsCareerPathwayDto), StatusCodes.Status200OK)]
    public IActionResult CalculateAps([FromBody] AcademicResultsSubmissionDto submission)
    {
        var result = _academicService.CalculateApsAndPathways(submission);
        return Ok(result);
    }

    /// <summary>
    /// Calculates global university course eligibility and international career pathways for home and destination study countries.
    /// </summary>
    [HttpPost("global-careers/calculate")]
    [ProducesResponseType(typeof(GlobalCareerGuidanceResponseDto), StatusCodes.Status200OK)]
    public IActionResult CalculateGlobalCareers([FromBody] GlobalCareerGuidanceRequestDto request)
    {
        var result = _academicService.CalculateGlobalCareerPathways(request);
        return Ok(result);
    }

    /// <summary>
    /// Generates subject-aware, curriculum-aligned educational content, lesson plans, study materials, and memorandums.
    /// </summary>
    [HttpPost("content/generate")]
    [ProducesResponseType(typeof(EducationalContentGenerationResponseDto), StatusCodes.Status200OK)]
    public IActionResult GenerateContent([FromBody] EducationalContentGenerationRequestDto request)
    {
        var result = _academicService.GenerateSubjectAwareContent(request);
        return Ok(result);
    }

    /// <summary>
    /// Returns database-driven Global Language Registry including all 12 official South African languages & SASL.
    /// </summary>
    [HttpGet("languages")]
    [ProducesResponseType(typeof(List<GlobalLanguageRegistryItemDto>), StatusCodes.Status200OK)]
    public IActionResult GetLanguages()
    {
        var languages = _academicService.GetGlobalLanguageRegistry();
        return Ok(languages);
    }

    /// <summary>
    /// Initiates mandatory R99 tutor onboarding fee payment initiation.
    /// </summary>
    [HttpPost("tutor/onboard/initiate")]
    [ProducesResponseType(typeof(TutorOnboardingInitiationDto), StatusCodes.Status200OK)]
    public IActionResult InitiateOnboarding([FromBody] TutorOnboardingInitiationDto request)
    {
        var result = _academicService.InitiateTutorOnboarding(request.TutorId, request.FullName, request.Email);
        return Ok(result);
    }

    /// <summary>
    /// Evaluates tutor subject-grade qualification assessment and enforces mandatory 89% pass mark threshold.
    /// </summary>
    [HttpPost("tutor/qualification/submit")]
    [ProducesResponseType(typeof(TutorQualificationDto), StatusCodes.Status200OK)]
    public IActionResult SubmitQualification([FromBody] TutorAssessmentSubmissionDto submission)
    {
        var result = _academicService.EvaluateTutorQualification(submission);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves verified academic qualifications for a specific tutor identity.
    /// </summary>
    [HttpGet("tutor/qualifications/{tutorId}")]
    [ProducesResponseType(typeof(List<TutorQualificationDto>), StatusCodes.Status200OK)]
    public IActionResult GetTutorQualifications(string tutorId)
    {
        var result = _academicService.GetTutorQualifications(tutorId);
        return Ok(result);
    }

    /// <summary>
    /// Establishes learner academic starting baseline for a specific subject, grade, and curriculum.
    /// </summary>
    [HttpPost("learner/baseline")]
    [ProducesResponseType(typeof(LearnerAcademicBaselineDto), StatusCodes.Status200OK)]
    public IActionResult CreateBaseline([FromBody] LearnerAcademicBaselineDto request)
    {
        var result = _academicService.CreateLearnerBaseline(request.LearnerId, request.Subject, request.Grade, request.Curriculum);
        return Ok(result);
    }

    /// <summary>
    /// Submits parent quality complaint or feedback regarding lesson quality, attendance, or conduct.
    /// </summary>
    [HttpPost("parent/complaint")]
    [ProducesResponseType(typeof(ParentQualityComplaintDto), StatusCodes.Status200OK)]
    public IActionResult SubmitComplaint([FromBody] ParentQualityComplaintDto complaint)
    {
        var result = _academicService.SubmitParentComplaint(complaint);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves multidimensional performance snapshot, punctuality rate, and quality status for a tutor.
    /// </summary>
    [HttpGet("tutor/performance/{tutorId}")]
    [ProducesResponseType(typeof(TutorPerformanceSnapshotDto), StatusCodes.Status200OK)]
    public IActionResult GetTutorPerformance(string tutorId)
    {
        var result = _academicService.GetTutorPerformanceSnapshot(tutorId);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves total included, consumed, reserved, and remaining AI credits for a learner identity.
    /// </summary>
    [HttpGet("learner/credits/{learnerId}")]
    [ProducesResponseType(typeof(LearnerAiCreditAccountDto), StatusCodes.Status200OK)]
    public IActionResult GetLearnerCredits(string learnerId)
    {
        var result = _academicService.GetLearnerAiCreditAccount(learnerId);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves 30-day projected AI credit consumption, forecast confidence, and projected provider cost.
    /// </summary>
    [HttpGet("learner/forecast/{learnerId}")]
    [ProducesResponseType(typeof(AiUsageForecastDto), StatusCodes.Status200OK)]
    public IActionResult GetLearnerForecast(string learnerId)
    {
        var result = _academicService.GetLearnerAiUsageForecast(learnerId);
        return Ok(result);
    }

    /// <summary>
    /// Evaluates 50%, 75%, 90%, and 100% credit consumption thresholds and queues automated notification alerts.
    /// </summary>
    [HttpPost("learner/credits/threshold-evaluate")]
    [ProducesResponseType(typeof(AiCreditThresholdAlertDto), StatusCodes.Status200OK)]
    public IActionResult EvaluateCreditThresholds([FromQuery] string learnerId = "learner_001", [FromQuery] int consumedCredits = 750)
    {
        var result = _academicService.EvaluateAiCreditThresholds(learnerId, consumedCredits);
        return Ok(result);
    }

    /// <summary>
    /// Generates dynamic AI-powered academic competition question games and championship challenges.
    /// </summary>
    [HttpPost("competition/generate")]
    [ProducesResponseType(typeof(AcademicCompetitionResponseDto), StatusCodes.Status200OK)]
    public IActionResult GenerateCompetition([FromBody] AcademicCompetitionGenerationRequestDto request)
    {
        var result = _academicService.GenerateAiCompetition(request);
        return Ok(result);
    }

    /// <summary>
    /// Evaluates competition submissions, calculates server-authoritative weighted scores, and confirms tournament advancement.
    /// </summary>
    [HttpPost("competition/submit")]
    [ProducesResponseType(typeof(CompetitionResultDto), StatusCodes.Status200OK)]
    public IActionResult SubmitCompetition([FromBody] CompetitionSubmissionDto submission)
    {
        var result = _academicService.SubmitCompetitionAnswers(submission);
        return Ok(result);
    }

    /// <summary>
    /// Records tutor tax responsibility and statutory compliance policy acknowledgement and reference hash.
    /// </summary>
    [HttpPost("tutor/tax-policy/acknowledge")]
    [ProducesResponseType(typeof(TutorTaxAcknowledgementDto), StatusCodes.Status200OK)]
    public IActionResult AcknowledgeTaxPolicy([FromBody] TutorTaxAcknowledgementDto request)
    {
        var result = _academicService.AcknowledgeTaxPolicy(request);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves tutor tax policy acknowledgement status and server acceptance timestamp.
    /// </summary>
    [HttpGet("tutor/tax-policy/status/{tutorId}")]
    [ProducesResponseType(typeof(TutorTaxAcknowledgementDto), StatusCodes.Status200OK)]
    public IActionResult GetTaxStatus(string tutorId)
    {
        var result = _academicService.GetTaxAcknowledgementStatus(tutorId);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves authoritative server-managed tutor wallet balances and Wednesday payout dates.
    /// </summary>
    [HttpGet("tutor/wallet/{tutorId}")]
    [ProducesResponseType(typeof(TutorWalletDto), StatusCodes.Status200OK)]
    public IActionResult GetTutorWallet(string tutorId)
    {
        var result = _academicService.GetTutorWallet(tutorId);
        return Ok(result);
    }

    /// <summary>
    /// Accrues session earnings for verified eligible attendees under the tutor's active compensation tier.
    /// </summary>
    [HttpPost("tutor/earning/record")]
    [ProducesResponseType(typeof(TutorSessionEarningDto), StatusCodes.Status200OK)]
    public IActionResult RecordEarning([FromQuery] string tutorId = "tutor_001", [FromQuery] string subject = "Mathematics", [FromQuery] string grade = "Grade 12", [FromQuery] int verifiedAttendees = 18)
    {
        var result = _academicService.RecordSessionEarning(tutorId, subject, grade, verifiedAttendees);
        return Ok(result);
    }

    /// <summary>
    /// Submits a tutor withdrawal request and reserves the requested amount atomically in the tutor wallet.
    /// </summary>
    [HttpPost("tutor/withdrawal/request")]
    [ProducesResponseType(typeof(TutorWithdrawalRequestDto), StatusCodes.Status200OK)]
    public IActionResult RequestWithdrawal([FromQuery] string tutorId = "tutor_001", [FromQuery] decimal amountZAR = 1500.00m)
    {
        var result = _academicService.RequestTutorWithdrawal(tutorId, amountZAR);
        return Ok(result);
    }

    /// <summary>
    /// Generates the Every-Wednesday tutor payout batch and issues downloadable earnings statements.
    /// </summary>
    [HttpPost("payout/wednesday/batch")]
    [ProducesResponseType(typeof(TutorPayoutBatchDto), StatusCodes.Status200OK)]
    public IActionResult GenerateWednesdayPayoutBatch()
    {
        var result = _academicService.GenerateWednesdayPayoutBatch();
        return Ok(result);
    }

    /// <summary>
    /// Retrieves executive Owner Financial Intelligence, ring-fenced treasury reserves, and contribution margin.
    /// </summary>
    [HttpGet("owner/financial-intelligence")]
    [ProducesResponseType(typeof(OwnerFinancialIntelligenceDto), StatusCodes.Status200OK)]
    public IActionResult GetOwnerFinancialIntelligence()
    {
        var result = _academicService.GetOwnerFinancialIntelligence();
        return Ok(result);
    }

    /// <summary>
    /// Generates a professional branded Lamp of Wisdom™ Question Paper or Memorandum PDF export payload.
    /// </summary>
    [HttpPost("content/pdf/generate")]
    [ProducesResponseType(typeof(PdfDocumentExportResponseDto), StatusCodes.Status200OK)]
    public IActionResult GeneratePdf([FromBody] PdfDocumentExportRequestDto request)
    {
        var result = _academicService.GenerateBrandedPdfExport(request);
        return Ok(result);
    }

    /// <summary>
    /// Exports a dual ZIP package containing both the Question Paper PDF and Memorandum PDF.
    /// </summary>
    [HttpPost("content/pdf/download-zip")]
    [ProducesResponseType(typeof(DualPdfZipExportResponseDto), StatusCodes.Status200OK)]
    public IActionResult DownloadZip([FromBody] PdfDocumentExportRequestDto request)
    {
        var result = _academicService.GenerateDualPdfZipExport(request);
        return Ok(result);
    }

    /// <summary>
    /// Returns global Digital Library catalogue across CAPS, IEB, Cambridge, STEM, Humanities, Languages, & Commercial textbooks.
    /// </summary>
    [HttpGet("library/books")]
    [ProducesResponseType(typeof(List<LibraryBookDto>), StatusCodes.Status200OK)]
    public IActionResult GetLibraryCatalogue()
    {
        var result = _academicService.GetDigitalLibraryCatalogue();
        return Ok(result);
    }

    /// <summary>
    /// Initiates annual book access subscription purchase (R150 ZAR introductory default per book).
    /// </summary>
    [HttpPost("library/checkout")]
    [ProducesResponseType(typeof(LibraryBookSubscriptionDto), StatusCodes.Status200OK)]
    public IActionResult CheckoutBook([FromQuery] string learnerId = "learner_001", [FromQuery] string bookId = "book_math_g12")
    {
        var result = _academicService.PurchaseAnnualBookAccess(learnerId, bookId);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves active annual book access subscriptions for a specific learner identity.
    /// </summary>
    [HttpGet("library/my-books/{learnerId}")]
    [ProducesResponseType(typeof(List<LibraryBookDto>), StatusCodes.Status200OK)]
    public IActionResult GetMyBooks(string learnerId)
    {
        var result = _academicService.GetLearnerBooks(learnerId);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves secure online reading content with signed server tokens and dynamic security watermarking (Direct original PDF file downloads strictly blocked).
    /// </summary>
    [HttpGet("library/reading/{bookId}/content")]
    [ProducesResponseType(typeof(LibraryReadingContentDto), StatusCodes.Status200OK)]
    public IActionResult GetReadingContent([FromRoute] string bookId, [FromQuery] string learnerId = "learner_001")
    {
        var result = _academicService.GetSecureReadingContent(learnerId, bookId);
        return Ok(result);
    }

    /// <summary>
    /// Returns global curriculum frameworks (CAPS, IEB, Cambridge, IB, UK GCSE/A-Level, US AP).
    /// </summary>
    [HttpGet("curricula/frameworks")]
    [ProducesResponseType(typeof(List<GlobalCurriculumFrameworkDto>), StatusCodes.Status200OK)]
    public IActionResult GetCurriculaFrameworks()
    {
        var result = _academicService.GetGlobalCurriculaFrameworks();
        return Ok(result);
    }

    /// <summary>
    /// Returns consolidated Learner Dashboard Command Centre overview DTO.
    /// </summary>
    [HttpGet("dashboard/overview")]
    [ProducesResponseType(typeof(LearnerDashboardOverviewDto), StatusCodes.Status200OK)]
    public IActionResult GetDashboardOverview([FromQuery] string learnerId = "learner_001")
    {
        var result = _academicService.GetLearnerDashboardOverview(learnerId);
        return Ok(result);
    }

    /// <summary>
    /// Saves authoritative learner academic profile (Country, Curriculum, Grade, Subjects, Languages).
    /// </summary>
    [HttpPost("learner/profile/save")]
    [ProducesResponseType(typeof(LearnerAcademicProfileDto), StatusCodes.Status200OK)]
    public IActionResult SaveProfile([FromBody] LearnerAcademicProfileDto profile)
    {
        var result = _academicService.SaveLearnerAcademicProfile(profile);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves authoritative learner academic profile and subject/language selections.
    /// </summary>
    [HttpGet("learner/profile/{learnerId}")]
    [ProducesResponseType(typeof(LearnerAcademicProfileDto), StatusCodes.Status200OK)]
    public IActionResult GetProfile(string learnerId)
    {
        var result = _academicService.GetLearnerAcademicProfile(learnerId);
        return Ok(result);
    }

    /// <summary>
    /// Returns active Group Study Hub groups for the authenticated learner.
    /// </summary>
    [HttpGet("group-study/groups")]
    [ProducesResponseType(typeof(List<GroupStudyGroupDto>), StatusCodes.Status200OK)]
    public IActionResult GetGroupStudyGroups([FromQuery] string learnerId = "learner_001")
    {
        var result = _academicService.GetLearnerStudyGroups(learnerId);
        return Ok(result);
    }

    /// <summary>
    /// Creates a new collaborative Group Study Hub group with a unique group code (e.g. MATH2024).
    /// </summary>
    [HttpPost("group-study/create")]
    [ProducesResponseType(typeof(GroupStudyGroupDto), StatusCodes.Status200OK)]
    public IActionResult CreateGroupStudyGroup([FromBody] GroupStudyGroupDto request)
    {
        var result = _academicService.CreateGroupStudyGroup(request);
        return Ok(result);
    }

    /// <summary>
    /// Joins a Group Study Hub group via human-readable group code (e.g. MATH2024).
    /// </summary>
    [HttpPost("group-study/join")]
    [ProducesResponseType(typeof(GroupStudyMembershipDto), StatusCodes.Status200OK)]
    public IActionResult JoinGroupStudyGroup([FromQuery] string learnerId = "learner_001", [FromQuery] string groupCode = "MATH2024")
    {
        var result = _academicService.JoinGroupStudyGroup(learnerId, groupCode);
        return Ok(result);
    }

    /// <summary>
    /// Sends a real-time Group Study Hub discussion message or Socratic AI Tutor prompt.
    /// </summary>
    [HttpPost("group-study/messages/send")]
    [ProducesResponseType(typeof(GroupStudyMessageDto), StatusCodes.Status200OK)]
    public IActionResult SendGroupMessage([FromQuery] string groupId = "grp_math_001", [FromQuery] string senderUserId = "learner_001", [FromQuery] string content = "Let's review derivatives!")
    {
        var result = _academicService.SendGroupMessage(groupId, senderUserId, content);
        return Ok(result);
    }

    /// <summary>
    /// Generates a collaborative Group Study practice quiz with 4-tier mastery integration.
    /// </summary>
    [HttpPost("group-study/quiz/generate")]
    [ProducesResponseType(typeof(GroupStudyQuizDto), StatusCodes.Status200OK)]
    public IActionResult GenerateGroupQuiz([FromQuery] string groupId = "grp_math_001", [FromQuery] string topic = "Calculus - Derivatives", [FromQuery] int totalMarks = 30)
    {
        var result = _academicService.GenerateGroupQuiz(groupId, topic, totalMarks);
        return Ok(result);
    }
}
