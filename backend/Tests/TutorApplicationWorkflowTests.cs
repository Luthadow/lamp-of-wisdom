using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Tests;

public static class TutorApplicationWorkflowTests
{
    public static void RunAllTests()
    {
        var options = new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"tutor-applications-{Guid.NewGuid():N}")
            .Options;

        using var db = new LampDbContext(options);
        db.Database.EnsureCreated();

        var applicationModel = db.Model.FindEntityType(typeof(TutorApplicationEntity));
        var reviewModel = db.Model.FindEntityType(typeof(TutorApplicationReviewEntity));
        Assert(
            "Tutor applications have a unique applicant index",
            applicationModel?.GetIndexes().Any(index =>
                index.IsUnique &&
                index.Properties.Count == 1 &&
                index.Properties[0].Name == nameof(TutorApplicationEntity.UserId)) == true);
        Assert(
            "Review history is related to its application and reviewer",
            reviewModel?.GetForeignKeys().Count() == 2);
        Assert(
            "Application revisions use optimistic concurrency",
            applicationModel?.FindProperty(nameof(TutorApplicationEntity.Revision))?.IsConcurrencyToken == true);

        Assert(
            "Draft and information-requested applications remain editable",
            TutorApplicationPolicy.IsEditable(TutorApplicationStatuses.Draft) &&
            TutorApplicationPolicy.IsEditable(TutorApplicationStatuses.MoreInformationRequired));
        Assert(
            "Submitted applications cannot be edited",
            !TutorApplicationPolicy.IsEditable(TutorApplicationStatuses.Submitted));
        Assert(
            "Drafts cannot be reviewed and requested information must be resubmitted before approval",
            !TutorApplicationPolicy.IsReviewable(TutorApplicationStatuses.Draft) &&
            TutorApplicationPolicy.IsReviewable(TutorApplicationStatuses.Submitted) &&
            !TutorApplicationPolicy.IsReviewable(TutorApplicationStatuses.MoreInformationRequired) &&
            !TutorApplicationPolicy.CanApproveFromStatus(TutorApplicationStatuses.MoreInformationRequired) &&
            TutorApplicationPolicy.CanApproveFromStatus(TutorApplicationStatuses.UnderReview));
        Assert(
            "Approval requires all three verifications and applicant safeguarding consent",
            TutorApplicationPolicy.CanApprove(
                true,
                TutorVerificationStatuses.Verified,
                TutorVerificationStatuses.Verified,
                TutorVerificationStatuses.Verified) &&
            !TutorApplicationPolicy.CanApprove(
                true,
                TutorVerificationStatuses.Pending,
                TutorVerificationStatuses.Verified,
                TutorVerificationStatuses.Verified) &&
            !TutorApplicationPolicy.CanApprove(
                false,
                TutorVerificationStatuses.Verified,
                TutorVerificationStatuses.Verified,
                TutorVerificationStatuses.Verified));
        Assert(
            "Approved and rejected decisions are final",
            TutorApplicationPolicy.IsFinal(TutorApplicationStatuses.Approved) &&
            TutorApplicationPolicy.IsFinal(TutorApplicationStatuses.Rejected) &&
            !TutorApplicationPolicy.IsFinal(TutorApplicationStatuses.UnderReview));

        var applicant = new LampUser
        {
            Id = "tutor-applicant",
            UserName = "applicant@example.test",
            NormalizedUserName = "APPLICANT@EXAMPLE.TEST",
            Email = "applicant@example.test",
            NormalizedEmail = "APPLICANT@EXAMPLE.TEST"
        };
        var owner = new LampUser
        {
            Id = "platform-owner",
            UserName = "owner@example.test",
            NormalizedUserName = "OWNER@EXAMPLE.TEST",
            Email = "owner@example.test",
            NormalizedEmail = "OWNER@EXAMPLE.TEST"
        };
        db.Users.AddRange(applicant, owner);

        var application = new TutorApplicationEntity
        {
            UserId = applicant.Id,
            Status = TutorApplicationStatuses.Submitted,
            SubjectsJson = "[\"Mathematics\"]",
            GradeLevelsJson = "[\"Grade 12\"]",
            CurriculaJson = "[\"CAPS\"]",
            TeachingLanguagesJson = "[\"English\"]"
        };
        db.TutorApplications.Add(application);
        db.TutorApplicationReviews.Add(new TutorApplicationReviewEntity
        {
            ApplicationId = application.ApplicationId,
            ReviewedByUserId = owner.Id,
            PreviousStatus = TutorApplicationStatuses.Submitted,
            Decision = TutorApplicationStatuses.UnderReview,
            IdentityVerificationStatus = TutorVerificationStatuses.Pending,
            QualificationVerificationStatus = TutorVerificationStatuses.Pending,
            SafeguardingVerificationStatus = TutorVerificationStatuses.Pending,
            Notes = "Review started.",
            CorrelationId = "test-correlation"
        });
        db.OutboxEvents.Add(new OutboxEventEntity
        {
            EventType = "TutorApplicationReviewed",
            CorrelationId = "test-correlation",
            PayloadJson = "{\"decision\":\"UNDER_REVIEW\"}"
        });
        db.SaveChanges();

        Assert(
            "Application, review history, and outbox event persist",
            db.TutorApplications.Count() == 1 &&
            db.TutorApplicationReviews.Count() == 1 &&
            db.OutboxEvents.Count(item => item.EventType == "TutorApplicationReviewed") == 1);
    }

    private static void Assert(string name, bool condition)
    {
        if (!condition)
        {
            throw new InvalidOperationException($"Tutor application test failed: {name}.");
        }

        Console.WriteLine($"[PASS] {name}");
    }
}
