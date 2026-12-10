-- 若使用 EF Core Migration，請執行 dotnet ef database update。
-- 此 SQL 僅供 DBA 手動部署；請先備份資料庫。
CREATE TABLE dbo.WorkOrders (
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_WorkOrders PRIMARY KEY,
    WorkOrderNo nvarchar(30) NOT NULL,
    ProductCode nvarchar(450) NOT NULL,
    PlannedQuantity int NOT NULL,
    CompletedQuantity int NOT NULL CONSTRAINT DF_WorkOrders_CompletedQuantity DEFAULT(0),
    Status nvarchar(20) NOT NULL,
    PlannedStartDate datetime2 NOT NULL,
    PlannedEndDate datetime2 NOT NULL,
    ActualStartDate datetime2 NULL,
    ActualEndDate datetime2 NULL,
    Remark nvarchar(500) NULL,
    CreatedAt datetime2 NOT NULL,
    UpdatedAt datetime2 NULL,
    RowVersion rowversion NOT NULL,
    CONSTRAINT FK_WorkOrders_Products_ProductCode FOREIGN KEY(ProductCode)
        REFERENCES dbo.Products(ProductCode)
);
CREATE UNIQUE INDEX IX_WorkOrders_WorkOrderNo ON dbo.WorkOrders(WorkOrderNo);
CREATE INDEX IX_WorkOrders_ProductCode ON dbo.WorkOrders(ProductCode);

CREATE TABLE dbo.WorkOrderMaterials (
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_WorkOrderMaterials PRIMARY KEY,
    WorkOrderId int NOT NULL,
    MaterialCode nvarchar(30) NOT NULL,
    RequiredQuantity decimal(18,3) NOT NULL,
    IssuedQuantity decimal(18,3) NOT NULL CONSTRAINT DF_WorkOrderMaterials_Issued DEFAULT(0),
    ConsumedQuantity decimal(18,3) NOT NULL CONSTRAINT DF_WorkOrderMaterials_Consumed DEFAULT(0),
    ReturnedQuantity decimal(18,3) NOT NULL CONSTRAINT DF_WorkOrderMaterials_Returned DEFAULT(0),
    CreatedAt datetime2 NOT NULL,
    UpdatedAt datetime2 NULL,
    CONSTRAINT FK_WorkOrderMaterials_WorkOrders_WorkOrderId FOREIGN KEY(WorkOrderId)
        REFERENCES dbo.WorkOrders(Id),
    CONSTRAINT FK_WorkOrderMaterials_Materials_MaterialCode FOREIGN KEY(MaterialCode)
        REFERENCES dbo.Materials(MaterialCode)
);
CREATE UNIQUE INDEX IX_WorkOrderMaterials_WorkOrderId_MaterialCode
    ON dbo.WorkOrderMaterials(WorkOrderId, MaterialCode);
CREATE INDEX IX_WorkOrderMaterials_MaterialCode ON dbo.WorkOrderMaterials(MaterialCode);

ALTER TABLE dbo.MaterialTransactions ADD WorkOrderNo nvarchar(30) NULL;
CREATE INDEX IX_MaterialTransactions_WorkOrderNo ON dbo.MaterialTransactions(WorkOrderNo);
