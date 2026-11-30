using System;
using System.Drawing;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class ProfitReport : Form
    {
        public ProfitReport()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            AcceptButton = btnLoad;
            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) { e.Handled = true; Close(); }
            };
            ApplyPrintIcon();
        }

        private void ApplyPrintIcon()
        {
            try
            {
                string iconPath = Path.Combine(Application.StartupPath, "images", "3643740_device_paper_print_printer_write_icon.png");
                if (!File.Exists(iconPath))
                    iconPath = Path.Combine(Application.StartupPath, "3643740_device_paper_print_printer_write_icon.png");
                if (!File.Exists(iconPath))
                    return;

                Image icon = Image.FromFile(iconPath);
                btnPrint.Image = new Bitmap(icon, new Size(48, 48));
                btnPrint.ImageAlign = ContentAlignment.MiddleCenter;
                btnPrint.Text = "";
            }
            catch
            {
                // الزر يفضل شغال بدون صورة
            }
        }

        private void ProfitReport_Load(object sender, EventArgs e)
        {
            dtFrom.Value = DateTime.Today;
            dtTo.Value = DateTime.Today;
            LoadProfit();
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            dtFrom.Value = DateTime.Today;
            dtTo.Value = DateTime.Today;
            LoadProfit();
        }

        private void btnMonth_Click(object sender, EventArgs e)
        {
            DateTime now = DateTime.Today;
            dtFrom.Value = new DateTime(now.Year, now.Month, 1);
            dtTo.Value = now;
            LoadProfit();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadProfit();
        }

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            if (dtFrom.Value.Date > dtTo.Value.Date)
            {
                AppMsg.Show("تاريخ البداية يجب أن يكون قبل أو يساوي تاريخ النهاية", "تقرير الأرباح",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string param = "تقرير الأرباح  |  من: " + dtFrom.Value.ToString("dd/MM/yyyy")
                           + "  إلى: " + dtTo.Value.ToString("dd/MM/yyyy");
            string from = dtFrom.Value.ToString("yyyy-MM-dd");
            string to = dtTo.Value.ToString("yyyy-MM-dd");

            string query = @"
SELECT p.fatora_id,
       c.product_id,
       p.product_Name,
       AVG(c.price) AS price,
       CAST(SUM(c.QTY) AS nvarchar(50)) AS qty,
       SUM(c.total) - SUM(c.QTY * CASE WHEN ISNUMERIC(p.Product_PurchPrice)=1
                                       THEN CONVERT(float, p.Product_PurchPrice) ELSE 0 END) AS Total
FROM tblCash AS c
INNER JOIN tblProduct AS p
  ON c.ProductID = p.ID
 AND c.product_id = p.Product_id
 AND c.fatora_id = p.fatora_id
WHERE c.C_Status = 'Sold'
  AND CONVERT(date, c.sdate) BETWEEN '" + from + "' AND '" + to + @"'
GROUP BY p.fatora_id, c.product_id, p.product_Name
ORDER BY p.fatora_id, c.product_id";

            Reports report = null;
            await ButtonLoader.RunAsync(btnPrint, () =>
            {
                report = new Reports("");
                report.LoadProfit(query, param);
            }, "جاري التجهيز...");

            if (report != null)
                report.ShowDialog();
        }

        private void LoadProfit()
        {
            dgv.Rows.Clear();
            double sales = 0, cost = 0, expenses = 0;
            try
            {
                if (dtFrom.Value.Date > dtTo.Value.Date)
                {
                    AppMsg.Show("تاريخ البداية يجب أن يكون قبل أو يساوي تاريخ النهاية", "تقرير الأرباح",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool isToday = dtFrom.Value.Date == DateTime.Today && dtTo.Value.Date == DateTime.Today;
                bool isMonth = dtFrom.Value.Date == new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
                               && dtTo.Value.Date == DateTime.Today;
                if (isToday) lblPeriod.Text = "الفترة: ربح اليوم";
                else if (isMonth) lblPeriod.Text = "الفترة: ربح هذا الشهر";
                else lblPeriod.Text = "الفترة: من " + dtFrom.Value.ToString("dd/MM/yyyy") + " إلى " + dtTo.Value.ToString("dd/MM/yyyy");

                using (SqlConnection cn = Db.Open())
                {
                    string q = @"
SELECT p.fatora_id, c.product_id, p.product_Name,
       SUM(c.QTY) AS qty,
       AVG(c.price) AS sellPrice,
       AVG(CASE WHEN ISNUMERIC(p.Product_PurchPrice)=1 THEN CONVERT(float, p.Product_PurchPrice) ELSE 0 END) AS purchPrice,
       SUM(c.total) AS salesTotal,
       SUM(c.QTY * CASE WHEN ISNUMERIC(p.Product_PurchPrice)=1 THEN CONVERT(float, p.Product_PurchPrice) ELSE 0 END) AS costTotal
FROM tblCash AS c
INNER JOIN tblProduct AS p
  ON c.ProductID = p.ID AND c.product_id = p.Product_id AND c.fatora_id = p.fatora_id
WHERE c.C_Status = 'Sold'
  AND CONVERT(date, c.sdate) BETWEEN @from AND @to
GROUP BY p.fatora_id, c.product_id, p.product_Name
ORDER BY p.fatora_id, c.product_id";

                    using (SqlCommand cmd = new SqlCommand(q, cn))
                    {
                        cmd.Parameters.AddWithValue("@from", dtFrom.Value.Date);
                        cmd.Parameters.AddWithValue("@to", dtTo.Value.Date);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            int i = 0;
                            while (dr.Read())
                            {
                                i++;
                                double rowSales = Convert.ToDouble(dr["salesTotal"]);
                                double rowCost = Convert.ToDouble(dr["costTotal"]);
                                double rowProfit = rowSales - rowCost;
                                sales += rowSales;
                                cost += rowCost;
                                dgv.Rows.Add(
                                    i,
                                    dr["fatora_id"].ToString(),
                                    dr["product_id"].ToString(),
                                    dr["product_Name"].ToString(),
                                    dr["qty"].ToString(),
                                    Convert.ToDouble(dr["sellPrice"]).ToString("#,##0.00"),
                                    Convert.ToDouble(dr["purchPrice"] is DBNull ? 0 : dr["purchPrice"]).ToString("#,##0.00"),
                                    rowSales.ToString("#,##0.00"),
                                    rowCost.ToString("#,##0.00"),
                                    rowProfit.ToString("#,##0.00"));
                            }
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID(N'dbo.tblExpenses', N'U') IS NULL SELECT 0;
ELSE SELECT ISNULL(SUM(Expense_Price),0) FROM tblExpenses
     WHERE Expense_Date BETWEEN @from AND @to;", cn))
                    {
                        cmd.Parameters.AddWithValue("@from", dtFrom.Value.Date);
                        cmd.Parameters.AddWithValue("@to", dtTo.Value.Date);
                        expenses = Convert.ToDouble(cmd.ExecuteScalar());
                    }
                }

                double profit = sales - cost;
                double net = profit - expenses;
                lblSales.Text = "إجمالي المبيعات: " + sales.ToString("#,##0.00");
                lblCost.Text = "إجمالي التكلفة: " + cost.ToString("#,##0.00");
                lblProfit.Text = "إجمالي الربح: " + profit.ToString("#,##0.00");
                lblExpenses.Text = "المصروفات: " + expenses.ToString("#,##0.00");
                lblNet.Text = "صافي الربح بعد المصروفات: " + net.ToString("#,##0.00");
            }
            catch (Exception ex)
            {
                AppMsg.Show("تعذر تحميل تقرير الأرباح:\n" + ex.Message, "تقرير الأرباح",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
