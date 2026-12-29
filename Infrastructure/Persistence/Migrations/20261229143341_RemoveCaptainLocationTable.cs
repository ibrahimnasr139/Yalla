using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261229143341_RemoveCaptainLocationTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CaptainLocations");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CaptainLocations",
            columns: table => new
            {
                CaptainId = table.Column<Guid>(type: "uuid", nullable: false),
                Accuracy = table.Column<double>(type: "double precision", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                H3Index = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Heading = table.Column<double>(type: "double precision", nullable: true),
                Latitude = table.Column<double>(type: "double precision", nullable: false),
                Longitude = table.Column<double>(type: "double precision", nullable: false),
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

        migrationBuilder.CreateIndex(
            name: "IX_CaptainLocations_H3Index",
            table: "CaptainLocations",
            column: "H3Index");
    }
}
