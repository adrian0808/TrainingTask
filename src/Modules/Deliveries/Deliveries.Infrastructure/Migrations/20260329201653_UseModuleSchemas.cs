using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deliveries.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UseModuleSchemas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_DeliveriesOutboxMessages",
                table: "DeliveriesOutboxMessages");

            migrationBuilder.EnsureSchema(
                name: "delivery");

            migrationBuilder.RenameTable(
                name: "DeliveryItems",
                newName: "DeliveryItems",
                newSchema: "delivery");

            migrationBuilder.RenameTable(
                name: "Deliveries",
                newName: "Deliveries",
                newSchema: "delivery");

            migrationBuilder.RenameTable(
                name: "DeliveriesOutboxMessages",
                newName: "OutboxMessages",
                newSchema: "delivery");

            migrationBuilder.RenameIndex(
                name: "IX_DeliveriesOutboxMessages_ProcessedAt",
                schema: "delivery",
                table: "OutboxMessages",
                newName: "IX_OutboxMessages_ProcessedAt");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OutboxMessages",
                schema: "delivery",
                table: "OutboxMessages",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_OutboxMessages",
                schema: "delivery",
                table: "OutboxMessages");

            migrationBuilder.RenameTable(
                name: "DeliveryItems",
                schema: "delivery",
                newName: "DeliveryItems");

            migrationBuilder.RenameTable(
                name: "Deliveries",
                schema: "delivery",
                newName: "Deliveries");

            migrationBuilder.RenameTable(
                name: "OutboxMessages",
                schema: "delivery",
                newName: "DeliveriesOutboxMessages");

            migrationBuilder.RenameIndex(
                name: "IX_OutboxMessages_ProcessedAt",
                table: "DeliveriesOutboxMessages",
                newName: "IX_DeliveriesOutboxMessages_ProcessedAt");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DeliveriesOutboxMessages",
                table: "DeliveriesOutboxMessages",
                column: "Id");
        }
    }
}
