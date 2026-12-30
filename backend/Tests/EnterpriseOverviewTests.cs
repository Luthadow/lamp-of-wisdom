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
        var inactiveOrganisation = new OrganisationEntity { Name = "Suspended school", Status = IdentityStatusCodes.Suspended };
        var activeInstitution = new InstitutionEntity { OrganisationId = activeOrganisation.OrganisationId, InstitutionType = "PUBLIC" };
        var inactiveInstitution = new InstitutionEntity { OrganisationId = inactiveOrganisation.OrganisationId, InstitutionType = "PRIVATE" };
        db.Organisations.AddRange(activeOrganisation, inactiveOrganisation);
        db.Institutions.AddRange(activeInstitution, inactiveInstitution);
        db.LearnerSubjectEnrollments.AddRange(
            new LearnerSubjectEnrollmentEntity
            {
                LearnerId = "learner-1",
                SubjectId = "math",
                InstitutionId = activeInstitution.InstitutionId,
                AcademicYear = now.Year,
                Status = "ACTIVE"
            },
            new LearnerSubjectEnrollmentEntity
            {
                LearnerId = "learner-1",
                SubjectId = "science",
                InstitutionId = activeInstitution.InstitutionId,
                AcademicYear = now.Year,
                Status = "ACTIVE"
            },
            new LearnerSubjectEnrollmentEntity
            {
                LearnerId = "learner-2",
                SubjectId = "math",
                InstitutionId = activeInstitution.InstitutionId,
                AcademicYear = now.Year,
                Status = "WITHDRAWN"
            });
        db.Users.AddRange(
            new LampUser
            {
                Id = "active-user",
                UserName = "active@example.test",
                Email = "active@example.test",
                DisplayName = "Alice Smith",
                PlatformRole = "learner",
                AccountStatus = IdentityStatusCodes.Active
            },
            new LampUser
            {
                Id = "suspended-user",
                UserName = "suspended@example.test",
                Email = "suspended@example.test",
                DisplayName = "Bob Jones",
                PlatformRole = "teacher",
                AccountStatus = IdentityStatusCodes.Suspended
            });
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

        var directoryAction = await controller.GetInstitutions(null, 50, 0, CancellationToken.None);
        var directory = (SuperAdminInstitutionDirectoryDto)((OkObjectResult)directoryAction).Value!;
        var activeSchool = directory.Institutions.Single(item => item.InstitutionId == activeInstitution.InstitutionId);
        var inactiveSchool = directory.Institutions.Single(item => item.InstitutionId == inactiveInstitution.InstitutionId);
        Assert(directory.TotalCount == 2 &&
               activeSchool.Name == activeOrganisation.Name &&
               activeSchool.Status == IdentityStatusCodes.Active &&
               activeSchool.LearnersWithActiveSubjectEnrollments == 1 &&
               inactiveSchool.LearnersWithActiveSubjectEnrollments == 0,
            "The institution directory must report stored organisation data and count distinct learners with active enrolments.");

        var filteredDirectoryAction = await controller.GetInstitutions("ACTIVE SCHOOL", 50, 0, CancellationToken.None);
        var filteredDirectory = (SuperAdminInstitutionDirectoryDto)((OkObjectResult)filteredDirectoryAction).Value!;
        Assert(filteredDirectory.TotalCount == 1 &&
               filteredDirectory.Institutions.Single().InstitutionId == activeInstitution.InstitutionId,
            $"Institution search must be case-insensitive and filter the authoritative directory. Found {filteredDirectory.TotalCount}: {string.Join(", ", filteredDirectory.Institutions.Select(item => item.Name))}.");
        Assert(await controller.GetInstitutions(null, 101, 0, CancellationToken.None) is BadRequestObjectResult,
            "Institution directory limits outside the supported range must be rejected.");

        var userDirectoryAction = await controller.GetUsers(null, 50, 0, CancellationToken.None);
        var userDirectory = (SuperAdminUserDirectoryDto)((OkObjectResult)userDirectoryAction).Value!;
        Assert(userDirectory.TotalCount == 2 &&
               userDirectory.Users.Single(user => user.UserId == "active-user").DisplayName == "Alice Smith" &&
               userDirectory.Users.Single(user => user.UserId == "suspended-user").AccountStatus == IdentityStatusCodes.Suspended,
            "The user directory must return persisted user identities and account states.");

        var filteredUsersAction = await controller.GetUsers("ALICE", 50, 0, CancellationToken.None);
        var filteredUsers = (SuperAdminUserDirectoryDto)((OkObjectResult)filteredUsersAction).Value!;
        Assert(filteredUsers.TotalCount == 1 &&
               filteredUsers.Users.Single().UserId == "active-user",
            "User directory search must be case-insensitive and filter authoritative user records.");
        Assert(await controller.GetUsers(null, 101, 0, CancellationToken.None) is BadRequestObjectResult,
            "User directory limits outside the supported range must be rejected.");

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
