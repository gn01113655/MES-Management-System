/* MES Phase 6-1 authentication schema. Run against MESDB once.
   Existing MES production tables are not modified. */
IF OBJECT_ID(N'dbo.SystemUsers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SystemUsers (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SystemUsers PRIMARY KEY,
        UserName NVARCHAR(50) NOT NULL,
        DisplayName NVARCHAR(100) NOT NULL,
        PasswordHash NVARCHAR(500) NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_SystemUsers_IsActive DEFAULT(1),
        CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_SystemUsers_CreatedAt DEFAULT(SYSDATETIME()),
        LastLoginAt DATETIME2(0) NULL
    );
    CREATE UNIQUE INDEX UX_SystemUsers_UserName ON dbo.SystemUsers(UserName);
END;
IF OBJECT_ID(N'dbo.SystemRoles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SystemRoles (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SystemRoles PRIMARY KEY,
        RoleCode NVARCHAR(30) NOT NULL,
        RoleName NVARCHAR(50) NOT NULL,
        Description NVARCHAR(200) NULL,
        IsSystem BIT NOT NULL CONSTRAINT DF_SystemRoles_IsSystem DEFAULT(1)
    );
    CREATE UNIQUE INDEX UX_SystemRoles_RoleCode ON dbo.SystemRoles(RoleCode);
END;
IF NOT EXISTS (SELECT 1 FROM dbo.SystemRoles WHERE RoleCode=N'Admin')
    INSERT dbo.SystemRoles(RoleCode,RoleName,Description) VALUES(N'Admin',N'系統管理員',N'系統設定與完整管理權限');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemRoles WHERE RoleCode=N'Supervisor')
    INSERT dbo.SystemRoles(RoleCode,RoleName,Description) VALUES(N'Supervisor',N'主管',N'生產與管理監督權限');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemRoles WHERE RoleCode=N'Operator')
    INSERT dbo.SystemRoles(RoleCode,RoleName,Description) VALUES(N'Operator',N'作業員',N'現場生產作業權限');
IF OBJECT_ID(N'dbo.SystemUserRoles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SystemUserRoles (
        UserId INT NOT NULL, RoleId INT NOT NULL, CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_SystemUserRoles_CreatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT PK_SystemUserRoles PRIMARY KEY(UserId,RoleId),
        CONSTRAINT FK_SystemUserRoles_Users FOREIGN KEY(UserId) REFERENCES dbo.SystemUsers(Id),
        CONSTRAINT FK_SystemUserRoles_Roles FOREIGN KEY(RoleId) REFERENCES dbo.SystemRoles(Id)
    );
END;
IF OBJECT_ID(N'dbo.SystemAuditLogs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SystemAuditLogs (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SystemAuditLogs PRIMARY KEY,
        UserId INT NULL, UserName NVARCHAR(50) NULL, Action NVARCHAR(50) NOT NULL,
        EntityName NVARCHAR(100) NULL, EntityId NVARCHAR(100) NULL, Details NVARCHAR(1000) NULL,
        IpAddress NVARCHAR(45) NULL, CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_SystemAuditLogs_CreatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT FK_SystemAuditLogs_Users FOREIGN KEY(UserId) REFERENCES dbo.SystemUsers(Id)
    );
    CREATE INDEX IX_SystemAuditLogs_CreatedAt ON dbo.SystemAuditLogs(CreatedAt);
    CREATE INDEX IX_SystemAuditLogs_UserId ON dbo.SystemAuditLogs(UserId);
END;
GO
