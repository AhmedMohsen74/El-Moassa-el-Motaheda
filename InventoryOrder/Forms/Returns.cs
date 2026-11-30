using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class Returns : Form
    {
        string CS = Db.CS;
        SqlCommand cmd = new SqlCommand();
        SqlDataReader dr;

        public Returns()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            CancelButton = button2;
            AcceptButton = button1;
            txtCode.ReadOnly = true;
            txtname.ReadOnly = true;
            LoadStore();
            this.ActiveControl = txtLabel1;
        }

        public void LoadStore()
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    cn.Open();
                    cmd = new SqlCommand("SELECT * FROM tblStore", cn);
                    dr = cmd.ExecuteReader();
                    dr.Read();
                    if (dr.HasRows)
                    {
                        txtCode.Text = dr["S_id"].ToString();
                        txtname.Text = dr["S_name"].ToString();
                    }
                    else
                    {
                        txtCode.Clear();
                        txtname.Clear();
                    }
                    dr.Close();
                    cn.Close();
                }
                catch (Exception ex)
                {
                    AppMsg.Show(ex.Message, "Error");
                }
                finally
                {
                    cn.Close();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ReturnsSticker report = new ReturnsSticker(this);
            report.LoadReturnsSticker();
            report.ShowDialog();
        }
    }
}
