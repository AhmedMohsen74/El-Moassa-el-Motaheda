using System;
using System.Data.SqlClient;

namespace InventoryOrder.Classes
{
    public static class AppSettings
    {
        private const string DefaultMinQtyKey = "DefaultMinQty";
        private const string SellMarkupPercentKey = "SellMarkupPercent";
        private const int FallbackMinQty = 2;
        private const decimal FallbackSellMarkupPercent = 14m;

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

IF NOT EXISTS (SELECT 1 FROM dbo.tblAppSettings WHERE SettingKey = N'SellMarkupPercent')
    INSERT INTO dbo.tblAppSettings (SettingKey, SettingValue) VALUES (N'SellMarkupPercent', N'14');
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

        private static void UpsertSetting(string key, string value)
        {
            EnsureTable();
            using (SqlConnection cn = new SqlConnection(Db.CS))
            using (SqlCommand cmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM dbo.tblAppSettings WHERE SettingKey = @k)
    UPDATE dbo.tblAppSettings SET SettingValue = @v WHERE SettingKey = @k;
ELSE
    INSERT INTO dbo.tblAppSettings (SettingKey, SettingValue) VALUES (@k, @v);
", cn))
            {
                cmd.Parameters.AddWithValue("@k", key);
                cmd.Parameters.AddWithValue("@v", value);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static string GetSetting(string key, string fallback)
        {
            try
            {
                EnsureTable();
                using (SqlConnection cn = new SqlConnection(Db.CS))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT SettingValue FROM dbo.tblAppSettings WHERE SettingKey = @k", cn))
                {
                    cmd.Parameters.AddWithValue("@k", key);
                    cn.Open();
                    object v = cmd.ExecuteScalar();
                    if (v != null && v != DBNull.Value && !string.IsNullOrWhiteSpace(v.ToString()))
                        return v.ToString().Trim();
                }
            }
            catch
            {
            }
            return fallback;
        }

        public static void SetSetting(string key, string value)
        {
            UpsertSetting(key, value ?? "");
        }

        public static bool GetBoolSetting(string key, bool fallback)
        {
            string value = GetSetting(key, fallback ? "1" : "0");
            return value == "1" || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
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
            UpsertSetting(DefaultMinQtyKey, value.ToString());
        }

        /// <summary>
        /// نسبة الزيادة/الضريبة على سعر الشراء لاقتراح سعر البيع (٪).
        /// افتراضي 14 للتوافق مع السلوك القديم.
        /// </summary>
        public static decimal GetSellMarkupPercent()
        {
            try
            {
                EnsureTable();
                using (SqlConnection cn = new SqlConnection(Db.CS))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT SettingValue FROM dbo.tblAppSettings WHERE SettingKey = @k", cn))
                {
                    cmd.Parameters.AddWithValue("@k", SellMarkupPercentKey);
                    cn.Open();
                    object v = cmd.ExecuteScalar();
                    decimal n;
                    if (v != null && v != DBNull.Value &&
                        decimal.TryParse(v.ToString().Replace(',', '.'),
                            System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out n) &&
                        n >= 0 && n <= 1000)
                        return n;
                }
            }
            catch
            {
            }
            return FallbackSellMarkupPercent;
        }

        public static void SetSellMarkupPercent(decimal percent)
        {
            if (percent < 0) percent = 0;
            if (percent > 1000) percent = 1000;
            UpsertSetting(SellMarkupPercentKey,
                percent.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture));
        }

        /// <summary>سعر البيع المقترح = شراء × (1 + نسبة٪/100).</summary>
        public static double SuggestSellPrice(double purchPrice)
        {
            double rate = (double)GetSellMarkupPercent() / 100.0;
            return purchPrice + (purchPrice * rate);
        }

        /// <summary>يطبق الحد الأدنى على كل صفوف المنتجات (نشطة وغير نشطة).</summary>
        public static void ApplyMinQtyToAllProducts(int value)
        {
            if (value < 0) value = 0;
            using (SqlConnection cn = new SqlConnection(Db.CS))
            using (SqlCommand cmd = new SqlCommand(@"
IF COL_LENGTH('dbo.tblProduct', 'MinQty') IS NOT NULL
    UPDATE dbo.tblProduct SET MinQty = @v;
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
