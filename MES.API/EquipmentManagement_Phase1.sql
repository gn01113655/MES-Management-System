/* MES 設備管理第一階段：設備主檔 + 派工/報工設備追蹤
   請先備份資料庫，再於 MES 使用的資料庫執行。既有派工/報工 EquipmentCode 保留 NULL，不影響歷史資料。 */
IF OBJECT_ID(N'dbo.Equipments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Equipments (
        EquipmentCode nvarchar(30) NOT NULL CONSTRAINT PK_Equipments PRIMARY KEY,
        EquipmentName nvarchar(100) NOT NULL,
        EquipmentType nvarchar(50) NOT NULL,
        Model nvarchar(100) NULL,
        Manufacturer nvarchar(100) NULL,
        SerialNumber nvarchar(100) NULL,
        WorkstationCode nvarchar(30) NOT NULL,
        Status nvarchar(20) NOT NULL CONSTRAINT DF_Equipments_Status DEFAULT N'Idle',
        PurchaseDate datetime2 NULL,
        Remark nvarchar(500) NULL,
        CreatedAt datetime2 NOT NULL CONSTRAINT DF_Equipments_CreatedAt DEFAULT GETDATE(),
        UpdatedAt datetime2 NULL,
        CONSTRAINT FK_Equipments_Workstations_WorkstationCode FOREIGN KEY (WorkstationCode) REFERENCES dbo.Workstations(WorkstationCode)
    );
    CREATE INDEX IX_Equipments_WorkstationCode_Status ON dbo.Equipments(WorkstationCode, Status);
END;
IF COL_LENGTH('dbo.WorkOrderDispatches','EquipmentCode') IS NULL ALTER TABLE dbo.WorkOrderDispatches ADD EquipmentCode nvarchar(30) NULL;
IF COL_LENGTH('dbo.ProductionWorkReports','EquipmentCode') IS NULL ALTER TABLE dbo.ProductionWorkReports ADD EquipmentCode nvarchar(30) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name=N'FK_WorkOrderDispatches_Equipments_EquipmentCode')
    ALTER TABLE dbo.WorkOrderDispatches ADD CONSTRAINT FK_WorkOrderDispatches_Equipments_EquipmentCode FOREIGN KEY (EquipmentCode) REFERENCES dbo.Equipments(EquipmentCode);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name=N'FK_ProductionWorkReports_Equipments_EquipmentCode')
    ALTER TABLE dbo.ProductionWorkReports ADD CONSTRAINT FK_ProductionWorkReports_Equipments_EquipmentCode FOREIGN KEY (EquipmentCode) REFERENCES dbo.Equipments(EquipmentCode);
GO
-- 範例設備僅在設備主檔為空時建立；可依實際設備名稱/型號調整。
IF NOT EXISTS (SELECT 1 FROM dbo.Equipments)
BEGIN
    IF EXISTS (SELECT 1 FROM dbo.Workstations WHERE WorkstationCode=N'WS001' AND Status=N'Active')
        INSERT dbo.Equipments(EquipmentCode,EquipmentName,EquipmentType,WorkstationCode,Status,Remark) VALUES (N'EQ001',N'SMT 組裝設備 01',N'SMT',N'WS001',N'Idle',N'設備管理測試範例，請依實際設備資料調整');
    IF EXISTS (SELECT 1 FROM dbo.Workstations WHERE WorkstationCode=N'WS002' AND Status=N'Active')
        INSERT dbo.Equipments(EquipmentCode,EquipmentName,EquipmentType,WorkstationCode,Status,Remark) VALUES (N'EQ002',N'功能測試設備 01',N'測試設備',N'WS002',N'Idle',N'設備管理測試範例，請依實際設備資料調整');
END;
