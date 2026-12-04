USE [PharmacyManagementSystem];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Shared identity fields for administrator, employee, and customer accounts.
-- Additive only: current accounts and pharmacy data are retained.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH(N'dbo.Users', N'Username') IS NULL
    ALTER TABLE dbo.Users ADD Username nvarchar(50) NULL;
IF COL_LENGTH(N'dbo.Users', N'Phone') IS NULL
    ALTER TABLE dbo.Users ADD Phone nvarchar(20) NULL;
IF COL_LENGTH(N'dbo.Users', N'DateOfBirth') IS NULL
    ALTER TABLE dbo.Users ADD DateOfBirth date NULL;
IF COL_LENGTH(N'dbo.Users', N'Gender') IS NULL
    ALTER TABLE dbo.Users ADD Gender nvarchar(50) NULL;
IF COL_LENGTH(N'dbo.Users', N'Address') IS NULL
    ALTER TABLE dbo.Users ADD Address nvarchar(300) NULL;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = N'UX_Users_Username'
)
    CREATE UNIQUE INDEX UX_Users_Username ON dbo.Users(Username)
        WHERE Username IS NOT NULL;

IF COL_LENGTH(N'dbo.Employees', N'UserId') IS NULL
    ALTER TABLE dbo.Employees ADD UserId int NULL;
IF COL_LENGTH(N'dbo.Employees', N'DateOfBirth') IS NULL
    ALTER TABLE dbo.Employees ADD DateOfBirth date NULL;
IF COL_LENGTH(N'dbo.Employees', N'Gender') IS NULL
    ALTER TABLE dbo.Employees ADD Gender nvarchar(50) NULL;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE parent_object_id = OBJECT_ID(N'dbo.Employees') AND name = N'FK_Employees_Users'
)
    ALTER TABLE dbo.Employees WITH CHECK ADD CONSTRAINT FK_Employees_Users
        FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId);

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.Employees') AND name = N'UX_Employees_UserId'
)
    CREATE UNIQUE INDEX UX_Employees_UserId ON dbo.Employees(UserId)
        WHERE UserId IS NOT NULL;

IF COL_LENGTH(N'dbo.SignUpTable', N'IsActive') IS NULL
    ALTER TABLE dbo.SignUpTable ADD IsActive bit NOT NULL
        CONSTRAINT DF_SignUpTable_IsActive DEFAULT (1) WITH VALUES;

IF COL_LENGTH(N'dbo.Salaries', N'Attendance') IS NULL
    ALTER TABLE dbo.Salaries ADD Attendance int NOT NULL
        CONSTRAINT DF_Salaries_Attendance DEFAULT (0) WITH VALUES;
IF COL_LENGTH(N'dbo.Salaries', N'Period') IS NULL
    ALTER TABLE dbo.Salaries ADD Period nvarchar(50) NULL;

-- Preserve existing customer sign-ins by copying only accounts not yet in Users.
INSERT INTO dbo.Users (FullName, Email, PasswordHash, Role, IsActive, CreatedAt, Username, Phone, DateOfBirth, Gender, Address)
SELECT LTRIM(RTRIM(CONCAT(ISNULL(s.firstname, ''), ' ', ISNULL(s.lastname, '')))),
       s.email, s.pass, N'Customer', ISNULL(s.IsActive, 1), SYSUTCDATETIME(),
       s.username, s.contactno, s.dateofbirth, s.gender, s.address
FROM dbo.SignUpTable s
WHERE s.pass IS NOT NULL
  AND NOT EXISTS (
      SELECT 1 FROM dbo.Users u
      WHERE u.Username = s.username OR (s.email IS NOT NULL AND u.Email = s.email)
  );

COMMIT TRANSACTION;
GO
