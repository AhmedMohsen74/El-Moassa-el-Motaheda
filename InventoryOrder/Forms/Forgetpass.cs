using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class Forgetpass : Form
    {
        Login l;
        String title = "المؤسسة المتحدة للتكيف";
        public Forgetpass(Login log)
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            l = log;
            AcceptButton = btnSave;
            CancelButton = button1;
            Shown += (s, e) =>
            {
                Security.Focus();
                Security.SelectAll();
            };
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Security.Text == "21222425")
            {
                AppMsg.Show("اهلا بك", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Mainform s = new Mainform();
                s.FormClosed += (snd, args) =>
                {
                    if (l != null && !l.IsDisposed)
                        l.Show();
                };
                s.Show();
                if (l != null && !l.IsDisposed)
                    l.Hide();
                Close();
            }
            else
            {
                AppMsg.Show("ليست لديك احقية الدخول", title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Security.SelectAll();
                Security.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Security_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }
    }
}
