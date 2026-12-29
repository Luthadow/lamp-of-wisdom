using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text.Json;

namespace LampOfWisdom.Backend.Tests;

public static class AssessmentWorkflowTests
{
    public static async Task RunAllTestsAsync()
    {
        RentalCheckoutCalculatorTests.RunAllTests();
        await LibraryRentalWorkflowTests.RunAllTestsAsync();
        await MemorandumRequiresLearnerSubmittedAttemptAsync();
        await GenerationRequiresApprovedMapAsync();
        await ExtendedResponsesRequireEducatorMarkingAsync();
        await StructuredAiOutputUsesProviderSchemaAsync();
        await ProviderRetriesRateSafelyAndValidatesUsageAsync();
        Console.WriteLine("Assessment workflow tests passed.");
    }

    private static async Task MemorandumRequiresLearnerSubmittedAttemptAsync()
    {
        var dbOptions = new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"assessment-{Guid.NewGuid():N}")
            .Options;
        await using var db = new LampDbContext(dbOptions);
        var now = DateTime.UtcNow;
        var institutionId = Guid.NewGuid();
        var paper = new AssessmentPaperEntity
        {
            InstitutionId = institutionId,
            CreatedByUserId = "teacher-1",
            SubjectId = "caps-g4-mathematics",
            LearningMapId = Guid.NewGuid(),
            CurriculumVersion = "CAPS-2026",
            AcademicYear = now.Year,
            Title = "Practice",
            QuestionsJson = JsonSerializer.Serialize(new[]
            {
                new AssessmentQuestionDto("Q1", Guid.NewGuid(), "MULTIPLE_CHOICE", "One plus one?", ["2", "3"], 1)
            }),
            MemorandumJson = JsonSerializer.Serialize(new[]
            {
                new AssessmentQuestionMarkDto("Q1", "2", "Add the two units.", 1)
            }),
            Status = "PUBLISHED",
            TotalMarks = 1,
            DurationMinutes = 30,
            PublishedAtUtc = now,
            CreatedAtUtc = now
        };
        var attempt = new AssessmentAttemptEntity
        {
            PaperId = paper.PaperId,
            LearnerId = "learner-1",
            Status = "IN_PROGRESS",
            AnswersJson = JsonSerializer.Serialize(new Dictionary<string, string> { ["Q1"] = "2" }),
            StartedAtUtc = now.AddMinutes(-31)
        };
        db.AssessmentPapers.Add(paper);
        db.AssessmentAttempts.Add(attempt);
        db.LearnerSubjectEnrollments.Add(new LearnerSubjectEnrollmentEntity
        {
            LearnerId = "learner-1",
            SubjectId = paper.SubjectId,
            InstitutionId = institutionId,
            AcademicYear = now.Year,
            Status = "ACTIVE",
            EffectiveFrom = DateOnly.FromDateTime(now.AddDays(-1)),
            CreatedAtUtc = now
        });
        await db.SaveChangesAsync();

        var service = CreateService(db);

        try
        {
            _ = await service.GetMemorandumAsync("learner-1", false, paper.PaperId, null, CancellationToken.None);
            throw new InvalidOperationException("An in-progress attempt unlocked the memorandum.");
        }
        catch (AssessmentWorkflowException exception) when (exception.StatusCode == StatusCodes.Status403Forbidden)
        {
        }

