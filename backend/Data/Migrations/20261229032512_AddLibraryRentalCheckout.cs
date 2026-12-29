using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LampOfWisdom.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLibraryRentalCheckout : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "library_book_editions",
                columns: table => new
                {
                    BookId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    SubjectId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    EditionIdentifier = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Author = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Publisher = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false),
                    Isbn = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Language = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    AcademicYearFrom = table.Column<int>(type: "integer", nullable: false),
                    AcademicYearTo = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    CoverImageUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    PageCount = table.Column<int>(type: "integer", nullable: false),
                    PublisherLicenseReference = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    PublisherLicenseExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    SourceDocument = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    SourceUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    ContentStorageReference = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SubmittedByUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SubmittedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RightsReviewedByUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    RightsReviewedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RightsReviewNotes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_book_editions", x => x.BookId);
                    table.ForeignKey(
                        name: "FK_library_book_editions_AspNetUsers_RightsReviewedByUserId",
                        column: x => x.RightsReviewedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_library_book_editions_AspNetUsers_SubmittedByUserId",
                        column: x => x.SubmittedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_library_book_editions_curriculum_subject_records_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "curriculum_subject_records",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "library_premium_products",
                columns: table => new
                {
                    PremiumProductId = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    PriceCents = table.Column<long>(type: "bigint", nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    BillingFrequency = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    BillingDurationMonths = table.Column<int>(type: "integer", nullable: false),
                    BenefitsJson = table.Column<string>(type: "jsonb", nullable: false),
                    Terms = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    EffectiveFromUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EffectiveToUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SubmittedByUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SubmittedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ApprovedByUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    ApprovedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ReviewNotes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_premium_products", x => x.PremiumProductId);
                    table.ForeignKey(
                        name: "FK_library_premium_products_AspNetUsers_ApprovedByUserId",
                        column: x => x.ApprovedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_library_premium_products_AspNetUsers_SubmittedByUserId",
                        column: x => x.SubmittedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "library_rental_carts",
                columns: table => new
                {
                    CartId = table.Column<Guid>(type: "uuid", nullable: false),
                    LearnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_rental_carts", x => x.CartId);
                    table.ForeignKey(
                        name: "FK_library_rental_carts_AspNetUsers_LearnerId",
                        column: x => x.LearnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "library_rental_orders",
                columns: table => new
                {
                    OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    LearnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    RequestFingerprint = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    BookRentalValueCents = table.Column<long>(type: "bigint", nullable: false),
                    BookTaxIncludedCents = table.Column<long>(type: "bigint", nullable: false),
                    PremiumPriceCents = table.Column<long>(type: "bigint", nullable: false),
                    FirstPaymentAmountCents = table.Column<long>(type: "bigint", nullable: false),
                    SubsequentMonthlyAmountCents = table.Column<long>(type: "bigint", nullable: false),
                    TotalContractualAmountCents = table.Column<long>(type: "bigint", nullable: false),
                    PremiumSnapshotJson = table.Column<string>(type: "jsonb", nullable: false),
                    QuoteSnapshotJson = table.Column<string>(type: "jsonb", nullable: false),
                    PaymentScheduleJson = table.Column<string>(type: "jsonb", nullable: false),
                    AcceptedTermsVersion = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    AcceptedTermsAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_rental_orders", x => x.OrderId);
                    table.CheckConstraint("ck_library_order_amounts", "\"BookRentalValueCents\" >= 0 AND \"BookTaxIncludedCents\" >= 0 AND \"PremiumPriceCents\" >= 0 AND \"FirstPaymentAmountCents\" >= 0 AND \"SubsequentMonthlyAmountCents\" >= 0 AND \"TotalContractualAmountCents\" > 0");
                    table.ForeignKey(
                        name: "FK_library_rental_orders_AspNetUsers_LearnerId",
                        column: x => x.LearnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "library_rental_prices",
                columns: table => new
                {
                    PriceId = table.Column<Guid>(type: "uuid", nullable: false),
                    BookId = table.Column<string>(type: "character varying(180)", nullable: false),
                    RentalPriceCents = table.Column<long>(type: "bigint", nullable: false),
                    TaxIncludedCents = table.Column<long>(type: "bigint", nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    RentalDurationMonths = table.Column<int>(type: "integer", nullable: false),
                    InstallmentCount = table.Column<int>(type: "integer", nullable: false),
                    PaymentPlanEligible = table.Column<bool>(type: "boolean", nullable: false),
                    CancellationTerms = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    RefundTerms = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    EffectiveFromUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EffectiveToUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SubmittedByUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SubmittedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ApprovedByUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    ApprovedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ReviewNotes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_rental_prices", x => x.PriceId);
                    table.CheckConstraint("ck_library_price_positive", "\"RentalPriceCents\" > 0");
                    table.CheckConstraint("ck_library_price_tax", "\"TaxIncludedCents\" >= 0 AND \"TaxIncludedCents\" <= \"RentalPriceCents\"");
                    table.CheckConstraint("ck_library_price_terms", "\"RentalDurationMonths\" BETWEEN 1 AND 120 AND \"InstallmentCount\" BETWEEN 1 AND 120");
                    table.ForeignKey(
                        name: "FK_library_rental_prices_AspNetUsers_ApprovedByUserId",
                        column: x => x.ApprovedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_library_rental_prices_AspNetUsers_SubmittedByUserId",
                        column: x => x.SubmittedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_library_rental_prices_library_book_editions_BookId",
                        column: x => x.BookId,
                        principalTable: "library_book_editions",
                        principalColumn: "BookId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "library_rental_cart_items",
                columns: table => new
                {
                    CartItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    CartId = table.Column<Guid>(type: "uuid", nullable: false),
                    BookId = table.Column<string>(type: "character varying(180)", nullable: false),
                    AddedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_rental_cart_items", x => x.CartItemId);
                    table.ForeignKey(
                        name: "FK_library_rental_cart_items_library_book_editions_BookId",
                        column: x => x.BookId,
                        principalTable: "library_book_editions",
                        principalColumn: "BookId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_library_rental_cart_items_library_rental_carts_CartId",
                        column: x => x.CartId,
                        principalTable: "library_rental_carts",
                        principalColumn: "CartId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "library_payment_attempts",
                columns: table => new
                {
                    PaymentAttemptId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    AttemptNumber = table.Column<int>(type: "integer", nullable: false),
                    Provider = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    ExpectedAmountCents = table.Column<long>(type: "bigint", nullable: false),
                    ProviderReference = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CompletedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_payment_attempts", x => x.PaymentAttemptId);
                    table.ForeignKey(
                        name: "FK_library_payment_attempts_library_rental_orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "library_rental_orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "library_premium_subscriptions",
                columns: table => new
                {
                    SubscriptionId = table.Column<Guid>(type: "uuid", nullable: false),
                    LearnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    PremiumProductId = table.Column<string>(type: "character varying(120)", nullable: false),
                    RentalOrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    StartsAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_premium_subscriptions", x => x.SubscriptionId);
                    table.ForeignKey(
                        name: "FK_library_premium_subscriptions_AspNetUsers_LearnerId",
                        column: x => x.LearnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_library_premium_subscriptions_library_premium_products_Prem~",
                        column: x => x.PremiumProductId,
                        principalTable: "library_premium_products",
                        principalColumn: "PremiumProductId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_library_premium_subscriptions_library_rental_orders_RentalO~",
                        column: x => x.RentalOrderId,
                        principalTable: "library_rental_orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "library_rental_order_items",
                columns: table => new
                {
                    OrderItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    BookId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    PriceId = table.Column<Guid>(type: "uuid", nullable: false),
                    TitleSnapshot = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    EditionSnapshot = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    PublisherSnapshot = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false),
                    LicenseReferenceSnapshot = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    LicenseExpiresAtUtcSnapshot = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RentalPriceCents = table.Column<long>(type: "bigint", nullable: false),
                    TaxIncludedCents = table.Column<long>(type: "bigint", nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    RentalDurationMonths = table.Column<int>(type: "integer", nullable: false),
                    InstallmentCount = table.Column<int>(type: "integer", nullable: false),
                    CancellationTermsSnapshot = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    RefundTermsSnapshot = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_rental_order_items", x => x.OrderItemId);
                    table.ForeignKey(
                        name: "FK_library_rental_order_items_library_book_editions_BookId",
                        column: x => x.BookId,
                        principalTable: "library_book_editions",
                        principalColumn: "BookId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_library_rental_order_items_library_rental_orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "library_rental_orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_library_rental_order_items_library_rental_prices_PriceId",
                        column: x => x.PriceId,
                        principalTable: "library_rental_prices",
                        principalColumn: "PriceId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "library_payment_events",
                columns: table => new
                {
                    PaymentEventId = table.Column<Guid>(type: "uuid", nullable: false),
                    Provider = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ProviderEventId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    PaymentAttemptId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProviderStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    AmountCents = table.Column<long>(type: "bigint", nullable: false),
                    SignatureVerified = table.Column<bool>(type: "boolean", nullable: false),
                    PayloadSha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ReceivedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ProcessedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_payment_events", x => x.PaymentEventId);
                    table.ForeignKey(
                        name: "FK_library_payment_events_library_payment_attempts_PaymentAtte~",
                        column: x => x.PaymentAttemptId,
                        principalTable: "library_payment_attempts",
                        principalColumn: "PaymentAttemptId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "library_book_entitlements",
                columns: table => new
                {
                    EntitlementId = table.Column<Guid>(type: "uuid", nullable: false),
                    LearnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    BookId = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    OrderItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    StartsAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    GrantedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_book_entitlements", x => x.EntitlementId);
                    table.ForeignKey(
                        name: "FK_library_book_entitlements_AspNetUsers_LearnerId",
                        column: x => x.LearnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_library_book_entitlements_library_book_editions_BookId",
                        column: x => x.BookId,
                        principalTable: "library_book_editions",
                        principalColumn: "BookId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_library_book_entitlements_library_rental_order_items_OrderI~",
                        column: x => x.OrderItemId,
                        principalTable: "library_rental_order_items",
                        principalColumn: "OrderItemId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "library_rental_installments",
                columns: table => new
                {
                    InstallmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<int>(type: "integer", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    AmountCents = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_library_rental_installments", x => x.InstallmentId);
                    table.CheckConstraint("ck_library_installment_amount", "\"AmountCents\" >= 0");
                    table.CheckConstraint("ck_library_installment_number", "\"Number\" BETWEEN 1 AND 120");
                    table.ForeignKey(
                        name: "FK_library_rental_installments_library_rental_order_items_Orde~",
                        column: x => x.OrderItemId,
                        principalTable: "library_rental_order_items",
                        principalColumn: "OrderItemId",
                        onDelete: ReferentialAction.Cascade);
                });






































































































































































































































































































































































































































migrationBuilder.CreateIndex(
                name: "IX_library_book_editions_Isbn_EditionIdentifier",
                table: "library_book_editions",
                columns: new[] { "Isbn", "EditionIdentifier" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_library_book_editions_RightsReviewedByUserId",
                table: "library_book_editions",
                column: "RightsReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_library_book_editions_SubjectId_Status_AcademicYearFrom_Aca~",
                table: "library_book_editions",
                columns: new[] { "SubjectId", "Status", "AcademicYearFrom", "AcademicYearTo" });

            migrationBuilder.CreateIndex(
                name: "IX_library_book_editions_SubmittedByUserId",
                table: "library_book_editions",
                column: "SubmittedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_library_book_entitlements_BookId",
                table: "library_book_entitlements",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_library_book_entitlements_LearnerId_BookId_Status_ExpiresAt~",
                table: "library_book_entitlements",
                columns: new[] { "LearnerId", "BookId", "Status", "ExpiresAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_library_book_entitlements_OrderItemId",
                table: "library_book_entitlements",
                column: "OrderItemId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_library_payment_attempts_OrderId_AttemptNumber",
                table: "library_payment_attempts",
                columns: new[] { "OrderId", "AttemptNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_library_payment_attempts_ProviderReference",
                table: "library_payment_attempts",
                column: "ProviderReference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_library_payment_events_PaymentAttemptId",
                table: "library_payment_events",
                column: "PaymentAttemptId");

            migrationBuilder.CreateIndex(
                name: "IX_library_payment_events_Provider_ProviderEventId",
                table: "library_payment_events",
                columns: new[] { "Provider", "ProviderEventId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_library_premium_products_ApprovedByUserId",
                table: "library_premium_products",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_library_premium_products_Status_EffectiveFromUtc_EffectiveT~",
                table: "library_premium_products",
                columns: new[] { "Status", "EffectiveFromUtc", "EffectiveToUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_library_premium_products_SubmittedByUserId",
                table: "library_premium_products",
                column: "SubmittedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_library_premium_subscriptions_LearnerId_Status_ExpiresAtUtc",
                table: "library_premium_subscriptions",
                columns: new[] { "LearnerId", "Status", "ExpiresAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_library_premium_subscriptions_PremiumProductId",
                table: "library_premium_subscriptions",
                column: "PremiumProductId");

            migrationBuilder.CreateIndex(
                name: "IX_library_premium_subscriptions_RentalOrderId",
                table: "library_premium_subscriptions",
                column: "RentalOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_library_rental_cart_items_BookId",
                table: "library_rental_cart_items",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_library_rental_cart_items_CartId_BookId",
                table: "library_rental_cart_items",
                columns: new[] { "CartId", "BookId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_library_rental_carts_LearnerId",
                table: "library_rental_carts",
                column: "LearnerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_library_rental_installments_OrderItemId_Number",
                table: "library_rental_installments",
                columns: new[] { "OrderItemId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_library_rental_order_items_BookId",
                table: "library_rental_order_items",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_library_rental_order_items_OrderId_BookId",
                table: "library_rental_order_items",
                columns: new[] { "OrderId", "BookId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_library_rental_order_items_PriceId",
                table: "library_rental_order_items",
                column: "PriceId");

            migrationBuilder.CreateIndex(
                name: "IX_library_rental_orders_LearnerId_CreatedAtUtc",
                table: "library_rental_orders",
                columns: new[] { "LearnerId", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_library_rental_orders_LearnerId_IdempotencyKey",
                table: "library_rental_orders",
                columns: new[] { "LearnerId", "IdempotencyKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_library_rental_prices_ApprovedByUserId",
                table: "library_rental_prices",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_library_rental_prices_BookId_Status_EffectiveFromUtc_Effect~",
                table: "library_rental_prices",
                columns: new[] { "BookId", "Status", "EffectiveFromUtc", "EffectiveToUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_library_rental_prices_SubmittedByUserId",
                table: "library_rental_prices",
                column: "SubmittedByUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "library_book_entitlements");

            migrationBuilder.DropTable(
                name: "library_payment_events");

            migrationBuilder.DropTable(
                name: "library_premium_subscriptions");

            migrationBuilder.DropTable(
                name: "library_rental_cart_items");

            migrationBuilder.DropTable(
                name: "library_rental_installments");

            migrationBuilder.DropTable(
                name: "library_payment_attempts");

            migrationBuilder.DropTable(
                name: "library_premium_products");

            migrationBuilder.DropTable(
                name: "library_rental_carts");

            migrationBuilder.DropTable(
                name: "library_rental_order_items");

            migrationBuilder.DropTable(
                name: "library_rental_orders");

            migrationBuilder.DropTable(
                name: "library_rental_prices");

            migrationBuilder.DropTable(
                name: "library_book_editions");






































































































































































































































































































































































































































}
    }
}
