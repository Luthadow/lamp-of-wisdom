using LampOfWisdom.Backend.Controllers;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Tests;

public static class EnterpriseOverviewTests
{
    public static async Task RunAllTestsAsync()
    {
        var now = DateTimeOffset.Parse("2026-01-31T12:00:00Z");
        var options = new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"enterprise-overview-{Guid.NewGuid():N}")
            .Options;
        await using var db = new LampDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var activeOrganisation = new OrganisationEntity { Name = "Active school", Status = IdentityStatusCodes.Active };
        var inactiveOrganisation = new OrganisationEntity { Name = "Inactive school", Status = IdentityStatusCodes.Suspended };
        db.Organisations.AddRange(activeOrganisation, inactiveOrganisation);
        db.Institutions.AddRange(
            new InstitutionEntity { OrganisationId = activeOrganisation.OrganisationId },
            new InstitutionEntity { OrganisationId = inactiveOrganisation.OrganisationId });
        db.Users.AddRange(
            new LampUser { Id = "active-user", UserName = "active@example.test", AccountStatus = IdentityStatusCodes.Active },
            new LampUser { Id = "suspended-user", UserName = "suspended@example.test", AccountStatus = IdentityStatusCodes.Suspended });
        db.ClassroomSessions.AddRange(
            new ClassroomSessionEntity { Status = ClassroomSessionStatuses.Live },
            new ClassroomSessionEntity { Status = ClassroomSessionStatuses.Scheduled });
        db.AiUsageRecords.AddRange(
            new AiUsageRecordEntity
            {
                RequestId = "successful-current",
                TimestampUtc = now.UtcDateTime.AddDays(-1),
                Success = true,
                CalculatedCostZAR = 1.25m
            },
            new AiUsageRecordEntity
            {
                RequestId = "failed-current",
                TimestampUtc = now.UtcDateTime.AddDays(-2),
                Success = false,
                CalculatedCostZAR = 0.50m
            },
            new AiUsageRecordEntity
            {
                RequestId = "successful-old",
                TimestampUtc = now.UtcDateTime.AddDays(-31),
                Success = true,
                CalculatedCostZAR = 5m
            });
        db.OutboxEvents.AddRange(
            new OutboxEventEntity { EventId = "pending-event", Status = OutboxEventStatuses.Pending },
            new OutboxEventEntity { EventId = "dead-letter-event", Status = OutboxEventStatuses.DeadLettered });
        await db.SaveChangesAsync();

        var controller = new SuperAdminEnterpriseController(
            null!,
            null!,
            null!,
            db,
            null!,
            new FixedTimeProvider(now),
            Microsoft.Extensions.Options.Options.Create(new CommercialActivationSwitchesOptions()));

        var action = await controller.GetEnterpriseOverview(CancellationToken.None);
        var response = (EnterpriseOverviewDto)((OkObjectResult)action).Value!;
        Assert(response.AsOfUtc == now &&
               response.TotalUsers == 2 &&
               response.ActiveUsers == 1 &&
               response.ActiveInstitutions == 1 &&
               response.LiveClassrooms == 1 &&
               response.AiRequestsLast30Days == 2 &&
               response.FailedAiRequestsLast30Days == 1 &&
               response.AiSpendZarLast30Days == 1.25m &&
               response.OutboxBacklog == 1 &&
               response.DeadLetteredEvents == 1 &&
               response.DatabaseStatus == "HEALTHY",
            "The owner overview must report actual database values and respect status and time filters.");
        Assert(!response.CommercialSwitches.SubscriptionPaymentActivation &&
               !response.CommercialSwitches.RecurringBillingActivation &&
               !response.CommercialSwitches.AddOnPurchaseActivation &&
               !response.CommercialSwitches.TutorPayoutActivation &&
               !response.CommercialSwitches.BankTransferActivation,
            "Commercial switches must be reported as disabled in the safe test configuration.");

        Console.WriteLine("All enterprise overview tests passed.");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
