USE [PharmacyManagementSystem];
GO

-- Populate the admin catalog with the products already shown in the customer categories.
-- Existing product rows and prices are left unchanged; this script is safe to rerun.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.mProduct', N'U') IS NULL
    THROW 50001, 'Run Migration_20261204_AddLegacyAppTables.sql before seeding products.', 1;

INSERT INTO dbo.mProduct (pID, pName, Price)
SELECT seed.pID, seed.pName, seed.Price
FROM (VALUES
    (13, 'ORSALINE-N . Orsaline', 6.00),
    (14, 'ORALON 30 G Gel', 55.17),
    (15, 'FAMOTACK 50 ML PFS', 55.00),
    (16, 'DERMIN WHITFIELD JAYSONS 25 GM Ointment', 50.98),
    (17, 'KODOMO BABY HAIR AND BODY WASH 200 ML Toiletries', 507.00),
    (18, 'NEOCARE SMALL 50 PCS Toiletries', 977.00),
    (19, 'KODOMO BABY TOOTH PASTE GRAPE 80 GM Toiletries', 200.00),
    (20, 'LACTOGEN 1-TIN 400 GM FOOD (TOILETRIES)', 675.00)
) AS seed(pID, pName, Price)
WHERE NOT EXISTS (SELECT 1 FROM dbo.mProduct existing WITH (UPDLOCK, HOLDLOCK) WHERE existing.pID = seed.pID);

COMMIT TRANSACTION;
GO
