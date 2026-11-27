-- جدول المصروفات + أعمدة الملاحظات واسم المضيف
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tblExpenses]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[tblExpenses]
    (
        [Expense_id] INT IDENTITY(1,1) PRIMARY KEY,
        [Expense_Name] NVARCHAR(200) NOT NULL,
        [Expense_Price] DECIMAL(18, 2) NOT NULL,
        [Expense_Date] DATE NOT NULL DEFAULT (CONVERT(date, GETDATE())),
        [Expense_Notes] NVARCHAR(500) NULL,
        [AddedBy] NVARCHAR(100) NULL
    )
END
GO

IF COL_LENGTH('dbo.tblExpenses', 'Expense_Notes') IS NULL
    ALTER TABLE dbo.tblExpenses ADD Expense_Notes NVARCHAR(500) NULL;
GO

IF COL_LENGTH('dbo.tblExpenses', 'AddedBy') IS NULL
    ALTER TABLE dbo.tblExpenses ADD AddedBy NVARCHAR(100) NULL;
GO
