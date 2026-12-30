using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Extensions;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/academic")]
public class AcademicController : ControllerBase
{
    private readonly IAcademicIntelligenceService _academicService;
    private readonly ICurriculumCatalogueService _curriculumCatalogue;
    private readonly ILibraryRentalService _libraryRentalService;
    private readonly ILogger<AcademicController> _logger;
    private readonly LampDbContext _db;

    public AcademicController(
        IAcademicIntelligenceService academicService,
        ICurriculumCatalogueService curriculumCatalogue,
        ILibraryRentalService libraryRentalService,
        ILogger<AcademicController> logger,
        LampDbContext db)
    {
        _academicService = academicService;
        _curriculumCatalogue = curriculumCatalogue;
        _libraryRentalService = libraryRentalService;
        _logger = logger;
        _db = db;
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
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<CurriculumSubjectRecordDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSubjects(
        [FromQuery] string? country,
        [FromQuery] string? educationSystem,
        [FromQuery] string? curriculum,
        [FromQuery] int? grade = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(country) ||
            string.IsNullOrWhiteSpace(educationSystem) ||
            string.IsNullOrWhiteSpace(curriculum) ||
            grade is null or < 4 or > 12)
        {
            return BadRequest(new { message = "Country, framework education system, curriculum, and a grade from 4 through 12 are required." });
        }

        var subjects = await _curriculumCatalogue.GetSubjectsAsync(country, educationSystem, curriculum, grade.Value, cancellationToken);
        return Ok(subjects);
    }

    [HttpGet("learner/subjects")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLearnerOfficialSubjects(CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }

        var academicYear = DateTime.UtcNow.Year;
        var subjects = await _curriculumCatalogue.GetLearnerOfficialSubjectRecordsAsync(
            learnerId,
            academicYear,
            cancellationToken);

        return Ok(new { academicYear, subjects });
    }

