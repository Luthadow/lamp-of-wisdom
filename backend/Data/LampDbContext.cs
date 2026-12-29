using LampOfWisdom.Backend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Data;

public class LampDbContext : IdentityDbContext<LampUser>
{
    public LampDbContext(DbContextOptions<LampDbContext> options) : base(options)
    {
    }

    public DbSet<AiBudgetAccountEntity> AiBudgetAccounts => Set<AiBudgetAccountEntity>();
    public DbSet<AiUsageRecordEntity> AiUsageRecords => Set<AiUsageRecordEntity>();
    public DbSet<AiBudgetReservationEntity> AiBudgetReservations => Set<AiBudgetReservationEntity>();
    public DbSet<AiIdempotencyRecordEntity> AiIdempotencyRecords => Set<AiIdempotencyRecordEntity>();
    public DbSet<AiReconciliationExceptionEntity> AiReconciliationExceptions => Set<AiReconciliationExceptionEntity>();
    public DbSet<SavedCartEntity> SavedCarts => Set<SavedCartEntity>();
    public DbSet<TutorQualificationEntity> TutorQualifications => Set<TutorQualificationEntity>();
    public DbSet<TutorApplicationEntity> TutorApplications => Set<TutorApplicationEntity>();
    public DbSet<TutorApplicationReviewEntity> TutorApplicationReviews => Set<TutorApplicationReviewEntity>();
    public DbSet<OutboxEventEntity> OutboxEvents => Set<OutboxEventEntity>();
    public DbSet<EmailOutboxEntity> EmailOutbox => Set<EmailOutboxEntity>();
    public DbSet<EmailDeliveryAttemptEntity> EmailDeliveryAttempts => Set<EmailDeliveryAttemptEntity>();
    public DbSet<PlatformNotificationEntity> PlatformNotifications => Set<PlatformNotificationEntity>();
    public DbSet<InboxReceiptEntity> InboxReceipts => Set<InboxReceiptEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();
    public DbSet<AccountSecurityTokenEntity> AccountSecurityTokens => Set<AccountSecurityTokenEntity>();
    public DbSet<ParentLearnerLinkEntity> ParentLearnerLinks => Set<ParentLearnerLinkEntity>();
    public DbSet<RoleEntity> PlatformRoles => Set<RoleEntity>();
    public DbSet<PermissionEntity> Permissions => Set<PermissionEntity>();
    public DbSet<RolePermissionEntity> RolePermissions => Set<RolePermissionEntity>();
    public DbSet<UserRoleAssignmentEntity> UserRoleAssignments => Set<UserRoleAssignmentEntity>();
    public DbSet<UserPermissionOverrideEntity> UserPermissionOverrides => Set<UserPermissionOverrideEntity>();
    public DbSet<RoleAssignmentApprovalEntity> RoleAssignmentApprovals => Set<RoleAssignmentApprovalEntity>();
    public DbSet<RoleAssignmentHistoryEntity> RoleAssignmentHistory => Set<RoleAssignmentHistoryEntity>();
    public DbSet<OrganisationTypeEntity> OrganisationTypes => Set<OrganisationTypeEntity>();
    public DbSet<OrganisationEntity> Organisations => Set<OrganisationEntity>();
    public DbSet<OrganisationRelationshipEntity> OrganisationRelationships => Set<OrganisationRelationshipEntity>();
    public DbSet<DistrictEntity> Districts => Set<DistrictEntity>();
    public DbSet<InstitutionEntity> Institutions => Set<InstitutionEntity>();
    public DbSet<DistrictMembershipEntity> DistrictMemberships => Set<DistrictMembershipEntity>();
    public DbSet<InstitutionMembershipEntity> InstitutionMemberships => Set<InstitutionMembershipEntity>();
    public DbSet<OrganisationUnitEntity> OrganisationUnits => Set<OrganisationUnitEntity>();
    public DbSet<InstitutionDepartmentEntity> InstitutionDepartments => Set<InstitutionDepartmentEntity>();
    public DbSet<PlatformDepartmentEntity> PlatformDepartments => Set<PlatformDepartmentEntity>();
    public DbSet<DepartmentAssignmentEntity> DepartmentAssignments => Set<DepartmentAssignmentEntity>();
    public DbSet<ResourceAssignmentEntity> ResourceAssignments => Set<ResourceAssignmentEntity>();
    public DbSet<MembershipHistoryEntity> MembershipHistory => Set<MembershipHistoryEntity>();
    public DbSet<SecurityAuditEventEntity> SecurityAuditEvents => Set<SecurityAuditEventEntity>();
    public DbSet<UserSessionEntity> UserSessions => Set<UserSessionEntity>();
    public DbSet<CurriculumSubjectRecordEntity> CurriculumSubjectRecords => Set<CurriculumSubjectRecordEntity>();
    public DbSet<CurriculumPolicyRuleEntity> CurriculumPolicyRules => Set<CurriculumPolicyRuleEntity>();
    public DbSet<CurriculumLearningNodeEntity> CurriculumLearningNodes => Set<CurriculumLearningNodeEntity>();
    public DbSet<CurriculumAssessmentRequirementEntity> CurriculumAssessmentRequirements => Set<CurriculumAssessmentRequirementEntity>();
    public DbSet<InstitutionSubjectOfferingEntity> InstitutionSubjectOfferings => Set<InstitutionSubjectOfferingEntity>();
    public DbSet<LearnerSubjectEnrollmentEntity> LearnerSubjectEnrollments => Set<LearnerSubjectEnrollmentEntity>();
    public DbSet<LearnerAdditionalSubjectInterestEntity> LearnerAdditionalSubjectInterests => Set<LearnerAdditionalSubjectInterestEntity>();
    public DbSet<LearnerSubjectSelectionEntity> LearnerSubjectSelections => Set<LearnerSubjectSelectionEntity>();
    public DbSet<LearnerAcademicProfileEntity> LearnerAcademicProfiles => Set<LearnerAcademicProfileEntity>();
    public DbSet<CurriculumLearningMapEntity> CurriculumLearningMaps => Set<CurriculumLearningMapEntity>();
    public DbSet<CurriculumTopicEntity> CurriculumTopics => Set<CurriculumTopicEntity>();
    public DbSet<CurriculumLearningOutcomeEntity> CurriculumLearningOutcomes => Set<CurriculumLearningOutcomeEntity>();
    public DbSet<AssessmentPaperEntity> AssessmentPapers => Set<AssessmentPaperEntity>();
    public DbSet<AssessmentAttemptEntity> AssessmentAttempts => Set<AssessmentAttemptEntity>();
    public DbSet<LibraryBookEditionEntity> LibraryBookEditions => Set<LibraryBookEditionEntity>();
    public DbSet<LibraryRentalPriceEntity> LibraryRentalPrices => Set<LibraryRentalPriceEntity>();
    public DbSet<LibraryPremiumProductEntity> LibraryPremiumProducts => Set<LibraryPremiumProductEntity>();
    public DbSet<LibraryPremiumSubscriptionEntity> LibraryPremiumSubscriptions => Set<LibraryPremiumSubscriptionEntity>();
    public DbSet<LibraryRentalCartEntity> LibraryRentalCarts => Set<LibraryRentalCartEntity>();
    public DbSet<LibraryRentalCartItemEntity> LibraryRentalCartItems => Set<LibraryRentalCartItemEntity>();
    public DbSet<LibraryRentalCartAddOnEntity> LibraryRentalCartAddOns => Set<LibraryRentalCartAddOnEntity>();
    public DbSet<LibraryRentalOrderEntity> LibraryRentalOrders => Set<LibraryRentalOrderEntity>();
    public DbSet<LibraryCommercialOrderLineEntity> LibraryCommercialOrderLines => Set<LibraryCommercialOrderLineEntity>();
    public DbSet<CommercialEntitlementEntity> CommercialEntitlements => Set<CommercialEntitlementEntity>();
    public DbSet<LibraryRentalOrderItemEntity> LibraryRentalOrderItems => Set<LibraryRentalOrderItemEntity>();
    public DbSet<LibraryRentalInstallmentEntity> LibraryRentalInstallments => Set<LibraryRentalInstallmentEntity>();
    public DbSet<LibraryPaymentAttemptEntity> LibraryPaymentAttempts => Set<LibraryPaymentAttemptEntity>();
    public DbSet<LibraryPaymentEventEntity> LibraryPaymentEvents => Set<LibraryPaymentEventEntity>();
    public DbSet<LibraryBookEntitlementEntity> LibraryBookEntitlements => Set<LibraryBookEntitlementEntity>();
    public DbSet<LearnerResearchNotebookEntity> LearnerResearchNotebooks => Set<LearnerResearchNotebookEntity>();
    public DbSet<AcademicIndependenceEvidenceEntity> AcademicIndependenceEvidence => Set<AcademicIndependenceEvidenceEntity>();
    public DbSet<TutorLearnerInvitationEntity> TutorLearnerInvitations => Set<TutorLearnerInvitationEntity>();
    public DbSet<TutorLearnerAssignmentEntity> TutorLearnerAssignments => Set<TutorLearnerAssignmentEntity>();
    public DbSet<ClassroomSessionEntity> ClassroomSessions => Set<ClassroomSessionEntity>();
    public DbSet<ClassroomLessonPlanEntity> ClassroomLessonPlans => Set<ClassroomLessonPlanEntity>();
    public DbSet<ClassroomLessonQuestionEntity> ClassroomLessonQuestions => Set<ClassroomLessonQuestionEntity>();
    public DbSet<ClassroomRoomProvisioningEntity> ClassroomRoomProvisionings => Set<ClassroomRoomProvisioningEntity>();
    public DbSet<ClassroomParticipantEntity> ClassroomParticipants => Set<ClassroomParticipantEntity>();
    public DbSet<LiveKitWebhookEventEntity> LiveKitWebhookEvents => Set<LiveKitWebhookEventEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        CurriculumRegistryModelConfiguration.Configure(modelBuilder);
        LibraryRentalModelConfiguration.Configure(modelBuilder);

