using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MES.API.Migrations
{
    /// <inheritdoc />
    public partial class AddProcessManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Processes",
                columns: table => new
                {
                    ProcessCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ProcessName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StandardTimeMinutes = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Processes", x => x.ProcessCode);
                });

            migrationBuilder.CreateTable(
                name: "ProductRoutings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductCode = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RoutingName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductRoutings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductRoutings_Products_ProductCode",
                        column: x => x.ProductCode,
                        principalTable: "Products",
                        principalColumn: "ProductCode",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkOrderRoutingSteps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    ProcessCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ProcessName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    WorkstationCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    WorkstationName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StandardTimeMinutes = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ActualStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderRoutingSteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrderRoutingSteps_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Workstations",
                columns: table => new
                {
                    WorkstationCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    WorkstationName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workstations", x => x.WorkstationCode);
                });

            migrationBuilder.CreateTable(
                name: "ProductRoutingSteps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductRoutingId = table.Column<int>(type: "int", nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    ProcessCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    WorkstationCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    StandardTimeMinutes = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductRoutingSteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductRoutingSteps_Processes_ProcessCode",
                        column: x => x.ProcessCode,
                        principalTable: "Processes",
                        principalColumn: "ProcessCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductRoutingSteps_ProductRoutings_ProductRoutingId",
                        column: x => x.ProductRoutingId,
                        principalTable: "ProductRoutings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductRoutingSteps_Workstations_WorkstationCode",
                        column: x => x.WorkstationCode,
                        principalTable: "Workstations",
                        principalColumn: "WorkstationCode",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductRoutings_ProductCode",
                table: "ProductRoutings",
                column: "ProductCode",
                unique: true,
                filter: "[IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_ProductRoutings_ProductCode_Version",
                table: "ProductRoutings",
                columns: new[] { "ProductCode", "Version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductRoutingSteps_ProcessCode",
                table: "ProductRoutingSteps",
                column: "ProcessCode");

            migrationBuilder.CreateIndex(
                name: "IX_ProductRoutingSteps_ProductRoutingId_Sequence",
                table: "ProductRoutingSteps",
                columns: new[] { "ProductRoutingId", "Sequence" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductRoutingSteps_WorkstationCode",
                table: "ProductRoutingSteps",
                column: "WorkstationCode");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderRoutingSteps_WorkOrderId_Sequence",
                table: "WorkOrderRoutingSteps",
                columns: new[] { "WorkOrderId", "Sequence" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductRoutingSteps");

            migrationBuilder.DropTable(
                name: "WorkOrderRoutingSteps");

            migrationBuilder.DropTable(
                name: "Processes");

            migrationBuilder.DropTable(
                name: "ProductRoutings");

            migrationBuilder.DropTable(
                name: "Workstations");

        }
    }
}
