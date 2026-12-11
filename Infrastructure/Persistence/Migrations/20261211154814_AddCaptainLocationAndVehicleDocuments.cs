using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261211154814_AddCaptainLocationAndVehicleDocuments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Captains",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Rating = table.Column<decimal>(type: "numeric(3,2)", precision: 3, scale: 2, nullable: false, defaultValue: 0m),
                RatingCount = table.Column<int>(type: "integer", nullable: false),
                TripsCount = table.Column<int>(type: "integer", nullable: false),
                AccountStatus = table.Column<int>(type: "integer", nullable: false),
                IsVerified = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                UserId = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Captains", x => x.Id);
                table.ForeignKey(
                    name: "FK_Captains_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CaptainDocuments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                DocumentType = table.Column<int>(type: "integer", nullable: false),
                VerificationStatus = table.Column<int>(type: "integer", nullable: false),
                RejectionReason = table.Column<string>(type: "text", nullable: true),
                SubmittedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                ReviewedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CaptainId = table.Column<Guid>(type: "uuid", nullable: false),
                FileUploadId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CaptainDocuments", x => x.Id);
                table.ForeignKey(
                    name: "FK_CaptainDocuments_Captains_CaptainId",
                    column: x => x.CaptainId,
                    principalTable: "Captains",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CaptainDocuments_Files_FileUploadId",
                    column: x => x.FileUploadId,
                    principalTable: "Files",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CaptainLocations",
            columns: table => new
            {
                CaptainId = table.Column<Guid>(type: "uuid", nullable: false),
                Latitude = table.Column<double>(type: "double precision", nullable: false),
                Longitude = table.Column<double>(type: "double precision", nullable: false),
                H3Index = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Heading = table.Column<double>(type: "double precision", nullable: true),
                Accuracy = table.Column<double>(type: "double precision", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CaptainLocations", x => x.CaptainId);
                table.CheckConstraint("CK_CaptainLocations_Accuracy", "\"Accuracy\" IS NULL OR \"Accuracy\" >= 0");
                table.CheckConstraint("CK_CaptainLocations_Heading", "\"Heading\" IS NULL OR (\"Heading\" >= 0 AND \"Heading\" < 360)");
                table.CheckConstraint("CK_CaptainLocations_Latitude", "\"Latitude\" >= -90 AND \"Latitude\" <= 90");
                table.CheckConstraint("CK_CaptainLocations_Longitude", "\"Longitude\" >= -180 AND \"Longitude\" <= 180");
                table.ForeignKey(
                    name: "FK_CaptainLocations_Captains_CaptainId",
                    column: x => x.CaptainId,
                    principalTable: "Captains",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CaptainVehicles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Type = table.Column<int>(type: "integer", nullable: false),
                Brand = table.Column<string>(type: "text", nullable: false),
                Model = table.Column<string>(type: "text", nullable: false),
                Year = table.Column<int>(type: "integer", nullable: false),
                Color = table.Column<string>(type: "text", nullable: false),
                PlateNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CaptainId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CaptainVehicles", x => x.Id);
                table.ForeignKey(
                    name: "FK_CaptainVehicles_Captains_CaptainId",
                    column: x => x.CaptainId,
                    principalTable: "Captains",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CaptainVehiclePhotos",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PhotoType = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                VehicleId = table.Column<Guid>(type: "uuid", nullable: false),
                FileUploadId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CaptainVehiclePhotos", x => x.Id);
                table.ForeignKey(
                    name: "FK_CaptainVehiclePhotos_CaptainVehicles_VehicleId",
                    column: x => x.VehicleId,
                    principalTable: "CaptainVehicles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CaptainVehiclePhotos_Files_FileUploadId",
                    column: x => x.FileUploadId,
                    principalTable: "Files",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CaptainDocuments_CaptainId",
            table: "CaptainDocuments",
            column: "CaptainId");

        migrationBuilder.CreateIndex(
            name: "IX_CaptainDocuments_CaptainId_DocumentType",
            table: "CaptainDocuments",
            columns: new[] { "CaptainId", "DocumentType" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CaptainDocuments_FileUploadId",
            table: "CaptainDocuments",
            column: "FileUploadId");

        migrationBuilder.CreateIndex(
            name: "IX_CaptainLocations_H3Index",
            table: "CaptainLocations",
            column: "H3Index");

        migrationBuilder.CreateIndex(
            name: "IX_Captains_UserId",
            table: "Captains",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CaptainVehiclePhotos_FileUploadId",
            table: "CaptainVehiclePhotos",
            column: "FileUploadId");

        migrationBuilder.CreateIndex(
            name: "IX_CaptainVehiclePhotos_VehicleId",
            table: "CaptainVehiclePhotos",
            column: "VehicleId");

        migrationBuilder.CreateIndex(
            name: "IX_CaptainVehicles_CaptainId",
            table: "CaptainVehicles",
            column: "CaptainId");

        migrationBuilder.CreateIndex(
            name: "IX_CaptainVehicles_PlateNumber",
            table: "CaptainVehicles",
            column: "PlateNumber",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CaptainDocuments");

        migrationBuilder.DropTable(
            name: "CaptainLocations");

        migrationBuilder.DropTable(
            name: "CaptainVehiclePhotos");

        migrationBuilder.DropTable(
            name: "CaptainVehicles");

        migrationBuilder.DropTable(
            name: "Captains");
    }
}
