using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LampOfWisdom.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailTemplateVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TemplateVersion",
                table: "email_outbox",
                type: "integer",
                nullable: false,
                defaultValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TemplateVersion",
                table: "email_outbox");
        }
    }
}
