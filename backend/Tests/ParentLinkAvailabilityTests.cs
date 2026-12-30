using LampOfWisdom.Backend.Controllers;
using LampOfWisdom.Backend.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LampOfWisdom.Backend.Tests;

public static class ParentLinkAvailabilityTests
{
    public static async Task RunAllTestsAsync()
    {
        var options = new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"parent-link-availability-{Guid.NewGuid():N}")
            .Options;
        await using var db = new LampDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var controller = CreateController(db, "parent-1");
        var requestResult = await controller.RequestLink(new ParentLinkRequestDto
        {
            ParentId = "parent-1",
            LearnerAccountNumber = "LW-LRN-123456"
        });
        AssertUnavailable(requestResult, "A new guardian link must not be accepted before OTP delivery is configured.");

        var verifyResult = await controller.VerifyLink(new ParentLinkVerifyDto
        {
            ParentId = "parent-1",
            LearnerAccountNumber = "LW-LRN-123456",
            OtpCode = "123456"
        });
        AssertUnavailable(verifyResult, "Guardian verification must remain unavailable until a delivered OTP can be validated.");

        Assert(!await db.ParentLearnerLinks.AnyAsync(),
            "Unavailable link and verification requests must not create or activate relationship records.");
        Assert(!await db.UserRoleAssignments.AnyAsync(),
            "Unavailable verification must not assign the parent/guardian role.");

        var mismatchedIdentityController = CreateController(db, "different-parent");
        Assert(await mismatchedIdentityController.RequestLink(new ParentLinkRequestDto
        {
            ParentId = "parent-1",
            LearnerAccountNumber = "LW-LRN-123456"
        }) is ForbidResult, "Link requests must continue to reject another parent's identity.");

        Console.WriteLine("All parent link availability tests passed.");
    }

    private static ParentChildController CreateController(LampDbContext db, string parentId)
    {
        var controller = new ParentChildController(db, null!, null!)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        [new Claim(ClaimTypes.NameIdentifier, parentId)],
                        "Test"))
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

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
