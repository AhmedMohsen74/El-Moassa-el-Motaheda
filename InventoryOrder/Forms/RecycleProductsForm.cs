using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class RecycleProductsForm : Form
    {
        private readonly string CS = Db.CS;

        public RecycleProductsForm()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
        }

        private void RecycleProductsForm_Load(object sender, EventArgs e)
        {
            LoadDeleted();
        }

        private void RecycleProductsForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadDeleted();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDeleted();
        }

        private void LoadDeleted()
        {
            dgv.Rows.Clear();
            using (SqlConnection cn = new SqlConnection(CS))
            using (SqlCommand cm = new SqlCommand(@"
SELECT p.fatora_id, p.Product_id, p.product_Name, p.realQTY, p.product_QTY,
       p.Product_PurchPrice, p.Product_SellPrice, p.product_total, p.f_status
FROM tblProduct AS p
WHERE p.pf_status = 0
  AND (@q = N'' OR p.Product_id LIKE N'%' + @q + N'%')
ORDER BY p.fatora_id DESC, p.Product_id DESC", cn))
            {
                cm.Parameters.AddWithValue("@q", (txtSearch.Text ?? "").Trim());
                cn.Open();
                using (SqlDataReader dr = cm.ExecuteReader())
                {
                    int i = 0;
                    while (dr.Read())
                    {
                        i++;
                        string fatStatus = Convert.ToInt32(dr["f_status"]) == 1 ? "نشطة" : "محذوفة";
                        dgv.Rows.Add(i,
                            dr["fatora_id"].ToString(),
                            dr["Product_id"].ToString(),
                            dr["product_Name"].ToString(),
                            dr["realQTY"].ToString(),
                            dr["product_QTY"].ToString(),
                            dr["Product_PurchPrice"].ToString(),
                            dr["Product_SellPrice"].ToString(),
                            dr["product_total"].ToString(),
                            fatStatus);
                    }
                }
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                AppMsg.Show("اختر منتجًا أولًا", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fatId = Convert.ToString(dgv.CurrentRow.Cells["colFat"].Value);
            string prodId = Convert.ToString(dgv.CurrentRow.Cells["colCode"].Value);
            string fatStatus = Convert.ToString(dgv.CurrentRow.Cells["colFStatus"].Value);

            if (fatStatus == "محذوفة")
            {
                AppMsg.Show(
                    "لا يمكن استرجاع هذا المنتج لأن فاتورته محذوفة.\nاسترجع الفاتورة أولًا من Recycle Bin ← فواتير.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AppMsg.Show("استرجاع المنتج " + prodId + " من الفاتورة " + fatId + "؟",
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection cn = new SqlConnection(CS))
                using (SqlCommand cmd = new SqlCommand(@"
UPDATE tblProduct
SET pf_status = 1
WHERE Product_id = @pid AND fatora_id = @fat AND pf_status = 0", cn))
                {
                    cmd.Parameters.AddWithValue("@pid", prodId);
                    cmd.Parameters.AddWithValue("@fat", fatId);
                    cn.Open();
                    int n = cmd.ExecuteNonQuery();
                    if (n == 0)
                    {
                        AppMsg.Show("لم يتم استرجاع أي صف.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                AuditLog.Write("ProductRestore", "Product", prodId, "فاتورة: " + fatId);
                AppMsg.Show("تم استرجاع المنتج بنجاح", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDeleted();
            }
            catch (Exception ex)
            {
                AppMsg.Show("تعذر الاسترجاع:\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
