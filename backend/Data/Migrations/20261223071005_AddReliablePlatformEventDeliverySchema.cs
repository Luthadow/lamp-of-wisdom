using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LampOfWisdom.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddReliablePlatformEventDeliverySchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "EventType",
                table: "platform_outbox_events",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "CorrelationId",
                table: "platform_outbox_events",
                type: "character varying(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "AggregateId",
                table: "platform_outbox_events",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "AggregateSequence",
                table: "platform_outbox_events",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CausationId",
                table: "platform_outbox_events",
                type: "character varying(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastError",
                table: "platform_outbox_events",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LeaseExpiresAtUtc",
                table: "platform_outbox_events",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LeaseOwner",
                table: "platform_outbox_events",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextAttemptAtUtc",
                table: "platform_outbox_events",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<int>(
                name: "SchemaVersion",
                table: "platform_outbox_events",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "platform_outbox_events",
                type: "character varying(24)",
                maxLength: 24,
                nullable: false,
                defaultValue: "PENDING");

            migrationBuilder.Sql("""
                UPDATE platform_outbox_events
                SET "Status" = CASE WHEN "Processed" THEN 'PROCESSED' ELSE 'PENDING' END;
                """);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeliveredAtUtc",
                table: "platform_notifications",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeliveryAttemptCount",
                table: "platform_notifications",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DeliveryStatus",
                table: "platform_notifications",
                type: "character varying(24)",
                maxLength: 24,
                nullable: false,
                defaultValue: "PENDING");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastDeliveryAttemptAtUtc",
                table: "platform_notifications",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastDeliveryError",
                table: "platform_notifications",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextDeliveryAttemptAtUtc",
                table: "platform_notifications",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProcessedAtUtc",
                table: "platform_inbox_receipts",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "idx_outbox_dispatch",
                table: "platform_outbox_events",
                columns: new[] { "Status", "EventType", "NextAttemptAtUtc", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "ux_outbox_aggregate_sequence",
                table: "platform_outbox_events",
                columns: new[] { "AggregateId", "AggregateSequence" },
                unique: true,
                filter: "\"AggregateId\" IS NOT NULL AND \"AggregateSequence\" IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "ck_outbox_aggregate_sequence",
                table: "platform_outbox_events",
                sql: "\"AggregateSequence\" IS NULL OR \"AggregateSequence\" > 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_outbox_lease_state",
                table: "platform_outbox_events",
                sql: "(\"Status\" = 'PROCESSING' AND \"LeaseOwner\" IS NOT NULL AND \"LeaseExpiresAtUtc\" IS NOT NULL) OR (\"Status\" <> 'PROCESSING' AND \"LeaseOwner\" IS NULL AND \"LeaseExpiresAtUtc\" IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_outbox_processed_status",
                table: "platform_outbox_events",
                sql: "(\"Status\" = 'PROCESSED') = \"Processed\"");

            migrationBuilder.AddCheckConstraint(
                name: "ck_outbox_retry_count",
                table: "platform_outbox_events",
                sql: "\"RetryCount\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_outbox_schema_version",
                table: "platform_outbox_events",
                sql: "\"SchemaVersion\" > 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_outbox_status",
                table: "platform_outbox_events",
                sql: "\"Status\" IN ('PENDING', 'PROCESSING', 'RETRYING', 'PROCESSED', 'DEAD_LETTERED')");

            migrationBuilder.CreateIndex(
                name: "idx_notification_delivery",
                table: "platform_notifications",
                columns: new[] { "DeliveryStatus", "NextDeliveryAttemptAtUtc" });

            migrationBuilder.AddCheckConstraint(
                name: "ck_notification_delivery_attempts",
                table: "platform_notifications",
                sql: "\"DeliveryAttemptCount\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_notification_delivery_status",
                table: "platform_notifications",
                sql: "\"DeliveryStatus\" IN ('PENDING', 'PROCESSING', 'RETRYING', 'DELIVERED', 'FAILED', 'DEAD_LETTERED')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_outbox_dispatch",
                table: "platform_outbox_events");

            migrationBuilder.DropIndex(
                name: "ux_outbox_aggregate_sequence",
                table: "platform_outbox_events");

            migrationBuilder.DropCheckConstraint(
                name: "ck_outbox_aggregate_sequence",
                table: "platform_outbox_events");

            migrationBuilder.DropCheckConstraint(
                name: "ck_outbox_lease_state",
                table: "platform_outbox_events");

            migrationBuilder.DropCheckConstraint(
                name: "ck_outbox_processed_status",
                table: "platform_outbox_events");

            migrationBuilder.DropCheckConstraint(
                name: "ck_outbox_retry_count",
                table: "platform_outbox_events");

            migrationBuilder.DropCheckConstraint(
                name: "ck_outbox_schema_version",
                table: "platform_outbox_events");

            migrationBuilder.DropCheckConstraint(
                name: "ck_outbox_status",
                table: "platform_outbox_events");

            migrationBuilder.DropIndex(
                name: "idx_notification_delivery",
                table: "platform_notifications");

            migrationBuilder.DropCheckConstraint(
                name: "ck_notification_delivery_attempts",
                table: "platform_notifications");

            migrationBuilder.DropCheckConstraint(
                name: "ck_notification_delivery_status",
                table: "platform_notifications");

            migrationBuilder.DropColumn(
                name: "AggregateId",
                table: "platform_outbox_events");

            migrationBuilder.DropColumn(
                name: "AggregateSequence",
                table: "platform_outbox_events");

            migrationBuilder.DropColumn(
                name: "CausationId",
                table: "platform_outbox_events");

            migrationBuilder.DropColumn(
                name: "LastError",
                table: "platform_outbox_events");

            migrationBuilder.DropColumn(
                name: "LeaseExpiresAtUtc",
                table: "platform_outbox_events");

            migrationBuilder.DropColumn(
                name: "LeaseOwner",
                table: "platform_outbox_events");

            migrationBuilder.DropColumn(
                name: "NextAttemptAtUtc",
                table: "platform_outbox_events");

            migrationBuilder.DropColumn(
                name: "SchemaVersion",
                table: "platform_outbox_events");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "platform_outbox_events");

            migrationBuilder.DropColumn(
                name: "DeliveredAtUtc",
                table: "platform_notifications");

            migrationBuilder.DropColumn(
                name: "DeliveryAttemptCount",
                table: "platform_notifications");

            migrationBuilder.DropColumn(
                name: "DeliveryStatus",
                table: "platform_notifications");

            migrationBuilder.DropColumn(
                name: "LastDeliveryAttemptAtUtc",
                table: "platform_notifications");

            migrationBuilder.DropColumn(
                name: "LastDeliveryError",
                table: "platform_notifications");

            migrationBuilder.DropColumn(
                name: "NextDeliveryAttemptAtUtc",
                table: "platform_notifications");

            migrationBuilder.DropColumn(
                name: "ProcessedAtUtc",
                table: "platform_inbox_receipts");

            migrationBuilder.AlterColumn<string>(
                name: "EventType",
                table: "platform_outbox_events",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "CorrelationId",
                table: "platform_outbox_events",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(128)",
                oldMaxLength: 128);
        }
    }
}
