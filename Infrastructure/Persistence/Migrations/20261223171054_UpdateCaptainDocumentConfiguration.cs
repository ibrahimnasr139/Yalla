using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261223171054_UpdateCaptainDocumentConfiguration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CaptainDocuments_CaptainDocuments_ReplacesDocumentId",
            table: "CaptainDocuments");

        migrationBuilder.DropIndex(
            name: "IX_CaptainDocuments_CaptainId_DocumentType",
            table: "CaptainDocuments");

        migrationBuilder.CreateIndex(
            name: "IX_CaptainDocuments_CaptainId_DocumentType",
            table: "CaptainDocuments",
            columns: new[] { "CaptainId", "DocumentType" },
            unique: true,
            filter: "\"SupersededAt\" IS NULL AND \"VerificationStatus\" IN (0, 1)");

        migrationBuilder.AddForeignKey(
            name: "FK_CaptainDocuments_CaptainDocuments_ReplacesDocumentId",
            table: "CaptainDocuments",
            column: "ReplacesDocumentId",
            principalTable: "CaptainDocuments",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CaptainDocuments_CaptainDocuments_ReplacesDocumentId",
            table: "CaptainDocuments");

        migrationBuilder.DropIndex(
            name: "IX_CaptainDocuments_CaptainId_DocumentType",
            table: "CaptainDocuments");

        migrationBuilder.CreateIndex(
            name: "IX_CaptainDocuments_CaptainId_DocumentType",
            table: "CaptainDocuments",
            columns: new[] { "CaptainId", "DocumentType" },
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_CaptainDocuments_CaptainDocuments_ReplacesDocumentId",
            table: "CaptainDocuments",
            column: "ReplacesDocumentId",
            principalTable: "CaptainDocuments",
            principalColumn: "Id");
    }
}
