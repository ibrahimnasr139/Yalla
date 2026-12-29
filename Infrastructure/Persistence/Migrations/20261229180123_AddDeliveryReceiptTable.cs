using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261229180123_AddDeliveryReceiptTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "DeliveryReceipt",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AmountPiastres = table.Column<int>(type: "integer", nullable: false),
                PurchasedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                StoreDeliveryOrderId = table.Column<Guid>(type: "uuid", nullable: false),
                FileUploadId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DeliveryReceipt", x => x.Id);
                table.ForeignKey(
                    name: "FK_DeliveryReceipt_Files_FileUploadId",
                    column: x => x.FileUploadId,
                    principalTable: "Files",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_DeliveryReceipt_StoreDeliveryOrders_StoreDeliveryOrderId",
                    column: x => x.StoreDeliveryOrderId,
                    principalTable: "StoreDeliveryOrders",
                    principalColumn: "OrderId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_DeliveryReceipt_FileUploadId",
            table: "DeliveryReceipt",
            column: "FileUploadId");

        migrationBuilder.CreateIndex(
            name: "IX_DeliveryReceipt_StoreDeliveryOrderId",
            table: "DeliveryReceipt",
            column: "StoreDeliveryOrderId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DeliveryReceipt");
    }
}
