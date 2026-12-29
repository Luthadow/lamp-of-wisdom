using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LampOfWisdom.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUnifiedCommercialCheckout : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_library_order_amounts",
                table: "library_rental_orders");

            migrationBuilder.AddColumn<long>(
                name: "ProjectedScheduleTotalCents",
                table: "library_rental_orders",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "UnifiedQuoteSnapshotJson",
                table: "library_rental_orders",
                type: "jsonb",
                nullable: false,
                defaultValueSql: "'{}'::jsonb");

            migrationBuilder.AddColumn<string>(
                name: "SelectedPackageId",
                table: "library_rental_carts",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "library_commercial_order_lines",
                columns: table => new
                {
                    OrderLineId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductType = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    ProductId = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    SubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    DisplayNameSnapshot = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    EntitlementQuantity = table.Column<int>(type: "integer", nullable: false),
                    UnitPriceCents = table.Column<long>(type: "bigint", nullable: false),
                    LineTotalCents = table.Column<long>(type: "bigint", nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    BillingType = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    DurationMinutes = table.Column<int>(type: "integer", nullable: true),
                    TermsStatusSnapshot = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ProductSnapshotJson = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_commercial_order_lines", x => x.OrderLineId);
                    table.CheckConstraint("ck_commercial_order_line_amount", "\"UnitPriceCents\" > 0 AND \"LineTotalCents\" > 0");
                    table.CheckConstraint("ck_commercial_order_line_entitlement", "\"EntitlementQuantity\" >= 0");
                    table.CheckConstraint("ck_commercial_order_line_quantity", "\"Quantity\" BETWEEN 1 AND 100");
                    table.ForeignKey(
                        name: "FK_library_commercial_order_lines_library_rental_orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "library_rental_orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "library_rental_cart_addons",
                columns: table => new
                {
                    CartAddOnId = table.Column<Guid>(type: "uuid", nullable: false),
                    CartId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    SubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_rental_cart_addons", x => x.CartAddOnId);
                    table.CheckConstraint("ck_library_cart_addon_quantity", "\"Quantity\" BETWEEN 1 AND 100");
                    table.ForeignKey(
                        name: "FK_library_rental_cart_addons_library_rental_carts_CartId",
                        column: x => x.CartId,
                        principalTable: "library_rental_carts",
                        principalColumn: "CartId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "commercial_entitlements",
                columns: table => new
                {
                    EntitlementId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderLineId = table.Column<Guid>(type: "uuid", nullable: false),
                    LearnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    EntitlementType = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ProductId = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    SubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    GrantedQuantity = table.Column<int>(type: "integer", nullable: false),
                    ConsumedQuantity = table.Column<int>(type: "integer", nullable: false),
                    StartsAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActivatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RevokedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_commercial_entitlements", x => x.EntitlementId);
                    table.CheckConstraint("ck_commercial_entitlement_quantities", "\"GrantedQuantity\" >= 0 AND \"ConsumedQuantity\" >= 0 AND \"ConsumedQuantity\" <= \"GrantedQuantity\"");
                    table.CheckConstraint("ck_commercial_entitlement_status", "\"Status\" IN ('PENDING_PAYMENT', 'ACTIVE', 'REVOKED', 'EXPIRED')");
                    table.ForeignKey(
                        name: "FK_commercial_entitlements_AspNetUsers_LearnerId",
                        column: x => x.LearnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_commercial_entitlements_library_commercial_order_lines_Orde~",
                        column: x => x.OrderLineId,
                        principalTable: "library_commercial_order_lines",
                        principalColumn: "OrderLineId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_commercial_entitlements_library_rental_orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "library_rental_orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.AddCheckConstraint(
                name: "ck_library_order_amounts",
                table: "library_rental_orders",
                sql: "\"BookRentalValueCents\" >= 0 AND \"BookTaxIncludedCents\" >= 0 AND \"PremiumPriceCents\" >= 0 AND \"FirstPaymentAmountCents\" >= 0 AND \"SubsequentMonthlyAmountCents\" >= 0 AND \"TotalContractualAmountCents\" >= 0 AND \"ProjectedScheduleTotalCents\" >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_commercial_entitlements_LearnerId_EntitlementType_Status_Ex~",
                table: "commercial_entitlements",
                columns: new[] { "LearnerId", "EntitlementType", "Status", "ExpiresAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_commercial_entitlements_OrderId",
                table: "commercial_entitlements",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_commercial_entitlements_OrderLineId",
                table: "commercial_entitlements",
                column: "OrderLineId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_library_commercial_order_lines_OrderId_ProductType_ProductI~",
                table: "library_commercial_order_lines",
                columns: new[] { "OrderId", "ProductType", "ProductId", "SubjectId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_library_rental_cart_addons_CartId_ProductId_SubjectId",
                table: "library_rental_cart_addons",
                columns: new[] { "CartId", "ProductId", "SubjectId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "commercial_entitlements");

            migrationBuilder.DropTable(
                name: "library_rental_cart_addons");

            migrationBuilder.DropTable(
                name: "library_commercial_order_lines");

            migrationBuilder.DropCheckConstraint(
                name: "ck_library_order_amounts",
                table: "library_rental_orders");

            migrationBuilder.DropColumn(
                name: "ProjectedScheduleTotalCents",
                table: "library_rental_orders");

            migrationBuilder.DropColumn(
                name: "UnifiedQuoteSnapshotJson",
                table: "library_rental_orders");

            migrationBuilder.DropColumn(
                name: "SelectedPackageId",
                table: "library_rental_carts");

            migrationBuilder.AddCheckConstraint(
                name: "ck_library_order_amounts",
                table: "library_rental_orders",
                sql: "\"BookRentalValueCents\" >= 0 AND \"BookTaxIncludedCents\" >= 0 AND \"PremiumPriceCents\" >= 0 AND \"FirstPaymentAmountCents\" >= 0 AND \"SubsequentMonthlyAmountCents\" >= 0 AND \"TotalContractualAmountCents\" > 0");
        }
    }
}
