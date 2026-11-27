/*==============================================================================
  Improve_MinQty_AuditLog.sql
  - MinQty على tblProduct (حد التنبيه)
  - CHECK product_QTY >= 0
  - tblAuditLog
  - تحديث InsertProduct / Sp_UpdateProduct لدعم MinQty
  آمن للتشغيل أكثر من مرة (IF COL_LENGTH / OBJECT_ID).
==============================================================================*/
USE [InventoryDB];
GO

PRINT N'=== Improve: MinQty + CHECK + AuditLog ===';
GO

/*------------------------------------------------------------------------------
 1) MinQty
------------------------------------------------------------------------------*/
IF OBJECT_ID(N'dbo.tblProduct', N'U') IS NOT NULL AND COL_LENGTH('dbo.tblProduct', 'MinQty') IS NULL
BEGIN
    ALTER TABLE dbo.tblProduct ADD MinQty INT NOT NULL
        CONSTRAINT DF_tblProduct_MinQty DEFAULT (5);
    PRINT N'OK: MinQty column added (default 5)';
END
ELSE
    PRINT N'SKIP: MinQty exists or tblProduct missing';
GO

/*------------------------------------------------------------------------------
 2) CHECK product_QTY >= 0
------------------------------------------------------------------------------*/
IF OBJECT_ID(N'dbo.tblProduct', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.check_constraints
        WHERE name = N'CK_tblProduct_QTY_NonNegative'
          AND parent_object_id = OBJECT_ID(N'dbo.tblProduct')
   )
BEGIN
    -- إصلاح قيم سالبة قبل الـ CHECK
    UPDATE dbo.tblProduct SET product_QTY = 0 WHERE product_QTY < 0;
    ALTER TABLE dbo.tblProduct WITH NOCHECK
        ADD CONSTRAINT CK_tblProduct_QTY_NonNegative CHECK (product_QTY >= 0);
    ALTER TABLE dbo.tblProduct
        CHECK CONSTRAINT CK_tblProduct_QTY_NonNegative;
    PRINT N'OK: CHECK product_QTY >= 0';
END
ELSE
    PRINT N'SKIP: CHECK already exists or table missing';
GO

/*------------------------------------------------------------------------------
 3) tblAuditLog
------------------------------------------------------------------------------*/
IF OBJECT_ID(N'dbo.tblAuditLog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblAuditLog
    (
        Audit_id     INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Audit_Date   DATETIME NOT NULL CONSTRAINT DF_tblAuditLog_Date DEFAULT (GETDATE()),
        UserName     NVARCHAR(100) NULL,
        ActionName   NVARCHAR(100) NOT NULL,
        EntityName   NVARCHAR(100) NULL,
        EntityKey    NVARCHAR(100) NULL,
        Details      NVARCHAR(1000) NULL
    );
    CREATE NONCLUSTERED INDEX IX_tblAuditLog_Date ON dbo.tblAuditLog (Audit_Date DESC);
    PRINT N'OK: tblAuditLog created';
END
ELSE
    PRINT N'SKIP: tblAuditLog already exists';
GO

/*------------------------------------------------------------------------------
 4) InsertProduct + MinQty
------------------------------------------------------------------------------*/
IF OBJECT_ID(N'dbo.InsertProduct', N'P') IS NOT NULL
    DROP PROCEDURE dbo.InsertProduct;
GO
CREATE PROCEDURE [dbo].[InsertProduct]
    @Product_id          varchar(50),
    @product_Name        nvarchar(100),
    @product_QTY         int,
    @realQTY             int,
    @Product_PurchPrice  varchar(100),
    @Product_SellPrice   varchar(100),
    @product_total       varchar(100),
    @fatora_id           varchar(50),
    @MinQty              int = 5
AS
BEGIN
    SET NOCOUNT ON;
    IF @MinQty IS NULL OR @MinQty < 0 SET @MinQty = 5;

    INSERT INTO dbo.tblProduct
    (
        Product_id, product_Name, product_QTY, realQTY,
        Product_PurchPrice, Product_SellPrice, product_total, fatora_id, MinQty
    )
    VALUES
    (
        @Product_id, @product_Name, @product_QTY, @realQTY,
        @Product_PurchPrice, @Product_SellPrice, @product_total, @fatora_id, @MinQty
    );
END
GO
PRINT N'OK: InsertProduct with MinQty';
GO

/*------------------------------------------------------------------------------
 5) Sp_UpdateProduct + MinQty + realQTY
------------------------------------------------------------------------------*/
IF OBJECT_ID(N'dbo.Sp_UpdateProduct', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Sp_UpdateProduct;
GO
CREATE PROCEDURE [dbo].[Sp_UpdateProduct]
    @fatora_id           varchar(50),
    @Product_id          varchar(50),
    @product_Name        nvarchar(100),
    @realQTY             int,
    @product_QTY         int,
    @Product_PurchPrice  varchar(100),
    @Product_SellPrice   varchar(100),
    @product_total       varchar(100),
    @MinQty              int = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.tblProduct
    SET product_Name = @product_Name,
        realQTY = @realQTY,
        product_QTY = @product_QTY,
        Product_PurchPrice = @Product_PurchPrice,
        Product_SellPrice = @Product_SellPrice,
        product_total = @product_total,
        MinQty = CASE WHEN @MinQty IS NULL THEN MinQty ELSE @MinQty END
    WHERE Product_id = @Product_id
      AND fatora_id = @fatora_id
      AND f_status = 1
      AND pf_status = 1;
END
GO
PRINT N'OK: Sp_UpdateProduct with MinQty';
GO

PRINT N'=== انتهى Improve_MinQty_AuditLog بنجاح ===';
GO
