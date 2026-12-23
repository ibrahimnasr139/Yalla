using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261223142941_UpdateRelationBetweenCaptainAndCaptainVehicleTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_CaptainVehicles_CaptainId",
            table: "CaptainVehicles");

        migrationBuilder.CreateIndex(
            name: "IX_CaptainVehicles_CaptainId",
            table: "CaptainVehicles",
            column: "CaptainId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_CaptainVehicles_CaptainId",
            table: "CaptainVehicles");

        migrationBuilder.CreateIndex(
            name: "IX_CaptainVehicles_CaptainId",
            table: "CaptainVehicles",
            column: "CaptainId");
    }
}
