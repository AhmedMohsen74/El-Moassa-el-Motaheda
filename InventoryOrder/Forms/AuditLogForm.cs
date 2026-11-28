using System;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class AuditLogForm : Form
    {
        public AuditLogForm()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
        }

        private void AuditLogForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void AuditLogForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        private void txtUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                LoadData();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            chkDay.Checked = false;
            txtUser.Clear();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                DateTime? day = chkDay.Checked ? (DateTime?)dtDay.Value.Date : null;
                dgv.DataSource = AuditLog.Search(day, txtUser.Text);
            }
            catch (Exception ex)
            {
                AppMsg.Show("تعذر تحميل السجل:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
