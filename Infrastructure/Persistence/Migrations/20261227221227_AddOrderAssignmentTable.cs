using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261227221227_AddOrderAssignmentTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "OrderAssignments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                AssignedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                CaptainArrivedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                EndedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                CaptainId = table.Column<Guid>(type: "uuid", nullable: false),
                AcceptedOfferId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderAssignments", x => x.Id);
                table.ForeignKey(
                    name: "FK_OrderAssignments_Captains_CaptainId",
                    column: x => x.CaptainId,
                    principalTable: "Captains",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_OrderAssignments_OrderCaptainOffers_AcceptedOfferId",
                    column: x => x.AcceptedOfferId,
                    principalTable: "OrderCaptainOffers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_OrderAssignments_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_OrderAssignments_AcceptedOfferId",
            table: "OrderAssignments",
            column: "AcceptedOfferId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_OrderAssignments_CaptainId",
            table: "OrderAssignments",
            column: "CaptainId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderAssignments_OrderId",
            table: "OrderAssignments",
            column: "OrderId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OrderAssignments");
    }
}
