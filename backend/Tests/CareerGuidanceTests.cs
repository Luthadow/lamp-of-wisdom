using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace LampOfWisdom.Backend.Tests;

public static class CareerGuidanceTests
{
    public static void RunAllTests()
    {
        var service = new AcademicIntelligenceService(NullLogger<AcademicIntelligenceService>.Instance);

        var result = service.CalculateApsAndPathways(new AcademicResultsSubmissionDto
        {
            LearnerId = "career-test-learner",
            SubjectResults =
            [
                new LearnerSubjectResultDto { SubjectName = "English Home Language", MarkPercentage = 75m },
                new LearnerSubjectResultDto { SubjectName = "Mathematics", MarkPercentage = 85m },
                new LearnerSubjectResultDto { SubjectName = "Physical Sciences", MarkPercentage = 65m },
                new LearnerSubjectResultDto { SubjectName = "Life Sciences", MarkPercentage = 72m },
                new LearnerSubjectResultDto { SubjectName = "Accounting", MarkPercentage = 68m },
                new LearnerSubjectResultDto { SubjectName = "Geography", MarkPercentage = 62m },
                new LearnerSubjectResultDto { SubjectName = "Life Orientation", MarkPercentage = 90m }
            ]
        });

        Assert(result.CalculatedApsScore == 34,
            "APS must calculate from the top six non-Life-Orientation subjects.");
        Assert(result.EligibleCourses.Count == 3,
            "APS calculation must return the three reviewed South African programme candidates.");
        Assert(result.EligibleCourses.All(course => course.UniversityName.Length > 0),
            "All programme candidates must identify their institution.");

        var missingMath = service.CalculateApsAndPathways(new AcademicResultsSubmissionDto
        {
            LearnerId = "career-test-missing-math",
            SubjectResults =
            [
                new LearnerSubjectResultDto { SubjectName = "English", MarkPercentage = 80m },
                new LearnerSubjectResultDto { SubjectName = "Accounting", MarkPercentage = 80m }
            ]
        });
        Assert(missingMath.EligibleCourses.All(course => !course.IsEligible),
            "Programme candidates must not become eligible when required subject prerequisites are absent.");

        AssertThrows(
            () => service.CalculateApsAndPathways(new AcademicResultsSubmissionDto
            {
                LearnerId = "career-test-invalid",
                SubjectResults =
                [
                    new LearnerSubjectResultDto { SubjectName = "Mathematics", MarkPercentage = 101m }
                ]
            }),
            "Invalid marks must be rejected rather than converted into fabricated APS results.");

        AssertThrows(
            () => service.CalculateApsAndPathways(new AcademicResultsSubmissionDto
            {
                LearnerId = "career-test-empty",
                SubjectResults = []
            }),
            "Empty subject submissions must be rejected.");

        Console.WriteLine("Career guidance APS checks passed (5).");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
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
            Console.WriteLine($"[PASS] {message}");
            return;
        }
        throw new InvalidOperationException(message);
    }
}