    /// <summary>
    /// Returns source and verification metadata for curriculum administrators.
    /// </summary>
    [HttpGet("curriculum/verification")]
    [Authorize(Policy = "PlatformOwner")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurriculumVerificationRegister(
        [FromQuery] string country = "South Africa",
        [FromQuery] string educationSystem = "South African National Curriculum Statement (NCS)",
        [FromQuery] string curriculum = "CAPS",
        [FromQuery] int? grade = null,
        CancellationToken cancellationToken = default)
    {
        if (grade is null or < 4 or > 12)
        {
            return BadRequest(new { message = "A grade from 4 through 12 is required." });
        }

        var subjects = await _curriculumCatalogue.GetSubjectsAsync(country, educationSystem, curriculum, grade.Value, cancellationToken);
        var rules = await _curriculumCatalogue.GetPolicyRulesAsync(country, educationSystem, curriculum, grade.Value, cancellationToken);
        return Ok(new { subjects, rules });
    }

    /// <summary>
    /// Analyzes supplied learner marks without persisting an academic record.
    /// </summary>
    [HttpPost("results/submit")]
    [ProducesResponseType(typeof(AcademicDiagnosticReportDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult SubmitResults([FromBody] AcademicResultsSubmissionDto submission)
    {
        if (!CanAccessUser(submission.LearnerId))
        {
            return Forbid();
        }

        try
        {
            var report = _academicService.AnalyzePerformance(submission);
            return Ok(report);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    /// <summary>
    /// Generates intelligent personal study timetable with default 20-minute study session reminders.
    /// </summary>
    [HttpPost("timetable/generate")]
    [ProducesResponseType(typeof(List<StudyTimetableSessionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GenerateTimetable([FromBody] CartCalculationRequestDto request)
    {
        if (!CanAccessUser(request.LearnerId))
        {
            return Forbid();
        }

        var subjects = await _curriculumCatalogue.GetLearnerOfficialSubjectsAsync(
            request.LearnerId,
            DateTime.UtcNow.Year,
            HttpContext.RequestAborted);
        if (subjects.Count == 0)
        {
            return Conflict(new { message = "No verified official subject enrolments are available for this learner and academic year." });
        }

        var sessions = _academicService.GenerateStudyTimetable(request.LearnerId, subjects.ToList());
        return Ok(sessions);
    }

    /// <summary>
    /// Grade progression is unavailable until authoritative curriculum-specific promotion policies are configured.
    /// </summary>
    [HttpPost("progression/evaluate")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult EvaluateProgression([FromBody] AcademicResultsSubmissionDto submission)
    {
        if (!CanAccessUser(submission.LearnerId))
        {
            return Forbid();
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            code = "GRADE_PROGRESSION_UNAVAILABLE",
            message = "Grade progression cannot be assessed until authoritative curriculum-specific promotion rules are configured."
        });
    }

    /// <summary>
    /// Calculates South African APS score and matches university course eligibility & career pathways.
    /// </summary>
    [HttpPost("aps/calculate")]
    [Authorize]
    [ProducesResponseType(typeof(ApsCareerPathwayDto), StatusCodes.Status200OK)]
    public IActionResult CalculateAps([FromBody] ApsCalculationRequestDto submission)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Unauthorized();
        }

        if (!CanAccessUser(submission.LearnerId))
        {
            return Forbid();
        }

        try
        {
            var result = _academicService.CalculateApsAndPathways(submission);
            return Ok(result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    /// <summary>
    /// Calculates global university course eligibility and international career pathways for home and destination study countries.
    /// </summary>
    [HttpPost("global-careers/calculate")]
    [ProducesResponseType(typeof(GlobalCareerGuidanceResponseDto), StatusCodes.Status200OK)]
    public IActionResult CalculateGlobalCareers([FromBody] GlobalCareerGuidanceRequestDto request)
    {
        if (!CanAccessUser(request.LearnerId))
        {
            return Forbid();
        }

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
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Tutor onboarding is unavailable until identity verification, durable onboarding records, and payment verification are configured."
        });
    }

    /// <summary>
    /// Evaluates tutor subject-grade qualification assessment and enforces mandatory 89% pass mark threshold.
    /// </summary>
    [HttpPost("tutor/qualification/submit")]
    [ProducesResponseType(typeof(TutorQualificationDto), StatusCodes.Status200OK)]
    public IActionResult SubmitQualification([FromBody] TutorAssessmentSubmissionDto submission)
    {
        if (!CanAccessUser(submission.TutorId))
        {
            return Forbid();
        }

        var result = _academicService.EvaluateTutorQualification(submission);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves verified academic qualifications for a specific tutor identity.
    /// </summary>
    [HttpGet("tutor/qualifications/{tutorId}")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetTutorQualifications(string tutorId)
    {
        if (!User.IsInRole(PlatformRoleCodes.PlatformOwner) && !User.HasUserId(tutorId))
        {
            return Forbid();
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Tutor qualifications are unavailable until verified records are stored durably."
        });
    }

    /// <summary>
    /// Establishes learner academic starting baseline for a specific subject, grade, and curriculum.
    /// </summary>
    [HttpPost("learner/baseline")]
    [ProducesResponseType(typeof(LearnerAcademicBaselineDto), StatusCodes.Status200OK)]
    public IActionResult CreateBaseline([FromBody] LearnerAcademicBaselineDto request)
    {
        if (!User.IsInRole(PlatformRoleCodes.PlatformOwner) && !User.HasUserId(request.LearnerId))
        {
            return Forbid();
        }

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
        if (!User.IsInRole(PlatformRoleCodes.PlatformOwner) &&
            (!User.IsInRole("parent") || !User.HasUserId(complaint.ParentId)))
        {
            return Forbid();
        }

        var result = _academicService.SubmitParentComplaint(complaint);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves multidimensional performance snapshot, punctuality rate, and quality status for a tutor.
    /// </summary>
    [HttpGet("tutor/performance/{tutorId}")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetTutorPerformance(string tutorId)
    {
        if (!User.IsInRole(PlatformRoleCodes.PlatformOwner) && !User.HasUserId(tutorId))
        {
            return Forbid();
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Tutor performance metrics are unavailable until verified performance records are stored durably."
        });
    }

    /// <summary>
    /// Learner AI credit balances remain unavailable until usage and allowance records are persisted.
    /// </summary>
    [HttpGet("learner/credits/{learnerId}")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetLearnerCredits(string learnerId)
    {
        if (!User.IsInRole(PlatformRoleCodes.PlatformOwner) && !User.HasUserId(learnerId))
        {
            return Forbid();
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            code = "LEARNER_CREDIT_DATA_UNAVAILABLE",
            message = "Learner AI credit balances are unavailable until they are backed by authoritative persisted usage and allowance records."
        });
    }

    /// <summary>
    /// Learner AI credit forecasts remain unavailable until they can be calculated from persisted usage.
    /// </summary>
    [HttpGet("learner/forecast/{learnerId}")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetLearnerForecast(string learnerId)
    {
        if (!User.IsInRole(PlatformRoleCodes.PlatformOwner) && !User.HasUserId(learnerId))
        {
            return Forbid();
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            code = "LEARNER_CREDIT_FORECAST_UNAVAILABLE",
            message = "Learner AI credit forecasts are unavailable until they can be calculated from authoritative persisted usage records."
        });
    }

    /// <summary>
    /// Evaluates 50%, 75%, 90%, and 100% credit consumption thresholds and queues automated notification alerts.
    /// </summary>
    [HttpPost("learner/credits/threshold-evaluate")]
    [ProducesResponseType(typeof(AiCreditThresholdAlertDto), StatusCodes.Status200OK)]
    public IActionResult EvaluateCreditThresholds([FromQuery] string learnerId = "learner_001", [FromQuery] int consumedCredits = 750)
    {
        if (!CanAccessUser(learnerId))
        {
            return Forbid();
        }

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
        if (!CanAccessUser(request.LearnerId))
        {
            return Forbid();
        }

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
        if (!CanAccessUser(submission.LearnerId))
        {
            return Forbid();
        }

        var result = _academicService.SubmitCompetitionAnswers(submission);
        return Ok(result);
    }

    /// <summary>
    /// Records tutor tax responsibility and statutory compliance policy acknowledgement and reference hash.
    /// </summary>
    [HttpPost("tutor/tax-policy/acknowledge")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    public IActionResult AcknowledgeTaxPolicy([FromBody] TutorTaxAcknowledgementDto request)
    {
        if (!User.HasUserId(request.TutorId))
        {
            return Forbid();
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Tutor tax acknowledgements are unavailable until an auditable, durable acceptance workflow is configured."
        });
    }

    /// <summary>
    /// Retrieves tutor tax policy acknowledgement status and server acceptance timestamp.
    /// </summary>
    [HttpGet("tutor/tax-policy/status/{tutorId}")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetTaxStatus(string tutorId)
    {
        if (!User.IsInRole(PlatformRoleCodes.PlatformOwner) && !User.HasUserId(tutorId))
        {
            return Forbid();
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Tutor tax status is unavailable until acknowledgements are stored durably."
        });
    }

    /// <summary>
    /// Retrieves authoritative server-managed tutor wallet balances and Wednesday payout dates.
    /// </summary>
    [HttpGet("tutor/wallet/{tutorId}")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetTutorWallet(string tutorId)
    {
        if (!User.IsInRole(PlatformRoleCodes.PlatformOwner) && !User.HasUserId(tutorId))
        {
            return Forbid();
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Tutor wallet balances are unavailable until backed by a verified, durable ledger."
        });
    }

    /// <summary>
    /// Accrues session earnings for verified eligible attendees under the tutor's active compensation tier.
    /// </summary>
    [HttpPost("tutor/earning/record")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    [Authorize(Policy = "PlatformOwner")]
    public IActionResult RecordEarning([FromQuery] string tutorId = "tutor_001", [FromQuery] string subject = "Mathematics", [FromQuery] string grade = "Grade 12", [FromQuery] int verifiedAttendees = 18)
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Tutor earnings are unavailable until attendance is verified and recorded in a durable ledger."
        });
    }

    /// <summary>
    /// Submits a tutor withdrawal request and reserves the requested amount atomically in the tutor wallet.
    /// </summary>
    [HttpPost("tutor/withdrawal/request")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    public IActionResult RequestWithdrawal([FromQuery] string tutorId, [FromQuery] decimal amountZAR = 1500.00m)
    {
        if (!User.HasUserId(tutorId))
        {
            return Forbid();
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Tutor withdrawals are disabled until a verified durable balance and approved payout provider are configured."
        });
    }

    /// <summary>
    /// Generates the Every-Wednesday tutor payout batch and issues downloadable earnings statements.
    /// </summary>
    [HttpPost("payout/wednesday/batch")]
    [Authorize(Policy = "PlatformOwner")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GenerateWednesdayPayoutBatch()
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Payout batches are disabled until a verified durable ledger and approved payout provider are configured."
        });
    }

    /// <summary>
    /// Retrieves executive Owner Financial Intelligence, ring-fenced treasury reserves, and contribution margin.
    /// </summary>
    [HttpGet("owner/financial-intelligence")]
    [Authorize(Policy = "PlatformOwner")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetOwnerFinancialIntelligence()
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Financial intelligence is unavailable until it can be computed from verified, durable transaction records."
        });
    }

    /// <summary>
    /// PDF export is unavailable until a real document renderer and durable archive are configured.
    /// </summary>
    [HttpPost("content/pdf/generate")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GeneratePdf([FromBody] PdfDocumentExportRequestDto request)
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "PDF export is unavailable until a real document renderer and durable content storage are configured."
        });
    }

    /// <summary>
    /// ZIP export is unavailable until real PDFs and durable archive storage are configured.
    /// </summary>
    [HttpPost("content/pdf/download-zip")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult DownloadZip([FromBody] PdfDocumentExportRequestDto request)
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "ZIP export is unavailable until real PDF generation and durable archive storage are configured."
        });
    }

