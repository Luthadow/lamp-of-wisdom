using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LampOfWisdom.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCapsGradeSubjectStructures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.marine_sciences");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.sport_and_exercise_science");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.technical_sciences");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.marine_sciences");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.sport_and_exercise_science");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.technical_sciences");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.marine_sciences");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.sport_and_exercise_science");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.technical_sciences");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.creative_arts.dance");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.creative_arts.drama");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.creative_arts.music");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.creative_arts.visual_arts");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.creative_arts.dance");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.creative_arts.drama");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.creative_arts.music");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.creative_arts.visual_arts");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.creative_arts.dance");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.creative_arts.drama");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.creative_arts.music");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.creative_arts.visual_arts");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.marine_sciences");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.sport_and_exercise_science");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.technical_sciences");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.creative_arts");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.creative_arts");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.creative_arts");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.creative_arts");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.accounting",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.agricultural_management_practices",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.agricultural_sciences",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.agricultural_technology",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.business_studies",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.civil_technology",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.computer_applications_technology",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.consumer_studies",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.dance_studies",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.design",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.dramatic_arts",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.economic_and_management_sciences",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.economics",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.electrical_technology",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.engineering_graphics_and_design",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.geography",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.history",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.hospitality_studies",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.information_technology",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.afrikaans.first_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.afrikaans.home_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.afrikaans.second_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.english.first_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.english.home_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.english.second_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.french.second_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isindebele.first_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isindebele.home_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isindebele.second_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isixhosa.first_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isixhosa.home_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isixhosa.second_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isizulu.first_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isizulu.home_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isizulu.second_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.itsonga.first_additional_language",
                columns: new[] { "DisplayName", "VerificationStatus" },
                values: new object[] { "Xitsonga First Additional Language", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.itsonga.home_language",
                columns: new[] { "DisplayName", "VerificationStatus" },
                values: new object[] { "Xitsonga Home Language", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.itsonga.second_additional_language",
                columns: new[] { "DisplayName", "VerificationStatus" },
                values: new object[] { "Xitsonga Second Additional Language", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.mandarin.second_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.sasl.home_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.sepedi.first_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.sepedi.home_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.sepedi.second_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.sesotho.first_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.sesotho.home_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.sesotho.second_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.setswana.first_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.setswana.home_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.setswana.second_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.siswati.first_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.siswati.home_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.siswati.second_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.tshivenda.first_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.tshivenda.home_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.tshivenda.second_additional_language",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.life_orientation",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.life_sciences",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.life_skills",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.mathematical_literacy",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.mathematics",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.mechanical_technology",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.music",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.natural_sciences",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.natural_sciences_and_technology",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.physical_sciences",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.religion_studies",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.social_sciences",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.technical_mathematics",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.technology",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.tourism",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.visual_arts",
                column: "VerificationStatus",
                value: "APPROVED_FOR_USE");

            migrationBuilder.InsertData(
                table: "curriculum_canonical_subjects",
                columns: new[] { "CanonicalSubjectId", "ApprovedForCrossFrameworkEquivalence", "Description", "DisplayName", "VerificationStatus" },
                values: new object[,]
                {
                    { "caps.za.ncs.arts_and_culture", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Arts and Culture", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.civil_technology_specialisation", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Civil Technology (Specialisation)", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.electrical_technology_specialisation", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Electrical Technology (Specialisation)", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.language.arabic.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Arabic Second Additional Language", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.language.german.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "German Second Additional Language", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.language.gujarati.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Gujarati Second Additional Language", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.language.hebrew.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Hebrew Second Additional Language", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.language.hindi.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Hindi Second Additional Language", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.language.italian.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Italian Second Additional Language", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.language.latin.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Latin Second Additional Language", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.language.modern_greek.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Modern Greek Second Additional Language", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.language.portuguese.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Portuguese Second Additional Language", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.language.serbian.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Serbian Second Additional Language", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.language.spanish.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Spanish Second Additional Language", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.language.tamil.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Tamil Second Additional Language", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.language.telugu.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Telugu Second Additional Language", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.language.urdu.second_additional_language", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Urdu Second Additional Language", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.mechanical_technology_specialisation", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Mechanical Technology (Specialisation)", "APPROVED_FOR_USE" },
                    { "caps.za.ncs.technical_science", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Technical Science", "APPROVED_FOR_USE" }
                });

            migrationBuilder.UpdateData(
                table: "curriculum_frameworks",
                keyColumn: "FrameworkId",
                keyValue: "za.caps",
                columns: new[] { "ApprovedForEnrollment", "CurriculumVersion", "EffectiveFrom", "SourceDocument", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "2026.CAPS.1", new DateOnly(2026, 1, 1), "CAPS subject structures for Intermediate, Senior and FET phases", "South African CAPS subject structures Grades 4-12 are available. School-offered electives and institution mappings remain separately verifiable.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.fet.nsc-subject-combinations",
                columns: new[] { "ApprovedForUse", "CurriculumVersion", "EffectiveFrom", "IsActive", "LastVerifiedAtUtc", "PolicyVersion", "RuleDefinitionJson", "RuleType", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "2026.CAPS.1", new DateOnly(2026, 1, 1), true, new DateTime(2026, 12, 28, 7, 38, 30, 712, DateTimeKind.Utc).AddTicks(1739), "2026.NSC.1", "[{\"SelectionGroup\":\"fet_home_language\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"fet_first_additional_language\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"fet_life_orientation\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"fet_mathematics_choice\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"fet_elective\",\"Minimum\":3,\"Maximum\":3}]", "SELECTION_GROUP_COUNTS", "South African Department of Basic Education", "Seven-subject NSC programme: Home Language, First Additional Language, one Mathematics pathway, Life Orientation and exactly three electives.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.intermediate.selection-structure",
                columns: new[] { "ApprovedForUse", "CurriculumVersion", "EffectiveFrom", "IsActive", "LastVerifiedAtUtc", "PolicyVersion", "RuleDefinitionJson", "RuleType", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "2026.CAPS.1", new DateOnly(2026, 1, 1), true, new DateTime(2026, 12, 28, 7, 38, 30, 711, DateTimeKind.Utc).AddTicks(9688), "2026.NSC.1", "[{\"SelectionGroup\":\"home_language\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"first_additional_language\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"intermediate_core\",\"Minimum\":4,\"Maximum\":4}]", "SELECTION_GROUP_COUNTS", "South African Department of Basic Education", "Six-subject programme: one Home Language, one First Additional Language and four prescribed intermediate subjects.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.senior.selection-structure",
                columns: new[] { "ApprovedForUse", "CurriculumVersion", "EffectiveFrom", "IsActive", "LastVerifiedAtUtc", "PolicyVersion", "RuleDefinitionJson", "RuleType", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "2026.CAPS.1", new DateOnly(2026, 1, 1), true, new DateTime(2026, 12, 28, 7, 38, 30, 712, DateTimeKind.Utc).AddTicks(1733), "2026.NSC.1", "[{\"SelectionGroup\":\"home_language\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"first_additional_language\",\"Minimum\":1,\"Maximum\":1},{\"SelectionGroup\":\"senior_core\",\"Minimum\":7,\"Maximum\":7}]", "SELECTION_GROUP_COUNTS", "South African Department of Basic Education", "Nine-subject programme: one Home Language, one First Additional Language and seven prescribed senior subjects.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade10",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { true, new DateOnly(2026, 1, 1), "Further Education and Training CAPS grade 10 subject structure", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade11",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { true, new DateOnly(2026, 1, 1), "Further Education and Training CAPS grade 11 subject structure", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade12",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { true, new DateOnly(2026, 1, 1), "Further Education and Training CAPS grade 12 subject structure", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade4",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { true, new DateOnly(2026, 1, 1), "Intermediate Phase CAPS grade 4 subject structure", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade5",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { true, new DateOnly(2026, 1, 1), "Intermediate Phase CAPS grade 5 subject structure", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade6",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { true, new DateOnly(2026, 1, 1), "Intermediate Phase CAPS grade 6 subject structure", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade7",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { true, new DateOnly(2026, 1, 1), "Senior Phase CAPS grade 7 subject structure", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade8",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { true, new DateOnly(2026, 1, 1), "Senior Phase CAPS grade 8 subject structure", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade9",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { true, new DateOnly(2026, 1, 1), "Senior Phase CAPS grade 9 subject structure", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.accounting",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1806), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_management_practices",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1776), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1726), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1791), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.business_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1818), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1962), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology.civil_services",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology.construction",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology.woodworking",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.computer_applications_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2052), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.consumer_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2157), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.dance_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1883), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.design",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1896), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.dramatic_arts",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1910), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.economics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1870), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1975), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology.digital_systems",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology.electronics",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology.power_systems",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.engineering_graphics_and_design",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1950), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.geography",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2118), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.history",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2131), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.hospitality_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2169), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.information_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2065), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8801), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8718), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8818), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8846), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8832), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8860), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.french.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9331), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8887), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8873), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8901), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8927), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8914), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9009), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9038), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9025), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9051), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9289), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga First Additional Language", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9267), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga Home Language", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9303), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Xitsonga Second Additional Language", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.mandarin.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9344), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9317), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9077), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9064), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9091), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9117), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9104), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9131), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9166), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9152), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9179), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9205), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9192), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9217), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9241), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9229), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9254), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.life_orientation",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8651), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.life_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2078), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mathematical_literacy",
                columns: new[] { "ApprovedForSelection", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8682), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mathematics",
                columns: new[] { "ApprovedForSelection", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8667), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1987), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology.automotive",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology.fitting_and_machining",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology.welding_and_metalwork",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.music",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1923), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.physical_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2091), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.religion_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2144), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.technical_mathematics",
                columns: new[] { "ApprovedForSelection", "Category", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "Technical Mathematics", "PROVISIONAL_COMPULSORY_CHOICE_CANDIDATE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8696), "2026.NSC.1", "fet_mathematics_choice", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.tourism",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2182), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.visual_arts",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(1936), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.accounting",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4394), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_management_practices",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4366), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4351), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4380), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.business_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4409), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4514), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology.civil_services",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology.construction",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology.woodworking",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.computer_applications_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4623), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.consumer_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4798), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.dance_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4435), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.design",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4449), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.dramatic_arts",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4462), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.economics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4422), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4537), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology.digital_systems",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology.electronics",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology.power_systems",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.engineering_graphics_and_design",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4501), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.geography",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4760), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.history",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4773), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.hospitality_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4811), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.information_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4703), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3546), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3526), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3561), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3608), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3594), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3621), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.french.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4077), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3649), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3636), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3672), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3713), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3691), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3727), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3749), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3739), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3759), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4034), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga First Additional Language", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4021), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga Home Language", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4047), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Xitsonga Second Additional Language", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.mandarin.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4090), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4063), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3783), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3770), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3796), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3823), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3809), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3866), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3893), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3880), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3906), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3947), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3918), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3959), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3986), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3972), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4000), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.life_orientation",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3383), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.life_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4717), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mathematical_literacy",
                columns: new[] { "ApprovedForSelection", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3421), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mathematics",
                columns: new[] { "ApprovedForSelection", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3405), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4551), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology.automotive",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology.fitting_and_machining",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology.welding_and_metalwork",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.music",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4475), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.physical_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4731), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.religion_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4786), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.technical_mathematics",
                columns: new[] { "ApprovedForSelection", "Category", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "Technical Mathematics", "PROVISIONAL_COMPULSORY_CHOICE_CANDIDATE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(3438), "2026.NSC.1", "fet_mathematics_choice", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.tourism",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4824), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.visual_arts",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4488), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.accounting",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6559), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_management_practices",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6532), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6515), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6546), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.business_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6768), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6896), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology.civil_services",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology.construction",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology.woodworking",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.computer_applications_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(7325), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.consumer_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8963), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.dance_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6799), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.design",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6813), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.dramatic_arts",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6829), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.economics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6786), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6922), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology.digital_systems",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology.electronics",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology.power_systems",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.engineering_graphics_and_design",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6882), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.geography",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8913), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.history",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8935), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.hospitality_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8977), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.information_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(7906), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5278), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5261), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5301), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5332), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5318), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5345), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.french.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5986), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5388), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5359), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5402), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5496), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5415), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5510), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5535), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5522), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5547), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5930), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga First Additional Language", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5917), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga Home Language", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5958), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Xitsonga Second Additional Language", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.mandarin.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6002), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5973), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5589), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5571), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5602), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5628), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5615), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5709), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5735), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5721), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5761), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5784), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5772), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5795), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5820), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5807), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5834), "2026.NSC.1", "fet_second_additional_language", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.life_orientation",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5043), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.life_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8405), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mathematical_literacy",
                columns: new[] { "ApprovedForSelection", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5073), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mathematics",
                columns: new[] { "ApprovedForSelection", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5058), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6935), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology.automotive",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology.fitting_and_machining",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology.welding_and_metalwork",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.music",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6855), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.physical_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8437), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.religion_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8950), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.technical_mathematics",
                columns: new[] { "ApprovedForSelection", "Category", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "Technical Mathematics", "PROVISIONAL_COMPULSORY_CHOICE_CANDIDATE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(5087), "2026.NSC.1", "fet_mathematics_choice", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.tourism",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8991), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.visual_arts",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "ELECTIVE", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6868), "2026.NSC.1", "South African Department of Basic Education", "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4849), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4729), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4879), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4866), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4922), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4903), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4953), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4940), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4977), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(4964), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5155), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga First Additional Language", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5142), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga Home Language", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5168), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5018), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5005), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5046), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5031), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5070), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5059), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5094), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5081), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5121), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 702, DateTimeKind.Utc).AddTicks(5107), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 701, DateTimeKind.Utc).AddTicks(654), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills.creative_arts",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills.personal_and_social_wellbeing",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills.physical_education",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.mathematics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 700, DateTimeKind.Utc).AddTicks(3427), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.natural_sciences_and_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 700, DateTimeKind.Utc).AddTicks(6162), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.social_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 700, DateTimeKind.Utc).AddTicks(6191), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5433), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5381), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5458), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5447), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5493), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5472), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5530), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5517), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5556), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5543), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5740), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga First Additional Language", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5717), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga Home Language", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5756), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5598), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5569), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5625), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5612), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5652), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5638), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5678), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5665), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5704), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5692), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5259), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills.creative_arts",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills.personal_and_social_wellbeing",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills.physical_education",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.mathematics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5158), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.natural_sciences_and_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5180), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.social_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(5193), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6208), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6185), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6248), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6236), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6274), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6261), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6299), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6288), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6325), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6310), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6494), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga First Additional Language", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6480), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga Home Language", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6507), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6351), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6338), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6388), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6374), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6415), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6402), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6441), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6428), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6467), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6454), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6158), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills.creative_arts",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills.personal_and_social_wellbeing",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills.physical_education",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.mathematics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6118), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.natural_sciences_and_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6133), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.social_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6146), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure. School subject offerings remain subject to confirmation.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.economic_and_management_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6632), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6820), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6791), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6847), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6834), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6873), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6860), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6900), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6886), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6927), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6913), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7094), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga First Additional Language", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7081), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga Home Language", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7119), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6964), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6941), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6991), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6977), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7018), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7004), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7042), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7030), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7068), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7055), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.life_orientation",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6658), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.mathematics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6578), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.natural_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6592), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.social_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6604), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.social_sciences.geography",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.social_sciences.history",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6617), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.economic_and_management_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7279), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7338), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7325), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7364), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7352), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7391), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7378), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7425), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7404), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7451), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7439), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7611), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga First Additional Language", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7597), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga Home Language", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7624), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7476), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7464), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7499), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7487), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7525), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7512), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7550), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7538), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7584), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7571), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.life_orientation",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7292), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.mathematics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7207), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.natural_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7222), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.social_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7235), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.social_sciences.geography",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.social_sciences.history",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7265), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.economic_and_management_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7981), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8140), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8027), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8169), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8155), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8195), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8182), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8222), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8209), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8248), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8235), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8473), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga First Additional Language", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8461), "2026.NSC.1", "South African Department of Basic Education", "Xitsonga Home Language", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8554), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8274), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8260), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8370), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8355), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8395), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8383), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8421), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8408), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8447), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "COMPULSORY", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8434), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.life_orientation",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7995), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.mathematics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7911), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.natural_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7925), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.social_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7947), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.social_sciences.geography",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.social_sciences.history",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "COMPONENT", "2026.CAPS.1", "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { true, "PRESCRIBED", "2026.CAPS.1", new DateOnly(2026, 1, 1), new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7970), "2026.NSC.1", "South African Department of Basic Education", "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" });

            migrationBuilder.InsertData(
                table: "curriculum_subject_records",
                columns: new[] { "SubjectId", "ApprovedForSelection", "AssessmentPathway", "CanonicalSubjectId", "Category", "Classification", "Country", "Curriculum", "CurriculumVersion", "EducationSystem", "EffectiveFrom", "EffectiveTo", "FrameworkId", "Grade", "IsSelectable", "LanguageLevel", "LastVerifiedAtUtc", "OfficialSubjectCode", "ParentSubjectId", "Phase", "PolicyVersion", "PrerequisitesJson", "SelectionGroup", "SourceAuthority", "SourceDocument", "SourceUrl", "StageId", "SubjectName", "TeachingLanguage", "VerificationNotes", "VerificationStatus" },
                values: new object[,]
                {
                    { "caps.za.grade10.civil_technology_specialisation", true, null, "caps.za.ncs.civil_technology_specialisation", "Engineering and Technology", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, null, new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2001), null, null, "FET", "2026.NSC.1", "[]", "fet_elective", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Civil Technology (Specialisation)", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.electrical_technology_specialisation", true, null, "caps.za.ncs.electrical_technology_specialisation", "Engineering and Technology", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, null, new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2024), null, null, "FET", "2026.NSC.1", "[]", "fet_elective", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Electrical Technology (Specialisation)", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.language.arabic.second_additional_language", true, null, "caps.za.ncs.language.arabic.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9365), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Arabic Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.language.german.second_additional_language", true, null, "caps.za.ncs.language.german.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9379), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "German Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.language.gujarati.second_additional_language", true, null, "caps.za.ncs.language.gujarati.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9392), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Gujarati Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.language.hebrew.second_additional_language", true, null, "caps.za.ncs.language.hebrew.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9405), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Hebrew Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.language.hindi.second_additional_language", true, null, "caps.za.ncs.language.hindi.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9426), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Hindi Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.language.italian.second_additional_language", true, null, "caps.za.ncs.language.italian.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9440), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Italian Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.language.latin.second_additional_language", true, null, "caps.za.ncs.language.latin.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9453), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Latin Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.language.modern_greek.second_additional_language", true, null, "caps.za.ncs.language.modern_greek.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9467), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Modern Greek Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.language.portuguese.second_additional_language", true, null, "caps.za.ncs.language.portuguese.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9479), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Portuguese Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.language.serbian.second_additional_language", true, null, "caps.za.ncs.language.serbian.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9491), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Serbian Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.language.spanish.second_additional_language", true, null, "caps.za.ncs.language.spanish.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9503), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Spanish Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.language.tamil.second_additional_language", true, null, "caps.za.ncs.language.tamil.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9516), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Tamil Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.language.telugu.second_additional_language", true, null, "caps.za.ncs.language.telugu.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9529), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Telugu Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.language.urdu.second_additional_language", true, null, "caps.za.ncs.language.urdu.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(9542), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Urdu Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.mechanical_technology_specialisation", true, null, "caps.za.ncs.mechanical_technology_specialisation", "Engineering and Technology", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, null, new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2038), null, null, "FET", "2026.NSC.1", "[]", "fet_elective", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Mechanical Technology (Specialisation)", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade10.technical_science", true, null, "caps.za.ncs.technical_science", "Natural and Life Sciences", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 10, true, null, new DateTime(2026, 12, 28, 7, 38, 30, 705, DateTimeKind.Utc).AddTicks(2104), null, null, "FET", "2026.NSC.1", "[]", "fet_elective", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Technical Science", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.civil_technology_specialisation", true, null, "caps.za.ncs.civil_technology_specialisation", "Engineering and Technology", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, null, new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4565), null, null, "FET", "2026.NSC.1", "[]", "fet_elective", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Civil Technology (Specialisation)", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.electrical_technology_specialisation", true, null, "caps.za.ncs.electrical_technology_specialisation", "Engineering and Technology", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, null, new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4579), null, null, "FET", "2026.NSC.1", "[]", "fet_elective", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Electrical Technology (Specialisation)", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.language.arabic.second_additional_language", true, null, "caps.za.ncs.language.arabic.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4111), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Arabic Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.language.german.second_additional_language", true, null, "caps.za.ncs.language.german.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4125), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "German Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.language.gujarati.second_additional_language", true, null, "caps.za.ncs.language.gujarati.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4138), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Gujarati Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.language.hebrew.second_additional_language", true, null, "caps.za.ncs.language.hebrew.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4163), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Hebrew Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.language.hindi.second_additional_language", true, null, "caps.za.ncs.language.hindi.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4177), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Hindi Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.language.italian.second_additional_language", true, null, "caps.za.ncs.language.italian.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4190), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Italian Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.language.latin.second_additional_language", true, null, "caps.za.ncs.language.latin.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4203), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Latin Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.language.modern_greek.second_additional_language", true, null, "caps.za.ncs.language.modern_greek.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4216), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Modern Greek Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.language.portuguese.second_additional_language", true, null, "caps.za.ncs.language.portuguese.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4230), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Portuguese Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.language.serbian.second_additional_language", true, null, "caps.za.ncs.language.serbian.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4242), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Serbian Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.language.spanish.second_additional_language", true, null, "caps.za.ncs.language.spanish.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4256), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Spanish Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.language.tamil.second_additional_language", true, null, "caps.za.ncs.language.tamil.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4269), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Tamil Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.language.telugu.second_additional_language", true, null, "caps.za.ncs.language.telugu.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4283), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Telugu Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.language.urdu.second_additional_language", true, null, "caps.za.ncs.language.urdu.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4305), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Urdu Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.mechanical_technology_specialisation", true, null, "caps.za.ncs.mechanical_technology_specialisation", "Engineering and Technology", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, null, new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4592), null, null, "FET", "2026.NSC.1", "[]", "fet_elective", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Mechanical Technology (Specialisation)", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade11.technical_science", true, null, "caps.za.ncs.technical_science", "Natural and Life Sciences", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 11, true, null, new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(4745), null, null, "FET", "2026.NSC.1", "[]", "fet_elective", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Technical Science", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.civil_technology_specialisation", true, null, "caps.za.ncs.civil_technology_specialisation", "Engineering and Technology", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, null, new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6949), null, null, "FET", "2026.NSC.1", "[]", "fet_elective", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Civil Technology (Specialisation)", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.electrical_technology_specialisation", true, null, "caps.za.ncs.electrical_technology_specialisation", "Engineering and Technology", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, null, new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(7236), null, null, "FET", "2026.NSC.1", "[]", "fet_elective", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Electrical Technology (Specialisation)", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.language.arabic.second_additional_language", true, null, "caps.za.ncs.language.arabic.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6031), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Arabic Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.language.german.second_additional_language", true, null, "caps.za.ncs.language.german.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6046), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "German Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.language.gujarati.second_additional_language", true, null, "caps.za.ncs.language.gujarati.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6059), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Gujarati Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.language.hebrew.second_additional_language", true, null, "caps.za.ncs.language.hebrew.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6119), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Hebrew Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.language.hindi.second_additional_language", true, null, "caps.za.ncs.language.hindi.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6133), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Hindi Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.language.italian.second_additional_language", true, null, "caps.za.ncs.language.italian.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6146), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Italian Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.language.latin.second_additional_language", true, null, "caps.za.ncs.language.latin.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6159), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Latin Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.language.modern_greek.second_additional_language", true, null, "caps.za.ncs.language.modern_greek.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6189), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Modern Greek Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.language.portuguese.second_additional_language", true, null, "caps.za.ncs.language.portuguese.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6377), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Portuguese Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.language.serbian.second_additional_language", true, null, "caps.za.ncs.language.serbian.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6392), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Serbian Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.language.spanish.second_additional_language", true, null, "caps.za.ncs.language.spanish.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6406), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Spanish Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.language.tamil.second_additional_language", true, null, "caps.za.ncs.language.tamil.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6419), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Tamil Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.language.telugu.second_additional_language", true, null, "caps.za.ncs.language.telugu.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6447), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Telugu Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.language.urdu.second_additional_language", true, null, "caps.za.ncs.language.urdu.second_additional_language", "Language", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, "Second Additional Language", new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(6461), null, null, "FET", "2026.NSC.1", "[]", "fet_second_additional_language", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Urdu Second Additional Language", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.mechanical_technology_specialisation", true, null, "caps.za.ncs.mechanical_technology_specialisation", "Engineering and Technology", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, null, new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(7310), null, null, "FET", "2026.NSC.1", "[]", "fet_elective", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Mechanical Technology (Specialisation)", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade12.technical_science", true, null, "caps.za.ncs.technical_science", "Natural and Life Sciences", "ELECTIVE", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 12, true, null, new DateTime(2026, 12, 28, 7, 38, 30, 709, DateTimeKind.Utc).AddTicks(8592), null, null, "FET", "2026.NSC.1", "[]", "fet_elective", "South African Department of Basic Education", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Technical Science", null, "Approved for NSC programme subject selection. The school must verify that it offers the chosen elective combination.", "APPROVED_FOR_USE" },
                    { "caps.za.grade7.arts_and_culture", true, null, "caps.za.ncs.arts_and_culture", "Arts and Culture", "PRESCRIBED", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 7, true, null, new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(6672), null, null, "Senior", "2026.NSC.1", "[]", "senior_core", "South African Department of Basic Education", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade7", "Arts and Culture", null, "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" },
                    { "caps.za.grade8.arts_and_culture", true, null, "caps.za.ncs.arts_and_culture", "Arts and Culture", "PRESCRIBED", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 8, true, null, new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(7304), null, null, "Senior", "2026.NSC.1", "[]", "senior_core", "South African Department of Basic Education", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade8", "Arts and Culture", null, "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" },
                    { "caps.za.grade9.arts_and_culture", true, null, "caps.za.ncs.arts_and_culture", "Arts and Culture", "PRESCRIBED", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", new DateOnly(2026, 1, 1), null, "za.caps", 9, true, null, new DateTime(2026, 12, 28, 7, 38, 30, 703, DateTimeKind.Utc).AddTicks(8008), null, null, "Senior", "2026.NSC.1", "[]", "senior_core", "South African Department of Basic Education", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade9", "Arts and Culture", null, "Approved for grade-based subject selection from the supplied CAPS structure.", "APPROVED_FOR_USE" },
                    { "caps.za.grade7.arts_and_culture.dance", false, null, "caps.za.ncs.learning_area.dance", "Learning Area", "COMPONENT", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 7, false, null, null, null, "caps.za.grade7.arts_and_culture", "Senior", "2026.NSC.1", "[]", "", "South African Department of Basic Education", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade7", "Dance", null, "Approved for grade-based subject selection from the supplied CAPS structure.", "PENDING_VERIFICATION" },
                    { "caps.za.grade7.arts_and_culture.drama", false, null, "caps.za.ncs.learning_area.drama", "Learning Area", "COMPONENT", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 7, false, null, null, null, "caps.za.grade7.arts_and_culture", "Senior", "2026.NSC.1", "[]", "", "South African Department of Basic Education", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade7", "Drama", null, "Approved for grade-based subject selection from the supplied CAPS structure.", "PENDING_VERIFICATION" },
                    { "caps.za.grade7.arts_and_culture.music", false, null, "caps.za.ncs.learning_area.music", "Learning Area", "COMPONENT", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 7, false, null, null, null, "caps.za.grade7.arts_and_culture", "Senior", "2026.NSC.1", "[]", "", "South African Department of Basic Education", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade7", "Music", null, "Approved for grade-based subject selection from the supplied CAPS structure.", "PENDING_VERIFICATION" },
                    { "caps.za.grade7.arts_and_culture.visual_arts", false, null, "caps.za.ncs.learning_area.visual_arts", "Learning Area", "COMPONENT", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 7, false, null, null, null, "caps.za.grade7.arts_and_culture", "Senior", "2026.NSC.1", "[]", "", "South African Department of Basic Education", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade7", "Visual Arts", null, "Approved for grade-based subject selection from the supplied CAPS structure.", "PENDING_VERIFICATION" },
                    { "caps.za.grade8.arts_and_culture.dance", false, null, "caps.za.ncs.learning_area.dance", "Learning Area", "COMPONENT", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 8, false, null, null, null, "caps.za.grade8.arts_and_culture", "Senior", "2026.NSC.1", "[]", "", "South African Department of Basic Education", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade8", "Dance", null, "Approved for grade-based subject selection from the supplied CAPS structure.", "PENDING_VERIFICATION" },
                    { "caps.za.grade8.arts_and_culture.drama", false, null, "caps.za.ncs.learning_area.drama", "Learning Area", "COMPONENT", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 8, false, null, null, null, "caps.za.grade8.arts_and_culture", "Senior", "2026.NSC.1", "[]", "", "South African Department of Basic Education", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade8", "Drama", null, "Approved for grade-based subject selection from the supplied CAPS structure.", "PENDING_VERIFICATION" },
                    { "caps.za.grade8.arts_and_culture.music", false, null, "caps.za.ncs.learning_area.music", "Learning Area", "COMPONENT", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 8, false, null, null, null, "caps.za.grade8.arts_and_culture", "Senior", "2026.NSC.1", "[]", "", "South African Department of Basic Education", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade8", "Music", null, "Approved for grade-based subject selection from the supplied CAPS structure.", "PENDING_VERIFICATION" },
                    { "caps.za.grade8.arts_and_culture.visual_arts", false, null, "caps.za.ncs.learning_area.visual_arts", "Learning Area", "COMPONENT", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 8, false, null, null, null, "caps.za.grade8.arts_and_culture", "Senior", "2026.NSC.1", "[]", "", "South African Department of Basic Education", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade8", "Visual Arts", null, "Approved for grade-based subject selection from the supplied CAPS structure.", "PENDING_VERIFICATION" },
                    { "caps.za.grade9.arts_and_culture.dance", false, null, "caps.za.ncs.learning_area.dance", "Learning Area", "COMPONENT", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 9, false, null, null, null, "caps.za.grade9.arts_and_culture", "Senior", "2026.NSC.1", "[]", "", "South African Department of Basic Education", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade9", "Dance", null, "Approved for grade-based subject selection from the supplied CAPS structure.", "PENDING_VERIFICATION" },
                    { "caps.za.grade9.arts_and_culture.drama", false, null, "caps.za.ncs.learning_area.drama", "Learning Area", "COMPONENT", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 9, false, null, null, null, "caps.za.grade9.arts_and_culture", "Senior", "2026.NSC.1", "[]", "", "South African Department of Basic Education", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade9", "Drama", null, "Approved for grade-based subject selection from the supplied CAPS structure.", "PENDING_VERIFICATION" },
                    { "caps.za.grade9.arts_and_culture.music", false, null, "caps.za.ncs.learning_area.music", "Learning Area", "COMPONENT", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 9, false, null, null, null, "caps.za.grade9.arts_and_culture", "Senior", "2026.NSC.1", "[]", "", "South African Department of Basic Education", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade9", "Music", null, "Approved for grade-based subject selection from the supplied CAPS structure.", "PENDING_VERIFICATION" },
                    { "caps.za.grade9.arts_and_culture.visual_arts", false, null, "caps.za.ncs.learning_area.visual_arts", "Learning Area", "COMPONENT", "South Africa", "CAPS", "2026.CAPS.1", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 9, false, null, null, null, "caps.za.grade9.arts_and_culture", "Senior", "2026.NSC.1", "[]", "", "South African Department of Basic Education", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade9", "Visual Arts", null, "Approved for grade-based subject selection from the supplied CAPS structure.", "PENDING_VERIFICATION" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology_specialisation");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology_specialisation");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.arabic.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.german.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.gujarati.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.hebrew.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.hindi.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.italian.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.latin.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.modern_greek.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.portuguese.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.serbian.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.spanish.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tamil.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.telugu.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.urdu.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology_specialisation");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.technical_science");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology_specialisation");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology_specialisation");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.arabic.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.german.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.gujarati.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.hebrew.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.hindi.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.italian.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.latin.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.modern_greek.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.portuguese.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.serbian.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.spanish.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tamil.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.telugu.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.urdu.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology_specialisation");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.technical_science");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology_specialisation");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology_specialisation");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.arabic.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.german.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.gujarati.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.hebrew.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.hindi.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.italian.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.latin.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.modern_greek.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.portuguese.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.serbian.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.spanish.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tamil.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.telugu.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.urdu.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology_specialisation");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.technical_science");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.arts_and_culture.dance");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.arts_and_culture.drama");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.arts_and_culture.music");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.arts_and_culture.visual_arts");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.arts_and_culture.dance");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.arts_and_culture.drama");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.arts_and_culture.music");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.arts_and_culture.visual_arts");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.arts_and_culture.dance");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.arts_and_culture.drama");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.arts_and_culture.music");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.arts_and_culture.visual_arts");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.civil_technology_specialisation");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.electrical_technology_specialisation");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.arabic.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.german.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.gujarati.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.hebrew.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.hindi.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.italian.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.latin.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.modern_greek.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.portuguese.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.serbian.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.spanish.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.tamil.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.telugu.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.urdu.second_additional_language");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.mechanical_technology_specialisation");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.technical_science");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.arts_and_culture");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.arts_and_culture");

            migrationBuilder.DeleteData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.arts_and_culture");

            migrationBuilder.DeleteData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.arts_and_culture");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.accounting",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.agricultural_management_practices",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.agricultural_sciences",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.agricultural_technology",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.business_studies",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.civil_technology",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.computer_applications_technology",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.consumer_studies",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.dance_studies",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.design",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.dramatic_arts",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.economic_and_management_sciences",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.economics",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.electrical_technology",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.engineering_graphics_and_design",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.geography",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.history",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.hospitality_studies",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.information_technology",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.afrikaans.first_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.afrikaans.home_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.afrikaans.second_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.english.first_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.english.home_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.english.second_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.french.second_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isindebele.first_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isindebele.home_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isindebele.second_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isixhosa.first_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isixhosa.home_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isixhosa.second_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isizulu.first_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isizulu.home_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.isizulu.second_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.itsonga.first_additional_language",
                columns: new[] { "DisplayName", "VerificationStatus" },
                values: new object[] { "itsonga First Additional Language", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.itsonga.home_language",
                columns: new[] { "DisplayName", "VerificationStatus" },
                values: new object[] { "itsonga Home Language", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.itsonga.second_additional_language",
                columns: new[] { "DisplayName", "VerificationStatus" },
                values: new object[] { "itsonga Second Additional Language", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.mandarin.second_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.sasl.home_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.sepedi.first_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.sepedi.home_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.sepedi.second_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.sesotho.first_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.sesotho.home_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.sesotho.second_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.setswana.first_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.setswana.home_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.setswana.second_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.siswati.first_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.siswati.home_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.siswati.second_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.tshivenda.first_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.tshivenda.home_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.language.tshivenda.second_additional_language",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.life_orientation",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.life_sciences",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.life_skills",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.mathematical_literacy",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.mathematics",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.mechanical_technology",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.music",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.natural_sciences",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.natural_sciences_and_technology",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.physical_sciences",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.religion_studies",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.social_sciences",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.technical_mathematics",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.technology",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.tourism",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.UpdateData(
                table: "curriculum_canonical_subjects",
                keyColumn: "CanonicalSubjectId",
                keyValue: "caps.za.ncs.visual_arts",
                column: "VerificationStatus",
                value: "PENDING_VERIFICATION");

            migrationBuilder.InsertData(
                table: "curriculum_canonical_subjects",
                columns: new[] { "CanonicalSubjectId", "ApprovedForCrossFrameworkEquivalence", "Description", "DisplayName", "VerificationStatus" },
                values: new object[,]
                {
                    { "caps.za.ncs.creative_arts", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Creative Arts", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.marine_sciences", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Marine Sciences", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.sport_and_exercise_science", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Sport and Exercise Science", "PENDING_VERIFICATION" },
                    { "caps.za.ncs.technical_sciences", false, "Canonical identifier scoped to the source curriculum record. Cross-framework academic equivalence is not implied.", "Technical Sciences", "PENDING_VERIFICATION" }
                });

            migrationBuilder.UpdateData(
                table: "curriculum_frameworks",
                keyColumn: "FrameworkId",
                keyValue: "za.caps",
                columns: new[] { "ApprovedForEnrollment", "CurriculumVersion", "EffectiveFrom", "SourceDocument", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "UNVERIFIED", null, "CAPS for Senior Phase (Grades 7-9); subject-specific curriculum documents still require review", "The official DBE landing page identifies the NCS/CAPS policy. Subject records remain pending until each applicable subject document, version, grade mapping, assessment rule and effective date is reviewed and approved.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.fet.nsc-subject-combinations",
                columns: new[] { "ApprovedForUse", "CurriculumVersion", "EffectiveFrom", "IsActive", "LastVerifiedAtUtc", "PolicyVersion", "RuleDefinitionJson", "RuleType", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "UNVERIFIED", null, false, null, "UNVERIFIED", "{}", "UNVERIFIED_POLICY_PLACEHOLDER", "South African Department of Basic Education (candidate source)", "Verify NSC compulsory-subject rules, Group A/Group B combinations, prerequisites, technical pathways, and subject-change policy. None are encoded or active.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.intermediate.selection-structure",
                columns: new[] { "ApprovedForUse", "CurriculumVersion", "EffectiveFrom", "IsActive", "LastVerifiedAtUtc", "PolicyVersion", "RuleDefinitionJson", "RuleType", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "UNVERIFIED", null, false, null, "UNVERIFIED", "{}", "UNVERIFIED_POLICY_PLACEHOLDER", "South African Department of Basic Education (candidate source)", "Verify required subject structure, language pathways, and any approved additional options. No selection rule is active.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_policy_rules",
                keyColumn: "RuleId",
                keyValue: "caps.za.senior.selection-structure",
                columns: new[] { "ApprovedForUse", "CurriculumVersion", "EffectiveFrom", "IsActive", "LastVerifiedAtUtc", "PolicyVersion", "RuleDefinitionJson", "RuleType", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "UNVERIFIED", null, false, null, "UNVERIFIED", "{}", "UNVERIFIED_POLICY_PLACEHOLDER", "South African Department of Basic Education (candidate source)", "Verify the nine prescribed subject areas, language pathways, and approved additional or vocational options. No selection rule is active.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade10",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { false, null, "Further Education and Training CAPS landing page; grade mapping still requires document review", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade11",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { false, null, "Further Education and Training CAPS landing page; grade mapping still requires document review", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade12",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { false, null, "Further Education and Training CAPS landing page; grade mapping still requires document review", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade4",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { false, null, "Intermediate Phase CAPS landing page; grade mapping still requires document review", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade5",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { false, null, "Intermediate Phase CAPS landing page; grade mapping still requires document review", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade6",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { false, null, "Intermediate Phase CAPS landing page; grade mapping still requires document review", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade7",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { false, null, "Senior Phase CAPS landing page; grade mapping still requires document review", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade8",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { false, null, "Senior Phase CAPS landing page; grade mapping still requires document review", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_stages",
                keyColumn: "StageId",
                keyValue: "za.caps.grade9",
                columns: new[] { "ApprovedForEnrollment", "EffectiveFrom", "SourceDocument", "VerificationStatus" },
                values: new object[] { false, null, "Senior Phase CAPS landing page; grade mapping still requires document review", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.accounting",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_management_practices",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.agricultural_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.business_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology.civil_services",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology.construction",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.civil_technology.woodworking",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.computer_applications_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.consumer_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.dance_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.design",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.dramatic_arts",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.economics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology.digital_systems",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology.electronics",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.electrical_technology.power_systems",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.engineering_graphics_and_design",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.geography",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.history",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.hospitality_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.information_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.afrikaans.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.english.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.french.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isindebele.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isixhosa.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.isizulu.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga First Additional Language", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga Home Language", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.itsonga.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "itsonga Second Additional Language", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.mandarin.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sepedi.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.sesotho.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.setswana.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.siswati.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.language.tshivenda.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.life_orientation",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.life_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mathematical_literacy",
                columns: new[] { "ApprovedForSelection", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mathematics",
                columns: new[] { "ApprovedForSelection", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology.automotive",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology.fitting_and_machining",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.mechanical_technology.welding_and_metalwork",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.music",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.physical_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.religion_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.technical_mathematics",
                columns: new[] { "ApprovedForSelection", "Category", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "Mathematics", "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.tourism",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade10.visual_arts",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.accounting",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_management_practices",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.agricultural_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.business_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology.civil_services",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology.construction",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.civil_technology.woodworking",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.computer_applications_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.consumer_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.dance_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.design",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.dramatic_arts",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.economics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology.digital_systems",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology.electronics",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.electrical_technology.power_systems",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.engineering_graphics_and_design",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.geography",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.history",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.hospitality_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.information_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.afrikaans.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.english.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.french.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isindebele.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isixhosa.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.isizulu.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga First Additional Language", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga Home Language", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.itsonga.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "itsonga Second Additional Language", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.mandarin.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sepedi.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.sesotho.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.setswana.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.siswati.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.language.tshivenda.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.life_orientation",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.life_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mathematical_literacy",
                columns: new[] { "ApprovedForSelection", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mathematics",
                columns: new[] { "ApprovedForSelection", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology.automotive",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology.fitting_and_machining",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.mechanical_technology.welding_and_metalwork",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.music",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.physical_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.religion_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.technical_mathematics",
                columns: new[] { "ApprovedForSelection", "Category", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "Mathematics", "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.tourism",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade11.visual_arts",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.accounting",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_management_practices",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.agricultural_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.business_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology.civil_services",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology.construction",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.civil_technology.woodworking",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.computer_applications_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.consumer_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.dance_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.design",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.dramatic_arts",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.economics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology.digital_systems",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology.electronics",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.electrical_technology.power_systems",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.engineering_graphics_and_design",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.geography",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.history",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.hospitality_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.information_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.afrikaans.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.english.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.french.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isindebele.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isixhosa.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.isizulu.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga First Additional Language", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga Home Language", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.itsonga.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "itsonga Second Additional Language", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.mandarin.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sepedi.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.sesotho.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.setswana.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.siswati.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.language.tshivenda.second_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.life_orientation",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.life_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mathematical_literacy",
                columns: new[] { "ApprovedForSelection", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mathematics",
                columns: new[] { "ApprovedForSelection", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology.automotive",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology.fitting_and_machining",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.mechanical_technology.welding_and_metalwork",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.music",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.physical_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.religion_studies",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.technical_mathematics",
                columns: new[] { "ApprovedForSelection", "Category", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SelectionGroup", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "Mathematics", "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "fet_elective", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.tourism",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade12.visual_arts",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_ELECTIVE_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga First Additional Language", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga Home Language", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills.creative_arts",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills.personal_and_social_wellbeing",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.life_skills.physical_education",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.mathematics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.natural_sciences_and_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade4.social_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga First Additional Language", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga Home Language", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills.creative_arts",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills.personal_and_social_wellbeing",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.life_skills.physical_education",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.mathematics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.natural_sciences_and_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade5.social_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga First Additional Language", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga Home Language", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills.creative_arts",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills.personal_and_social_wellbeing",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.life_skills.physical_education",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.mathematics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.natural_sciences_and_technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade6.social_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.economic_and_management_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga First Additional Language", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga Home Language", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.life_orientation",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.mathematics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.natural_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.social_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.social_sciences.geography",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.social_sciences.history",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade7.technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.economic_and_management_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga First Additional Language", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga Home Language", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.life_orientation",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.mathematics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.natural_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.social_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.social_sciences.geography",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.social_sciences.history",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade8.technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.economic_and_management_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.afrikaans.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.afrikaans.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.english.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.english.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isindebele.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isindebele.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isixhosa.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isixhosa.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isizulu.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.isizulu.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.itsonga.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga First Additional Language", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.itsonga.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "SubjectName", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "itsonga Home Language", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sasl.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sepedi.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sepedi.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sesotho.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.sesotho.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.setswana.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.setswana.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.siswati.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.siswati.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.tshivenda.first_additional_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.language.tshivenda.home_language",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_COMPULSORY_CANDIDATE", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.life_orientation",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.mathematics",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.natural_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.social_sciences",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.social_sciences.geography",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.social_sciences.history",
                columns: new[] { "Classification", "CurriculumVersion", "PolicyVersion", "SourceAuthority", "VerificationNotes" },
                values: new object[] { "PROVISIONAL_COMPONENT", "UNVERIFIED", "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval." });

            migrationBuilder.UpdateData(
                table: "curriculum_subject_records",
                keyColumn: "SubjectId",
                keyValue: "caps.za.grade9.technology",
                columns: new[] { "ApprovedForSelection", "Classification", "CurriculumVersion", "EffectiveFrom", "LastVerifiedAtUtc", "PolicyVersion", "SourceAuthority", "VerificationNotes", "VerificationStatus" },
                values: new object[] { false, "PROVISIONAL_PRESCRIBED", "UNVERIFIED", null, null, "UNVERIFIED", "South African Department of Basic Education (candidate source)", "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" });

            migrationBuilder.InsertData(
                table: "curriculum_subject_records",
                columns: new[] { "SubjectId", "ApprovedForSelection", "AssessmentPathway", "CanonicalSubjectId", "Category", "Classification", "Country", "Curriculum", "CurriculumVersion", "EducationSystem", "EffectiveFrom", "EffectiveTo", "FrameworkId", "Grade", "IsSelectable", "LanguageLevel", "LastVerifiedAtUtc", "OfficialSubjectCode", "ParentSubjectId", "Phase", "PolicyVersion", "PrerequisitesJson", "SelectionGroup", "SourceAuthority", "SourceDocument", "SourceUrl", "StageId", "SubjectName", "TeachingLanguage", "VerificationNotes", "VerificationStatus" },
                values: new object[,]
                {
                    { "caps.za.grade10.marine_sciences", false, null, "caps.za.ncs.marine_sciences", "Natural and Life Sciences", "PROVISIONAL_ELECTIVE_CANDIDATE", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 10, true, null, null, null, null, "FET", "UNVERIFIED", "[]", "fet_elective", "South African Department of Basic Education (candidate source)", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Marine Sciences", null, "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade10.sport_and_exercise_science", false, null, "caps.za.ncs.sport_and_exercise_science", "Sport", "PROVISIONAL_ELECTIVE_CANDIDATE", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 10, true, null, null, null, null, "FET", "UNVERIFIED", "[]", "fet_elective", "South African Department of Basic Education (candidate source)", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Sport and Exercise Science", null, "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade10.technical_sciences", false, null, "caps.za.ncs.technical_sciences", "Natural and Life Sciences", "PROVISIONAL_ELECTIVE_CANDIDATE", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 10, true, null, null, null, null, "FET", "UNVERIFIED", "[]", "fet_elective", "South African Department of Basic Education (candidate source)", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade10", "Technical Sciences", null, "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade11.marine_sciences", false, null, "caps.za.ncs.marine_sciences", "Natural and Life Sciences", "PROVISIONAL_ELECTIVE_CANDIDATE", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 11, true, null, null, null, null, "FET", "UNVERIFIED", "[]", "fet_elective", "South African Department of Basic Education (candidate source)", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Marine Sciences", null, "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade11.sport_and_exercise_science", false, null, "caps.za.ncs.sport_and_exercise_science", "Sport", "PROVISIONAL_ELECTIVE_CANDIDATE", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 11, true, null, null, null, null, "FET", "UNVERIFIED", "[]", "fet_elective", "South African Department of Basic Education (candidate source)", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Sport and Exercise Science", null, "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade11.technical_sciences", false, null, "caps.za.ncs.technical_sciences", "Natural and Life Sciences", "PROVISIONAL_ELECTIVE_CANDIDATE", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 11, true, null, null, null, null, "FET", "UNVERIFIED", "[]", "fet_elective", "South African Department of Basic Education (candidate source)", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade11", "Technical Sciences", null, "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade12.marine_sciences", false, null, "caps.za.ncs.marine_sciences", "Natural and Life Sciences", "PROVISIONAL_ELECTIVE_CANDIDATE", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 12, true, null, null, null, null, "FET", "UNVERIFIED", "[]", "fet_elective", "South African Department of Basic Education (candidate source)", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Marine Sciences", null, "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade12.sport_and_exercise_science", false, null, "caps.za.ncs.sport_and_exercise_science", "Sport", "PROVISIONAL_ELECTIVE_CANDIDATE", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 12, true, null, null, null, null, "FET", "UNVERIFIED", "[]", "fet_elective", "South African Department of Basic Education (candidate source)", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Sport and Exercise Science", null, "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade12.technical_sciences", false, null, "caps.za.ncs.technical_sciences", "Natural and Life Sciences", "PROVISIONAL_ELECTIVE_CANDIDATE", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 12, true, null, null, null, null, "FET", "UNVERIFIED", "[]", "fet_elective", "South African Department of Basic Education (candidate source)", "CAPS FET (Grades 10-12) landing page", "https://www.education.gov.za/Curriculum/CurriculumStatements/FET(Grades10-12).aspx", "za.caps.grade12", "Technical Sciences", null, "Provisional candidate derived from the supplied curriculum summary. Verify the exact DBE subject document, approved catalogue status, subject code, combination rules, and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade7.creative_arts", false, null, "caps.za.ncs.creative_arts", "Creative Arts", "PROVISIONAL_PRESCRIBED", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 7, true, null, null, null, null, "Senior", "UNVERIFIED", "[]", "senior_core", "South African Department of Basic Education (candidate source)", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade7", "Creative Arts", null, "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade8.creative_arts", false, null, "caps.za.ncs.creative_arts", "Creative Arts", "PROVISIONAL_PRESCRIBED", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 8, true, null, null, null, null, "Senior", "UNVERIFIED", "[]", "senior_core", "South African Department of Basic Education (candidate source)", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade8", "Creative Arts", null, "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade9.creative_arts", false, null, "caps.za.ncs.creative_arts", "Creative Arts", "PROVISIONAL_PRESCRIBED", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 9, true, null, null, null, null, "Senior", "UNVERIFIED", "[]", "senior_core", "South African Department of Basic Education (candidate source)", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade9", "Creative Arts", null, "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade7.creative_arts.dance", false, null, "caps.za.ncs.learning_area.dance", "Learning Area", "PROVISIONAL_COMPONENT", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 7, false, null, null, null, "caps.za.grade7.creative_arts", "Senior", "UNVERIFIED", "[]", "", "South African Department of Basic Education (candidate source)", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade7", "Dance", null, "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade7.creative_arts.drama", false, null, "caps.za.ncs.learning_area.drama", "Learning Area", "PROVISIONAL_COMPONENT", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 7, false, null, null, null, "caps.za.grade7.creative_arts", "Senior", "UNVERIFIED", "[]", "", "South African Department of Basic Education (candidate source)", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade7", "Drama", null, "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade7.creative_arts.music", false, null, "caps.za.ncs.learning_area.music", "Learning Area", "PROVISIONAL_COMPONENT", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 7, false, null, null, null, "caps.za.grade7.creative_arts", "Senior", "UNVERIFIED", "[]", "", "South African Department of Basic Education (candidate source)", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade7", "Music", null, "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade7.creative_arts.visual_arts", false, null, "caps.za.ncs.learning_area.visual_arts", "Learning Area", "PROVISIONAL_COMPONENT", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 7, false, null, null, null, "caps.za.grade7.creative_arts", "Senior", "UNVERIFIED", "[]", "", "South African Department of Basic Education (candidate source)", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade7", "Visual Arts", null, "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade8.creative_arts.dance", false, null, "caps.za.ncs.learning_area.dance", "Learning Area", "PROVISIONAL_COMPONENT", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 8, false, null, null, null, "caps.za.grade8.creative_arts", "Senior", "UNVERIFIED", "[]", "", "South African Department of Basic Education (candidate source)", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade8", "Dance", null, "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade8.creative_arts.drama", false, null, "caps.za.ncs.learning_area.drama", "Learning Area", "PROVISIONAL_COMPONENT", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 8, false, null, null, null, "caps.za.grade8.creative_arts", "Senior", "UNVERIFIED", "[]", "", "South African Department of Basic Education (candidate source)", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade8", "Drama", null, "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade8.creative_arts.music", false, null, "caps.za.ncs.learning_area.music", "Learning Area", "PROVISIONAL_COMPONENT", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 8, false, null, null, null, "caps.za.grade8.creative_arts", "Senior", "UNVERIFIED", "[]", "", "South African Department of Basic Education (candidate source)", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade8", "Music", null, "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade8.creative_arts.visual_arts", false, null, "caps.za.ncs.learning_area.visual_arts", "Learning Area", "PROVISIONAL_COMPONENT", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 8, false, null, null, null, "caps.za.grade8.creative_arts", "Senior", "UNVERIFIED", "[]", "", "South African Department of Basic Education (candidate source)", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade8", "Visual Arts", null, "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade9.creative_arts.dance", false, null, "caps.za.ncs.learning_area.dance", "Learning Area", "PROVISIONAL_COMPONENT", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 9, false, null, null, null, "caps.za.grade9.creative_arts", "Senior", "UNVERIFIED", "[]", "", "South African Department of Basic Education (candidate source)", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade9", "Dance", null, "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade9.creative_arts.drama", false, null, "caps.za.ncs.learning_area.drama", "Learning Area", "PROVISIONAL_COMPONENT", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 9, false, null, null, null, "caps.za.grade9.creative_arts", "Senior", "UNVERIFIED", "[]", "", "South African Department of Basic Education (candidate source)", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade9", "Drama", null, "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade9.creative_arts.music", false, null, "caps.za.ncs.learning_area.music", "Learning Area", "PROVISIONAL_COMPONENT", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 9, false, null, null, null, "caps.za.grade9.creative_arts", "Senior", "UNVERIFIED", "[]", "", "South African Department of Basic Education (candidate source)", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade9", "Music", null, "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" },
                    { "caps.za.grade9.creative_arts.visual_arts", false, null, "caps.za.ncs.learning_area.visual_arts", "Learning Area", "PROVISIONAL_COMPONENT", "South Africa", "CAPS", "UNVERIFIED", "South African National Curriculum Statement (NCS)", null, null, "za.caps", 9, false, null, null, null, "caps.za.grade9.creative_arts", "Senior", "UNVERIFIED", "[]", "", "South African Department of Basic Education (candidate source)", "CAPS Senior Phase landing page", "https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS)/CAPSSenior.aspx", "za.caps.grade9", "Visual Arts", null, "Provisional candidate derived from the supplied curriculum summary. The landing page is a source lead; verify the exact DBE subject document and effective policy before approval.", "PENDING_VERIFICATION" }
                });
        }
    }
}
