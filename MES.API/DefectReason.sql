/*
  MES 不良原因主檔
  請先備份資料庫，再於 MES 使用的 SQL Server 資料庫執行本腳本一次。
  範例原因為初始示範資料，可在 WEB「不良原因管理」依實際製程調整。
*/
IF OBJECT_ID(N'dbo.DefectReasons', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DefectReasons
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DefectReasons PRIMARY KEY,
        DefectCode NVARCHAR(30) NOT NULL,
        DefectName NVARCHAR(100) NOT NULL,
        Category NVARCHAR(100) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_DefectReasons_IsActive DEFAULT(1),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_DefectReasons_CreatedAt DEFAULT(GETDATE()),
        UpdatedAt DATETIME2 NULL
    );

    CREATE UNIQUE INDEX UX_DefectReasons_DefectCode
        ON dbo.DefectReasons(DefectCode);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.DefectReasons)
BEGIN
    INSERT INTO dbo.DefectReasons (DefectCode, DefectName, Category)
    VALUES
        (N'D001', N'焊接不良', N'焊接'),
        (N'D002', N'零件偏移', N'組裝'),
        (N'D003', N'短路', N'電性'),
        (N'D004', N'外觀刮傷', N'外觀');
END;
