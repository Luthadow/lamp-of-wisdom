using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Tests;

public static class CurriculumMapGovernanceTests
{
    public static async Task RunAllTestsAsync()
    {
        await VerifyIndependentReviewAndApprovalAsync();
        await VerifyUntrustedSourceAndIncompleteMapsAreRejectedAsync();
        await VerifyChangedContentCannotBeApprovedAsync();
        await VerifyConcurrentReviewsHaveSingleWinnerAsync();
    }

    private static async Task VerifyIndependentReviewAndApprovalAsync()
    {
        await using var db = CreateDatabase();
        var (subject, authorId, reviewerId) = SeedActorsAndSubject(db);
        var service = new CurriculumMapGovernanceService(db, TimeProvider.System);

        var missingCoverage = (await service.GetCoverageAsync(CancellationToken.None))
            .Single(item => item.SubjectId == subject.SubjectId);
        Assert(missingCoverage.CoverageStatus == "MISSING_MAP" && missingCoverage.LearningMapId is null,
            "The coverage report must identify a catalogue subject with no map.");

        var draft = await service.ImportDraftAsync(authorId, ValidRequest(subject.SubjectId), CancellationToken.None);
        Assert((await service.GetApprovedSubjectsAsync(CancellationToken.None))
                .Any(option => option.SubjectId == subject.SubjectId && option.Grade == subject.Grade),
            "The admin import subject catalogue must expose approved CAPS subject options.");
        Assert(draft.Status == "DRAFT" &&
               draft.Topics.All(topic => topic.Status == "DRAFT") &&
               draft.Topics.SelectMany(topic => topic.Outcomes).All(outcome => outcome.Status == "DRAFT"),
            "Imported curriculum material must remain a draft.");
        Assert(!await db.CurriculumLearningMaps.AnyAsync(map => map.Status == "APPROVED_FOR_USE"),
            "Draft maps must not become available to learner learning-map queries.");

        await service.SubmitAsync(authorId, draft.LearningMapId, CancellationToken.None);
        await AssertGovernanceErrorAsync(
            () => service.ReviewAsync(authorId, draft.LearningMapId, ApprovedReview(draft.ContentFingerprint), CancellationToken.None),
            "INDEPENDENT_REVIEW_REQUIRED");

        var approved = await service.ReviewAsync(reviewerId, draft.LearningMapId, ApprovedReview(draft.ContentFingerprint), CancellationToken.None);
        Assert(approved.Status == "APPROVED_FOR_USE" &&
               approved.Topics.All(topic => topic.Status == "APPROVED_FOR_USE") &&
               approved.Topics.SelectMany(topic => topic.Outcomes).All(outcome => outcome.Status == "APPROVED_FOR_USE"),
            "A distinct reviewer must be able to approve the complete map.");
        Assert(await db.CurriculumLearningMaps.AnyAsync(map =>
                map.LearningMapId == draft.LearningMapId &&
                map.Status == "APPROVED_FOR_USE"),
            "Only the independent approval transition should enable learner map access.");
        Assert(await db.SecurityAuditEvents.CountAsync(record =>
                record.ResourceType == "CURRICULUM_LEARNING_MAP" &&
                record.ResourceId == draft.LearningMapId.ToString()) == 3,
            "Import, submission, and review must each have an audit event.");
        var approvedCoverage = (await service.GetCoverageAsync(CancellationToken.None))
            .Single(item => item.SubjectId == subject.SubjectId);
        Assert(approvedCoverage.CoverageStatus == "MISSING_EVIDENCE",
            "Approved map records without outcome evidence must remain flagged as incomplete coverage.");
    }

