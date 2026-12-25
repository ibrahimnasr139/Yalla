using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261225175609_UpdateOrderTableAgain : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "EstimatedDistanceMeters",
            table: "StoreDeliveryOrders");

        migrationBuilder.DropColumn(
            name: "EstimatedDurationSeconds",
            table: "StoreDeliveryOrders");

        migrationBuilder.DropColumn(
            name: "EstimatedDistanceMeters",
            table: "RideOrders");

        migrationBuilder.DropColumn(
            name: "EstimatedDurationSeconds",
            table: "RideOrders");

        migrationBuilder.AddColumn<int>(
            name: "EstimatedDistanceMeters",
            table: "Orders",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "EstimatedDurationSeconds",
            table: "Orders",
            type: "integer",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "EstimatedDistanceMeters",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "EstimatedDurationSeconds",
            table: "Orders");

        migrationBuilder.AddColumn<int>(
            name: "EstimatedDistanceMeters",
            table: "StoreDeliveryOrders",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "EstimatedDurationSeconds",
            table: "StoreDeliveryOrders",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "EstimatedDistanceMeters",
            table: "RideOrders",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "EstimatedDurationSeconds",
            table: "RideOrders",
            type: "integer",
            nullable: false,
            defaultValue: 0);
    }
}
