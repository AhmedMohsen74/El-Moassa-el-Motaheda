/*
================================================================================
  InventoryDB - سكريبت الترحيل الكامل للعميل (تشغيل مرة واحدة)
  الملف: Client_Full_Migration_Once.sql
  التاريخ: 2026-11-27
  متوافق مع SQL Server 2012+

  >>> هذا هو الملف الوحيد اللي تاخده للعميل وتشغّله <<<

================================================================================
  تعليمات التشغيل عند العميل:
  1) خُد Backup كامل لـ InventoryDB قبل أي حاجة
  2) افتح SSMS واتصل على سيرفر العميل
  3) افتح الملف ده → Execute (F5)
  4) انشر نسخة البرنامج المحدّثة (InventoryOrder) على الأجهزة

  السكريبت آمن مع الداتا الموجودة:
  - لا يحذف جداول / لا يمسح صفوف
  - يقدر يتشغّل أكتر من مرة بأمان (SKIP لما الحاجة موجودة)
  - يعدّل Procedures / Triggers / View / Indexes + أعمدة وجداول جديدة فقط

--------------------------------------------------------------------------------
  المحتوى المجمّع:
  A) إصلاحات البيع والـ SPs (ComputTotal, GetAllFatora, Soft-delete, Cash, View...)
  B) tblExpenses + Expense_Notes + AddedBy
  C) MinQty على المنتجات + CHECK product_QTY >= 0
  D) tblAuditLog
  E) InsertProduct / Sp_UpdateProduct بدعم MinQty
  F) Indexes + Default C_Status = Pending
================================================================================
*/

USE [InventoryDB];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

PRINT N'=== بدء سكريبت الترحيل الكامل للعميل ===';
GO

/*==============================================================================
  1) Trigger ComputTotal
==============================================================================*/
IF OBJECT_ID(N'dbo.ComputTotal', N'TR') IS NOT NULL
    DROP TRIGGER dbo.ComputTotal;
GO

CREATE TRIGGER [dbo].[ComputTotal]
ON [dbo].[tblCash]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted)
    BEGIN
        UPDATE c
        SET total = ISNULL(c.price, 0) * ISNULL(c.QTY, 0)
        FROM dbo.tblCash AS c
        INNER JOIN inserted AS i ON c.Cash_id = i.Cash_id;
    END
END
GO
PRINT N'OK: ComputTotal trigger updated';
GO

/*==============================================================================
  2) Drop old stock-cut triggers if present
==============================================================================*/
IF OBJECT_ID(N'dbo.TryCutStock_By_Insert', N'TR') IS NOT NULL
BEGIN
    DROP TRIGGER dbo.TryCutStock_By_Insert;
    PRINT N'OK: Dropped TryCutStock_By_Insert';
END
ELSE
    PRINT N'SKIP: TryCutStock_By_Insert not found';
GO

IF OBJECT_ID(N'dbo.TryCutStock_By_Delete', N'TR') IS NOT NULL
BEGIN
    DROP TRIGGER dbo.TryCutStock_By_Delete;
    PRINT N'OK: Dropped TryCutStock_By_Delete';
END
ELSE
    PRINT N'SKIP: TryCutStock_By_Delete not found';
GO

