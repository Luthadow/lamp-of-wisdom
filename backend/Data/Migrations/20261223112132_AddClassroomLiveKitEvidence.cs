using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LampOfWisdom.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddClassroomLiveKitEvidence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RevocationReason",
                table: "classroom_participants",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "RevokedAtUtc",
                table: "classroom_participants",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "livekit_webhook_events",
                columns: table => new
                {
                    EventId = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    EventType = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    RoomName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    RoomSid = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    ParticipantIdentity = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    ParticipantSid = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    ParticipantRole = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    EventCreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ReceivedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    PayloadSha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CountsTowardAttendance = table.Column<bool>(type: "boolean", nullable: false),
                    IgnoredReason = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_livekit_webhook_events", x => x.EventId);
                    table.CheckConstraint("ck_livekit_webhook_event_type", "\"EventType\" IN ('room_started', 'room_finished', 'participant_joined', 'participant_left', 'participant_connection_aborted')");
                    table.CheckConstraint("ck_livekit_webhook_payload_hash", "length(\"PayloadSha256\") = 64");
                    table.ForeignKey(
                        name: "FK_livekit_webhook_events_classroom_sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "classroom_sessions",
                        principalColumn: "SessionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "idx_classroom_participant_revocation",
                table: "classroom_participants",
                columns: new[] { "SessionId", "RevokedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "idx_livekit_webhook_attendance",
                table: "livekit_webhook_events",
                columns: new[] { "SessionId", "ParticipantIdentity", "EventCreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "idx_livekit_webhook_session_time",
                table: "livekit_webhook_events",
                columns: new[] { "SessionId", "EventCreatedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "livekit_webhook_events");

            migrationBuilder.DropIndex(
                name: "idx_classroom_participant_revocation",
                table: "classroom_participants");

            migrationBuilder.DropColumn(
                name: "RevocationReason",
                table: "classroom_participants");

            migrationBuilder.DropColumn(
                name: "RevokedAtUtc",
                table: "classroom_participants");
        }
    }
}
