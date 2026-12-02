using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    /// <summary>
    /// Decision reports: top-selling products with margin, daily sales trend,
    /// and expenses grouped by category.
    /// </summary>
    public partial class BusinessReportsForm : Form
    {
        public BusinessReportsForm()
        {
            InitializeComponent();
            KeyPreview = true;
        }

        private void BusinessReportsForm_Load(object sender, EventArgs e)
        {
            cmbReport.SelectedIndex = 0;
            cmbDays.SelectedIndex = 1;
            LoadReport();
        }

        private void BusinessReportsForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void cmbReport_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void cmbDays_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private int SelectedDays()
        {
            if (cmbDays.SelectedIndex == 0)
                return 7;
            if (cmbDays.SelectedIndex == 2)
                return 90;
            return 30;
        }

        private void SetColumns(params string[] columns)
        {
            dgv.Columns.Clear();
            foreach (string column in columns)
                dgv.Columns.Add(column, column);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadReport()
        {
            try
            {
                BusinessSchema.Ensure();
                int days = SelectedDays();
                if (cmbReport.SelectedIndex == 1)
                    LoadTrend(days);
                else if (cmbReport.SelectedIndex == 2)
                    LoadExpensesByCategory(days);
                else
                    LoadTopProducts(days);
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, "تعذر تحميل التقرير:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTopProducts(int days)
        {
            SetColumns("م", "المنتج", "الكمية", "الإيراد", "التكلفة", "الربح", "الهامش");
            using (SqlConnection cn = new SqlConnection(Db.CS))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT p.product_Name,
       SUM(ISNULL(c.QTY, 0)) AS Qty,
       SUM(ISNULL(c.total, 0)) AS Revenue,
       SUM(ISNULL(c.QTY, 0) * ISNULL(TRY_CAST(p.Product_PurchPrice AS DECIMAL(18,2)), 0)) AS Cost
FROM dbo.tblCash AS c
INNER JOIN dbo.tblProduct AS p ON p.ID = c.ProductID
WHERE c.C_Status = 'Sold'
  AND c.sdate >= DATEADD(day, -@days, GETDATE())
GROUP BY p.ID, p.product_Name
ORDER BY Qty DESC", cn))
            {
                cmd.Parameters.AddWithValue("@days", days);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    int i = 0;
                    while (dr.Read())
                    {
                        i++;
                        decimal revenue = Convert.ToDecimal(dr["Revenue"]);
                        decimal cost = Convert.ToDecimal(dr["Cost"]);
                        decimal profit = revenue - cost;
                        string margin = revenue == 0 ? "0.00%" : (profit / revenue * 100m).ToString("0.00") + "%";
                        dgv.Rows.Add(
                            i,
                            Convert.ToString(dr["product_Name"]),
                            Convert.ToInt32(dr["Qty"]).ToString("#,##0"),
                            revenue.ToString("#,##0.00"),
                            cost.ToString("#,##0.00"),
                            profit.ToString("#,##0.00"),
                            margin);
                    }
                }
            }
        }

        private void LoadTrend(int days)
        {
            SetColumns("م", "التاريخ", "المبيعات", "عدد العمليات");
            using (SqlConnection cn = new SqlConnection(Db.CS))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT CONVERT(date, SaleDate) AS SaleDay,
       SUM(TotalAmount) AS Sales,
       COUNT(*) AS Ops
FROM dbo.tblSale
WHERE SaleDate >= DATEADD(day, -@days, GETDATE())
GROUP BY CONVERT(date, SaleDate)
ORDER BY SaleDay", cn))
            {
                cmd.Parameters.AddWithValue("@days", days);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    int i = 0;
                    while (dr.Read())
                    {
                        i++;
                        dgv.Rows.Add(
                            i,
                            Convert.ToDateTime(dr["SaleDay"]).ToString("dd/MM/yyyy"),
                            Convert.ToDecimal(dr["Sales"]).ToString("#,##0.00"),
                            Convert.ToInt32(dr["Ops"]).ToString("#,##0"));
                    }
                }
            }
        }

        private void LoadExpensesByCategory(int days)
        {
            SetColumns("م", "الفئة", "عدد المصروفات", "الإجمالي");
            using (SqlConnection cn = new SqlConnection(Db.CS))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT ISNULL(NULLIF(LTRIM(RTRIM(Expense_Category)), ''), N'عام') AS Category,
       COUNT(*) AS Ops,
       SUM(Expense_Price) AS Total
FROM dbo.tblExpenses
WHERE Expense_Date >= DATEADD(day, -@days, CONVERT(date, GETDATE()))
GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(Expense_Category)), ''), N'عام')
ORDER BY Total DESC", cn))
            {
                cmd.Parameters.AddWithValue("@days", days);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    int i = 0;
                    while (dr.Read())
                    {
                        i++;
                        dgv.Rows.Add(
                            i,
                            Convert.ToString(dr["Category"]),
                            Convert.ToInt32(dr["Ops"]).ToString("#,##0"),
                            Convert.ToDecimal(dr["Total"]).ToString("#,##0.00"));
                    }
                }
            }
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            if (dgv.Rows.Count == 0)
            {
                AppMsg.Show(this, "لا توجد بيانات للتصدير.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ButtonLoader.RunAsync(btnExport, ExportToExcel, "جاري التصدير...");
        }

        private void ExportToExcel()
        {
            try
            {
                Microsoft.Office.Interop.Excel.Application app =
                    new Microsoft.Office.Interop.Excel.Application();
                app.Workbooks.Add(Type.Missing);
                Microsoft.Office.Interop.Excel.Worksheet sheet =
                    (Microsoft.Office.Interop.Excel.Worksheet)app.ActiveSheet;
                sheet.DisplayRightToLeft = true;
                sheet.Name = "تقرير البيزنس";

                for (int c = 0; c < dgv.Columns.Count; c++)
                    app.Cells[1, c + 1] = ExcelExport.Text(dgv.Columns[c].HeaderText);

                for (int r = 0; r < dgv.Rows.Count; r++)
                {
                    for (int c = 0; c < dgv.Columns.Count; c++)
                        app.Cells[r + 2, c + 1] = ExcelExport.Text(dgv.Rows[r].Cells[c].Value);
                }

                app.Columns.AutoFit();
                app.Visible = true;
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, "تعذر التصدير إلى Excel:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
