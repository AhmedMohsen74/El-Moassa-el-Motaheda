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

        public Dashboard()
        {
            InitializeComponent();
            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, e) => UpdateHeaderClock();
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
            LoadLowStock();
            UpdateHeaderClock();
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
SELECT ISNULL(SUM(total),0) FROM tblCash
WHERE C_Status = 'Sold' AND CONVERT(date, sdate) = CONVERT(date, GETDATE())", con))
                    {
                        lblSalesToday.Text = FormatMoney(Convert.ToDouble(cmd.ExecuteScalar()));
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID(N'dbo.tblExpenses', N'U') IS NULL SELECT 0;
ELSE SELECT ISNULL(SUM(Expense_Price),0) FROM tblExpenses
     WHERE Expense_Date = CONVERT(date, GETDATE())", con))
                    {
                        lblExpensesToday.Text = FormatMoney(Convert.ToDouble(cmd.ExecuteScalar()));
                    }
                }
            }
            catch
            {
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
  AND product_QTY <= ISNULL(MinQty, 2)", con))
                    {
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
                            dgvLowStock.DataSource = null;
                            return;
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 100
    CAST(Product_id AS nvarchar(50)) AS Barcode,
    ISNULL(product_Name, N'') AS Name,
    CAST(fatora_id AS nvarchar(50)) AS Fatora,
    CAST(product_QTY AS int) AS Qty,
    CAST(ISNULL(MinQty, 2) AS int) AS MinQty
FROM tblProduct
WHERE f_status = 1 AND pf_status = 1
  AND product_QTY <= ISNULL(MinQty, 2)
ORDER BY product_QTY ASC, Product_id", con))
                    {
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            da.Fill(dt);

                        dgvLowStock.DataSource = dt;
                        ApplyLowStockGridStyle();
                        string extra = dt.Rows.Count >= 100 ? " (أعلى 100)" : "";
                        lblLowStockTitle.Text = "تنبيه نقص المخزون  |  " + dt.Rows.Count + " صنف" + extra
                            + "  ·  الحد الأدنى = 2";
                    }
                }
            }
            catch (Exception ex)
            {
                lblLowStockTitle.Text = "تنبيه نقص المخزون  |  تعذر التحميل";
                try { dgvLowStock.DataSource = null; } catch { }
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        private void ApplyLowStockGridStyle()
        {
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

        private static string FormatMoney(double value)
        {
            return value.ToString("#,##0.00", CultureInfo.InvariantCulture) + " ج.م";
        }

        private void btnEditLowStock_Click(object sender, EventArgs e)
        {
            OpenSelectedLowStockProduct();
        }

        private void dgvLowStock_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenSelectedLowStockProduct();
        }

        private void OpenSelectedLowStockProduct()
        {
            DataGridViewRow row = dgvLowStock.CurrentRow;
            if (row == null || row.Index < 0)
            {
                MessageBox.Show("من فضلك اختر صنفًا من جدول نقص المخزون أولًا", "تعديل منتج",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string barcode = Convert.ToString(row.Cells["colBarcode"].Value ?? row.Cells["Barcode"].Value);
            string fatora = Convert.ToString(row.Cells["colFatora"].Value ?? row.Cells["Fatora"].Value);
            if (string.IsNullOrWhiteSpace(barcode) || string.IsNullOrWhiteSpace(fatora))
            {
                MessageBox.Show("بيانات الصف غير مكتملة", "تعديل منتج",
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
                                MessageBox.Show("تعذر العثور على المنتج في قاعدة البيانات", "تعديل منتج",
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

                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر فتح تعديل المنتج:\n" + ex.Message, "تعديل منتج",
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
