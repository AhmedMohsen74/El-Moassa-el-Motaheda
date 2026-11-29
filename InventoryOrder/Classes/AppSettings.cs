using System;
using System.Data.SqlClient;

namespace InventoryOrder.Classes
{
    public static class AppSettings
    {
        private const string DefaultMinQtyKey = "DefaultMinQty";
        private const int FallbackMinQty = 2;

        public static void EnsureTable()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(Db.CS))
                using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID(N'dbo.tblAppSettings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblAppSettings
    (
        SettingKey   NVARCHAR(100) NOT NULL PRIMARY KEY,
        SettingValue NVARCHAR(200) NOT NULL
    );
END

IF NOT EXISTS (SELECT 1 FROM dbo.tblAppSettings WHERE SettingKey = N'DefaultMinQty')
    INSERT INTO dbo.tblAppSettings (SettingKey, SettingValue) VALUES (N'DefaultMinQty', N'2');
", cn))
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
            }
        }

        public static int GetDefaultMinQty()
        {
            try
            {
                EnsureTable();
                using (SqlConnection cn = new SqlConnection(Db.CS))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT SettingValue FROM dbo.tblAppSettings WHERE SettingKey = @k", cn))
                {
                    cmd.Parameters.AddWithValue("@k", DefaultMinQtyKey);
                    cn.Open();
                    object v = cmd.ExecuteScalar();
                    int n;
                    if (v != null && v != DBNull.Value && int.TryParse(v.ToString(), out n) && n >= 0)
                        return n;
                }
            }
            catch
            {
            }
            return FallbackMinQty;
        }

        public static void SetDefaultMinQty(int value)
        {
            if (value < 0) value = 0;
            EnsureTable();
            using (SqlConnection cn = new SqlConnection(Db.CS))
            using (SqlCommand cmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM dbo.tblAppSettings WHERE SettingKey = @k)
    UPDATE dbo.tblAppSettings SET SettingValue = @v WHERE SettingKey = @k;
ELSE
    INSERT INTO dbo.tblAppSettings (SettingKey, SettingValue) VALUES (@k, @v);
", cn))
            {
                cmd.Parameters.AddWithValue("@k", DefaultMinQtyKey);
                cmd.Parameters.AddWithValue("@v", value.ToString());
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void ApplyMinQtyToAllProducts(int value)
        {
            if (value < 0) value = 0;
            using (SqlConnection cn = new SqlConnection(Db.CS))
            using (SqlCommand cmd = new SqlCommand(@"
IF COL_LENGTH('dbo.tblProduct', 'MinQty') IS NOT NULL
    UPDATE dbo.tblProduct SET MinQty = @v WHERE f_status = 1 AND pf_status = 1;
", cn))
            {
                cmd.Parameters.AddWithValue("@v", value);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static string GetCompanyName(string fallback = "المؤسسة المتحدة")
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(Db.CS))
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 S_name FROM dbo.tblStore", cn))
                {
                    cn.Open();
                    object v = cmd.ExecuteScalar();
                    if (v != null && v != DBNull.Value)
                    {
                        string name = v.ToString().Trim();
                        if (!string.IsNullOrEmpty(name))
                            return name;
                    }
                }
            }
            catch
            {
            }
            return fallback;
        }
    }
}
