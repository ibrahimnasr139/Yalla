using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpadteCartTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Carts_PassengerId",
                table: "Carts");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_PassengerId_StoreId",
                table: "Carts",
                columns: new[] { "PassengerId", "StoreId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Carts_PassengerId_StoreId",
                table: "Carts");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_PassengerId",
                table: "Carts",
                column: "PassengerId",
                unique: true);
        }
    }
}
