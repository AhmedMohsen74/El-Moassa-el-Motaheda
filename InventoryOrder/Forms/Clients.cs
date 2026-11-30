using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class Clients : Form
    {
        Classes.CLS_Clients clients = new Classes.CLS_Clients();
        string CS = Db.CS;
        string title = "المؤسسة المتحدة للتكيف";
        SqlDataReader dr;
        public static string Report_ID;

        public Clients()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            KeyPreview = true;
            KeyDown += Clients_KeyDown;
            LoadClient();
            Shown += (s, e) =>
            {
                txtSearch.Focus();
                txtSearch.SelectAll();
            };
        }

        private void Clients_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Escape)
                return;

            e.Handled = true;
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Clear();
                txtSearch.Focus();
            }
            else
            {
                Close();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadClient();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadClient();
            txtSearch.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedClient(out string reportId, out string clientName))
            {
                AppMsg.Show(this, "من فضلك اختر عميلًا من الجدول أولًا", title,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AppMsg.Show(this,
                    "هل تريد حذف العميل؟\n" + clientName + "\nرقم البلاغ: " + reportId,
                    title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (SqlConnection con = new SqlConnection(CS))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Sp_DeleteClient", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int) { Value = reportId });
                    con.Open();
                    cmd.ExecuteNonQuery();
                    AppMsg.Show(this, "تم الحذف بنجاح", title,
                        MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    LoadClient();
                }
                catch (Exception ex)
                {
                    AppMsg.Show(this, ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenEditSelected();
        }

        private void OpenEditSelected()
        {
            if (!TryGetSelectedClient(out string reportId, out string clientName))
            {
                AppMsg.Show(this, "من فضلك اختر عميلًا من الجدول أولًا", title,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (Forms.UpdateClients c = new Forms.UpdateClients(this))
            {
                c.txtCname.Text = clientName;
                c.txtCReportNumb.Text = reportId;
                c.Text = "تحديث بيانات العميل : " + clientName;
                c.txtCReportNumb.ReadOnly = true;
                c.txtCname.Focus();
                c.ShowDialog(this);
            }
            LoadClient();
        }

        private bool TryGetSelectedClient(out string reportId, out string clientName)
        {
            reportId = null;
            clientName = null;

            DataGridViewRow row = null;
            if (dgvClients.CurrentRow != null && !dgvClients.CurrentRow.IsNewRow)
                row = dgvClients.CurrentRow;
            else if (dgvClients.SelectedRows.Count > 0)
                row = dgvClients.SelectedRows[0];

            if (row == null || row.Cells.Count < 3)
                return false;

            object idVal = row.Cells[1].Value;
            object nameVal = row.Cells[2].Value;
            if (idVal == null || nameVal == null)
                return false;

            reportId = idVal.ToString();
            clientName = nameVal.ToString();
            return !string.IsNullOrWhiteSpace(reportId);
        }

        #region method
        public void LoadClient()
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                int i = 0;
                dgvClients.Rows.Clear();
                string query = @"SELECT c.out_ClientReportnumb, c.out_ClientName,
                                        ISNULL((
                                            SELECT COUNT(*)
                                            FROM tblCash AS x
                                            WHERE x.out_ClientReportnumb = c.out_ClientReportnumb
                                              AND x.C_Status = 'Sold'
                                        ), 0) AS OpsCount
                                 FROM tblClient AS c
                                 WHERE c.out_ClientName + c.out_ClientReportnumb LIKE @search
                                 ORDER BY c.out_ClientReportnumb DESC";
                SqlCommand cm = new SqlCommand(query, cn);
                cm.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
                cn.Open();
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    dgvClients.Rows.Add(
                        i,
                        dr["out_ClientReportnumb"].ToString(),
                        dr["out_ClientName"].ToString(),
                        Convert.ToInt32(dr["OpsCount"]).ToString("#,##0"));
                }
                dr.Close();
                cn.Close();

                lblClientCount.Text = i == 0 ? "لا يوجد عملاء" : ("عدد: " + i);
                groupBox1.Text = i == 0
                    ? "لائحة العملاء — لا توجد نتائج"
                    : ("لائحة العملاء (" + i + ")");
            }
        }
        #endregion

        private void dgvClients_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvClients.CurrentRow != null && !dgvClients.CurrentRow.IsNewRow)
                {
                    Report_ID = Convert.ToString(dgvClients.CurrentRow.Cells[1].Value);
                    lblreport.Text = string.IsNullOrWhiteSpace(Report_ID) ? "-" : Report_ID;
                }
            }
            catch
            {
            }
        }

        private void dgvClients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            if (dgvClients.Columns[e.ColumnIndex].Name == "View")
                return;
            OpenEditSelected();
        }

        private void dgvClients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string colName = dgvClients.Columns[e.ColumnIndex].Name;
            if (colName != "View")
                return;

            string reportId = Convert.ToString(dgvClients.Rows[e.RowIndex].Cells[1].Value);
            if (string.IsNullOrWhiteSpace(reportId))
            {
                AppMsg.Show(this, "تعذر تحديد رقم البلاغ", title,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Report_ID = reportId;
            using (Forms.ReturnCash real = new Forms.ReturnCash(reportId))
            {
                real.ShowDialog(this);
            }
        }
    }
}
