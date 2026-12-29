using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LampOfWisdom.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSharedClassroomLessonPreparation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "classroom_lesson_plans",
                columns: table => new
                {
                    SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Topic = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Subtopic = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    TeachingLanguage = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    LearningObjectivesJson = table.Column<string>(type: "jsonb", nullable: false),
                    PreparationInstructions = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    PublishedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Revision = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_classroom_lesson_plans", x => x.SessionId);
                    table.CheckConstraint("ck_classroom_lesson_plan_revision", "\"Revision\" >= 1");
                    table.CheckConstraint("ck_classroom_lesson_plan_status", "\"Status\" IN ('DRAFT', 'PUBLISHED')");
                    table.ForeignKey(
                        name: "FK_classroom_lesson_plans_classroom_sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "classroom_sessions",
                        principalColumn: "SessionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "classroom_lesson_questions",
                columns: table => new
                {
                    QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    LearnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    QuestionText = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_classroom_lesson_questions", x => x.QuestionId);
                    table.ForeignKey(
                        name: "FK_classroom_lesson_questions_AspNetUsers_LearnerId",
                        column: x => x.LearnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_classroom_lesson_questions_classroom_sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "classroom_sessions",
                        principalColumn: "SessionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "idx_classroom_lesson_questions_learner",
                table: "classroom_lesson_questions",
                columns: new[] { "SessionId", "LearnerId", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_classroom_lesson_questions_LearnerId",
                table: "classroom_lesson_questions",
                column: "LearnerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "classroom_lesson_plans");

            migrationBuilder.DropTable(
                name: "classroom_lesson_questions");

        }
    }
}