        modelBuilder.Entity<LampUser>(entity =>
        {
            entity.Property(user => user.AccountNumber).HasMaxLength(40).IsRequired();
            entity.Property(user => user.AccountStatus).HasMaxLength(32).IsRequired();
            entity.HasIndex(user => user.AccountNumber).IsUnique();
            entity.HasIndex(user => user.AccountStatus);
        });

        modelBuilder.Entity<AssessmentPaperEntity>(entity =>
        {
            entity.ToTable("assessment_papers");
            entity.HasKey(item => item.PaperId);
            entity.Property(item => item.CreatedByUserId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.SubjectId).HasMaxLength(180).IsRequired();
            entity.Property(item => item.MapContentFingerprint).HasMaxLength(64).IsRequired();
            entity.Property(item => item.OutcomeIdsJson).HasColumnType("jsonb").IsRequired();
            entity.Property(item => item.CurriculumVersion).HasMaxLength(80).IsRequired();
            entity.Property(item => item.Title).HasMaxLength(240).IsRequired();
            entity.Property(item => item.AssessmentType).HasMaxLength(32).IsRequired();
            entity.Property(item => item.QuestionsJson).HasColumnType("jsonb").IsRequired();
            entity.Property(item => item.MemorandumJson).HasColumnType("jsonb").IsRequired();
            entity.Property(item => item.Status).HasMaxLength(32).IsRequired().IsConcurrencyToken();
            entity.Property(item => item.ModerationNotes).HasMaxLength(2000);
            entity.Property(item => item.ApprovedByUserId).HasMaxLength(450);
            entity.HasOne<CurriculumSubjectRecordEntity>()
                .WithMany()
                .HasForeignKey(item => item.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumLearningMapEntity>()
                .WithMany()
                .HasForeignKey(item => item.LearningMapId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.InstitutionId, item.Status, item.CreatedAtUtc });
            entity.HasIndex(item => new { item.SubjectId, item.AcademicYear, item.Status });
        });

        modelBuilder.Entity<AssessmentAttemptEntity>(entity =>
        {
            entity.ToTable("assessment_attempts");
            entity.HasKey(item => item.AttemptId);
            entity.Property(item => item.LearnerId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.AnswersJson).HasColumnType("jsonb").IsRequired();
            entity.Property(item => item.MarkingJson).HasColumnType("jsonb").IsRequired();
            entity.Property(item => item.AiMarkingProposalsJson).HasColumnType("jsonb").IsRequired().IsConcurrencyToken();
            entity.Property(item => item.Status).HasMaxLength(24).IsRequired().IsConcurrencyToken();
            entity.Property(item => item.MarkedByUserId).HasMaxLength(450);
            entity.HasOne<AssessmentPaperEntity>()
                .WithMany()
                .HasForeignKey(item => item.PaperId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(item => new { item.PaperId, item.LearnerId }).IsUnique();
            entity.HasIndex(item => new { item.LearnerId, item.StartedAtUtc });
        });

        modelBuilder.Entity<RefreshTokenEntity>(entity =>
        {
            entity.ToTable("refresh_tokens");
            entity.HasKey(e => e.TokenHash);
            entity.Property(e => e.TokenHash).HasMaxLength(64);
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.RevokedAtUtc).IsConcurrencyToken();
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<UserSessionEntity>().WithMany().HasForeignKey(e => e.SessionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<UserRoleAssignmentEntity>().WithMany().HasForeignKey(e => e.RoleAssignmentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.UserId, e.ExpiresAtUtc });
        });

