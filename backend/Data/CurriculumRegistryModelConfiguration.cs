using Microsoft.EntityFrameworkCore;
using LampOfWisdom.Backend.Models;

namespace LampOfWisdom.Backend.Data;

public static class CurriculumRegistryModelConfiguration
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CurriculumJurisdictionEntity>(entity =>
        {
            entity.ToTable("curriculum_jurisdictions");
            entity.HasKey(item => item.CountryCode);
            entity.Property(item => item.CountryCode).HasMaxLength(2).IsRequired();
            entity.Property(item => item.Iso3Code).HasMaxLength(3).IsRequired();
            entity.Property(item => item.CountryName).HasMaxLength(120).IsRequired();
            entity.Property(item => item.Region).HasMaxLength(40).IsRequired();
            entity.Property(item => item.VerificationStatus).HasMaxLength(40).IsRequired();
            entity.Property(item => item.SourceAuthority).HasMaxLength(160).IsRequired();
            entity.Property(item => item.SourceDocument).HasMaxLength(160).IsRequired();
            entity.Property(item => item.SourceUrl).HasMaxLength(2048).IsRequired();
            entity.HasIndex(item => item.Iso3Code).IsUnique();
            entity.HasData(CurriculumRegistrySeed.Jurisdictions);
        });

        modelBuilder.Entity<CurriculumFrameworkEntity>(entity =>
        {
            entity.ToTable("curriculum_frameworks");
            entity.HasKey(item => item.FrameworkId);
            entity.Property(item => item.FrameworkId).HasMaxLength(100).IsRequired();
            entity.Property(item => item.CountryCode).HasMaxLength(2);
            entity.Property(item => item.FrameworkCode).HasMaxLength(80).IsRequired();
            entity.Property(item => item.FrameworkName).HasMaxLength(180).IsRequired();
            entity.Property(item => item.FrameworkKind).HasMaxLength(48).IsRequired();
            entity.Property(item => item.EducationSystem).HasMaxLength(160).IsRequired();
            entity.Property(item => item.AuthorityName).HasMaxLength(240);
            entity.Property(item => item.AuthorityUrl).HasMaxLength(2048);
            entity.Property(item => item.SourceDocument).HasMaxLength(300);
            entity.Property(item => item.SourceUrl).HasMaxLength(2048);
            entity.Property(item => item.CurriculumVersion).HasMaxLength(80).IsRequired();
            entity.Property(item => item.VerificationStatus).HasMaxLength(40).IsRequired();
            entity.Property(item => item.VerificationNotes).HasMaxLength(2000).IsRequired();
            entity.HasOne<CurriculumJurisdictionEntity>()
                .WithMany()
                .HasForeignKey(item => item.CountryCode)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.CountryCode, item.IsInternational, item.VerificationStatus });
            entity.HasData(CurriculumRegistrySeed.Frameworks);
        });

        modelBuilder.Entity<CurriculumStageEntity>(entity =>
        {
            entity.ToTable("curriculum_stages");
            entity.HasKey(item => item.StageId);
            entity.Property(item => item.StageId).HasMaxLength(120).IsRequired();
            entity.Property(item => item.FrameworkId).HasMaxLength(100).IsRequired();
            entity.Property(item => item.StageCode).HasMaxLength(80).IsRequired();
            entity.Property(item => item.StageName).HasMaxLength(160).IsRequired();
            entity.Property(item => item.LocalGradeLabel).HasMaxLength(100).IsRequired();
            entity.Property(item => item.SourceDocument).HasMaxLength(300);
            entity.Property(item => item.SourceUrl).HasMaxLength(2048);
            entity.Property(item => item.VerificationStatus).HasMaxLength(40).IsRequired();
            entity.HasOne<CurriculumFrameworkEntity>()
                .WithMany()
                .HasForeignKey(item => item.FrameworkId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.FrameworkId, item.SortOrder }).IsUnique();
            entity.HasData(CurriculumRegistrySeed.Stages);
        });

        modelBuilder.Entity<CurriculumCanonicalSubjectEntity>(entity =>
        {
            entity.ToTable("curriculum_canonical_subjects");
            entity.HasKey(item => item.CanonicalSubjectId);
            entity.Property(item => item.CanonicalSubjectId).HasMaxLength(180).IsRequired();
            entity.Property(item => item.DisplayName).HasMaxLength(180).IsRequired();
            entity.Property(item => item.Description).HasMaxLength(1000).IsRequired();
            entity.Property(item => item.VerificationStatus).HasMaxLength(40).IsRequired();
            entity.HasData(CurriculumRegistrySeed.CanonicalSubjects);
        });

        modelBuilder.Entity<CurriculumSubjectRecordEntity>(entity =>
        {
            entity.Property(item => item.FrameworkId).HasMaxLength(100);
            entity.Property(item => item.StageId).HasMaxLength(120);
            entity.Property(item => item.TeachingLanguage).HasMaxLength(80);
            entity.Property(item => item.AssessmentPathway).HasMaxLength(120);
            entity.Property(item => item.PrerequisitesJson)
                .HasColumnType("jsonb")
                .HasDefaultValueSql("'[]'::jsonb")
                .IsRequired();
            entity.HasOne<CurriculumFrameworkEntity>()
                .WithMany()
                .HasForeignKey(item => item.FrameworkId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumStageEntity>()
                .WithMany()
                .HasForeignKey(item => item.StageId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumCanonicalSubjectEntity>()
                .WithMany()
                .HasForeignKey(item => item.CanonicalSubjectId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.FrameworkId, item.StageId, item.VerificationStatus });
        });

        modelBuilder.Entity<InstitutionCurriculumFrameworkEntity>(entity =>
        {
            entity.ToTable("institution_curriculum_frameworks");
            entity.HasKey(item => item.MappingId);
            entity.Property(item => item.FrameworkId).HasMaxLength(100).IsRequired();
            entity.Property(item => item.VerificationStatus).HasMaxLength(40).IsRequired();
            entity.Property(item => item.SourceAuthority).HasMaxLength(180).IsRequired();
            entity.Property(item => item.SourceDocument).HasMaxLength(300).IsRequired();
            entity.Property(item => item.SourceUrl).HasMaxLength(2048).IsRequired();
            entity.HasOne<InstitutionEntity>()
                .WithMany()
                .HasForeignKey(item => item.InstitutionId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumFrameworkEntity>()
                .WithMany()
                .HasForeignKey(item => item.FrameworkId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.InstitutionId, item.FrameworkId }).IsUnique();
        });

        modelBuilder.Entity<CurriculumApprovalHistoryEntity>(entity =>
        {
            entity.ToTable("curriculum_approval_history");
            entity.HasKey(item => item.ApprovalId);
            entity.Property(item => item.RecordType).HasMaxLength(80).IsRequired();
            entity.Property(item => item.RecordId).HasMaxLength(180).IsRequired();
            entity.Property(item => item.Action).HasMaxLength(80).IsRequired();
            entity.Property(item => item.ApprovingAuthority).HasMaxLength(240).IsRequired();
            entity.Property(item => item.ApproverUserId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.SourceDocument).HasMaxLength(300).IsRequired();
            entity.Property(item => item.SourceUrl).HasMaxLength(2048).IsRequired();
            entity.Property(item => item.Notes).HasMaxLength(2000).IsRequired();
            entity.HasIndex(item => new { item.RecordType, item.RecordId, item.RecordedAtUtc });
        });

        modelBuilder.Entity<LearnerCurriculumPathwayEntity>(entity =>
        {
            entity.ToTable("learner_curriculum_pathways");
            entity.HasKey(item => item.PathwayId);
            entity.Property(item => item.LearnerId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.CountryCode).HasMaxLength(2).IsRequired();
            entity.Property(item => item.FrameworkId).HasMaxLength(100).IsRequired();
            entity.Property(item => item.StageId).HasMaxLength(120);
            entity.Property(item => item.LocalGradeLabel).HasMaxLength(100).IsRequired();
            entity.Property(item => item.CurriculumVersion).HasMaxLength(80).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(40).IsRequired();
            entity.HasOne<LampUser>()
                .WithMany()
                .HasForeignKey(item => item.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumJurisdictionEntity>()
                .WithMany()
                .HasForeignKey(item => item.CountryCode)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumFrameworkEntity>()
                .WithMany()
                .HasForeignKey(item => item.FrameworkId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumStageEntity>()
                .WithMany()
                .HasForeignKey(item => item.StageId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<InstitutionEntity>()
                .WithMany()
                .HasForeignKey(item => item.InstitutionId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LearnerCurriculumPathwayEntity>()
                .WithMany()
                .HasForeignKey(item => item.PreviousPathwayId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.LearnerId, item.AcademicYear, item.Status });
        });

        modelBuilder.Entity<LearnerSubjectSelectionEntity>(entity =>
        {
            entity.ToTable("learner_subject_selections");
            entity.HasKey(item => item.SelectionId);
            entity.Property(item => item.LearnerId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.CountryCode).HasMaxLength(2).IsRequired();
            entity.Property(item => item.InstitutionName).HasMaxLength(240);
            entity.Property(item => item.FrameworkId).HasMaxLength(100).IsRequired();
            entity.Property(item => item.StageId).HasMaxLength(120);
            entity.Property(item => item.AcademicPathway).HasMaxLength(40).IsRequired();
            entity.Property(item => item.SubjectIdsJson).HasColumnType("jsonb").IsRequired();
            entity.Property(item => item.HomeLanguageSubjectId).HasMaxLength(180);
            entity.Property(item => item.FirstAdditionalLanguageSubjectId).HasMaxLength(180);
            entity.Property(item => item.PreferredCommunicationLanguage).HasMaxLength(80).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(40).IsRequired();
            entity.HasOne<LampUser>()
                .WithMany()
                .HasForeignKey(item => item.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<InstitutionEntity>()
                .WithMany()
                .HasForeignKey(item => item.InstitutionId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumFrameworkEntity>()
                .WithMany()
                .HasForeignKey(item => item.FrameworkId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumStageEntity>()
                .WithMany()
                .HasForeignKey(item => item.StageId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LearnerSubjectSelectionEntity>()
                .WithMany()
                .HasForeignKey(item => item.PreviousSelectionId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.LearnerId, item.AcademicYear, item.Status });
        });

        modelBuilder.Entity<LearnerAcademicProfileEntity>(entity =>
        {
            entity.ToTable("learner_academic_profiles");
            entity.HasKey(item => item.ProfileId);
            entity.Property(item => item.LearnerId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.CountryCode).HasMaxLength(2).IsRequired();
            entity.Property(item => item.InstitutionName).HasMaxLength(240);
            entity.Property(item => item.InstitutionVerificationStatus).HasMaxLength(40).IsRequired();
            entity.Property(item => item.FrameworkId).HasMaxLength(100).IsRequired();
            entity.Property(item => item.StageId).HasMaxLength(120);
            entity.Property(item => item.AcademicPathway).HasMaxLength(40).IsRequired();
            entity.Property(item => item.HomeLanguageSubjectId).HasMaxLength(180).IsRequired();
            entity.Property(item => item.FirstAdditionalLanguageSubjectId).HasMaxLength(180).IsRequired();
            entity.Property(item => item.PreferredCommunicationLanguage).HasMaxLength(80).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(40).IsRequired();
            entity.HasOne<LampUser>()
                .WithMany()
                .HasForeignKey(item => item.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<InstitutionEntity>()
                .WithMany()
                .HasForeignKey(item => item.InstitutionId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumFrameworkEntity>()
                .WithMany()
                .HasForeignKey(item => item.FrameworkId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumStageEntity>()
                .WithMany()
                .HasForeignKey(item => item.StageId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LearnerSubjectSelectionEntity>()
                .WithMany()
                .HasForeignKey(item => item.ActiveSelectionId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.LearnerId, item.AcademicYear }).IsUnique();
        });
    }
}
