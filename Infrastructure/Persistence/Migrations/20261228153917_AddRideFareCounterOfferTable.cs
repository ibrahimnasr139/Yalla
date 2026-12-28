using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261228153917_AddRideFareCounterOfferTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CaptainCounterFarePiastres",
            table: "OrderCaptainOffers");

        migrationBuilder.DropColumn(
            name: "CaptainMessage",
            table: "OrderCaptainOffers");

        migrationBuilder.DropColumn(
            name: "CounterOfferStatus",
            table: "OrderCaptainOffers");

        migrationBuilder.DropColumn(
            name: "PassengerRespondedAt",
            table: "OrderCaptainOffers");

        migrationBuilder.CreateTable(
            name: "RideFareCounterOffers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                RoundNumber = table.Column<int>(type: "integer", nullable: false),
                ProposedFarePiastres = table.Column<int>(type: "integer", nullable: false),
                Message = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<int>(type: "integer", nullable: false),
                ProposedByType = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                RespondedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                OrderCaptainOfferId = table.Column<Guid>(type: "uuid", nullable: false),
                PreviousCounterOfferId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RideFareCounterOffers", x => x.Id);
                table.CheckConstraint("CK_RideFareCounterOffers_ProposedFarePiastres", "\"ProposedFarePiastres\" > 0");
                table.CheckConstraint("CK_RideFareCounterOffers_RoundNumber", "\"RoundNumber\" >= 1");
                table.ForeignKey(
                    name: "FK_RideFareCounterOffers_OrderCaptainOffers_OrderCaptainOfferId",
                    column: x => x.OrderCaptainOfferId,
                    principalTable: "OrderCaptainOffers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RideFareCounterOffers_RideFareCounterOffers_PreviousCounter~",
                    column: x => x.PreviousCounterOfferId,
                    principalTable: "RideFareCounterOffers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_RideFareCounterOffers_OrderCaptainOfferId_RoundNumber",
            table: "RideFareCounterOffers",
            columns: new[] { "OrderCaptainOfferId", "RoundNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RideFareCounterOffers_PreviousCounterOfferId",
            table: "RideFareCounterOffers",
            column: "PreviousCounterOfferId",
            unique: true,
            filter: "\"PreviousCounterOfferId\" IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "RideFareCounterOffers");

        migrationBuilder.AddColumn<int>(
            name: "CaptainCounterFarePiastres",
            table: "OrderCaptainOffers",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CaptainMessage",
            table: "OrderCaptainOffers",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "CounterOfferStatus",
            table: "OrderCaptainOffers",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "PassengerRespondedAt",
            table: "OrderCaptainOffers",
            type: "timestamp with time zone",
            nullable: true);
    }
}
