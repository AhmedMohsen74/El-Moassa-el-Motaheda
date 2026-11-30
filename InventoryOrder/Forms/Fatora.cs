using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class Fatora : Form
    {
        SqlDataReader dr;
        public static string fatora_id;
        Classes.CLS_Fatora getfatora = new Classes.CLS_Fatora();
        string CS = Db.CS;
        private static readonly Color EmptyInvoiceColor = Color.FromArgb(255, 243, 205); // أصفر خفيف

        public Fatora()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            KeyPreview = true;
            KeyDown += Fatora_KeyDown;
            // مخفي للاحتفاظ به — يمكن إظهاره لاحقًا من الـ Designer أو Visible = true
            if (btnUpdaFatora != null)
                btnUpdaFatora.Visible = false;
            SyncDateFilterEnabled();
            Loadfatora();
            ResetSelectionLabel();
        }

        private void Fatora_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        private void ResetSelectionLabel()
        {
            lblfatora.Text = "{?}";
            fatora_id = null;
        }

        /// <summary>فاتورة مختارة فعليًا من الجدول — مش {?} ولا قيم قديمة.</summary>
        private bool TryGetSelectedFatoraId(out string fatId)
        {
            fatId = null;

            if (dgvfatora.CurrentRow != null &&
                !dgvfatora.CurrentRow.IsNewRow &&
                dgvfatora.CurrentRow.Cells.Count > 1)
            {
                fatId = Convert.ToString(dgvfatora.CurrentRow.Cells[1].Value);
            }
            else if (dgvfatora.SelectedRows.Count > 0 && dgvfatora.SelectedRows[0].Cells.Count > 1)
            {
                fatId = Convert.ToString(dgvfatora.SelectedRows[0].Cells[1].Value);
            }

            fatId = (fatId ?? "").Trim();
            if (string.IsNullOrEmpty(fatId) ||
                fatId == "{?}" ||
                string.Equals(fatId, "label2", StringComparison.OrdinalIgnoreCase))
            {
                fatId = null;
                return false;
            }

            lblfatora.Text = fatId;
            fatora_id = fatId;
            return true;
        }

        private int CountActiveProducts(string fatId)
        {
            using (SqlConnection cn = new SqlConnection(CS))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(1) FROM tblProduct
WHERE fatora_id = @id AND pf_status = 1 AND f_status = 1", cn))
            {
                cmd.Parameters.AddWithValue("@id", fatId);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FatoraModule.Fatid = null;
            using (Forms.FatoraModule f = new Forms.FatoraModule())
                f.ShowDialog(this);

            Loadfatora();

            string newId = (FatoraModule.Fatid ?? "").Trim();
            if (string.IsNullOrEmpty(newId))
                return;

            SelectFatoraRow(newId);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedFatoraId(out string fatId))
            {
                AppMsg.Show(this, "من فضلك اختر فاتورة من الجدول أولًا", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OpenAddProducts(fatId);
        }

        private void OpenAddProducts(string fatId)
        {
            fatId = (fatId ?? "").Trim();
            if (string.IsNullOrEmpty(fatId))
                return;

            fatora_id = fatId;
            lblfatora.Text = fatId;
            using (Forms.ProductModules fm = new Forms.ProductModules(fatId))
                fm.ShowDialog(this);

            // تحديث عدد الأصناف بعد الإضافة
            string keepId = fatId;
            Loadfatora();
            SelectFatoraRow(keepId);
        }

        private void OpenViewProducts(string fatId)
        {
            fatId = (fatId ?? "").Trim();
            if (string.IsNullOrEmpty(fatId))
            {
                AppMsg.Show(this, "تعذر تحديد الفاتورة", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            fatora_id = fatId;
            lblfatora.Text = fatId;
            using (Forms.ReturnRealdataaboutfatora real = new Forms.ReturnRealdataaboutfatora(fatId))
                real.ShowDialog(this);

            string keepId = fatId;
            Loadfatora();
            SelectFatoraRow(keepId);
        }

        private void SelectFatoraRow(string fatId)
        {
            fatId = (fatId ?? "").Trim();
            if (string.IsNullOrEmpty(fatId))
                return;

            foreach (DataGridViewRow row in dgvfatora.Rows)
            {
                if (row.Cells.Count > 1 &&
                    string.Equals(Convert.ToString(row.Cells[1].Value), fatId, StringComparison.OrdinalIgnoreCase))
                {
                    row.Selected = true;
                    if (row.Cells[1].Visible)
                        dgvfatora.CurrentCell = row.Cells[1];
                    lblfatora.Text = fatId;
                    fatora_id = fatId;
                    break;
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void txtfatora_TextChanged(object sender, EventArgs e)
        {
            Loadfatora();
            ResetSelectionLabel();
        }

        private void chkDateFilter_CheckedChanged(object sender, EventArgs e)
        {
            SyncDateFilterEnabled();
            Loadfatora();
            ResetSelectionLabel();
        }

        private void dtpDateFilter_ValueChanged(object sender, EventArgs e)
        {
            if (chkDateFilter != null && chkDateFilter.Checked)
            {
                Loadfatora();
                ResetSelectionLabel();
            }
        }

        private void SyncDateFilterEnabled()
        {
            bool on = chkDateFilter != null && chkDateFilter.Checked;
            if (dtpFrom != null) dtpFrom.Enabled = on;
            if (dtpTo != null) dtpTo.Enabled = on;
        }

        #region method
        public void Loadfatora()
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                int i = 0;
                dgvfatora.Rows.Clear();

                bool useDate = chkDateFilter != null && chkDateFilter.Checked;
                DateTime from = useDate && dtpFrom != null ? dtpFrom.Value.Date : DateTime.MinValue;
                DateTime to = useDate && dtpTo != null ? dtpTo.Value.Date : DateTime.MaxValue;
                if (useDate && to < from)
                {
                    // لو المستخدم عكس التواريخ — نبدّلهم بصمت
                    DateTime tmp = from;
                    from = to;
                    to = tmp;
                }

                string query = @"
SELECT fat.Fatora_ID,
       fat.Fatora_Date,
       ISNULL((
           SELECT COUNT(1)
           FROM tblProduct AS p
           WHERE p.fatora_id = fat.Fatora_ID
             AND p.pf_status = 1
             AND p.f_status = 1
       ), 0) AS ProductCount
FROM tblFatora AS fat
WHERE fat.f_status = 1
  AND fat.Fatora_ID LIKE @search
  AND (@useDate = 0 OR CAST(fat.Fatora_Date AS date) BETWEEN @from AND @to)
ORDER BY fat.Fatora_Date DESC, fat.Fatora_ID DESC";

                SqlCommand cm = new SqlCommand(query, cn);
                cm.Parameters.AddWithValue("@search", "%" + (txtfatoraSearch.Text ?? "") + "%");
                cm.Parameters.AddWithValue("@useDate", useDate ? 1 : 0);
                cm.Parameters.Add("@from", SqlDbType.Date).Value = from;
                cm.Parameters.Add("@to", SqlDbType.Date).Value = to;

                cn.Open();
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    int count = Convert.ToInt32(dr["ProductCount"]);
                    int rowIndex = dgvfatora.Rows.Add(
                        i,
                        dr["Fatora_ID"].ToString(),
                        dr["Fatora_Date"].ToString(),
                        count);

                    if (count == 0)
                        dgvfatora.Rows[rowIndex].DefaultCellStyle.BackColor = EmptyInvoiceColor;
                }
                dr.Close();
                cn.Close();
            }
        }
        #endregion

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }

        private void dgvfatora_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvfatora.SelectedRows.Count != 0 && dgvfatora.SelectedRows[0].Cells.Count > 1)
            {
                string id = Convert.ToString(dgvfatora.SelectedRows[0].Cells[1].Value);
                if (!string.IsNullOrWhiteSpace(id))
                {
                    fatora_id = id.Trim();
                    lblfatora.Text = fatora_id;
                }
            }
        }

        private void btnUpdaFatora_Click(object sender, EventArgs e)
        {
            // الزر مخفي حاليًا — جاهز للتفعيل لاحقًا
        }

        private void dgvfatora_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string colName = dgvfatora.Columns[e.ColumnIndex].Name;
            if (colName != "View")
                return;

            string rowFatId = Convert.ToString(dgvfatora.Rows[e.RowIndex].Cells[1].Value);
            OpenViewProducts(rowFatId);
        }

        private void dgvfatora_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // دبل كليك على زر العرض = عرض المنتجات؛ غير كده = إضافة أصناف
            if (e.ColumnIndex >= 0 &&
                string.Equals(dgvfatora.Columns[e.ColumnIndex].Name, "View", StringComparison.Ordinal))
            {
                string viewId = Convert.ToString(dgvfatora.Rows[e.RowIndex].Cells[1].Value);
                OpenViewProducts(viewId);
                return;
            }

            string fatId = Convert.ToString(dgvfatora.Rows[e.RowIndex].Cells[1].Value);
            fatId = (fatId ?? "").Trim();
            if (string.IsNullOrEmpty(fatId))
            {
                AppMsg.Show(this, "من فضلك اختر فاتورة من الجدول أولًا", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OpenAddProducts(fatId);
        }

        private void btnDelfatora_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedFatoraId(out string fatId))
            {
                AppMsg.Show(this, "من فضلك اختر فاتورة من الجدول أولًا", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productCount = 0;
            try { productCount = CountActiveProducts(fatId); }
            catch { /* العدد للعرض فقط */ }

            string confirm =
                "هل تريد حذف الفاتورة رقم: " + fatId + " ؟\n" +
                "عدد الأصناف التابعة: " + productCount + "\n" +
                "سيتم إخفاء الفاتورة وأصنافها (يمكن استرجاعها من سلة المحذوفات).";

            if (AppMsg.Show(this, confirm, "حذف فاتورة", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return; // منغير رسالة «تم الإلغاء»

            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    cn.Open();
                    SqlTransaction tran = cn.BeginTransaction();
                    try
                    {
                        SqlCommand cmd = new SqlCommand(
                            "UPDATE tblFatora SET f_status = 0 WHERE Fatora_ID = @id", cn, tran);
                        cmd.Parameters.AddWithValue("@id", fatId);
                        cmd.ExecuteNonQuery();

                        SqlCommand cmd2 = new SqlCommand(
                            "UPDATE tblProduct SET f_status = 0 WHERE fatora_id = @id", cn, tran);
                        cmd2.Parameters.AddWithValue("@id", fatId);
                        cmd2.ExecuteNonQuery();

                        tran.Commit();
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        throw;
                    }

                    AuditLog.Write("FatoraDelete", "Fatora", fatId,
                        "حذف الفاتورة وأصنافها | عدد الأصناف: " + productCount);
                    AppMsg.Show(this, "تم حذف الفاتورة بنجاح", "حذف فاتورة",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Loadfatora();
                    ResetSelectionLabel();
                    Classes.CLS_Products cs = new Classes.CLS_Products();
                    cs.loadproducts();
                }
                catch (Exception ex)
                {
                    AppMsg.Show(this, "تعذر حذف الفاتورة:\n" + ex.Message, "حذف فاتورة",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnprintFatoras_Click(object sender, EventArgs e)
        {
            // السلوك الحالي: تقرير كل الفواتير — نوضّح للعميل قبل الفتح (منغير تغيير الـ RDLC)
            if (AppMsg.Show(this,
                    "سيتم فتح تقرير قائمة كل الفواتير.\n(لطباعة فاتورة واحدة: استخدم زر «طباعة الفاتورة» بعد اختيار الصف)",
                    "طباعة قائمة الفواتير",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Information) != DialogResult.OK)
                return;

            Reports reports = null;
            await ButtonLoader.RunAsync(btnprintFatoras, () =>
            {
                reports = new Reports("");
                reports.LoadFatora();
            }, "جاري التجهيز...");

            if (reports != null)
                reports.ShowDialog(this);
        }

        private async void btnPrintOne_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedFatoraId(out string fatId))
            {
                AppMsg.Show(this, "من فضلك اختر فاتورة من الجدول أولًا", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productCount = 0;
            try { productCount = CountActiveProducts(fatId); }
            catch { /* للتحقق فقط */ }

            if (productCount == 0)
            {
                if (AppMsg.Show(this,
                        "الفاتورة رقم " + fatId + " ليس بها أصناف للطباعة.\nهل تريد إضافة أصناف الآن؟",
                        "فاتورة فارغة",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    OpenAddProducts(fatId);
                }
                return;
            }

            string safeFatId = fatId.Replace("'", "''");
            string query = @"SELECT p.Product_id, p.product_Name, p.realQTY, p.product_QTY,
                                    p.Product_PurchPrice, p.Product_SellPrice, p.product_total
                             FROM tblProduct AS p
                             WHERE p.fatora_id = '" + safeFatId + @"'
                               AND p.pf_status = 1
                               AND p.f_status = 1
                             ORDER BY p.ID DESC";

            Reports report = null;
            await ButtonLoader.RunAsync(btnPrintOne, () =>
            {
                report = new Reports(fatId);
                report.LoadFatoraItems(query, fatId);
            }, "جاري التجهيز...");

            if (report != null)
                report.ShowDialog(this);
        }
    }
}
