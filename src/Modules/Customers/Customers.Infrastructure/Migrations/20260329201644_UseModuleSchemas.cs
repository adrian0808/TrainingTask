using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Customers.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UseModuleSchemas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CustomersOutboxMessages",
                table: "CustomersOutboxMessages");

            migrationBuilder.EnsureSchema(
                name: "customer");

            migrationBuilder.RenameTable(
                name: "Customers",
                newName: "Customers",
                newSchema: "customer");

            migrationBuilder.RenameTable(
                name: "CustomersOutboxMessages",
                newName: "OutboxMessages",
                newSchema: "customer");

            migrationBuilder.RenameIndex(
                name: "IX_CustomersOutboxMessages_ProcessedAt",
                schema: "customer",
                table: "OutboxMessages",
                newName: "IX_OutboxMessages_ProcessedAt");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OutboxMessages",
                schema: "customer",
                table: "OutboxMessages",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_OutboxMessages",
                schema: "customer",
                table: "OutboxMessages");

            migrationBuilder.RenameTable(
                name: "Customers",
                schema: "customer",
                newName: "Customers");

            migrationBuilder.RenameTable(
                name: "OutboxMessages",
                schema: "customer",
                newName: "CustomersOutboxMessages");

            migrationBuilder.RenameIndex(
                name: "IX_OutboxMessages_ProcessedAt",
                table: "CustomersOutboxMessages",
                newName: "IX_CustomersOutboxMessages_ProcessedAt");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CustomersOutboxMessages",
                table: "CustomersOutboxMessages",
                column: "Id");
        }
    }
}
