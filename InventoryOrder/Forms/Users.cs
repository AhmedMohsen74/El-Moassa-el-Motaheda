using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class Users : Form
    {
        Classes.CLS_Users users = new Classes.CLS_Users();
        string CS = Db.CS;
        string title = "المؤسسة المتحدة للتكيف";

        public Users()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) { e.Handled = true; Close(); }
            };
            this.dgvUsers.DataSource = users.LoadUsers();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            this.dgvUsers.DataSource = users.SearchUser(txtSearch.Text);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            this.dgvUsers.DataSource = users.LoadUsers();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                AppMsg.Show(this, "من فضلك اختر مستخدمًا أولًا", title,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AppMsg.Show(this, "هل تريد حذف المستخدم؟", title,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (SqlConnection con = new SqlConnection(CS))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Sp_DeleteUser", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter param = new SqlParameter("@ID", SqlDbType.Int);
                    param.Value = dgvUsers.CurrentRow.Cells[0].Value.ToString();
                    cmd.Parameters.Add(param);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    AppMsg.Show(this, "تم الحذف بنجاح", title,
                        MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    this.dgvUsers.DataSource = users.LoadUsers();
                }
                catch (Exception ex)
                {
                    AppMsg.Show(this, ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                AppMsg.Show(this, "من فضلك اختر مستخدمًا أولًا", title,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Forms.UpdateUsers c = new Forms.UpdateUsers(this);
            c.lblId.Text = this.dgvUsers.CurrentRow.Cells[0].Value.ToString();
            c.txtusername.Text = this.dgvUsers.CurrentRow.Cells[1].Value.ToString();
            c.txtpass.Text = this.dgvUsers.CurrentRow.Cells[2].Value.ToString();
            c.txtname.Text = this.dgvUsers.CurrentRow.Cells[3].Value.ToString();
            if (this.dgvUsers.CurrentRow.Cells.Count > 4)
                c.SetRole(Convert.ToString(this.dgvUsers.CurrentRow.Cells[4].Value));
            c.Text = "تحديث بيانات المستخدم : " + this.dgvUsers.CurrentRow.Cells[3].Value.ToString();
            c.txtusername.Focus();
            c.btnAdd.Enabled = false;
            c.btnUpdate.Enabled = true;
            c.ShowDialog(this);
            this.dgvUsers.DataSource = users.LoadUsers();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Forms.UpdateUsers u = new Forms.UpdateUsers(this);
            u.btnAdd.Enabled = true;
            u.btnUpdate.Enabled = false;
            u.ShowDialog(this);
            this.dgvUsers.DataSource = users.LoadUsers();
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بحروف وأرقام ومسافة للبحث
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }
    }
}
