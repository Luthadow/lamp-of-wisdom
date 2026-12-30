using System.Security.Claims;
using LampOfWisdom.Backend.Controllers;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace LampOfWisdom.Backend.Tests;

public static class AcademicUnavailableWorkflowTests
{
    public static void RunAllTests()
    {
        var service = new AcademicIntelligenceService(NullLogger<AcademicIntelligenceService>.Instance);
        var emptySubmission = Submission();

        AssertThrows(() => service.AnalyzePerformance(emptySubmission),
            "Empty subject results are rejected instead of replaced with demo marks.");
        Assert(emptySubmission.SubjectResults.Count == 0,
            "Rejecting an empty submission does not mutate it.");
        AssertThrows(() => service.EvaluateGradeProgression(Submission()),
            "Grade progression rejects empty subject results.");

        AssertThrows(() => service.AnalyzePerformance(Submission(("Mathematics", -1m))),
            "Marks below zero are rejected.");
        AssertThrows(() => service.AnalyzePerformance(Submission(("Mathematics", 101m))),
            "Marks above 100 are rejected.");
        AssertThrows(() => service.AnalyzePerformance(Submission(("Mathematics", 70m), (" mathematics ", 80m))),
            "Duplicate subjects are rejected.");

        var validSubmission = Submission(("Mathematics", 80m), ("English", 60m));
        var report = service.AnalyzePerformance(validSubmission);
        Assert(report.OverallAveragePercentage == 70m &&
               report.LearnerId == "learner-1" &&
               report.OverallStatus == "AVERAGE_AT_OR_ABOVE_60",
            "Performance analysis reflects supplied marks without claiming institutional progress.");
        Assert(report.RecommendedTopicsToRevise.Count == 0 &&
               report.RecommendedWeeklyStudyHours.StartsWith("Unavailable:", StringComparison.Ordinal),
            "Unconfigured recommendations and study hours are not fabricated.");

        var controller = CreateController(service, "learner-1");
        Assert(controller.SubmitResults(Submission()) is BadRequestObjectResult,
            "The results endpoint reports empty input as a client error.");
        Assert(controller.SubmitResults(Submission(("Mathematics", 101m))) is BadRequestObjectResult,
            "The results endpoint reports invalid marks as a client error.");
        AssertUnavailable(controller.EvaluateProgression(Submission()),
            "The progression endpoint does not claim promotion status for empty input.");
        AssertUnavailable(controller.EvaluateProgression(Submission(("Mathematics", 90m), ("English", 90m))),
            "The progression endpoint does not claim promotion without authoritative curriculum rules.");
        Assert(controller.SubmitResults(Submission(("Mathematics", 70m))) is OkObjectResult,
            "The results endpoint returns analysis for actual submitted marks.");

        AssertUnavailable(controller.GetGroupStudyGroups("learner-1"),
            "Group listing does not return seeded groups.");
        AssertUnavailable(controller.CreateGroupStudyGroup(new GroupStudyGroupDto { OwnerUserId = "learner-1" }),
            "Group creation does not claim an in-memory group was saved.");
        AssertUnavailable(controller.JoinGroupStudyGroup("learner-1", "MATH2024"),
            "Group joining does not claim an in-memory membership was saved.");
        AssertUnavailable(controller.SendGroupMessage("grp_math_001", "learner-1", "Hello"),
            "Message sending does not return an unpersisted success response.");
        AssertUnavailable(controller.GenerateGroupQuiz(),
            "Group quiz generation remains unavailable.");

        Assert(controller.GetGroupStudyGroups("learner-2") is ForbidResult,
            "Group listing continues to enforce learner identity.");
        Assert(controller.CreateGroupStudyGroup(new GroupStudyGroupDto { OwnerUserId = "learner-2" }) is ForbidResult,
            "Group creation continues to enforce learner identity.");
        Assert(controller.JoinGroupStudyGroup("learner-2", "MATH2024") is ForbidResult,
            "Group joining continues to enforce learner identity.");
        Assert(controller.SendGroupMessage("grp_math_001", "learner-2", "Hello") is ForbidResult,
            "Group messaging continues to enforce sender identity.");

        Console.WriteLine("Academic unavailable-workflow tests passed.");
    }

    private static AcademicResultsSubmissionDto Submission(params (string Name, decimal Mark)[] subjects) =>
        new()
        {
            LearnerId = "learner-1",
            SubjectResults = subjects
                .Select(subject => new LearnerSubjectResultDto
                {
                    SubjectName = subject.Name,
                    MarkPercentage = subject.Mark
                })
                .ToList()
        };

    private static AcademicController CreateController(IAcademicIntelligenceService service, string learnerId)
    {
        var controller = new AcademicController(
            service,
            null!,
            null!,
            NullLogger<AcademicController>.Instance,
            null!)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        [new Claim(ClaimTypes.NameIdentifier, learnerId)],
                        "test"))
                }
            }
        };
        return controller;
    }

    private static void AssertUnavailable(IActionResult result, string message)
    {
        if (result is not ObjectResult { StatusCode: StatusCodes.Status503ServiceUnavailable })
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void AssertThrows(Action action, string message)
    {
        try
        {
            action();
        }
        catch (ArgumentException)
        {
            return;
        }

        throw new InvalidOperationException(message);
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
