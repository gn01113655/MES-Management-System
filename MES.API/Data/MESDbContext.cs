using Microsoft.EntityFrameworkCore;
using MES.API.Models;

namespace MES.API.Data
{
    public class MESDbContext : DbContext
    {
        public MESDbContext(
            DbContextOptions<MESDbContext> options)
            : base(options)
        {
        }

        //產品資料表
        public DbSet<Product> Products { get; set; }

        // 系統登入、角色與稽核資料（Phase 6）
        public DbSet<SystemUser> SystemUsers { get; set; }
        public DbSet<SystemRole> SystemRoles { get; set; }
        public DbSet<SystemUserRole> SystemUserRoles { get; set; }
        public DbSet<SystemPermission> SystemPermissions { get; set; }
        public DbSet<SystemRolePermission> SystemRolePermissions { get; set; }
        public DbSet<SystemAuditLog> SystemAuditLogs { get; set; }

        //產品異動表
        public DbSet<StockTransaction> StockTransactions { get; set; }

        //Idempotency紀錄表
        public DbSet<IdempotencyRecord> IdempotencyRecords { get; set; }

        // 生產報工資料表
        public DbSet<ProductionReport> ProductionReports { get; set; }

        // 完工紀錄資料表
        public DbSet<ProductionCompletion> ProductionCompletions { get; set; }

        // 新版現場生產報工（與舊版 ProductionReports 分開）
        public DbSet<ProductionWorkReport> ProductionWorkReports { get; set; }
        public DbSet<ProductionReportDefect> ProductionReportDefects { get; set; }
        public DbSet<DefectReason> DefectReasons { get; set; }

        // 工單派工歷程
        public DbSet<WorkOrderDispatch> WorkOrderDispatches { get; set; }

        // 物料基本資料
        public DbSet<Material> Materials { get; set; }

        // 產品物料 BOM
        public DbSet<ProductMaterial> ProductMaterials { get; set; }

        // 物料庫存
        public DbSet<MaterialStock> MaterialStocks { get; set; }

        // 物料異動紀錄
        public DbSet<MaterialTransaction> MaterialTransactions { get; set; }

