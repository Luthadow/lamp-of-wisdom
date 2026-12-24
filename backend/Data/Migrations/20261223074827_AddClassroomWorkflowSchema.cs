using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LampOfWisdom.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddClassroomWorkflowSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "classroom_sessions",
                columns: table => new
                {
                    SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    TutorId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Curriculum = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CurriculumVersion = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Grade = table.Column<int>(type: "integer", nullable: false),
                    AcademicYear = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    RoomName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    StartsAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                    MaxLearners = table.Column<int>(type: "integer", nullable: false),
                    AdmittedLearnerCount = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    StartedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    EndedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Revision = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_classroom_sessions", x => x.SessionId);
                    table.CheckConstraint("ck_classroom_session_academic_year", "\"AcademicYear\" BETWEEN 2000 AND 2100");
                    table.CheckConstraint("ck_classroom_session_admitted_count", "\"AdmittedLearnerCount\" BETWEEN 0 AND \"MaxLearners\"");
                    table.CheckConstraint("ck_classroom_session_capacity", "\"MaxLearners\" BETWEEN 1 AND 400");
                    table.CheckConstraint("ck_classroom_session_duration", "\"DurationMinutes\" BETWEEN 15 AND 180");
                    table.CheckConstraint("ck_classroom_session_grade", "\"Grade\" BETWEEN 4 AND 12");
                    table.CheckConstraint("ck_classroom_session_revision", "\"Revision\" >= 1");
                    table.CheckConstraint("ck_classroom_session_status", "\"Status\" IN ('SCHEDULED', 'LIVE', 'ENDED', 'CANCELLED')");
                    table.ForeignKey(
                        name: "FK_classroom_sessions_AspNetUsers_TutorId",
                        column: x => x.TutorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_classroom_sessions_curriculum_subject_records_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "curriculum_subject_records",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tutor_learner_invitations",
                columns: table => new
                {
                    InvitationId = table.Column<Guid>(type: "uuid", nullable: false),
                    TutorId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    LearnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Curriculum = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CurriculumVersion = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Grade = table.Column<int>(type: "integer", nullable: false),
                    AcademicYear = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RespondedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Revision = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tutor_learner_invitations", x => x.InvitationId);
                    table.CheckConstraint("ck_tutor_learner_invitation_expiry", "\"ExpiresAtUtc\" > \"CreatedAtUtc\"");
                    table.CheckConstraint("ck_tutor_learner_invitation_grade", "\"Grade\" BETWEEN 4 AND 12");
                    table.CheckConstraint("ck_tutor_learner_invitation_revision", "\"Revision\" >= 1");
                    table.CheckConstraint("ck_tutor_learner_invitation_status", "\"Status\" IN ('PENDING', 'ACCEPTED', 'DECLINED', 'EXPIRED', 'REVOKED')");
                    table.ForeignKey(
                        name: "FK_tutor_learner_invitations_AspNetUsers_LearnerId",
                        column: x => x.LearnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tutor_learner_invitations_AspNetUsers_TutorId",
                        column: x => x.TutorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tutor_learner_invitations_curriculum_subject_records_Subjec~",
                        column: x => x.SubjectId,
                        principalTable: "curriculum_subject_records",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "classroom_participants",
                columns: table => new
                {
                    ParticipantId = table.Column<Guid>(type: "uuid", nullable: false),
                    SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Role = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    FirstAdmittedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    LastTokenIssuedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    TokenIssuanceCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_classroom_participants", x => x.ParticipantId);
                    table.CheckConstraint("ck_classroom_participant_role", "\"Role\" IN ('TUTOR', 'LEARNER')");
                    table.CheckConstraint("ck_classroom_participant_token_count", "\"TokenIssuanceCount\" >= 1");
                    table.ForeignKey(
                        name: "FK_classroom_participants_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_classroom_participants_classroom_sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "classroom_sessions",
                        principalColumn: "SessionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tutor_learner_assignments",
                columns: table => new
                {
                    AssignmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    InvitationId = table.Column<Guid>(type: "uuid", nullable: false),
                    TutorId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    LearnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Curriculum = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CurriculumVersion = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Grade = table.Column<int>(type: "integer", nullable: false),
                    AcademicYear = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    EffectiveAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Revision = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tutor_learner_assignments", x => x.AssignmentId);
                    table.CheckConstraint("ck_tutor_learner_assignment_expiry", "\"ExpiresAtUtc\" IS NULL OR \"ExpiresAtUtc\" > \"EffectiveAtUtc\"");
                    table.CheckConstraint("ck_tutor_learner_assignment_grade", "\"Grade\" BETWEEN 4 AND 12");
                    table.CheckConstraint("ck_tutor_learner_assignment_revision", "\"Revision\" >= 1");
                    table.CheckConstraint("ck_tutor_learner_assignment_status", "\"Status\" IN ('ACTIVE', 'SUSPENDED', 'COMPLETED', 'REVOKED')");
                    table.ForeignKey(
                        name: "FK_tutor_learner_assignments_AspNetUsers_LearnerId",
                        column: x => x.LearnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tutor_learner_assignments_AspNetUsers_TutorId",
                        column: x => x.TutorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tutor_learner_assignments_curriculum_subject_records_Subjec~",
                        column: x => x.SubjectId,
                        principalTable: "curriculum_subject_records",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tutor_learner_assignments_tutor_learner_invitations_Invitat~",
                        column: x => x.InvitationId,
                        principalTable: "tutor_learner_invitations",
                        principalColumn: "InvitationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_classroom_participants_UserId",
                table: "classroom_participants",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "ux_classroom_participant",
                table: "classroom_participants",
                columns: new[] { "SessionId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_classroom_sessions_status_start",
                table: "classroom_sessions",
                columns: new[] { "Status", "StartsAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_classroom_sessions_SubjectId",
                table: "classroom_sessions",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_classroom_sessions_TutorId",
                table: "classroom_sessions",
                column: "TutorId");

            migrationBuilder.CreateIndex(
                name: "ux_classroom_sessions_room",
                table: "classroom_sessions",
                column: "RoomName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_tutor_learner_assignments_learner",
                table: "tutor_learner_assignments",
                columns: new[] { "LearnerId", "Status", "AcademicYear" });

            migrationBuilder.CreateIndex(
                name: "IX_tutor_learner_assignments_InvitationId",
                table: "tutor_learner_assignments",
                column: "InvitationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tutor_learner_assignments_SubjectId",
                table: "tutor_learner_assignments",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "ux_tutor_learner_active_assignment",
                table: "tutor_learner_assignments",
                columns: new[] { "TutorId", "LearnerId", "SubjectId", "AcademicYear" },
                unique: true,
                filter: "\"Status\" = 'ACTIVE'");

            migrationBuilder.CreateIndex(
                name: "idx_tutor_learner_pending_invitations",
                table: "tutor_learner_invitations",
                columns: new[] { "LearnerId", "Status", "ExpiresAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_tutor_learner_invitations_SubjectId",
                table: "tutor_learner_invitations",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "ux_tutor_learner_pending_invitation",
                table: "tutor_learner_invitations",
                columns: new[] { "TutorId", "LearnerId", "SubjectId", "AcademicYear" },
                unique: true,
                filter: "\"Status\" = 'PENDING'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "classroom_participants");

            migrationBuilder.DropTable(
                name: "tutor_learner_assignments");

            migrationBuilder.DropTable(
                name: "classroom_sessions");

            migrationBuilder.DropTable(
                name: "tutor_learner_invitations");
        }
    }
}