        var timedOut = await service.SubmitAttemptAsync(
            "learner-1",
            attempt.AttemptId,
            new SubmitAssessmentAttemptRequestDto(),
            CancellationToken.None);
        if (timedOut.Attempt.Status != "TIMED_OUT" || timedOut.Attempt.Score != 1)
        {
            throw new InvalidOperationException("The expired attempt was not finalized and marked.");
        }
        var replayed = await service.SubmitAttemptAsync(
            "learner-1",
            attempt.AttemptId,
            new SubmitAssessmentAttemptRequestDto(),
            CancellationToken.None);
        if (replayed.Attempt.AttemptId != timedOut.Attempt.AttemptId ||
            replayed.Attempt.Status != timedOut.Attempt.Status ||
            replayed.Attempt.Score != timedOut.Attempt.Score ||
            replayed.Marking.Single().MarksAwarded != timedOut.Marking.Single().MarksAwarded)
        {
            throw new InvalidOperationException("Retrying a submission did not return the persisted result.");
        }
        var memorandum = await service.GetMemorandumAsync(
            "learner-1",
            false,
            paper.PaperId,
            attempt.AttemptId,
            CancellationToken.None);
        if (memorandum?.Questions.Count != 1 || memorandum.Questions[0].ExpectedAnswer != "2")
        {
            throw new InvalidOperationException("A submitted learner attempt did not unlock its memorandum.");
        }
    }

    private static async Task GenerationRequiresApprovedMapAsync()
    {
        var options = new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"assessment-map-gate-{Guid.NewGuid():N}")
            .Options;
        await using var db = new LampDbContext(options);
        var institutionId = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var roleId = Guid.NewGuid();
        var assignmentId = Guid.NewGuid();
        db.PlatformRoles.Add(new RoleEntity
        {
            RoleId = roleId,
            Code = PlatformRoleCodes.Teacher,
            DisplayName = "Teacher",
            IsActive = true
        });
        db.UserRoleAssignments.Add(new UserRoleAssignmentEntity
        {
            AssignmentId = assignmentId,
            UserId = "teacher-1",
            RoleId = roleId,
            Status = IdentityStatusCodes.Active,
            EffectiveAtUtc = now,
            ApprovedAtUtc = now
        });
        db.InstitutionMemberships.Add(new InstitutionMembershipEntity
        {
            UserId = "teacher-1",
            InstitutionId = institutionId,
            RoleAssignmentId = assignmentId,
            Status = IdentityStatusCodes.Active,
            EffectiveAtUtc = now,
            AssignedByUserId = "admin-1"
        });
        db.CurriculumSubjectRecords.Add(new CurriculumSubjectRecordEntity
        {
            SubjectId = "caps-g4-mathematics",
            Country = "South Africa",
            Curriculum = "CAPS",
            CurriculumVersion = "CAPS-2026",
            Grade = 4,
            SubjectName = "Mathematics",
            VerificationStatus = "APPROVED_FOR_USE",
            ApprovedForSelection = true
        });
        db.InstitutionSubjectOfferings.Add(new InstitutionSubjectOfferingEntity
        {
            InstitutionId = institutionId,
            SubjectId = "caps-g4-mathematics",
            AcademicYear = now.Year,
            ApprovedForUse = true,
            VerificationStatus = "APPROVED_FOR_USE"
        });
        await db.SaveChangesAsync();

        var service = CreateService(db);
        try
        {
            await service.GenerateAsync("teacher-1", new PaperGenerationRequestDto
            {
                InstitutionId = institutionId,
                SubjectId = "caps-g4-mathematics",
                LearningMapId = Guid.NewGuid(),
                OutcomeIds = [Guid.NewGuid()],
                AcademicYear = now.Year,
                Title = "Map gate test",
                DurationMinutes = 30,
                TotalMarks = 10
            }, CancellationToken.None);
            throw new InvalidOperationException("A paper was generated without an approved learning map.");
        }
        catch (AssessmentWorkflowException exception) when (exception.Code == "VERIFIED_MAP_REQUIRED")
        {
        }

        if (await db.AssessmentPapers.AnyAsync())
        {
            throw new InvalidOperationException("A draft paper was persisted without verified map content.");
        }
    }

    private static async Task ExtendedResponsesRequireEducatorMarkingAsync()
    {
        var dbOptions = new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"assessment-rubric-{Guid.NewGuid():N}")
            .Options;
        await using var db = new LampDbContext(dbOptions);
        var now = DateTime.UtcNow;
        var institutionId = Guid.NewGuid();
        var rubric = new[]
        {
            new AssessmentRubricCriterionDto("C1", "Explain the relationship using evidence.", 4)
        };
        var responseScenarios = new[]
        {
            ("ESSAY", "Analyse the issue and support your interpretation.", "Essay prompt."),
            ("EXTENDED_RESPONSE", "Explain the scientific relationship.", "Observed evidence: the measured values increased together."),
            ("EXTENDED_RESPONSE", "Show the mathematical reasoning for your conclusion.", "A learner compares two equivalent ratios."),
            ("PROOF", "Prove the stated relationship using valid steps.", "Given the stated definitions."),
            ("SOURCE_BASED", "Use the source to support your conclusion.", "Source: the recorded results support the stated trend."),
            ("ESSAY", "Analyse the literary passage and explain its meaning.", "Passage: the narrator reflects on a difficult choice."),
            ("EXTENDED_RESPONSE", "Write a structured response with a claim and evidence.", "Use the supplied classroom observation.")
        };
        var questions = responseScenarios.Select((scenario, index) =>
            new AssessmentQuestionDto(
                $"Q{index + 1}",
                Guid.NewGuid(),
                scenario.Item1,
                scenario.Item2,
                [],
                4,
                scenario.Item3,
                rubric)).ToArray();
        var questionIds = questions.Select(question => question.QuestionId).ToArray();
        var paper = new AssessmentPaperEntity
        {
            InstitutionId = institutionId,
            CreatedByUserId = "teacher-author",
            SubjectId = "caps-g4-mathematics",
            LearningMapId = Guid.NewGuid(),
            CurriculumVersion = "CAPS-2026",
            AcademicYear = now.Year,
            Title = "Extended response",
            QuestionsJson = JsonSerializer.Serialize(questions),
            MemorandumJson = JsonSerializer.Serialize(questions.Select(question =>
                new AssessmentQuestionMarkDto(question.QuestionId, "", "Apply the rubric.", 4, rubric))),
            Status = "PUBLISHED",
            TotalMarks = questions.Length * 4,
            DurationMinutes = 30,
            MemorandumMinimumScorePercentage = 60,
            PublishedAtUtc = now,
            CreatedAtUtc = now
        };
        var attempt = new AssessmentAttemptEntity
        {
            PaperId = paper.PaperId,
            LearnerId = "learner-rubric",
            Status = "AWAITING_REVIEW",
            AnswersJson = JsonSerializer.Serialize(questionIds.ToDictionary(
                questionId => questionId,
                _ => "Learner explanation",
                StringComparer.Ordinal)),
            MarkingJson = JsonSerializer.Serialize(questionIds.Select(questionId =>
                new AssessmentQuestionMarkingResultDto(
                    questionId,
                    "Learner explanation",
                    IsCorrect: null,
                    MarksAwarded: 0,
                    MarksAvailable: 4,
                    MarkingStatus: "PENDING_EDUCATOR_REVIEW",
                    Feedback: "Awaiting educator review.",
                    RubricScores: []))),
            StartedAtUtc = now.AddMinutes(-10),
            SubmittedAtUtc = now
        };
        var teacherRoleId = Guid.NewGuid();
        var assignmentId = Guid.NewGuid();
        db.PlatformRoles.Add(new RoleEntity
        {
            RoleId = teacherRoleId,
            Code = PlatformRoleCodes.Teacher,
            DisplayName = "Teacher",
            IsActive = true
        });
        db.UserRoleAssignments.Add(new UserRoleAssignmentEntity
        {
            AssignmentId = assignmentId,
            UserId = "teacher-reviewer",
            RoleId = teacherRoleId,
            Status = IdentityStatusCodes.Active,
            EffectiveAtUtc = now,
            ApprovedAtUtc = now
        });
        db.InstitutionMemberships.Add(new InstitutionMembershipEntity
        {
            UserId = "teacher-reviewer",
            InstitutionId = institutionId,
            RoleAssignmentId = assignmentId,
            Status = IdentityStatusCodes.Active,
            EffectiveAtUtc = now,
            AssignedByUserId = "admin-1"
        });
        db.LearnerSubjectEnrollments.Add(new LearnerSubjectEnrollmentEntity
        {
            LearnerId = attempt.LearnerId,
            SubjectId = paper.SubjectId,
            InstitutionId = institutionId,
            AcademicYear = now.Year,
            Status = "ACTIVE",
            EffectiveFrom = DateOnly.FromDateTime(now.AddDays(-1)),
            CreatedAtUtc = now
        });
        db.AssessmentPapers.Add(paper);
        db.AssessmentAttempts.Add(attempt);
        await db.SaveChangesAsync();

        var fakeProvider = new AssessmentAiTestHandler(
            "{\"confidence\":0.75,\"rationale\":\"The response supports the stated relationship.\",\"criteria\":[{\"criterionId\":\"C1\",\"marksAwarded\":3,\"feedback\":\"Relevant evidence is present.\"}]}");
        var service = CreateService(db, fakeProvider);
        var beforeReview = await service.GetAttemptAsync(attempt.LearnerId, attempt.AttemptId, CancellationToken.None);
        if (beforeReview.Marking.Count != questions.Length ||
            beforeReview.Marking.Any(item => item.MarkingStatus != "PENDING_EDUCATOR_REVIEW") ||
            typeof(AssessmentQuestionMarkingResultDto).GetProperty("ExpectedAnswer") is not null)
        {
            throw new InvalidOperationException("The learner received answer-key data before educator marking.");
        }

        try
        {
            _ = await service.GetMemorandumAsync(
                attempt.LearnerId,
                false,
                paper.PaperId,
                attempt.AttemptId,
                CancellationToken.None);
            throw new InvalidOperationException("A pending extended response unlocked its memorandum.");
        }
        catch (AssessmentWorkflowException exception) when (exception.StatusCode == StatusCodes.Status403Forbidden)
        {
        }

        var proposals = new List<AssessmentAiMarkingProposalDto>();
        foreach (var questionId in questionIds)
        {
            proposals.Add(await service.SuggestMarkingAsync(
                "teacher-reviewer",
                attempt.AttemptId,
                questionId,
                CancellationToken.None));
        }
        var reviewQueue = await service.ListAttemptsForReviewAsync(
            "teacher-reviewer",
            paper.PaperId,
            CancellationToken.None);
        if (proposals.Count != questions.Length ||
            proposals.Any(proposal => proposal.ProposedMarks != 3) ||
            reviewQueue.Single().AiProposals?.Count != questions.Length ||
            (await db.AssessmentAttempts.SingleAsync()).Status != "AWAITING_REVIEW")
        {
            throw new InvalidOperationException("The AI marking proposal was not retained separately from final educator marks.");
        }

        var reviewed = await service.ReviewAttemptAsync(
            "teacher-reviewer",
            attempt.AttemptId,
            new ReviewAssessmentAttemptRequestDto
            {
                Questions = questionIds.Select(questionId => new AssessmentQuestionReviewDto
                {
                    QuestionId = questionId,
                    Feedback = "Clear reasoning.",
                    Criteria =
                    [
                        new AssessmentCriterionScoreDto
                        {
                            CriterionId = "C1",
                            MarksAwarded = 3,
                            Feedback = "Evidence supports the explanation."
                        }
                    ]
                }).ToList()
            },
            CancellationToken.None);
        if (reviewed.Status != "MARKED" || reviewed.Score != questions.Length * 3)
        {
            throw new InvalidOperationException("Educator rubric marks were not saved as the final learner score.");
        }

        var unlocked = await service.GetMemorandumAsync(
            attempt.LearnerId,
            false,
            paper.PaperId,
            attempt.AttemptId,
            CancellationToken.None);
        if (unlocked?.Questions.Count != questions.Length ||
            unlocked.Questions.Any(question => question.Rubric?.Single().Marks != 4))
        {
            throw new InvalidOperationException("The approved rubric memorandum did not unlock after human marking.");
        }
    }

    private static async Task StructuredAiOutputUsesProviderSchemaAsync()
    {
        var handler = new AssessmentAiTestHandler("{\"accepted\":true}");
        var options = Microsoft.Extensions.Options.Options.Create(new AiOptions
        {
            OpenAiApiKey = "test-key-not-used-outside-handler"
        });
        var costGovernance = new AiCostGovernanceService(options, NullLogger<AiCostGovernanceService>.Instance);
        var aiService = new OpenAiService(
            options,
            costGovernance,
            NullLogger<OpenAiService>.Instance,
            new HttpClient(handler));
        var schema = JsonSerializer.SerializeToElement(new
        {
            type = "object",
            properties = new { accepted = new { type = "boolean" } },
            required = new[] { "accepted" },
            additionalProperties = false
        });
        var response = await aiService.GenerateControlledCompletionAsync(new AiCompletionRequestDto
        {
            Prompt = "Return the structured response.",
            SystemPromptOverride = "Return JSON only.",
            ResponseSchemaName = "assessment_test_v1",
            ResponseJsonSchema = schema
        });
        using var requestJson = JsonDocument.Parse(handler.RequestBody ?? "{}");
        var responseFormat = requestJson.RootElement.GetProperty("response_format");
        if (!response.Success ||
            responseFormat.GetProperty("type").GetString() != "json_schema" ||
            responseFormat.GetProperty("json_schema").GetProperty("name").GetString() != "assessment_test_v1" ||
            !responseFormat.GetProperty("json_schema").GetProperty("strict").GetBoolean())
        {
            throw new InvalidOperationException("Structured JSON schema output was not sent to the configured AI provider.");
        }
    }

    private static async Task ProviderRetriesRateSafelyAndValidatesUsageAsync()
    {
        var handler = new RetryOnceAiHandler();
        var options = Microsoft.Extensions.Options.Options.Create(new AiOptions
        {
            OpenAiApiKey = "test-key-not-used-outside-handler",
            MaxRetries = 1,
            RequestsPerMinute = 60,
            MaxConcurrentRequests = 2
        });
        var costGovernance = new AiCostGovernanceService(options, NullLogger<AiCostGovernanceService>.Instance);
        var service = new OpenAiService(
            options,
            costGovernance,
            NullLogger<OpenAiService>.Instance,
            new HttpClient(handler),
            new AiRequestGovernor(options));
        var response = await service.GenerateControlledCompletionAsync(new AiCompletionRequestDto
        {
            Prompt = "Return one structured response.",
            ServiceName = "ASSESSMENT_TEST",
            IdempotencyKey = "assessment-test-1"
        });
        if (!response.Success || handler.RequestCount != 2 || !handler.IdempotencyHeaderSeen)
        {
            throw new InvalidOperationException("Transient throttling was not retried with the request idempotency key.");
        }

        var exhaustedHandler = new AlwaysThrottleAiHandler();
        var exhaustedService = new OpenAiService(
            options,
            costGovernance,
            NullLogger<OpenAiService>.Instance,
            new HttpClient(exhaustedHandler),
            new AiRequestGovernor(options));
        var exhaustedResponse = await exhaustedService.GenerateControlledCompletionAsync(new AiCompletionRequestDto
        {
            Prompt = "Return one response.",
            ServiceName = "ASSESSMENT_TEST"
        });
        if (exhaustedResponse.Success || exhaustedHandler.RequestCount != options.Value.MaxRetries + 1)
        {
            throw new InvalidOperationException("Provider retries did not stop at the configured maximum.");
        }

        var cancellationHandler = new CancellableAiHandler();
        var cancellationService = new OpenAiService(
            options,
            costGovernance,
            NullLogger<OpenAiService>.Instance,
            new HttpClient(cancellationHandler),
            new AiRequestGovernor(options));
        using var cancellation = new CancellationTokenSource();
        var cancelledRequest = cancellationService.GenerateControlledCompletionAsync(
            new AiCompletionRequestDto { Prompt = "Return one response." },
            cancellationToken: cancellation.Token);
        await cancellationHandler.RequestStarted.Task.WaitAsync(TimeSpan.FromSeconds(2));
        cancellation.Cancel();
        try
        {
            await cancelledRequest;
            throw new InvalidOperationException("Caller cancellation was swallowed by the provider service.");
        }
        catch (OperationCanceledException)
        {
        }

        var timeoutOptions = Microsoft.Extensions.Options.Options.Create(new AiOptions
        {
            OpenAiApiKey = "test-key-not-used-outside-handler",
            TimeoutSeconds = 0.05,
            MaxRetries = 0
        });
        var timeoutHandler = new CancellableAiHandler();
        var timeoutService = new OpenAiService(
            timeoutOptions,
            new AiCostGovernanceService(timeoutOptions, NullLogger<AiCostGovernanceService>.Instance),
            NullLogger<OpenAiService>.Instance,
            new HttpClient(timeoutHandler),
            new AiRequestGovernor(timeoutOptions));
        var timeoutResponse = await timeoutService.GenerateControlledCompletionAsync(new AiCompletionRequestDto
        {
            Prompt = "Return one response."
        });
        if (timeoutResponse.Success || timeoutResponse.Error?.Contains("Timeout", StringComparison.OrdinalIgnoreCase) != true)
        {
            throw new InvalidOperationException("The configured provider timeout did not produce an explicit failure.");
        }

        var missingUsage = new AssessmentAiTestHandler("{\"accepted\":true}", includeUsage: false);
        var missingUsageService = new OpenAiService(
            options,
            costGovernance,
            NullLogger<OpenAiService>.Instance,
            new HttpClient(missingUsage));
        var invalidResponse = await missingUsageService.GenerateControlledCompletionAsync(new AiCompletionRequestDto
        {
            Prompt = "Return one response."
        });
        if (invalidResponse.Success || invalidResponse.Error?.Contains("validated", StringComparison.OrdinalIgnoreCase) != true)
        {
            throw new InvalidOperationException("Provider usage was fabricated when the response omitted token totals.");
        }
    }

    private static AssessmentWorkflowService CreateService(LampDbContext db, HttpMessageHandler? handler = null)
    {
        var aiOptions = Microsoft.Extensions.Options.Options.Create(new AiOptions
        {
            OpenAiApiKey = handler is null ? string.Empty : "test-key-not-used-outside-handler"
        });
        var costGovernance = new AiCostGovernanceService(aiOptions, NullLogger<AiCostGovernanceService>.Instance);
        return new AssessmentWorkflowService(
            db,
            new OpenAiService(
                aiOptions,
                costGovernance,
                NullLogger<OpenAiService>.Instance,
                new HttpClient(handler ?? new AssessmentAiTestHandler("{}"))),
            costGovernance,
            TimeProvider.System);
    }

    private sealed class AssessmentAiTestHandler(string generatedText, bool includeUsage = true) : HttpMessageHandler
    {
        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestBody = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            var responseContent = new Dictionary<string, object>
            {
                ["id"] = "req_assessment_test",
                ["model"] = "gpt-4o-mini",
                ["choices"] = new[]
                {
                    new { message = new { content = generatedText } }
                }
            };
            if (includeUsage)
            {
                responseContent["usage"] = new { prompt_tokens = 20, completion_tokens = 15, total_tokens = 35 };
            }
            var responseBody = JsonSerializer.Serialize(responseContent);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseBody)
            };
        }
    }

    private sealed class RetryOnceAiHandler : HttpMessageHandler
    {
        public int RequestCount { get; private set; }
        public bool IdempotencyHeaderSeen { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            _ = await request.Content!.ReadAsStringAsync(cancellationToken);
            RequestCount++;
            IdempotencyHeaderSeen |=
                request.Headers.TryGetValues("Idempotency-Key", out var values) &&
                values.Contains("assessment-test-1", StringComparer.Ordinal);
            if (RequestCount == 1)
            {
                var throttled = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
                throttled.Headers.RetryAfter = new System.Net.Http.Headers.RetryConditionHeaderValue(TimeSpan.Zero);
                return throttled;
            }
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(new
                {
                    id = "req_retry_test",
                    model = "gpt-4o-mini",
                    choices = new[] { new { message = new { content = "valid" } } },
                    usage = new { prompt_tokens = 12, completion_tokens = 3, total_tokens = 15 }
                }))
            };
        }
    }

    private sealed class AlwaysThrottleAiHandler : HttpMessageHandler
    {
        public int RequestCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            RequestCount++;
            var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
            response.Headers.RetryAfter = new System.Net.Http.Headers.RetryConditionHeaderValue(TimeSpan.Zero);
            return Task.FromResult(response);
        }
    }

    private sealed class CancellableAiHandler : HttpMessageHandler
    {
        public TaskCompletionSource<bool> RequestStarted { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            _ = request;
            RequestStarted.TrySetResult(true);
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            throw new InvalidOperationException("The cancelled request unexpectedly completed.");
        }
    }
}
