using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LampOfWisdom.Backend.Data.Migrations
{
    public partial class AddAssessmentWorkflow : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "assessment_papers",
                columns: table => new
                {
                    PaperId = table.Column<Guid>(type: "uuid", nullable: false),
                    InstitutionId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    LearningMapId = table.Column<Guid>(type: "uuid", nullable: false),
                    MapContentFingerprint = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    OutcomeIdsJson = table.Column<string>(type: "jsonb", nullable: false),
                    CurriculumVersion = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    AcademicYear = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false),
                    QuestionsJson = table.Column<string>(type: "jsonb", nullable: false),
                    MemorandumJson = table.Column<string>(type: "jsonb", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    TotalMarks = table.Column<int>(type: "integer", nullable: false),
                    DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                    ModerationNotes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ApprovedByUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    ApprovedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PublishedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_assessment_papers", item => item.PaperId);
                    table.ForeignKey(
                        name: "FK_assessment_papers_curriculum_learning_maps_LearningMapId",
                        column: item => item.LearningMapId,
                        principalTable: "curriculum_learning_maps",
                        principalColumn: "LearningMapId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_assessment_papers_curriculum_subject_records_SubjectId",
                        column: item => item.SubjectId,
                        principalTable: "curriculum_subject_records",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "assessment_attempts",
                columns: table => new
                {
                    AttemptId = table.Column<Guid>(type: "uuid", nullable: false),
                    PaperId = table.Column<Guid>(type: "uuid", nullable: false),
                    LearnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    AnswersJson = table.Column<string>(type: "jsonb", nullable: false),
                    MarkingJson = table.Column<string>(type: "jsonb", nullable: false),
                    Score = table.Column<int>(type: "integer", nullable: true),
                    Status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    StartedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SubmittedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_assessment_attempts", item => item.AttemptId);
                    table.ForeignKey(
                        name: "FK_assessment_attempts_assessment_papers_PaperId",
                        column: item => item.PaperId,
                        principalTable: "assessment_papers",
                        principalColumn: "PaperId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_assessment_attempts_LearnerId_StartedAtUtc",
                table: "assessment_attempts",
                columns: new[] { "LearnerId", "StartedAtUtc" });
            migrationBuilder.CreateIndex(
                name: "IX_assessment_attempts_PaperId_LearnerId",
                table: "assessment_attempts",
                columns: new[] { "PaperId", "LearnerId" },
                unique: true);
            migrationBuilder.CreateIndex(
                name: "IX_assessment_papers_InstitutionId_Status_CreatedAtUtc",
                table: "assessment_papers",
                columns: new[] { "InstitutionId", "Status", "CreatedAtUtc" });
            migrationBuilder.CreateIndex(
                name: "IX_assessment_papers_LearningMapId",
                table: "assessment_papers",
                column: "LearningMapId");
            migrationBuilder.CreateIndex(
                name: "IX_assessment_papers_SubjectId_AcademicYear_Status",
                table: "assessment_papers",
                columns: new[] { "SubjectId", "AcademicYear", "Status" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "assessment_attempts");
            migrationBuilder.DropTable(name: "assessment_papers");
        }
    }
}
