using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261211171652_RemoveRoleFromApplicationUserTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_AspNetUsers_PhoneNumber_Role",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "Role",
            table: "AspNetUsers");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUsers_PhoneNumber",
            table: "AspNetUsers",
            column: "PhoneNumber",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_AspNetUsers_PhoneNumber",
            table: "AspNetUsers");

        migrationBuilder.AddColumn<int>(
            name: "Role",
            table: "AspNetUsers",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUsers_PhoneNumber_Role",
            table: "AspNetUsers",
            columns: new[] { "PhoneNumber", "Role" },
            unique: true);
    }
}
