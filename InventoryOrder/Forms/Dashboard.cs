using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class Dashboard : Form
    {
        private readonly Timer clockTimer = new Timer();
        private static readonly CultureInfo ArEg = new CultureInfo("ar-EG");
        private DataTable lowStockTable;

        private double _salesToday;
        private double _expensesToday;
        private double _sales7Days;
        private double _salesMonth;
        private double _expensesMonth;
        private string _topProduct;

        public Dashboard()
        {
            InitializeComponent();
            KeyPreview = true;
            KeyDown += Dashboard_KeyDown;
            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, e) => UpdateHeaderClock();
        }

        private void Dashboard_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                e.Handled = true;
                RefreshAll();
            }
        }

        private void btnRefreshDash_Click(object sender, EventArgs e)
        {
            RefreshAll();
        }

        private Mainform GetMain()
        {
            return FindForm() as Mainform;
        }

        private void panelSales_Click(object sender, EventArgs e)
        {
            GetMain()?.OpenCashDialog();
        }

        private void panelFatora_Click(object sender, EventArgs e)
        {
            GetMain()?.OpenFatoraDialog();
        }

        private void panelExpenses_Click(object sender, EventArgs e)
        {
            GetMain()?.OpenExpensesDialog(1);
        }

        private void panelClients_Click(object sender, EventArgs e)
        {
            GetMain()?.OpenClientsDialog();
        }

        private void panelProducts_Click(object sender, EventArgs e)
        {
            GetMain()?.OpenProductsDialog();
        }

        public void Clients()
        {
            using (SqlConnection con = new SqlConnection(Db.CS))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM tblClient;", con);
                con.Open();
                lblTotalClients.Text = ((int)cmd.ExecuteScalar()).ToString("#,##0");
            }
        }

        public void fatora()
        {
            using (SqlConnection con = new SqlConnection(Db.CS))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM tblFatora Where f_status = 1;", con);
                con.Open();
                lblTotalFatora.Text = ((int)cmd.ExecuteScalar()).ToString("#,##0");
            }
        }

        public void Products()
        {
            using (SqlConnection con = new SqlConnection(Db.CS))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM tblProduct where f_status = 1 and pf_status = 1;", con);
                con.Open();
                lblTotalProducts.Text = ((int)cmd.ExecuteScalar()).ToString("#,##0");
            }
        }

        public void RefreshAll()
        {
            Clients();
            fatora();
            Products();
            LoadTodayTotals();
            UpdateNetToday();
            UpdatePeriodSummary();
            LoadLowStock();
            UpdateHeaderClock();
            if (lblLastRefresh != null)
                lblLastRefresh.Text = "آخر تحديث: " + DateTime.Now.ToString("hh:mm:ss tt", ArEg);
        }

        private void UpdateNetToday()
        {
            double net = _salesToday - _expensesToday;
            lblNetToday.Text = "صافي اليوم (مبيعات − مصروفات) = " + FormatMoney(Math.Abs(net))
                + (net >= 0 ? "  ·  ربح يومي" : "  ·  عجز يومي");
            lblNetToday.ForeColor = net >= 0
                ? Color.FromArgb(180, 230, 180)
                : Color.FromArgb(255, 180, 160);
        }

        private void UpdatePeriodSummary()
        {
            if (lblPeriodSummary == null)
                return;
            double netMonth = _salesMonth - _expensesMonth;
            lblPeriodSummary.Text =
                "آخر 7 أيام: " + FormatMoney(_sales7Days) +
                "  |  هذا الشهر مبيعات: " + FormatMoney(_salesMonth) +
                "  |  مصروفات الشهر: " + FormatMoney(_expensesMonth) +
                "  |  صافي الشهر: " + FormatMoney(netMonth) +
                (string.IsNullOrWhiteSpace(_topProduct) ? "" : "  |  الأعلى مبيعًا: " + _topProduct);
        }

        private void UpdateHeaderClock()
        {
            lblHeaderDate.Text = DateTime.Now.ToString("dddd  dd/MM/yyyy  hh:mm:ss tt", ArEg);
        }

        private void LoadTodayTotals()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Db.CS))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID(N'dbo.tblSale', N'U') IS NOT NULL
    SELECT ISNULL(SUM(TotalAmount),0) FROM dbo.tblSale
    WHERE CONVERT(date, SaleDate) = CONVERT(date, GETDATE());
