using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LampOfWisdom.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddParentLearnerLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "parent_learner_links",
                columns: table => new
                {
                    LinkId = table.Column<string>(type: "text", nullable: false),
                    ParentId = table.Column<string>(type: "text", nullable: false),
                    LearnerId = table.Column<string>(type: "text", nullable: false),
                    OtpCodeHash = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    VerifiedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RevokedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_parent_learner_links", x => x.LinkId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_parent_learner_links_LearnerId_Status",
                table: "parent_learner_links",
                columns: new[] { "LearnerId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_parent_learner_links_ParentId_Status",
                table: "parent_learner_links",
                columns: new[] { "ParentId", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "parent_learner_links");
        }
    }
}
