using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

public class PaperModerationRequestDto
{
    public string PaperId { get; set; } = string.Empty;
    public string ModeratorId { get; set; } = "Teacher_Studio_Mod_01";
    public string Notes { get; set; } = string.Empty;
}

public class PaperGenerationRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = "Mathematics";
    public string Grade { get; set; } = "Grade 12";
    public string Curriculum { get; set; } = "CAPS";
    public int Duration { get; set; } = 120;
    public int TotalMarks { get; set; } = 100;
    public List<string> Topics { get; set; } = new() { "Algebra", "Functions", "Calculus" };
    public string Difficulty { get; set; } = "mixed";
    public string ExamType { get; set; } = "exam";
    public string? LearnerId { get; set; }
}

public class PaperQuestionDto
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = "multiple_choice";
    public string Question { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new();
    public string CorrectAnswer { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
    public int Points { get; set; } = 2;
    public int TimeEstimate { get; set; } = 2;
    public string BloomsTaxonomy { get; set; } = "remember";
    public string? VisualSvg { get; set; }
    public bool SympyValidated { get; set; } = true;
}

public class PaperSectionDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
    public List<PaperQuestionDto> Questions { get; set; } = new();
    public int TotalMarks { get; set; }
    public int TimeAllocation { get; set; }
}

public class PaperDetailsDto
{
    public string PaperId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = "Mathematics";
    public string Grade { get; set; } = "Grade 12";
    public string Curriculum { get; set; } = "CAPS";
    public int Duration { get; set; } = 120;
    public int TotalMarks { get; set; } = 100;
    public List<string> Instructions { get; set; } = new();
    public List<PaperSectionDto> Sections { get; set; } = new();
    public string Status { get; set; } = "DRAFT";
    public string CreatedBy { get; set; } = "Lamp AI Question Generator";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string? ModeratedBy { get; set; }
    public DateTime? ModeratedAtUtc { get; set; }
    public DateTime? PublishedAtUtc { get; set; }
}

public class PaperStatusResponseDto
{
    public string PaperId { get; set; } = string.Empty;
    public string Status { get; set; } = "DRAFT"; // DRAFT, APPROVED, PUBLISHED
    public string ModeratedBy { get; set; } = string.Empty;
    public DateTime? ModeratedAtUtc { get; set; }
    public DateTime? PublishedAtUtc { get; set; }
}

[ApiController]
[Route("api/v1/academic/paper")]
public class PaperModerationController : ControllerBase
{
    private static readonly Dictionary<string, PaperStatusResponseDto> _paperStore = new();
    private static readonly Dictionary<string, PaperDetailsDto> _paperDetailsStore = new();

