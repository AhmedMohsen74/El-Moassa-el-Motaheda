using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class FatoraModule : Form
    {
        string CS = Db.CS;
        public static string Fatid;
        private bool _idTaken;

        public FatoraModule()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            btnCan.CausesValidation = false;
            CancelButton = btnCan;
            AcceptButton = btnAdd;
            Shown += (s, e) =>
            {
                txtfatoraid.Focus();
                txtfatoraid.SelectAll();
            };
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private bool IsFatoraIdTaken(string id)
        {
            id = (id ?? "").Trim();
            if (string.IsNullOrEmpty(id))
                return false;

            Classes.CLS_Fatora bs = new Classes.CLS_Fatora();
            DataTable dt = bs.veirfyFatoraID(id);
            return dt != null && dt.Rows.Count > 0;
        }

        private void SetIdHint(bool taken)
        {
            _idTaken = taken;
            if (taken)
            {
                txtfatoraid.BackColor = Color.MistyRose;
                // منغير MessageBox وممسح الرقم — العميل يعدّل براحته
            }
            else
            {
                txtfatoraid.BackColor = SystemColors.Window;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string newFatId = (txtfatoraid.Text ?? "").Trim();
            if (string.IsNullOrEmpty(newFatId))
            {
                AppMsg.Show(this, "قم باضافة رقم الفاتورة", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfatoraid.Focus();
                return;
            }

            if (IsFatoraIdTaken(newFatId))
            {
                SetIdHint(true);
                AppMsg.Show(this, "رقم الفاتورة مستخدم من قبل — اختر رقمًا آخر", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfatoraid.SelectAll();
                txtfatoraid.Focus();
                return;
            }

            using (SqlConnection cn = new SqlConnection(CS))
            {
                string query = "InsertFatora";
                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter[] param = new SqlParameter[3];

                param[0] = new SqlParameter("@Fatora_ID", SqlDbType.VarChar, 50);
                param[0].Value = newFatId;

                param[1] = new SqlParameter("@Fatora_Date", SqlDbType.DateTime);
                param[1].Value = datefatoradate.Value;

                param[2] = new SqlParameter("@message", SqlDbType.VarChar, 50);
                param[2].Direction = ParameterDirection.Output;

                cmd.Parameters.AddRange(param);
                cn.Open();
                cmd.ExecuteNonQuery();
                cn.Close();

                Fatid = newFatId;

                string msg = Convert.ToString(param[2].Value);
                if (msg == "Done!")
                {
                    AppMsg.Show(this, "تمت الاضافة بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    using (ProductModules pm = new ProductModules(newFatId))
                        pm.ShowDialog(this);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    AppMsg.Show(this, "خطأ في الادخال", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCan_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtfatoraid_Validated(object sender, EventArgs e)
        {
            string id = (txtfatoraid.Text ?? "").Trim();
            if (string.IsNullOrEmpty(id))
            {
                SetIdHint(false);
                return;
            }

            // تلميح بصري فقط — متسمسحش الرقم
            SetIdHint(IsFatoraIdTaken(id));
        }

        private void txtfatoraid_TextChanged(object sender, EventArgs e)
        {
            if (_idTaken)
                SetIdHint(false);
        }

        private void txtfatoraid_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
