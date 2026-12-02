using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    /// <summary>
    /// Suggested purchase order for products at or below their minimum quantity.
    /// The suggested quantity is editable before exporting the order to Excel.
    /// </summary>
    public partial class PurchaseReorderForm : Form
    {
        public PurchaseReorderForm()
        {
            InitializeComponent();
            KeyPreview = true;
        }

        private void PurchaseReorderForm_Load(object sender, EventArgs e)
        {
            LoadReorderList();
        }

        private void PurchaseReorderForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReorderList();
        }

        private void LoadReorderList()
        {
            try
            {
                BusinessSchema.Ensure();
                dgv.Rows.Clear();
                int count = 0;
                decimal totalCost = 0m;

                using (SqlConnection cn = new SqlConnection(Db.CS))
                using (SqlCommand cmd = new SqlCommand(@"
SELECT p.Product_id,
       p.fatora_id,
       p.product_Name,
       ISNULL(p.product_QTY, 0) AS AvailableQty,
       ISNULL(p.MinQty, 2) AS MinQty,
       ISNULL(TRY_CAST(p.Product_PurchPrice AS DECIMAL(18,2)), 0) AS PurchPrice
FROM dbo.tblProduct AS p
WHERE p.f_status = 1
  AND p.pf_status = 1
  AND ISNULL(p.product_QTY, 0) <= ISNULL(p.MinQty, 2)
ORDER BY ISNULL(p.product_QTY, 0) ASC, p.Product_id", cn))
                {
                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            count++;
                            int available = Convert.ToInt32(dr["AvailableQty"]);
                            int min = Convert.ToInt32(dr["MinQty"]);
                            int suggested = (min * 2) - available;
                            if (suggested < 1)
                                suggested = 1;
                            decimal purch = Convert.ToDecimal(dr["PurchPrice"]);
                            decimal cost = purch * suggested;
                            totalCost += cost;
                            dgv.Rows.Add(
                                count,
                                Convert.ToString(dr["Product_id"]),
                                Convert.ToString(dr["fatora_id"]),
                                Convert.ToString(dr["product_Name"]),
                                available.ToString("#,##0"),
                                min.ToString("#,##0"),
                                suggested.ToString("#,##0"),
                                purch.ToString("#,##0.00"),
                                cost.ToString("#,##0.00"));
                        }
                    }
                }

                lblSummary.Text = "عدد الأصناف: " + count +
                    "  |  إجمالي التكلفة المقترحة: " + totalCost.ToString("#,##0.00") + " ج.م" +
                    "  |  عدّل الكمية المقترحة ثم صدّر الطلب";
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, "تعذر تحميل النواقص:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgv_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 6)
                return;
            try
            {
                int suggested;
                if (!int.TryParse(Convert.ToString(dgv.Rows[e.RowIndex].Cells[6].Value), out suggested) || suggested < 1)
                {
                    dgv.Rows[e.RowIndex].Cells[6].Value = "1";
                    suggested = 1;
                }
                decimal purch = Convert.ToDecimal(dgv.Rows[e.RowIndex].Cells[7].Value);
                dgv.Rows[e.RowIndex].Cells[8].Value = (purch * suggested).ToString("#,##0.00");
            }
            catch
            {
            }
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            if (dgv.Rows.Count == 0)
            {
                AppMsg.Show(this, "لا توجد نواقص للتصدير.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ButtonLoader.RunAsync(btnExport, ExportToExcel, "جاري التصدير...");
        }

        private void ExportToExcel()
        {
            try
            {
                decimal totalCost = 0m;
                foreach (DataGridViewRow row in dgv.Rows)
                    totalCost += Convert.ToDecimal(row.Cells[8].Value);

                Microsoft.Office.Interop.Excel.Application app =
                    new Microsoft.Office.Interop.Excel.Application();
                app.Workbooks.Add(Type.Missing);
                Microsoft.Office.Interop.Excel.Worksheet sheet =
                    (Microsoft.Office.Interop.Excel.Worksheet)app.ActiveSheet;
                sheet.DisplayRightToLeft = true;
                sheet.Name = "طلب شراء";

                for (int c = 0; c < dgv.Columns.Count; c++)
                    app.Cells[1, c + 1] = ExcelExport.Text(dgv.Columns[c].HeaderText);

                for (int r = 0; r < dgv.Rows.Count; r++)
                {
                    for (int c = 0; c < dgv.Columns.Count; c++)
                        app.Cells[r + 2, c + 1] = ExcelExport.Text(dgv.Rows[r].Cells[c].Value);
                }

                int totalRow = dgv.Rows.Count + 2;
                app.Cells[totalRow, 1] = ExcelExport.Text("إجمالي التكلفة المقترحة");
                app.Cells[totalRow, 9] = ExcelExport.Text(totalCost.ToString("#,##0.00") + " ج.م");
                app.Columns.AutoFit();
                app.Visible = true;

                AuditLog.Write("PurchaseReorderExport", "Purchasing", "Reorder",
                    "الأصناف: " + dgv.Rows.Count + " | التكلفة: " + totalCost.ToString("0.00"));
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, "تعذر التصدير إلى Excel:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
