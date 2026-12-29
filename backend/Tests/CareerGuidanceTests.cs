using System.Reflection;
using System.Security.Claims;
using LampOfWisdom.Backend.Controllers;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace LampOfWisdom.Backend.Tests;

public static class CareerGuidanceTests
{
    private static int _assertions;

    public static void RunAllTests()
    {
        _assertions = 0;
        var service = new AcademicIntelligenceService(NullLogger<AcademicIntelligenceService>.Instance);

        var topSixSubmission = Submission(
            ("English Home Language", 75m),
            ("Mathematics", 85m),
            ("Physical Science", 65m),
            ("Life Sciences", 72m),
            ("Accounting", 68m),
            ("Geography", 62m),
            ("Computer Applications Technology", 80m),
            ("Life Orientation", 100m));
        var topSixResult = service.CalculateApsAndPathways(topSixSubmission);
        var repeatedTopSixResult = service.CalculateApsAndPathways(topSixSubmission);

        Assert(topSixResult.CalculatedApsScore == 36,
            "APS is the top six eligible marks, excluding Life Orientation.");
        Assert(repeatedTopSixResult.CalculatedApsScore == topSixResult.CalculatedApsScore &&
               repeatedTopSixResult.EligibleCourses.Select(course => course.IsEligible)
                   .SequenceEqual(topSixResult.EligibleCourses.Select(course => course.IsEligible)),
            "Repeated submissions produce the same APS and course-check results.");
        Assert(topSixResult.EligibleCourses.Count == 3,
            "APS calculation returns the three reviewed South African programme candidates.");
        Assert(topSixResult.EligibleCourses.All(course => course.UniversityName.Length > 0),
            "Each programme candidate identifies its institution.");
        Assert(topSixResult.EligibleCourses[0].IsEligible &&
               topSixResult.EligibleCourses[0].MeetsMinimumAps &&
               topSixResult.EligibleCourses[0].MeetsSubjectPrerequisites,
            "Physical Science is accepted as the Physical Sciences prerequisite alias.");
        Assert(topSixResult.EligibleCourses[1].MeetsMinimumAps &&
               !topSixResult.EligibleCourses[1].MeetsSubjectPrerequisites &&
               !topSixResult.EligibleCourses[1].IsEligible,
            "APS and prerequisite results are reported separately.");
        Assert(topSixResult.AdmissionDisclaimer.Contains("not an admission decision", StringComparison.OrdinalIgnoreCase),
            "The response makes clear that eligibility checks are not an admission decision.");

        var fewerThanSix = service.CalculateApsAndPathways(Submission(
            ("Mathematics", 80m),
            ("Geography", 70m)));
        Assert(fewerThanSix.CalculatedApsScore == 13,
            "Fewer than six eligible subjects sum only the marks actually submitted.");

        var highApsWithMissingPrerequisites = service.CalculateApsAndPathways(Submission(
            ("English", 100m),
            ("Geography", 100m),
            ("Life Sciences", 100m),
            ("Accounting", 100m),
            ("Business Studies", 100m),
            ("History", 100m)));
        Assert(highApsWithMissingPrerequisites.EligibleCourses.All(course =>
                course.MeetsMinimumAps && !course.MeetsSubjectPrerequisites && !course.IsEligible),
            "A high APS does not pass courses when required subjects are missing.");
        Assert(highApsWithMissingPrerequisites.EligibleCourses.All(course => course.FailedPrerequisites.Count > 0),
            "Prerequisite failures identify the missing or under-level subjects.");

        var lowApsWithPrerequisites = service.CalculateApsAndPathways(Submission(
            ("Mathematics", 80m),
            ("Physical Sciences", 60m),
            ("English", 0m)));
        Assert(lowApsWithPrerequisites.EligibleCourses[0].MeetsSubjectPrerequisites &&
               !lowApsWithPrerequisites.EligibleCourses[0].MeetsMinimumAps &&
               !lowApsWithPrerequisites.EligibleCourses[0].IsEligible,
            "Meeting subject prerequisites alone does not pass the APS threshold.");

        var exactThreshold = service.CalculateApsAndPathways(Submission(
            ("Mathematics", 70m),
            ("Physical Sciences", 60m),
            ("English", 70m),
            ("History", 70m),
            ("Geography", 70m),
            ("Accounting", 60m)));
        Assert(exactThreshold.CalculatedApsScore == 34 &&
               exactThreshold.EligibleCourses[0].MeetsMinimumAps &&
               exactThreshold.EligibleCourses[0].IsEligible,
            "A score exactly at a programme threshold passes the APS check when prerequisites are met.");

        var minimumMarks = service.CalculateApsAndPathways(Submission(("English", 0m)));
        var maximumMarks = service.CalculateApsAndPathways(Submission(
            ("English", 100m),
            ("Mathematics", 100m),
            ("Sciences", 100m),
            ("History", 100m),
            ("Geography", 100m),
            ("Accounting", 100m)));
        Assert(minimumMarks.CalculatedApsScore == 1 && maximumMarks.CalculatedApsScore == 42,
            "APS boundaries map 0% to Level 1 and six 100% marks to the maximum of 42.");

        AssertThrows(() => service.CalculateApsAndPathways(Submission(("Mathematics", 101m))),
            "Marks above 100 are rejected.");
        AssertThrows(() => service.CalculateApsAndPathways(Submission(("Mathematics", -1m))),
            "Marks below 0 are rejected.");
        AssertThrows(() => service.CalculateApsAndPathways(Submission(("Mathematics", null))),
            "Missing marks are rejected.");
        AssertThrows(() => service.CalculateApsAndPathways(Submission((string.Empty, 70m))),
            "Missing subject names are rejected.");
        AssertThrows(() => service.CalculateApsAndPathways(Submission(
                ("Mathematics", 70m),
                (" mathematics ", 80m))),
            "Duplicate subjects are rejected regardless of case and surrounding whitespace.");
        AssertThrows(() => service.CalculateApsAndPathways(Submission()),
            "Empty subject submissions are rejected.");
        AssertThrows(() => service.CalculateApsAndPathways(Submission(("Life Orientation", 100m))),
            "A submission containing only Life Orientation is rejected.");

        VerifyEndpointAuthorization(service);

        Console.WriteLine($"Career guidance APS checks passed ({_assertions}).");
    }

