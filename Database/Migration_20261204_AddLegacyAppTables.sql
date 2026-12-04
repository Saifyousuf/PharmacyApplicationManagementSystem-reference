USE [PharmacyManagementSystem];
GO

-- Add the tables used by the legacy WinForms app alongside the existing schema.
-- Existing tables and rows are left unchanged. The migration is safe to rerun.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.SignUpTable', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SignUpTable (
        firstname varchar(50) NULL,
        lastname varchar(50) NULL,
        username varchar(50) NOT NULL CONSTRAINT PK_SignUpTable PRIMARY KEY,
        email varchar(50) NULL,
        contactno varchar(20) NULL,
        pass varchar(256) NULL,
        dateofbirth date NULL,
        gender varchar(50) NULL,
        address varchar(50) NULL
    );
END;

IF OBJECT_ID(N'dbo.mProduct', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.mProduct (
        pID int NULL,
        pName varchar(50) NULL,
        Price float NULL
    );
END;

IF OBJECT_ID(N'dbo.ProductTable', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProductTable (
        pID varchar(50) NOT NULL CONSTRAINT PK_ProductTable PRIMARY KEY,
        pName varchar(50) NULL,
        price float NULL,
        pStatus varchar(50) NULL,
        username varchar(50) NULL
    );
END;

IF OBJECT_ID(N'dbo.RequestOrderTable', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RequestOrderTable (
        productname varchar(50) NOT NULL,
        strength varchar(50) NOT NULL,
        quantity int NOT NULL,
        receivername varchar(50) NOT NULL,
        receiverphone varchar(50) NOT NULL,
        region varchar(50) NOT NULL,
        city varchar(50) NOT NULL,
        area varchar(50) NOT NULL,
        address varchar(50) NOT NULL,
        receiveremail varchar(50) NULL
    );
END;

IF OBJECT_ID(N'dbo.ContactsTable', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ContactsTable (
        name varchar(50) NULL,
        email varchar(50) NULL,
        message varchar(max) NULL
    );
END;

IF OBJECT_ID(N'dbo.ReviewsTable', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReviewsTable (
        username varchar(50) NOT NULL CONSTRAINT PK_ReviewsTable PRIMARY KEY,
        reviews varchar(max) NULL,
        CONSTRAINT FK_ReviewsTable_SignUpTable FOREIGN KEY (username)
            REFERENCES dbo.SignUpTable(username)
    );
END;

COMMIT TRANSACTION;
GO
