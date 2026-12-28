using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LampOfWisdom.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLearningMapsResearchAndIndependence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "curriculum_learning_maps",
                columns: table => new
                {
                    LearningMapId = table.Column<Guid>(type: "uuid", nullable: false),
                    SubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Country = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    EducationSystem = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Curriculum = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    CurriculumVersion = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    PolicyVersion = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Grade = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    SourceAuthority = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false),
                    SourceDocument = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    SourceUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: true),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_curriculum_learning_maps", x => x.LearningMapId);
                    table.ForeignKey(
                        name: "FK_curriculum_learning_maps_curriculum_subject_records_Subject~",
                        column: x => x.SubjectId,
                        principalTable: "curriculum_subject_records",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "curriculum_topics",
                columns: table => new
                {
                    TopicId = table.Column<Guid>(type: "uuid", nullable: false),
                    LearningMapId = table.Column<Guid>(type: "uuid", nullable: false),
                    ParentTopicId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_curriculum_topics", x => x.TopicId);
                    table.ForeignKey(
                        name: "FK_curriculum_topics_curriculum_learning_maps_LearningMapId",
                        column: x => x.LearningMapId,
                        principalTable: "curriculum_learning_maps",
                        principalColumn: "LearningMapId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "academic_independence_evidence",
                columns: table => new
                {
                    EvidenceId = table.Column<Guid>(type: "uuid", nullable: false),
                    LearnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    TopicId = table.Column<Guid>(type: "uuid", nullable: true),
                    AcademicYear = table.Column<int>(type: "integer", nullable: false),
                    ServiceName = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    ActivityType = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    AssistanceLevel = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    IndependentlyExplained = table.Column<bool>(type: "boolean", nullable: false),
                    IndependentlySolved = table.Column<bool>(type: "boolean", nullable: false),
                    EvidenceStatus = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    EvidenceJson = table.Column<string>(type: "jsonb", nullable: false),
                    RecordedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_academic_independence_evidence", x => x.EvidenceId);
                    table.ForeignKey(
                        name: "FK_academic_independence_evidence_AspNetUsers_LearnerId",
                        column: x => x.LearnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_academic_independence_evidence_curriculum_subject_records_S~",
                        column: x => x.SubjectId,
                        principalTable: "curriculum_subject_records",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_academic_independence_evidence_curriculum_topics_TopicId",
                        column: x => x.TopicId,
                        principalTable: "curriculum_topics",
                        principalColumn: "TopicId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "curriculum_learning_outcomes",
                columns: table => new
                {
                    OutcomeId = table.Column<Guid>(type: "uuid", nullable: false),
                    TopicId = table.Column<Guid>(type: "uuid", nullable: false),
                    OutcomeCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CognitiveLevel = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_curriculum_learning_outcomes", x => x.OutcomeId);
                    table.ForeignKey(
                        name: "FK_curriculum_learning_outcomes_curriculum_topics_TopicId",
                        column: x => x.TopicId,
                        principalTable: "curriculum_topics",
                        principalColumn: "TopicId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "learner_research_notebooks",
                columns: table => new
                {
                    NotebookEntryId = table.Column<Guid>(type: "uuid", nullable: false),
                    LearnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    TopicId = table.Column<Guid>(type: "uuid", nullable: true),
                    AcademicYear = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    UnderstandingNotes = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: false),
                    InterestsNotes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    ChallengesNotes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    QuestionsNotes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    SourcesJson = table.Column<string>(type: "jsonb", nullable: false),
                    AiAssistanceJson = table.Column<string>(type: "jsonb", nullable: false),
                    Status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learner_research_notebooks", x => x.NotebookEntryId);
                    table.ForeignKey(
                        name: "FK_learner_research_notebooks_AspNetUsers_LearnerId",
                        column: x => x.LearnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learner_research_notebooks_curriculum_subject_records_Subje~",
                        column: x => x.SubjectId,
                        principalTable: "curriculum_subject_records",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learner_research_notebooks_curriculum_topics_TopicId",
                        column: x => x.TopicId,
                        principalTable: "curriculum_topics",
                        principalColumn: "TopicId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.fet.nsc-subject-combinations",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 18, DateTimeKind.Utc).AddTicks(5088));

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.intermediate.selection-structure",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 18, DateTimeKind.Utc).AddTicks(3203));

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.senior.selection-structure",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 18, DateTimeKind.Utc).AddTicks(5082));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.accounting",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7163));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_management_practices",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7136));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7086));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7149));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.business_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7177));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7375));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7417));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.computer_applications_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7459));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.consumer_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7635));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.dance_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7295));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7308));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.dramatic_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7321));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.economics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7281));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7389));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7431));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.engineering_graphics_and_design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7361));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.geography",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7597));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.history",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7610));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.hospitality_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7649));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.information_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7541));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2887));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2872));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2902));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.arabic.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3681));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2969));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2916));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2983));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.french.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3645));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.german.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3695));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.gujarati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3709));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.hebrew.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3720));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.hindi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3734));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3011));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2997));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3024));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3048));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3034));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3062));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3089));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3076));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3213));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.italian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3748));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3537));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3524));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3551));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.latin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3761));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.mandarin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3660));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.modern_greek.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3840));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.portuguese.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3854));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3565));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3241));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3227));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3255));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.serbian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3868));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3283));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3269));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3294));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3320));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3306));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3333));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3456));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3442));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3470));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.spanish.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3881));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tamil.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3895));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.telugu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3908));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3498));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3484));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3511));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.urdu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(3920));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2809));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.life_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7556));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mathematical_literacy",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2841));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2823));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7403));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7444));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.music",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7333));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.physical_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7571));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.religion_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7622));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.technical_mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2852));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.technical_science",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7584));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.tourism",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7662));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.visual_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 11, DateTimeKind.Utc).AddTicks(7346));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.accounting",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4168));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_management_practices",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4144));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4124));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4156));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.business_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4210));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4326));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4359));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.computer_applications_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4522));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.consumer_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4716));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.dance_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4248));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4262));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.dramatic_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4274));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.economics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4235));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4337));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4496));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.engineering_graphics_and_design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4313));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.geography",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4677));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.history",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4691));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.hospitality_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4728));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.information_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4623));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(2802));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(2785));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(2816));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.arabic.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3774));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3060));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3044));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3074));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.french.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3742));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.german.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3786));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.gujarati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3798));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.hebrew.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3811));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.hindi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3826));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3101));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3089));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3114));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3140));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3128));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3151));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3279));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3162));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3290));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.italian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3838));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3631));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3620));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3715));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.latin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3920));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.mandarin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3754));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.modern_greek.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3933));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.portuguese.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3945));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3729));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3314));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3302));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3325));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.serbian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3956));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3347));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3336));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3359));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3450));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3370));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3465));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3489));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3479));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3499));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.spanish.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3968));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tamil.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3980));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.telugu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3992));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3581));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3541));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(3608));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.urdu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4003));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(2669));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.life_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4637));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mathematical_literacy",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(2710));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(2693));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4348));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4510));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.music",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4287));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.physical_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4650));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.religion_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4703));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.technical_mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(2724));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.technical_science",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4663));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.tourism",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4740));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.visual_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(4300));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.accounting",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6341));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_management_practices",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6315));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6299));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6328));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.business_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6354));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6457));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6541));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.computer_applications_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6582));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.consumer_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6687));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.dance_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6378));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6390));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.dramatic_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6416));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.economics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6366));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6469));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6556));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.engineering_graphics_and_design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6447));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.geography",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6649));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.history",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6661));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.hospitality_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6699));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.information_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6597));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5182));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5168));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5304));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.arabic.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5949));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5330));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5318));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5343));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.french.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5915));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.german.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5962));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.gujarati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5976));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.hebrew.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5989));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.hindi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6003));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5366));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5354));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5378));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5402));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5390));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5415));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5515));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5502));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5528));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.italian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6083));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5810));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5796));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5889));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.latin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6096));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.mandarin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5929));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.modern_greek.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6108));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.portuguese.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6120));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5902));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5552));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5541));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5564));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.serbian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6132));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5589));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5577));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5601));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5693));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5614));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5707));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5730));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5719));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5743));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.spanish.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6144));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tamil.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6156));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.telugu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6169));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5769));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5756));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5783));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.urdu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6183));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5091));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.life_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6611));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mathematical_literacy",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5121));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5107));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6481));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6568));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.music",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6426));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.physical_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6623));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.religion_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6674));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.technical_mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(5135));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.technical_science",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6636));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.tourism",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6712));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.visual_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 16, DateTimeKind.Utc).AddTicks(6436));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(7745));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(7633));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(7787));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(7773));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(7818));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(7800));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(7846));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(7832));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(8003));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(7859));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(8229));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(8215));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(8243));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(8030));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(8017));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(8059));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(8042));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(8084));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(8072));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(8107));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(8094));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(8201));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 8, DateTimeKind.Utc).AddTicks(8121));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 7, DateTimeKind.Utc).AddTicks(1540));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 6, DateTimeKind.Utc).AddTicks(4388));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.natural_sciences_and_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 6, DateTimeKind.Utc).AddTicks(7175));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 6, DateTimeKind.Utc).AddTicks(7201));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(8743));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(8726));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(8773));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(8759));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(8801));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(8787));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(8825));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(8813));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(9000));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(8836));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(9266));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(9251));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(9281));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(9030));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(9016));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(9057));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(9044));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(9083));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(9070));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(9108));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(9095));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(9136));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(9122));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(8568));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(8397));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.natural_sciences_and_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(8417));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 9, DateTimeKind.Utc).AddTicks(8431));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(228));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(130));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(255));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(242));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(281));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(269));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(307));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(294));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(331));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(319));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(612));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(533));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(626));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(420));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(341));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(445));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(433));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(471));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(458));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(497));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(484));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(522));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(510));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(109));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(67));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.natural_sciences_and_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(82));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(96));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.arts_and_culture",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(852));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.economic_and_management_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(745));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(884));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(873));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(909));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(895));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(935));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(922));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(961));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(948));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(986));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(975));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1248));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1234));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1262));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1081));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1068));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1107));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1095));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1132));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1118));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1158));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1145));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1182));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1171));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(770));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(680));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.natural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(692));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(717));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(731));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.arts_and_culture",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1530));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.economic_and_management_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1504));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1564));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1551));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1588));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1577));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1704));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1600));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1731));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1718));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1755));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1744));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1976));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1963));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1991));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1782));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1769));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1809));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1796));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1836));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1823));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1925));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1912));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1951));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1939));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1517));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1334));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.natural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1348));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1361));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(1490));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.arts_and_culture",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2217));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.economic_and_management_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2190));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2247));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2236));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2274));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2261));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2367));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2355));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2394));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2380));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2420));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2407));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2644));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2631));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2658));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2447));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2434));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2472));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2458));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2565));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2551));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2592));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2578));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2620));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2606));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2204));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2138));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.natural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2150));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2164));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 9, 13, 52, 10, DateTimeKind.Utc).AddTicks(2177));

            migrationBuilder.CreateIndex(
                name: "IX_academic_independence_evidence_LearnerId_SubjectId_Academic~",
                table: "academic_independence_evidence",
                columns: new[] { "LearnerId", "SubjectId", "AcademicYear", "RecordedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_academic_independence_evidence_SubjectId",
                table: "academic_independence_evidence",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_academic_independence_evidence_TopicId",
                table: "academic_independence_evidence",
                column: "TopicId");

            migrationBuilder.CreateIndex(
                name: "IX_curriculum_learning_maps_SubjectId_Grade_CurriculumVersion",
                table: "curriculum_learning_maps",
                columns: new[] { "SubjectId", "Grade", "CurriculumVersion" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_curriculum_learning_outcomes_TopicId_SortOrder",
                table: "curriculum_learning_outcomes",
                columns: new[] { "TopicId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_curriculum_topics_LearningMapId_SortOrder",
                table: "curriculum_topics",
                columns: new[] { "LearningMapId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_learner_research_notebooks_LearnerId_SubjectId_AcademicYear~",
                table: "learner_research_notebooks",
                columns: new[] { "LearnerId", "SubjectId", "AcademicYear", "UpdatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_learner_research_notebooks_SubjectId",
                table: "learner_research_notebooks",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_learner_research_notebooks_TopicId",
                table: "learner_research_notebooks",
                column: "TopicId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "academic_independence_evidence");

            migrationBuilder.DropTable(
                name: "curriculum_learning_outcomes");

            migrationBuilder.DropTable(
                name: "learner_research_notebooks");

            migrationBuilder.DropTable(
                name: "curriculum_topics");

            migrationBuilder.DropTable(
                name: "curriculum_learning_maps");

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.fet.nsc-subject-combinations",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 872, DateTimeKind.Utc).AddTicks(6286));

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.intermediate.selection-structure",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 872, DateTimeKind.Utc).AddTicks(4437));

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.senior.selection-structure",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 872, DateTimeKind.Utc).AddTicks(6280));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.accounting",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7218));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_management_practices",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7191));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7150));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7206));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.business_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7231));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7415));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7457));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.computer_applications_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7498));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.consumer_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7639));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.dance_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7274));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7347));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.dramatic_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7362));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.economics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7260));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7430));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7471));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.engineering_graphics_and_design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7402));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.geography",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7599));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.history",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7613));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.hospitality_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7652));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.information_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7512));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3428));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3414));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3443));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.arabic.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4229));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3470));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3456));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3483));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.french.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4139));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.german.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4243));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.gujarati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4253));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.hebrew.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4266));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.hindi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4279));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3609));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3595));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3622));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3648));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3635));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3661));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3687));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3674));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3700));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.italian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4292));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4102));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4089));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4113));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.latin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4305));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.mandarin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4152));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.modern_greek.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4319));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.portuguese.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4333));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4126));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3848));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3712));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3861));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.serbian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4401));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3888));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3874));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3899));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3923));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3910));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3936));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3962));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3949));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4035));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.spanish.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4415));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tamil.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4428));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.telugu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4441));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4063));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4049));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4076));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.urdu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(4455));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3348));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.life_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7525));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mathematical_literacy",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3380));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3364));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7443));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7484));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.music",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7375));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.physical_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7538));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.religion_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7626));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.technical_mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3393));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.technical_science",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7550));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.tourism",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7665));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.visual_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 865, DateTimeKind.Utc).AddTicks(7387));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.accounting",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8287));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_management_practices",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8246));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8201));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8275));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.business_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8360));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8473));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8513));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.computer_applications_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8554));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.consumer_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9125));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.dance_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8390));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8405));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.dramatic_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8420));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.economics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8376));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8486));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8528));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.engineering_graphics_and_design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8460));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.geography",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9009));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.history",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9047));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.hospitality_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9167));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.information_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8790));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6596));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6578));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6610));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.arabic.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7696));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6640));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6626));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6728));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.french.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7659));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.german.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7709));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.gujarati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7722));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.hebrew.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7735));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.hindi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7751));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6756));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6743));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6770));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6797));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6783));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6811));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6836));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6824));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6946));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.italian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7763));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7558));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7542));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7572));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.latin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7775));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.mandarin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7674));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.modern_greek.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7858));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.portuguese.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7902));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7585));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7010));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6969));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7052));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.serbian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7943));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7134));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7093));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7174));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7258));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7215));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7300));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7477));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7432));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7495));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.spanish.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7985));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tamil.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8027));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.telugu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8069));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7518));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7506));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(7530));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.urdu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8111));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6463));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.life_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8805));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mathematical_literacy",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6505));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6486));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8499));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8541));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.music",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8433));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.physical_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8927));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.religion_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9086));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.technical_mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(6520));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.technical_science",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8969));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.tourism",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9208));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.visual_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(8447));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.accounting",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1226));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_management_practices",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1022));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(980));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1184));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.business_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1266));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1525));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1565));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.computer_applications_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1702));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.consumer_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1815));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.dance_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1346));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1385));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.dramatic_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1426));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.economics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1306));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1537));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1581));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.engineering_graphics_and_design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1513));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.geography",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1771));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.history",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1784));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.hospitality_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1856));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.information_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1717));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9634));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9620));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9647));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.arabic.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(733));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9795));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9682));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9837));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.french.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(699));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.german.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(746));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.gujarati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(760));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.hebrew.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(773));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.hindi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(786));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9920));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9878));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9962));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(44));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(3));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(89));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(153));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(132));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(235));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.italian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(799));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(598));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(586));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(611));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.latin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(812));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.mandarin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(713));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.modern_greek.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(863));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.portuguese.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(876));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(625));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(266));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(251));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(278));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.serbian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(889));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(301));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(289));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(313));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(420));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(405));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(431));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(521));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(507));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(534));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.spanish.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(902));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tamil.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(913));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.telugu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(926));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(562));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(547));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(574));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.urdu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(939));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9545));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.life_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1730));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mathematical_literacy",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9577));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9561));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1551));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1686));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.music",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1468));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.physical_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1744));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.religion_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1796));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.technical_mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 868, DateTimeKind.Utc).AddTicks(9591));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.technical_science",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1758));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.tourism",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1895));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.visual_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 869, DateTimeKind.Utc).AddTicks(1500));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8438));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8250));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8478));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8464));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8516));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8492));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8543));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8529));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8566));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8554));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8819));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8771));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8834));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8651));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8580));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8681));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8665));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8705));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8693));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8731));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8718));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8761));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 862, DateTimeKind.Utc).AddTicks(8748));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 861, DateTimeKind.Utc).AddTicks(4251));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 860, DateTimeKind.Utc).AddTicks(3089));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.natural_sciences_and_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 861, DateTimeKind.Utc).AddTicks(116));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 861, DateTimeKind.Utc).AddTicks(142));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9300));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9099));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9332));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9318));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9355));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9343));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9382));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9369));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9408));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9395));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9696));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9683));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9768));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9565));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9421));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9594));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9581));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9620));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9607));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9646));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9633));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9671));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(9660));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(8930));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(8842));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.natural_sciences_and_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(8863));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 863, DateTimeKind.Utc).AddTicks(8875));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(769));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(749));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(867));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(782));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(895));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(881));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(921));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(908));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(944));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(931));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1157));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1144));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1171));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(970));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(957));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1052));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(982));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1080));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1066));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1106));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1093));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1133));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1119));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(724));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(682));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.natural_sciences_and_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(698));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(711));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.arts_and_culture",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1393));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.economic_and_management_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1355));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1487));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1414));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1514));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1501));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1540));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1527));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1566));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1553));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1588));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1578));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1773));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1760));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1931));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1614));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1601));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1677));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1663));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1702));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1689));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1724));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1714));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1747));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1736));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1381));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1288));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.natural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1302));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1326));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(1340));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.arts_and_culture",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2174));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.economic_and_management_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2148));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2209));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2195));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2233));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2222));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2259));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2246));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2342));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2271));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2369));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2356));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2580));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2567));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2591));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2393));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2380));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2416));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2404));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2443));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2430));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2469));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2456));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2554));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2540));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2161));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2007));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.natural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2020));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2034));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2133));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.arts_and_culture",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2821));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.economic_and_management_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2795));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2853));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2839));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2878));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2866));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2903));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2892));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2985));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2971));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3009));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2998));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3219));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3206));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3232));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3035));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3022));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3060));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3047));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3084));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3073));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3169));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3095));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3194));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(3183));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2808));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2671));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.natural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2742));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2766));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 47, 13, 864, DateTimeKind.Utc).AddTicks(2781));
        }
    }
}
