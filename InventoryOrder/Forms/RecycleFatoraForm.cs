using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class RecycleFatoraForm : Form
    {
        private readonly string CS = Db.CS;
        private string selectedFatoraId;

        public RecycleFatoraForm()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
        }

        private void RecycleFatoraForm_Load(object sender, EventArgs e)
        {
            LoadDeletedFatoras();
        }

        private void RecycleFatoraForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadDeletedFatoras();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDeletedFatoras();
        }

        private void dgvFatora_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFatora.CurrentRow != null)
                selectedFatoraId = Convert.ToString(dgvFatora.CurrentRow.Cells["colFat"].Value);
        }

        private void LoadDeletedFatoras()
        {
            dgvFatora.Rows.Clear();
            dgvProducts.Rows.Clear();
            lblProducts.Text = "منتجات الفاتورة المحذوفة: (اختر فاتورة ثم اضغط عرض المنتجات)";

            using (SqlConnection cn = new SqlConnection(CS))
            using (SqlCommand cm = new SqlCommand(@"
SELECT f.Fatora_ID, f.Fatora_Date,
       (SELECT COUNT(*) FROM tblProduct p WHERE p.fatora_id = f.Fatora_ID AND p.f_status = 0) AS Cnt
FROM tblFatora AS f
WHERE f.f_status = 0
  AND (@q = N'' OR f.Fatora_ID LIKE N'%' + @q + N'%')
ORDER BY f.Fatora_Date DESC, f.Fatora_ID DESC", cn))
            {
                cm.Parameters.AddWithValue("@q", (txtSearch.Text ?? "").Trim());
                cn.Open();
                using (SqlDataReader dr = cm.ExecuteReader())
                {
                    int i = 0;
                    while (dr.Read())
                    {
                        i++;
                        dgvFatora.Rows.Add(i,
                            dr["Fatora_ID"].ToString(),
                            dr["Fatora_Date"].ToString(),
                            dr["Cnt"].ToString());
                    }
                }
            }
        }

        private void dgvFatora_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            btnShowProducts_Click(btnShowProducts, EventArgs.Empty);
        }

        private void btnShowProducts_Click(object sender, EventArgs e)
        {
            if (dgvFatora.CurrentRow == null)
            {
                AppMsg.Show("اختر فاتورة أولًا", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            selectedFatoraId = Convert.ToString(dgvFatora.CurrentRow.Cells["colFat"].Value);
            LoadProductsOfFatora(selectedFatoraId);
        }

        private void LoadProductsOfFatora(string fatId)
        {
            dgvProducts.Rows.Clear();
            lblProducts.Text = "منتجات الفاتورة المحذوفة: " + fatId;

            using (SqlConnection cn = new SqlConnection(CS))
            using (SqlCommand cm = new SqlCommand(@"
SELECT Product_id, product_Name, realQTY, product_QTY,
       Product_PurchPrice, Product_SellPrice, product_total, pf_status
FROM tblProduct
WHERE fatora_id = @fat AND f_status = 0
ORDER BY ID DESC", cn))
            {
                cm.Parameters.AddWithValue("@fat", fatId);
                cn.Open();
                using (SqlDataReader dr = cm.ExecuteReader())
                {
                    int i = 0;
                    while (dr.Read())
                    {
                        i++;
                        string pf = Convert.ToInt32(dr["pf_status"]) == 0 ? "نعم" : "لا";
                        dgvProducts.Rows.Add(i,
                            dr["Product_id"].ToString(),
                            dr["product_Name"].ToString(),
                            dr["realQTY"].ToString(),
                            dr["product_QTY"].ToString(),
                            dr["Product_PurchPrice"].ToString(),
                            dr["Product_SellPrice"].ToString(),
                            dr["product_total"].ToString(),
                            pf);
                    }
                }
            }

            if (dgvProducts.Rows.Count == 0)
                AppMsg.Show("لا توجد أصناف محذوفة مع هذه الفاتورة.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (dgvFatora.CurrentRow == null)
            {
                AppMsg.Show("اختر فاتورة أولًا", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fatId = Convert.ToString(dgvFatora.CurrentRow.Cells["colFat"].Value);
            if (AppMsg.Show(
                "استرجاع الفاتورة " + fatId + "؟\nسيتم إظهار الفاتورة وكل أصنافها المرتبطة بحذف الفاتورة.",
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection cn = new SqlConnection(CS))
                {
                    cn.Open();
                    SqlTransaction tran = cn.BeginTransaction();
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE tblFatora SET f_status = 1 WHERE Fatora_ID = @id AND f_status = 0", cn, tran))
                        {
                            cmd.Parameters.AddWithValue("@id", fatId);
                            cmd.ExecuteNonQuery();
                        }

                        using (SqlCommand cmd2 = new SqlCommand(
                            "UPDATE tblProduct SET f_status = 1 WHERE fatora_id = @id AND f_status = 0", cn, tran))
                        {
                            cmd2.Parameters.AddWithValue("@id", fatId);
                            cmd2.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        throw;
                    }
                }

                AuditLog.Write("FatoraRestore", "Fatora", fatId, "استرجاع فاتورة وأصنافها من سلة المحذوفات");
                AppMsg.Show("تم استرجاع الفاتورة بنجاح", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDeletedFatoras();
            }
            catch (Exception ex)
            {
                AppMsg.Show("تعذر الاسترجاع:\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
