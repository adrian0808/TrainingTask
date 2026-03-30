using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deliveries.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameDeliveriesOutboxTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_OutboxMessages",
                table: "OutboxMessages");

            migrationBuilder.RenameTable(
                name: "OutboxMessages",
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_DeliveriesOutboxMessages",
                table: "DeliveriesOutboxMessages");

            migrationBuilder.RenameTable(
                name: "DeliveriesOutboxMessages",
                newName: "OutboxMessages");

            migrationBuilder.RenameIndex(
                name: "IX_DeliveriesOutboxMessages_ProcessedAt",
                table: "OutboxMessages",
                newName: "IX_OutboxMessages_ProcessedAt");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OutboxMessages",
                table: "OutboxMessages",
                column: "Id");
        }
    }
}
