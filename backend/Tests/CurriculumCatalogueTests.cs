using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace LampOfWisdom.Backend.Tests;

public static class CurriculumCatalogueTests
{
    public static void RunAllTests()
    {
        VerifyGradeCoverageAndVerificationGuardrails();
        VerifyProvisionalSubjectsCannotBeEnrolled();
        VerifyApprovedSelectionRequiresAndUsesActiveRules();
        VerifyLearnerSubjectContextIsApprovedCurrentAndSelfScoped();
        VerifyLibraryDoesNotGrantDefaultEntitlements();
    }

    private static void VerifyGradeCoverageAndVerificationGuardrails()
    {
        var records = CapsCurriculumSeed.Subjects;
        var grades = records.Select(record => record.Grade).Distinct().Order().ToArray();
        Assert(grades.SequenceEqual(Enumerable.Range(4, 9)), "Catalogue records must cover every grade from 4 through 12.");
        Assert(records.All(record =>
                record.VerificationStatus == "PENDING_VERIFICATION" &&
                !record.ApprovedForSelection &&
                record.OfficialSubjectCode is null),
            "Provisional records must not claim verification, approval, or an official subject code.");

        foreach (var grade in Enumerable.Range(4, 3))
        {
            var gradeRecords = records.Where(record => record.Grade == grade).ToList();
            Assert(gradeRecords.Any(record => record.SelectionGroup == "home_language"), $"Grade {grade} must include home-language pathways.");
            Assert(gradeRecords.Any(record => record.SelectionGroup == "first_additional_language"), $"Grade {grade} must include first-additional-language pathways.");
            Assert(gradeRecords.Count(record => record.Classification == "PROVISIONAL_PRESCRIBED") == 4,
                $"Grade {grade} must include its four non-language Intermediate Phase subject areas.");
        }

        foreach (var grade in Enumerable.Range(7, 3))
        {
            Assert(records.Count(record =>
                    record.Grade == grade &&
                    record.Classification == "PROVISIONAL_PRESCRIBED") == 7,
                $"Grade {grade} must include its seven non-language Senior Phase subject areas.");
        }

        foreach (var grade in Enumerable.Range(10, 3))
        {
            var gradeRecords = records.Where(record => record.Grade == grade).ToList();
            var mathematicsOptions = gradeRecords
                .Where(record => record.SelectionGroup == "fet_mathematics_choice")
                .Select(record => record.CanonicalSubjectId)
                .Distinct(StringComparer.Ordinal)
                .ToArray();
            Assert(mathematicsOptions.Contains("caps.za.ncs.mathematics", StringComparer.Ordinal) &&
                   mathematicsOptions.Contains("caps.za.ncs.mathematical_literacy", StringComparer.Ordinal),
                $"Grade {grade} must keep Mathematics and Mathematical Literacy as distinct provisional paths.");
            Assert(gradeRecords.Any(record => record.CanonicalSubjectId == "caps.za.ncs.technical_mathematics"),
                $"Grade {grade} must represent Technical Mathematics separately.");
        }

        Assert(CapsCurriculumSeed.PolicyRules.All(rule => !rule.IsActive && !rule.ApprovedForUse),
            "Unverified selection policies must remain inactive.");
        Assert(new AcademicIntelligenceService(NullLogger<AcademicIntelligenceService>.Instance)
                .GetDynamicSubjectCatalogue("South Africa", "CAPS", "Grade 12")
                .Count == 0,
            "The legacy hand-coded CAPS catalogue must not override the versioned catalogue.");
    }

    private static void VerifyProvisionalSubjectsCannotBeEnrolled()
    {
        var options = new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"curriculum-tests-{Guid.NewGuid():N}")
            .Options;

        using var db = new LampDbContext(options);
        var subject = CapsCurriculumSeed.Subjects.Single(record =>
            record.Grade == 10 &&
            record.CanonicalSubjectId == "caps.za.ncs.mathematics");
        db.CurriculumSubjectRecords.Add(subject);
        db.SaveChanges();