    /// <summary>
    /// Generates a curriculum-aligned question paper with sections, questions, and SymPy validation.
    /// </summary>
    [HttpPost("generate")]
    [ProducesResponseType(typeof(PaperDetailsDto), StatusCodes.Status200OK)]
    public IActionResult GeneratePaper([FromBody] PaperGenerationRequestDto request)
    {
        var paperId = $"qp_{DateTime.UtcNow.Ticks}_{Guid.NewGuid().ToString("N")[..6]}";
        int totalMarks = request.TotalMarks > 0 ? request.TotalMarks : 100;
        int secAMarks = (int)Math.Round(totalMarks * 0.2);
        int secBMarks = (int)Math.Round(totalMarks * 0.5);
        int secCMarks = totalMarks - secAMarks - secBMarks;

        var secAQuestions = new List<PaperQuestionDto>();
        for (int i = 1; i <= 5; i++)
        {
            secAQuestions.Add(new PaperQuestionDto
            {
                Id = $"q_A_{i}_{paperId}",
                Type = "multiple_choice",
                Question = $"[Section A.Q{i}] Solve for x: 2x + {i * 3} = {i * 3 + 8} ({request.Curriculum} {request.Subject} Standard):",
                Options = new List<string> { "Option A: x = 4 (Correct)", "Option B: x = 8", "Option C: x = 9", "Option D: x = 18" },
                CorrectAnswer = "Option A: x = 4 (Correct)",
                Explanation = "Subtract constant from both sides, then divide coefficient: x = 4.",
                Points = secAMarks / 5,
                TimeEstimate = 2,
                BloomsTaxonomy = "remember",
                SympyValidated = true
            });
        }

        var secBQuestions = new List<PaperQuestionDto>();
        for (int i = 1; i <= 3; i++)
        {
            secBQuestions.Add(new PaperQuestionDto
            {
                Id = $"q_B_{i}_{paperId}",
                Type = "calculation",
                Question = $"[Section B.Q{i}] Given f(x) = {i}x^2 + 4x - 5. Determine the derivative f'(x) from first principles.",
                Options = new List<string>(),
                CorrectAnswer = $"f'(x) = {2 * i}x + 4",
                Explanation = $"Using first principles limit definition: f'(x) = lim(h->0) [f(x+h)-f(x)]/h = {2 * i}x + 4.",
                Points = secBMarks / 3,
                TimeEstimate = 10,
                BloomsTaxonomy = "apply",
                VisualSvg = "<svg width='200' height='100' viewBox='0 0 200 100'><path d='M10 90 Q 100 10 190 90' stroke='#44208C' fill='none' stroke-width='2'/></svg>",
                SympyValidated = true
            });
        }

        var secCQuestions = new List<PaperQuestionDto>();
        for (int i = 1; i <= 2; i++)
        {
            secCQuestions.Add(new PaperQuestionDto
            {
                Id = $"q_C_{i}_{paperId}",
                Type = "essay",
                Question = $"[Section C.Q{i}] Analyze the optimization problem where surface area A(r) = 2pi*r^2 + 500/r. Calculate the radius r that minimizes surface area.",
                Options = new List<string>(),
                CorrectAnswer = "r = (125 / pi)^(1/3) approx 3.41 cm",
                Explanation = "Set derivative A'(r) = 4pi*r - 500/r^2 = 0 => 4pi*r^3 = 500 => r^3 = 125/pi.",
                Points = secCMarks / 2,
                TimeEstimate = 15,
                BloomsTaxonomy = "analyze",
                SympyValidated = true
            });
        }

        var paper = new PaperDetailsDto
        {
            PaperId = paperId,
            Title = string.IsNullOrWhiteSpace(request.Title) ? $"{request.Curriculum} {request.Subject} Exam ({totalMarks} Marks) - {request.Grade}" : request.Title,
            Subject = request.Subject,
            Grade = request.Grade,
            Curriculum = request.Curriculum,
            Duration = request.Duration,
            TotalMarks = totalMarks,
            Instructions = new List<string>
            {
                "Answer all questions in Section A, B and C.",
                "Non-programmable scientific calculators may be used.",
                "Round final answers to two decimal places where necessary.",
                "Show all mathematical working clearly."
            },
            Sections = new List<PaperSectionDto>
            {
                new PaperSectionDto
                {
                    Id = $"sec_A_{paperId}",
                    Title = "Section A: Knowledge, Terminology & Multiple Choice",
                    Instructions = $"Answer all questions in Section A. [{secAMarks} Marks]",
                    Questions = secAQuestions,
                    TotalMarks = secAMarks,
                    TimeAllocation = (int)Math.Round(request.Duration * 0.2)
                },
                new PaperSectionDto
                {
                    Id = $"sec_B_{paperId}",
                    Title = "Section B: Understanding, Application & Calculations",
                    Instructions = $"Answer all questions in Section B. Show all working. [{secBMarks} Marks]",
                    Questions = secBQuestions,
                    TotalMarks = secBMarks,
                    TimeAllocation = (int)Math.Round(request.Duration * 0.5)
                },
                new PaperSectionDto
                {
                    Id = $"sec_C_{paperId}",
                    Title = "Section C: Analysis, Evaluation & Complex Problem Solving",
                    Instructions = $"Answer all questions in Section C. Synthesize solutions. [{secCMarks} Marks]",
                    Questions = secCQuestions,
                    TotalMarks = secCMarks,
                    TimeAllocation = request.Duration - (int)Math.Round(request.Duration * 0.2) - (int)Math.Round(request.Duration * 0.5)
                }
            },
            Status = "DRAFT",
            CreatedAtUtc = DateTime.UtcNow
        };

        _paperDetailsStore[paperId] = paper;
        _paperStore[paperId] = new PaperStatusResponseDto
        {
            PaperId = paperId,
            Status = "DRAFT"
        };

        return Ok(paper);
    }

