using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LampOfWisdom.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLearnerAcademicProfileSelections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "learner_subject_selections",
                columns: table => new
                {
                    SelectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    LearnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CountryCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    InstitutionId = table.Column<Guid>(type: "uuid", nullable: true),
                    InstitutionName = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: true),
                    FrameworkId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    StageId = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    AcademicPathway = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    AcademicYear = table.Column<int>(type: "integer", nullable: false),
                    SubjectIdsJson = table.Column<string>(type: "jsonb", nullable: false),
                    HomeLanguageSubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: true),
                    FirstAdditionalLanguageSubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: true),
                    PreferredCommunicationLanguage = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                    PreviousSelectionId = table.Column<Guid>(type: "uuid", nullable: true),
                    ConfirmedByUserId = table.Column<string>(type: "text", nullable: true),
                    ConfirmedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SubmittedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learner_subject_selections", x => x.SelectionId);
                    table.ForeignKey(
                        name: "FK_learner_subject_selections_AspNetUsers_LearnerId",
                        column: x => x.LearnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learner_subject_selections_curriculum_frameworks_FrameworkId",
                        column: x => x.FrameworkId,
                        principalTable: "curriculum_frameworks",
                        principalColumn: "FrameworkId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learner_subject_selections_curriculum_stages_StageId",
                        column: x => x.StageId,
                        principalTable: "curriculum_stages",
                        principalColumn: "StageId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learner_subject_selections_institutions_InstitutionId",
                        column: x => x.InstitutionId,
                        principalTable: "institutions",
                        principalColumn: "InstitutionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learner_subject_selections_learner_subject_selections_Previ~",
                        column: x => x.PreviousSelectionId,
                        principalTable: "learner_subject_selections",
                        principalColumn: "SelectionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "learner_academic_profiles",
                columns: table => new
                {
                    ProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    LearnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CountryCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    InstitutionId = table.Column<Guid>(type: "uuid", nullable: true),
                    InstitutionName = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: true),
                    InstitutionVerificationStatus = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    FrameworkId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    StageId = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    AcademicPathway = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    AcademicYear = table.Column<int>(type: "integer", nullable: false),
                    HomeLanguageSubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    FirstAdditionalLanguageSubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    PreferredCommunicationLanguage = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ActiveSelectionId = table.Column<Guid>(type: "uuid", nullable: true),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learner_academic_profiles", x => x.ProfileId);
                    table.ForeignKey(
                        name: "FK_learner_academic_profiles_AspNetUsers_LearnerId",
                        column: x => x.LearnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learner_academic_profiles_curriculum_frameworks_FrameworkId",
                        column: x => x.FrameworkId,
                        principalTable: "curriculum_frameworks",
                        principalColumn: "FrameworkId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learner_academic_profiles_curriculum_stages_StageId",
                        column: x => x.StageId,
                        principalTable: "curriculum_stages",
                        principalColumn: "StageId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learner_academic_profiles_institutions_InstitutionId",
                        column: x => x.InstitutionId,
                        principalTable: "institutions",
                        principalColumn: "InstitutionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learner_academic_profiles_learner_subject_selections_Active~",
                        column: x => x.ActiveSelectionId,
                        principalTable: "learner_subject_selections",
                        principalColumn: "SelectionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.fet.nsc-subject-combinations",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 459, DateTimeKind.Utc).AddTicks(7999));

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.intermediate.selection-structure",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 459, DateTimeKind.Utc).AddTicks(4880));

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.senior.selection-structure",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 459, DateTimeKind.Utc).AddTicks(7992));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.accounting",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3128));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_management_practices",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3091));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3031));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3109));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.business_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3146));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3321));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3373));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.computer_applications_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3441));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.consumer_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3578));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.dance_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3215));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3233));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.dramatic_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3248));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.economics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3197));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3339));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3391));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.engineering_graphics_and_design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3304));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.geography",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3527));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.history",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3544));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.hospitality_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3595));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.information_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3458));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2483));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2466));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2512));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.arabic.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3304));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2559));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2534));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2576));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.french.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3243));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.german.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3320));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.gujarati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3335));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.hebrew.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3347));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.hindi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3400));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2609));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2593));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2624));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2661));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2638));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2714));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2785));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2769));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2801));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.italian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3469));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3185));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3169));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3214));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.latin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3525));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.mandarin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3279));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.modern_greek.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3582));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.portuguese.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3629));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3228));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2831));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2816));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2844));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.serbian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3680));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2924));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2895));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2960));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3026));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2975));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3064));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3095));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3079));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3109));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.spanish.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3734));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tamil.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3789));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.telugu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3843));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3139));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3125));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3154));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.urdu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(3898));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2383));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.life_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3474));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mathematical_literacy",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2424));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2405));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3356));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3422));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.music",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3268));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.physical_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3491));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.religion_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3561));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.technical_mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2438));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.technical_science",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3508));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.tourism",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3613));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.visual_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 452, DateTimeKind.Utc).AddTicks(3285));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.accounting",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4497));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_management_practices",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4375));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4234));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4426));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.business_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4550));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4953));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(5039));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.computer_applications_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(5160));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.consumer_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(5670));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.dance_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4651));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4798));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.dramatic_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4855));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.economics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4601));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4979));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(5073));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.engineering_graphics_and_design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4922));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.geography",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(5496));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.history",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(5526));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.hospitality_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(5694));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.information_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(5371));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(1980));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(1837));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2013));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.arabic.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3694));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2078));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2048));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2111));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.french.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3452));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.german.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3729));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.gujarati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3743));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.hebrew.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3786));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.hindi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3810));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2165));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2146));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2192));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2256));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2227));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2346));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2378));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2363));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2410));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.italian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3866));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3334));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3290));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3385));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.latin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3884));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.mandarin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3477));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.modern_greek.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3899));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.portuguese.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3913));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3418));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2465));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2439));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2711));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.serbian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4048));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2790));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2757));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2816));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2871));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2838));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2903));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2950));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2918));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(2983));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.spanish.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4068));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tamil.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4096));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.telugu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4111));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3240));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3207));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(3254));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.urdu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4125));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(1626));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.life_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(5408));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mathematical_literacy",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(1707));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(1669));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(5010));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(5121));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.music",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4892));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.physical_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(5442));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.religion_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(5645));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.technical_mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(1738));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.technical_science",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(5470));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.tourism",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(5719));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.visual_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(4906));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.accounting",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8728));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_management_practices",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8700));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8685));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8715));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.business_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8742));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9041));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9090));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.computer_applications_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9142));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.consumer_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9446));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.dance_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8947));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8965));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.dramatic_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8980));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.economics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8755));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9054));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9107));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.engineering_graphics_and_design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9028));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.geography",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9398));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.history",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9414));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.hospitality_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9464));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.information_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9156));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6467));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6438));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6490));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.arabic.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8243));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6556));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6521));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6570));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.french.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8051));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.german.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8256));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.gujarati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8268));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.hebrew.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8282));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.hindi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8314));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6861));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6824));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6890));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6948));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6930));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6984));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7045));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7025));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7078));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.italian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8329));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7918));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7886));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7944));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.latin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8359));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.mandarin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8102));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.modern_greek.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8431));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.portuguese.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8456));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7996));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7268));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7110));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7303));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.serbian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8571));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7350));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7337));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7381));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7410));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7395));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7427));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7535));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7480));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7752));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.spanish.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8589));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tamil.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8603));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.telugu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8615));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7829));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7809));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(7853));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.urdu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8627));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6193));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.life_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9169));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mathematical_literacy",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6312));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6251));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9074));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9125));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.music",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(8995));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.physical_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9355));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.religion_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9430));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.technical_mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(6371));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.technical_science",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9382));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.tourism",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9482));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.visual_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 456, DateTimeKind.Utc).AddTicks(9010));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 445, DateTimeKind.Utc).AddTicks(9587));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 445, DateTimeKind.Utc).AddTicks(9437));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 445, DateTimeKind.Utc).AddTicks(9721));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 445, DateTimeKind.Utc).AddTicks(9670));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 445, DateTimeKind.Utc).AddTicks(9826));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 445, DateTimeKind.Utc).AddTicks(9770));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 446, DateTimeKind.Utc).AddTicks(46));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 445, DateTimeKind.Utc).AddTicks(9990));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 446, DateTimeKind.Utc).AddTicks(148));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 446, DateTimeKind.Utc).AddTicks(98));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 447, DateTimeKind.Utc).AddTicks(5378));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 447, DateTimeKind.Utc).AddTicks(5358));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 447, DateTimeKind.Utc).AddTicks(5397));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 446, DateTimeKind.Utc).AddTicks(248));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 446, DateTimeKind.Utc).AddTicks(214));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 446, DateTimeKind.Utc).AddTicks(286));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 446, DateTimeKind.Utc).AddTicks(261));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 446, DateTimeKind.Utc).AddTicks(313));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 446, DateTimeKind.Utc).AddTicks(300));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 446, DateTimeKind.Utc).AddTicks(389));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 446, DateTimeKind.Utc).AddTicks(367));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 447, DateTimeKind.Utc).AddTicks(5275));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 447, DateTimeKind.Utc).AddTicks(3346));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 444, DateTimeKind.Utc).AddTicks(492));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 442, DateTimeKind.Utc).AddTicks(5754));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.natural_sciences_and_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 443, DateTimeKind.Utc).AddTicks(4909));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 443, DateTimeKind.Utc).AddTicks(4973));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7083));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7060));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7122));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7104));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7157));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7139));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7208));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7174));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7241));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7224));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7450));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7434));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7468));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7275));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7256));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7312));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7296));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7345));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7328));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7386));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7361));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7418));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(7403));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(6809));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(6549));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.natural_sciences_and_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(6649));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(6704));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8560));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8532));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8592));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8576));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8623));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8608));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8653));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8638));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8696));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8680));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9013));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8986));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9053));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8727));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8712));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8757));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8743));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8836));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8808));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8862));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8849));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8935));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8875));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8500));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8439));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.natural_sciences_and_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8457));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(8473));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.arts_and_culture",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9384));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.economic_and_management_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9296));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9477));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9433));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9520));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9500));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9564));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9550));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9621));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9578));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9649));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9635));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9920));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9891));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9952));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9701));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9680));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9730));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9716));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9775));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9745));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9803));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9789));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9862));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9836));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9352));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9176));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.natural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9201));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9252));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 449, DateTimeKind.Utc).AddTicks(9281));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.arts_and_culture",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(288));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.economic_and_management_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(234));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(341));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(316));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(396));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(370));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(434));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(411));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(484));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(454));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(525));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(497));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(826));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(796));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(840));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(569));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(552));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(625));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(596));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(678));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(661));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(721));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(708));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(781));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(752));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(258));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(99));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.natural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(139));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(170));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(212));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.arts_and_culture",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1256));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.economic_and_management_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1161));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1370));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1318));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1491));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1438));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1548));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1536));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1650));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1600));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1686));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1673));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2192));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2159));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2214));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1773));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1720));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1887));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1837));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1988));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1939));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2090));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2038));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2145));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(2131));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1208));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1013));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.natural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1045));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1065));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 8, 37, 58, 450, DateTimeKind.Utc).AddTicks(1113));

            migrationBuilder.CreateIndex(
                name: "IX_learner_academic_profiles_ActiveSelectionId",
                table: "learner_academic_profiles",
                column: "ActiveSelectionId");

            migrationBuilder.CreateIndex(
                name: "IX_learner_academic_profiles_FrameworkId",
                table: "learner_academic_profiles",
                column: "FrameworkId");

            migrationBuilder.CreateIndex(
                name: "IX_learner_academic_profiles_InstitutionId",
                table: "learner_academic_profiles",
                column: "InstitutionId");

            migrationBuilder.CreateIndex(
                name: "IX_learner_academic_profiles_LearnerId_AcademicYear",
                table: "learner_academic_profiles",
                columns: new[] { "LearnerId", "AcademicYear" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_learner_academic_profiles_StageId",
                table: "learner_academic_profiles",
                column: "StageId");

            migrationBuilder.CreateIndex(
                name: "IX_learner_subject_selections_FrameworkId",
                table: "learner_subject_selections",
                column: "FrameworkId");

            migrationBuilder.CreateIndex(
                name: "IX_learner_subject_selections_InstitutionId",
                table: "learner_subject_selections",
                column: "InstitutionId");

            migrationBuilder.CreateIndex(
                name: "IX_learner_subject_selections_LearnerId_AcademicYear_Status",
                table: "learner_subject_selections",
                columns: new[] { "LearnerId", "AcademicYear", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_learner_subject_selections_PreviousSelectionId",
                table: "learner_subject_selections",
                column: "PreviousSelectionId");

            migrationBuilder.CreateIndex(
                name: "IX_learner_subject_selections_StageId",
                table: "learner_subject_selections",
                column: "StageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "learner_academic_profiles");

            migrationBuilder.DropTable(
                name: "learner_subject_selections");

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.fet.nsc-subject-combinations",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 712, DateTimeKind.Utc).AddTicks(1739));

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.intermediate.selection-structure",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 711, DateTimeKind.Utc).AddTicks(9688));

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.senior.selection-structure",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 712, DateTimeKind.Utc).AddTicks(1733));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.accounting",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1806));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_management_practices",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1776));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1726));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1791));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.business_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1818));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1962));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2001));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.computer_applications_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2052));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.consumer_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2157));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.dance_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1883));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1896));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.dramatic_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1910));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.economics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1870));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1975));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2024));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.engineering_graphics_and_design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1950));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.geography",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2118));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.history",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2131));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.hospitality_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2169));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.information_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2065));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8801));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8718));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8818));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.arabic.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9365));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8846));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8832));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8860));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.french.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9331));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.german.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9379));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.gujarati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9392));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.hebrew.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9405));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.hindi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9426));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8887));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8873));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8901));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8927));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8914));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9009));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9038));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9025));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9051));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.italian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9440));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9289));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9267));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9303));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.latin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9453));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.mandarin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9344));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.modern_greek.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9467));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.portuguese.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9479));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9317));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9077));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9064));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9091));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.serbian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9491));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9117));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9104));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9131));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9166));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9152));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9179));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9205));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9192));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9217));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.spanish.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9503));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tamil.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9516));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.telugu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9529));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9241));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9229));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9254));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.urdu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9542));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8651));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.life_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2078));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mathematical_literacy",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8682));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8667));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1987));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2038));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.music",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1923));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.physical_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2091));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.religion_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2144));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.technical_mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8696));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.technical_science",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2104));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.tourism",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2182));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.visual_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1936));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.accounting",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4394));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_management_practices",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4366));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4351));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4380));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.business_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4409));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4514));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4565));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.computer_applications_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4623));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.consumer_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4798));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.dance_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4435));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4449));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.dramatic_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4462));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.economics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4422));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4537));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4579));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.engineering_graphics_and_design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4501));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.geography",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4760));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.history",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4773));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.hospitality_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4811));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.information_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4703));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3546));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3526));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3561));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.arabic.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4111));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3608));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3594));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3621));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.french.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4077));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.german.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4125));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.gujarati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4138));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.hebrew.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4163));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.hindi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4177));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3649));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3636));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3672));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3713));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3691));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3727));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3749));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3739));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3759));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.italian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4190));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4034));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4021));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4047));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.latin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4203));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.mandarin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4090));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.modern_greek.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4216));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.portuguese.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4230));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4063));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3783));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3770));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3796));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.serbian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4242));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3823));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3809));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3866));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3893));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3880));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3906));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3947));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3918));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3959));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.spanish.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4256));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tamil.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4269));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.telugu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4283));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3986));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3972));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4000));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.urdu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4305));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3383));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.life_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4717));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mathematical_literacy",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3421));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3405));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4551));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4592));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.music",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4475));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.physical_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4731));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.religion_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4786));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.technical_mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3438));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.technical_science",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4745));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.tourism",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4824));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.visual_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4488));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.accounting",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6559));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_management_practices",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6532));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6515));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6546));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.business_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6768));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6896));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6949));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.computer_applications_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(7325));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.consumer_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8963));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.dance_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6799));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6813));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.dramatic_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6829));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.economics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6786));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6922));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(7236));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.engineering_graphics_and_design",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6882));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.geography",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8913));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.history",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8935));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.hospitality_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8977));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.information_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(7906));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5278));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5261));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5301));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.arabic.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6031));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5332));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5318));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5345));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.french.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5986));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.german.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6046));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.gujarati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6059));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.hebrew.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6119));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.hindi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6133));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5388));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5359));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5402));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5496));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5415));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5510));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5535));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5522));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5547));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.italian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6146));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5930));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5917));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5958));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.latin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6159));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.mandarin.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6002));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.modern_greek.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6189));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.portuguese.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6377));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5973));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5589));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5571));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5602));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.serbian.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6392));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5628));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5615));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5709));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5735));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5721));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5761));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5784));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5772));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5795));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.spanish.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6406));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tamil.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6419));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.telugu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6447));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5820));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5807));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5834));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.urdu.second_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6461));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5043));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.life_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8405));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mathematical_literacy",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5073));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5058));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6935));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology_specialisation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(7310));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.music",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6855));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.physical_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8437));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.religion_studies",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8950));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.technical_mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5087));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.technical_science",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8592));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.tourism",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8991));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.visual_arts",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6868));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4849));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4729));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4879));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4866));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4922));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4903));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4953));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4940));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4977));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4964));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5155));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5142));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5168));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5018));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5005));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5046));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5031));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5070));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5059));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5094));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5081));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5121));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5107));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 701, DateTimeKind.Utc).AddTicks(654));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 700, DateTimeKind.Utc).AddTicks(3427));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.natural_sciences_and_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 700, DateTimeKind.Utc).AddTicks(6162));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 700, DateTimeKind.Utc).AddTicks(6191));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5433));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5381));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5458));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5447));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5493));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5472));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5530));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5517));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5556));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5543));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5740));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5717));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5756));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5598));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5569));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5625));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5612));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5652));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5638));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5678));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5665));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5704));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5692));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5259));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5158));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.natural_sciences_and_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5180));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5193));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6208));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6185));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6248));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6236));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6274));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6261));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6299));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6288));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6325));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6310));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6494));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6507));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6351));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6338));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6388));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6374));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6415));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6402));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6441));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6428));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6467));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6454));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6158));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6118));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.natural_sciences_and_technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6133));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6146));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.arts_and_culture",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6672));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.economic_and_management_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6632));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6820));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6791));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6847));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6834));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6873));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6860));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6900));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6886));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6927));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6913));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7094));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7081));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7119));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6964));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6941));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6991));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6977));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7018));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7004));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7042));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7030));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7068));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7055));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6658));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6578));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.natural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6592));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6604));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6617));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.arts_and_culture",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7304));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.economic_and_management_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7279));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7338));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7325));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7364));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7352));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7391));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7378));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7425));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7404));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7451));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7439));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7611));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7597));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7624));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7476));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7464));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7499));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7487));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7525));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7512));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7550));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7538));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7584));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7571));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7292));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7207));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.natural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7222));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7235));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7265));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.arts_and_culture",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8008));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.economic_and_management_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7981));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.afrikaans.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8140));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.afrikaans.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8027));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.english.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8169));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.english.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8155));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isindebele.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8195));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isindebele.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8182));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isixhosa.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8222));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isixhosa.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8209));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isizulu.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8248));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isizulu.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8235));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.itsonga.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8473));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.itsonga.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8461));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sasl.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8554));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sepedi.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8274));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sepedi.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8260));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sesotho.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8370));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sesotho.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8355));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.setswana.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8395));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.setswana.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8383));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.siswati.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8421));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.siswati.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8408));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.tshivenda.first_additional_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8447));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.tshivenda.home_language",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8434));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.life_orientation",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7995));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.mathematics",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7911));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.natural_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7925));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.social_sciences",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7947));

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.technology",
                column: "LastVerifiedAtUtc",
                value: new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7970));
        }
    }
}
