using MES.API.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MES.API.Migrations;

[DbContext(typeof(MESDbContext))]
[Migration("20261119100000_AddWorkOrderManagement")]
public partial class AddWorkOrderManagement : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "WorkOrders",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                WorkOrderNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                ProductCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                PlannedQuantity = table.Column<int>(type: "int", nullable: false),
                CompletedQuantity = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                PlannedStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                PlannedEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                ActualStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                ActualEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkOrders", x => x.Id);
                table.ForeignKey("FK_WorkOrders_Products_ProductCode", x => x.ProductCode, "Products", "ProductCode", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "WorkOrderMaterials",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                WorkOrderId = table.Column<int>(type: "int", nullable: false),
                MaterialCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                RequiredQuantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                IssuedQuantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                ConsumedQuantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                ReturnedQuantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkOrderMaterials", x => x.Id);
                table.ForeignKey("FK_WorkOrderMaterials_Materials_MaterialCode", x => x.MaterialCode, "Materials", "MaterialCode", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_WorkOrderMaterials_WorkOrders_WorkOrderId", x => x.WorkOrderId, "WorkOrders", "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.AddColumn<string>(
            name: "WorkOrderNo", table: "MaterialTransactions",
            type: "nvarchar(30)", maxLength: 30, nullable: true);

        migrationBuilder.CreateIndex("IX_WorkOrders_ProductCode", "WorkOrders", "ProductCode");
        migrationBuilder.CreateIndex("IX_WorkOrders_WorkOrderNo", "WorkOrders", "WorkOrderNo", unique: true);
        migrationBuilder.CreateIndex("IX_WorkOrderMaterials_MaterialCode", "WorkOrderMaterials", "MaterialCode");
        migrationBuilder.CreateIndex("IX_WorkOrderMaterials_WorkOrderId_MaterialCode", "WorkOrderMaterials", new[] { "WorkOrderId", "MaterialCode" }, unique: true);
        migrationBuilder.CreateIndex("IX_MaterialTransactions_WorkOrderNo", "MaterialTransactions", "WorkOrderNo");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex("IX_MaterialTransactions_WorkOrderNo", "MaterialTransactions");
        migrationBuilder.DropColumn("WorkOrderNo", "MaterialTransactions");
        migrationBuilder.DropTable("WorkOrderMaterials");
        migrationBuilder.DropTable("WorkOrders");
    }
}
