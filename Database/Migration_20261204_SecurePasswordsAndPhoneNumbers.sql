USE [PharmacyManagementSystem];
GO

-- Existing plain-text accounts upgrade to salted hashes the next time they sign in.
ALTER TABLE dbo.SignUpTable ALTER COLUMN pass varchar(256) NULL;
GO

-- Phone numbers must remain text to preserve leading zeroes and an optional + prefix.
ALTER TABLE dbo.SignUpTable ALTER COLUMN contactno varchar(20) NULL;
GO
