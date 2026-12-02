using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    /// <summary>
    /// Open carts saved as Pending in tblCash. The caller creates Cash and
    /// calls ResumePendingSale with the selected values after this dialog closes.
    /// </summary>
    public partial class PendingSalesForm : Form
    {
        public string SelectedTransNo { get; private set; }
        public string SelectedClientReport { get; private set; }

        public PendingSalesForm()
        {
            InitializeComponent();
            KeyPreview = true;
        }

        private void PendingSalesForm_Load(object sender, EventArgs e)
        {
            LoadPendingSales();
        }

        private void PendingSalesForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPendingSales();
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                ResumeSelected();
        }

        private void LoadPendingSales()
        {
            try
            {
                BusinessSchema.Ensure();
                dgv.Rows.Clear();
                using (SqlConnection cn = new SqlConnection(Db.CS))
                using (SqlCommand cmd = new SqlCommand(@"
SELECT c.transno,
       c.out_ClientReportnumb,
       ISNULL(MAX(cl.out_ClientName), '') AS ClientName,
       COUNT(*) AS ItemCount,
       SUM(ISNULL(c.total, 0)) AS TotalAmount,
       MAX(c.sdate) AS LastUpdated
FROM dbo.tblCash AS c
LEFT JOIN dbo.tblClient AS cl
  ON cl.out_ClientReportnumb = c.out_ClientReportnumb
WHERE c.C_Status = 'Pending'
GROUP BY c.transno, c.out_ClientReportnumb
ORDER BY LastUpdated DESC", cn))
                {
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
                                Convert.ToString(dr["out_ClientReportnumb"]),
                                Convert.ToString(dr["ClientName"]),
                                Convert.ToInt32(dr["ItemCount"]).ToString("#,##0"),
                                Convert.ToDecimal(dr["TotalAmount"]).ToString("#,##0.00"),
                                dr["LastUpdated"] == DBNull.Value ? "" : Convert.ToDateTime(dr["LastUpdated"]).ToString("dd/MM/yyyy HH:mm"));
                        }
                        lblCount.Text = i == 0 ? "لا توجد عمليات معلّقة" : "عدد العمليات: " + i;
                    }
                }
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, "تعذر تحميل العمليات المعلّقة:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryGetSelected(out string transNo, out string clientReport)
        {
            transNo = null;
            clientReport = null;
            DataGridViewRow row = null;
            if (dgv.CurrentRow != null && !dgv.CurrentRow.IsNewRow)
                row = dgv.CurrentRow;
            else if (dgv.SelectedRows.Count > 0)
                row = dgv.SelectedRows[0];

            if (row == null)
                return false;

            transNo = Convert.ToString(row.Cells[1].Value).Trim();
            clientReport = Convert.ToString(row.Cells[2].Value).Trim();
            return !string.IsNullOrWhiteSpace(transNo) && !string.IsNullOrWhiteSpace(clientReport);
        }

        private void ResumeSelected()
        {
            string transNo;
            string clientReport;
            if (!TryGetSelected(out transNo, out clientReport))
            {
                AppMsg.Show(this, "اختر عملية معلّقة من الجدول.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedTransNo = transNo;
            SelectedClientReport = clientReport;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnResume_Click(object sender, EventArgs e)
        {
            ResumeSelected();
        }

        private void btnDiscard_Click(object sender, EventArgs e)
        {
            string transNo;
            string clientReport;
            if (!TryGetSelected(out transNo, out clientReport))
            {
                AppMsg.Show(this, "اختر عملية معلّقة من الجدول.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AppMsg.Show(this, "إلغاء السلة المعلّقة نهائيًا وحذف أصنافها؟\nرقم العملية: " + transNo,
                    Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                BusinessSchema.Ensure();
                using (SqlConnection cn = new SqlConnection(Db.CS))
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM dbo.tblCash WHERE transno = @transno AND C_Status = 'Pending'", cn))
                {
                    cmd.Parameters.AddWithValue("@transno", transNo);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                AuditLog.Write("PendingSaleDiscard", "PendingSales", transNo,
                    "العميل: " + clientReport);
                LoadPendingSales();
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, "تعذر إلغاء العملية:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
