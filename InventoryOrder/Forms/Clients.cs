using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            //this.dgvClients.DataSource = clients.loadClients();
            LoadClient();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            //DataTable dataTable = new DataTable();
            //dataTable = clients.SearchClient(txtSearch.Text);
            //this.dgvClients.DataSource = dataTable;
            LoadClient();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            //this.dgvClients.DataSource = clients.loadClients();
            LoadClient();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedClient(out string reportId, out _))
            {
                AppMsg.Show("من فضلك اختر عميلًا من الجدول أولًا", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AppMsg.Show("هل تريد حذف العميل؟", title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(CS))
                {
                    try
                    {
                        SqlCommand cmd = new SqlCommand("Sp_DeleteClient", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int) { Value = reportId });
                        con.Open();
                        cmd.ExecuteNonQuery();
                        AppMsg.Show("تم الحذف بنجاح", title, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        LoadClient();                
                    }
                    catch (Exception ex)
                    {
                        AppMsg.Show(ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedClient(out string reportId, out string clientName))
            {
                AppMsg.Show("من فضلك اختر عميلًا من الجدول أولًا", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Forms.UpdateClients c = new Forms.UpdateClients(this);
            c.txtCname.Text = clientName;
            c.txtCReportNumb.Text = reportId;
            c.Text = "تحديث بيانات العميل : " + clientName;
            c.txtCReportNumb.ReadOnly = true;
            c.txtCname.Focus();
            c.ShowDialog();
        }

        private bool TryGetSelectedClient(out string reportId, out string clientName)
        {
            reportId = null;
            clientName = null;

            DataGridViewRow row = dgvClients.CurrentRow;
            if (row == null || row.IsNewRow)
            {
                if (dgvClients.SelectedRows.Count > 0)
                    row = dgvClients.SelectedRows[0];
                else if (dgvClients.Rows.Count > 0)
                    row = dgvClients.Rows[0];
            }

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
                string query = @"SELECT c.out_ClientReportnumb, c.out_ClientName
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
                    dgvClients.Rows.Add(i, dr[0].ToString(), dr[1].ToString());
                }
                dr.Close();
                cn.Close();
            }
        }
        #endregion

        private void dgvClients_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvClients.SelectedRows.Count != 0)
                {
                    Report_ID = dgvClients.SelectedRows[0].Cells[1].Value.ToString();
                    lblreport.Text = Report_ID;
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void dgvClients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dgvClients.Columns[e.ColumnIndex].Name;
            if (colName == "View")
            {
                Forms.ReturnCash real = new Forms.ReturnCash(Report_ID);
                real.ShowDialog();
            }
        }
    }
}
