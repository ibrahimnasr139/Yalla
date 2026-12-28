using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261228165400_AddOrderDispatchAttemptTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "DispatchRound",
            table: "OrderCaptainOffers");

        migrationBuilder.AddColumn<Guid>(
            name: "OrderDispatchAttemptId",
            table: "OrderCaptainOffers",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateTable(
            name: "OrderDispatchAttempts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AttemptNumber = table.Column<int>(type: "integer", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                OrderId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderDispatchAttempts", x => x.Id);
                table.ForeignKey(
                    name: "FK_OrderDispatchAttempts_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_OrderCaptainOffers_OrderDispatchAttemptId",
            table: "OrderCaptainOffers",
            column: "OrderDispatchAttemptId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderDispatchAttempts_OrderId",
            table: "OrderDispatchAttempts",
            column: "OrderId");

        migrationBuilder.AddForeignKey(
            name: "FK_OrderCaptainOffers_OrderDispatchAttempts_OrderDispatchAttem~",
            table: "OrderCaptainOffers",
            column: "OrderDispatchAttemptId",
            principalTable: "OrderDispatchAttempts",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_OrderCaptainOffers_OrderDispatchAttempts_OrderDispatchAttem~",
            table: "OrderCaptainOffers");

        migrationBuilder.DropTable(
            name: "OrderDispatchAttempts");

        migrationBuilder.DropIndex(
            name: "IX_OrderCaptainOffers_OrderDispatchAttemptId",
            table: "OrderCaptainOffers");

        migrationBuilder.DropColumn(
            name: "OrderDispatchAttemptId",
            table: "OrderCaptainOffers");

        migrationBuilder.AddColumn<int>(
            name: "DispatchRound",
            table: "OrderCaptainOffers",
            type: "integer",
            nullable: false,
            defaultValue: 0);
    }
}
