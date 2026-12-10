IF OBJECT_ID(N'dbo.EquipmentFaults', N'U') IS NULL
BEGIN
 CREATE TABLE dbo.EquipmentFaults (
  Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_EquipmentFaults PRIMARY KEY,
  FaultNo nvarchar(30) NOT NULL, EquipmentCode nvarchar(30) NOT NULL,
  FaultCategory nvarchar(30) NOT NULL, Severity nvarchar(20) NOT NULL,
  Description nvarchar(1000) NOT NULL, ReportedBy nvarchar(100) NOT NULL,
  ReportedAt datetime2 NOT NULL CONSTRAINT DF_EquipmentFaults_ReportedAt DEFAULT GETDATE(),
  Status nvarchar(20) NOT NULL CONSTRAINT DF_EquipmentFaults_Status DEFAULT N'待處理',
  AssignedTo nvarchar(100) NULL, RepairStartedAt datetime2 NULL, RepairedAt datetime2 NULL,
  RootCause nvarchar(1000) NULL, RepairAction nvarchar(2000) NULL,
  DowntimeMinutes int NULL, RepairCost decimal(18,2) NULL, ClosedBy nvarchar(100) NULL,
  CreatedAt datetime2 NOT NULL CONSTRAINT DF_EquipmentFaults_CreatedAt DEFAULT GETDATE(),
  CONSTRAINT FK_EquipmentFaults_Equipments FOREIGN KEY (EquipmentCode) REFERENCES dbo.Equipments(EquipmentCode)
 );
 CREATE UNIQUE INDEX IX_EquipmentFaults_FaultNo ON dbo.EquipmentFaults(FaultNo);
 CREATE INDEX IX_EquipmentFaults_EquipmentCode_ReportedAt_Status ON dbo.EquipmentFaults(EquipmentCode,ReportedAt,Status);
END
GO