    private static ApsCalculationRequestDto Submission(params (string Name, decimal? Mark)[] subjects) =>
        new()
        {
            LearnerId = "career-test-learner",
            SubjectResults = subjects
                .Select(subject => new ApsSubjectResultInputDto
                {
                    SubjectName = subject.Name,
                    MarkPercentage = subject.Mark
                })
                .ToList()
        };

    private static void VerifyEndpointAuthorization(IAcademicIntelligenceService service)
    {
        var endpoint = typeof(AcademicController).GetMethod(nameof(AcademicController.CalculateAps));
        Assert(endpoint?.GetCustomAttribute<AuthorizeAttribute>() is not null,
            "The APS endpoint requires an authenticated principal.");

        var ownIdentity = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "career-test-learner")],
            "test"));
        var ownResult = CreateController(service, ownIdentity).CalculateAps(Submission(("Mathematics", 70m)));
        Assert(ownResult is OkObjectResult { Value: ApsCareerPathwayDto { CalculatedApsScore: 6 } },
            "An authenticated learner can calculate APS for their own identity.");

        var invalidInputResult = CreateController(service, ownIdentity)
            .CalculateAps(Submission(("Mathematics", 101m)));
        Assert(invalidInputResult is BadRequestObjectResult,
            "The endpoint returns a client error for an invalid mark.");

        var emptySubmissionResult = CreateController(service, ownIdentity)
            .CalculateAps(Submission());
        Assert(emptySubmissionResult is BadRequestObjectResult,
            "The endpoint returns a client error for an empty submission.");

        var otherIdentity = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "different-learner")],
            "test"));
        var crossLearnerResult = CreateController(service, otherIdentity).CalculateAps(Submission(("Mathematics", 70m)));
        Assert(crossLearnerResult is ForbidResult,
            "A learner cannot submit another learner's identity.");

        var anonymousIdentity = new ClaimsPrincipal(new ClaimsIdentity());
        var anonymousResult = CreateController(service, anonymousIdentity).CalculateAps(Submission(("Mathematics", 70m)));
        Assert(anonymousResult is UnauthorizedResult,
            "An unauthenticated principal cannot calculate APS through the action.");
    }

    private static AcademicController CreateController(
        IAcademicIntelligenceService service,
        ClaimsPrincipal principal)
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
                HttpContext = new DefaultHttpContext { User = principal }
            }
        };
        return controller;
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        _assertions++;
        Console.WriteLine($"[PASS] {message}");
    }

    private static void AssertThrows(Action action, string message)
    {
        try
        {
            action();
        }
        catch (ArgumentException)
        {
            Assert(true, message);
            return;
        }
        throw new InvalidOperationException(message);
    }
}
