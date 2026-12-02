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
    public partial class UpdateUsers : Form
    {
        Classes.CLS_Users bs = new Classes.CLS_Users();

        string CS = Db.CS;
        bool check = false;
        Users user;
        string title = "المؤسسة المتحدة للتكيف";
        private ComboBox cmbRole;
        private string _initialRole = "موظف";
    public UpdateUsers(Users u)
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            user = u;
            CancelButton = btnCancel;
            KeyPreview = true;
            SetupRoleCombo();
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) { e.Handled = true; Close(); }
            };
            Shown += (s, e) =>
            {
                AcceptButton = btnAdd.Enabled ? btnAdd : btnUpdate;
                txtusername.Focus();
                txtusername.SelectAll();
            };
        }

        private void SetupRoleCombo()
        {
            Label lblRole = new Label();
            lblRole.AutoSize = true;
            lblRole.Location = new Point(365, 350);
            lblRole.Font = new Font("Arial Narrow", 12F);
            lblRole.Text = "الصلاحية:";
            groupBox1.Controls.Add(lblRole);

            cmbRole = new ComboBox();
            cmbRole.Location = new Point(33, 347);
            cmbRole.Size = new Size(305, 33);
            cmbRole.Font = new Font("Century Gothic", 12F);
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.Add("مدير");
            cmbRole.Items.Add("موظف");
            cmbRole.Items.Add("كاشير");
            cmbRole.Text = string.IsNullOrWhiteSpace(_initialRole) ? "موظف" : _initialRole;
            groupBox1.Controls.Add(cmbRole);
        }

        public void SetRole(string role)
        {
            _initialRole = string.IsNullOrWhiteSpace(role) ? "موظف" : role.Trim();
            if (cmbRole != null)
                cmbRole.Text = _initialRole;
        }

        private string GetRole()
        {
            if (cmbRole != null && !string.IsNullOrWhiteSpace(cmbRole.Text))
                return cmbRole.Text.Trim();
            return string.IsNullOrWhiteSpace(_initialRole) ? "موظف" : _initialRole;
        }

        #region methods
        public void checkField()
        {
            if (txtusername.Text == "" || txtpass.Text == "" || txtpass.Text == "") 
            {
                AppMsg.Show("قم بادخال البيانات", "خطأ");
                return; // return to the data field and form
            }

            check = true;
        }
        #endregion
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    checkField();
                    if (check)
                    {
                        string query = "Sp_UpdateUser";
                        SqlCommand cmd = new SqlCommand(query, cn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlParameter[] param = new SqlParameter[5];

                        param[0] = new SqlParameter("@ID", SqlDbType.Int);
                        param[0].Value =lblId.Text ;

                        param[1] = new SqlParameter("@username", SqlDbType.VarChar, 50);
                        param[1].Value = txtusername.Text;

                        param[2] = new SqlParameter("@userpass", SqlDbType.VarChar, 100);
                        param[2].Value = txtpass.Text;

                        param[3] = new SqlParameter("@name", SqlDbType.VarChar, 100);
                        param[3].Value = txtname.Text;

                        param[4] = new SqlParameter("@UserRole", SqlDbType.NVarChar, 30);
                        param[4].Value = GetRole();

                        cmd.Parameters.AddRange(param);
                        cn.Open();
                        cmd.ExecuteNonQuery();
                        cn.Close();
                        AuditLog.Write("UserRoleUpdate", "User", lblId.Text,
                            "اسم المستخدم: " + txtusername.Text + " | الصلاحية: " + GetRole());
                        AppMsg.Show("تم تعديل المستخدم بنجاح", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                        this.user.dgvUsers.DataSource = bs.LoadUsers();
                    }
                }
                catch (Exception ex)
                {
                    AppMsg.Show(ex.Message);
                }
                finally
                {
                    cn.Close();
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    checkField();
                    if (check)
                    {
                        string query = "Sp_InsertUser";
                        SqlCommand cmd = new SqlCommand(query, cn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlParameter[] param = new SqlParameter[4];

                        param[0] = new SqlParameter("@username", SqlDbType.VarChar, 50);
                        param[0].Value = txtusername.Text;

                        param[1] = new SqlParameter("@user_password", SqlDbType.NVarChar, 100);
                        param[1].Value = txtpass.Text;

                        param[2] = new SqlParameter("@name", SqlDbType.NVarChar, 100);
                        param[2].Value = txtname.Text;

                        param[3] = new SqlParameter("@UserRole", SqlDbType.NVarChar, 30);
                        param[3].Value = GetRole();

                        cmd.Parameters.AddRange(param);
                        cn.Open();
                        cmd.ExecuteNonQuery();
                        cn.Close();
                        AuditLog.Write("UserRoleUpdate", "User", "new",
                            "اسم المستخدم: " + txtusername.Text + " | الصلاحية: " + GetRole());
                        AppMsg.Show("تمت إضافة المستخدم بنجاح", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.user.dgvUsers.DataSource = bs.LoadUsers();

                    }
                }
                catch (Exception ex)
                {
                    AppMsg.Show(ex.Message);
                }
                finally
                {
                    cn.Close();
                }
            }
        }
    }
}
