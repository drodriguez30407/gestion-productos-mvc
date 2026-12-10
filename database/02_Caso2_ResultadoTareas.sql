USE [ProductDB];
GO

IF COL_LENGTH(N'dbo.Tasks', N'ResultProductId') IS NULL
BEGIN
    ALTER TABLE dbo.Tasks ADD ResultProductId int NULL;
END;
GO