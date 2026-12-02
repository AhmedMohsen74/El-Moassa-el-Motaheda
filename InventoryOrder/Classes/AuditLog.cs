using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace InventoryOrder.Classes
{
    public static class AuditLog
    {
        private static readonly Dictionary<string, string> ActionAr = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "SaleConfirm", "تأكيد بيع" },
            { "SaleConfirmPrint", "تأكيد بيع وطباعة" },
            { "ProductAdd", "إضافة منتج" },
            { "ProductUpdate", "تعديل منتج" },
            { "ProductDelete", "حذف منتج" },
            { "ProductRestore", "استرجاع منتج" },
            { "FatoraDelete", "حذف فاتورة" },
            { "FatoraRestore", "استرجاع فاتورة" },
            { "ExpenseAdd", "إضافة مصروف" },
            { "ExpenseDelete", "حذف مصروف" },
            { "ExpenseUpdate", "تعديل مصروف" },
            { "SalePaymentConfirm", "تأكيد بيع مع الدفع" },
            { "ClientProfileUpdate", "تعديل ملف عميل" },
            { "DailyCloseSave", "حفظ قفل يومي" },
            { "PurchaseReorderExport", "تصدير مقترح الشراء" },
            { "PendingSaleResume", "استئناف عملية معلقة" },
            { "PendingSaleDiscard", "إلغاء عملية معلقة" },
            { "UserRoleUpdate", "تعديل صلاحية مستخدم" },
            { "BackupAuto", "نسخة احتياطية تلقائية" },
            { "BackupManual", "نسخة احتياطية يدوية" },
        };

        private static readonly Dictionary<string, string> EntityAr = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Cash", "بيع سريع" },
            { "Product", "منتج" },
            { "Fatora", "فاتورة" },
            { "Expenses", "مصروفات" },
            { "Client", "عميل" },
            { "Stock", "مخزون" },
            { "DailyClose", "قفل يومي" },
            { "Database", "قاعدة البيانات" },
            { "User", "مستخدم" },
        };

        public static void EnsureTable()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(Db.CS))
                using (SqlCommand cmd = new SqlCommand(@"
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
END", cn))
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
            }
        }

        public static string ToArabicAction(string actionName)
        {
            if (string.IsNullOrWhiteSpace(actionName)) return actionName;
            string ar;
            return ActionAr.TryGetValue(actionName.Trim(), out ar) ? ar : actionName;
        }

        public static string ToArabicEntity(string entityName)
        {
            if (string.IsNullOrWhiteSpace(entityName)) return entityName;
            string ar;
            return EntityAr.TryGetValue(entityName.Trim(), out ar) ? ar : entityName;
        }

        public static void Write(string actionName, string entityName = null, string entityKey = null, string details = null)
        {
            try
            {
                EnsureTable();

                string user = null;
                try
                {
                    if (!string.IsNullOrWhiteSpace(Forms.Login.empname))
                        user = Forms.Login.empname.Trim();
                }
                catch { }

                if (string.IsNullOrWhiteSpace(user))
                    user = Environment.UserName;

                string actionAr = ToArabicAction(actionName);
                string entityAr = ToArabicEntity(entityName);

                using (SqlConnection cn = new SqlConnection(Db.CS))
                using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO dbo.tblAuditLog (UserName, ActionName, EntityName, EntityKey, Details)
VALUES (@user, @action, @entity, @key, @details);", cn))
                {
                    cmd.Parameters.AddWithValue("@user", (object)user ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@action", actionAr ?? "");
                    cmd.Parameters.AddWithValue("@entity", (object)entityAr ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@key", (object)entityKey ?? DBNull.Value);
                    string det = details;
                    if (!string.IsNullOrEmpty(det) && det.Length > 1000)
                        det = det.Substring(0, 1000);
                    cmd.Parameters.AddWithValue("@details",
                        string.IsNullOrWhiteSpace(det) ? (object)DBNull.Value : det);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
            }
        }

        public static DataTable Search(DateTime? day, string userName)
        {
            EnsureTable();
            DataTable dt = new DataTable();
            using (SqlConnection cn = new SqlConnection(Db.CS))
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = cn;
                // ترجمة القيم الإنجليزية القديمة + الجديدة للعرض بالعربي
                cmd.CommandText = @"
SELECT Audit_id AS [م],
       Audit_Date AS [التاريخ],
       UserName AS [المستخدم],
       CASE ActionName
            WHEN N'SaleConfirm' THEN N'تأكيد بيع'
            WHEN N'SaleConfirmPrint' THEN N'تأكيد بيع وطباعة'
            WHEN N'ProductAdd' THEN N'إضافة منتج'
            WHEN N'ProductUpdate' THEN N'تعديل منتج'
            WHEN N'ProductDelete' THEN N'حذف منتج'
            WHEN N'ProductRestore' THEN N'استرجاع منتج'
            WHEN N'FatoraDelete' THEN N'حذف فاتورة'
            WHEN N'FatoraRestore' THEN N'استرجاع فاتورة'
            WHEN N'ExpenseAdd' THEN N'إضافة مصروف'
            WHEN N'ExpenseDelete' THEN N'حذف مصروف'
            WHEN N'ExpenseUpdate' THEN N'تعديل مصروف'
            WHEN N'SalePaymentConfirm' THEN N'تأكيد بيع مع الدفع'
            WHEN N'ClientProfileUpdate' THEN N'تعديل ملف عميل'
            WHEN N'DailyCloseSave' THEN N'حفظ قفل يومي'
            WHEN N'PurchaseReorderExport' THEN N'تصدير مقترح الشراء'
            WHEN N'PendingSaleResume' THEN N'استئناف عملية معلقة'
            WHEN N'PendingSaleDiscard' THEN N'إلغاء عملية معلقة'
            WHEN N'UserRoleUpdate' THEN N'تعديل صلاحية مستخدم'
            WHEN N'BackupAuto' THEN N'نسخة احتياطية تلقائية'
            WHEN N'BackupManual' THEN N'نسخة احتياطية يدوية'
            ELSE ActionName
       END AS [العملية],
       CASE EntityName
            WHEN N'Cash' THEN N'بيع سريع'
            WHEN N'Product' THEN N'منتج'
            WHEN N'Fatora' THEN N'فاتورة'
            WHEN N'Expenses' THEN N'مصروفات'
            WHEN N'Client' THEN N'عميل'
            WHEN N'Stock' THEN N'مخزون'
            WHEN N'DailyClose' THEN N'قفل يومي'
            WHEN N'Database' THEN N'قاعدة البيانات'
            WHEN N'User' THEN N'مستخدم'
            ELSE EntityName
       END AS [النوع],
       EntityKey AS [المفتاح],
       Details AS [التفاصيل]
FROM dbo.tblAuditLog
WHERE (@day IS NULL OR CONVERT(date, Audit_Date) = CONVERT(date, @day))
  AND (@user = N'' OR UserName LIKE N'%' + @user + N'%')
ORDER BY Audit_Date DESC, Audit_id DESC";
                cmd.Parameters.AddWithValue("@day", day.HasValue ? (object)day.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@user", string.IsNullOrWhiteSpace(userName) ? "" : userName.Trim());
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}