        // 工單主檔與工單物料明細
        public DbSet<WorkOrder> WorkOrders { get; set; }
        public DbSet<WorkOrderMaterial> WorkOrderMaterials { get; set; }
        public DbSet<Workstation> Workstations { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<EquipmentMaintenance> EquipmentMaintenances { get; set; }
        public DbSet<EquipmentFault> EquipmentFaults { get; set; }
        public DbSet<Process> Processes { get; set; }
        public DbSet<ProductRouting> ProductRoutings { get; set; }
        public DbSet<ProductRoutingStep> ProductRoutingSteps { get; set; }
        public DbSet<WorkOrderRoutingStep> WorkOrderRoutingSteps { get; set; }
        public DbSet<InspectionItem> InspectionItems { get; set; }
        public DbSet<InspectionSpecification> InspectionSpecifications { get; set; }
        public DbSet<InspectionRecord> InspectionRecords { get; set; }
        public DbSet<QualityAbnormality> QualityAbnormalities { get; set; }
        public DbSet<QualityAbnormalAction> QualityAbnormalActions { get; set; }
        public DbSet<QualityReinspection> QualityReinspections { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SystemUser>().ToTable("SystemUsers");
            modelBuilder.Entity<SystemUser>().HasIndex(x => x.UserName).IsUnique();
            modelBuilder.Entity<SystemUser>().Property(x => x.UserName).HasMaxLength(50).IsRequired();
            modelBuilder.Entity<SystemUser>().Property(x => x.DisplayName).HasMaxLength(100).IsRequired();
            modelBuilder.Entity<SystemUser>().Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
            modelBuilder.Entity<SystemRole>().ToTable("SystemRoles");
            modelBuilder.Entity<SystemRole>().HasIndex(x => x.RoleCode).IsUnique();
            modelBuilder.Entity<SystemUserRole>().ToTable("SystemUserRoles");
            modelBuilder.Entity<SystemUserRole>().HasKey(x => new { x.UserId, x.RoleId });
            modelBuilder.Entity<SystemPermission>().ToTable("SystemPermissions");
            modelBuilder.Entity<SystemPermission>().HasIndex(x => x.PermissionCode).IsUnique();
            modelBuilder.Entity<SystemPermission>().Property(x => x.ModuleCode).HasMaxLength(50).IsRequired();
            modelBuilder.Entity<SystemPermission>().Property(x => x.PermissionCode).HasMaxLength(100).IsRequired();
            modelBuilder.Entity<SystemPermission>().Property(x => x.PermissionName).HasMaxLength(100).IsRequired();
            modelBuilder.Entity<SystemRolePermission>().ToTable("SystemRolePermissions");
            modelBuilder.Entity<SystemRolePermission>().HasKey(x => new { x.RoleId, x.PermissionId });
            modelBuilder.Entity<SystemRolePermission>().HasOne<SystemRole>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<SystemRolePermission>().HasOne<SystemPermission>().WithMany().HasForeignKey(x => x.PermissionId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<SystemUserRole>().HasOne<SystemUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<SystemUserRole>().HasOne<SystemRole>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<SystemAuditLog>().ToTable("SystemAuditLogs");
            modelBuilder.Entity<SystemAuditLog>().HasOne<SystemUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);

            // IdempotencyRecord 唯一索引
            modelBuilder.Entity<IdempotencyRecord>()
                .HasIndex(x => x.Key)
                .IsUnique();

            // StockTransaction：限制欄位長度，並確保產品代碼必須存在於產品主檔
            modelBuilder.Entity<StockTransaction>()
                .Property(x => x.ProductCode)
                .HasMaxLength(450)
                .IsRequired();

            modelBuilder.Entity<StockTransaction>()
                .Property(x => x.TransactionType)
                .HasMaxLength(20)
                .IsRequired();

            modelBuilder.Entity<StockTransaction>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(x => x.ProductCode)
                .OnDelete(DeleteBehavior.Restrict);

            // Product 樂觀併發控制
            modelBuilder.Entity<Product>()
                .Property(p => p.RowVersion)
                .IsRowVersion();

            // 生產報工與產品：多筆報工紀錄可對應同一產品
            modelBuilder.Entity<ProductionReport>()
                .HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductCode)
                .OnDelete(DeleteBehavior.Restrict);

            // 生產報工與完工紀錄：一對多關係
            modelBuilder.Entity<ProductionCompletion>()
                .HasOne(x => x.ProductionReport)
                .WithMany()
                .HasForeignKey(x => x.ProductionReportId)
                .OnDelete(DeleteBehavior.Restrict);

            // ProductMaterial：產品與物料的 BOM 關係
            modelBuilder.Entity<ProductMaterial>()
                .HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductCode)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductMaterial>()
                .HasOne(x => x.Material)
                .WithMany()
                .HasForeignKey(x => x.MaterialCode)
                .OnDelete(DeleteBehavior.Restrict);

            // 同一產品不可重複建立相同物料的 BOM
            modelBuilder.Entity<ProductMaterial>()
                .HasIndex(x => new { x.ProductCode, x.MaterialCode })
                .IsUnique();

            // MaterialStock：一個物料對應一筆庫存資料
            modelBuilder.Entity<MaterialStock>()
                .HasOne(x => x.Material)
                .WithMany()
                .HasForeignKey(x => x.MaterialCode)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MaterialStock>()
                .HasIndex(x => x.MaterialCode)
                .IsUnique();

            // MaterialTransaction：一個物料可以有多筆異動紀錄
            modelBuilder.Entity<MaterialTransaction>()
                .HasOne(x => x.Material)
                .WithMany()
                .HasForeignKey(x => x.MaterialCode)
                .OnDelete(DeleteBehavior.Restrict);

