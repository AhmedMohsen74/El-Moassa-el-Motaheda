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
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtPath.Text == string.Empty)
            {
                AppMsg.Show("قم باختيار المكان", "Missing Path", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                using (SqlConnection cn = new SqlConnection(CS)) 
                {

                    //string FileName = txtPath.Text + "\\ELMotaheda " + DateTime.Now.ToShortDateString().Replace('/', '-')   + " - " + DateTime.Now.ToLongTimeString().Replace(':', '-');
                    string FileName = txtPath.Text + "\\ELMotaheda_" +
                                      DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") +
                                      ".bak";

                    string query = "BACKUP DATABASE InventoryDB TO DISK = '" + FileName + "'";
                    cmd = new SqlCommand(query, cn);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();
                    AppMsg.Show("The Backup has been created successfully", "Backup Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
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
