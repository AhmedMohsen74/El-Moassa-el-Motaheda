using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public class ProfitReport : Form
    {
        private readonly DataGridView dgv = new DataGridView();
        private readonly DateTimePicker dtFrom = new DateTimePicker();
        private readonly DateTimePicker dtTo = new DateTimePicker();
        private readonly Label lblSales = new Label();
        private readonly Label lblCost = new Label();
        private readonly Label lblProfit = new Label();
        private readonly Label lblExpenses = new Label();
        private readonly Label lblNet = new Label();
        private readonly Button btnLoad = new Button();

        public ProfitReport()
        {
            Text = "تقرير الأرباح";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1100, 640);
            Font = new Font("Segoe UI", 10F);

            var panelTop = new Panel { Dock = DockStyle.Top, Height = 70 };
            var lblFrom = new Label { Text = "من", AutoSize = true, Location = new Point(980, 22) };
            dtFrom.Format = DateTimePickerFormat.Short;
            dtFrom.Location = new Point(820, 18);
            dtFrom.Width = 140;
            dtFrom.Value = DateTime.Today.AddDays(-30);

            var lblTo = new Label { Text = "إلى", AutoSize = true, Location = new Point(760, 22) };
            dtTo.Format = DateTimePickerFormat.Short;
            dtTo.Location = new Point(600, 18);
            dtTo.Width = 140;
            dtTo.Value = DateTime.Today;

            btnLoad.Text = "عرض";
            btnLoad.Location = new Point(480, 16);
            btnLoad.Size = new Size(100, 32);
            btnLoad.Click += (s, e) => LoadProfit();

            panelTop.Controls.AddRange(new Control[] { lblFrom, dtFrom, lblTo, dtTo, btnLoad });

            var panelBottom = new Panel { Dock = DockStyle.Bottom, Height = 90 };
            lblSales.AutoSize = true; lblSales.Location = new Point(900, 15);
            lblCost.AutoSize = true; lblCost.Location = new Point(900, 45);
            lblProfit.AutoSize = true; lblProfit.Location = new Point(550, 15); lblProfit.ForeColor = Color.DarkGreen; lblProfit.Font = new Font(Font, FontStyle.Bold);
            lblExpenses.AutoSize = true; lblExpenses.Location = new Point(550, 45);
            lblNet.AutoSize = true; lblNet.Location = new Point(200, 30); lblNet.ForeColor = Color.Navy; lblNet.Font = new Font(Font.FontFamily, 12F, FontStyle.Bold);
            panelBottom.Controls.AddRange(new Control[] { lblSales, lblCost, lblProfit, lblExpenses, lblNet });

            dgv.Dock = DockStyle.Fill;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 32;
            dgv.Columns.Add("No", "#");
            dgv.Columns.Add("Fatora", "الفاتورة");
            dgv.Columns.Add("Barcode", "الباركود");
            dgv.Columns.Add("Name", "الصنف");
            dgv.Columns.Add("Qty", "الكمية");
            dgv.Columns.Add("Sell", "سعر البيع");
            dgv.Columns.Add("Purch", "سعر الشراء");
            dgv.Columns.Add("Sales", "المبيعات");
            dgv.Columns.Add("Cost", "التكلفة");
            dgv.Columns.Add("Profit", "الربح");

            Controls.Add(dgv);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);

            Load += (s, e) => LoadProfit();
        }

        private void LoadProfit()
        {
            dgv.Rows.Clear();
            double sales = 0, cost = 0, expenses = 0;
            try
            {
                using (SqlConnection cn = Db.Open())
                {
                    string q = @"
SELECT p.fatora_id, c.product_id, p.product_Name,
       SUM(c.QTY) AS qty,
       AVG(c.price) AS sellPrice,
       AVG(TRY_CONVERT(float, p.Product_PurchPrice)) AS purchPrice,
       SUM(c.total) AS salesTotal,
       SUM(c.QTY * ISNULL(TRY_CONVERT(float, p.Product_PurchPrice), 0)) AS costTotal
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
                MessageBox.Show(ex.Message, "تقرير الأرباح", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
