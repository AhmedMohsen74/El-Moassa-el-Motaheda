using System;
using System.Data.SqlClient;

namespace InventoryOrder.Classes
{
    public static class AuditLog
    {
        public static void Write(string actionName, string entityName = null, string entityKey = null, string details = null)
        {
            try
            {
                string user = null;
                try
                {
                    if (!string.IsNullOrWhiteSpace(Forms.Login.empname))
                        user = Forms.Login.empname.Trim();
                }
                catch { }

                if (string.IsNullOrWhiteSpace(user))
                    user = Environment.UserName;

                using (SqlConnection cn = new SqlConnection(Db.CS))
                using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID(N'dbo.tblAuditLog', N'U') IS NULL RETURN;
INSERT INTO dbo.tblAuditLog (UserName, ActionName, EntityName, EntityKey, Details)
VALUES (@user, @action, @entity, @key, @details);", cn))
                {
                    cmd.Parameters.AddWithValue("@user", (object)user ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@action", actionName ?? "");
                    cmd.Parameters.AddWithValue("@entity", (object)entityName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@key", (object)entityKey ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@details",
                        string.IsNullOrWhiteSpace(details) ? (object)DBNull.Value : details);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // لا نكسر العملية الأساسية لو فشل التسجيل
            }
        }
    }
}