            // 工單：工單編號唯一，產品不可刪除仍有工單的紀錄
            modelBuilder.Entity<WorkOrder>()
                .HasIndex(x => x.WorkOrderNo).IsUnique();
            modelBuilder.Entity<WorkOrder>()
                .HasOne(x => x.Product).WithMany()
                .HasForeignKey(x => x.ProductCode).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<WorkOrder>()
                .Property(x => x.RowVersion).IsRowVersion();
            modelBuilder.Entity<WorkOrderMaterial>()
                .HasOne(x => x.WorkOrder).WithMany(x => x.Materials)
                .HasForeignKey(x => x.WorkOrderId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<WorkOrderMaterial>()
                .HasOne(x => x.Material).WithMany()
                .HasForeignKey(x => x.MaterialCode).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<WorkOrderMaterial>()
                .HasIndex(x => new { x.WorkOrderId, x.MaterialCode }).IsUnique();
            modelBuilder.Entity<WorkOrderMaterial>()
                .Property(x => x.RequiredQuantity).HasPrecision(18, 3);
            modelBuilder.Entity<WorkOrderMaterial>()
                .Property(x => x.IssuedQuantity).HasPrecision(18, 3);
            modelBuilder.Entity<WorkOrderMaterial>()
                .Property(x => x.ConsumedQuantity).HasPrecision(18, 3);
            modelBuilder.Entity<WorkOrderMaterial>()
                .Property(x => x.ReturnedQuantity).HasPrecision(18, 3);

            modelBuilder.Entity<MaterialTransaction>()
                .HasIndex(x => x.WorkOrderNo);

            // 製程標準工時精度
            modelBuilder.Entity<Process>()
                .Property(x => x.StandardTimeMinutes)
                .HasPrecision(18, 3);

            // WorkOrder.ProductCode 沿用既有 Products / WorkOrders 資料庫欄位型別
            modelBuilder.Entity<WorkOrder>()
                .Property(x => x.ProductCode)
                .HasColumnType("nvarchar(450)");

            // 製程與工作站基本資料
            // Products.ProductCode 既有資料庫欄位為 nvarchar(450)，外鍵欄位必須使用相同型別。
            // MaxLength(30) 仍保留在 Model 上作為輸入驗證用途。
            modelBuilder.Entity<ProductRouting>()
                .Property(x => x.ProductCode)
                .HasColumnType("nvarchar(450)");

            modelBuilder.Entity<ProductRouting>()
                .HasOne(x => x.Product).WithMany()
                .HasForeignKey(x => x.ProductCode).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductRouting>()
                .HasIndex(x => new { x.ProductCode, x.Version }).IsUnique();
            modelBuilder.Entity<ProductRouting>()
                .HasIndex(x => x.ProductCode).HasFilter("[IsActive] = 1").IsUnique();
            modelBuilder.Entity<ProductRoutingStep>()
                .HasOne(x => x.ProductRouting).WithMany(x => x.Steps)
                .HasForeignKey(x => x.ProductRoutingId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductRoutingStep>()
                .HasOne(x => x.Process).WithMany()
                .HasForeignKey(x => x.ProcessCode).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductRoutingStep>()
                .HasOne(x => x.Workstation).WithMany()
                .HasForeignKey(x => x.WorkstationCode).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductRoutingStep>()
                .HasIndex(x => new { x.ProductRoutingId, x.Sequence }).IsUnique();
            modelBuilder.Entity<ProductRoutingStep>()
                .Property(x => x.StandardTimeMinutes).HasPrecision(18, 3);
            modelBuilder.Entity<WorkOrderRoutingStep>()
                .HasOne(x => x.WorkOrder).WithMany(x => x.RoutingSteps)
                .HasForeignKey(x => x.WorkOrderId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<WorkOrderRoutingStep>()
                .HasIndex(x => new { x.WorkOrderId, x.Sequence }).IsUnique();
            modelBuilder.Entity<WorkOrderRoutingStep>()
                .Property(x => x.StandardTimeMinutes).HasPrecision(18, 3);

            // 新版現場生產報工：與舊版 ProductionReports / ProductionCompletions 分開保存
            modelBuilder.Entity<ProductionWorkReport>().HasIndex(x => x.ReportNo).IsUnique();
            modelBuilder.Entity<ProductionWorkReport>().HasOne(x => x.WorkOrder).WithMany().HasForeignKey(x => x.WorkOrderId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductionWorkReport>().HasOne(x => x.WorkOrderRoutingStep).WithMany().HasForeignKey(x => x.WorkOrderRoutingStepId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductionWorkReport>().HasOne(x => x.Workstation).WithMany().HasForeignKey(x => x.WorkstationCode).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductionReportDefect>().HasOne(x => x.ProductionWorkReport).WithMany(x => x.Defects).HasForeignKey(x => x.ProductionWorkReportId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductionWorkReport>().HasIndex(x => new { x.WorkOrderRoutingStepId, x.Status });

            // 不良原因主檔
            modelBuilder.Entity<DefectReason>().HasIndex(x => x.DefectCode).IsUnique();

            // 設備維修費用：明確指定精度，避免 EF Core decimal 精度警告。
            modelBuilder.Entity<EquipmentFault>()
                .Property(x => x.RepairCost)
                .HasPrecision(18, 2);

            modelBuilder.Entity<EquipmentMaintenance>()
                .Property(x => x.Cost)
                .HasPrecision(18, 2);

            // 設備故障履歷：設備不可因刪除而連帶刪除故障紀錄。
            modelBuilder.Entity<EquipmentFault>().HasOne(x => x.Equipment).WithMany().HasForeignKey(x => x.EquipmentCode).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<EquipmentFault>().HasIndex(x => x.FaultNo).IsUnique();
            modelBuilder.Entity<EquipmentFault>().HasIndex(x => new { x.EquipmentCode, x.ReportedAt, x.Status });

            // 設備主檔：設備代碼唯一，設備隸屬工作站；設備不可因刪除工作站而連帶刪除。
            modelBuilder.Entity<EquipmentMaintenance>().HasOne(x => x.Equipment).WithMany().HasForeignKey(x => x.EquipmentCode).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<EquipmentMaintenance>().HasIndex(x => new { x.EquipmentCode, x.PlannedDate, x.Status });
            modelBuilder.Entity<Equipment>().HasOne(x => x.Workstation).WithMany().HasForeignKey(x => x.WorkstationCode).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Equipment>().HasIndex(x => new { x.WorkstationCode, x.Status });
            modelBuilder.Entity<WorkOrderDispatch>().HasOne(x => x.Equipment).WithMany().HasForeignKey(x => x.EquipmentCode).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductionWorkReport>().HasOne(x => x.Equipment).WithMany().HasForeignKey(x => x.EquipmentCode).OnDelete(DeleteBehavior.Restrict);

            // 工單派工：保留派工、執行、完成與取消歷程
            modelBuilder.Entity<WorkOrderDispatch>().HasIndex(x => x.DispatchNo).IsUnique();
            modelBuilder.Entity<WorkOrderDispatch>().HasOne(x => x.WorkOrder).WithMany().HasForeignKey(x => x.WorkOrderId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<WorkOrderDispatch>().HasOne(x => x.WorkOrderRoutingStep).WithMany().HasForeignKey(x => x.WorkOrderRoutingStepId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<WorkOrderDispatch>().HasOne(x => x.Workstation).WithMany().HasForeignKey(x => x.WorkstationCode).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<WorkOrderDispatch>().HasIndex(x => new { x.WorkOrderRoutingStepId, x.Status });

            // IPQC 品質檢驗
            modelBuilder.Entity<InspectionItem>().HasIndex(x => x.ItemCode).IsUnique();
            modelBuilder.Entity<InspectionSpecification>().HasIndex(x => new { x.ProductCode, x.ProcessCode, x.InspectionItemId }).IsUnique();
            modelBuilder.Entity<InspectionSpecification>().Property(x => x.ProductCode).HasColumnType("nvarchar(450)");
            modelBuilder.Entity<InspectionSpecification>().HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductCode).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<InspectionSpecification>().HasOne(x => x.Process).WithMany().HasForeignKey(x => x.ProcessCode).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<InspectionSpecification>().HasOne(x => x.InspectionItem).WithMany().HasForeignKey(x => x.InspectionItemId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<InspectionRecord>().HasOne(x => x.WorkOrder).WithMany().HasForeignKey(x => x.WorkOrderId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<InspectionRecord>().HasOne(x => x.WorkOrderRoutingStep).WithMany().HasForeignKey(x => x.WorkOrderRoutingStepId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<InspectionRecord>().HasOne(x => x.InspectionSpecification).WithMany().HasForeignKey(x => x.InspectionSpecificationId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<InspectionRecord>().HasOne(x => x.InspectionItem).WithMany().HasForeignKey(x => x.InspectionItemId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<InspectionSpecification>().Property(x => x.TargetValue).HasPrecision(18,3);
            modelBuilder.Entity<InspectionSpecification>().Property(x => x.LowerLimit).HasPrecision(18,3);
            modelBuilder.Entity<InspectionSpecification>().Property(x => x.UpperLimit).HasPrecision(18,3);
            modelBuilder.Entity<InspectionRecord>().Property(x => x.MeasuredValue).HasPrecision(18,3);
            modelBuilder.Entity<InspectionRecord>().Property(x => x.TargetValueSnapshot).HasPrecision(18,3);
            modelBuilder.Entity<InspectionRecord>().Property(x => x.LowerLimitSnapshot).HasPrecision(18,3);
            modelBuilder.Entity<InspectionRecord>().Property(x => x.UpperLimitSnapshot).HasPrecision(18,3);
            modelBuilder.Entity<InspectionRecord>().HasIndex(x => new { x.WorkOrderId, x.WorkOrderRoutingStepId });

            // 品質異常管理：異常單必須唯一對應一筆 IPQC 檢驗紀錄
            modelBuilder.Entity<QualityAbnormality>().HasIndex(x => x.AbnormalityNo).IsUnique();
            modelBuilder.Entity<QualityAbnormality>().HasIndex(x => x.InspectionRecordId).IsUnique();
            modelBuilder.Entity<QualityAbnormality>().HasOne(x => x.InspectionRecord).WithMany().HasForeignKey(x => x.InspectionRecordId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<QualityAbnormality>().HasOne(x => x.WorkOrder).WithMany().HasForeignKey(x => x.WorkOrderId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<QualityAbnormality>().HasOne(x => x.WorkOrderRoutingStep).WithMany().HasForeignKey(x => x.WorkOrderRoutingStepId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<QualityAbnormality>().HasOne(x => x.InspectionItem).WithMany().HasForeignKey(x => x.InspectionItemId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<QualityAbnormalAction>().HasOne(x => x.QualityAbnormality).WithMany(x => x.Actions).HasForeignKey(x => x.QualityAbnormalityId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<QualityReinspection>().HasOne(x => x.QualityAbnormality).WithMany(x => x.Reinspections).HasForeignKey(x => x.QualityAbnormalityId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<QualityReinspection>().Property(x => x.MeasuredValue).HasPrecision(18, 3);

            // 設定物料數量欄位精度
            modelBuilder.Entity<ProductMaterial>()
                .Property(x => x.RequiredQuantity)
                .HasPrecision(18, 3);

            modelBuilder.Entity<MaterialStock>()
                .Property(x => x.Quantity)
                .HasPrecision(18, 3);

            modelBuilder.Entity<MaterialStock>()
                .Property(x => x.SafetyStock)
                .HasPrecision(18, 3);

            modelBuilder.Entity<MaterialTransaction>()
                .Property(x => x.Quantity)
                .HasPrecision(18, 3);
        }
    }
}