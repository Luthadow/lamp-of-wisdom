using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LampOfWisdom.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTutorApplications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tutor_applications",
                columns: table => new
                {
                    ApplicationId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Revision = table.Column<int>(type: "integer", nullable: false),
                    PhoneNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Country = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Region = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    PreferredLanguage = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    QualificationsText = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    SubjectsJson = table.Column<string>(type: "text", nullable: false),
                    GradeLevelsJson = table.Column<string>(type: "text", nullable: false),
                    CurriculaJson = table.Column<string>(type: "text", nullable: false),
                    TeachingLanguagesJson = table.Column<string>(type: "text", nullable: false),
                    ExperienceYears = table.Column<int>(type: "integer", nullable: false),
                    TeachingStyle = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ProfessionalIntroduction = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    IntroductionVideoUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                    SafeguardingDeclarationAccepted = table.Column<bool>(type: "boolean", nullable: false),
                    IdentityVerificationStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    QualificationVerificationStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SafeguardingVerificationStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SubmittedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReviewedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tutor_applications", x => x.ApplicationId);
                    table.CheckConstraint("ck_tutor_applications_experience_years", "\"ExperienceYears\" BETWEEN 0 AND 60");
                    table.CheckConstraint("ck_tutor_applications_revision", "\"Revision\" >= 1");
                    table.CheckConstraint("ck_tutor_applications_status", "\"Status\" IN ('DRAFT', 'SUBMITTED', 'UNDER_REVIEW', 'VERIFICATION_PENDING', 'MORE_INFORMATION_REQUIRED', 'APPROVED', 'REJECTED')");
                    table.CheckConstraint("ck_tutor_applications_verification_status", "\"IdentityVerificationStatus\" IN ('PENDING', 'VERIFIED', 'FAILED') AND \"QualificationVerificationStatus\" IN ('PENDING', 'VERIFIED', 'FAILED') AND \"SafeguardingVerificationStatus\" IN ('PENDING', 'VERIFIED', 'FAILED')");
                    table.ForeignKey(
                        name: "FK_tutor_applications_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tutor_application_reviews",
                columns: table => new
                {
                    ReviewId = table.Column<Guid>(type: "uuid", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewedByUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    PreviousStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Decision = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    IdentityVerificationStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    QualificationVerificationStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SafeguardingVerificationStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CorrelationId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tutor_application_reviews", x => x.ReviewId);
                    table.ForeignKey(
                        name: "FK_tutor_application_reviews_AspNetUsers_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tutor_application_reviews_tutor_applications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "tutor_applications",
                        principalColumn: "ApplicationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "idx_tutor_application_reviews_history",
                table: "tutor_application_reviews",
                columns: new[] { "ApplicationId", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_tutor_application_reviews_ReviewedByUserId",
                table: "tutor_application_reviews",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "idx_tutor_applications_review_queue",
                table: "tutor_applications",
                columns: new[] { "Status", "SubmittedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "ux_tutor_applications_user",
                table: "tutor_applications",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tutor_application_reviews");

            migrationBuilder.DropTable(
                name: "tutor_applications");
        }
    }
}
