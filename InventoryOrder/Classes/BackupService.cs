using System;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace InventoryOrder.Classes
{
    /// <summary>
    /// Daily SQL backup helper. The manual backup/restore forms remain the
    /// operator-facing screens; this service only creates one verified
    /// automatic .bak per day and records its path in AppSettings.
    /// </summary>
    public static class BackupService
    {
        public static string GetBackupFolder()
        {
            string configured = AppSettings.GetSetting("BackupFolder", "");
            if (!string.IsNullOrWhiteSpace(configured))
                return configured;

            return Path.Combine(Application.StartupPath, "Backups");
        }

        public static string GetLastBackupSummary()
        {
            string path = AppSettings.GetSetting("LastBackupPath", "");
            string at = AppSettings.GetSetting("LastBackupAt", "");
            if (string.IsNullOrWhiteSpace(path) && string.IsNullOrWhiteSpace(at))
                return "لا توجد نسخة احتياطية مسجلة بعد";

            return "آخر نسخة: " + (string.IsNullOrWhiteSpace(at) ? "غير معروف" : at) +
                   (string.IsNullOrWhiteSpace(path) ? "" : "\n" + path);
        }

        /// <returns>The newly-created backup path, or null when disabled/already done today.</returns>
        public static string EnsureDailyBackup()
        {
            if (!AppSettings.GetBoolSetting("AutoBackupEnabled", true))
                return null;

            string folder = GetBackupFolder();
            if (string.IsNullOrWhiteSpace(folder))
                return null;

            Directory.CreateDirectory(folder);

            string todayPrefix = "ELMotaheda_auto_" + DateTime.Now.ToString("yyyy-MM-dd") + "_";
            foreach (string existing in Directory.GetFiles(folder, todayPrefix + "*.bak"))
            {
                return null;
            }

            string fileName = todayPrefix + DateTime.Now.ToString("HH-mm-ss") + ".bak";
            string fullPath = Path.Combine(folder, fileName);
            string sqlPath = fullPath.Replace("'", "''");

            using (SqlConnection cn = new SqlConnection(Db.CS))
            using (SqlCommand cmd = new SqlCommand("BACKUP DATABASE InventoryDB TO DISK = '" + sqlPath + "'", cn))
            {
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            AppSettings.SetSetting("LastBackupPath", fullPath);
            AppSettings.SetSetting("LastBackupAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            AuditLog.Write("BackupAuto", "Database", "InventoryDB", "مسار النسخة: " + fullPath);
            return fullPath;
        }
    }
}
