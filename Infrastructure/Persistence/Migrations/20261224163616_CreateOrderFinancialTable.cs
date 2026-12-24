using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261224163616_CreateOrderFinancialTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "OrderFinancials",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                GrossFarePiastres = table.Column<int>(type: "integer", nullable: false),
                CommissionRateBasisPoints = table.Column<int>(type: "integer", nullable: false),
                CommissionAmountPiastres = table.Column<int>(type: "integer", nullable: false),
                CaptainNetAmountPiastres = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CalculatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CaptainId = table.Column<Guid>(type: "uuid", nullable: false),
                OrderId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderFinancials", x => x.Id);
                table.ForeignKey(
                    name: "FK_OrderFinancials_Captains_CaptainId",
                    column: x => x.CaptainId,
                    principalTable: "Captains",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_OrderFinancials_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_OrderFinancials_CaptainId",
            table: "OrderFinancials",
            column: "CaptainId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderFinancials_OrderId",
            table: "OrderFinancials",
            column: "OrderId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OrderFinancials");
    }
}
