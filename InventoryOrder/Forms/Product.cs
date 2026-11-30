using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryOrder.Classes;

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
            FormUi.DisableResize(this);
            KeyPreview = true;
            KeyDown += Product_KeyDown;
            loadprod();
            this.Load += Product_Load;
        }

        private void Product_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            loadprod();
        }

        private void Product_Load(object sender, EventArgs e)
        {
            if (dgvProducts.Columns.Count >= 9)
            {
                dgvProducts.Columns[0].Name = "id";
                dgvProducts.Columns[1].Name = "fatora_id";
                dgvProducts.Columns[2].Name = "Product_id";
                dgvProducts.Columns[3].Name = "product_Name";
                dgvProducts.Columns[4].Name = "realQTY";
                dgvProducts.Columns[5].Name = "product_QTY";
                dgvProducts.Columns[6].Name = "Product_PurchPrice";
                dgvProducts.Columns[7].Name = "Product_SellPrice";
                dgvProducts.Columns[8].Name = "product_total";
            }

            dgvProducts.RowHeadersVisible = true;
            dgvProducts.RowHeadersWidth = 55;
            dgvProducts.RowHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProducts.RowHeadersDefaultCellStyle.Font = new Font("Century Gothic", 11F);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                AppMsg.Show(this, "من فضلك اختر منتجًا من الجدول أولًا", title,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AppMsg.Show(this,
                    "هل تريد حذف المنتج المحدد من هذه الفاتورة فقط؟\n(نفس كود الصنف في فواتير أخرى لن يتأثر)",
                    title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    string fatId = dgvProducts.CurrentRow.Cells["fatora_id"].Value.ToString();
                    string prodId = dgvProducts.CurrentRow.Cells["Product_id"].Value.ToString();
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
                        AppMsg.Show(this, "لم يتم حذف أي صف. ربما تم حذفه من قبل.", title,
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    AuditLog.Write("ProductDelete", "Product", prodId, "فاتورة: " + fatId);
                    AppMsg.Show(this, "تم حذف المنتج من الفاتورة المحددة بنجاح", title,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadprod();
                }
                catch (Exception ex)
                {
                    AppMsg.Show(this, ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    cn.Close();
                }
            }
        }

        #region Load Products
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
                 order by p.ID desc";

                SqlCommand cm = new SqlCommand(query, cn);
                cm.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                cn.Open();
                dr = cm.ExecuteReader();

                while (dr.Read())
                {
                    i++;
                    int rowIndex = dgvProducts.Rows.Add(i,
                        dr[0].ToString(),
                        dr[1].ToString(),
                        dr[2].ToString(),
                        FormatNum(dr[3]),
                        FormatNum(dr[4]),
                        FormatNum(dr[5]),
                        FormatNum(dr[6]),
                        FormatNum(dr[7]));
                    dgvProducts.Rows[rowIndex].HeaderCell.Value = i.ToString();
                }

                dr.Close();
                cn.Close();
            }
        }

        private static string FormatNum(object value)
        {
            if (value == null || value == DBNull.Value) return "";
            decimal d;
            if (decimal.TryParse(Convert.ToString(value), out d))
                return d.ToString("0.##");
            return Convert.ToString(value);
        }
        #endregion

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // وضع العرض فقط (groupBox2 معطل) — منغير تعديل
            if (!groupBox2.Enabled || !button4.Enabled)
                return;

            button4_Click(button4, EventArgs.Empty);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                AppMsg.Show(this, "من فضلك اختر منتجًا من الجدول أولًا", title,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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

            p.ShowDialog(this);
            loadprod();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            loadprod();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private async void button7_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
            {
                AppMsg.Show("لا توجد بيانات للتصدير", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ButtonLoader.RunAsync(btnPrint, () =>
            {
                try
                {
                    Microsoft.Office.Interop.Excel.Application XcelApp = new Microsoft.Office.Interop.Excel.Application();
                    XcelApp.Application.Workbooks.Add(Type.Missing);
                    ((Microsoft.Office.Interop.Excel.Worksheet)XcelApp.ActiveSheet).DisplayRightToLeft = true;
                    for (int i = 1; i < dgvProducts.Columns.Count + 1; i++)
                        XcelApp.Cells[1, i] = ExcelExport.Text(dgvProducts.Columns[i - 1].HeaderText);
                    for (int i = 0; i < dgvProducts.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvProducts.Columns.Count; j++)
                            XcelApp.Cells[i + 2, j + 1] = ExcelExport.Text(dgvProducts.Rows[i].Cells[j].Value);
                    }
                    XcelApp.Columns.AutoFit();
                    XcelApp.Visible = true;
                }
                catch (Exception ex)
                {
                    AppMsg.Show(ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }, "جاري التصدير...");
        }
    }
}
