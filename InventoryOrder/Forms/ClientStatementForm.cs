using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    /// <summary>
    /// Client statement: profile summary plus sold-item history and
    /// payment/deferred totals from tblSale.
    /// </summary>
    public partial class ClientStatementForm : Form
    {
        private readonly string _reportId;

        public ClientStatementForm(string reportId)
        {
            _reportId = (reportId ?? "").Trim();
            InitializeComponent();
            Text = "كشف حساب العميل: " + _reportId;
            KeyPreview = true;
            lblTitle.Text = "كشف حساب العميل — " + _reportId;
        }

        private void ClientStatementForm_Load(object sender, EventArgs e)
        {
            LoadStatement();
        }

        private void ClientStatementForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void LoadStatement()
        {
            try
            {
                BusinessSchema.Ensure();
                string clientName = _reportId;
                string phone = "";
                string address = "";

                using (SqlConnection cn = new SqlConnection(Db.CS))
                {
                    cn.Open();
                    using (SqlCommand profile = new SqlCommand(@"
SELECT out_ClientName, ISNULL(ClientPhone, '') AS ClientPhone, ISNULL(ClientAddress, '') AS ClientAddress
FROM dbo.tblClient WHERE out_ClientReportnumb = @id", cn))
                    {
                        profile.Parameters.AddWithValue("@id", _reportId);
                        using (SqlDataReader dr = profile.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                clientName = Convert.ToString(dr[0]);
                                phone = Convert.ToString(dr[1]);
                                address = Convert.ToString(dr[2]);
                            }
                        }
                    }

                    int ops = 0;
                    decimal total = 0m, paid = 0m, remaining = 0m;
                    string lastDate = "—";
                    using (SqlCommand summary = new SqlCommand(@"
SELECT COUNT(*),
       ISNULL(SUM(TotalAmount), 0),
       ISNULL(SUM(PaidAmount), 0),
       ISNULL(SUM(RemainingAmount), 0),
       MAX(SaleDate)
FROM dbo.tblSale
WHERE ClientReport = @id", cn))
                    {
                        summary.Parameters.AddWithValue("@id", _reportId);
                        using (SqlDataReader dr = summary.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                ops = Convert.ToInt32(dr[0]);
                                total = Convert.ToDecimal(dr[1]);
                                paid = Convert.ToDecimal(dr[2]);
                                remaining = Convert.ToDecimal(dr[3]);
                                lastDate = dr[4] == DBNull.Value ? "—" : Convert.ToDateTime(dr[4]).ToString("dd/MM/yyyy");
                            }
                        }
                    }

                    lblSummary.Text =
                        "العميل: " + clientName +
                        (string.IsNullOrWhiteSpace(phone) ? "" : "  |  الهاتف: " + phone) +
                        (string.IsNullOrWhiteSpace(address) ? "" : "  |  العنوان: " + address) +
                        "\nعدد العمليات: " + ops +
                        "  |  آخر عملية: " + lastDate +
                        "  |  إجمالي المشتريات: " + FormatMoney(total) +
                        "  |  المدفوع: " + FormatMoney(paid) +
                        "  |  المتبقي: " + FormatMoney(remaining);
                }

                LoadItems();
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, "تعذر تحميل كشف الحساب:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadItems()
        {
            dgv.Rows.Clear();
            using (SqlConnection cn = new SqlConnection(Db.CS))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT c.transno, c.sdate, c.product_id, p.product_Name,
       c.QTY, c.price, c.total,
       ISNULL(s.PaymentMethod, N'') AS PaymentMethod,
       ISNULL(s.RemainingAmount, 0) AS RemainingAmount
FROM dbo.tblCash AS c
LEFT JOIN dbo.tblProduct AS p
  ON c.ProductID = p.ID AND c.product_id = p.Product_id AND c.fatora_id = p.fatora_id
LEFT JOIN dbo.tblSale AS s ON s.TransNo = c.transno
WHERE c.out_ClientReportnumb = @id AND c.C_Status = 'Sold'
ORDER BY c.sdate DESC, c.Cash_id DESC", cn))
            {
                cmd.Parameters.AddWithValue("@id", _reportId);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    int i = 0;
                    while (dr.Read())
                    {
                        i++;
                        dgv.Rows.Add(
                            i,
                            Convert.ToString(dr["transno"]),
                            dr["sdate"] == DBNull.Value ? "" : Convert.ToDateTime(dr["sdate"]).ToString("dd/MM/yyyy HH:mm"),
                            Convert.ToString(dr["product_id"]),
                            Convert.ToString(dr["product_Name"]),
                            Convert.ToString(dr["QTY"]),
                            Convert.ToDecimal(dr["price"]).ToString("0.00"),
                            Convert.ToDecimal(dr["total"]).ToString("0.00"),
                            Convert.ToString(dr["PaymentMethod"]),
                            Convert.ToDecimal(dr["RemainingAmount"]).ToString("0.00"));
                    }
                }
            }
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            if (dgv.Rows.Count == 0)
            {
                AppMsg.Show(this, "لا توجد بيانات للتصدير.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ButtonLoader.RunAsync(btnExport, ExportToExcel, "جاري التصدير...");
        }

        private void ExportToExcel()
        {
            try
            {
                Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                app.Workbooks.Add(Type.Missing);
                Microsoft.Office.Interop.Excel.Worksheet sheet =
                    (Microsoft.Office.Interop.Excel.Worksheet)app.ActiveSheet;
                sheet.DisplayRightToLeft = true;
                sheet.Name = "كشف حساب";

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

        private static string FormatMoney(decimal value)
        {
            return value.ToString("#,##0.00") + " ج.م";
        }
    }
}
