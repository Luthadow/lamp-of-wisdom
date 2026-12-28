using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LampOfWisdom.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLearnerSubjectSelectionWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
        }
    }
}