        var service = new CurriculumCatalogueService(db, TimeProvider.System);
        var result = service.ValidateOfficialSelectionAsync(
                subject.Country,
                subject.EducationSystem,
                subject.Curriculum,
                subject.Grade,
                DateTime.UtcNow.Year,
                [subject.SubjectId],
                null)
            .GetAwaiter()
            .GetResult();

        Assert(!result.IsValid && result.ErrorCode == "SUBJECT_NOT_APPROVED",
            "A provisional curriculum record must be rejected for official enrolment.");
    }

    private static void VerifyLibraryDoesNotGrantDefaultEntitlements()
    {
        var academicService = new AcademicIntelligenceService(NullLogger<AcademicIntelligenceService>.Instance);
        var learnerId = $"learner-without-rental-{Guid.NewGuid():N}";
        Assert(academicService.GetLearnerBooks(learnerId).Count == 0,
            "A learner without an active library entitlement must not receive a default book.");

        try
        {
            academicService.GetSecureReadingContent(learnerId, "book_math_g12");
        }
        catch (UnauthorizedAccessException)
        {
            var subscription = academicService.PurchaseAnnualBookAccess(learnerId, "book_math_g12");
            Assert(subscription.IsActive &&
                   academicService.GetLearnerBooks(learnerId).Any(book => book.BookId == "book_math_g12"),
                "A valid active library entitlement must still expose its rented book.");
            Assert(!academicService.GetSecureReadingContent(learnerId, "book_math_g12").IsDownloadable,
                "An active entitlement must retain secure online reading.");
            return;
        }

        throw new InvalidOperationException("Reading content must require an active library entitlement.");
    }

    private static void VerifyLearnerSubjectContextIsApprovedCurrentAndSelfScoped()
    {
        var options = new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"learner-subject-context-tests-{Guid.NewGuid():N}")
            .Options;

        using var db = new LampDbContext(options);
        var academicYear = DateTime.UtcNow.Year;
        var learnerId = $"learner-{Guid.NewGuid():N}";
        var otherLearnerId = $"learner-{Guid.NewGuid():N}";
        db.Users.AddRange(
            new LampUser { Id = learnerId, UserName = learnerId, Email = $"{learnerId}@example.test" },
            new LampUser { Id = otherLearnerId, UserName = otherLearnerId, Email = $"{otherLearnerId}@example.test" });

        var source = CapsCurriculumSeed.Subjects.Single(record =>
            record.Grade == 10 &&
            record.CanonicalSubjectId == "caps.za.ncs.mathematics");
        var approvedSubject = new CurriculumSubjectRecordEntity
        {
            SubjectId = source.SubjectId,
            CanonicalSubjectId = source.CanonicalSubjectId,
            SubjectName = source.SubjectName,
            Country = source.Country,
            EducationSystem = source.EducationSystem,
            Curriculum = source.Curriculum,
            CurriculumVersion = "verified-test-version",
            PolicyVersion = "verified-test-policy",
            Phase = source.Phase,
            Grade = source.Grade,
            VerificationStatus = "APPROVED_FOR_USE",
            ApprovedForSelection = true,
            IsSelectable = true
        };
        var pendingSource = CapsCurriculumSeed.Subjects.Single(record =>
            record.Grade == 10 &&
            record.CanonicalSubjectId == "caps.za.ncs.mathematical_literacy");
        var pendingSubject = new CurriculumSubjectRecordEntity
        {
            SubjectId = pendingSource.SubjectId,
            CanonicalSubjectId = pendingSource.CanonicalSubjectId,
            SubjectName = pendingSource.SubjectName,
            Country = pendingSource.Country,
            EducationSystem = pendingSource.EducationSystem,
            Curriculum = pendingSource.Curriculum,
            CurriculumVersion = "pending-test-version",
            PolicyVersion = "pending-test-policy",
            Phase = pendingSource.Phase,
            Grade = pendingSource.Grade,
            VerificationStatus = "PENDING_VERIFICATION",
            ApprovedForSelection = false
        };
        db.CurriculumSubjectRecords.AddRange(approvedSubject, pendingSubject);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        db.LearnerSubjectEnrollments.AddRange(
            new LearnerSubjectEnrollmentEntity
            {
                LearnerId = learnerId,
                SubjectId = approvedSubject.SubjectId,
                AcademicYear = academicYear,
                Status = "ACTIVE",
                EffectiveFrom = today.AddDays(-1)
            },
            new LearnerSubjectEnrollmentEntity
            {
                LearnerId = learnerId,
                SubjectId = pendingSubject.SubjectId,
                AcademicYear = academicYear,
                Status = "ACTIVE",
                EffectiveFrom = today.AddDays(-1)
            },
            new LearnerSubjectEnrollmentEntity
            {
                LearnerId = otherLearnerId,
                SubjectId = approvedSubject.SubjectId,
                AcademicYear = academicYear,
                Status = "ACTIVE",
                EffectiveFrom = today.AddDays(-1)
            });
        db.SaveChanges();

        var service = new CurriculumCatalogueService(db, TimeProvider.System);
        var subjects = service.GetLearnerOfficialSubjectRecordsAsync(learnerId, academicYear)
            .GetAwaiter()
            .GetResult();

        Assert(subjects.Count == 1 &&
               subjects[0].SubjectId == approvedSubject.SubjectId &&
               subjects[0].CanonicalSubjectId == approvedSubject.CanonicalSubjectId &&
               subjects[0].AcademicYear == academicYear &&
               subjects[0].CurriculumVersion == approvedSubject.CurriculumVersion,
            "The learner subject context must include only the learner's active, effective, approved current-year enrolments with full curriculum context.");
    }

    private static void VerifyApprovedSelectionRequiresAndUsesActiveRules()
    {
        var options = new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"approved-curriculum-tests-{Guid.NewGuid():N}")
            .Options;

        using var db = new LampDbContext(options);
        var sourceSubject = CapsCurriculumSeed.Subjects.Single(record =>
            record.Grade == 10 &&
            record.CanonicalSubjectId == "caps.za.ncs.mathematics");
        var subject = new CurriculumSubjectRecordEntity
        {
            SubjectId = sourceSubject.SubjectId,
            CanonicalSubjectId = sourceSubject.CanonicalSubjectId,
            Country = sourceSubject.Country,
            EducationSystem = sourceSubject.EducationSystem,
            Curriculum = sourceSubject.Curriculum,
            CurriculumVersion = "test-version",
            PolicyVersion = "test-version",
            Grade = sourceSubject.Grade,
            SubjectName = sourceSubject.SubjectName,
            Category = sourceSubject.Category,
            Classification = sourceSubject.Classification,
            SelectionGroup = sourceSubject.SelectionGroup,
            IsSelectable = true,
            VerificationStatus = "APPROVED_FOR_USE",
            ApprovedForSelection = true
        };
        db.CurriculumSubjectRecords.Add(subject);
        db.CurriculumPolicyRules.Add(new CurriculumPolicyRuleEntity
        {
            RuleId = "test-grade-10-math-choice",
            Country = subject.Country,
            EducationSystem = subject.EducationSystem,
            Curriculum = subject.Curriculum,
            CurriculumVersion = subject.CurriculumVersion,
            PolicyVersion = subject.PolicyVersion,
            MinimumGrade = 10,
            MaximumGrade = 12,
            RuleType = "SELECTION_GROUP_COUNTS",
            RuleDefinitionJson = "[{\"SelectionGroup\":\"fet_mathematics_choice\",\"Minimum\":1,\"Maximum\":1}]",
            SourceAuthority = "test",
            SourceDocument = "test",
            SourceUrl = "https://example.invalid",
            VerificationStatus = "APPROVED_FOR_USE",
            ApprovedForUse = true,
            IsActive = true,
            VerificationNotes = "Test-only verified selection rule."
        });
        db.SaveChanges();

        var result = new CurriculumCatalogueService(db, TimeProvider.System)
            .ValidateOfficialSelectionAsync(
                subject.Country,
                subject.EducationSystem,
                subject.Curriculum,
                subject.Grade,
                DateTime.UtcNow.Year,
                [subject.SubjectId],
                null)
            .GetAwaiter()
            .GetResult();

        Assert(result.IsValid && result.Subjects.Count == 1,
            "Verified subjects may be enrolled only when an applicable approved policy rule validates the selection.");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
