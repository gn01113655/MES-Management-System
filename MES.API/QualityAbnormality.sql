BEGIN TRANSACTION;
GO

CREATE TABLE [QualityAbnormalities] (
    [Id] int NOT NULL IDENTITY,
    [AbnormalityNo] nvarchar(30) NOT NULL,
    [InspectionRecordId] int NOT NULL,
    [WorkOrderId] int NOT NULL,
    [WorkOrderRoutingStepId] int NOT NULL,
    [InspectionItemId] int NOT NULL,
    [AbnormalityDescription] nvarchar(500) NOT NULL,
    [Severity] nvarchar(20) NOT NULL,
    [Status] nvarchar(30) NOT NULL,
    [ReportedBy] nvarchar(50) NOT NULL,
    [ReportedAt] datetime2 NOT NULL,
    [ClosedAt] datetime2 NULL,
    CONSTRAINT [PK_QualityAbnormalities] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_QualityAbnormalities_InspectionItems_InspectionItemId] FOREIGN KEY ([InspectionItemId]) REFERENCES [InspectionItems] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_QualityAbnormalities_InspectionRecords_InspectionRecordId] FOREIGN KEY ([InspectionRecordId]) REFERENCES [InspectionRecords] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_QualityAbnormalities_WorkOrderRoutingSteps_WorkOrderRoutingStepId] FOREIGN KEY ([WorkOrderRoutingStepId]) REFERENCES [WorkOrderRoutingSteps] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_QualityAbnormalities_WorkOrders_WorkOrderId] FOREIGN KEY ([WorkOrderId]) REFERENCES [WorkOrders] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [QualityAbnormalActions] (
    [Id] int NOT NULL IDENTITY,
    [QualityAbnormalityId] int NOT NULL,
    [ActionType] nvarchar(30) NOT NULL,
    [Description] nvarchar(1000) NOT NULL,
    [ResponsiblePerson] nvarchar(50) NOT NULL,
    [ActionDate] datetime2 NOT NULL,
    CONSTRAINT [PK_QualityAbnormalActions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_QualityAbnormalActions_QualityAbnormalities_QualityAbnormalityId] FOREIGN KEY ([QualityAbnormalityId]) REFERENCES [QualityAbnormalities] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [QualityReinspections] (
    [Id] int NOT NULL IDENTITY,
    [QualityAbnormalityId] int NOT NULL,
    [InspectionResult] nvarchar(10) NOT NULL,
    [MeasuredValue] decimal(18,3) NULL,
    [Inspector] nvarchar(50) NOT NULL,
    [InspectedAt] datetime2 NOT NULL,
    [Remark] nvarchar(500) NULL,
    CONSTRAINT [PK_QualityReinspections] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_QualityReinspections_QualityAbnormalities_QualityAbnormalityId] FOREIGN KEY ([QualityAbnormalityId]) REFERENCES [QualityAbnormalities] ([Id]) ON DELETE NO ACTION
);
GO

CREATE INDEX [IX_QualityAbnormalActions_QualityAbnormalityId] ON [QualityAbnormalActions] ([QualityAbnormalityId]);
GO

CREATE UNIQUE INDEX [IX_QualityAbnormalities_AbnormalityNo] ON [QualityAbnormalities] ([AbnormalityNo]);
GO

CREATE INDEX [IX_QualityAbnormalities_InspectionItemId] ON [QualityAbnormalities] ([InspectionItemId]);
GO

CREATE UNIQUE INDEX [IX_QualityAbnormalities_InspectionRecordId] ON [QualityAbnormalities] ([InspectionRecordId]);
GO

CREATE INDEX [IX_QualityAbnormalities_WorkOrderId] ON [QualityAbnormalities] ([WorkOrderId]);
GO

CREATE INDEX [IX_QualityAbnormalities_WorkOrderRoutingStepId] ON [QualityAbnormalities] ([WorkOrderRoutingStepId]);
GO

CREATE INDEX [IX_QualityReinspections_QualityAbnormalityId] ON [QualityReinspections] ([QualityAbnormalityId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261120150000_AddQualityAbnormalityManagement', N'8.0.33');
GO

COMMIT;
GO

