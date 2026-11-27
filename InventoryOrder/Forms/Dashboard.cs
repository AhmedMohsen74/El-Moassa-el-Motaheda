using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            EnsureExtraControls();
        }

        private Panel panelSales;
        private Panel panelExpenses;
        private Panel panelLowStock;
        private Label lblSalesToday;
        private Label lblExpensesToday;
        private DataGridView dgvLowStock;
        private bool extrasReady;

        private void EnsureExtraControls()
        {
            if (extrasReady) return;
            extrasReady = true;

            panelSales = new Panel
            {
                Anchor = AnchorStyles.None,
                BackColor = Color.FromArgb(39, 174, 96),
                Location = new Point(176, 108),
                Size = new Size(240, 178)
            };
            var lblS = new Label
            {
                AutoSize = true,
                Font = new Font("Arial Narrow", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(40, 40),
                Text = "مبيعات اليوم"
            };
            lblSalesToday = new Label
            {
                AutoSize = true,
                Font = new Font("Century Gothic", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(70, 95),
                Text = "0.00"
            };
            panelSales.Controls.Add(lblS);
            panelSales.Controls.Add(lblSalesToday);

            panelExpenses = new Panel
            {
                Anchor = AnchorStyles.None,
                BackColor = Color.FromArgb(192, 57, 43),
                Location = new Point(780, 108),
                Size = new Size(240, 178)
            };
            var lblE = new Label
            {
                AutoSize = true,
                Font = new Font("Arial Narrow", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(40, 40),
                Text = "مصروفات اليوم"
            };
            lblExpensesToday = new Label
            {
                AutoSize = true,
                Font = new Font("Century Gothic", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(70, 95),
                Text = "0.00"
            };
            panelExpenses.Controls.Add(lblE);
            panelExpenses.Controls.Add(lblExpensesToday);

            panelLowStock = new Panel
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                Location = new Point(40, 560),
                Size = new Size(1140, 80)
            };
            var lblLow = new Label
            {
                AutoSize = true,
                Font = new Font("Arial Narrow", 12F, FontStyle.Bold),
                Location = new Point(1000, 5),
                Text = "تنبيه نقص المخزون"
            };
            dgvLowStock = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                Location = new Point(0, 30),
                Size = new Size(1140, 48),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };
            dgvLowStock.Columns.Add("Barcode", "الباركود");
            dgvLowStock.Columns.Add("Name", "الصنف");
            dgvLowStock.Columns.Add("Fatora", "الفاتورة");
            dgvLowStock.Columns.Add("Qty", "الكمية");
            dgvLowStock.Columns.Add("Min", "الحد الأدنى");
            panelLowStock.Controls.Add(lblLow);
            panelLowStock.Controls.Add(dgvLowStock);

            // ارفع حجم النافذة لاستيعاب لوحة التنبيه
            if (ClientSize.Height < 680)
                ClientSize = new Size(ClientSize.Width, 680);

            Controls.Add(panelSales);
            Controls.Add(panelExpenses);
            Controls.Add(panelLowStock);
            panelLowStock.BringToFront();
        }

        public void Clients()
        {
            using (SqlConnection con = new SqlConnection(Db.CS))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM tblClient;", con);
                con.Open();
                lblTotalClients.Text = ((int)cmd.ExecuteScalar()).ToString();
            }
        }

        public void fatora()
        {
            using (SqlConnection con = new SqlConnection(Db.CS))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM tblFatora Where f_status = 1;", con);
                con.Open();
                lblTotalFatora.Text = ((int)cmd.ExecuteScalar()).ToString();
            }
        }

        public void Products()
        {
            using (SqlConnection con = new SqlConnection(Db.CS))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM tblProduct where f_status = 1 and pf_status = 1;", con);
                con.Open();
                lblTotalProducts.Text = ((int)cmd.ExecuteScalar()).ToString();
            }
        }

        public void RefreshAll()
        {
            EnsureExtraControls();
            Clients();
            fatora();
            Products();
            LoadTodayTotals();
            LoadLowStock();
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
                        lblSalesToday.Text = Convert.ToDouble(cmd.ExecuteScalar()).ToString("#,##0.00");
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID(N'dbo.tblExpenses', N'U') IS NULL SELECT 0;
ELSE SELECT ISNULL(SUM(Expense_Price),0) FROM tblExpenses
     WHERE Expense_Date = CONVERT(date, GETDATE())", con))
                    {
                        lblExpensesToday.Text = Convert.ToDouble(cmd.ExecuteScalar()).ToString("#,##0.00");
                    }
                }
            }
            catch
            {
                lblSalesToday.Text = "—";
                lblExpensesToday.Text = "—";
            }
        }

        private void LoadLowStock()
        {
            dgvLowStock.Rows.Clear();
            try
            {
                using (SqlConnection con = new SqlConnection(Db.CS))
                {
                    con.Open();
                    // لو العمود مش موجود لسه (قبل تشغيل السكربت) نتجاهل بهدوء
                    using (SqlCommand check = new SqlCommand("SELECT COL_LENGTH('dbo.tblProduct','MinQty')", con))
                    {
                        object col = check.ExecuteScalar();
                        if (col == null || col == DBNull.Value) return;
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 50 Product_id, product_Name, fatora_id, product_QTY, MinQty
FROM tblProduct
WHERE f_status = 1 AND pf_status = 1
  AND product_QTY <= ISNULL(MinQty, 5)
ORDER BY product_QTY ASC, Product_id", con))
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            dgvLowStock.Rows.Add(
                                dr["Product_id"].ToString(),
                                dr["product_Name"].ToString(),
                                dr["fatora_id"].ToString(),
                                dr["product_QTY"].ToString(),
                                dr["MinQty"].ToString());
                        }
                    }
                }
            }
            catch
            {
                // تجاهل لو DB قديمة
            }
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            RefreshAll();
        }

        private void Dashboard_Enter(object sender, EventArgs e)
        {
            RefreshAll();
        }
    }
}
