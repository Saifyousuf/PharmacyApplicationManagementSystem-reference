USE [PharmacyManagementSystem];
GO

-- Remove only the empty tables created by the older compatibility migration.
-- Keep any table that contains data; dependent tables are removed first.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.SalaryTable', N'U') IS NOT NULL
    EXEC(N'IF NOT EXISTS (SELECT 1 FROM dbo.SalaryTable) DROP TABLE dbo.SalaryTable;');

IF OBJECT_ID(N'dbo.EmployeeTable', N'U') IS NOT NULL
    EXEC(N'IF NOT EXISTS (SELECT 1 FROM dbo.EmployeeTable) DROP TABLE dbo.EmployeeTable;');

IF OBJECT_ID(N'dbo.DepartmentTable', N'U') IS NOT NULL
    AND OBJECT_ID(N'dbo.EmployeeTable', N'U') IS NULL
    EXEC(N'IF NOT EXISTS (SELECT 1 FROM dbo.DepartmentTable) DROP TABLE dbo.DepartmentTable;');

IF OBJECT_ID(N'dbo.AdminTable', N'U') IS NOT NULL
    EXEC(N'IF NOT EXISTS (SELECT 1 FROM dbo.AdminTable) DROP TABLE dbo.AdminTable;');

COMMIT TRANSACTION;
GO
