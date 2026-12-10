USE [ProductDB];
GO

IF DB_NAME() <> N'ProductDB'
BEGIN
    THROW 50001, N'Seleccione ProductDB antes de ejecutar este script.', 1;
END;

IF OBJECT_ID(N'dbo.CK_Tasks_ProductCreation', N'C') IS NULL
BEGIN
    ALTER TABLE dbo.Tasks WITH CHECK
    ADD TaskType nvarchar(30) NULL,
        PayloadJson nvarchar(max) NULL,
        RequestedByUserId int NULL,
        CONSTRAINT FK_Tasks_RequestedByUser
            FOREIGN KEY (RequestedByUserId) REFERENCES dbo.Users (UserID),
        CONSTRAINT CK_Tasks_ProductCreation CHECK
        (
            (
                TaskType IS NULL
                AND PayloadJson IS NULL
                AND RequestedByUserId IS NULL
            )
            OR
            (
                TaskType IS NOT NULL
                AND TaskType = N'product_creation'
                AND PayloadJson IS NOT NULL
                AND ISJSON(PayloadJson) = 1
                AND RequestedByUserId IS NOT NULL
                AND CreatedAt IS NOT NULL
                AND Status IS NOT NULL
                AND Status IN (N'new', N'in progress', N'completed', N'error')
            )
        );
END;