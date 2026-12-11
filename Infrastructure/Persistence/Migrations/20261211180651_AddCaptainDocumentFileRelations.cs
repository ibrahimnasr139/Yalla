using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261211180651_AddCaptainDocumentFileRelations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "DocumentNumber",
            table: "CaptainDocuments",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "ExpiresAt",
            table: "CaptainDocuments",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "IssuedAt",
            table: "CaptainDocuments",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "CaptainDocumentFiles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Side = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CaptainDocumentId = table.Column<Guid>(type: "uuid", nullable: false),
                FileUploadId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CaptainDocumentFiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_CaptainDocumentFiles_CaptainDocuments_CaptainDocumentId",
                    column: x => x.CaptainDocumentId,
                    principalTable: "CaptainDocuments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CaptainDocumentFiles_Files_FileUploadId",
                    column: x => x.FileUploadId,
                    principalTable: "Files",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CaptainDocumentFiles_CaptainDocumentId",
            table: "CaptainDocumentFiles",
            column: "CaptainDocumentId");

        migrationBuilder.CreateIndex(
            name: "IX_CaptainDocumentFiles_CaptainDocumentId_Side",
            table: "CaptainDocumentFiles",
            columns: new[] { "CaptainDocumentId", "Side" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CaptainDocumentFiles_FileUploadId",
            table: "CaptainDocumentFiles",
            column: "FileUploadId");

        migrationBuilder.Sql(
            "INSERT INTO \"CaptainDocumentFiles\" (\"Id\", \"Side\", \"CreatedAt\", \"UpdatedAt\", \"CaptainDocumentId\", \"FileUploadId\") " +
            "SELECT gen_random_uuid(), 0, \"CreatedAt\", NULL, \"Id\", \"FileUploadId\" FROM \"CaptainDocuments\";");

        migrationBuilder.DropForeignKey(
            name: "FK_CaptainDocuments_Files_FileUploadId",
            table: "CaptainDocuments");

        migrationBuilder.DropIndex(
            name: "IX_CaptainDocuments_FileUploadId",
            table: "CaptainDocuments");

        migrationBuilder.DropColumn(
            name: "FileUploadId",
            table: "CaptainDocuments");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "FileUploadId",
            table: "CaptainDocuments",
            type: "uuid",
            nullable: true);

        migrationBuilder.Sql(
            "UPDATE \"CaptainDocuments\" AS document " +
            "SET \"FileUploadId\" = (SELECT file.\"FileUploadId\" FROM \"CaptainDocumentFiles\" AS file " +
            "WHERE file.\"CaptainDocumentId\" = document.\"Id\" " +
            "ORDER BY CASE WHEN file.\"Side\" = 0 THEN 0 ELSE 1 END, file.\"CreatedAt\", file.\"Id\" LIMIT 1);");

        migrationBuilder.AlterColumn<Guid>(
            name: "FileUploadId",
            table: "CaptainDocuments",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.DropTable(
            name: "CaptainDocumentFiles");

        migrationBuilder.DropColumn(
            name: "DocumentNumber",
            table: "CaptainDocuments");

        migrationBuilder.DropColumn(
            name: "ExpiresAt",
            table: "CaptainDocuments");

        migrationBuilder.DropColumn(
            name: "IssuedAt",
            table: "CaptainDocuments");

        migrationBuilder.CreateIndex(
            name: "IX_CaptainDocuments_FileUploadId",
            table: "CaptainDocuments",
            column: "FileUploadId");

        migrationBuilder.AddForeignKey(
            name: "FK_CaptainDocuments_Files_FileUploadId",
            table: "CaptainDocuments",
            column: "FileUploadId",
            principalTable: "Files",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }
}
