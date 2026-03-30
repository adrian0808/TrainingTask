using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deliveries.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Deliveries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                    DeliveryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Deliveries", x => x.Id);
                });

            // OutboxMessages może istnieć (np. utworzone wcześniej). W migracji robimy bezpieczne CREATE TABLE.
            migrationBuilder.Sql(
                """
                DO $$
                BEGIN
                  CREATE TABLE "OutboxMessages" (
                      "Id" uuid NOT NULL,
                      "EventType" character varying(512) NOT NULL,
                      "Payload" text NOT NULL,
                      "CreatedAt" timestamp with time zone NOT NULL,
                      "ProcessedAt" timestamp with time zone,
                      CONSTRAINT "PK_OutboxMessages" PRIMARY KEY ("Id")
                  );
                EXCEPTION
                  WHEN duplicate_table THEN
                    NULL;
                END $$;
                """);

            migrationBuilder.CreateTable(
                name: "DeliveryItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MaterialId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    DeliveryId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeliveryItems_Deliveries_DeliveryId",
                        column: x => x.DeliveryId,
                        principalTable: "Deliveries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryItems_DeliveryId",
                table: "DeliveryItems",
                column: "DeliveryId");

            migrationBuilder.Sql("""CREATE INDEX IF NOT EXISTS "IX_OutboxMessages_ProcessedAt" ON "OutboxMessages" ("ProcessedAt");""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeliveryItems");

            migrationBuilder.DropTable(
                name: "OutboxMessages");

            migrationBuilder.DropTable(
                name: "Deliveries");
        }
    }
}
