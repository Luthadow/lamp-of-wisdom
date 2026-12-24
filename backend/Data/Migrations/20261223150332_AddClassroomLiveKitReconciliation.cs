using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LampOfWisdom.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddClassroomLiveKitReconciliation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "TutorDisconnectedAtUtc",
                table: "classroom_sessions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastTokenExpiresAtUtc",
                table: "classroom_participants",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "classroom_room_provisionings",
                columns: table => new
                {
                    SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    MaxParticipants = table.Column<int>(type: "integer", nullable: false),
                    EmptyTimeoutSeconds = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    AttemptCount = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    NextAttemptAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    LastAttemptAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ProvisionedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RoomSid = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    LastError = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_classroom_room_provisionings", x => x.SessionId);
                    table.CheckConstraint("ck_classroom_room_provisioning_attempts", "\"AttemptCount\" >= 0");
                    table.CheckConstraint("ck_classroom_room_provisioning_capacity", "\"MaxParticipants\" BETWEEN 2 AND 401");
                    table.CheckConstraint("ck_classroom_room_provisioning_status", "\"Status\" IN ('PENDING', 'READY', 'CLEANUP_PENDING', 'CLOSED')");
                    table.ForeignKey(
                        name: "FK_classroom_room_provisionings_classroom_sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "classroom_sessions",
                        principalColumn: "SessionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "idx_classroom_room_provisionings_retry",
                table: "classroom_room_provisionings",
                columns: new[] { "Status", "NextAttemptAtUtc" });

            migrationBuilder.CreateIndex(
                name: "ux_classroom_room_provisionings_room",
                table: "classroom_room_provisionings",
                column: "RoomName",
                unique: true);

            migrationBuilder.Sql("""
                INSERT INTO classroom_room_provisionings
                    ("SessionId", "RoomName", "MaxParticipants", "EmptyTimeoutSeconds", "Status",
                     "AttemptCount", "CreatedAtUtc", "UpdatedAtUtc", "NextAttemptAtUtc",
                     "LastAttemptAtUtc", "ProvisionedAtUtc")
                SELECT "SessionId", "RoomName", "MaxLearners" + 1, 300, 'READY',
                       0, COALESCE("StartedAtUtc", "CreatedAtUtc"),
                       COALESCE("StartedAtUtc", "CreatedAtUtc"),
                       COALESCE("StartedAtUtc", "CreatedAtUtc"),
                       "StartedAtUtc", "StartedAtUtc"
                FROM classroom_sessions
                WHERE "Status" = 'LIVE'
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "classroom_room_provisionings");

            migrationBuilder.DropColumn(
                name: "TutorDisconnectedAtUtc",
                table: "classroom_sessions");

            migrationBuilder.DropColumn(
                name: "LastTokenExpiresAtUtc",
                table: "classroom_participants");
        }
    }
}
