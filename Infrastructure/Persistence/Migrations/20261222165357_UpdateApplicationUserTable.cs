using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222165357_UpdateApplicationUserTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "HasOnboarded",
            table: "AspNetUsers");

        migrationBuilder.AddColumn<bool>(
            name: "HasOnboarded",
            table: "Passengers",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "HasOnboarded",
            table: "Captains",
            type: "boolean",
            nullable: false,
            defaultValue: false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "HasOnboarded",
            table: "Passengers");

        migrationBuilder.DropColumn(
            name: "HasOnboarded",
            table: "Captains");

        migrationBuilder.AddColumn<bool>(
            name: "HasOnboarded",
            table: "AspNetUsers",
            type: "boolean",
            nullable: false,
            defaultValue: false);
    }
}
