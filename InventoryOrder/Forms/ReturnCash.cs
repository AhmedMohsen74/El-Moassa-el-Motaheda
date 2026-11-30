using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class ReturnCash : Form
    {
        string CS = Db.CS;
        string repID;
        string title = "المؤسسة المتحدة للتكيف";
        public ReturnCash(string clientiD)
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            CancelButton = button1;
            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) { e.Handled = true; Close(); }
            };
            txtprodid.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    loadCashClient();
                }
            };
            repID = clientiD;
            loadCashClient();
            lblrep.Text = repID;
            Shown += (s, e) => { txtprodid.Focus(); txtprodid.SelectAll(); };
        }

        public void loadCashClient()
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    dgvReturn.Rows.Clear();

                    string query = @"SELECT sdate, fatora_id, product_id, QTY, price, total
                                     FROM dbo.tblCash
                                     WHERE out_ClientReportnumb = @rep
                                       AND CONVERT(date, sdate) BETWEEN @from AND @to
                                       AND (@pid = N'' OR product_id = @pid)
                                     ORDER BY sdate DESC, Cash_id DESC";

                    using (SqlCommand cm = new SqlCommand(query, cn))
                    {
                        cm.Parameters.Add("@rep", SqlDbType.VarChar, 50).Value = repID ?? "";
                        cm.Parameters.Add("@from", SqlDbType.Date).Value = dtFromSoldItems.Value.Date;
                        cm.Parameters.Add("@to", SqlDbType.Date).Value = dtToSoldItems.Value.Date;
                        cm.Parameters.Add("@pid", SqlDbType.NVarChar, 50).Value =
                            string.IsNullOrWhiteSpace(txtprodid.Text) ? "" : txtprodid.Text.Trim();

                        cn.Open();
                        using (SqlDataReader dr = cm.ExecuteReader())
                        {
                            int i = 0;
                            while (dr.Read())
                            {
                                i++;
                                dgvReturn.Rows.Add(i,
                                    dr[0] == DBNull.Value ? "" : Convert.ToDateTime(dr[0]).ToString("yyyy-MM-dd HH:mm"),
                                    dr[1].ToString(),
                                    dr[2].ToString(),
                                    dr[3].ToString(),
                                    dr[4].ToString(),
                                    dr[5].ToString());
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppMsg.Show("تعذر تحميل العمليات:\n" + ex.Message, title,
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void dgvReturn_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dgvReturn.Columns[e.ColumnIndex].Name;
            if (colName == "print")
            {
                Damaged d = new Damaged();
                d.txtReport.Text = lblrep.Text;
                d.txtFatoraid.Text = this.dgvReturn.CurrentRow.Cells[2].Value.ToString();
                d.txtProductid.Text = this.dgvReturn.CurrentRow.Cells[3].Value.ToString();
                d.Text = "تلفيات لرقم بلاغ:" + this.dgvReturn.CurrentRow.Cells[1].Value.ToString();

                d.txtProductid.ReadOnly = true;
                d.txtFatoraid.ReadOnly = true;
                d.txtReport.ReadOnly = true;
                d.ShowDialog();
            }
        }

        private async void btnprint_Click(object sender, EventArgs e)
        {
            if (dgvReturn.Rows.Count == 0)
            {
                AppMsg.Show("لا توجد بيانات للتصدير", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ButtonLoader.RunAsync(btnprint, () =>
            {
                try
                {
                    Microsoft.Office.Interop.Excel.Application XcelApp = new Microsoft.Office.Interop.Excel.Application();
                    XcelApp.Application.Workbooks.Add(Type.Missing);
                    ((Microsoft.Office.Interop.Excel.Worksheet)XcelApp.ActiveSheet).DisplayRightToLeft = true;

                    int columnCount = dgvReturn.Columns.Count;
                    List<int> validColumnIndices = new List<int>();
                    for (int i = 0; i < columnCount; i++)
                    {
                        var columnType = dgvReturn.Columns[i].ValueType;
                        if (columnType != typeof(System.Drawing.Image) && columnType != typeof(System.Drawing.Bitmap))
                            validColumnIndices.Add(i);
                    }

                    for (int i = 0; i < validColumnIndices.Count; i++)
                        XcelApp.Cells[1, i + 1] = ExcelExport.Text(dgvReturn.Columns[validColumnIndices[i]].HeaderText);

                    for (int i = 0; i < dgvReturn.Rows.Count; i++)
                    {
                        for (int j = 0; j < validColumnIndices.Count; j++)
                        {
                            XcelApp.Cells[i + 2, j + 1] = ExcelExport.Text(
                                dgvReturn.Rows[i].Cells[validColumnIndices[j]].Value);
                        }
                    }

                    XcelApp.Columns.AutoFit();
                    XcelApp.Visible = true;
                }
                catch (Exception ex)
                {
                    AppMsg.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }, "جاري التصدير...");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            loadCashClient();
        }
    }
}
