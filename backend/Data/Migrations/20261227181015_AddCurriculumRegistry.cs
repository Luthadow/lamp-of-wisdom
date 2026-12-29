using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LampOfWisdom.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCurriculumRegistry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssessmentPathway",
                table: "curriculum_subject_records",
                type: "character varying(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FrameworkId",
                table: "curriculum_subject_records",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrerequisitesJson",
                table: "curriculum_subject_records",
                type: "jsonb",
                nullable: false,
                defaultValueSql: "'[]'::jsonb");

            migrationBuilder.AddColumn<string>(
                name: "StageId",
                table: "curriculum_subject_records",
                type: "character varying(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeachingLanguage",
                table: "curriculum_subject_records",
                type: "character varying(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "curriculum_approval_history",
                columns: table => new
                {
                    ApprovalId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecordType = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    RecordId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Action = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    ApprovingAuthority = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false),
                    ApproverUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SourceDocument = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    SourceUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    RecordedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_curriculum_approval_history", x => x.ApprovalId);
                });

            migrationBuilder.CreateTable(
                name: "curriculum_canonical_subjects",
                columns: table => new
                {
                    CanonicalSubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    VerificationStatus = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ApprovedForCrossFrameworkEquivalence = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_curriculum_canonical_subjects", x => x.CanonicalSubjectId);
                });

            migrationBuilder.CreateTable(
                name: "curriculum_jurisdictions",
                columns: table => new
                {
                    CountryCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    Iso3Code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    CountryName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Region = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    VerificationStatus = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    SourceAuthority = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    SourceDocument = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    SourceUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_curriculum_jurisdictions", x => x.CountryCode);
                });

            migrationBuilder.CreateTable(
                name: "curriculum_frameworks",
                columns: table => new
                {
                    FrameworkId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CountryCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    FrameworkCode = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    FrameworkName = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    FrameworkKind = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    EducationSystem = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    IsInternational = table.Column<bool>(type: "boolean", nullable: false),
                    AuthorityName = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: true),
                    AuthorityUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                    SourceDocument = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    SourceUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                    CurriculumVersion = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: true),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                    VerificationStatus = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ApprovedForEnrollment = table.Column<bool>(type: "boolean", nullable: false),
                    VerificationNotes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_curriculum_frameworks", x => x.FrameworkId);
                    table.ForeignKey(
                        name: "FK_curriculum_frameworks_curriculum_jurisdictions_CountryCode",
                        column: x => x.CountryCode,
                        principalTable: "curriculum_jurisdictions",
                        principalColumn: "CountryCode",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "curriculum_stages",
                columns: table => new
                {
                    StageId = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    FrameworkId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    StageCode = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    StageName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    LocalGradeLabel = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    NormalizedGrade = table.Column<int>(type: "integer", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    SourceDocument = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    SourceUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                    VerificationStatus = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ApprovedForEnrollment = table.Column<bool>(type: "boolean", nullable: false),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: true),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_curriculum_stages", x => x.StageId);
                    table.ForeignKey(
                        name: "FK_curriculum_stages_curriculum_frameworks_FrameworkId",
                        column: x => x.FrameworkId,
                        principalTable: "curriculum_frameworks",
                        principalColumn: "FrameworkId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "institution_curriculum_frameworks",
                columns: table => new
                {
                    MappingId = table.Column<Guid>(type: "uuid", nullable: false),
                    InstitutionId = table.Column<Guid>(type: "uuid", nullable: false),
                    FrameworkId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    VerificationStatus = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    SourceAuthority = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    SourceDocument = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    SourceUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    ApprovedForUse = table.Column<bool>(type: "boolean", nullable: false),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: true),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_institution_curriculum_frameworks", x => x.MappingId);
                    table.ForeignKey(
                        name: "FK_institution_curriculum_frameworks_curriculum_frameworks_Fra~",
                        column: x => x.FrameworkId,
                        principalTable: "curriculum_frameworks",
                        principalColumn: "FrameworkId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_institution_curriculum_frameworks_institutions_InstitutionId",
                        column: x => x.InstitutionId,
                        principalTable: "institutions",
                        principalColumn: "InstitutionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "learner_curriculum_pathways",
                columns: table => new
                {
                    PathwayId = table.Column<Guid>(type: "uuid", nullable: false),
                    LearnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CountryCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    InstitutionId = table.Column<Guid>(type: "uuid", nullable: true),
                    FrameworkId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    StageId = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    LocalGradeLabel = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    AcademicYear = table.Column<int>(type: "integer", nullable: false),
                    CurriculumVersion = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                    PreviousPathwayId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learner_curriculum_pathways", x => x.PathwayId);
                    table.ForeignKey(
                        name: "FK_learner_curriculum_pathways_AspNetUsers_LearnerId",
                        column: x => x.LearnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learner_curriculum_pathways_curriculum_frameworks_Framework~",
                        column: x => x.FrameworkId,
                        principalTable: "curriculum_frameworks",
                        principalColumn: "FrameworkId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learner_curriculum_pathways_curriculum_jurisdictions_Countr~",
                        column: x => x.CountryCode,
                        principalTable: "curriculum_jurisdictions",
                        principalColumn: "CountryCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learner_curriculum_pathways_curriculum_stages_StageId",
                        column: x => x.StageId,
                        principalTable: "curriculum_stages",
                        principalColumn: "StageId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learner_curriculum_pathways_institutions_InstitutionId",
                        column: x => x.InstitutionId,
                        principalTable: "institutions",
                        principalColumn: "InstitutionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learner_curriculum_pathways_learner_curriculum_pathways_Pre~",
                        column: x => x.PreviousPathwayId,
                        principalTable: "learner_curriculum_pathways",
                        principalColumn: "PathwayId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "curriculum_canonical_subjects",
                columns: new[] { "CanonicalSubjectId", "ApprovedForCrossFrameworkEquivalence", "Description", "DisplayName", "VerificationStatus" },
                values: new object[,]
                {
                    { "caps.za.ncs.accounting", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Accounting", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.agricultural_management_practices", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Agricultural Management Practices", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.agricultural_sciences", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Agricultural Sciences", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.agricultural_technology", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Agricultural Technology", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.business_studies", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Business Studies", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.civil_technology", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Civil Technology", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.computer_applications_technology", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Computer Applications Technology", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.consumer_studies", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Consumer Studies", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.creative_arts", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Creative Arts", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.dance_studies", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Dance Studies", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.design", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Design", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.dramatic_arts", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Dramatic Arts", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.economic_and_management_sciences", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Economic and Management Sciences", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.economics", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Economics", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.electrical_technology", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Electrical Technology", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.engineering_graphics_and_design", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Engineering Graphics and Design", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.geography", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Geography", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.history", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "History", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.hospitality_studies", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Hospitality Studies", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.information_technology", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Information Technology", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.afrikaans.first_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Afrikaans First Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.afrikaans.home_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Afrikaans Home Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.afrikaans.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Afrikaans Second Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.english.first_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "English First Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.english.home_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "English Home Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.english.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "English Second Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.french.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "French Second Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.isindebele.first_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "isiNdebele First Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.isindebele.home_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "isiNdebele Home Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.isindebele.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "isiNdebele Second Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.isixhosa.first_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "isiXhosa First Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.isixhosa.home_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "isiXhosa Home Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.isixhosa.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "isiXhosa Second Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.isizulu.first_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "isiZulu First Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.isizulu.home_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "isiZulu Home Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.isizulu.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "isiZulu Second Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.itsonga.first_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "itsonga First Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.itsonga.home_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "itsonga Home Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.itsonga.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "itsonga Second Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.mandarin.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Mandarin Second Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.sasl.home_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "South African Sign Language Home Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.sepedi.first_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Sepedi First Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.sepedi.home_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Sepedi Home Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.sepedi.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Sepedi Second Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.sesotho.first_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Sesotho First Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.sesotho.home_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Sesotho Home Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.sesotho.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Sesotho Second Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.setswana.first_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Setswana First Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.setswana.home_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Setswana Home Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.setswana.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Setswana Second Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.siswati.first_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "siSwati First Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.siswati.home_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "siSwati Home Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.siswati.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "siSwati Second Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.tshivenda.first_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Tshivenda First Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.tshivenda.home_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Tshivenda Home Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.language.tshivenda.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Tshivenda Second Additional Language", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.learning_area.creative_arts", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Creative Arts", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.learning_area.dance", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Dance", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.learning_area.drama", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Drama", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.learning_area.geography", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Geography", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.learning_area.history", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "History", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.learning_area.music", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Music", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.learning_area.personal_and_social_wellbeing", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Personal and Social Well-being", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.learning_area.physical_education", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Physical Education", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.learning_area.visual_arts", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Visual Arts", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.life_orientation", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Life Orientation", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.life_sciences", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Life Sciences", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.life_skills", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Life Skills", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.marine_sciences", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Marine Sciences", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.mathematical_literacy", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Mathematical Literacy", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.mathematics", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Mathematics", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.mechanical_technology", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Mechanical Technology", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.music", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Music", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.natural_sciences", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Natural Sciences", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.natural_sciences_and_technology", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Natural Sciences and Technology", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.physical_sciences", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Physical Sciences", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.religion_studies", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Religion Studies", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.social_sciences", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Social Sciences", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.sport_and_exercise_science", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Sport and Exercise Science", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.technical_mathematics", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Technical Mathematics", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.technical_sciences", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Technical Sciences", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.technical_stream.civil_technology.civil_services", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Civil Services Stream", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.technical_stream.civil_technology.construction", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Construction Stream", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.technical_stream.civil_technology.woodworking", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Woodworking Stream", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.technical_stream.electrical_technology.digital_systems", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Digital Systems Stream", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.technical_stream.electrical_technology.electronics", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Electronics Stream", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.technical_stream.electrical_technology.power_systems", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Power Systems Stream", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.technical_stream.mechanical_technology.automotive", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Automotive Stream", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.technical_stream.mechanical_technology.fitting_and_machining", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Fitting and Machining Stream", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.technical_stream.mechanical_technology.welding_and_metalwork", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Welding and Metalwork Stream", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.technology", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Technology", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.tourism", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Tourism", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.visual_arts", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Visual Arts", "PENDING_VERIFICATION" }
                });

            migrationBuilder.InsertData(
                table: "curriculum_frameworks",
                columns: new[] { "FrameworkId", "ApprovedForEnrollment", "AuthorityName", "AuthorityUrl", "CountryCode", "CurriculumVersion", "EducationSystem", "EffectiveFrom", "EffectiveTo", "FrameworkCode", "FrameworkKind", "FrameworkName", "IsInternational", "SourceDocument", "SourceUrl", "VerificationNotes", "VerificationStatus" },
                values: new object[,]
                {
                    { "international.a-level", false, "UK qualification regulators and awarding organisations vary by nation and qualification", null, null, "UNVERIFIED", "A-Level pathway (jurisdiction and awarding-body specific)", null, null, "A_LEVEL", "INTERNATIONAL_QUALIFICATION", "A-Level pathway (jurisdiction and awarding-body specific)", true, null, null, "Do not treat A-Level as a single universal curriculum. Identify jurisdiction and awarding body, then verify the exact specification and effective version.", "PENDING_VERIFICATION" },
                    { "international.american", false, "Education standards and graduation requirements vary by U.S. state and school", null, null, "UNVERIFIED", "American school programme (state and school specific)", null, null, "AMERICAN", "INTERNATIONAL", "American school programme (state and school specific)", true, null, null, "There is no single national U.S. school curriculum. Verify the learner's state, school programme, standards and assessment documents.", "PENDING_VERIFICATION" },
                    { "international.ap", false, "College Board", "https://apcentral.collegeboard.org/", null, "UNVERIFIED", "Advanced Placement (AP) programme", null, null, "AP", "INTERNATIONAL_QUALIFICATION", "Advanced Placement (AP) programme", true, null, null, "AP course and exam subject specifications are not yet onboarded. Verify the current official course and exam description before enabling subject enrolment.", "PENDING_VERIFICATION" },
                    { "international.cambridge", false, "Cambridge International Education", "https://www.cambridgeinternational.org/", null, "UNVERIFIED", "Cambridge International pathway", null, null, "CAMBRIDGE", "INTERNATIONAL", "Cambridge International pathway", true, "Cambridge International official programme portal; subject syllabus documents not yet reviewed", "https://www.cambridgeinternational.org/", "Framework metadata only. A learner's actual school programme, syllabus code, stage, version and assessment pathway must be verified before official enrolment.", "PENDING_VERIFICATION" },
                    { "international.gcse", false, "UK qualification regulators and awarding organisations vary by nation and qualification", null, null, "UNVERIFIED", "GCSE pathway (jurisdiction and awarding-body specific)", null, null, "GCSE", "INTERNATIONAL_QUALIFICATION", "GCSE pathway (jurisdiction and awarding-body specific)", true, null, null, "Do not treat GCSE as a single universal curriculum. Identify jurisdiction and awarding body, then verify the exact specification and effective version.", "PENDING_VERIFICATION" },
                    { "international.ib", false, "International Baccalaureate Organization", "https://www.ibo.org/", null, "UNVERIFIED", "International Baccalaureate pathway", null, null, "IB", "INTERNATIONAL", "International Baccalaureate pathway", true, null, null, "Framework metadata only. Programme, subject group, level, version and assessment requirements require authoritative document review and approval.", "PENDING_VERIFICATION" }
                });

            migrationBuilder.InsertData(
                table: "curriculum_jurisdictions",
                columns: new[] { "CountryCode", "CountryName", "Iso3Code", "Region", "SourceAuthority", "SourceDocument", "SourceUrl", "VerificationStatus" },
                values: new object[,]
                {
                    { "AO", "Angola", "AGO", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "BF", "Burkina Faso", "BFA", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "BI", "Burundi", "BDI", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "BJ", "Benin", "BEN", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "BW", "Botswana", "BWA", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "CD", "Democratic Republic of the Congo", "COD", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "CF", "Central African Republic", "CAF", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "CG", "Republic of the Congo", "COG", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "CI", "Cote d'Ivoire", "CIV", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "CM", "Cameroon", "CMR", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "CV", "Cabo Verde", "CPV", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "DJ", "Djibouti", "DJI", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "DZ", "Algeria", "DZA", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "EG", "Egypt", "EGY", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "ER", "Eritrea", "ERI", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "ET", "Ethiopia", "ETH", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "GA", "Gabon", "GAB", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "GB", "United Kingdom", "GBR", "OTHER", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "GH", "Ghana", "GHA", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "GM", "The Gambia", "GMB", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "GN", "Guinea", "GIN", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "GQ", "Equatorial Guinea", "GNQ", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "GW", "Guinea-Bissau", "GNB", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "KE", "Kenya", "KEN", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "KM", "Comoros", "COM", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "LR", "Liberia", "LBR", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "LS", "Lesotho", "LSO", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "LY", "Libya", "LBY", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "MA", "Morocco", "MAR", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "MG", "Madagascar", "MDG", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "ML", "Mali", "MLI", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "MR", "Mauritania", "MRT", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "MU", "Mauritius", "MUS", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "MW", "Malawi", "MWI", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "MZ", "Mozambique", "MOZ", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "NA", "Namibia", "NAM", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "NE", "Niger", "NER", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "NG", "Nigeria", "NGA", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "RW", "Rwanda", "RWA", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "SC", "Seychelles", "SYC", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "SD", "Sudan", "SDN", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "SL", "Sierra Leone", "SLE", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "SN", "Senegal", "SEN", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "SO", "Somalia", "SOM", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "SS", "South Sudan", "SSD", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "ST", "Sao Tome and Principe", "STP", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "SZ", "Eswatini", "SWZ", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "TD", "Chad", "TCD", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "TG", "Togo", "TGO", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "TN", "Tunisia", "TUN", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "TZ", "Tanzania", "TZA", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "UG", "Uganda", "UGA", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "US", "United States", "USA", "OTHER", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "ZA", "South Africa", "ZAF", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "ZM", "Zambia", "ZMB", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" },
                    { "ZW", "Zimbabwe", "ZWE", "AFRICA", "International Organization for Standardization", "ISO 3166 country codes", "https://www.iso.org/iso-3166-country-codes.html", "COUNTRY_IDENTITY_VERIFIED" }
                });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.accounting",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_management_practices",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.business_studies",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology.civil_services",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology.construction",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology.woodworking",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.computer_applications_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.consumer_studies",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.dance_studies",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.design",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.dramatic_arts",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.economics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology.digital_systems",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology.electronics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology.power_systems",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.engineering_graphics_and_design",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.geography",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.history",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.hospitality_studies",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.information_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.french.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.mandarin.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sasl.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.life_orientation",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.life_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.marine_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mathematical_literacy",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mathematics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology.automotive",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology.fitting_and_machining",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology.welding_and_metalwork",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.music",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.physical_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.religion_studies",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.sport_and_exercise_science",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.technical_mathematics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.technical_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.tourism",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.visual_arts",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade10", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.accounting",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_management_practices",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.business_studies",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology.civil_services",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology.construction",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology.woodworking",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.computer_applications_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.consumer_studies",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.dance_studies",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.design",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.dramatic_arts",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.economics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology.digital_systems",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology.electronics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology.power_systems",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.engineering_graphics_and_design",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.geography",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.history",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.hospitality_studies",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.information_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.french.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.mandarin.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sasl.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.life_orientation",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.life_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.marine_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mathematical_literacy",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mathematics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology.automotive",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology.fitting_and_machining",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology.welding_and_metalwork",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.music",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.physical_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.religion_studies",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.sport_and_exercise_science",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.technical_mathematics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.technical_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.tourism",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.visual_arts",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade11", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.accounting",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_management_practices",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.business_studies",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology.civil_services",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology.construction",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology.woodworking",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.computer_applications_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.consumer_studies",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.dance_studies",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.design",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.dramatic_arts",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.economics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology.digital_systems",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology.electronics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology.power_systems",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.engineering_graphics_and_design",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.geography",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.history",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.hospitality_studies",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.information_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.french.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.mandarin.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sasl.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.second_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.life_orientation",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.life_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.marine_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mathematical_literacy",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mathematics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology.automotive",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology.fitting_and_machining",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology.welding_and_metalwork",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.music",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.physical_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.religion_studies",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.sport_and_exercise_science",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.technical_mathematics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.technical_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.tourism",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.visual_arts",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade12", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.afrikaans.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.afrikaans.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.english.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.english.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isindebele.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isindebele.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isixhosa.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isixhosa.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isizulu.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isizulu.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.itsonga.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.itsonga.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sasl.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sepedi.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sepedi.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sesotho.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sesotho.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.setswana.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.setswana.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.siswati.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.siswati.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.tshivenda.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.tshivenda.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills.creative_arts",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills.personal_and_social_wellbeing",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills.physical_education",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.mathematics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.natural_sciences_and_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.social_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade4", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.afrikaans.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.afrikaans.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.english.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.english.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isindebele.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isindebele.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isixhosa.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isixhosa.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isizulu.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isizulu.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.itsonga.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.itsonga.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sasl.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sepedi.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sepedi.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sesotho.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sesotho.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.setswana.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.setswana.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.siswati.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.siswati.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.tshivenda.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.tshivenda.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills.creative_arts",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills.personal_and_social_wellbeing",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills.physical_education",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.mathematics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.natural_sciences_and_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.social_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade5", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.afrikaans.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.afrikaans.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.english.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.english.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isindebele.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isindebele.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isixhosa.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isixhosa.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isizulu.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isizulu.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.itsonga.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.itsonga.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sasl.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sepedi.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sepedi.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sesotho.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sesotho.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.setswana.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.setswana.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.siswati.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.siswati.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.tshivenda.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.tshivenda.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills.creative_arts",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills.personal_and_social_wellbeing",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills.physical_education",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.mathematics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.natural_sciences_and_technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.social_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade6", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.creative_arts",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.creative_arts.dance",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.creative_arts.drama",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.creative_arts.music",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.creative_arts.visual_arts",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.economic_and_management_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.afrikaans.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.afrikaans.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.english.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.english.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isindebele.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isindebele.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isixhosa.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isixhosa.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isizulu.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isizulu.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.itsonga.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.itsonga.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sasl.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sepedi.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sepedi.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sesotho.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sesotho.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.setswana.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.setswana.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.siswati.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.siswati.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.tshivenda.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.tshivenda.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.life_orientation",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.mathematics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.natural_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.social_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.social_sciences.geography",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.social_sciences.history",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade7", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.creative_arts",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.creative_arts.dance",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.creative_arts.drama",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.creative_arts.music",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.creative_arts.visual_arts",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.economic_and_management_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.afrikaans.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.afrikaans.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.english.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.english.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isindebele.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isindebele.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isixhosa.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isixhosa.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isizulu.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isizulu.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.itsonga.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.itsonga.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sasl.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sepedi.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sepedi.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sesotho.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sesotho.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.setswana.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.setswana.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.siswati.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.siswati.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.tshivenda.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.tshivenda.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.life_orientation",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.mathematics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.natural_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.social_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.social_sciences.geography",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.social_sciences.history",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade8", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.creative_arts",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.creative_arts.dance",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.creative_arts.drama",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.creative_arts.music",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.creative_arts.visual_arts",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.economic_and_management_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.afrikaans.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.afrikaans.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.english.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.english.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isindebele.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isindebele.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isixhosa.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isixhosa.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isizulu.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isizulu.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.itsonga.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.itsonga.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sasl.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sepedi.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sepedi.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sesotho.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sesotho.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.setswana.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.setswana.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.siswati.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.siswati.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.tshivenda.first_additional_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.tshivenda.home_language",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.life_orientation",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.mathematics",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.natural_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.social_sciences",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.social_sciences.geography",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.social_sciences.history",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.technology",
                columns: new[] { "AssessmentPathway", "FrameworkId", "PrerequisitesJson", "StageId", "TeachingLanguage" },
                values: new object[] { null, "za.caps", "[]", "za.caps.grade9", null });

            migrationBuilder.InsertData(
                table: "curriculum_frameworks",
                columns: new[] { "FrameworkId", "ApprovedForEnrollment", "AuthorityName", "AuthorityUrl", "CountryCode", "CurriculumVersion", "EducationSystem", "EffectiveFrom", "EffectiveTo", "FrameworkCode", "FrameworkKind", "FrameworkName", "IsInternational", "SourceDocument", "SourceUrl", "VerificationNotes", "VerificationStatus" },
                values: new object[,]
                {
                    { "ao.national", false, null, null, "AO", "UNVERIFIED", "Angola national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Angola national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "bf.national", false, null, null, "BF", "UNVERIFIED", "Burkina Faso national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Burkina Faso national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "bi.national", false, null, null, "BI", "UNVERIFIED", "Burundi national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Burundi national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "bj.national", false, null, null, "BJ", "UNVERIFIED", "Benin national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Benin national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "bw.national", false, null, null, "BW", "UNVERIFIED", "Botswana national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Botswana national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "cd.national", false, "Democratic Republic of the Congo national education authority (title requires confirmation)", null, "CD", "UNVERIFIED", "Democratic Republic of the Congo national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Democratic Republic of the Congo national pathway (awaiting verification)", false, null, null, "This is a jurisdiction-specific candidate only. Confirm the current authority title and obtain its official curriculum documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "cf.national", false, null, null, "CF", "UNVERIFIED", "Central African Republic national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Central African Republic national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "cg.national", false, "Republic of the Congo national education authority (title requires confirmation)", null, "CG", "UNVERIFIED", "Republic of the Congo national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Republic of the Congo national pathway (awaiting verification)", false, null, null, "This is a separate jurisdiction from the Democratic Republic of the Congo. Confirm the current authority title and obtain its official curriculum documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "ci.national", false, null, null, "CI", "UNVERIFIED", "Cote d'Ivoire national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Cote d'Ivoire national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "cm.national", false, null, null, "CM", "UNVERIFIED", "Cameroon national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Cameroon national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "cv.national", false, null, null, "CV", "UNVERIFIED", "Cabo Verde national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Cabo Verde national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "dj.national", false, null, null, "DJ", "UNVERIFIED", "Djibouti national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Djibouti national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "dz.national", false, null, null, "DZ", "UNVERIFIED", "Algeria national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Algeria national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "eg.national", false, null, null, "EG", "UNVERIFIED", "Egypt national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Egypt national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "er.national", false, null, null, "ER", "UNVERIFIED", "Eritrea national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Eritrea national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "et.national", false, null, null, "ET", "UNVERIFIED", "Ethiopia national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Ethiopia national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "ga.national", false, null, null, "GA", "UNVERIFIED", "Gabon national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Gabon national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "gh.national", false, null, null, "GH", "UNVERIFIED", "Ghana national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Ghana national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "gm.national", false, null, null, "GM", "UNVERIFIED", "The Gambia national pathway (awaiting verification)", null, null, "national", "NATIONAL", "The Gambia national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "gn.national", false, null, null, "GN", "UNVERIFIED", "Guinea national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Guinea national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "gq.national", false, null, null, "GQ", "UNVERIFIED", "Equatorial Guinea national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Equatorial Guinea national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "gw.national", false, null, null, "GW", "UNVERIFIED", "Guinea-Bissau national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Guinea-Bissau national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "ke.national", false, null, null, "KE", "UNVERIFIED", "Kenya national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Kenya national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "km.national", false, null, null, "KM", "UNVERIFIED", "Comoros national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Comoros national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "lr.national", false, null, null, "LR", "UNVERIFIED", "Liberia national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Liberia national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "ls.national", false, "Lesotho Ministry of Education and Training", "https://www.education.gov.ls/", "LS", "UNVERIFIED", "Lesotho national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Lesotho national pathway (awaiting verification)", false, "Official Ministry of Education and Training portal; curriculum documents not yet verified", "https://www.education.gov.ls/", "Authority portal identified. Obtain and approve the applicable curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "ly.national", false, null, null, "LY", "UNVERIFIED", "Libya national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Libya national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "ma.national", false, null, null, "MA", "UNVERIFIED", "Morocco national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Morocco national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "mg.national", false, null, null, "MG", "UNVERIFIED", "Madagascar national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Madagascar national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "ml.national", false, null, null, "ML", "UNVERIFIED", "Mali national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Mali national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "mr.national", false, null, null, "MR", "UNVERIFIED", "Mauritania national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Mauritania national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "mu.national", false, null, null, "MU", "UNVERIFIED", "Mauritius national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Mauritius national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "mw.national", false, null, null, "MW", "UNVERIFIED", "Malawi national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Malawi national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "mz.national", false, null, null, "MZ", "UNVERIFIED", "Mozambique national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Mozambique national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "na.national", false, null, null, "NA", "UNVERIFIED", "Namibia national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Namibia national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "ne.national", false, null, null, "NE", "UNVERIFIED", "Niger national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Niger national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "ng.national", false, null, null, "NG", "UNVERIFIED", "Nigeria national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Nigeria national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "rw.national", false, null, null, "RW", "UNVERIFIED", "Rwanda national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Rwanda national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "sc.national", false, null, null, "SC", "UNVERIFIED", "Seychelles national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Seychelles national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "sd.national", false, null, null, "SD", "UNVERIFIED", "Sudan national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Sudan national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "sl.national", false, null, null, "SL", "UNVERIFIED", "Sierra Leone national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Sierra Leone national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "sn.national", false, null, null, "SN", "UNVERIFIED", "Senegal national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Senegal national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "so.national", false, null, null, "SO", "UNVERIFIED", "Somalia national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Somalia national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "ss.national", false, null, null, "SS", "UNVERIFIED", "South Sudan national pathway (awaiting verification)", null, null, "national", "NATIONAL", "South Sudan national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "st.national", false, null, null, "ST", "UNVERIFIED", "Sao Tome and Principe national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Sao Tome and Principe national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "sz.national", false, null, null, "SZ", "UNVERIFIED", "Eswatini national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Eswatini national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "td.national", false, null, null, "TD", "UNVERIFIED", "Chad national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Chad national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "tg.national", false, null, null, "TG", "UNVERIFIED", "Togo national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Togo national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "tn.national", false, null, null, "TN", "UNVERIFIED", "Tunisia national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Tunisia national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "tz.national", false, null, null, "TZ", "UNVERIFIED", "Tanzania national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Tanzania national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "ug.national", false, null, null, "UG", "UNVERIFIED", "Uganda national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Uganda national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "za.caps", false, "South African Department of Basic Education", "https://www.education.gov.za/", "ZA", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "CAPS", "NATIONAL", "South African National Curriculum Statement (CAPS)", false, "CAPS for Senior Phase (Grades 7-9); subject-specific curriculum documents still require review", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "The official DBE landing page identifies the NCS/CAPS policy. Subject records remain pending until each applicable subject document, version, grade mapping, assessment rule and effective date is reviewed and approved.", "PENDING_VERIFICATION" },
                    { "za.ieb", false, "Independent Examinations Board", "https://www.ieb.co.za/", "ZA", "UNVERIFIED", "Independent Examinations Board pathway", null, null, "IEB", "INDEPENDENT_ASSESSMENT", "Independent Examinations Board pathway", false, "IEB official portal; programme-specific curriculum documents not yet reviewed", "https://www.ieb.co.za/", "The IEB portal identifies the assessment authority. Do not infer IEB subject equivalence from CAPS; verify the applicable school programme and subject documents before approval.", "PENDING_VERIFICATION" },
                    { "zm.national", false, null, null, "ZM", "UNVERIFIED", "Zambia national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Zambia national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" },
                    { "zw.national", false, null, null, "ZW", "UNVERIFIED", "Zimbabwe national pathway (awaiting verification)", null, null, "national", "NATIONAL", "Zimbabwe national pathway (awaiting verification)", false, null, null, "Candidate national pathway placeholder only. Identify the responsible education authority and verify current curriculum, stage, subject and assessment documents before enabling official enrolment.", "PENDING_VERIFICATION" }
                });

            migrationBuilder.InsertData(
                table: "curriculum_stages",
                columns: new[] { "StageId", "ApprovedForEnrollment", "EffectiveFrom", "EffectiveTo", "FrameworkId", "LocalGradeLabel", "NormalizedGrade", "SortOrder", "SourceDocument", "SourceUrl", "StageCode", "StageName", "VerificationStatus" },
                values: new object[,]
                {
                    { "za.caps.grade10", false, null, null, "za.caps", "Grade 10", 10, 10, "Further Education and Training CAPS landing page; grade mapping still requires document review", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "grade-10", "Further Education and Training", "PENDING_VERIFICATION" },
                    { "za.caps.grade11", false, null, null, "za.caps", "Grade 11", 11, 11, "Further Education and Training CAPS landing page; grade mapping still requires document review", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "grade-11", "Further Education and Training", "PENDING_VERIFICATION" },
                    { "za.caps.grade12", false, null, null, "za.caps", "Grade 12", 12, 12, "Further Education and Training CAPS landing page; grade mapping still requires document review", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "grade-12", "Further Education and Training", "PENDING_VERIFICATION" },
                    { "za.caps.grade4", false, null, null, "za.caps", "Grade 4", 4, 4, "Intermediate Phase CAPS landing page; grade mapping still requires document review", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSIntermediate.aspx", "grade-4", "Intermediate Phase", "PENDING_VERIFICATION" },
                    { "za.caps.grade5", false, null, null, "za.caps", "Grade 5", 5, 5, "Intermediate Phase CAPS landing page; grade mapping still requires document review", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSIntermediate.aspx", "grade-5", "Intermediate Phase", "PENDING_VERIFICATION" },
                    { "za.caps.grade6", false, null, null, "za.caps", "Grade 6", 6, 6, "Intermediate Phase CAPS landing page; grade mapping still requires document review", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSIntermediate.aspx", "grade-6", "Intermediate Phase", "PENDING_VERIFICATION" },
                    { "za.caps.grade7", false, null, null, "za.caps", "Grade 7", 7, 7, "Senior Phase CAPS landing page; grade mapping still requires document review", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "grade-7", "Senior Phase", "PENDING_VERIFICATION" },
                    { "za.caps.grade8", false, null, null, "za.caps", "Grade 8", 8, 8, "Senior Phase CAPS landing page; grade mapping still requires document review", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "grade-8", "Senior Phase", "PENDING_VERIFICATION" },
                    { "za.caps.grade9", false, null, null, "za.caps", "Grade 9", 9, 9, "Senior Phase CAPS landing page; grade mapping still requires document review", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "grade-9", "Senior Phase", "PENDING_VERIFICATION" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_curriculum_subject_records_FrameworkId_StageId_Verification~",
                table: "curriculum_subject_records",
                columns: new[] { "FrameworkId", "StageId", "VerificationStatus" });

            migrationBuilder.CreateIndex(
                name: "IX_curriculum_subject_records_StageId",
                table: "curriculum_subject_records",
                column: "StageId");

            migrationBuilder.CreateIndex(
                name: "IX_curriculum_approval_history_RecordType_RecordId_RecordedAtU~",
                table: "curriculum_approval_history",
                columns: new[] { "RecordType", "RecordId", "RecordedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_curriculum_frameworks_CountryCode_IsInternational_Verificat~",
                table: "curriculum_frameworks",
                columns: new[] { "CountryCode", "IsInternational", "VerificationStatus" });

            migrationBuilder.CreateIndex(
                name: "IX_curriculum_jurisdictions_Iso3Code",
                table: "curriculum_jurisdictions",
                column: "Iso3Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_curriculum_stages_FrameworkId_SortOrder",
                table: "curriculum_stages",
                columns: new[] { "FrameworkId", "SortOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_institution_curriculum_frameworks_FrameworkId",
                table: "institution_curriculum_frameworks",
                column: "FrameworkId");

            migrationBuilder.CreateIndex(
                name: "IX_institution_curriculum_frameworks_InstitutionId_FrameworkId",
                table: "institution_curriculum_frameworks",
                columns: new[] { "InstitutionId", "FrameworkId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_learner_curriculum_pathways_CountryCode",
                table: "learner_curriculum_pathways",
                column: "CountryCode");

            migrationBuilder.CreateIndex(
                name: "IX_learner_curriculum_pathways_FrameworkId",
                table: "learner_curriculum_pathways",
                column: "FrameworkId");

            migrationBuilder.CreateIndex(
                name: "IX_learner_curriculum_pathways_InstitutionId",
                table: "learner_curriculum_pathways",
                column: "InstitutionId");

            migrationBuilder.CreateIndex(
                name: "IX_learner_curriculum_pathways_LearnerId_AcademicYear_Status",
                table: "learner_curriculum_pathways",
                columns: new[] { "LearnerId", "AcademicYear", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_learner_curriculum_pathways_PreviousPathwayId",
                table: "learner_curriculum_pathways",
                column: "PreviousPathwayId");

            migrationBuilder.CreateIndex(
                name: "IX_learner_curriculum_pathways_StageId",
                table: "learner_curriculum_pathways",
                column: "StageId");

            migrationBuilder.AddForeignKey(
                name: "FK_curriculum_subject_records_curriculum_canonical_subjects_Ca~",
                table: "curriculum_subject_records",
                column: "CanonicalSubjectId",
                principalTable: "curriculum_canonical_subjects",
                principalColumn: "CanonicalSubjectId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_curriculum_subject_records_curriculum_frameworks_FrameworkId",
                table: "curriculum_subject_records",
                column: "FrameworkId",
                principalTable: "curriculum_frameworks",
                principalColumn: "FrameworkId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_curriculum_subject_records_curriculum_stages_StageId",
                table: "curriculum_subject_records",
                column: "StageId",
                principalTable: "curriculum_stages",
                principalColumn: "StageId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_curriculum_subject_records_curriculum_canonical_subjects_Ca~",
                table: "curriculum_subject_records");

            migrationBuilder.DropForeignKey(
                name: "FK_curriculum_subject_records_curriculum_frameworks_FrameworkId",
                table: "curriculum_subject_records");

            migrationBuilder.DropForeignKey(
                name: "FK_curriculum_subject_records_curriculum_stages_StageId",
                table: "curriculum_subject_records");

            migrationBuilder.DropTable(
                name: "curriculum_approval_history");

            migrationBuilder.DropTable(
                name: "curriculum_canonical_subjects");

            migrationBuilder.DropTable(
                name: "institution_curriculum_frameworks");

            migrationBuilder.DropTable(
                name: "learner_curriculum_pathways");

            migrationBuilder.DropTable(
                name: "curriculum_stages");

            migrationBuilder.DropTable(
                name: "curriculum_frameworks");

            migrationBuilder.DropTable(
                name: "curriculum_jurisdictions");

            migrationBuilder.DropIndex(
                name: "IX_curriculum_subject_records_FrameworkId_StageId_Verification~",
                table: "curriculum_subject_records");

            migrationBuilder.DropIndex(
                name: "IX_curriculum_subject_records_StageId",
                table: "curriculum_subject_records");

            migrationBuilder.DropColumn(
                name: "AssessmentPathway",
                table: "curriculum_subject_records");

            migrationBuilder.DropColumn(
                name: "FrameworkId",
                table: "curriculum_subject_records");

            migrationBuilder.DropColumn(
                name: "PrerequisitesJson",
                table: "curriculum_subject_records");

            migrationBuilder.DropColumn(
                name: "StageId",
                table: "curriculum_subject_records");

            migrationBuilder.DropColumn(
                name: "TeachingLanguage",
                table: "curriculum_subject_records");
        }
    }
}
