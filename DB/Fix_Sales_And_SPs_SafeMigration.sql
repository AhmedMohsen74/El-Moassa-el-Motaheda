/*
================================================================================
  InventoryDB - Safe Migration Script (يعمل مع داتا موجودة)
  التاريخ: 2026-11-27
  متوافق مع SQL Server 2012+
================================================================================

  تعليمات التشغيل عند العميل:
  1) خُد Backup كامل لـ InventoryDB
  2) افتح SQL Server Management Studio واتصل على سيرفر العميل
  3) اختار الداتابيز InventoryDB
  4) افتح الملف ده → Execute
  5) انشر نسخة البرنامج المحدّثة (InventoryOrder) على الأجهزة

  السكريبت آمن مع الداتا الموجودة:
  - لا يحذف جداول
  - لا يمسح صفوف
  - يعدل Procedures / Triggers / View / Indexes فقط
  - IF EXISTS قبل أي إنشاء

--------------------------------------------------------------------------------
  التعديلات الموجودة في السكريبت:
  1) ComputTotal: يحسب total للصفوف المتأثرة فقط (مش الجدول كله)
  2) حذف TryCutStock_* لو موجودة (كانت ممكن تخصم المخزون مرتين)
  3) Sp_GetAllFatora: كان فيه where Fatora_ID=1 وبيكسر على أرقام الفواتير الكبيرة
  4) InsertProduct: @Product_id و @fatora_id بصيغة varchar زي الأعمدة
  5) Sp_deleteProduct: حذف ناعم + باراميتر اختياري @fatora_id
  6) Sp_VerifyProductID / Sp_GetAllProducts / Sp_SearchProduct / Sp_Searchfatora
  7) Sp_VerifyFatoraID varchar
  8) Sp_InsertCash محدّث بشكل متوافق
  9) vSoldItems: ربط صحيح عبر ProductID = ID
 10) إنشاء tblExpenses لو مش موجود (شاشة المصروفات)
 11) Indexes للأداء على البيع والبحث
 12) Default C_Status = Pending لو مش موجود
================================================================================
*/

USE [InventoryDB];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

PRINT N'=== بدء سكريبت إصلاح المبيعات والـ SPs ===';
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
  4) InsertProduct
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
    @fatora_id           varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.tblProduct
    (
        Product_id, product_Name, product_QTY, realQTY,
        Product_PurchPrice, Product_SellPrice, product_total, fatora_id
    )
    VALUES
    (
        @Product_id, @product_Name, @product_QTY, @realQTY,
        @Product_PurchPrice, @Product_SellPrice, @product_total, @fatora_id
    );
END
GO
PRINT N'OK: InsertProduct fixed';
GO

/*==============================================================================
  5) Sp_deleteProduct (soft delete)
==============================================================================*/
IF OBJECT_ID(N'dbo.Sp_deleteProduct', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Sp_deleteProduct;
GO
CREATE PROCEDURE [dbo].[Sp_deleteProduct]
    @Product_id varchar(50),
    @fatora_id  varchar(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @fatora_id IS NULL OR LTRIM(RTRIM(@fatora_id)) = ''
    BEGIN
        UPDATE dbo.tblProduct
        SET pf_status = 0
        WHERE Product_id = @Product_id
          AND pf_status = 1
          AND f_status = 1;
    END
    ELSE
    BEGIN
        UPDATE dbo.tblProduct
        SET pf_status = 0
        WHERE Product_id = @Product_id
          AND fatora_id = @fatora_id
          AND pf_status = 1
          AND f_status = 1;
    END
END
GO
PRINT N'OK: Sp_deleteProduct soft-delete';
GO

/*==============================================================================
  6) Sp_VerifyProductID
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
  7) Sp_GetAllProducts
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
  8) Sp_SearchProduct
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
  9) Sp_Searchfatora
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
 10) Sp_VerifyFatoraID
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
 11) Sp_InsertCash (متوافق للخلف + حقول اختيارية)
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
 12) vSoldItems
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
 13) tblExpenses (المصروفات)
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

-- أعمدة إضافية بأمان لو الجدول موجود من قبل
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
 14) Indexes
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
 15) Default C_Status = Pending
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

PRINT N'=== انتهى السكريبت بنجاح ===';
PRINT N'بعد التشغيل: انشر نسخة البرنامج المحدّثة على أجهزة العميل.';
GO
