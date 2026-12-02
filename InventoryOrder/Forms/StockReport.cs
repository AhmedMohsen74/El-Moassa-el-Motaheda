using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class StockReport : Form
    {
        private readonly string CS = Db.CS;
        private DataTable stockTable;

        public StockReport()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) { e.Handled = true; Close(); }
            };
            ApplyExcelIcon();
        }

        private void StockReport_Load(object sender, EventArgs e)
        {
            LoadStock();
        }

        private void ApplyExcelIcon()
        {
            try
            {
                string iconPath = Path.Combine(Application.StartupPath, "images", "excel_icon.png");
                if (!File.Exists(iconPath))
                    iconPath = Path.Combine(Application.StartupPath, "excel_icon.png");
                if (!File.Exists(iconPath))
                    return;

                Image icon = Image.FromFile(iconPath);
                Image sized = new Bitmap(icon, new Size(40, 40));
                btnExport.Image = sized;
                btnExport.ImageAlign = ContentAlignment.MiddleCenter;
                btnExport.Text = "";
                btnExport.TextImageRelation = TextImageRelation.Overlay;
            }
            catch
            {
                // لو الأيقونة مش موجودة يفضل الزر شغال بدون صورة
            }
        }

        private void LoadStock()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(CS))
                using (SqlCommand cmd = new SqlCommand(@"
SELECT
    p.Product_id AS product_id,
    p.fatora_id,
    p.product_Name,
    ISNULL(p.realQTY, 0) AS realQTY,
    ISNULL(p.product_QTY, 0) AS product_QTY,
    ISNULL(TRY_CAST(p.Product_PurchPrice AS DECIMAL(18,2)), 0) AS PurchPrice,
    ISNULL(TRY_CAST(p.Product_SellPrice AS DECIMAL(18,2)), 0) AS SellPrice,
    ISNULL(p.product_QTY, 0) * ISNULL(TRY_CAST(p.Product_PurchPrice AS DECIMAL(18,2)), 0) AS StockCostValue,
    ISNULL(p.product_QTY, 0) * ISNULL(TRY_CAST(p.Product_SellPrice AS DECIMAL(18,2)), 0) AS StockSalesValue,
    ISNULL(sales.SoldQty, 0) AS SoldQty,
    sales.LastSaleDate,
    CASE
        WHEN ISNULL(p.product_QTY, 0) <= 0 THEN N'نفد'
        WHEN ISNULL(p.product_QTY, 0) <= ISNULL(p.MinQty, 2) THEN N'ناقص'
        ELSE N'متاح'
    END AS StockStatus
FROM dbo.tblProduct AS p
LEFT JOIN
(
    SELECT ProductID,
           SUM(ISNULL(QTY, 0)) AS SoldQty,
           MAX(sdate) AS LastSaleDate
    FROM dbo.tblCash
    WHERE C_Status = 'Sold' AND ProductID IS NOT NULL
    GROUP BY ProductID
) AS sales ON sales.ProductID = p.ID
WHERE p.f_status = 1
  AND p.pf_status = 1
ORDER BY p.ID DESC", cn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    stockTable = new DataTable();
                    da.Fill(stockTable);
                }

                if (!stockTable.Columns.Contains("Seq"))
                {
                    DataColumn seq = stockTable.Columns.Add("Seq", typeof(int));
                    seq.SetOrdinal(0);
                }

                dgv.DataSource = stockTable;
                FormatGrid();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                AppMsg.Show("تعذر تحميل تقرير المخازن:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            if (dgv.Columns.Count == 0) return;

            SetCol("Seq", "تسلسل", 45f, true);
            SetCol("product_id", "كود الصنف", 95f, true);
            SetCol("fatora_id", "الفاتورة", 105f, true);
            SetCol("product_Name", "اسم الصنف", 260f, false);
            SetCol("realQTY", "الكمية الأصلية", 70f, true);
            SetCol("product_QTY", "المتبقية", 55f, true);
            SetCol("PurchPrice", "سعر الشراء", 105f, true);
            SetCol("SellPrice", "سعر البيع", 105f, true);
            SetCol("StockCostValue", "قيمة المخزون", 125f, true);
            SetCol("StockSalesValue", "قيمة البيع المحتملة", 145f, true);
            SetCol("SoldQty", "المباع إجمالًا", 105f, true);
            SetCol("LastSaleDate", "آخر بيع", 125f, true);
            SetCol("StockStatus", "الحالة", 90f, true);

            string[] moneyColumns = { "PurchPrice", "SellPrice", "StockCostValue", "StockSalesValue" };
            foreach (string moneyColumn in moneyColumns)
            {
                if (dgv.Columns.Contains(moneyColumn))
                    dgv.Columns[moneyColumn].DefaultCellStyle.Format = "#,##0.00";
            }
            if (dgv.Columns.Contains("LastSaleDate"))
                dgv.Columns["LastSaleDate"].DefaultCellStyle.Format = "dd/MM/yyyy";

            dgv.RowHeadersVisible = false;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            if (dgv.Columns.Contains("product_Name"))
                dgv.Columns["product_Name"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void SetCol(string name, string header, float fillWeight, bool center)
        {
            if (!dgv.Columns.Contains(name)) return;
            DataGridViewColumn col = dgv.Columns[name];
            col.HeaderText = header;
            col.FillWeight = fillWeight;
            col.MinimumWidth = center ? 55 : 120;
            if (center)
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void RenumberSeq()
        {
            if (stockTable == null || !stockTable.Columns.Contains("Seq")) return;
            int i = 1;
            foreach (DataRowView row in stockTable.DefaultView)
                row["Seq"] = i++;
        }

        private void ApplyFilter()
        {
            if (stockTable == null) return;
            string q = (txtSearch.Text ?? "").Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(q))
            {
                stockTable.DefaultView.RowFilter = "";
            }
            else
            {
                stockTable.DefaultView.RowFilter =
                    "Convert(product_id, 'System.String') LIKE '%" + q + "%'" +
                    " OR Convert(fatora_id, 'System.String') LIKE '%" + q + "%'" +
                    " OR Convert(product_Name, 'System.String') LIKE '%" + q + "%'";
            }
            RenumberSeq();

            decimal stockValue = 0m;
            decimal potentialSalesValue = 0m;
            foreach (DataRowView row in stockTable.DefaultView)
            {
                if (row["StockCostValue"] != DBNull.Value && row["StockCostValue"] != null)
                    stockValue += Convert.ToDecimal(row["StockCostValue"]);
                if (row["StockSalesValue"] != DBNull.Value && row["StockSalesValue"] != null)
                    potentialSalesValue += Convert.ToDecimal(row["StockSalesValue"]);
            }

            lblCount.Text = "عدد الأصناف: " + stockTable.DefaultView.Count +
                "  |  قيمة المخزون: " + stockValue.ToString("#,##0.00") + " ج.م" +
                "  |  قيمة البيع المحتملة: " + potentialSalesValue.ToString("#,##0.00") + " ج.م" +
                (string.IsNullOrEmpty(q) ? "" : "  |  بحث: " + q);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            if (stockTable == null || stockTable.DefaultView.Count == 0)
            {
                AppMsg.Show("لا توجد بيانات للطباعة", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string filter = (txtSearch.Text ?? "").Trim().Replace("'", "''");
            string whereExtra = string.IsNullOrEmpty(filter)
                ? ""
                : " AND (p.Product_id LIKE N'%" + filter + "%' OR p.fatora_id LIKE N'%" + filter + "%' OR p.product_Name LIKE N'%" + filter + "%')";

            string sql = @"
SELECT
    CAST(p.Product_id AS nvarchar(50)) AS product_id,
    CAST(p.fatora_id AS nvarchar(50)) AS fatora_id,
    CAST(p.product_Name AS nvarchar(200)) AS product_Name,
    CAST(ISNULL(p.realQTY, 0) AS nvarchar(50)) AS realQTY,
    CAST(ISNULL(p.product_QTY, 0) AS nvarchar(50)) AS product_QTY
FROM dbo.tblProduct AS p
WHERE p.f_status = 1
  AND p.pf_status = 1" + whereExtra + @"
ORDER BY p.ID DESC";

            string param = string.IsNullOrEmpty(filter)
                ? "كل الأصناف النشطة — " + DateTime.Now.ToString("dd/MM/yyyy")
                : "بحث: " + filter + " — " + DateTime.Now.ToString("dd/MM/yyyy");

            Reports report = null;
            await ButtonLoader.RunAsync(btnPrint, () =>
            {
                report = new Reports("");
                report.LoadStock(sql, param);
            }, "جاري التجهيز...");

            if (report != null)
                report.ShowDialog();
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            if (dgv.Rows.Count == 0)
            {
                AppMsg.Show("لا توجد بيانات للتصدير", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ButtonLoader.RunAsync(btnExport, ExportToExcel, "جاري التصدير...");
        }

        private void ExportToExcel()
        {
            try
            {
                Microsoft.Office.Interop.Excel.Application XcelApp = new Microsoft.Office.Interop.Excel.Application();
                XcelApp.Application.Workbooks.Add(Type.Missing);
                Microsoft.Office.Interop.Excel.Worksheet sheet =
                    (Microsoft.Office.Interop.Excel.Worksheet)XcelApp.ActiveSheet;
                sheet.DisplayRightToLeft = true;
                sheet.Name = "تقرير المخازن";

                List<int> cols = new List<int>();
                for (int c = 0; c < dgv.Columns.Count; c++)
                {
                    if (dgv.Columns[c].Visible)
                        cols.Add(c);
                }

                for (int i = 0; i < cols.Count; i++)
                    XcelApp.Cells[1, i + 1] = ExcelExport.Text(dgv.Columns[cols[i]].HeaderText);

                for (int r = 0; r < dgv.Rows.Count; r++)
                {
                    for (int j = 0; j < cols.Count; j++)
                        XcelApp.Cells[r + 2, j + 1] = ExcelExport.Text(dgv.Rows[r].Cells[cols[j]].Value);
                }

                XcelApp.Columns.AutoFit();
                XcelApp.Visible = true;
            }
            catch (Exception ex)
            {
                AppMsg.Show("تعذر التصدير إلى Excel. تأكد من تثبيت Microsoft Excel.\n" + ex.Message,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadStock();
        }
    }
}
