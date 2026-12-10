using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MES.API.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkOrderProductionManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductionWorkReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    WorkOrderRoutingStepId = table.Column<int>(type: "int", nullable: false),
                    WorkstationCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Operator = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GoodQuantity = table.Column<int>(type: "int", nullable: false),
                    DefectQuantity = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionWorkReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionWorkReports_WorkOrderRoutingSteps_WorkOrderRoutingStepId",
                        column: x => x.WorkOrderRoutingStepId,
                        principalTable: "WorkOrderRoutingSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionWorkReports_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionWorkReports_Workstations_WorkstationCode",
                        column: x => x.WorkstationCode,
                        principalTable: "Workstations",
                        principalColumn: "WorkstationCode",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkOrderDispatches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DispatchNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    WorkOrderRoutingStepId = table.Column<int>(type: "int", nullable: false),
                    WorkstationCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Operator = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PlannedStartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PlannedEndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DispatchedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderDispatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrderDispatches_WorkOrderRoutingSteps_WorkOrderRoutingStepId",
                        column: x => x.WorkOrderRoutingStepId,
                        principalTable: "WorkOrderRoutingSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderDispatches_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderDispatches_Workstations_WorkstationCode",
                        column: x => x.WorkstationCode,
                        principalTable: "Workstations",
                        principalColumn: "WorkstationCode",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductionReportDefects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionWorkReportId = table.Column<int>(type: "int", nullable: false),
                    DefectCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DefectName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DefectQuantity = table.Column<int>(type: "int", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionReportDefects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionReportDefects_ProductionWorkReports_ProductionWorkReportId",
                        column: x => x.ProductionWorkReportId,
                        principalTable: "ProductionWorkReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReportDefects_ProductionWorkReportId",
                table: "ProductionReportDefects",
                column: "ProductionWorkReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionWorkReports_ReportNo",
                table: "ProductionWorkReports",
                column: "ReportNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionWorkReports_WorkOrderId",
                table: "ProductionWorkReports",
                column: "WorkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionWorkReports_WorkOrderRoutingStepId_Status",
                table: "ProductionWorkReports",
                columns: new[] { "WorkOrderRoutingStepId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionWorkReports_WorkstationCode",
                table: "ProductionWorkReports",
                column: "WorkstationCode");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderDispatches_DispatchNo",
                table: "WorkOrderDispatches",
                column: "DispatchNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderDispatches_WorkOrderId",
                table: "WorkOrderDispatches",
                column: "WorkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderDispatches_WorkOrderRoutingStepId_Status",
                table: "WorkOrderDispatches",
                columns: new[] { "WorkOrderRoutingStepId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderDispatches_WorkstationCode",
                table: "WorkOrderDispatches",
                column: "WorkstationCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionReportDefects");

            migrationBuilder.DropTable(
                name: "WorkOrderDispatches");

            migrationBuilder.DropTable(
                name: "ProductionWorkReports");
        }
    }
}