    private static async Task VerifyUntrustedSourceAndIncompleteMapsAreRejectedAsync()
    {
        await using var db = CreateDatabase();
        var (subject, authorId, _) = SeedActorsAndSubject(db);
        var service = new CurriculumMapGovernanceService(db, TimeProvider.System);

        var invalidSource = ValidRequest(subject.SubjectId);
        invalidSource.SourceUrl = "https://example.com/caps.pdf";
        await AssertGovernanceErrorAsync(
            () => service.ImportDraftAsync(authorId, invalidSource, CancellationToken.None),
            "UNVERIFIED_MAP_SOURCE");
        Assert(!await db.CurriculumLearningMaps.AnyAsync(),
            "A non-DBE source must not create even a draft map.");

        var missingProvenance = ValidRequest(subject.SubjectId);
        missingProvenance.SourceDocumentVersion = string.Empty;
        await AssertGovernanceErrorAsync(
            () => service.ImportDraftAsync(authorId, missingProvenance, CancellationToken.None),
            "INVALID_MAP_METADATA");

        var oversizedRightsBasis = ValidRequest(subject.SubjectId);
        oversizedRightsBasis.RightsBasis = new string('R', 65);
        await AssertGovernanceErrorAsync(
            () => service.ImportDraftAsync(authorId, oversizedRightsBasis, CancellationToken.None),
            "INVALID_MAP_METADATA");

        var malformedTopic = ValidRequest(subject.SubjectId);
        malformedTopic.Topics[0].ParentTopicId = null!;
        await AssertGovernanceErrorAsync(
            () => service.ImportDraftAsync(authorId, malformedTopic, CancellationToken.None),
            "INVALID_MAP_TOPICS");

        var draft = await service.ImportDraftAsync(authorId, ValidRequest(subject.SubjectId), CancellationToken.None);
        await AssertGovernanceErrorAsync(
            () => service.ReviewAsync("reviewer", draft.LearningMapId, new CurriculumMapReviewRequest
            {
                Decision = "APPROVE",
                Notes = "Checked",
                ContentFingerprint = draft.ContentFingerprint,
                SourceVerified = true,
                ContentVerified = true
            }, CancellationToken.None),
            "MAP_NOT_AWAITING_REVIEW");

        await service.SubmitAsync(authorId, draft.LearningMapId, CancellationToken.None);
        await AssertGovernanceErrorAsync(
            () => service.ReviewAsync("reviewer", draft.LearningMapId, new CurriculumMapReviewRequest
            {
                Decision = "APPROVE",
                Notes = "Checked",
                SourceVerified = true,
                ContentVerified = false,
                ContentFingerprint = draft.ContentFingerprint
            }, CancellationToken.None),
            "MAP_VERIFICATION_REQUIRED");
    }

    private static async Task VerifyChangedContentCannotBeApprovedAsync()
    {
        await using var db = CreateDatabase();
        var (subject, authorId, reviewerId) = SeedActorsAndSubject(db);
        var service = new CurriculumMapGovernanceService(db, TimeProvider.System);
        var draft = await service.ImportDraftAsync(authorId, ValidRequest(subject.SubjectId), CancellationToken.None);
        await service.SubmitAsync(authorId, draft.LearningMapId, CancellationToken.None);

        var outcome = await db.CurriculumLearningOutcomes.SingleAsync();
        outcome.Description = "Content changed after the reviewer inspected the map.";
        await db.SaveChangesAsync();

        await AssertGovernanceErrorAsync(
            () => service.ReviewAsync(reviewerId, draft.LearningMapId, ApprovedReview(draft.ContentFingerprint), CancellationToken.None),
            "MAP_CONTENT_CHANGED");
        Assert(await db.CurriculumLearningMaps
                .Where(map => map.LearningMapId == draft.LearningMapId)
                .Select(map => map.Status)
                .SingleAsync() == "PENDING_VERIFICATION",
            "Stale review submissions must not change the map status.");
    }

