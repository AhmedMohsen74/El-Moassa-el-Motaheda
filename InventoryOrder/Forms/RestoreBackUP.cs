using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;

namespace InventoryOrder.Forms
{
    public partial class RestoreBackUP : Form
    {
        public RestoreBackUP()
        {
            InitializeComponent();
        }

        //private void btnCreate_Click(object sender, EventArgs e)
        //{
        //    if (txtPath.Text == string.Empty)
        //    {
        //        MessageBox.Show("قم باختيار المكان", "Missing Path", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //    else
        //    {
        //        string CS = ConfigurationManager.ConnectionStrings["CS"].ConnectionString;
        //        using (SqlConnection con = new SqlConnection(CS))
        //        {
        //            SqlCommand cmd;
        //            string query = "Alter Database InventoryDB SET OFFLINE WITH ROLLBACK IMMEDIATE;  Restore Database InventoryDB From Disk = '" + txtPath.Text + "'";
        //            cmd = new SqlCommand(query, con);
        //            con.Open();
        //            cmd.ExecuteNonQuery();
        //            con.Close();
        //            MessageBox.Show("The Backup has been Restored successfully", "BackUP Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        }
        //    }
        //}
        private async void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPath.Text))
            {
                MessageBox.Show("قم باختيار ملف النسخة الاحتياطية");
                return;
            }

            if (!File.Exists(txtPath.Text))
            {
                MessageBox.Show("الملف غير موجود");
                return;
            }

            try
            {
                // UI Loading
                progressBar1.Visible = true;
                btnCreate.Enabled = false;
                btnBrowse.Enabled = false;
                Cursor = Cursors.WaitCursor;

                await Task.Run(() =>
                {
                    string CS = ConfigurationManager.ConnectionStrings["CS"].ConnectionString;

                    using (SqlConnection con = new SqlConnection(CS))
                    {
                        con.Open();

                        string query = @"
                USE master;
                ALTER DATABASE InventoryDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                RESTORE DATABASE InventoryDB FROM DISK = @path WITH REPLACE;
                ALTER DATABASE InventoryDB SET MULTI_USER;";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@path", txtPath.Text);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }
                });
                // UI Reset
                progressBar1.Visible = false;
                btnCreate.Enabled = true;
                btnBrowse.Enabled = true;
                Cursor = Cursors.Default;
                MessageBox.Show("✅ تم استرجاع النسخة الاحتياطية بنجاح", "BackUP Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Restore Error");
            }
            finally
            {
                // UI Reset
                progressBar1.Visible = false;
                btnCreate.Enabled = true;
                btnBrowse.Enabled = true;
                Cursor = Cursors.Default;
            }
        }


        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = openFileDialog1.FileName;
            }
        }
    }
}
