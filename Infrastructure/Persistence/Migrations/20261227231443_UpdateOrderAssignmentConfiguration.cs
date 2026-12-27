using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261227231443_UpdateOrderAssignmentConfiguration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_OrderAssignments_CaptainId",
            table: "OrderAssignments");

        migrationBuilder.DropIndex(
            name: "IX_OrderAssignments_OrderId",
            table: "OrderAssignments");

        migrationBuilder.CreateIndex(
            name: "IX_OrderAssignments_CaptainId",
            table: "OrderAssignments",
            column: "CaptainId",
            unique: true,
            filter: "\"Status\" IN (0, 1, 2)");

        migrationBuilder.CreateIndex(
            name: "IX_OrderAssignments_OrderId",
            table: "OrderAssignments",
            column: "OrderId",
            unique: true,
            filter: "\"Status\" IN (0, 1, 2)");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_OrderAssignments_CaptainId",
            table: "OrderAssignments");

        migrationBuilder.DropIndex(
            name: "IX_OrderAssignments_OrderId",
            table: "OrderAssignments");

        migrationBuilder.CreateIndex(
            name: "IX_OrderAssignments_CaptainId",
            table: "OrderAssignments",
            column: "CaptainId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderAssignments_OrderId",
            table: "OrderAssignments",
            column: "OrderId");
    }
}
