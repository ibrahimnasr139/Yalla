using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261223175944_UpdateCaptainVehiclePhotoConfiguration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "ReplacesPhotoId",
            table: "CaptainVehiclePhotos",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "SupersededAt",
            table: "CaptainVehiclePhotos",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_CaptainVehiclePhotos_ReplacesPhotoId",
            table: "CaptainVehiclePhotos",
            column: "ReplacesPhotoId");

        migrationBuilder.CreateIndex(
            name: "IX_CaptainVehiclePhotos_VehicleId_PhotoType",
            table: "CaptainVehiclePhotos",
            columns: new[] { "VehicleId", "PhotoType" },
            unique: true,
            filter: "\"SupersededAt\" IS NULL AND \"VerificationStatus\" IN (0, 1)");

        migrationBuilder.AddForeignKey(
            name: "FK_CaptainVehiclePhotos_CaptainVehiclePhotos_ReplacesPhotoId",
            table: "CaptainVehiclePhotos",
            column: "ReplacesPhotoId",
            principalTable: "CaptainVehiclePhotos",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CaptainVehiclePhotos_CaptainVehiclePhotos_ReplacesPhotoId",
            table: "CaptainVehiclePhotos");

        migrationBuilder.DropIndex(
            name: "IX_CaptainVehiclePhotos_ReplacesPhotoId",
            table: "CaptainVehiclePhotos");

        migrationBuilder.DropIndex(
            name: "IX_CaptainVehiclePhotos_VehicleId_PhotoType",
            table: "CaptainVehiclePhotos");

        migrationBuilder.DropColumn(
            name: "ReplacesPhotoId",
            table: "CaptainVehiclePhotos");

        migrationBuilder.DropColumn(
            name: "SupersededAt",
            table: "CaptainVehiclePhotos");
    }
}
