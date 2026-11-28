using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryOrder.Classes;
using System.Data.SqlClient;

namespace InventoryOrder.Forms
{
    public partial class ReturnRealdataaboutfatora : Form
    {
        string CS = Db.CS;
        string fatID;
        public ReturnRealdataaboutfatora(string fatoraid)
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            fatID = fatoraid;
            Loadfatora();
            lblfat.Text = fatID;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            this.Hide();
        }

        public void Loadfatora()
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                int i = 0;

                // آخر منتج اتضاف في الفاتورة يظهر الأول
                string query = @"SELECT p.Product_id, p.product_Name, p.realQTY, p.product_QTY,
                                        p.Product_PurchPrice, p.Product_SellPrice, p.product_total
                                 FROM tblProduct AS p
                                 WHERE p.fatora_id = @fatora_id
                                   AND p.pf_status = 1
                                   AND p.f_status = 1
                                 ORDER BY p.ID DESC";
                SqlCommand cm = new SqlCommand(query, cn);
                cm.Parameters.AddWithValue("@fatora_id", fatID);
                dgvReturn.Rows.Clear();
                cn.Open();
                SqlDataReader dr;
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    dgvReturn.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString());
                }
                dr.Close();
                cn.Close();
            }
        }

        private async void btnprint_Click(object sender, EventArgs e)
        {
            string param = lblfat.Text;
            string safeFatId = (lblfat.Text ?? "").Replace("'", "''");
            string query = @"SELECT p.Product_id, p.product_Name, p.realQTY, p.product_QTY,
                                    p.Product_PurchPrice, p.Product_SellPrice, p.product_total
                             FROM tblProduct AS p
                             WHERE p.fatora_id = '" + safeFatId + @"'
                               AND p.pf_status = 1
                               AND p.f_status = 1
                             ORDER BY p.ID DESC";

            Reports report = null;
            await ButtonLoader.RunAsync(btnprint, () =>
            {
                report = new Reports(fatID);
                report.LoadFatoraItems(query, param);
            }, "جاري التجهيز...");

            if (report != null)
                report.ShowDialog();
        }
    }
}
