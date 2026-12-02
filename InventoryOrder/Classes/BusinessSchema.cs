using System;
using System.Data.SqlClient;

namespace InventoryOrder.Classes
{
    /// <summary>
    /// Idempotent runtime safety net for the business improvements.
    /// The authoritative client script is DB\Client_Full_Migration_Once.sql.
    /// This helper only creates the same columns/tables/backfill if an operator
    /// opens an updated build before running the SQL file manually.
    /// </summary>
    public static class BusinessSchema
    {
        private static bool _ensured;

        public static void Ensure()
        {
            if (_ensured)
                return;

            const string script = @"
IF OBJECT_ID(N'dbo.tblClient', N'U') IS NOT NULL AND COL_LENGTH('dbo.tblClient', 'ClientPhone') IS NULL
    ALTER TABLE dbo.tblClient ADD ClientPhone VARCHAR(30) NULL;
IF OBJECT_ID(N'dbo.tblClient', N'U') IS NOT NULL AND COL_LENGTH('dbo.tblClient', 'ClientAddress') IS NULL
    ALTER TABLE dbo.tblClient ADD ClientAddress NVARCHAR(300) NULL;
IF OBJECT_ID(N'dbo.tblClient', N'U') IS NOT NULL AND COL_LENGTH('dbo.tblClient', 'ClientNotes') IS NULL
    ALTER TABLE dbo.tblClient ADD ClientNotes NVARCHAR(1000) NULL;
IF OBJECT_ID(N'dbo.tblClient', N'U') IS NOT NULL AND COL_LENGTH('dbo.tblClient', 'ClientStatus') IS NULL
    ALTER TABLE dbo.tblClient ADD ClientStatus INT NOT NULL CONSTRAINT DF_tblClient_ClientStatus DEFAULT (1);

IF OBJECT_ID(N'dbo.tblProduct', N'U') IS NOT NULL AND COL_LENGTH('dbo.tblProduct', 'MinQty') IS NULL
    ALTER TABLE dbo.tblProduct ADD MinQty INT NOT NULL CONSTRAINT DF_tblProduct_MinQty DEFAULT (2);

IF OBJECT_ID(N'dbo.tblExpenses', N'U') IS NOT NULL AND COL_LENGTH('dbo.tblExpenses', 'Expense_Category') IS NULL
    ALTER TABLE dbo.tblExpenses ADD Expense_Category NVARCHAR(100) NULL;
IF OBJECT_ID(N'dbo.tblExpenses', N'U') IS NOT NULL
    UPDATE dbo.tblExpenses SET Expense_Category = N'عام'
    WHERE Expense_Category IS NULL OR LTRIM(RTRIM(Expense_Category)) = N'';

IF OBJECT_ID(N'dbo.tbluser', N'U') IS NOT NULL AND COL_LENGTH('dbo.tbluser', 'UserRole') IS NULL
    ALTER TABLE dbo.tbluser ADD UserRole NVARCHAR(30) NOT NULL CONSTRAINT DF_tbluser_UserRole DEFAULT (N'مدير');

IF OBJECT_ID(N'dbo.tblSale', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblSale
    (
        Sale_id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TransNo VARCHAR(50) NOT NULL,
        ClientReport VARCHAR(50) NULL,
        SaleDate DATETIME NOT NULL CONSTRAINT DF_tblSale_SaleDate DEFAULT (GETDATE()),
        Subtotal DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblSale_Subtotal DEFAULT (0),
        DiscountAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblSale_Discount DEFAULT (0),
        TotalAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblSale_Total DEFAULT (0),
        PaidAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblSale_Paid DEFAULT (0),
        RemainingAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblSale_Remaining DEFAULT (0),
        PaymentMethod NVARCHAR(30) NOT NULL CONSTRAINT DF_tblSale_Method DEFAULT (N'نقدًا'),
        SaleNotes NVARCHAR(500) NULL,
        UserName NVARCHAR(100) NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_tblSale_CreatedAt DEFAULT (GETDATE()),
        CONSTRAINT CK_tblSale_Discount_NonNegative CHECK (DiscountAmount >= 0),
        CONSTRAINT CK_tblSale_Paid_NonNegative CHECK (PaidAmount >= 0),
        CONSTRAINT CK_tblSale_Remaining_NonNegative CHECK (RemainingAmount >= 0),
        CONSTRAINT CK_tblSale_Total_NonNegative CHECK (TotalAmount >= 0)
    );
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_tblSale_TransNo' AND object_id = OBJECT_ID(N'dbo.tblSale'))
    CREATE UNIQUE INDEX UX_tblSale_TransNo ON dbo.tblSale (TransNo);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblSale_ClientDate' AND object_id = OBJECT_ID(N'dbo.tblSale'))
    CREATE NONCLUSTERED INDEX IX_tblSale_ClientDate ON dbo.tblSale (ClientReport, SaleDate DESC) INCLUDE (TotalAmount, PaidAmount, RemainingAmount, PaymentMethod);

IF OBJECT_ID(N'dbo.tblSale', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.tblCash', N'U') IS NOT NULL
BEGIN
    INSERT INTO dbo.tblSale
    (
        TransNo, ClientReport, SaleDate, Subtotal, DiscountAmount,
        TotalAmount, PaidAmount, RemainingAmount, PaymentMethod,
        SaleNotes, UserName, CreatedAt
    )
    SELECT c.TransNo, c.ClientReport,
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

IF OBJECT_ID(N'dbo.tblDailyClose', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblDailyClose
    (
        Close_id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Close_Date DATE NOT NULL,
        SalesTotal DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_Sales DEFAULT (0),
        ExpensesTotal DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_Expenses DEFAULT (0),
        CashPaid DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_CashPaid DEFAULT (0),
        TransferPaid DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_TransferPaid DEFAULT (0),
        DeferredTotal DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_Deferred DEFAULT (0),
        NetAfterExpenses DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_Net DEFAULT (0),
        ActualCash DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_Actual DEFAULT (0),
        Difference DECIMAL(18,2) NOT NULL CONSTRAINT DF_tblDailyClose_Diff DEFAULT (0),
        Notes NVARCHAR(500) NULL,
        CreatedBy NVARCHAR(100) NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_tblDailyClose_CreatedAt DEFAULT (GETDATE())
    );
END
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_tblDailyClose_Date' AND object_id = OBJECT_ID(N'dbo.tblDailyClose'))
    CREATE UNIQUE INDEX UX_tblDailyClose_Date ON dbo.tblDailyClose (Close_Date);
";

            using (SqlConnection cn = new SqlConnection(Db.CS))
            using (SqlCommand cmd = new SqlCommand(script, cn))
            {
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            _ensured = true;
        }
    }
}
