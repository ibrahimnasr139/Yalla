using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261225171726_UpdateOrderTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "DestinationLabel",
            table: "StoreDeliveryOrders");

        migrationBuilder.DropColumn(
            name: "DestinationLatitude",
            table: "StoreDeliveryOrders");

        migrationBuilder.DropColumn(
            name: "DestinationLongitude",
            table: "StoreDeliveryOrders");

        migrationBuilder.DropColumn(
            name: "PickupLatitude",
            table: "StoreDeliveryOrders");

        migrationBuilder.DropColumn(
            name: "PickupLongitude",
            table: "StoreDeliveryOrders");

        migrationBuilder.DropColumn(
            name: "DestinationAddress",
            table: "RideOrders");

        migrationBuilder.DropColumn(
            name: "DestinationLatitude",
            table: "RideOrders");

        migrationBuilder.DropColumn(
            name: "DestinationLongitude",
            table: "RideOrders");

        migrationBuilder.DropColumn(
            name: "PickupAddress",
            table: "RideOrders");

        migrationBuilder.DropColumn(
            name: "PickupLatitude",
            table: "RideOrders");

        migrationBuilder.DropColumn(
            name: "PickupLongitude",
            table: "RideOrders");

        migrationBuilder.DropColumn(
            name: "DestinationLabel",
            table: "ParcelOrders");

        migrationBuilder.DropColumn(
            name: "DestinationLatitude",
            table: "ParcelOrders");

        migrationBuilder.DropColumn(
            name: "DestinationLongitude",
            table: "ParcelOrders");

        migrationBuilder.DropColumn(
            name: "PickupLabel",
            table: "ParcelOrders");

        migrationBuilder.DropColumn(
            name: "PickupLatitude",
            table: "ParcelOrders");

        migrationBuilder.DropColumn(
            name: "PickupLongitude",
            table: "ParcelOrders");

        migrationBuilder.AddColumn<string>(
            name: "DestinationLabel",
            table: "Orders",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<double>(
            name: "DestinationLatitude",
            table: "Orders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<double>(
            name: "DestinationLongitude",
            table: "Orders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<string>(
            name: "PickupLabel",
            table: "Orders",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<double>(
            name: "PickupLatitude",
            table: "Orders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<double>(
            name: "PickupLongitude",
            table: "Orders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "DestinationLabel",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "DestinationLatitude",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "DestinationLongitude",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "PickupLabel",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "PickupLatitude",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "PickupLongitude",
            table: "Orders");

        migrationBuilder.AddColumn<string>(
            name: "DestinationLabel",
            table: "StoreDeliveryOrders",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<double>(
            name: "DestinationLatitude",
            table: "StoreDeliveryOrders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<double>(
            name: "DestinationLongitude",
            table: "StoreDeliveryOrders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<double>(
            name: "PickupLatitude",
            table: "StoreDeliveryOrders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<double>(
            name: "PickupLongitude",
            table: "StoreDeliveryOrders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<string>(
            name: "DestinationAddress",
            table: "RideOrders",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<double>(
            name: "DestinationLatitude",
            table: "RideOrders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<double>(
            name: "DestinationLongitude",
            table: "RideOrders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<string>(
            name: "PickupAddress",
            table: "RideOrders",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<double>(
            name: "PickupLatitude",
            table: "RideOrders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<double>(
            name: "PickupLongitude",
            table: "RideOrders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<string>(
            name: "DestinationLabel",
            table: "ParcelOrders",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<double>(
            name: "DestinationLatitude",
            table: "ParcelOrders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<double>(
            name: "DestinationLongitude",
            table: "ParcelOrders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<string>(
            name: "PickupLabel",
            table: "ParcelOrders",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<double>(
            name: "PickupLatitude",
            table: "ParcelOrders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<double>(
            name: "PickupLongitude",
            table: "ParcelOrders",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);
    }
}