        modelBuilder.Entity<AccountSecurityTokenEntity>(entity =>
        {
            entity.ToTable("account_security_tokens");
            entity.HasKey(e => e.TokenHash);
            entity.Property(e => e.TokenHash).HasMaxLength(64);
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.Purpose).HasMaxLength(32);
            entity.Property(e => e.UsedAtUtc).IsConcurrencyToken();
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<UserRoleAssignmentEntity>().WithMany().HasForeignKey(e => e.RoleAssignmentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.UserId, e.Purpose, e.ExpiresAtUtc });
        });

        modelBuilder.Entity<EmailOutboxEntity>(entity =>
        {
            entity.ToTable("email_outbox");
            entity.HasKey(item => item.EmailId);
            entity.Property(item => item.EmailId).HasMaxLength(32);
            entity.Property(item => item.IdempotencyKey).HasMaxLength(200).IsRequired();
            entity.Property(item => item.SenderKey).HasMaxLength(32).IsRequired();
            entity.Property(item => item.TemplateKey).HasMaxLength(100).IsRequired();
            entity.Property(item => item.TemplateVersion).HasDefaultValue(1).IsRequired();
            entity.Property(item => item.Category).HasMaxLength(32).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(24).IsRequired();
            entity.Property(item => item.ProtectedPayload).IsRequired();
            entity.Property(item => item.LastErrorType).HasMaxLength(200);
            entity.HasIndex(item => item.IdempotencyKey).IsUnique();
            entity.HasIndex(item => new { item.Status, item.NextAttemptAtUtc, item.CreatedAtUtc });
        });

        modelBuilder.Entity<EmailDeliveryAttemptEntity>(entity =>
        {
            entity.ToTable("email_delivery_attempts");
            entity.HasKey(item => item.AttemptId);
            entity.Property(item => item.EmailId).HasMaxLength(32).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(24).IsRequired();
            entity.Property(item => item.ErrorType).HasMaxLength(200);
            entity.HasOne<EmailOutboxEntity>()
                .WithMany()
                .HasForeignKey(item => item.EmailId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(item => new { item.EmailId, item.AttemptNumber }).IsUnique();
        });

        modelBuilder.Entity<ParentLearnerLinkEntity>(entity =>
        {
            entity.ToTable("parent_learner_links");
            entity.HasKey(e => e.LinkId);
            entity.Property(e => e.ParentId).IsRequired();
            entity.Property(e => e.LearnerId).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(32);
            entity.HasIndex(e => new { e.ParentId, e.Status });
            entity.HasIndex(e => new { e.LearnerId, e.Status });
        });

        modelBuilder.Entity<RoleEntity>(entity =>
        {
            entity.ToTable("identity_roles");
            entity.HasKey(e => e.RoleId);
            entity.Property(e => e.Code).HasMaxLength(80).IsRequired();
            entity.Property(e => e.DisplayName).HasMaxLength(120).IsRequired();
            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasData(IdentityCatalog.Roles);
        });

        modelBuilder.Entity<PermissionEntity>(entity =>
        {
            entity.ToTable("identity_permissions");
            entity.HasKey(e => e.PermissionId);
            entity.Property(e => e.Code).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(300).IsRequired();
            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasData(IdentityCatalog.Permissions);
        });

        modelBuilder.Entity<RolePermissionEntity>(entity =>
        {
            entity.ToTable("identity_role_permissions");
            entity.HasKey(e => new { e.RoleId, e.PermissionId });
            entity.HasOne<RoleEntity>().WithMany().HasForeignKey(e => e.RoleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<PermissionEntity>().WithMany().HasForeignKey(e => e.PermissionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasData(IdentityCatalog.RolePermissions);
        });

        modelBuilder.Entity<UserRoleAssignmentEntity>(entity =>
        {
            entity.ToTable("user_role_assignments", table =>
                table.HasCheckConstraint(
                    "ck_user_role_assignments_status",
                    "\"Status\" IN ('PENDING_APPROVAL', 'ACTIVE', 'SUSPENDED', 'EXPIRED', 'REVOKED')"));
            entity.HasKey(e => e.AssignmentId);
            entity.Property(e => e.UserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.Property(e => e.RevocationReason).HasMaxLength(1000);
            entity.Property(e => e.LegacyRoleCode).HasMaxLength(80);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<RoleEntity>().WithMany().HasForeignKey(e => e.RoleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<OrganisationEntity>().WithMany().HasForeignKey(e => e.OrganisationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<OrganisationUnitEntity>().WithMany().HasForeignKey(e => e.OrganisationUnitId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.UserId, e.Status, e.ExpiresAtUtc }).HasDatabaseName("idx_user_role_assignments_active");
            entity.HasIndex(e => new { e.UserId, e.RoleId, e.OrganisationId, e.OrganisationUnitId })
                .IsUnique()
                .HasFilter("\"Status\" = 'ACTIVE'")
                .HasDatabaseName("ux_user_role_assignments_active_scope");
        });

        modelBuilder.Entity<UserPermissionOverrideEntity>(entity =>
        {
            entity.ToTable("user_permission_overrides");
            entity.HasKey(e => e.OverrideId);
            entity.Property(e => e.UserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.Property(e => e.Reason).HasMaxLength(1000).IsRequired();
            entity.Property(e => e.AssignedByUserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.ApprovedByUserId).HasMaxLength(450);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<PermissionEntity>().WithMany().HasForeignKey(e => e.PermissionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<OrganisationEntity>().WithMany().HasForeignKey(e => e.OrganisationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<OrganisationUnitEntity>().WithMany().HasForeignKey(e => e.OrganisationUnitId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.UserId, e.PermissionId, e.Status }).HasDatabaseName("idx_user_permission_overrides");
        });

        modelBuilder.Entity<RoleAssignmentApprovalEntity>(entity =>
        {
            entity.ToTable("role_assignment_approvals");
            entity.HasKey(e => e.ApprovalId);
            entity.Property(e => e.RequestedByUserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.DecidedByUserId).HasMaxLength(450);
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.Property(e => e.DecisionReason).HasMaxLength(1000);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.RequestedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.DecidedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<UserRoleAssignmentEntity>().WithMany().HasForeignKey(e => e.AssignmentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.AssignmentId, e.RequestedAtUtc });
        });

        modelBuilder.Entity<RoleAssignmentHistoryEntity>(entity =>
        {
            entity.ToTable("role_assignment_history");
            entity.HasKey(e => e.HistoryId);
            entity.Property(e => e.ActorUserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.Action).HasMaxLength(40).IsRequired();
            entity.Property(e => e.Reason).HasMaxLength(1000);
            entity.Property(e => e.CorrelationId).HasMaxLength(128).IsRequired();
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.ActorUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<UserRoleAssignmentEntity>().WithMany().HasForeignKey(e => e.AssignmentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.AssignmentId, e.CreatedAtUtc });
        });

        modelBuilder.Entity<OrganisationTypeEntity>(entity =>
        {
            entity.ToTable("organisation_types");
            entity.HasKey(e => e.OrganisationTypeId);
            entity.Property(e => e.Code).HasMaxLength(80).IsRequired();
            entity.Property(e => e.DisplayName).HasMaxLength(120).IsRequired();
            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasData(OrganisationTypeCodes.All);
        });

        modelBuilder.Entity<OrganisationEntity>(entity =>
        {
            entity.ToTable("organisations");
            entity.HasKey(e => e.OrganisationId);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.Property(e => e.CreatedByUserId).HasMaxLength(450);
            entity.HasOne<OrganisationTypeEntity>().WithMany().HasForeignKey(e => e.OrganisationTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.OrganisationTypeId, e.Status });
        });

        modelBuilder.Entity<OrganisationRelationshipEntity>(entity =>
        {
            entity.ToTable("organisation_relationships", table =>
                table.HasCheckConstraint(
                    "ck_organisation_relationships_distinct_nodes",
                    "\"ParentOrganisationId\" <> \"ChildOrganisationId\""));
            entity.HasKey(e => e.RelationshipId);
            entity.Property(e => e.RelationshipType).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.HasOne<OrganisationEntity>().WithMany().HasForeignKey(e => e.ParentOrganisationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<OrganisationEntity>().WithMany().HasForeignKey(e => e.ChildOrganisationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.ParentOrganisationId, e.ChildOrganisationId, e.RelationshipType }).IsUnique();
            entity.HasIndex(e => new { e.ChildOrganisationId, e.Status });
        });

        modelBuilder.Entity<DistrictEntity>(entity =>
        {
            entity.ToTable("districts");
            entity.HasKey(e => e.DistrictId);
            entity.HasOne<OrganisationEntity>().WithMany().HasForeignKey(e => e.OrganisationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => e.OrganisationId).IsUnique();
        });

        modelBuilder.Entity<InstitutionEntity>(entity =>
        {
            entity.ToTable("institutions");
            entity.HasKey(e => e.InstitutionId);
            entity.Property(e => e.InstitutionType).HasMaxLength(80).IsRequired();
            entity.Property(e => e.RegistrationNumber).HasMaxLength(100);
            entity.HasOne<OrganisationEntity>().WithMany().HasForeignKey(e => e.OrganisationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => e.OrganisationId).IsUnique();
            entity.HasIndex(e => e.RegistrationNumber).IsUnique().HasFilter("\"RegistrationNumber\" IS NOT NULL");
        });

        modelBuilder.Entity<OrganisationUnitEntity>(entity =>
        {
            entity.ToTable("organisation_units");
            entity.HasKey(e => e.OrganisationUnitId);
            entity.Property(e => e.UnitType).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(160).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.HasOne<OrganisationEntity>().WithMany().HasForeignKey(e => e.OrganisationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<OrganisationUnitEntity>().WithMany().HasForeignKey(e => e.ParentUnitId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.OrganisationId, e.ParentUnitId, e.UnitType, e.Name }).IsUnique();
        });

        modelBuilder.Entity<DistrictMembershipEntity>(entity =>
        {
            entity.ToTable("district_memberships");
            entity.HasKey(e => e.MembershipId);
            entity.Property(e => e.UserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.Responsibility).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.Property(e => e.AssignedByUserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.ApprovedByUserId).HasMaxLength(450);
            entity.Property(e => e.RevocationReason).HasMaxLength(1000);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DistrictEntity>().WithMany().HasForeignKey(e => e.DistrictId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<UserRoleAssignmentEntity>().WithMany().HasForeignKey(e => e.RoleAssignmentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.AssignedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.ApprovedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.UserId, e.DistrictId, e.Status }).HasDatabaseName("idx_district_memberships_active");
        });

        modelBuilder.Entity<InstitutionMembershipEntity>(entity =>
        {
            entity.ToTable("institution_memberships");
            entity.HasKey(e => e.MembershipId);
            entity.Property(e => e.UserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.Responsibility).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.Property(e => e.AssignedByUserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.ApprovedByUserId).HasMaxLength(450);
            entity.Property(e => e.RevocationReason).HasMaxLength(1000);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<InstitutionEntity>().WithMany().HasForeignKey(e => e.InstitutionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<UserRoleAssignmentEntity>().WithMany().HasForeignKey(e => e.RoleAssignmentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.AssignedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.ApprovedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.UserId, e.InstitutionId, e.Status }).HasDatabaseName("idx_institution_memberships_active");
        });

        modelBuilder.Entity<InstitutionDepartmentEntity>(entity =>
        {
            entity.ToTable("institution_departments");
            entity.HasKey(e => e.DepartmentId);
            entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.HasOne<InstitutionEntity>().WithMany().HasForeignKey(e => e.InstitutionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.InstitutionId, e.Name }).IsUnique();
        });

        modelBuilder.Entity<PlatformDepartmentEntity>(entity =>
        {
            entity.ToTable("platform_departments");
            entity.HasKey(e => e.DepartmentId);
            entity.Property(e => e.Code).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.HasIndex(e => e.Code).IsUnique();
        });

        modelBuilder.Entity<DepartmentAssignmentEntity>(entity =>
        {
            entity.ToTable("department_assignments", table =>
                table.HasCheckConstraint(
                    "ck_department_assignment_exactly_one_department",
                    "(\"PlatformDepartmentId\" IS NULL) <> (\"InstitutionDepartmentId\" IS NULL)"));
            entity.HasKey(e => e.AssignmentId);
            entity.Property(e => e.UserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.Property(e => e.AssignedByUserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.ApprovedByUserId).HasMaxLength(450);
            entity.Property(e => e.RevocationReason).HasMaxLength(1000);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<UserRoleAssignmentEntity>().WithMany().HasForeignKey(e => e.RoleAssignmentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<PlatformDepartmentEntity>().WithMany().HasForeignKey(e => e.PlatformDepartmentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<InstitutionDepartmentEntity>().WithMany().HasForeignKey(e => e.InstitutionDepartmentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.AssignedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.ApprovedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.UserId, e.Status, e.ExpiresAtUtc });
        });

        modelBuilder.Entity<ResourceAssignmentEntity>(entity =>
        {
            entity.ToTable("resource_assignments");
            entity.HasKey(e => e.ResourceAssignmentId);
            entity.Property(e => e.UserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.ResourceType).HasMaxLength(80).IsRequired();
            entity.Property(e => e.ResourceId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.Property(e => e.AssignedByUserId).HasMaxLength(450).IsRequired();
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<UserRoleAssignmentEntity>().WithMany().HasForeignKey(e => e.RoleAssignmentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.AssignedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.UserId, e.ResourceType, e.ResourceId, e.Status });
        });

        modelBuilder.Entity<MembershipHistoryEntity>(entity =>
        {
            entity.ToTable("membership_history", table =>
                table.HasCheckConstraint(
                    "ck_membership_history_one_target",
                    "((CASE WHEN \"DistrictMembershipId\" IS NULL THEN 0 ELSE 1 END) + " +
                    "(CASE WHEN \"InstitutionMembershipId\" IS NULL THEN 0 ELSE 1 END) + " +
                    "(CASE WHEN \"DepartmentAssignmentId\" IS NULL THEN 0 ELSE 1 END)) = 1"));
            entity.HasKey(e => e.HistoryId);
            entity.Property(e => e.ActorUserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.Action).HasMaxLength(40).IsRequired();
            entity.Property(e => e.Reason).HasMaxLength(1000);
            entity.Property(e => e.CorrelationId).HasMaxLength(128).IsRequired();
            entity.HasOne<DistrictMembershipEntity>().WithMany().HasForeignKey(e => e.DistrictMembershipId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<InstitutionMembershipEntity>().WithMany().HasForeignKey(e => e.InstitutionMembershipId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DepartmentAssignmentEntity>().WithMany().HasForeignKey(e => e.DepartmentAssignmentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.ActorUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.DistrictMembershipId, e.CreatedAtUtc });
            entity.HasIndex(e => new { e.InstitutionMembershipId, e.CreatedAtUtc });
            entity.HasIndex(e => new { e.DepartmentAssignmentId, e.CreatedAtUtc });
        });

        modelBuilder.Entity<SecurityAuditEventEntity>(entity =>
        {
            entity.ToTable("security_audit_events");
            entity.HasKey(e => e.EventId);
            entity.Property(e => e.ActorUserId).HasMaxLength(450);
            entity.Property(e => e.TargetUserId).HasMaxLength(450);
            entity.Property(e => e.Action).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Result).HasMaxLength(40).IsRequired();
            entity.Property(e => e.CorrelationId).HasMaxLength(128).IsRequired();
            entity.Property(e => e.SourceContext).HasMaxLength(300).IsRequired();
            entity.Property(e => e.ResourceType).HasMaxLength(80);
            entity.Property(e => e.ResourceId).HasMaxLength(450);
            entity.Property(e => e.Reason).HasMaxLength(1000);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.ActorUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.TargetUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<OrganisationEntity>().WithMany().HasForeignKey(e => e.OrganisationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.OccurredAtUtc, e.Action });
            entity.HasIndex(e => new { e.ActorUserId, e.OccurredAtUtc });
            entity.HasIndex(e => new { e.TargetUserId, e.OccurredAtUtc });
        });

        modelBuilder.Entity<UserSessionEntity>(entity =>
        {
            entity.ToTable("user_sessions");
            entity.HasKey(e => e.SessionId);
            entity.Property(e => e.UserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.Property(e => e.RevocationReason).HasMaxLength(500);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.UserId, e.Status, e.ExpiresAtUtc });
        });

        // 0. AI Budget Accounts Entity Configuration (NUMERIC 12,6 Precision)
        modelBuilder.Entity<AiBudgetAccountEntity>(entity =>
        {
            entity.ToTable("ai_budget_accounts");
            entity.HasKey(e => e.LearnerId);
            entity.Property(e => e.HardLimitZAR).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.SettledSpendZAR).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.PendingExposureZAR).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.AvailableBalanceZAR).HasColumnType("decimal(12, 6)");
        });

        // 1. AI Usage Records Entity Configuration (NUMERIC 12,6 Precision)
        modelBuilder.Entity<AiUsageRecordEntity>(entity =>
        {
            entity.ToTable("ai_usage_records");
            entity.HasKey(e => e.RequestId);
            entity.Property(e => e.CalculatedCostZAR).HasColumnType("decimal(12, 6)");
            entity.HasIndex(e => new { e.LearnerId, e.TimestampUtc }).HasDatabaseName("idx_usage_learner_ts");
        });

        // 2. AI Budget Reservations Entity Configuration (NUMERIC 12,6 Precision)
        modelBuilder.Entity<AiBudgetReservationEntity>(entity =>
        {
            entity.ToTable("ai_budget_reservations");
            entity.HasKey(e => e.ReservationId);
            entity.Property(e => e.EstimatedCostZAR).HasColumnType("decimal(12, 6)");
            entity.HasIndex(e => new { e.LearnerId, e.Status }).HasDatabaseName("idx_res_learner_status");
        });

        // 3. AI Idempotency Records Entity Configuration (Composite Key: LearnerId + IdempotencyKey)
        modelBuilder.Entity<AiIdempotencyRecordEntity>(entity =>
        {
            entity.ToTable("ai_idempotency_records");
            entity.HasKey(e => new { e.LearnerId, e.IdempotencyKey });
            entity.HasIndex(e => e.IdempotencyKey).HasDatabaseName("idx_idemp_key");
        });

        // 4. AI Reconciliation Exceptions Entity Configuration
        modelBuilder.Entity<AiReconciliationExceptionEntity>(entity =>
        {
            entity.ToTable("ai_reconciliation_exceptions");
            entity.HasKey(e => e.ExceptionId);
            entity.HasIndex(e => e.RequestId).HasDatabaseName("idx_exc_request_id");
        });

        // 5. Persistent Customer Cart Entity Configuration
        modelBuilder.Entity<SavedCartEntity>(entity =>
        {
            entity.ToTable("saved_carts");
            entity.HasKey(e => e.LearnerId);
            entity.Property(e => e.FinalMonthlyPriceZAR).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.VatZAR).HasColumnType("decimal(12, 6)");
        });

        // 6. Tutor Qualification Entity Configuration
        modelBuilder.Entity<TutorQualificationEntity>(entity =>
        {
            entity.ToTable("tutor_qualifications");
            entity.HasKey(e => e.QualificationId);
            entity.Property(e => e.ScorePercentage).HasColumnType("decimal(12, 6)");
        });

        modelBuilder.Entity<TutorApplicationEntity>(entity =>
        {
            entity.ToTable("tutor_applications", table =>
            {
                table.HasCheckConstraint(
                    "ck_tutor_applications_status",
                    "\"Status\" IN ('DRAFT', 'SUBMITTED', 'UNDER_REVIEW', 'VERIFICATION_PENDING', 'MORE_INFORMATION_REQUIRED', 'APPROVED', 'REJECTED')");
                table.HasCheckConstraint("ck_tutor_applications_experience_years", "\"ExperienceYears\" BETWEEN 0 AND 60");
                table.HasCheckConstraint(
                    "ck_tutor_applications_verification_status",
                    "\"IdentityVerificationStatus\" IN ('PENDING', 'VERIFIED', 'FAILED') AND \"QualificationVerificationStatus\" IN ('PENDING', 'VERIFIED', 'FAILED') AND \"SafeguardingVerificationStatus\" IN ('PENDING', 'VERIFIED', 'FAILED')");
                table.HasCheckConstraint("ck_tutor_applications_revision", "\"Revision\" >= 1");
            });
            entity.HasKey(e => e.ApplicationId);
            entity.Property(e => e.UserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.Revision).IsConcurrencyToken();
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.Property(e => e.PhoneNumber).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Country).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Region).HasMaxLength(120).IsRequired();
            entity.Property(e => e.PreferredLanguage).HasMaxLength(80).IsRequired();
            entity.Property(e => e.QualificationsText).HasMaxLength(4000).IsRequired();
            entity.Property(e => e.SubjectsJson).IsRequired();
            entity.Property(e => e.GradeLevelsJson).IsRequired();
            entity.Property(e => e.CurriculaJson).IsRequired();
            entity.Property(e => e.TeachingLanguagesJson).IsRequired();
            entity.Property(e => e.TeachingStyle).HasMaxLength(500).IsRequired();
            entity.Property(e => e.ProfessionalIntroduction).HasMaxLength(4000).IsRequired();
            entity.Property(e => e.IntroductionVideoUrl).HasMaxLength(2048);
            entity.Property(e => e.IdentityVerificationStatus).HasMaxLength(32).IsRequired();
            entity.Property(e => e.QualificationVerificationStatus).HasMaxLength(32).IsRequired();
            entity.Property(e => e.SafeguardingVerificationStatus).HasMaxLength(32).IsRequired();
            entity.HasIndex(e => e.UserId).IsUnique().HasDatabaseName("ux_tutor_applications_user");
            entity.HasIndex(e => new { e.Status, e.SubmittedAtUtc }).HasDatabaseName("idx_tutor_applications_review_queue");
            entity.HasOne<LampUser>()
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TutorApplicationReviewEntity>(entity =>
        {
            entity.ToTable("tutor_application_reviews");
            entity.HasKey(e => e.ReviewId);
            entity.Property(e => e.ReviewedByUserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.PreviousStatus).HasMaxLength(32).IsRequired();
            entity.Property(e => e.Decision).HasMaxLength(32).IsRequired();
            entity.Property(e => e.IdentityVerificationStatus).HasMaxLength(32).IsRequired();
            entity.Property(e => e.QualificationVerificationStatus).HasMaxLength(32).IsRequired();
            entity.Property(e => e.SafeguardingVerificationStatus).HasMaxLength(32).IsRequired();
            entity.Property(e => e.Notes).HasMaxLength(2000).IsRequired();
            entity.Property(e => e.CorrelationId).HasMaxLength(128).IsRequired();
            entity.HasIndex(e => new { e.ApplicationId, e.CreatedAtUtc }).HasDatabaseName("idx_tutor_application_reviews_history");
            entity.HasOne<TutorApplicationEntity>()
                .WithMany()
                .HasForeignKey(e => e.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>()
                .WithMany()
                .HasForeignKey(e => e.ReviewedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 7. Outbox Events Entity Configuration
        modelBuilder.Entity<OutboxEventEntity>(entity =>
        {
            entity.ToTable("platform_outbox_events", table =>
            {
                table.HasCheckConstraint("ck_outbox_schema_version", "\"SchemaVersion\" > 0");
                table.HasCheckConstraint("ck_outbox_retry_count", "\"RetryCount\" >= 0");
                table.HasCheckConstraint(
                    "ck_outbox_status",
                    "\"Status\" IN ('PENDING', 'PROCESSING', 'RETRYING', 'PROCESSED', 'DEAD_LETTERED')");
                table.HasCheckConstraint(
                    "ck_outbox_processed_status",
                    "(\"Status\" = 'PROCESSED') = \"Processed\"");
                table.HasCheckConstraint(
                    "ck_outbox_lease_state",
                    "(\"Status\" = 'PROCESSING' AND \"LeaseOwner\" IS NOT NULL AND \"LeaseExpiresAtUtc\" IS NOT NULL) OR " +
                    "(\"Status\" <> 'PROCESSING' AND \"LeaseOwner\" IS NULL AND \"LeaseExpiresAtUtc\" IS NULL)");
                table.HasCheckConstraint(
                    "ck_outbox_aggregate_sequence",
                    "\"AggregateSequence\" IS NULL OR \"AggregateSequence\" > 0");
            });
            entity.HasKey(e => e.EventId);
            entity.HasIndex(e => new { e.Processed, e.CreatedAtUtc }).HasDatabaseName("idx_outbox_unprocessed");
            entity.Property(e => e.Status).HasMaxLength(24).HasDefaultValue(OutboxEventStatuses.Pending).IsRequired();
            entity.Property(e => e.EventType).HasMaxLength(200).IsRequired();
            entity.Property(e => e.CorrelationId).HasMaxLength(128).IsRequired();
            entity.Property(e => e.CausationId).HasMaxLength(128);
            entity.Property(e => e.AggregateId).HasMaxLength(200);
            entity.Property(e => e.SchemaVersion).HasDefaultValue(1);
            entity.Property(e => e.LeaseOwner).HasMaxLength(200);
            entity.Property(e => e.LastError).HasMaxLength(2000);
            entity.Property(e => e.NextAttemptAtUtc).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(e => new { e.Status, e.EventType, e.NextAttemptAtUtc, e.CreatedAtUtc })
                .HasDatabaseName("idx_outbox_dispatch");
            entity.HasIndex(e => new { e.AggregateId, e.AggregateSequence })
                .IsUnique()
                .HasFilter("\"AggregateId\" IS NOT NULL AND \"AggregateSequence\" IS NOT NULL")
                .HasDatabaseName("ux_outbox_aggregate_sequence");
        });

        // 8. Platform Notifications Entity Configuration
        modelBuilder.Entity<PlatformNotificationEntity>(entity =>
        {
            entity.ToTable("platform_notifications", table =>
            {
                table.HasCheckConstraint(
                    "ck_notification_delivery_status",
                    "\"DeliveryStatus\" IN ('PENDING', 'PROCESSING', 'RETRYING', 'DELIVERED', 'FAILED', 'DEAD_LETTERED')");
                table.HasCheckConstraint("ck_notification_delivery_attempts", "\"DeliveryAttemptCount\" >= 0");
            });
            entity.HasKey(e => e.NotificationId);
            entity.HasIndex(e => new { e.RecipientId, e.IsRead }).HasDatabaseName("idx_notif_recipient");
            entity.Property(e => e.DeliveryStatus).HasMaxLength(24).HasDefaultValue("PENDING").IsRequired();
            entity.Property(e => e.LastDeliveryError).HasMaxLength(2000);
            entity.HasIndex(e => new { e.DeliveryStatus, e.NextDeliveryAttemptAtUtc })
                .HasDatabaseName("idx_notification_delivery");
        });

        // 9. Inbox Receipts Entity Configuration (Idempotency Protection)
        modelBuilder.Entity<InboxReceiptEntity>(entity =>
        {
            entity.ToTable("platform_inbox_receipts");
            entity.HasKey(e => new { e.EventId, e.ConsumerName });
            entity.HasIndex(e => e.EventId).HasDatabaseName("idx_inbox_event_id");
        });

        modelBuilder.Entity<CurriculumSubjectRecordEntity>(entity =>
        {
            entity.ToTable("curriculum_subject_records");
            entity.HasKey(e => e.SubjectId);
            entity.Property(e => e.SubjectId).HasMaxLength(180).IsRequired();
            entity.Property(e => e.CanonicalSubjectId).HasMaxLength(180).IsRequired();
            entity.Property(e => e.Country).HasMaxLength(100).IsRequired();
            entity.Property(e => e.EducationSystem).HasMaxLength(160).IsRequired();
            entity.Property(e => e.Curriculum).HasMaxLength(100).IsRequired();
            entity.Property(e => e.CurriculumVersion).HasMaxLength(80).IsRequired();
            entity.Property(e => e.PolicyVersion).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Phase).HasMaxLength(40).IsRequired();
            entity.Property(e => e.SubjectName).HasMaxLength(180).IsRequired();
            entity.Property(e => e.Category).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Classification).HasMaxLength(80).IsRequired();
            entity.Property(e => e.SelectionGroup).HasMaxLength(100).IsRequired();
            entity.Property(e => e.LanguageLevel).HasMaxLength(80);
            entity.Property(e => e.ParentSubjectId).HasMaxLength(180);
            entity.Property(e => e.OfficialSubjectCode).HasMaxLength(80);
            entity.Property(e => e.SourceAuthority).HasMaxLength(180).IsRequired();
            entity.Property(e => e.SourceDocument).HasMaxLength(240).IsRequired();
            entity.Property(e => e.SourceUrl).HasMaxLength(2048).IsRequired();
            entity.Property(e => e.VerificationStatus).HasMaxLength(40).IsRequired();
            entity.Property(e => e.VerificationNotes).HasMaxLength(1000).IsRequired();
            entity.HasOne<CurriculumSubjectRecordEntity>()
                .WithMany()
                .HasForeignKey(e => e.ParentSubjectId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.Country, e.Curriculum, e.Grade });
            entity.HasIndex(e => new { e.CanonicalSubjectId, e.Grade });
            entity.HasData(CapsCurriculumSeed.Subjects);
        });

        modelBuilder.Entity<CurriculumPolicyRuleEntity>(entity =>
        {
            entity.ToTable("curriculum_policy_rules");
            entity.HasKey(e => e.RuleId);
            entity.Property(e => e.RuleId).HasMaxLength(180).IsRequired();
            entity.Property(e => e.Country).HasMaxLength(100).IsRequired();
            entity.Property(e => e.EducationSystem).HasMaxLength(160).IsRequired();
            entity.Property(e => e.Curriculum).HasMaxLength(100).IsRequired();
            entity.Property(e => e.CurriculumVersion).HasMaxLength(80).IsRequired();
            entity.Property(e => e.PolicyVersion).HasMaxLength(80).IsRequired();
            entity.Property(e => e.RuleType).HasMaxLength(80).IsRequired();
            entity.Property(e => e.RuleDefinitionJson).HasColumnType("jsonb").IsRequired();
            entity.Property(e => e.SourceAuthority).HasMaxLength(180).IsRequired();
            entity.Property(e => e.SourceDocument).HasMaxLength(240).IsRequired();
            entity.Property(e => e.SourceUrl).HasMaxLength(2048).IsRequired();
            entity.Property(e => e.VerificationStatus).HasMaxLength(40).IsRequired();
            entity.Property(e => e.VerificationNotes).HasMaxLength(1000).IsRequired();
            entity.HasIndex(e => new { e.Country, e.Curriculum, e.MinimumGrade, e.MaximumGrade, e.IsActive });
            entity.HasData(CapsCurriculumSeed.PolicyRules);
        });

        modelBuilder.Entity<CurriculumLearningNodeEntity>(entity =>
        {
            entity.ToTable("curriculum_learning_nodes");
            entity.HasKey(e => e.NodeId);
            entity.Property(e => e.NodeId).HasMaxLength(180).IsRequired();
            entity.Property(e => e.SubjectId).HasMaxLength(180).IsRequired();
            entity.Property(e => e.ParentNodeId).HasMaxLength(180);
            entity.Property(e => e.NodeType).HasMaxLength(40).IsRequired();
            entity.Property(e => e.OfficialCode).HasMaxLength(80);
            entity.Property(e => e.Title).HasMaxLength(240).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(4000).IsRequired();
            entity.Property(e => e.SourceAuthority).HasMaxLength(180).IsRequired();
            entity.Property(e => e.SourceDocument).HasMaxLength(240).IsRequired();
            entity.Property(e => e.SourceUrl).HasMaxLength(2048).IsRequired();
            entity.Property(e => e.CurriculumVersion).HasMaxLength(80).IsRequired();
            entity.Property(e => e.PolicyVersion).HasMaxLength(80).IsRequired();
            entity.Property(e => e.VerificationStatus).HasMaxLength(40).IsRequired();
            entity.Property(e => e.VerificationNotes).HasMaxLength(1000).IsRequired();
            entity.HasOne<CurriculumSubjectRecordEntity>().WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumLearningNodeEntity>().WithMany().HasForeignKey(e => e.ParentNodeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.SubjectId, e.ParentNodeId, e.NodeType });
        });

        modelBuilder.Entity<CurriculumAssessmentRequirementEntity>(entity =>
        {
            entity.ToTable("curriculum_assessment_requirements");
            entity.HasKey(e => e.RequirementId);
            entity.Property(e => e.SubjectId).HasMaxLength(180).IsRequired();
            entity.Property(e => e.NodeId).HasMaxLength(180);
            entity.Property(e => e.AssessmentType).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(4000).IsRequired();
            entity.Property(e => e.WeightPercentage).HasPrecision(5, 2);
            entity.Property(e => e.SourceAuthority).HasMaxLength(180).IsRequired();
            entity.Property(e => e.SourceDocument).HasMaxLength(240).IsRequired();
            entity.Property(e => e.SourceUrl).HasMaxLength(2048).IsRequired();
            entity.Property(e => e.CurriculumVersion).HasMaxLength(80).IsRequired();
            entity.Property(e => e.PolicyVersion).HasMaxLength(80).IsRequired();
            entity.Property(e => e.VerificationStatus).HasMaxLength(40).IsRequired();
            entity.Property(e => e.VerificationNotes).HasMaxLength(1000).IsRequired();
            entity.HasOne<CurriculumSubjectRecordEntity>().WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumLearningNodeEntity>().WithMany().HasForeignKey(e => e.NodeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.SubjectId, e.NodeId, e.AssessmentType });
        });

        modelBuilder.Entity<InstitutionSubjectOfferingEntity>(entity =>
        {
            entity.ToTable("institution_subject_offerings");
            entity.HasKey(e => e.OfferingId);
            entity.Property(e => e.SubjectId).HasMaxLength(180).IsRequired();
            entity.Property(e => e.SourceAuthority).HasMaxLength(180).IsRequired();
            entity.Property(e => e.SourceDocument).HasMaxLength(240).IsRequired();
            entity.Property(e => e.SourceUrl).HasMaxLength(2048).IsRequired();
            entity.Property(e => e.VerificationStatus).HasMaxLength(40).IsRequired();
            entity.Property(e => e.VerificationNotes).HasMaxLength(1000).IsRequired();
            entity.HasOne<InstitutionEntity>().WithMany().HasForeignKey(e => e.InstitutionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumSubjectRecordEntity>().WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.InstitutionId, e.AcademicYear, e.SubjectId }).IsUnique();
        });

        modelBuilder.Entity<LearnerSubjectEnrollmentEntity>(entity =>
        {
            entity.ToTable("learner_subject_enrollments");
            entity.HasKey(e => e.EnrollmentId);
            entity.Property(e => e.LearnerId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.SubjectId).HasMaxLength(180).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.LearnerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumSubjectRecordEntity>().WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<InstitutionEntity>().WithMany().HasForeignKey(e => e.InstitutionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.LearnerId, e.AcademicYear, e.Status });
        });

        modelBuilder.Entity<LearnerAdditionalSubjectInterestEntity>(entity =>
        {
            entity.ToTable("learner_additional_subject_interests");
            entity.HasKey(e => e.InterestId);
            entity.Property(e => e.LearnerId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.SubjectId).HasMaxLength(180).IsRequired();
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.LearnerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumSubjectRecordEntity>().WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.LearnerId, e.SubjectId }).IsUnique();
        });

        modelBuilder.Entity<TutorLearnerInvitationEntity>(entity =>
        {
            entity.ToTable("tutor_learner_invitations", table =>
            {
                table.HasCheckConstraint(
                    "ck_tutor_learner_invitation_status",
                    "\"Status\" IN ('PENDING', 'ACCEPTED', 'DECLINED', 'EXPIRED', 'REVOKED')");
                table.HasCheckConstraint("ck_tutor_learner_invitation_grade", "\"Grade\" BETWEEN 4 AND 12");
                table.HasCheckConstraint("ck_tutor_learner_invitation_revision", "\"Revision\" >= 1");
                table.HasCheckConstraint(
                    "ck_tutor_learner_invitation_expiry",
                    "\"ExpiresAtUtc\" > \"CreatedAtUtc\"");
            });
            entity.HasKey(e => e.InvitationId);
            entity.Property(e => e.TutorId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.LearnerId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.SubjectId).HasMaxLength(180).IsRequired();
            entity.Property(e => e.Curriculum).HasMaxLength(100).IsRequired();
            entity.Property(e => e.CurriculumVersion).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(24).IsRequired();
            entity.Property(e => e.Revision).IsConcurrencyToken();
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.TutorId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.LearnerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumSubjectRecordEntity>().WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.TutorId, e.LearnerId, e.SubjectId, e.AcademicYear })
                .IsUnique()
                .HasFilter("\"Status\" = 'PENDING'")
                .HasDatabaseName("ux_tutor_learner_pending_invitation");
            entity.HasIndex(e => new { e.LearnerId, e.Status, e.ExpiresAtUtc })
                .HasDatabaseName("idx_tutor_learner_pending_invitations");
        });

        modelBuilder.Entity<TutorLearnerAssignmentEntity>(entity =>
        {
            entity.ToTable("tutor_learner_assignments", table =>
            {
                table.HasCheckConstraint(
                    "ck_tutor_learner_assignment_status",
                    "\"Status\" IN ('ACTIVE', 'SUSPENDED', 'COMPLETED', 'REVOKED')");
                table.HasCheckConstraint("ck_tutor_learner_assignment_grade", "\"Grade\" BETWEEN 4 AND 12");
                table.HasCheckConstraint("ck_tutor_learner_assignment_revision", "\"Revision\" >= 1");
                table.HasCheckConstraint(
                    "ck_tutor_learner_assignment_expiry",
                    "\"ExpiresAtUtc\" IS NULL OR \"ExpiresAtUtc\" > \"EffectiveAtUtc\"");
            });
            entity.HasKey(e => e.AssignmentId);
            entity.Property(e => e.TutorId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.LearnerId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.SubjectId).HasMaxLength(180).IsRequired();
            entity.Property(e => e.Curriculum).HasMaxLength(100).IsRequired();
            entity.Property(e => e.CurriculumVersion).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(24).IsRequired();
            entity.Property(e => e.Revision).IsConcurrencyToken();
            entity.HasOne<TutorLearnerInvitationEntity>().WithOne()
                .HasForeignKey<TutorLearnerAssignmentEntity>(e => e.InvitationId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.TutorId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.LearnerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumSubjectRecordEntity>().WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.TutorId, e.LearnerId, e.SubjectId, e.AcademicYear })
                .IsUnique()
                .HasFilter("\"Status\" = 'ACTIVE'")
                .HasDatabaseName("ux_tutor_learner_active_assignment");
            entity.HasIndex(e => new { e.LearnerId, e.Status, e.AcademicYear })
                .HasDatabaseName("idx_tutor_learner_assignments_learner");
        });

        modelBuilder.Entity<ClassroomSessionEntity>(entity =>
        {
            entity.ToTable("classroom_sessions", table =>
            {
                table.HasCheckConstraint(
                    "ck_classroom_session_status",
                    "\"Status\" IN ('SCHEDULED', 'LIVE', 'ENDED', 'CANCELLED')");
                table.HasCheckConstraint("ck_classroom_session_grade", "\"Grade\" BETWEEN 4 AND 12");
                table.HasCheckConstraint("ck_classroom_session_academic_year", "\"AcademicYear\" BETWEEN 2000 AND 2100");
                table.HasCheckConstraint("ck_classroom_session_duration", "\"DurationMinutes\" BETWEEN 15 AND 180");
                table.HasCheckConstraint("ck_classroom_session_capacity", "\"MaxLearners\" BETWEEN 1 AND 400");
                table.HasCheckConstraint(
                    "ck_classroom_session_admitted_count",
                    "\"AdmittedLearnerCount\" BETWEEN 0 AND \"MaxLearners\"");
                table.HasCheckConstraint("ck_classroom_session_revision", "\"Revision\" >= 1");
            });
            entity.HasKey(e => e.SessionId);
            entity.Property(e => e.TutorId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.SubjectId).HasMaxLength(180).IsRequired();
            entity.Property(e => e.Curriculum).HasMaxLength(100).IsRequired();
            entity.Property(e => e.CurriculumVersion).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Title).HasMaxLength(180).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(24).IsRequired();
            entity.Property(e => e.RoomName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Revision).IsConcurrencyToken();
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.TutorId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CurriculumSubjectRecordEntity>().WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.Status, e.StartsAtUtc }).HasDatabaseName("idx_classroom_sessions_status_start");
            entity.HasIndex(e => e.RoomName).IsUnique().HasDatabaseName("ux_classroom_sessions_room");
        });

        modelBuilder.Entity<ClassroomLessonPlanEntity>(entity =>
        {
            entity.ToTable("classroom_lesson_plans", table =>
            {
                table.HasCheckConstraint(
                    "ck_classroom_lesson_plan_status",
                    "\"Status\" IN ('DRAFT', 'PUBLISHED')");
                table.HasCheckConstraint(
                    "ck_classroom_lesson_plan_revision",
                    "\"Revision\" >= 1");
            });
            entity.HasKey(item => item.SessionId);
            entity.Property(item => item.Topic).HasMaxLength(180).IsRequired();
            entity.Property(item => item.Subtopic).HasMaxLength(180).IsRequired();
            entity.Property(item => item.TeachingLanguage).HasMaxLength(80).IsRequired();
            entity.Property(item => item.LearningObjectivesJson).HasColumnType("jsonb").IsRequired();
            entity.Property(item => item.PreparationInstructions).HasMaxLength(4000).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(24).IsRequired();
            entity.Property(item => item.Revision).IsConcurrencyToken();
            entity.HasOne<ClassroomSessionEntity>().WithOne()
                .HasForeignKey<ClassroomLessonPlanEntity>(item => item.SessionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ClassroomLessonQuestionEntity>(entity =>
        {
            entity.ToTable("classroom_lesson_questions");
            entity.HasKey(item => item.QuestionId);
            entity.Property(item => item.LearnerId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.QuestionText).HasMaxLength(2000).IsRequired();
            entity.HasOne<ClassroomSessionEntity>().WithMany()
                .HasForeignKey(item => item.SessionId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany()
                .HasForeignKey(item => item.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.SessionId, item.LearnerId, item.CreatedAtUtc })
                .HasDatabaseName("idx_classroom_lesson_questions_learner");
        });

        modelBuilder.Entity<ClassroomRoomProvisioningEntity>(entity =>
        {
            entity.ToTable("classroom_room_provisionings", table =>
            {
                table.HasCheckConstraint(
                    "ck_classroom_room_provisioning_status",
                    "\"Status\" IN ('PENDING', 'READY', 'CLEANUP_PENDING', 'CLOSED')");
                table.HasCheckConstraint(
                    "ck_classroom_room_provisioning_capacity",
                    "\"MaxParticipants\" BETWEEN 2 AND 401");
                table.HasCheckConstraint(
                    "ck_classroom_room_provisioning_attempts",
                    "\"AttemptCount\" >= 0");
            });
            entity.HasKey(e => e.SessionId);
            entity.Property(e => e.RoomName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(24).IsRequired();
            entity.Property(e => e.RoomSid).HasMaxLength(128);
            entity.Property(e => e.LastError).HasMaxLength(500);
            entity.HasOne<ClassroomSessionEntity>().WithOne()
                .HasForeignKey<ClassroomRoomProvisioningEntity>(e => e.SessionId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => e.RoomName).IsUnique().HasDatabaseName("ux_classroom_room_provisionings_room");
            entity.HasIndex(e => new { e.Status, e.NextAttemptAtUtc })
                .HasDatabaseName("idx_classroom_room_provisionings_retry");
        });

        modelBuilder.Entity<ClassroomParticipantEntity>(entity =>
        {
            entity.ToTable("classroom_participants", table =>
            {
                table.HasCheckConstraint("ck_classroom_participant_role", "\"Role\" IN ('TUTOR', 'LEARNER')");
                table.HasCheckConstraint("ck_classroom_participant_token_count", "\"TokenIssuanceCount\" >= 1");
            });
            entity.HasKey(e => e.ParticipantId);
            entity.Property(e => e.UserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.Role).HasMaxLength(16).IsRequired();
            entity.Property(e => e.RevocationReason).HasMaxLength(500);
            entity.HasOne<ClassroomSessionEntity>().WithMany()
                .HasForeignKey(e => e.SessionId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.SessionId, e.UserId }).IsUnique().HasDatabaseName("ux_classroom_participant");
            entity.HasIndex(e => new { e.SessionId, e.RevokedAtUtc }).HasDatabaseName("idx_classroom_participant_revocation");
        });

        modelBuilder.Entity<LiveKitWebhookEventEntity>(entity =>
        {
            entity.ToTable("livekit_webhook_events", table =>
            {
                table.HasCheckConstraint(
                    "ck_livekit_webhook_payload_hash",
                    "length(\"PayloadSha256\") = 64");
                table.HasCheckConstraint(
                    "ck_livekit_webhook_event_type",
                    "\"EventType\" IN ('room_started', 'room_finished', 'participant_joined', 'participant_left', 'participant_connection_aborted')");
            });
            entity.HasKey(e => e.EventId);
            entity.Property(e => e.EventId).HasMaxLength(80).IsRequired();
            entity.Property(e => e.EventType).HasMaxLength(80).IsRequired();
            entity.Property(e => e.RoomName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.RoomSid).HasMaxLength(128);
            entity.Property(e => e.ParticipantIdentity).HasMaxLength(450);
            entity.Property(e => e.ParticipantSid).HasMaxLength(128);
            entity.Property(e => e.ParticipantRole).HasMaxLength(16);
            entity.Property(e => e.PayloadSha256).HasMaxLength(64).IsRequired();
            entity.Property(e => e.IgnoredReason).HasMaxLength(256);
            entity.HasOne<ClassroomSessionEntity>().WithMany()
                .HasForeignKey(e => e.SessionId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.SessionId, e.EventCreatedAtUtc })
                .HasDatabaseName("idx_livekit_webhook_session_time");
            entity.HasIndex(e => new { e.SessionId, e.ParticipantIdentity, e.EventCreatedAtUtc })
                .HasDatabaseName("idx_livekit_webhook_attendance");
        });
    }
}

