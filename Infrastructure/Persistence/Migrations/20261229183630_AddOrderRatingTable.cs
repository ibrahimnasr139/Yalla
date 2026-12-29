using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261229183630_AddOrderRatingTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "OrderRating",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Stars = table.Column<int>(type: "integer", nullable: false),
                Comment = table.Column<string>(type: "text", nullable: true),
                TipPiastres = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                PassengerId = table.Column<Guid>(type: "uuid", nullable: false),
                CaptainId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderRating", x => x.Id);
                table.ForeignKey(
                    name: "FK_OrderRating_Captains_CaptainId",
                    column: x => x.CaptainId,
                    principalTable: "Captains",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_OrderRating_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_OrderRating_Passengers_PassengerId",
                    column: x => x.PassengerId,
                    principalTable: "Passengers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_OrderRating_CaptainId",
            table: "OrderRating",
            column: "CaptainId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderRating_OrderId",
            table: "OrderRating",
            column: "OrderId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_OrderRating_OrderId_PassengerId_CaptainId",
            table: "OrderRating",
            columns: new[] { "OrderId", "PassengerId", "CaptainId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_OrderRating_PassengerId",
            table: "OrderRating",
            column: "PassengerId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OrderRating");
    }
}
