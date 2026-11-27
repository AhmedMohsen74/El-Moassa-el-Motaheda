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
    public partial class Product : Form
    {
        Classes.CLS_Products bs = new Classes.CLS_Products();
        string CS = Db.CS;
        SqlDataReader dr;
        string title = "المؤسسة المتحدة لتكيف";
        public Product()
        {
            InitializeComponent();
            //this.dgvProducts.DataSource = bs.loadproducts();
            loadprod();
            this.Load += Product_Load;

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            loadprod();
            //DataTable dataTable = new DataTable();
            //dataTable = bs.SearchProducts(txtSearch.Text);
            //this.dgvProducts.DataSource = dataTable;
        }
        private void Product_Load(object sender, EventArgs e)
        {
            if (dgvProducts.Columns.Count >= 9)
            {
                dgvProducts.Columns[0].Name = "id";      // identity id
                dgvProducts.Columns[1].Name = "fatora_id";
                dgvProducts.Columns[2].Name = "Product_id";
                dgvProducts.Columns[3].Name = "product_Name";
                dgvProducts.Columns[4].Name = "realQTY";
                dgvProducts.Columns[5].Name = "product_QTY";
                dgvProducts.Columns[6].Name = "Product_PurchPrice";
                dgvProducts.Columns[7].Name = "Product_SellPrice";
                dgvProducts.Columns[8].Name = "product_total";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    if (MessageBox.Show("هل تريد حذف المنتج المحدد من هذه الفاتورة فقط؟\n(نفس الباركود في فواتير أخرى لن يتأثر)", title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (dgvProducts.CurrentRow == null)
                        {
                            MessageBox.Show("من فضلك اختر منتجًا من الجدول أولًا", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Cells: 0=م، 1=رقم الفاتورة، 2=كود الصنف
                        string fatId = dgvProducts.CurrentRow.Cells[1].Value.ToString();
                        string prodId = dgvProducts.CurrentRow.Cells[2].Value.ToString();
                        // حذف ناعم للصنف داخل الفاتورة المحددة فقط
                        string query = @"UPDATE tblProduct
                                         SET pf_status = 0
                                         WHERE Product_id = @id
                                           AND fatora_id = @fatora_id
                                           AND pf_status = 1
                                           AND f_status = 1";
                        SqlCommand cmd = new SqlCommand(query, cn);
                        cmd.Parameters.AddWithValue("@id", prodId);
                        cmd.Parameters.AddWithValue("@fatora_id", fatId);

                        cn.Open();
                        int affected = cmd.ExecuteNonQuery();
                        cn.Close();

                        if (affected == 0)
                        {
                            MessageBox.Show("لم يتم حذف أي صف. ربما تم حذفه من قبل.", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        AuditLog.Write("ProductDelete", "Product", prodId, "فاتورة: " + fatId);
                        MessageBox.Show("تم حذف المنتج من الفاتورة المحددة بنجاح", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        loadprod();
                    }
                    else
                    {
                        MessageBox.Show("تم إلغاء عملية الحذف", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    cn.Close();
                }
            }
        }
        #region Load Products
        //public void loadprod()
        //{
        //    using (SqlConnection cn = new SqlConnection(CS))
        //    {
        //        int i = 0;
        //        dgvProducts.Rows.Clear();
        //        string query = " select p.fatora_id, p.Product_id,p.product_Name,p.realQTY,p.product_QTY,p.Product_PurchPrice,p.Product_SellPrice ,p.product_total from tblProduct as p where p.pf_status=1 and p.f_status=1 and Fatora_ID+Product_id+product_Name like '%" + txtSearch.Text + "%'";
        //        SqlCommand cm = new SqlCommand(query, cn);
        //        cn.Open();
        //        dr = cm.ExecuteReader();
        //        while (dr.Read())
        //        {
        //            i++;
        //            dgvProducts.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(),dr[7].ToString());
        //        }
        //        dr.Close();
        //        cn.Close();
        //    }
        //}
        public void loadprod()
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                int i = 0;
                dgvProducts.Rows.Clear();

                string query = @"select
                        p.fatora_id,
                        p.Product_id,
                        p.product_Name,
                        p.realQTY,
                        p.product_QTY,
                        p.Product_PurchPrice,
                        p.Product_SellPrice,
                        p.product_total
                 from tblProduct as p
                 where p.pf_status = 1 
                   and p.f_status = 1 
                   and (Fatora_ID + Product_id + product_Name) like @search
                 order by p.Product_id desc";

                SqlCommand cm = new SqlCommand(query, cn);
                cm.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");


                cn.Open();
                dr = cm.ExecuteReader();

                while (dr.Read())
                {
                    i++;
                    dgvProducts.Rows.Add(i,
                        dr[0].ToString(),
                        dr[1].ToString(),
                        dr[2].ToString(),
                        dr[3].ToString(),
                        dr[4].ToString(),
                        dr[5].ToString(),
                        dr[6].ToString(),
                        dr[7].ToString());
                }

                dr.Close();
                cn.Close();
            }
        }

        #endregion

        private void button4_Click(object sender, EventArgs e)
        {
            Forms.UpdateProducts p = new Forms.UpdateProducts();


            p.txtFatId.Text = this.dgvProducts.CurrentRow.Cells["fatora_id"].Value.ToString();
            p.txtID.Text = this.dgvProducts.CurrentRow.Cells["Product_id"].Value.ToString();
            p.txtname.Text = this.dgvProducts.CurrentRow.Cells["product_Name"].Value.ToString();
            p.txtrealQTY.Text = this.dgvProducts.CurrentRow.Cells["realQTY"].Value.ToString();
            p.txtQTY.Text = this.dgvProducts.CurrentRow.Cells["product_QTY"].Value.ToString();
            p.txtpurch.Text = this.dgvProducts.CurrentRow.Cells["Product_PurchPrice"].Value.ToString();
            p.txtsell.Text = this.dgvProducts.CurrentRow.Cells["Product_SellPrice"].Value.ToString();
            p.txttotal.Text = this.dgvProducts.CurrentRow.Cells["product_total"].Value.ToString();

            p.Text = "تحديث المنتج: " + p.txtID.Text;

            p.txtFatId.ReadOnly = true;
            p.txtID.ReadOnly = true;

            p.ShowDialog();
            loadprod();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            //this.dgvProducts.DataSource = bs.loadproducts();
            txtSearch.Text = "";
            loadprod();
            
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProducts.Rows.Count > 0)
                {
                    Microsoft.Office.Interop.Excel.Application XcelApp = new Microsoft.Office.Interop.Excel.Application();
                    XcelApp.Application.Workbooks.Add(Type.Missing);
                    for (int i = 1; i < dgvProducts.Columns.Count + 1; i++)
                    {

                        XcelApp.Cells[1, i] = dgvProducts.Columns[i - 1].HeaderText;
                    }
                    for (int i = 0; i < dgvProducts.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvProducts.Columns.Count; j++)
                        {
                            XcelApp.Cells[i + 2, j + 1] = dgvProducts.Rows[i].Cells[j].Value?.ToString();
                        }
                    }
                    XcelApp.Columns.AutoFit();
                    XcelApp.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
