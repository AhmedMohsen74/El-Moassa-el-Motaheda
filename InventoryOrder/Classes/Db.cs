using System.Configuration;
using System.Data.SqlClient;

namespace InventoryOrder.Classes
{
    /// <summary>
    /// مصدر موحّد لسلسلة الاتصال من App.config (CS).
    /// </summary>
    public static class Db
    {
        public static string CS
        {
            get { return ConfigurationManager.ConnectionStrings["CS"].ConnectionString; }
        }

        public static SqlConnection Open()
        {
            SqlConnection cn = new SqlConnection(CS);
            cn.Open();
            return cn;
        }
    }
}