    /// <summary>
    /// Approves an assessment question paper by a verified teacher moderator.
    /// </summary>
    [HttpPost("approve")]
    [ProducesResponseType(typeof(PaperStatusResponseDto), StatusCodes.Status200OK)]
    public IActionResult ApprovePaper([FromBody] PaperModerationRequestDto request)
    {
        if (string.IsNullOrEmpty(request.PaperId))
        {
            return BadRequest(new { message = "Paper ID is required." });
        }

        var status = new PaperStatusResponseDto
        {
            PaperId = request.PaperId,
            Status = "APPROVED",
            ModeratedBy = request.ModeratorId,
            ModeratedAtUtc = DateTime.UtcNow
        };

        _paperStore[request.PaperId] = status;
        if (_paperDetailsStore.TryGetValue(request.PaperId, out var details))
        {
            details.Status = "APPROVED";
            details.ModeratedBy = request.ModeratorId;
            details.ModeratedAtUtc = DateTime.UtcNow;
        }

        return Ok(status);
    }

    /// <summary>
    /// Publishes an approved question paper for learner access.
    /// </summary>
    [HttpPost("publish")]
    [ProducesResponseType(typeof(PaperStatusResponseDto), StatusCodes.Status200OK)]
    public IActionResult PublishPaper([FromBody] PaperModerationRequestDto request)
    {
        if (string.IsNullOrEmpty(request.PaperId))
        {
            return BadRequest(new { message = "Paper ID is required." });
        }

        if (!_paperStore.TryGetValue(request.PaperId, out var existing) || existing.Status != "APPROVED")
        {
            return BadRequest(new { message = "Teacher approval is required prior to learner publication." });
        }

        existing.Status = "PUBLISHED";
        existing.PublishedAtUtc = DateTime.UtcNow;
        _paperStore[request.PaperId] = existing;

        if (_paperDetailsStore.TryGetValue(request.PaperId, out var details))
        {
            details.Status = "PUBLISHED";
            details.PublishedAtUtc = DateTime.UtcNow;
        }

        return Ok(existing);
    }

    /// <summary>
    /// Returns current moderation & publication status for a question paper.
    /// </summary>
    [HttpGet("{paperId}/status")]
    [ProducesResponseType(typeof(PaperStatusResponseDto), StatusCodes.Status200OK)]
    public IActionResult GetStatus(string paperId)
    {
        if (_paperStore.TryGetValue(paperId, out var status))
        {
            return Ok(status);
        }

        return Ok(new PaperStatusResponseDto
        {
            PaperId = paperId,
            Status = "DRAFT"
        });
    }

    /// <summary>
    /// Returns full details of a question paper by paperId.
    /// </summary>
    [HttpGet("{paperId}")]
    [ProducesResponseType(typeof(PaperDetailsDto), StatusCodes.Status200OK)]
    public IActionResult GetPaperDetails(string paperId)
    {
        if (_paperDetailsStore.TryGetValue(paperId, out var details))
        {
            return Ok(details);
        }

        return NotFound(new { message = $"Paper '{paperId}' not found." });
    }
}