    private static async Task VerifyConcurrentReviewsHaveSingleWinnerAsync()
    {
        var options = CreateOptions();
        await using var setupDb = CreateDatabase(options);
        var subject = setupDb.CurriculumSubjectRecords.Single();
        var authorId = "map-author";
        var service = new CurriculumMapGovernanceService(setupDb, TimeProvider.System);
        var draft = await service.ImportDraftAsync(authorId, ValidRequest(subject.SubjectId), CancellationToken.None);
        await service.SubmitAsync(authorId, draft.LearningMapId, CancellationToken.None);

        await using var approvalDb = new LampDbContext(options);
        await using var rejectionDb = new LampDbContext(options);
        _ = await approvalDb.CurriculumLearningMaps.SingleAsync(map => map.LearningMapId == draft.LearningMapId);
        _ = await rejectionDb.CurriculumLearningMaps.SingleAsync(map => map.LearningMapId == draft.LearningMapId);
        var approvalService = new CurriculumMapGovernanceService(approvalDb, TimeProvider.System);
        var rejectionService = new CurriculumMapGovernanceService(rejectionDb, TimeProvider.System);

        await approvalService.ReviewAsync(
            "map-reviewer",
            draft.LearningMapId,
            ApprovedReview(draft.ContentFingerprint),
            CancellationToken.None);
        await AssertGovernanceErrorAsync(
            () => rejectionService.ReviewAsync("map-reviewer-2", draft.LearningMapId, new CurriculumMapReviewRequest
            {
                Decision = "REJECT",
                Notes = "Concurrent rejection",
                ContentFingerprint = draft.ContentFingerprint
            }, CancellationToken.None),
            "MAP_CONCURRENTLY_CHANGED");
        Assert(await setupDb.CurriculumLearningMaps
                .Where(map => map.LearningMapId == draft.LearningMapId)
                .Select(map => map.Status)
                .SingleAsync() == "APPROVED_FOR_USE",
            "A concurrent review must not overwrite the winning decision.");
    }

    private static DbContextOptions<LampDbContext> CreateOptions() =>
        new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"curriculum-map-governance-{Guid.NewGuid():N}")
            .Options;

    private static LampDbContext CreateDatabase(DbContextOptions<LampDbContext>? options = null)
    {
        var db = new LampDbContext(options ?? CreateOptions());
        db.Set<CurriculumJurisdictionEntity>().AddRange(CurriculumRegistrySeed.Jurisdictions);
        db.Set<CurriculumFrameworkEntity>().AddRange(CurriculumRegistrySeed.Frameworks);
        db.Set<CurriculumStageEntity>().AddRange(CurriculumRegistrySeed.Stages);
        db.Set<CurriculumCanonicalSubjectEntity>().AddRange(CurriculumRegistrySeed.CanonicalSubjects);
        db.Users.AddRange(
            new LampUser { Id = "map-author", UserName = "map-author", NormalizedUserName = "MAP-AUTHOR" },
            new LampUser { Id = "map-reviewer", UserName = "map-reviewer", NormalizedUserName = "MAP-REVIEWER" },
            new LampUser { Id = "map-reviewer-2", UserName = "map-reviewer-2", NormalizedUserName = "MAP-REVIEWER-2" });
        db.CurriculumSubjectRecords.Add(CapsCurriculumSeed.Subjects.First(subject =>
            subject.IsSelectable && subject.Grade == 4));
        db.SaveChanges();
        return db;
    }

    private static (CurriculumSubjectRecordEntity Subject, string AuthorId, string ReviewerId) SeedActorsAndSubject(
        LampDbContext db)
    {
        var subject = db.CurriculumSubjectRecords.Single();
        return (subject, "map-author", "map-reviewer");
    }

    private static CurriculumMapImportRequest ValidRequest(string subjectId) => new()
    {
        SubjectId = subjectId,
        Title = "Grade 4 CAPS map",
        SourceDocument = "CAPS Grade 4 official curriculum document",
        SourceUrl = "https://www.education.gov.za/documents/caps-grade-4.pdf",
        SourceDocumentVersion = "2026",
        RightsBasis = "Official DBE educational source",
        Topics =
        [
            new CurriculumMapTopicImportRequest
            {
                Title = "Number concepts",
                SortOrder = 1,
                Outcomes =
                [
                    new CurriculumMapOutcomeImportRequest
                    {
                        OutcomeCode = "OUT-1",
                        Description = "Apply the verified outcome for this topic.",
                        CognitiveLevel = "APPLYING",
                        SortOrder = 1
                    }
                ]
            }
        ]
    };

    private static CurriculumMapReviewRequest ApprovedReview(string contentFingerprint) => new()
    {
        Decision = "APPROVE",
        Notes = "The source and all imported map entries were checked.",
        ContentFingerprint = contentFingerprint,
        SourceVerified = true,
        ContentVerified = true
    };

    private static async Task AssertGovernanceErrorAsync(Func<Task> action, string expectedCode)
    {
        try
        {
            await action();
        }
        catch (CurriculumMapGovernanceException exception) when (exception.Code == expectedCode)
        {
            return;
        }
        throw new InvalidOperationException($"Expected curriculum-map error {expectedCode}.");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
