using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261230170949_UpdateRowInCaptainVehicle : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "vehicleCategory",
            table: "CaptainVehicles",
            newName: "VehicleCategory");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "VehicleCategory",
            table: "CaptainVehicles",
            newName: "vehicleCategory");
    }
}
