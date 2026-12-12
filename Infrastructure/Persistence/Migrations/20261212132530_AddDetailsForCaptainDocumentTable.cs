using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261212132530_AddDetailsForCaptainDocumentTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "DocumentNumber",
            table: "CaptainDocuments");

        migrationBuilder.RenameColumn(
            name: "Brand",
            table: "CaptainVehicles",
            newName: "Make");

        migrationBuilder.RenameColumn(
            name: "AccountStatus",
            table: "Captains",
            newName: "VerificationStatus");

        migrationBuilder.AddColumn<string>(
            name: "RejectionReason",
            table: "CaptainVehicles",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "ReviewedAt",
            table: "CaptainVehicles",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "VerificationStatus",
            table: "CaptainVehicles",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "RejectionReason",
            table: "CaptainVehiclePhotos",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "ReviewedAt",
            table: "CaptainVehiclePhotos",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "VerificationStatus",
            table: "CaptainVehiclePhotos",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<DateTime>(
            name: "AvailabilityChangedAt",
            table: "Captains",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "AvailabilityStatus",
            table: "Captains",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<DateTime>(
            name: "FinancialRestrictedAt",
            table: "Captains",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "FinancialRestrictionReason",
            table: "Captains",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "RejectionReason",
            table: "Captains",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "SuspendedAt",
            table: "Captains",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "SuspensionReason",
            table: "Captains",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "VerifiedAt",
            table: "Captains",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "DocumentNumberEncrypted",
            table: "CaptainDocuments",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "DocumentNumberLast4",
            table: "CaptainDocuments",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<int>(
            name: "LastExpiryReminderStage",
            table: "CaptainDocuments",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<Guid>(
            name: "ReplacesDocumentId",
            table: "CaptainDocuments",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "SupersededAt",
            table: "CaptainDocuments",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "SuspendedAt",
            table: "CaptainDocuments",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "VehicleId",
            table: "CaptainDocuments",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateIndex(
            name: "IX_CaptainDocuments_ReplacesDocumentId",
            table: "CaptainDocuments",
            column: "ReplacesDocumentId");

        migrationBuilder.CreateIndex(
            name: "IX_CaptainDocuments_VehicleId",
            table: "CaptainDocuments",
            column: "VehicleId");

        migrationBuilder.AddForeignKey(
            name: "FK_CaptainDocuments_CaptainDocuments_ReplacesDocumentId",
            table: "CaptainDocuments",
            column: "ReplacesDocumentId",
            principalTable: "CaptainDocuments",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_CaptainDocuments_CaptainVehicles_VehicleId",
            table: "CaptainDocuments",
            column: "VehicleId",
            principalTable: "CaptainVehicles",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CaptainDocuments_CaptainDocuments_ReplacesDocumentId",
            table: "CaptainDocuments");

        migrationBuilder.DropForeignKey(
            name: "FK_CaptainDocuments_CaptainVehicles_VehicleId",
            table: "CaptainDocuments");

        migrationBuilder.DropIndex(
            name: "IX_CaptainDocuments_ReplacesDocumentId",
            table: "CaptainDocuments");

        migrationBuilder.DropIndex(
            name: "IX_CaptainDocuments_VehicleId",
            table: "CaptainDocuments");

        migrationBuilder.DropColumn(
            name: "RejectionReason",
            table: "CaptainVehicles");

        migrationBuilder.DropColumn(
            name: "ReviewedAt",
            table: "CaptainVehicles");

        migrationBuilder.DropColumn(
            name: "VerificationStatus",
            table: "CaptainVehicles");

        migrationBuilder.DropColumn(
            name: "RejectionReason",
            table: "CaptainVehiclePhotos");

        migrationBuilder.DropColumn(
            name: "ReviewedAt",
            table: "CaptainVehiclePhotos");

        migrationBuilder.DropColumn(
            name: "VerificationStatus",
            table: "CaptainVehiclePhotos");

        migrationBuilder.DropColumn(
            name: "AvailabilityChangedAt",
            table: "Captains");

        migrationBuilder.DropColumn(
            name: "AvailabilityStatus",
            table: "Captains");

        migrationBuilder.DropColumn(
            name: "FinancialRestrictedAt",
            table: "Captains");

        migrationBuilder.DropColumn(
            name: "FinancialRestrictionReason",
            table: "Captains");

        migrationBuilder.DropColumn(
            name: "RejectionReason",
            table: "Captains");

        migrationBuilder.DropColumn(
            name: "SuspendedAt",
            table: "Captains");

        migrationBuilder.DropColumn(
            name: "SuspensionReason",
            table: "Captains");

        migrationBuilder.DropColumn(
            name: "VerifiedAt",
            table: "Captains");

        migrationBuilder.DropColumn(
            name: "DocumentNumberEncrypted",
            table: "CaptainDocuments");

        migrationBuilder.DropColumn(
            name: "DocumentNumberLast4",
            table: "CaptainDocuments");

        migrationBuilder.DropColumn(
            name: "LastExpiryReminderStage",
            table: "CaptainDocuments");

        migrationBuilder.DropColumn(
            name: "ReplacesDocumentId",
            table: "CaptainDocuments");

        migrationBuilder.DropColumn(
            name: "SupersededAt",
            table: "CaptainDocuments");

        migrationBuilder.DropColumn(
            name: "SuspendedAt",
            table: "CaptainDocuments");

        migrationBuilder.DropColumn(
            name: "VehicleId",
            table: "CaptainDocuments");

        migrationBuilder.RenameColumn(
            name: "Make",
            table: "CaptainVehicles",
            newName: "Brand");

        migrationBuilder.RenameColumn(
            name: "VerificationStatus",
            table: "Captains",
            newName: "AccountStatus");

        migrationBuilder.AddColumn<string>(
            name: "DocumentNumber",
            table: "CaptainDocuments",
            type: "text",
            nullable: true);
    }
}
