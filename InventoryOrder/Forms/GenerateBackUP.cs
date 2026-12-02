using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class GenerateBackUP : Form
    {
        string CS = Db.CS;
        SqlCommand cmd;

        public GenerateBackUP()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            AcceptButton = btnCreate;
            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) { e.Handled = true; Close(); }
            };
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtPath.Text == string.Empty)
            {
                AppMsg.Show("قم باختيار المكان", "نسخة احتياطية", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                btnCreate.Enabled = false;
                using (SqlConnection cn = new SqlConnection(CS))
                {
                    string FileName = txtPath.Text + "\\ELMotaheda_" +
                                      DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") +
                                      ".bak";

                    string query = "BACKUP DATABASE InventoryDB TO DISK = '" + FileName + "'";
                    cmd = new SqlCommand(query, cn);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();
                    AppSettings.SetSetting("LastBackupPath", FileName);
                    AppSettings.SetSetting("LastBackupAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    AuditLog.Write("BackupManual", "Database", "InventoryDB", "مسار النسخة: " + FileName);
                    AppMsg.Show("تم إنشاء النسخة الاحتياطية بنجاح", "نسخة احتياطية",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                AppMsg.Show("تعذر إنشاء النسخة:\n" + ex.Message, "نسخة احتياطية",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCreate.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = folderBrowserDialog1.SelectedPath;
            }
        }
    }
}
