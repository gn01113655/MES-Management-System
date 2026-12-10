IF OBJECT_ID(N'dbo.EquipmentMaintenances', N'U') IS NULL
BEGIN
 CREATE TABLE dbo.EquipmentMaintenances (
  Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_EquipmentMaintenances PRIMARY KEY,
  EquipmentCode nvarchar(30) NOT NULL, MaintenanceName nvarchar(100) NOT NULL,
  MaintenanceType nvarchar(20) NOT NULL CONSTRAINT DF_EquipmentMaintenances_Type DEFAULT N'定期保養',
  PlannedDate datetime2 NOT NULL, IntervalDays int NOT NULL CONSTRAINT DF_EquipmentMaintenances_Interval DEFAULT 30,
  AssignedTo nvarchar(100) NULL, Status nvarchar(20) NOT NULL CONSTRAINT DF_EquipmentMaintenances_Status DEFAULT N'待保養',
  Description nvarchar(1000) NULL, StartedAt datetime2 NULL, CompletedAt datetime2 NULL,
  CompletedBy nvarchar(100) NULL, ResultRemark nvarchar(2000) NULL, Cost decimal(18,2) NULL,
  CreatedAt datetime2 NOT NULL CONSTRAINT DF_EquipmentMaintenances_CreatedAt DEFAULT GETDATE(),
  CONSTRAINT FK_EquipmentMaintenances_Equipments FOREIGN KEY (EquipmentCode) REFERENCES dbo.Equipments(EquipmentCode)
 );
 CREATE INDEX IX_EquipmentMaintenances_EquipmentCode_PlannedDate_Status ON dbo.EquipmentMaintenances(EquipmentCode, PlannedDate, Status);
END
GO