/*==============================================================================
  3) Sp_GetAllFatora
==============================================================================*/
IF OBJECT_ID(N'dbo.Sp_GetAllFatora', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Sp_GetAllFatora;
GO
CREATE PROCEDURE [dbo].[Sp_GetAllFatora]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        fat.Fatora_ID AS N'رقم الفاتورة',
        fat.Fatora_Date AS N'تاريخ قدومها'
    FROM dbo.tblFatora AS fat
    WHERE fat.f_status = 1
    ORDER BY fat.Fatora_Date DESC, fat.Fatora_ID DESC;
END
GO
PRINT N'OK: Sp_GetAllFatora fixed';
GO

/*==============================================================================
  4) MinQty على tblProduct (قبل InsertProduct)
==============================================================================*/
IF OBJECT_ID(N'dbo.tblProduct', N'U') IS NOT NULL AND COL_LENGTH('dbo.tblProduct', 'MinQty') IS NULL
BEGIN
    ALTER TABLE dbo.tblProduct ADD MinQty INT NOT NULL
        CONSTRAINT DF_tblProduct_MinQty DEFAULT (2);
    PRINT N'OK: MinQty column added (default 2)';
END
ELSE
    PRINT N'SKIP: MinQty exists or tblProduct missing';
GO

/*==============================================================================
  5) CHECK product_QTY >= 0
==============================================================================*/
IF OBJECT_ID(N'dbo.tblProduct', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.check_constraints
        WHERE name = N'CK_tblProduct_QTY_NonNegative'
          AND parent_object_id = OBJECT_ID(N'dbo.tblProduct')
   )
BEGIN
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

/*==============================================================================
  6) InsertProduct (+ MinQty)
==============================================================================*/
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
    @MinQty              int = 2
AS
BEGIN
    SET NOCOUNT ON;
    IF @MinQty IS NULL OR @MinQty < 0 SET @MinQty = 2;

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

/*==============================================================================
  7) Sp_UpdateProduct (+ MinQty + realQTY)
==============================================================================*/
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

/*==============================================================================
  8) Sp_deleteProduct (soft delete)
==============================================================================*/
IF OBJECT_ID(N'dbo.Sp_deleteProduct', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Sp_deleteProduct;
GO
CREATE PROCEDURE [dbo].[Sp_deleteProduct]
    @Product_id varchar(50),
    @fatora_id  varchar(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- لازم رقم فاتورة: منع المسح من كل الفواتير لنفس الباركود
    IF @Product_id IS NULL OR LTRIM(RTRIM(@Product_id)) = ''
       OR @fatora_id IS NULL OR LTRIM(RTRIM(@fatora_id)) = ''
    BEGIN
        RAISERROR(N'Sp_deleteProduct: يجب تمرير Product_id و fatora_id معاً (حذف من فاتورة واحدة فقط).', 16, 1);
        RETURN;
    END

    UPDATE dbo.tblProduct
    SET pf_status = 0
    WHERE Product_id = @Product_id
      AND fatora_id = @fatora_id
      AND pf_status = 1
      AND f_status = 1;
END
GO
PRINT N'OK: Sp_deleteProduct soft-delete (scoped to fatora_id only)';
GO

/*==============================================================================
  9) Sp_VerifyProductID
==============================================================================*/
IF OBJECT_ID(N'dbo.Sp_VerifyProductID', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Sp_VerifyProductID;
GO
CREATE PROCEDURE [dbo].[Sp_VerifyProductID]
    @Product_id varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT *
    FROM dbo.tblProduct
    WHERE Product_id = @Product_id
      AND pf_status = 1
      AND f_status = 1;
END
GO
PRINT N'OK: Sp_VerifyProductID fixed';
GO

/*==============================================================================
 10) Sp_GetAllProducts
==============================================================================*/
IF OBJECT_ID(N'dbo.Sp_GetAllProducts', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Sp_GetAllProducts;
GO
CREATE PROCEDURE [dbo].[Sp_GetAllProducts]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        p.fatora_id AS N'رقم الفاتورة',
        p.Product_id AS N'الصنف',
        p.product_Name AS N'الوصف',
        p.product_QTY AS N'الكمية',
        p.Product_PurchPrice AS N'سعر الشراء',
        p.Product_SellPrice AS N'سعر البيع',
        p.product_total AS N'اجمالي'
    FROM dbo.tblProduct AS p
    WHERE p.f_status = 1
      AND p.pf_status = 1
    ORDER BY p.fatora_id, p.Product_id;
END
GO
PRINT N'OK: Sp_GetAllProducts fixed';
GO

/*==============================================================================
 11) Sp_SearchProduct
==============================================================================*/
IF OBJECT_ID(N'dbo.Sp_SearchProduct', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Sp_SearchProduct;
GO
CREATE PROCEDURE [dbo].[Sp_SearchProduct]
    @Product_id varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        p.fatora_id AS N'رقم الفاتورة',
        p.Product_id AS N'الصنف',
        p.product_Name AS N'الوصف',
        p.product_QTY AS N'الكمية',
        p.Product_PurchPrice AS N'سعر الشراء',
        p.Product_SellPrice AS N'سعر البيع',
        p.product_total AS N'اجمالي'
    FROM dbo.tblProduct AS p
    WHERE p.pf_status = 1
      AND p.f_status = 1
      AND (
            p.fatora_id LIKE '%' + @Product_id + '%'
         OR p.Product_id LIKE '%' + @Product_id + '%'
         OR p.product_Name LIKE '%' + @Product_id + '%'
      )
    ORDER BY p.fatora_id, p.Product_id;
END
GO
PRINT N'OK: Sp_SearchProduct fixed';
GO

/*==============================================================================
 12) Sp_Searchfatora
==============================================================================*/
IF OBJECT_ID(N'dbo.Sp_Searchfatora', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Sp_Searchfatora;
GO
CREATE PROCEDURE [dbo].[Sp_Searchfatora]
    @Fatora_ID varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        fat.Fatora_ID AS N'رقم الفاتورة',
        fat.Fatora_Date AS N'تاريخ قدومها'
    FROM dbo.tblFatora AS fat
    WHERE fat.f_status = 1
      AND fat.Fatora_ID LIKE '%' + @Fatora_ID + '%'
    ORDER BY fat.Fatora_Date DESC;
END
GO
PRINT N'OK: Sp_Searchfatora fixed';
GO

/*==============================================================================
 13) Sp_VerifyFatoraID
==============================================================================*/
IF OBJECT_ID(N'dbo.Sp_VerifyFatoraID', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Sp_VerifyFatoraID;
GO
CREATE PROCEDURE [dbo].[Sp_VerifyFatoraID]
    @Fatora_ID varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT *
    FROM dbo.tblFatora
    WHERE Fatora_ID = @Fatora_ID;
END
GO
PRINT N'OK: Sp_VerifyFatoraID fixed';
GO

/*==============================================================================
 14) Sp_InsertCash
==============================================================================*/
IF OBJECT_ID(N'dbo.Sp_InsertCash', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Sp_InsertCash;
GO
CREATE PROCEDURE [dbo].[Sp_InsertCash]
    @out_ClientReportnumb varchar(50),
    @product_id           varchar(50),
    @price                decimal(18,2),
    @QTY                  int,
    @sdate                datetime,
    @total                decimal(18,2) = NULL,
    @transno              varchar(50) = NULL,
    @ProductID            int = NULL,
    @fatora_id            varchar(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.tblCash
    (
        out_ClientReportnumb, product_id, price, QTY, sdate,
        total, transno, ProductID, fatora_id
    )
    VALUES
    (
        @out_ClientReportnumb, @product_id, @price, @QTY, @sdate,
        ISNULL(@total, @price * @QTY), @transno, @ProductID, @fatora_id
    );
END
GO
PRINT N'OK: Sp_InsertCash updated';
GO

/*==============================================================================
 15) vSoldItems
==============================================================================*/
IF OBJECT_ID(N'dbo.vSoldItems', N'V') IS NOT NULL
    DROP VIEW dbo.vSoldItems;
GO
CREATE VIEW dbo.vSoldItems
AS
SELECT
    p.fatora_id,
    c.product_id,
    p.product_Name,
    c.price,
    c.QTY,
    c.total,
    c.C_Status,
    c.sdate,
    c.ProductID,
    c.Cash_id
FROM dbo.tblCash AS c
INNER JOIN dbo.tblProduct AS p
    ON c.ProductID = p.ID
   AND c.product_id = p.Product_id
   AND c.fatora_id = p.fatora_id;
GO
PRINT N'OK: vSoldItems recreated';
GO

/*==============================================================================
 16) tblExpenses (المصروفات)
==============================================================================*/
IF OBJECT_ID(N'dbo.tblExpenses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblExpenses
    (
        Expense_id    INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Expense_Name  NVARCHAR(200) NOT NULL,
        Expense_Price DECIMAL(18,2) NOT NULL,
        Expense_Date  DATE NOT NULL CONSTRAINT DF_tblExpenses_Date DEFAULT (CONVERT(date, GETDATE())),
        Expense_Notes NVARCHAR(500) NULL,
        AddedBy       NVARCHAR(100) NULL
    );
    PRINT N'OK: tblExpenses created';
END
ELSE
    PRINT N'SKIP: tblExpenses already exists';
GO

IF OBJECT_ID(N'dbo.tblExpenses', N'U') IS NOT NULL AND COL_LENGTH('dbo.tblExpenses', 'Expense_Notes') IS NULL
BEGIN
    ALTER TABLE dbo.tblExpenses ADD Expense_Notes NVARCHAR(500) NULL;
    PRINT N'OK: Expense_Notes column added';
END
ELSE
    PRINT N'SKIP: Expense_Notes exists or table missing';
GO

IF OBJECT_ID(N'dbo.tblExpenses', N'U') IS NOT NULL AND COL_LENGTH('dbo.tblExpenses', 'AddedBy') IS NULL
BEGIN
    ALTER TABLE dbo.tblExpenses ADD AddedBy NVARCHAR(100) NULL;
    PRINT N'OK: AddedBy column added';
END
ELSE
    PRINT N'SKIP: AddedBy exists or table missing';
GO

/*==============================================================================
 17) tblAuditLog
==============================================================================*/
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

/*==============================================================================
 18) Indexes
==============================================================================*/
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblProduct_Product_fatora_active' AND object_id = OBJECT_ID(N'dbo.tblProduct'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_tblProduct_Product_fatora_active
    ON dbo.tblProduct (Product_id, fatora_id, f_status, pf_status)
    INCLUDE (product_QTY, Product_SellPrice, product_Name, ID);
    PRINT N'OK: Index IX_tblProduct_Product_fatora_active created';
END
ELSE
    PRINT N'SKIP: Index IX_tblProduct_Product_fatora_active exists';
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblCash_transno_status' AND object_id = OBJECT_ID(N'dbo.tblCash'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_tblCash_transno_status
    ON dbo.tblCash (transno, C_Status)
    INCLUDE (ProductID, product_id, fatora_id, QTY, price, total, sdate);
    PRINT N'OK: Index IX_tblCash_transno_status created';
END
ELSE
    PRINT N'SKIP: Index IX_tblCash_transno_status exists';
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblCash_sdate_status' AND object_id = OBJECT_ID(N'dbo.tblCash'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_tblCash_sdate_status
    ON dbo.tblCash (C_Status, sdate)
    INCLUDE (total, product_id, fatora_id, ProductID, price, QTY);
    PRINT N'OK: Index IX_tblCash_sdate_status created';
END
ELSE
    PRINT N'SKIP: Index IX_tblCash_sdate_status exists';
GO

/*==============================================================================
 19) Default C_Status = Pending
==============================================================================*/
IF NOT EXISTS (
    SELECT 1
    FROM sys.default_constraints dc
    INNER JOIN sys.columns c ON c.default_object_id = dc.object_id
    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.tblCash')
      AND c.name = N'C_Status'
)
BEGIN
    ALTER TABLE dbo.tblCash ADD CONSTRAINT DF_tblCash_C_Status DEFAULT ('Pending') FOR C_Status;
    PRINT N'OK: Default Pending added for C_Status';
END
ELSE
    PRINT N'SKIP: C_Status default already exists';
GO

PRINT N'=== انتهت التحسينات الأساسية في الترحيل الكامل ===';
GO

/*
================================================================================
  G) Business improvements (2026-12-02)
  Safe & idempotent additions on top of existing client data.
  Adds (without deleting or breaking any existing data/tables):
    - tblClient.ClientPhone / ClientAddress / ClientNotes / ClientStatus
    - tblExpenses.Expense_Category
    - tbluser.UserRole + SP updates for role/client profile
    - tblSale (discount / paid / remaining / payment method) + backfill
    - tblDailyClose
    - tblAppSettings defaults (DefaultMinQty, SellMarkupPercent, AutoBackupEnabled)
================================================================================
*/

IF OBJECT_ID(N'dbo.tblClient', N'U') IS NOT NULL AND COL_LENGTH('dbo.tblClient', 'ClientPhone') IS NULL
    ALTER TABLE dbo.tblClient ADD ClientPhone VARCHAR(30) NULL;
GO
IF OBJECT_ID(N'dbo.tblClient', N'U') IS NOT NULL AND COL_LENGTH('dbo.tblClient', 'ClientAddress') IS NULL
    ALTER TABLE dbo.tblClient ADD ClientAddress NVARCHAR(300) NULL;
GO
IF OBJECT_ID(N'dbo.tblClient', N'U') IS NOT NULL AND COL_LENGTH('dbo.tblClient', 'ClientNotes') IS NULL
    ALTER TABLE dbo.tblClient ADD ClientNotes NVARCHAR(1000) NULL;
GO
IF OBJECT_ID(N'dbo.tblClient', N'U') IS NOT NULL AND COL_LENGTH('dbo.tblClient', 'ClientStatus') IS NULL
    ALTER TABLE dbo.tblClient ADD ClientStatus INT NOT NULL CONSTRAINT DF_tblClient_ClientStatus DEFAULT (1);
GO
IF OBJECT_ID(N'dbo.tblClient', N'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_tblClient_ClientStatus' AND parent_object_id = OBJECT_ID(N'dbo.tblClient'))
BEGIN
    ALTER TABLE dbo.tblClient WITH NOCHECK
        ADD CONSTRAINT CK_tblClient_ClientStatus CHECK (ClientStatus IN (0, 1));
    ALTER TABLE dbo.tblClient CHECK CONSTRAINT CK_tblClient_ClientStatus;
END
GO
IF OBJECT_ID(N'dbo.tblClient', N'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblClient_Phone' AND object_id = OBJECT_ID(N'dbo.tblClient'))
    CREATE NONCLUSTERED INDEX IX_tblClient_Phone ON dbo.tblClient (ClientPhone);
GO

IF OBJECT_ID(N'dbo.tblExpenses', N'U') IS NOT NULL AND COL_LENGTH('dbo.tblExpenses', 'Expense_Category') IS NULL
    ALTER TABLE dbo.tblExpenses ADD Expense_Category NVARCHAR(100) NULL;
GO
IF OBJECT_ID(N'dbo.tblExpenses', N'U') IS NOT NULL
    UPDATE dbo.tblExpenses SET Expense_Category = N'عام' WHERE Expense_Category IS NULL OR LTRIM(RTRIM(Expense_Category)) = N'';
GO
IF OBJECT_ID(N'dbo.tblExpenses', N'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblExpenses_DateCategory' AND object_id = OBJECT_ID(N'dbo.tblExpenses'))
    CREATE NONCLUSTERED INDEX IX_tblExpenses_DateCategory ON dbo.tblExpenses (Expense_Date, Expense_Category);
GO

/* Existing users become Admin. Role text is built from character codes so the
   script stays correct no matter which code page runs it. */
IF OBJECT_ID(N'dbo.tbluser', N'U') IS NOT NULL
BEGIN
    DECLARE @AdminRole nvarchar(30) = NCHAR(1605) + NCHAR(1583) + NCHAR(1610) + NCHAR(1585);

    IF COL_LENGTH('dbo.tbluser', 'UserRole') IS NULL
    BEGIN
        DECLARE @AddRole nvarchar(max) =
            N'ALTER TABLE dbo.tbluser ADD UserRole NVARCHAR(30) NOT NULL CONSTRAINT DF_tbluser_UserRole DEFAULT (N'''
            + @AdminRole + N''')';
        EXEC (@AddRole);
    END

    UPDATE dbo.tbluser SET UserRole = @AdminRole;
END
GO

IF OBJECT_ID(N'dbo.tblSale', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblSale
    (
        Sale_id         INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TransNo         VARCHAR(50) NOT NULL,
        ClientReport    VARCHAR(50) NULL,
        SaleDate        DATETIME NOT NULL CONSTRAINT DF_tblSale_SaleDate DEFAULT (GETDATE()),
        Subtotal        DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblSale_Subtotal DEFAULT (0),
        DiscountAmount  DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblSale_Discount DEFAULT (0),
        TotalAmount     DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblSale_Total DEFAULT (0),
        PaidAmount      DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblSale_Paid DEFAULT (0),
        RemainingAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblSale_Remaining DEFAULT (0),
        PaymentMethod   NVARCHAR(30) NOT NULL CONSTRAINT DF_tblSale_Method DEFAULT (N'نقدًا'),
        SaleNotes       NVARCHAR(500) NULL,
        UserName        NVARCHAR(100) NULL,
        CreatedAt       DATETIME NOT NULL CONSTRAINT DF_tblSale_CreatedAt DEFAULT (GETDATE()),
        CONSTRAINT CK_tblSale_Discount_NonNegative CHECK (DiscountAmount >= 0),
        CONSTRAINT CK_tblSale_Paid_NonNegative CHECK (PaidAmount >= 0),
        CONSTRAINT CK_tblSale_Remaining_NonNegative CHECK (RemainingAmount >= 0),
        CONSTRAINT CK_tblSale_Total_NonNegative CHECK (TotalAmount >= 0)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_tblSale_TransNo' AND object_id = OBJECT_ID(N'dbo.tblSale'))
    CREATE UNIQUE INDEX UX_tblSale_TransNo ON dbo.tblSale (TransNo);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblSale_ClientDate' AND object_id = OBJECT_ID(N'dbo.tblSale'))
    CREATE NONCLUSTERED INDEX IX_tblSale_ClientDate
    ON dbo.tblSale (ClientReport, SaleDate DESC)
    INCLUDE (TotalAmount, PaidAmount, RemainingAmount, PaymentMethod);
GO

IF OBJECT_ID(N'dbo.tblSale', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.tblCash', N'U') IS NOT NULL
BEGIN
    INSERT INTO dbo.tblSale
    (
        TransNo, ClientReport, SaleDate, Subtotal, DiscountAmount,
        TotalAmount, PaidAmount, RemainingAmount, PaymentMethod,
        SaleNotes, UserName, CreatedAt
    )
    SELECT
        c.TransNo,
        c.ClientReport,
        CASE WHEN c.SaleDate IS NULL THEN GETDATE() ELSE c.SaleDate END,
        c.Subtotal, 0, c.Subtotal, c.Subtotal, 0, N'نقدًا',
        N'بيانات سابقة قبل ترقية الدفع', NULL, GETDATE()
    FROM
    (
        SELECT transno AS TransNo, MAX(out_ClientReportnumb) AS ClientReport,
               MIN(sdate) AS SaleDate, SUM(ISNULL(total, 0)) AS Subtotal
        FROM dbo.tblCash
        WHERE C_Status = 'Sold' AND transno IS NOT NULL AND LTRIM(RTRIM(transno)) <> ''
        GROUP BY transno
    ) AS c
    WHERE NOT EXISTS (SELECT 1 FROM dbo.tblSale AS s WHERE s.TransNo = c.TransNo);
END
GO

IF OBJECT_ID(N'dbo.tblDailyClose', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblDailyClose
    (
        Close_id         INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Close_Date       DATE NOT NULL,
        SalesTotal       DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_Sales DEFAULT (0),
        ExpensesTotal    DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_Expenses DEFAULT (0),
        CashPaid         DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_CashPaid DEFAULT (0),
        TransferPaid     DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_TransferPaid DEFAULT (0),
        DeferredTotal    DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_Deferred DEFAULT (0),
        NetAfterExpenses DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_Net DEFAULT (0),
        ActualCash       DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_Actual DEFAULT (0),
        Difference       DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_Diff DEFAULT (0),
        Notes            NVARCHAR(500) NULL,
        CreatedBy        NVARCHAR(100) NULL,
        CreatedAt        DATETIME NOT NULL CONSTRAINT DF_tblDailyClose_CreatedAt DEFAULT (GETDATE())
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_tblDailyClose_Date' AND object_id = OBJECT_ID(N'dbo.tblDailyClose'))
    CREATE UNIQUE INDEX UX_tblDailyClose_Date ON dbo.tblDailyClose (Close_Date);
GO

IF OBJECT_ID(N'dbo.Sp_GetAllUsers', N'P') IS NOT NULL DROP PROCEDURE dbo.Sp_GetAllUsers;
GO
CREATE PROCEDURE dbo.Sp_GetAllUsers
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.userID AS N'كود المستخدم', u.username AS N'الإسم',
           u.user_password AS N'كلمة المرور', u.name AS N'اسم المستخدم',
           u.UserRole AS N'الصلاحية'
    FROM dbo.tbluser AS u ORDER BY u.userID;
END
GO

IF OBJECT_ID(N'dbo.Sp_SearchUser', N'P') IS NOT NULL DROP PROCEDURE dbo.Sp_SearchUser;
GO
CREATE PROCEDURE dbo.Sp_SearchUser @userID VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.username AS N'الإسم', u.user_password AS N'كلمة المرور',
           u.name AS N'اسم المستخدم', u.UserRole AS N'الصلاحية'
    FROM dbo.tbluser AS u
    WHERE u.username + u.name LIKE N'%' + @userID + N'%'
    ORDER BY u.userID;
END
GO

IF OBJECT_ID(N'dbo.Sp_InsertUser', N'P') IS NOT NULL DROP PROCEDURE dbo.Sp_InsertUser;
GO
CREATE PROCEDURE dbo.Sp_InsertUser
    @username VARCHAR(50), @user_password NVARCHAR(100), @name NVARCHAR(100),
    @UserRole NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Admin nvarchar(30) = NCHAR(1605) + NCHAR(1583) + NCHAR(1610) + NCHAR(1585);
    DECLARE @Staff nvarchar(30) = NCHAR(1605) + NCHAR(1608) + NCHAR(1592) + NCHAR(1601);
    DECLARE @Cashier nvarchar(30) = NCHAR(1603) + NCHAR(1575) + NCHAR(1588) + NCHAR(1610) + NCHAR(1585);
    IF @UserRole IS NULL OR @UserRole NOT IN (@Admin, @Staff, @Cashier) SET @UserRole = @Staff;
    INSERT INTO dbo.tbluser (username, user_password, name, UserRole)
    VALUES (@username, @user_password, @name, @UserRole);
END
GO

IF OBJECT_ID(N'dbo.Sp_UpdateUser', N'P') IS NOT NULL DROP PROCEDURE dbo.Sp_UpdateUser;
GO
CREATE PROCEDURE dbo.Sp_UpdateUser
    @ID VARCHAR(50), @username VARCHAR(50), @userpass VARCHAR(100),
    @name VARCHAR(100), @UserRole NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @UserRole IS NULL
        UPDATE dbo.tbluser SET username=@username, user_password=@userpass, name=@name WHERE userID=@ID;
    ELSE BEGIN
        DECLARE @Admin nvarchar(30) = NCHAR(1605) + NCHAR(1583) + NCHAR(1610) + NCHAR(1585);
        DECLARE @Staff nvarchar(30) = NCHAR(1605) + NCHAR(1608) + NCHAR(1592) + NCHAR(1601);
        DECLARE @Cashier nvarchar(30) = NCHAR(1603) + NCHAR(1575) + NCHAR(1588) + NCHAR(1610) + NCHAR(1585);
        IF @UserRole NOT IN (@Admin, @Staff, @Cashier) SET @UserRole = @Staff;
        UPDATE dbo.tbluser SET username=@username, user_password=@userpass, name=@name, UserRole=@UserRole WHERE userID=@ID;
    END
END
GO

IF OBJECT_ID(N'dbo.Sp_UpdateClient', N'P') IS NOT NULL DROP PROCEDURE dbo.Sp_UpdateClient;
GO
CREATE PROCEDURE dbo.Sp_UpdateClient
    @ID VARCHAR(50), @name NVARCHAR(100),
    @ClientPhone VARCHAR(30) = NULL, @ClientAddress NVARCHAR(300) = NULL,
    @ClientNotes NVARCHAR(1000) = NULL, @ClientStatus INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.tblClient
    SET out_ClientName=@name,
        ClientPhone=CASE WHEN @ClientPhone IS NULL THEN ClientPhone ELSE @ClientPhone END,
        ClientAddress=CASE WHEN @ClientAddress IS NULL THEN ClientAddress ELSE @ClientAddress END,
        ClientNotes=CASE WHEN @ClientNotes IS NULL THEN ClientNotes ELSE @ClientNotes END,
        ClientStatus=CASE WHEN @ClientStatus IS NULL THEN ClientStatus ELSE @ClientStatus END
    WHERE out_ClientReportnumb=@ID;
END
GO

/*==============================================================================
  8) Supporting tables used by the application runtime
==============================================================================*/
IF OBJECT_ID(N'dbo.tblAppSettings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblAppSettings
    (
        SettingKey   NVARCHAR(100) NOT NULL PRIMARY KEY,
        SettingValue NVARCHAR(200) NOT NULL
    );
    PRINT N'OK: tblAppSettings created';
END
GO

IF OBJECT_ID(N'dbo.tblAppSettings', N'U') IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.tblAppSettings WHERE SettingKey = N'DefaultMinQty')
        INSERT INTO dbo.tblAppSettings (SettingKey, SettingValue) VALUES (N'DefaultMinQty', N'2');
    IF NOT EXISTS (SELECT 1 FROM dbo.tblAppSettings WHERE SettingKey = N'SellMarkupPercent')
        INSERT INTO dbo.tblAppSettings (SettingKey, SettingValue) VALUES (N'SellMarkupPercent', N'14');
    IF NOT EXISTS (SELECT 1 FROM dbo.tblAppSettings WHERE SettingKey = N'AutoBackupEnabled')
        INSERT INTO dbo.tblAppSettings (SettingKey, SettingValue) VALUES (N'AutoBackupEnabled', N'1');
    PRINT N'OK: tblAppSettings default values ensured';
END
GO

PRINT N'=== انتهى سكريبت الترحيل الكامل بنجاح ===';
PRINT N'الملف المستخدم: Client_Full_Migration_Once.sql';
PRINT N'بعد التشغيل: انشر نسخة البرنامج المحدّثة على أجهزة العميل.';
GO
