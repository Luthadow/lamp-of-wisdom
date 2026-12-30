using System.Security.Claims;
using LampOfWisdom.Backend.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace LampOfWisdom.Backend.Tests;

public static class LearnerDashboardAvailabilityTests
{
    public static void RunAllTests()
    {
        var controller = CreateController("learner-1");

        Assert(controller.GetLearnerCredits("learner-2") is ForbidResult,
            "A learner must not read another learner's credit data.");
        AssertUnavailable(controller.GetLearnerCredits("learner-1"),
            "Unpersisted AI credit totals must not be returned as authoritative.");

        Assert(controller.GetLearnerForecast("learner-2") is ForbidResult,
            "A learner must not read another learner's credit forecast.");
        AssertUnavailable(controller.GetLearnerForecast("learner-1"),
            "Unpersisted AI usage forecasts must not be returned as authoritative.");

        Assert(controller.GetDashboardOverview("learner-2") is ForbidResult,
            "A learner must not read another learner's dashboard overview.");
        AssertUnavailable(controller.GetDashboardOverview("learner-1"),
            "Fabricated learner dashboard metrics must not be returned as authoritative.");

        Console.WriteLine("All learner dashboard availability tests passed.");
    }

    private static AcademicController CreateController(string learnerId)
    {
        var controller = new AcademicController(
            null!,
            null!,
            null!,
            NullLogger<AcademicController>.Instance,
            null!);
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, learnerId)],
            authenticationType: "test");
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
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

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