    /// <summary>
    /// Returns global Digital Library catalogue across CAPS, IEB, Cambridge, STEM, Humanities, Languages, & Commercial textbooks.
    /// </summary>
    [HttpGet("library/books")]
    [ProducesResponseType(typeof(List<LibraryBookDto>), StatusCodes.Status200OK)]
    public IActionResult GetLibraryCatalogue([FromQuery] string learnerId)
    {
        if (!User.HasUserId(learnerId))
        {
            return Forbid();
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Use the verified rental catalogue endpoint. The legacy annual-purchase catalogue is unavailable."
        });
    }

    /// <summary>
    /// Validates subject eligibility before checking out a library book.
    /// </summary>
    [HttpPost("library/checkout")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult CheckoutBook([FromQuery] string learnerId, [FromQuery] string bookId)
    {
        if (!User.HasUserId(learnerId))
        {
            return Forbid();
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Annual book checkout is unavailable. Use the multi-book rental cart; payment is not activated."
        });
    }

    /// <summary>
    /// Retrieves active annual book access subscriptions for a specific learner identity.
    /// </summary>
    [HttpGet("library/my-books/{learnerId}")]
    [ProducesResponseType(typeof(List<LibraryBookDto>), StatusCodes.Status200OK)]
    public IActionResult GetMyBooks(string learnerId)
    {
        if (!User.HasUserId(learnerId))
        {
            return Forbid();
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "The legacy annual bookshelf is unavailable. Use the verified rental entitlements endpoint."
        });
    }

    /// <summary>
    /// Retrieves secure online reading content with signed server tokens and dynamic security watermarking (Direct original PDF file downloads strictly blocked).
    /// </summary>
    [HttpGet("library/reading/{bookId}/content")]
    [ProducesResponseType(typeof(LibraryReadingContentDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReadingContent(
        [FromRoute] string bookId,
        [FromQuery] string learnerId,
        CancellationToken cancellationToken)
    {
        if (!User.HasUserId(learnerId))
        {
            return Forbid();
        }

        try
        {
            await _libraryRentalService.EnsureReaderAccessAsync(learnerId, bookId, cancellationToken);
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return RentalWorkflowError(exception);
        }
    }

    [HttpGet("library/catalogue/books")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    public async Task<IActionResult> GetVerifiedLibraryCatalogue(
        [FromQuery] int? academicYear,
        CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }
        try
        {
            var books = await _libraryRentalService.GetCatalogueAsync(
                learnerId,
                academicYear ?? DateTime.UtcNow.Year,
                cancellationToken);
            return Ok(books);
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return RentalWorkflowError(exception);
        }
    }

    [HttpGet("library/cart")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    public async Task<IActionResult> GetLibraryRentalCart(
        [FromQuery] string? premiumProductId,
        CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }
        try
        {
            return Ok(await _libraryRentalService.GetCartAsync(learnerId, premiumProductId, cancellationToken));
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return RentalWorkflowError(exception);
        }
    }

    [HttpPost("library/cart/items")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    public async Task<IActionResult> AddLibraryRentalCartItem(
        [FromBody] AddLibraryRentalCartItemRequest request,
        CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }
        if (request is null || string.IsNullOrWhiteSpace(request.BookId))
        {
            return BadRequest(new { code = "INVALID_LIBRARY_RENTAL_REQUEST", message = "A book edition ID is required." });
        }
        try
        {
            return Ok(await _libraryRentalService.AddToCartAsync(learnerId, request.BookId, cancellationToken));
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return RentalWorkflowError(exception);
        }
    }

    [HttpDelete("library/cart/items/{bookId}")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    public async Task<IActionResult> RemoveLibraryRentalCartItem(
        [FromRoute] string bookId,
        CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }
        try
        {
            return Ok(await _libraryRentalService.RemoveFromCartAsync(learnerId, bookId, cancellationToken));
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return RentalWorkflowError(exception);
        }
    }

    [HttpGet("library/premium-offers")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    public async Task<IActionResult> GetLibraryPremiumOffers(CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }
        try
        {
            return Ok(await _libraryRentalService.GetPremiumOffersAsync(learnerId, cancellationToken));
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return RentalWorkflowError(exception);
        }
    }

    [HttpPost("library/orders")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    public async Task<IActionResult> CreateLibraryRentalOrder(
        [FromBody] CreateLibraryRentalOrderRequest request,
        CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }
        try
        {
            var order = await _libraryRentalService.CreateOrderAsync(learnerId, request, cancellationToken);
            return CreatedAtAction(
                nameof(GetLibraryRentalOrder),
                new { orderId = order.OrderId },
                order);
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return RentalWorkflowError(exception);
        }
    }

    [HttpGet("library/orders/{orderId:guid}")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    public async Task<IActionResult> GetLibraryRentalOrder(
        [FromRoute] Guid orderId,
        CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }
        try
        {
            return Ok(await _libraryRentalService.GetOrderAsync(learnerId, orderId, cancellationToken));
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return RentalWorkflowError(exception);
        }
    }

    [HttpGet("library/my-rentals")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    public async Task<IActionResult> GetMyLibraryRentals(CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }
        try
        {
            return Ok(await _libraryRentalService.GetMyRentalsAsync(learnerId, cancellationToken));
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return RentalWorkflowError(exception);
        }
    }

    [HttpPost("library/catalogue/books")]
    [Authorize(Policy = "LibraryBookSubmitter")]
    public async Task<IActionResult> SubmitLibraryBook(
        [FromBody] SubmitLibraryBookRequest request,
        CancellationToken cancellationToken)
    {
        var submitterId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(submitterId))
        {
            return Unauthorized();
        }
        try
        {
            var bookId = await _libraryRentalService.SubmitBookAsync(submitterId, request, cancellationToken);
            return Accepted(new { bookId, status = "PENDING_REVIEW" });
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return RentalWorkflowError(exception);
        }
    }

    [HttpPost("library/catalogue/books/{bookId}/prices")]
    [Authorize(Policy = "PlatformOwner")]
    public async Task<IActionResult> SubmitLibraryRentalPrice(
        [FromRoute] string bookId,
        [FromBody] SubmitLibraryRentalPriceRequest request,
        CancellationToken cancellationToken)
    {
        var submitterId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(submitterId))
        {
            return Unauthorized();
        }
        try
        {
            var priceId = await _libraryRentalService.SubmitPriceAsync(
                submitterId,
                bookId,
                request,
                cancellationToken);
            return Accepted(new { priceId, status = "PENDING_REVIEW" });
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return RentalWorkflowError(exception);
        }
    }

    [HttpPost("library/catalogue/books/{bookId}/review")]
    [Authorize(Policy = "PlatformOwner")]
    public async Task<IActionResult> ReviewLibraryBook(
        [FromRoute] string bookId,
        [FromBody] ReviewLibraryCatalogueRequest request,
        CancellationToken cancellationToken)
    {
        var reviewerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(reviewerId))
        {
            return Unauthorized();
        }
        try
        {
            await _libraryRentalService.ReviewBookAsync(reviewerId, bookId, request, cancellationToken);
            return NoContent();
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return RentalWorkflowError(exception);
        }
    }

    [HttpPost("library/catalogue/prices/{priceId:guid}/review")]
    [Authorize(Policy = "PlatformOwner")]
    public async Task<IActionResult> ReviewLibraryRentalPrice(
        [FromRoute] Guid priceId,
        [FromBody] ReviewLibraryCatalogueRequest request,
        CancellationToken cancellationToken)
    {
        var reviewerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(reviewerId))
        {
            return Unauthorized();
        }
        try
        {
            await _libraryRentalService.ReviewPriceAsync(reviewerId, priceId, request, cancellationToken);
            return NoContent();
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return RentalWorkflowError(exception);
        }
    }

    [HttpPost("library/premium-products")]
    [Authorize(Policy = "PlatformOwner")]
    public async Task<IActionResult> SubmitLibraryPremiumProduct(
        [FromBody] SubmitLibraryPremiumProductRequest request,
        CancellationToken cancellationToken)
    {
        var submitterId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(submitterId))
        {
            return Unauthorized();
        }
        try
        {
            await _libraryRentalService.SubmitPremiumProductAsync(submitterId, request, cancellationToken);
            return Accepted(new { productId = request.ProductId, status = "PENDING_REVIEW" });
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return RentalWorkflowError(exception);
        }
    }

    [HttpPost("library/premium-products/{productId}/review")]
    [Authorize(Policy = "PlatformOwner")]
    public async Task<IActionResult> ReviewLibraryPremiumProduct(
        [FromRoute] string productId,
        [FromBody] ReviewLibraryCatalogueRequest request,
        CancellationToken cancellationToken)
    {
        var reviewerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(reviewerId))
        {
            return Unauthorized();
        }
        try
        {
            await _libraryRentalService.ReviewPremiumProductAsync(reviewerId, productId, request, cancellationToken);
            return NoContent();
        }
        catch (LibraryRentalWorkflowException exception)
        {
            return RentalWorkflowError(exception);
        }
    }

    [HttpGet("library/catalogue/pending-review")]
    [Authorize(Policy = "PlatformOwner")]
    public async Task<IActionResult> GetPendingLibraryCatalogueReviews(CancellationToken cancellationToken)
    {
        var pendingBooks = await _db.LibraryBookEditions
            .AsNoTracking()
            .Where(item => item.Status == "PENDING_REVIEW")
            .OrderBy(item => item.SubmittedAtUtc)
            .Select(item => new
            {
                item.BookId,
                item.SubjectId,
                item.EditionIdentifier,
                item.Title,
                item.Author,
                item.Publisher,
                item.Isbn,
                item.Language,
                item.PublisherLicenseReference,
                item.PublisherLicenseExpiresAtUtc,
                item.SourceDocument,
                item.SourceUrl,
                item.SubmittedByUserId,
                item.SubmittedAtUtc
            })
            .ToListAsync(cancellationToken);
        var pendingPrices = await _db.LibraryRentalPrices
            .AsNoTracking()
            .Where(item => item.Status == "PENDING_REVIEW")
            .OrderBy(item => item.SubmittedAtUtc)
            .Select(item => new
            {
                item.PriceId,
                item.BookId,
                item.RentalPriceCents,
                item.TaxIncludedCents,
                item.Currency,
                item.RentalDurationMonths,
                item.InstallmentCount,
                item.PaymentPlanEligible,
                item.CancellationTerms,
                item.RefundTerms,
                item.EffectiveFromUtc,
                item.EffectiveToUtc,
                item.SubmittedByUserId,
                item.SubmittedAtUtc
            })
            .ToListAsync(cancellationToken);
        var pendingPremiumProducts = await _db.LibraryPremiumProducts
            .AsNoTracking()
            .Where(item => item.Status == "PENDING_REVIEW")
            .OrderBy(item => item.SubmittedAtUtc)
            .Select(item => new
            {
                item.PremiumProductId,
                item.DisplayName,
                item.PriceCents,
                item.Currency,
                item.BillingFrequency,
                item.BillingDurationMonths,
                item.BenefitsJson,
                item.Terms,
                item.EffectiveFromUtc,
                item.EffectiveToUtc,
                item.SubmittedByUserId,
                item.SubmittedAtUtc
            })
            .ToListAsync(cancellationToken);
        return Ok(new { pendingBooks, pendingPrices, pendingPremiumProducts });
    }

    /// <summary>
    /// Returns country-specific and international framework metadata with verification status.
    /// </summary>
    [HttpGet("curricula/frameworks")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<CurriculumFrameworkDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurriculaFrameworks(
        [FromQuery] string countryCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(countryCode))
        {
            return BadRequest(new { message = "The learner's school-attendance country code is required." });
        }

        var result = await _curriculumCatalogue.GetFrameworksAsync(countryCode, cancellationToken);
        return Ok(result);
    }

    [HttpGet("curricula/countries")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<CurriculumJurisdictionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurriculumCountries(CancellationToken cancellationToken) =>
        Ok(await _curriculumCatalogue.GetJurisdictionsAsync(cancellationToken));

    [HttpGet("curricula/frameworks/{frameworkId}/stages")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<CurriculumStageDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurriculumStages(
        string frameworkId,
        CancellationToken cancellationToken) =>
        Ok(await _curriculumCatalogue.GetStagesAsync(frameworkId, cancellationToken));

    [HttpGet("curricula/frameworks/{frameworkId}/stages/{stageId}/subjects")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(CurriculumFrameworkCatalogueDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFrameworkSubjects(
        string frameworkId,
        string stageId,
        CancellationToken cancellationToken)
    {
        var catalogue = await _curriculumCatalogue.GetFrameworkCatalogueAsync(
            frameworkId, stageId, cancellationToken);
        return catalogue is null ? NotFound(new { message = "The selected framework stage is not in the curriculum registry." }) : Ok(catalogue);
    }

    /// <summary>
    /// Learner dashboard analytics remain unavailable until backed by authoritative persisted records.
    /// </summary>
    [HttpGet("dashboard/overview")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetDashboardOverview([FromQuery] string learnerId = "learner_001")
    {
        if (!CanAccessUser(learnerId))
        {
            return Forbid();
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            code = "LEARNER_DASHBOARD_DATA_UNAVAILABLE",
            message = "Academic performance, study activity, and learner dashboard metrics are unavailable until they are backed by authoritative persisted records."
        });
    }

    /// <summary>
    /// Saves authoritative learner academic profile (Country, Curriculum, Grade, Subjects, Languages).
    /// </summary>
    [HttpPost("learner/profile/save")]
    [ProducesResponseType(typeof(LearnerAcademicProfileDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> SaveProfile([FromBody] LearnerAcademicProfileDto profile, CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }
        if (!CanAccessUser(learnerId))
        {
            return Forbid();
        }

        if (profile.SubjectIds.Count == 0)
        {
            return BadRequest(new { code = "SUBJECT_SELECTION_REQUIRED", message = "Select subject records before submitting an academic profile." });
        }

        var countryCode = profile.CountryCode?.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(countryCode) || countryCode.Length != 2)
        {
            return BadRequest(new { code = "COUNTRY_REQUIRED", message = "Select a school-attendance country." });
        }
        if (profile.AcademicYear is < 2000 or > 2100)
        {
            return BadRequest(new { code = "INVALID_ACADEMIC_YEAR", message = "Select a supported academic year." });
        }

        var pathway = await _curriculumCatalogue.ValidatePathwayAsync(
            countryCode,
            profile.FrameworkId,
            profile.StageId,
            profile.Grade,
            profile.AcademicYear,
            profile.InstitutionId,
            cancellationToken);
        if (!pathway.IsValid)
        {
            return Conflict(new { code = pathway.ErrorCode, message = pathway.Message });
        }

        var selectionResult = await _curriculumCatalogue.ValidateFrameworkSelectionAsync(
            pathway,
            profile.AcademicYear,
            profile.SubjectIds,
            profile.InstitutionId,
            cancellationToken);
        if (!selectionResult.IsValid)
        {
            return Conflict(new { code = selectionResult.ErrorCode, message = selectionResult.Message });
        }

        var institutionStatus = "NOT_VERIFIED";
        if (profile.InstitutionId is not null)
        {
            var institution = await _db.Institutions
                .AsNoTracking()
                .Join(_db.Organisations.AsNoTracking(),
                    item => item.OrganisationId,
                    organisation => organisation.OrganisationId,
                    (item, organisation) => new { item.InstitutionId, organisation.Status })
                .SingleOrDefaultAsync(item => item.InstitutionId == profile.InstitutionId, cancellationToken);
            institutionStatus = institution?.Status == IdentityStatusCodes.Active
                ? "VERIFIED"
                : "PENDING_VERIFICATION";
        }

        var effectiveFrom = new DateOnly(profile.AcademicYear, 1, 1);
        var previousSelection = await _db.LearnerSubjectSelections
            .Where(item => item.LearnerId == learnerId &&
                           item.AcademicYear == profile.AcademicYear &&
                           item.Status != "WITHDRAWN")
            .OrderByDescending(item => item.SubmittedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);
        if (previousSelection is not null)
        {
            previousSelection.Status = "SUPERSEDED";
            previousSelection.EffectiveTo = effectiveFrom.AddDays(-1);
            previousSelection.UpdatedAtUtc = DateTime.UtcNow;
        }

        var selection = new LearnerSubjectSelectionEntity
        {
            LearnerId = learnerId,
            CountryCode = countryCode,
            InstitutionId = profile.InstitutionId,
            InstitutionName = string.IsNullOrWhiteSpace(profile.InstitutionName) ? null : profile.InstitutionName.Trim(),
            FrameworkId = pathway.Framework!.FrameworkId,
            StageId = pathway.Stage?.StageId,
            AcademicPathway = profile.AcademicPathway.Trim().ToUpperInvariant(),
            AcademicYear = profile.AcademicYear,
            SubjectIdsJson = JsonSerializer.Serialize(profile.SubjectIds),
            HomeLanguageSubjectId = profile.HomeLanguageSubjectId,
            FirstAdditionalLanguageSubjectId = profile.FirstAdditionalLanguageSubjectId,
            PreferredCommunicationLanguage = string.IsNullOrWhiteSpace(profile.PreferredCommunicationLanguage)
                ? "English"
                : profile.PreferredCommunicationLanguage.Trim(),
            Status = "LEARNER_SELECTED",
            EffectiveFrom = effectiveFrom,
            PreviousSelectionId = previousSelection?.SelectionId,
            SubmittedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
        _db.LearnerSubjectSelections.Add(selection);

        var previousProfile = await _db.LearnerAcademicProfiles
            .SingleOrDefaultAsync(item => item.LearnerId == learnerId && item.AcademicYear == profile.AcademicYear, cancellationToken);
        if (previousProfile is not null)
        {
            previousProfile.CountryCode = countryCode;
            previousProfile.InstitutionId = profile.InstitutionId;
            previousProfile.InstitutionName = selection.InstitutionName;
            previousProfile.InstitutionVerificationStatus = institutionStatus;
            previousProfile.FrameworkId = selection.FrameworkId;
            previousProfile.StageId = selection.StageId;
            previousProfile.AcademicPathway = selection.AcademicPathway;
            previousProfile.HomeLanguageSubjectId = selection.HomeLanguageSubjectId ?? string.Empty;
            previousProfile.FirstAdditionalLanguageSubjectId = selection.FirstAdditionalLanguageSubjectId ?? string.Empty;
            previousProfile.PreferredCommunicationLanguage = selection.PreferredCommunicationLanguage;
            previousProfile.Status = "LEARNER_SELECTED";
            previousProfile.ActiveSelectionId = selection.SelectionId;
            previousProfile.EffectiveFrom = effectiveFrom;
            previousProfile.UpdatedAtUtc = DateTime.UtcNow;
        }
        else
        {
            _db.LearnerAcademicProfiles.Add(new LearnerAcademicProfileEntity
            {
                LearnerId = learnerId,
                CountryCode = countryCode,
                InstitutionId = profile.InstitutionId,
                InstitutionName = selection.InstitutionName,
                InstitutionVerificationStatus = institutionStatus,
                FrameworkId = selection.FrameworkId,
                StageId = selection.StageId,
                AcademicPathway = selection.AcademicPathway,
                AcademicYear = profile.AcademicYear,
                HomeLanguageSubjectId = selection.HomeLanguageSubjectId ?? string.Empty,
                FirstAdditionalLanguageSubjectId = selection.FirstAdditionalLanguageSubjectId ?? string.Empty,
                PreferredCommunicationLanguage = selection.PreferredCommunicationLanguage,
                Status = "LEARNER_SELECTED",
                ActiveSelectionId = selection.SelectionId,
                EffectiveFrom = effectiveFrom,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            });
        }

        _db.Set<LearnerCurriculumPathwayEntity>().Add(new LearnerCurriculumPathwayEntity
        {
            LearnerId = learnerId,
            CountryCode = countryCode,
            InstitutionId = profile.InstitutionId,
            FrameworkId = selection.FrameworkId,
            StageId = selection.StageId,
            LocalGradeLabel = profile.Grade,
            AcademicYear = profile.AcademicYear,
            CurriculumVersion = pathway.Framework!.CurriculumVersion,
            Status = "PENDING_VERIFICATION",
            EffectiveFrom = effectiveFrom,
            CreatedAtUtc = DateTime.UtcNow
        });

        await _db.SaveChangesAsync(cancellationToken);
        return Ok(await BuildAcademicProfileDtoAsync(learnerId, profile.AcademicYear, cancellationToken));
    }

    /// <summary>
    /// Retrieves authoritative learner academic profile and subject/language selections.
    /// </summary>
    [HttpGet("learner/profile/{learnerId}")]
    [ProducesResponseType(typeof(LearnerAcademicProfileDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProfile(string learnerId, [FromQuery] int? academicYear, CancellationToken cancellationToken)
    {
        if (!CanAccessUser(learnerId))
        {
            return Forbid();
        }

        var year = academicYear ?? DateTime.UtcNow.Year;
        var profile = await BuildAcademicProfileDtoAsync(learnerId, year, cancellationToken);
        if (profile is null)
        {
            return NotFound(new { code = "ACADEMIC_PROFILE_NOT_FOUND", message = "No academic profile has been submitted for this learner and academic year." });
        }
        return Ok(profile);
    }

    [AllowAnonymous]
    [HttpGet("institutions/search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchInstitutions(
        [FromQuery] string? query,
        [FromQuery] string? countryCode,
        CancellationToken cancellationToken)
    {
        var search = query?.Trim();
        var results = await (
            from institution in _db.Institutions.AsNoTracking()
            join organisation in _db.Organisations.AsNoTracking()
                on institution.OrganisationId equals organisation.OrganisationId
            where organisation.Status == IdentityStatusCodes.Active &&
                  (string.IsNullOrWhiteSpace(search) ||
                   organisation.Name.ToLower().Contains(search.ToLower()))
            select new
            {
                institution.InstitutionId,
                InstitutionName = organisation.Name,
                institution.InstitutionType,
                institution.RegistrationNumber
            }).Take(50).ToListAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(countryCode))
        {
            var normalizedCountry = countryCode.Trim().ToUpperInvariant();
            results = results.Where(item =>
                _db.Institutions.AsNoTracking()
                    .Any(institution => institution.InstitutionId == item.InstitutionId))
                .ToList();
        }

        return Ok(results);
    }

    [Authorize(Policy = "SchoolGovernance")]
    [HttpPost("learner/profile/selections/{selectionId}/school-confirm")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SchoolConfirmSelection(
        Guid selectionId,
        CancellationToken cancellationToken)
    {
        var selection = await _db.LearnerSubjectSelections
            .SingleOrDefaultAsync(item => item.SelectionId == selectionId, cancellationToken);
        if (selection is null)
        {
            return NotFound(new { code = "ACADEMIC_SELECTION_NOT_FOUND", message = "The academic subject selection could not be found." });
        }
        if (selection.Status is "OFFICIALLY_ENROLLED" or "WITHDRAWN" or "SUPERSEDED")
        {
            return Conflict(new { code = "ACADEMIC_SELECTION_STATE_CHANGED", message = "This selection can no longer be school-confirmed." });
        }

        var reviewerId = User.GetAuthenticatedUserId();
        selection.Status = "SCHOOL_CONFIRMED";
        selection.ConfirmedByUserId = reviewerId;
        selection.ConfirmedAtUtc = DateTime.UtcNow;
        selection.UpdatedAtUtc = DateTime.UtcNow;

        var profile = await _db.LearnerAcademicProfiles
            .SingleOrDefaultAsync(item =>
                item.LearnerId == selection.LearnerId &&
                item.AcademicYear == selection.AcademicYear,
                cancellationToken);
        if (profile is not null)
        {
            profile.Status = "SCHOOL_CONFIRMED";
            profile.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(cancellationToken);
        var result = await BuildAcademicProfileDtoAsync(selection.LearnerId, selection.AcademicYear, cancellationToken);
        return Ok(result);
    }

    [Authorize(Policy = "PlatformOwner")]
    [HttpPost("learner/profile/selections/{selectionId}/officialise")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> OfficialiseSelection(
        Guid selectionId,
        CancellationToken cancellationToken)
    {
        var selection = await _db.LearnerSubjectSelections
            .SingleOrDefaultAsync(item => item.SelectionId == selectionId, cancellationToken);
        if (selection is null)
        {
            return NotFound(new { code = "ACADEMIC_SELECTION_NOT_FOUND", message = "The academic subject selection could not be found." });
        }
        if (selection.Status != "SCHOOL_CONFIRMED")
        {
            return Conflict(new { code = "SCHOOL_CONFIRMATION_REQUIRED", message = "A selection must be school-confirmed before it becomes an official enrolment." });
        }

        var subjectIds = JsonSerializer.Deserialize<List<string>>(selection.SubjectIdsJson) ?? new List<string>();
        var records = await _db.CurriculumSubjectRecords
            .AsNoTracking()
            .Where(subject => subjectIds.Contains(subject.SubjectId))
            .ToListAsync(cancellationToken);
        if (records.Count != subjectIds.Count ||
            records.Any(subject =>
                !subject.IsSelectable ||
                !subject.ApprovedForSelection ||
                subject.VerificationStatus != "APPROVED_FOR_USE"))
        {
            return Conflict(new { code = "SUBJECT_SELECTION_NOT_APPROVED", message = "The selected subjects cannot be officially enrolled." });
        }

        var effectiveFrom = selection.EffectiveFrom;
        var activeEnrollments = await _db.LearnerSubjectEnrollments
            .Where(item =>
                item.LearnerId == selection.LearnerId &&
                item.AcademicYear == selection.AcademicYear &&
                item.Status == "ACTIVE")
            .ToListAsync(cancellationToken);
        foreach (var activeEnrollment in activeEnrollments)
        {
            activeEnrollment.Status = "WITHDRAWN";
            activeEnrollment.EffectiveTo = effectiveFrom.AddDays(-1);
        }

        foreach (var subjectId in subjectIds)
        {
            _db.LearnerSubjectEnrollments.Add(new LearnerSubjectEnrollmentEntity
            {
                LearnerId = selection.LearnerId,
                SubjectId = subjectId,
                InstitutionId = selection.InstitutionId,
                AcademicYear = selection.AcademicYear,
                Status = "ACTIVE",
                EffectiveFrom = effectiveFrom,
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        selection.Status = "OFFICIALLY_ENROLLED";
        selection.ConfirmedByUserId = User.GetAuthenticatedUserId();
        selection.ConfirmedAtUtc = DateTime.UtcNow;
        selection.UpdatedAtUtc = DateTime.UtcNow;

        var profile = await _db.LearnerAcademicProfiles
            .SingleOrDefaultAsync(item =>
                item.LearnerId == selection.LearnerId &&
                item.AcademicYear == selection.AcademicYear,
                cancellationToken);
        if (profile is not null)
        {
            profile.Status = "OFFICIALLY_ENROLLED";
            profile.UpdatedAtUtc = DateTime.UtcNow;
        }

        var pathways = await _db.Set<LearnerCurriculumPathwayEntity>()
            .Where(item =>
                item.LearnerId == selection.LearnerId &&
                item.AcademicYear == selection.AcademicYear &&
                item.Status != "SUPERSEDED")
            .ToListAsync(cancellationToken);
        foreach (var pathway in pathways)
        {
            pathway.Status = "ACTIVE";
        }

        await _db.SaveChangesAsync(cancellationToken);
        var result = await BuildAcademicProfileDtoAsync(selection.LearnerId, selection.AcademicYear, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Group Study listing is unavailable until groups and memberships are durably persisted.
    /// </summary>
    [HttpGet("group-study/groups")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetGroupStudyGroups([FromQuery] string learnerId = "learner_001")
    {
        if (!CanAccessUser(learnerId))
        {
            return Forbid();
        }

        return GroupStudyUnavailable();
    }

    /// <summary>
    /// Group Study creation is unavailable until groups are durably persisted.
    /// </summary>
    [HttpPost("group-study/create")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult CreateGroupStudyGroup([FromBody] GroupStudyGroupDto request)
    {
        if (!CanAccessUser(request.OwnerUserId))
        {
            return Forbid();
        }

        return GroupStudyUnavailable();
    }

    /// <summary>
    /// Group Study membership is unavailable until memberships are durably persisted.
    /// </summary>
    [HttpPost("group-study/join")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult JoinGroupStudyGroup([FromQuery] string learnerId = "learner_001", [FromQuery] string groupCode = "MATH2024")
    {
        if (!CanAccessUser(learnerId))
        {
            return Forbid();
        }

        return GroupStudyUnavailable();
    }

    /// <summary>
    /// Group Study messaging is unavailable until messages are durably persisted.
    /// </summary>
    [HttpPost("group-study/messages/send")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult SendGroupMessage([FromQuery] string groupId = "grp_math_001", [FromQuery] string senderUserId = "learner_001", [FromQuery] string content = "Let's review derivatives!")
    {
        if (!CanAccessUser(senderUserId))
        {
            return Forbid();
        }

        return GroupStudyUnavailable();
    }

    /// <summary>
    /// Group Study quizzes are unavailable until durable group membership and access checks are configured.
    /// </summary>
    [HttpPost("group-study/quiz/generate")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GenerateGroupQuiz([FromQuery] string groupId = "grp_math_001", [FromQuery] string topic = "Calculus - Derivatives", [FromQuery] int totalMarks = 30)
    {
        return GroupStudyUnavailable();
    }

    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [HttpGet("learner/subjects/{subjectId}/learning-map")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSubjectLearningMap(
        string subjectId,
        [FromQuery] int? academicYear,
        CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }

        var year = academicYear ?? DateTime.UtcNow.Year;
        var officialSubjects = await _curriculumCatalogue.GetLearnerOfficialSubjectRecordsAsync(
            learnerId,
            year,
            cancellationToken);
        var officialSubject = officialSubjects.SingleOrDefault(subject => subject.SubjectId == subjectId);
        if (officialSubject is null)
        {
            return Forbid();
        }

        var map = await _db.CurriculumLearningMaps
            .AsNoTracking()
            .SingleOrDefaultAsync(item =>
                item.SubjectId == subjectId &&
                item.Grade == officialSubject.Grade &&
                item.CurriculumVersion == officialSubject.CurriculumVersion &&
                item.Status == "APPROVED_FOR_USE",
                cancellationToken);
        if (map is null)
        {
            return Ok(new
            {
                subject = officialSubject,
                verifiedLearningMapAvailable = false,
                topics = Array.Empty<object>(),
                message = "A verified learning map is not yet available for this subject."
            });
        }

        var topics = await _db.CurriculumTopics
            .AsNoTracking()
            .Where(topic => topic.LearningMapId == map.LearningMapId && topic.Status == "APPROVED_FOR_USE")
            .OrderBy(topic => topic.SortOrder)
            .ToListAsync(cancellationToken);
        var topicIds = topics.Select(topic => topic.TopicId).ToList();
        var outcomes = await _db.CurriculumLearningOutcomes
            .AsNoTracking()
            .Where(outcome => topicIds.Contains(outcome.TopicId) && outcome.Status == "APPROVED_FOR_USE")
            .OrderBy(outcome => outcome.SortOrder)
            .ToListAsync(cancellationToken);

        return Ok(new
        {
            subject = officialSubject,
            verifiedLearningMapAvailable = true,
            learningMap = map,
            topics = topics.Select(topic => new
            {
                topic.TopicId,
                topic.ParentTopicId,
                topic.Title,
                topic.Description,
                topic.SortOrder,
                outcomes = outcomes
                    .Where(outcome => outcome.TopicId == topic.TopicId)
                    .OrderBy(outcome => outcome.SortOrder)
                    .Select(outcome => new
                    {
                        outcome.OutcomeId,
                        outcome.OutcomeCode,
                        outcome.Description,
                        outcome.CognitiveLevel
                    })
            })
        });
    }

    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [HttpPost("learner/research-notebook")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SaveResearchNotebookEntry(
        [FromBody] LearnerResearchNotebookRequest request,
        CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }
        if (string.IsNullOrWhiteSpace(request.SubjectId) ||
            string.IsNullOrWhiteSpace(request.Title) ||
            request.Title.Trim().Length > 180 ||
            request.AcademicYear is < 2000 or > 2100)
        {
            return BadRequest(new { code = "INVALID_RESEARCH_NOTEBOOK_ENTRY", message = "Provide a subject, title and valid academic year." });
        }

        var subject = (await _curriculumCatalogue.GetLearnerOfficialSubjectRecordsAsync(
            learnerId,
            request.AcademicYear,
            cancellationToken)).SingleOrDefault(item => item.SubjectId == request.SubjectId);
        if (subject is null)
        {
            return Forbid();
        }

        var sourcesJson = JsonSerializer.Serialize(request.Sources);
        var entry = new LearnerResearchNotebookEntity
        {
            LearnerId = learnerId,
            SubjectId = request.SubjectId,
            TopicId = request.TopicId,
            AcademicYear = request.AcademicYear,
            Title = request.Title.Trim(),
            UnderstandingNotes = request.UnderstandingNotes.Trim(),
            InterestsNotes = request.InterestsNotes.Trim(),
            ChallengesNotes = request.ChallengesNotes.Trim(),
            QuestionsNotes = request.QuestionsNotes.Trim(),
            SourcesJson = sourcesJson,
            AiAssistanceJson = "[]",
            Status = "DRAFT",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
        _db.LearnerResearchNotebooks.Add(entry);
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new
        {
            entry.NotebookEntryId,
            entry.SubjectId,
            entry.TopicId,
            entry.AcademicYear,
            entry.Title,
            entry.UnderstandingNotes,
            entry.InterestsNotes,
            entry.ChallengesNotes,
            entry.QuestionsNotes,
            sources = request.Sources,
            entry.Status,
            entry.CreatedAtUtc,
            entry.UpdatedAtUtc
        });
    }

    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [HttpGet("learner/research-notebook")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetResearchNotebook(
        [FromQuery] string? subjectId,
        [FromQuery] int? academicYear,
        CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }

        var year = academicYear ?? DateTime.UtcNow.Year;
        var query = _db.LearnerResearchNotebooks
            .AsNoTracking()
            .Where(entry => entry.LearnerId == learnerId && entry.AcademicYear == year);
        if (!string.IsNullOrWhiteSpace(subjectId))
        {
            query = query.Where(entry => entry.SubjectId == subjectId);
        }

        var entries = await query
            .OrderByDescending(entry => entry.UpdatedAtUtc)
            .ToListAsync(cancellationToken);
        return Ok(entries.Select(entry => new
        {
            entry.NotebookEntryId,
            entry.SubjectId,
            entry.TopicId,
            entry.AcademicYear,
            entry.Title,
            entry.UnderstandingNotes,
            entry.InterestsNotes,
            entry.ChallengesNotes,
            entry.QuestionsNotes,
            sources = JsonSerializer.Deserialize<List<ResearchSourceDto>>(entry.SourcesJson) ?? new List<ResearchSourceDto>(),
            entry.Status,
            entry.CreatedAtUtc,
            entry.UpdatedAtUtc
        }));
    }

    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [HttpPost("learner/independence/evidence")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RecordIndependenceEvidence(
        [FromBody] AcademicIndependenceEvidenceRequest request,
        CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }
        if (request.AssistanceLevel is not ("INDEPENDENT" or "GUIDED" or "SUPPORTED" or "FULLY_ASSISTED"))
        {
            return BadRequest(new { code = "INVALID_ASSISTANCE_LEVEL", message = "The assistance level is not recognised." });
        }
        if (string.IsNullOrWhiteSpace(request.ServiceName) || string.IsNullOrWhiteSpace(request.ActivityType))
        {
            return BadRequest(new { code = "INVALID_LEARNING_EVIDENCE", message = "Service and activity type are required." });
        }

        var subjects = await _curriculumCatalogue.GetLearnerOfficialSubjectRecordsAsync(
            learnerId,
            request.AcademicYear,
            cancellationToken);
        if (!subjects.Any(subject => subject.SubjectId == request.SubjectId))
        {
            return Forbid();
        }

        var evidence = new AcademicIndependenceEvidenceEntity
        {
            LearnerId = learnerId,
            SubjectId = request.SubjectId,
            TopicId = request.TopicId,
            AcademicYear = request.AcademicYear,
            ServiceName = request.ServiceName.Trim().ToUpperInvariant(),
            ActivityType = request.ActivityType.Trim().ToUpperInvariant(),
            AssistanceLevel = request.AssistanceLevel,
            IndependentlyExplained = request.IndependentlyExplained,
            IndependentlySolved = request.IndependentlySolved,
            EvidenceStatus = "RECORDED",
            EvidenceJson = JsonSerializer.Serialize(request.Evidence),
            RecordedAtUtc = DateTime.UtcNow
        };
        _db.AcademicIndependenceEvidence.Add(evidence);
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new
        {
            evidence.EvidenceId,
            evidence.SubjectId,
            evidence.TopicId,
            evidence.AcademicYear,
            evidence.ServiceName,
            evidence.ActivityType,
            evidence.AssistanceLevel,
            evidence.IndependentlyExplained,
            evidence.IndependentlySolved,
            evidence.EvidenceStatus,
            evidence.RecordedAtUtc
        });
    }

    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [HttpGet("learner/independence/summary")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetIndependenceSummary(
        [FromQuery] string? subjectId,
        [FromQuery] int? academicYear,
        CancellationToken cancellationToken)
    {
        var learnerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(learnerId))
        {
            return Unauthorized();
        }

        var year = academicYear ?? DateTime.UtcNow.Year;
        var query = _db.AcademicIndependenceEvidence
            .AsNoTracking()
            .Where(item => item.LearnerId == learnerId && item.AcademicYear == year);
        if (!string.IsNullOrWhiteSpace(subjectId))
        {
            query = query.Where(item => item.SubjectId == subjectId);
        }

        var evidence = await query.ToListAsync(cancellationToken);
        var count = evidence.Count;
        var independent = evidence.Count(item => item.AssistanceLevel == "INDEPENDENT");
        var fullyIndependent = evidence.Count(item => item.AssistanceLevel == "INDEPENDENT" &&
                                                     item.IndependentlySolved &&
                                                     item.IndependentlyExplained);
        var independentRate = count == 0 ? 0 : (int)Math.Round(independent * 100.0 / count);
        var masteryEvidenceRate = count == 0 ? 0 : (int)Math.Round(fullyIndependent * 100.0 / count);

        return Ok(new
        {
            academicYear = year,
            evidenceCount = count,
            independentEvidenceCount = independent,
            independentRate,
            masteryEvidenceRate,
            stage = count == 0
                ? "NOT_STARTED"
                : masteryEvidenceRate >= 60
                    ? "INDEPENDENT_MASTERY"
                    : independentRate >= 50
                        ? "SUPPORTED_PRACTICE"
                        : "GUIDED_LEARNING",
            explanation = "Developmental evidence only. Marks and scores do not permanently exclude a learner from a subject pathway."
        });
    }

    private async Task<LearnerAcademicProfileDto?> BuildAcademicProfileDtoAsync(
        string learnerId,
        int academicYear,
        CancellationToken cancellationToken)
    {
        var profile = await _db.LearnerAcademicProfiles
            .AsNoTracking()
            .SingleOrDefaultAsync(item =>
                item.LearnerId == learnerId &&
                item.AcademicYear == academicYear,
                cancellationToken);
        if (profile is null)
        {
            return null;
        }

        var selection = profile.ActiveSelectionId is null
            ? null
            : await _db.LearnerSubjectSelections
                .AsNoTracking()
                .SingleOrDefaultAsync(item => item.SelectionId == profile.ActiveSelectionId, cancellationToken);

        var subjectIds = selection is null
            ? new List<string>()
            : JsonSerializer.Deserialize<List<string>>(selection.SubjectIdsJson) ?? new List<string>();
        var subjects = subjectIds.Count == 0
            ? new List<CurriculumSubjectRecordEntity>()
            : await _db.CurriculumSubjectRecords
                .AsNoTracking()
                .Where(item => subjectIds.Contains(item.SubjectId))
                .ToListAsync(cancellationToken);

        var framework = await _db.Set<CurriculumFrameworkEntity>()
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.FrameworkId == profile.FrameworkId, cancellationToken);
        var stage = profile.StageId is null
            ? null
            : await _db.Set<CurriculumStageEntity>()
                .AsNoTracking()
                .SingleOrDefaultAsync(item => item.StageId == profile.StageId, cancellationToken);
        var jurisdiction = await _db.Set<CurriculumJurisdictionEntity>()
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.CountryCode == profile.CountryCode, cancellationToken);

        return new LearnerAcademicProfileDto
        {
            LearnerId = learnerId,
            Country = jurisdiction?.CountryName ?? profile.CountryCode,
            CountryCode = profile.CountryCode,
            Curriculum = framework?.FrameworkCode ?? "UNVERIFIED",
            FrameworkId = profile.FrameworkId,
            Grade = stage?.LocalGradeLabel ?? string.Empty,
            StageId = profile.StageId,
            AcademicYear = academicYear,
            AcademicPathway = profile.AcademicPathway,
            InstitutionId = profile.InstitutionId,
            InstitutionName = profile.InstitutionName,
            InstitutionVerificationStatus = profile.InstitutionVerificationStatus,
            SelectedSubjects = subjects
                .OrderBy(item => item.SubjectName)
                .Select(item => item.SubjectName)
                .ToList(),
            SubjectIds = subjectIds,
            HomeLanguage = subjects
                .FirstOrDefault(item => item.SubjectId == profile.HomeLanguageSubjectId)?.SubjectName ?? string.Empty,
            FirstAdditionalLanguage = subjects
                .FirstOrDefault(item => item.SubjectId == profile.FirstAdditionalLanguageSubjectId)?.SubjectName ?? string.Empty,
            HomeLanguageSubjectId = profile.HomeLanguageSubjectId,
            FirstAdditionalLanguageSubjectId = profile.FirstAdditionalLanguageSubjectId,
            PreferredCommunicationLanguage = profile.PreferredCommunicationLanguage,
            ProfileStatus = profile.Status,
            ActiveSelectionId = profile.ActiveSelectionId,
            UpdatedAtUtc = profile.UpdatedAtUtc
        };
    }

    private bool CanAccessUser(string userId) =>
        User.IsInRole(PlatformRoleCodes.PlatformOwner) || User.HasUserId(userId);

    private IActionResult GroupStudyUnavailable() =>
        StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            code = "GROUP_STUDY_UNAVAILABLE",
            message = "Group Study is unavailable until groups, memberships, and messages are durably persisted with access checks."
        });

    private IActionResult RentalWorkflowError(LibraryRentalWorkflowException exception) =>
        StatusCode(exception.StatusCode, new
        {
            code = exception.Code,
            message = exception.Message
        });
}
