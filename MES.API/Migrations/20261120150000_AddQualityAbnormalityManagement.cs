using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MES.API.Migrations
{
    /// <inheritdoc />
    public partial class AddQualityAbnormalityManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
       
            migrationBuilder.CreateTable(
                name: "QualityAbnormalities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AbnormalityNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    InspectionRecordId = table.Column<int>(type: "int", nullable: false),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    WorkOrderRoutingStepId = table.Column<int>(type: "int", nullable: false),
                    InspectionItemId = table.Column<int>(type: "int", nullable: false),
                    AbnormalityDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ReportedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReportedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClosedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityAbnormalities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityAbnormalities_InspectionItems_InspectionItemId",
                        column: x => x.InspectionItemId,
                        principalTable: "InspectionItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityAbnormalities_InspectionRecords_InspectionRecordId",
                        column: x => x.InspectionRecordId,
                        principalTable: "InspectionRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityAbnormalities_WorkOrderRoutingSteps_WorkOrderRoutingStepId",
                        column: x => x.WorkOrderRoutingStepId,
                        principalTable: "WorkOrderRoutingSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityAbnormalities_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QualityAbnormalActions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QualityAbnormalityId = table.Column<int>(type: "int", nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ResponsiblePerson = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ActionDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityAbnormalActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityAbnormalActions_QualityAbnormalities_QualityAbnormalityId",
                        column: x => x.QualityAbnormalityId,
                        principalTable: "QualityAbnormalities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QualityReinspections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QualityAbnormalityId = table.Column<int>(type: "int", nullable: false),
                    InspectionResult = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    MeasuredValue = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    Inspector = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InspectedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityReinspections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityReinspections_QualityAbnormalities_QualityAbnormalityId",
                        column: x => x.QualityAbnormalityId,
                        principalTable: "QualityAbnormalities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });


            migrationBuilder.CreateIndex(
                name: "IX_QualityAbnormalActions_QualityAbnormalityId",
                table: "QualityAbnormalActions",
                column: "QualityAbnormalityId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityAbnormalities_AbnormalityNo",
                table: "QualityAbnormalities",
                column: "AbnormalityNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QualityAbnormalities_InspectionItemId",
                table: "QualityAbnormalities",
                column: "InspectionItemId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityAbnormalities_InspectionRecordId",
                table: "QualityAbnormalities",
                column: "InspectionRecordId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QualityAbnormalities_WorkOrderId",
                table: "QualityAbnormalities",
                column: "WorkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityAbnormalities_WorkOrderRoutingStepId",
                table: "QualityAbnormalities",
                column: "WorkOrderRoutingStepId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityReinspections_QualityAbnormalityId",
                table: "QualityReinspections",
                column: "QualityAbnormalityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QualityAbnormalActions");

            migrationBuilder.DropTable(
                name: "QualityReinspections");

            migrationBuilder.DropTable(
                name: "QualityAbnormalities");
        }
    }
}