ELSE
    SELECT ISNULL(SUM(total),0) FROM tblCash
    WHERE C_Status = 'Sold' AND CONVERT(date, sdate) = CONVERT(date, GETDATE())", con))
                    {
                        _salesToday = Convert.ToDouble(cmd.ExecuteScalar());
                        lblSalesToday.Text = FormatMoney(_salesToday);
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID(N'dbo.tblExpenses', N'U') IS NULL SELECT 0;
ELSE SELECT ISNULL(SUM(Expense_Price),0) FROM tblExpenses
     WHERE Expense_Date = CONVERT(date, GETDATE())", con))
                    {
                        _expensesToday = Convert.ToDouble(cmd.ExecuteScalar());
                        lblExpensesToday.Text = FormatMoney(_expensesToday);
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID(N'dbo.tblSale', N'U') IS NOT NULL
    SELECT ISNULL(SUM(TotalAmount),0) FROM dbo.tblSale
    WHERE CONVERT(date, SaleDate) >= DATEADD(day, -6, CONVERT(date, GETDATE()));
ELSE
    SELECT ISNULL(SUM(total),0) FROM tblCash
    WHERE C_Status = 'Sold'
      AND CONVERT(date, sdate) >= DATEADD(day, -6, CONVERT(date, GETDATE()))", con))
                    {
                        _sales7Days = Convert.ToDouble(cmd.ExecuteScalar());
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID(N'dbo.tblSale', N'U') IS NOT NULL
    SELECT ISNULL(SUM(TotalAmount),0) FROM dbo.tblSale
    WHERE MONTH(SaleDate) = MONTH(GETDATE())
      AND YEAR(SaleDate) = YEAR(GETDATE());
ELSE
    SELECT ISNULL(SUM(total),0) FROM tblCash
    WHERE C_Status = 'Sold'
      AND MONTH(sdate) = MONTH(GETDATE())
      AND YEAR(sdate) = YEAR(GETDATE())", con))
                    {
                        _salesMonth = Convert.ToDouble(cmd.ExecuteScalar());
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID(N'dbo.tblExpenses', N'U') IS NULL SELECT 0;
ELSE SELECT ISNULL(SUM(Expense_Price),0) FROM tblExpenses
     WHERE Expense_Date >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)", con))
                    {
                        _expensesMonth = Convert.ToDouble(cmd.ExecuteScalar());
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1
    ISNULL(p.product_Name, N'') + N' (' + CAST(SUM(c.QTY) AS nvarchar(20)) + N')'
FROM tblCash AS c
INNER JOIN tblProduct AS p ON p.ID = c.ProductID
WHERE c.C_Status = 'Sold'
  AND c.sdate >= DATEADD(day, -29, GETDATE())
GROUP BY p.ID, p.product_Name
ORDER BY SUM(c.QTY) DESC", con))
                    {
                        object top = cmd.ExecuteScalar();
                        _topProduct = top == null || top == DBNull.Value ? "" : top.ToString().Trim();
                    }
                }
            }
            catch
            {
                _salesToday = 0;
                _expensesToday = 0;
                _sales7Days = 0;
                _salesMonth = 0;
                _expensesMonth = 0;
                _topProduct = "";
                lblSalesToday.Text = "—";
                lblExpensesToday.Text = "—";
            }
        }

        public int GetLowStockCount()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Db.CS))
                {
                    con.Open();
                    using (SqlCommand check = new SqlCommand("SELECT COL_LENGTH('dbo.tblProduct','MinQty')", con))
                    {
                        object col = check.ExecuteScalar();
                        if (col == null || col == DBNull.Value) return 0;
                    }
                    using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(*) FROM tblProduct
WHERE f_status = 1 AND pf_status = 1
  AND product_QTY <= ISNULL(MinQty, @minQty)", con))
                    {
                        cmd.Parameters.AddWithValue("@minQty", AppSettings.GetDefaultMinQty());
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch
            {
                return 0;
            }
        }

        private void LoadLowStock()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Db.CS))
                {
                    con.Open();
                    using (SqlCommand check = new SqlCommand("SELECT COL_LENGTH('dbo.tblProduct','MinQty')", con))
                    {
                        object col = check.ExecuteScalar();
                        if (col == null || col == DBNull.Value)
                        {
                            lblLowStockTitle.Text = "تنبيه نقص المخزون  |  شغّل سكربت الترحيل أولًا";
                            lowStockTable = null;
                            dgvLowStock.DataSource = null;
                            return;
                        }
                    }

                    int defMin = AppSettings.GetDefaultMinQty();
                    using (SqlCommand cmd = new SqlCommand(@"
SELECT
    CAST(Product_id AS nvarchar(50)) AS Barcode,
    ISNULL(product_Name, N'') AS Name,
    CAST(fatora_id AS nvarchar(50)) AS Fatora,
    CAST(product_QTY AS int) AS Qty,
    CAST(ISNULL(MinQty, @minQty) AS int) AS MinQty
FROM tblProduct
WHERE f_status = 1 AND pf_status = 1
  AND product_QTY <= ISNULL(MinQty, @minQty)
ORDER BY product_QTY ASC, Product_id", con))
                    {
                        cmd.Parameters.AddWithValue("@minQty", defMin);
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            da.Fill(dt);

                        lowStockTable = dt;
                        dgvLowStock.AutoGenerateColumns = false;
                        dgvLowStock.DataSource = null;
                        dgvLowStock.DataSource = lowStockTable.DefaultView;
                        EnsureEditButtonColumn();
                        ApplyLowStockGridStyle();
                        ApplyLowStockFilter();
                    }
                }
            }
            catch (Exception ex)
            {
                lblLowStockTitle.Text = "تنبيه نقص المخزون  |  تعذر التحميل";
                lowStockTable = null;
                try { dgvLowStock.DataSource = null; } catch { }
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        private void EnsureEditButtonColumn()
        {
            // الأعمدة والمقصّات معرّفة في Dashboard.Designer.cs؛ هنا ترتيب العرض فقط (RTL).
            SetDisplayIndex("Barcode", 0);
            SetDisplayIndex("Name", 1);
            SetDisplayIndex("Fatora", 2);
            SetDisplayIndex("Qty", 3);
            SetDisplayIndex("MinQty", 4);
            SetDisplayIndex("colEdit", 5);
        }

        private void SetDisplayIndex(string columnName, int index)
        {
            if (dgvLowStock.Columns.Contains(columnName))
                dgvLowStock.Columns[columnName].DisplayIndex = index;
        }

        private void ApplyLowStockGridStyle()
        {
            SetHeader("Barcode", "كود الصنف");
            SetHeader("Name", "اسم الصنف");
            SetHeader("Fatora", "الفاتورة");
            SetHeader("Qty", "الكمية");
            SetHeader("MinQty", "الحد الأدنى");
            SetHeader("colEdit", "تعديل");
            EnsureEditButtonColumn();

            foreach (DataGridViewColumn col in dgvLowStock.Columns)
            {
                if (col.Name == "colEdit")
                {
                    col.ReadOnly = false;
                    continue;
                }
                col.ReadOnly = true;
            }

            dgvLowStock.ReadOnly = false;
            dgvLowStock.DefaultCellStyle.ForeColor = Color.FromArgb(25, 25, 25);
            dgvLowStock.DefaultCellStyle.BackColor = Color.White;
            dgvLowStock.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgvLowStock.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvLowStock.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(25, 25, 25);
            dgvLowStock.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);
            dgvLowStock.ClearSelection();
            if (dgvLowStock.Rows.Count > 0)
                dgvLowStock.FirstDisplayedScrollingRowIndex = 0;
        }

        private void SetHeader(string columnName, string arabicHeader)
        {
            if (dgvLowStock.Columns.Contains(columnName))
                dgvLowStock.Columns[columnName].HeaderText = arabicHeader;
        }

        private void txtLowStockSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyLowStockFilter();
        }

        private void ApplyLowStockFilter()
        {
            if (lowStockTable == null)
            {
                UpdateLowStockTitle(0, 0);
                return;
            }

            string q = (txtLowStockSearch.Text ?? "").Trim();
            try
            {
                if (string.IsNullOrEmpty(q))
                {
                    lowStockTable.DefaultView.RowFilter = "";
                }
                else
                {
                    string safe = q.Replace("'", "''").Replace("*", "[*]").Replace("%", "[%]");
                    lowStockTable.DefaultView.RowFilter =
                        "Barcode LIKE '%" + safe + "%' OR Fatora LIKE '%" + safe + "%' OR Name LIKE '%" + safe + "%'";
                }
            }
            catch
            {
                lowStockTable.DefaultView.RowFilter = "";
            }

            UpdateLowStockTitle(lowStockTable.DefaultView.Count, lowStockTable.Rows.Count);
        }

        private void UpdateLowStockTitle(int shown, int total)
        {
            if (total <= 0)
            {
                lblLowStockTitle.Text = "تنبيه نقص المخزون  |  لا توجد أصناف";
                if (lblEmptyLowStock != null)
                {
                    lblEmptyLowStock.Text = "لا يوجد نقص مخزون";
                    lblEmptyLowStock.Visible = true;
                    dgvLowStock.Visible = false;
                }
                return;
            }

            if (lblEmptyLowStock != null)
            {
                lblEmptyLowStock.Visible = shown == 0;
                dgvLowStock.Visible = shown > 0;
                if (shown == 0)
                    lblEmptyLowStock.Text = "لا نتائج للبحث الحالي";
            }

            int defMin = AppSettings.GetDefaultMinQty();
            if (shown == total)
                lblLowStockTitle.Text = "تنبيه نقص المخزون  |  " + total + " صنف  ·  الحد الأدنى = " + defMin;
            else
                lblLowStockTitle.Text = "تنبيه نقص المخزون  |  ظاهر " + shown + " من " + total + "  ·  بحث مباشر";
        }

        private void dgvLowStock_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (!dgvLowStock.Columns.Contains("Qty") || !dgvLowStock.Columns.Contains("MinQty")) return;
            if (dgvLowStock.Columns[e.ColumnIndex].Name != "Qty") return;

            try
            {
                var row = dgvLowStock.Rows[e.RowIndex];
                if (row.Cells["Qty"].Value == null || row.Cells["MinQty"].Value == null) return;
                int qty = Convert.ToInt32(row.Cells["Qty"].Value);
                int minQty = Convert.ToInt32(row.Cells["MinQty"].Value);
                if (qty <= 0 || (minQty > 0 && qty <= minQty / 2))
                {
                    e.CellStyle.ForeColor = Color.Maroon;
                    e.CellStyle.Font = new Font(dgvLowStock.Font, FontStyle.Bold);
                    e.CellStyle.BackColor = Color.FromArgb(255, 235, 235);
                }
            }
            catch
            {
            }
        }

        private static string GetCellText(DataGridViewRow row, params string[] columnNames)
        {
            if (row == null) return "";
            foreach (string name in columnNames)
            {
                if (string.IsNullOrEmpty(name)) continue;
                if (!row.DataGridView.Columns.Contains(name)) continue;
                object value = row.Cells[name].Value;
                if (value == null || value == DBNull.Value) continue;
                string text = Convert.ToString(value);
                if (!string.IsNullOrWhiteSpace(text))
                    return text.Trim();
            }
            return "";
        }

        private static string FormatMoney(double value)
        {
            return value.ToString("#,##0.00", CultureInfo.InvariantCulture) + " ج.م";
        }

        private void dgvLowStock_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvLowStock.Columns[e.ColumnIndex].Name != "colEdit") return;
            OpenLowStockProduct(dgvLowStock.Rows[e.RowIndex]);
        }

        private void dgvLowStock_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenLowStockProduct(dgvLowStock.Rows[e.RowIndex]);
        }

        private void OpenLowStockProduct(DataGridViewRow row)
        {
            if (row == null || row.Index < 0)
            {
                AppMsg.Show("من فضلك اختر صنفًا من جدول نقص المخزون أولًا", "تعديل منتج",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string barcode = GetCellText(row, "Barcode", "colBarcode");
            string fatora = GetCellText(row, "Fatora", "colFatora");
            if (string.IsNullOrWhiteSpace(barcode) || string.IsNullOrWhiteSpace(fatora))
            {
                AppMsg.Show("بيانات الصف غير مكتملة", "تعديل منتج",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(Db.CS))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1
    CAST(fatora_id AS nvarchar(50)) AS fatora_id,
    CAST(Product_id AS nvarchar(50)) AS Product_id,
    ISNULL(product_Name, N'') AS product_Name,
    CAST(ISNULL(realQTY, 0) AS int) AS realQTY,
    CAST(ISNULL(product_QTY, 0) AS int) AS product_QTY,
    ISNULL(CONVERT(nvarchar(50), Product_PurchPrice), N'0') AS Product_PurchPrice,
    ISNULL(CONVERT(nvarchar(50), Product_SellPrice), N'0') AS Product_SellPrice,
    ISNULL(CONVERT(nvarchar(50), product_total), N'0') AS product_total
FROM tblProduct
WHERE Product_id = @pid AND fatora_id = @fid
  AND f_status = 1 AND pf_status = 1", con))
                    {
                        cmd.Parameters.AddWithValue("@pid", barcode);
                        cmd.Parameters.AddWithValue("@fid", fatora);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                AppMsg.Show("تعذر العثور على المنتج في قاعدة البيانات", "تعديل منتج",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            UpdateProducts p = new UpdateProducts();
                            p.txtFatId.Text = dr["fatora_id"].ToString();
                            p.txtID.Text = dr["Product_id"].ToString();
                            p.txtname.Text = dr["product_Name"].ToString();
                            p.txtrealQTY.Text = dr["realQTY"].ToString();
                            p.txtQTY.Text = dr["product_QTY"].ToString();
                            p.txtpurch.Text = dr["Product_PurchPrice"].ToString();
                            p.txtsell.Text = dr["Product_SellPrice"].ToString();
                            p.txttotal.Text = dr["product_total"].ToString();
                            p.Text = "تحديث المنتج: " + p.txtID.Text;
                            p.txtFatId.ReadOnly = true;
                            p.txtID.ReadOnly = true;
                            p.ShowDialog();
                        }
                    }
                }

                string keepSearch = txtLowStockSearch.Text;
                RefreshAll();
                txtLowStockSearch.Text = keepSearch;
                ApplyLowStockFilter();
            }
            catch (Exception ex)
            {
                AppMsg.Show("تعذر فتح تعديل المنتج:\n" + ex.Message, "تعديل منتج",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            RefreshAll();
            clockTimer.Start();
        }

        private void Dashboard_Enter(object sender, EventArgs e)
        {
            RefreshAll();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            clockTimer.Stop();
            clockTimer.Dispose();
            base.OnFormClosed(e);
        }
    }
}