public class AiBudgetAccountEntity
{
    public string LearnerId { get; set; } = string.Empty;
    public string Tier { get; set; } = "plus";
    public decimal HardLimitZAR { get; set; } = 25.00m; // NUMERIC(12,6) PostgreSQL Precision
    public decimal SettledSpendZAR { get; set; } // NUMERIC(12,6) PostgreSQL Precision
    public decimal PendingExposureZAR { get; set; } // NUMERIC(12,6) PostgreSQL Precision
    public decimal AvailableBalanceZAR { get; set; } = 25.00m; // NUMERIC(12,6) PostgreSQL Precision
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class AiUsageRecordEntity
{
    public string RequestId { get; set; } = string.Empty;
    public string? IdempotencyKey { get; set; }
    public string ServiceName { get; set; } = "AI_TUTOR";
    public string LearnerId { get; set; } = string.Empty;
    public string Provider { get; set; } = "OpenAI";
    public string ModelId { get; set; } = "gpt-4o-mini";
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public decimal CalculatedCostZAR { get; set; } // NUMERIC(12,6) PostgreSQL Precision
    public string Currency { get; set; } = "ZAR";
    public string PricingSource { get; set; } = "OpenAI Official Pricing";
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public bool Success { get; set; }
    public bool IsRetry { get; set; }
    public string ExecutionState { get; set; } = "SUCCEEDED";
}

public class AiBudgetReservationEntity
{
    public string ReservationId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string ModelId { get; set; } = string.Empty;
    public decimal EstimatedCostZAR { get; set; } // NUMERIC(12,6) PostgreSQL Precision
    public string Tier { get; set; } = "plus";
    public string Status { get; set; } = "PENDING";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class AiIdempotencyRecordEntity
{
    public string LearnerId { get; set; } = string.Empty;
    public string IdempotencyKey { get; set; } = string.Empty;
    public string RequestPayloadHash { get; set; } = string.Empty;
    public string ResponseBodyJson { get; set; } = string.Empty;
    public string Status { get; set; } = "COMPLETED";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; set; } = DateTime.UtcNow.AddDays(1);
}

public class AiReconciliationExceptionEntity
{
    public string ExceptionId { get; set; } = string.Empty;
    public string RequestId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string ModelId { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public string Status { get; set; } = "RECONCILIATION_REQUIRED";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class SavedCartEntity
{
    public string LearnerId { get; set; } = string.Empty;
    public string PlanId { get; set; } = "plus";
    public string CartJson { get; set; } = string.Empty;
    public decimal FinalMonthlyPriceZAR { get; set; }
    public decimal VatZAR { get; set; }
    public bool IsAnnualBilling { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class TutorQualificationEntity
{
    public string QualificationId { get; set; } = string.Empty;
    public string TutorId { get; set; } = string.Empty;
    public string Country { get; set; } = "South Africa";
    public string Curriculum { get; set; } = "CAPS";
    public string Grade { get; set; } = "Grade 12";
    public string Subject { get; set; } = "Mathematics";
    public string TeachingLanguage { get; set; } = "English";
    public decimal ScorePercentage { get; set; }
    public string QualificationStatus { get; set; } = "QUALIFIED";
    public bool IsEligibleToTeach { get; set; }
    public DateTime QualifiedAtUtc { get; set; } = DateTime.UtcNow;
}

public class OutboxEventEntity
{
    public string EventId { get; set; } = Guid.NewGuid().ToString();
    public string EventType { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
    public string? CausationId { get; set; }
    public string? AggregateId { get; set; }
    public long? AggregateSequence { get; set; }
    public int SchemaVersion { get; set; } = 1;
    public string PayloadJson { get; set; } = string.Empty;
    public string Status { get; set; } = OutboxEventStatuses.Pending;
    public bool Processed { get; set; } = false;
    public int RetryCount { get; set; } = 0;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime NextAttemptAtUtc { get; set; } = DateTime.UtcNow;
    public string? LeaseOwner { get; set; }
    public DateTime? LeaseExpiresAtUtc { get; set; }
    public string? LastError { get; set; }
    public DateTime? ProcessedAtUtc { get; set; }
}

public static class OutboxEventStatuses
{
    public const string Pending = "PENDING";
    public const string Processing = "PROCESSING";
    public const string Retrying = "RETRYING";
    public const string Processed = "PROCESSED";
    public const string DeadLettered = "DEAD_LETTERED";
}

public class PlatformNotificationEntity
{
    public string NotificationId { get; set; } = Guid.NewGuid().ToString();
    public string RecipientId { get; set; } = string.Empty;
    public string Category { get; set; } = "ACADEMIC";
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? RelatedEntityId { get; set; }
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string DeliveryStatus { get; set; } = "PENDING";
    public int DeliveryAttemptCount { get; set; }
    public DateTime? LastDeliveryAttemptAtUtc { get; set; }
    public DateTime? NextDeliveryAttemptAtUtc { get; set; }
    public DateTime? DeliveredAtUtc { get; set; }
    public string? LastDeliveryError { get; set; }
}

public class InboxReceiptEntity
{
    public string EventId { get; set; } = string.Empty;
    public string ConsumerName { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string Status { get; set; } = "PROCESSED";
    public DateTime ReceivedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAtUtc { get; set; }
}

public class AccountSecurityTokenEntity
{
    public string TokenHash { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public Guid? RoleAssignmentId { get; set; }
    public bool RememberDevice { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; set; } = DateTime.UtcNow.AddHours(24);
    public DateTime? UsedAtUtc { get; set; }
}

public class ParentLearnerLinkEntity
{
    public string LinkId { get; set; } = Guid.NewGuid().ToString("N");
    public string ParentId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string OtpCodeHash { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDING_VERIFICATION";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? VerifiedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
}
