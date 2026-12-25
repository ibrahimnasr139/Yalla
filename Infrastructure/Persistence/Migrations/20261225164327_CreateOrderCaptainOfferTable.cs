using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261225164327_CreateOrderCaptainOfferTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "OrderCaptainOffers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                DispatchRound = table.Column<int>(type: "integer", nullable: false),
                PassengerOfferedFarePiastres = table.Column<int>(type: "integer", nullable: false),
                CaptainCounterFarePiastres = table.Column<int>(type: "integer", nullable: true),
                CaptainMessage = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<int>(type: "integer", nullable: false),
                CounterOfferStatus = table.Column<int>(type: "integer", nullable: true),
                SentAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                CaptainRespondedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                PassengerRespondedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CaptainId = table.Column<Guid>(type: "uuid", nullable: false),
                OrderId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderCaptainOffers", x => x.Id);
                table.ForeignKey(
                    name: "FK_OrderCaptainOffers_Captains_CaptainId",
                    column: x => x.CaptainId,
                    principalTable: "Captains",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_OrderCaptainOffers_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_OrderCaptainOffers_CaptainId",
            table: "OrderCaptainOffers",
            column: "CaptainId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderCaptainOffers_OrderId",
            table: "OrderCaptainOffers",
            column: "OrderId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OrderCaptainOffers");
    }
}
