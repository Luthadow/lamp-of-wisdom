using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LampOfWisdom.Backend.Data.Migrations;

public partial class AddCurriculumSourceProvenance : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "EvidenceReference",
            table: "curriculum_learning_outcomes",
            type: "character varying(240)",
            maxLength: 240,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<decimal>(
            name: "ExtractionConfidence",
            table: "curriculum_learning_outcomes",
            type: "numeric(5,4)",
            precision: 5,
            scale: 4,
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "ExtractedAtUtc",
            table: "curriculum_learning_maps",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ExtractionModel",
            table: "curriculum_learning_maps",
            type: "character varying(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "ExtractionProvider",
            table: "curriculum_learning_maps",
            type: "character varying(64)",
            maxLength: 64,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "RightsBasis",
            table: "curriculum_learning_maps",
            type: "character varying(64)",
            maxLength: 64,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "SourceContentSha256",
            table: "curriculum_learning_maps",
            type: "character varying(64)",
            maxLength: 64,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "SourceDocumentVersion",
            table: "curriculum_learning_maps",
            type: "character varying(80)",
            maxLength: 80,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "AiMarkingProposalsJson",
            table: "assessment_attempts",
            type: "jsonb",
            nullable: false,
            defaultValue: "{}");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "EvidenceReference",
            table: "curriculum_learning_outcomes");

        migrationBuilder.DropColumn(
            name: "ExtractionConfidence",
            table: "curriculum_learning_outcomes");

        migrationBuilder.DropColumn(
            name: "ExtractedAtUtc",
            table: "curriculum_learning_maps");

        migrationBuilder.DropColumn(
            name: "ExtractionModel",
            table: "curriculum_learning_maps");

        migrationBuilder.DropColumn(
            name: "ExtractionProvider",
            table: "curriculum_learning_maps");

        migrationBuilder.DropColumn(
            name: "RightsBasis",
            table: "curriculum_learning_maps");

        migrationBuilder.DropColumn(
            name: "SourceContentSha256",
            table: "curriculum_learning_maps");

        migrationBuilder.DropColumn(
            name: "SourceDocumentVersion",
            table: "curriculum_learning_maps");

        migrationBuilder.DropColumn(
            name: "AiMarkingProposalsJson",
            table: "assessment_attempts");
    }
}
