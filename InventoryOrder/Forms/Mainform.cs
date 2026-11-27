using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryOrder.Forms
{
    public partial class Mainform : Form
    {
        public Mainform()
        {
            InitializeComponent();
            lblName.Text = Login.empname;
            KeyPreview = true;
            KeyDown += Mainform_KeyDown;
        }

        private void Mainform_KeyDown(object sender, KeyEventArgs e)
        {
            // اختصارات رئيسية — تفتح الشاشات مباشرة
            if (e.KeyCode == Keys.F2)
            {
                e.Handled = true;
                صرفمنتجاتToolStripMenuItem1_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F3)
            {
                e.Handled = true;
                تقريرالأرباحToolStripMenuItem_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F4)
            {
                e.Handled = true;
                OpenExpenses(1);
            }
            else if (e.KeyCode == Keys.F5)
            {
                e.Handled = true;
                RestoreDashboard();
            }
            else if (e.KeyCode == Keys.F6)
            {
                e.Handled = true;
                اداToolStripMenuItem_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F7)
            {
                e.Handled = true;
                ادارةالمستخدمينToolStripMenuItem_Click(sender, e);
            }
        }
        private Form activeForm = null;
        private Dashboard dashboardForm = null;
        //public void openChildForm(Form childForm)
        //{
        //    if (activeForm != null)
        //        activeForm.Close();
        //    activeForm = childForm;
        //    childForm.TopLevel = false;
        //    childForm.FormBorderStyle = FormBorderStyle.None;
        //    childForm.Dock = DockStyle.Fill;
        //    childForm.BringToFront();
        //    childForm.Show();
        //    }

        public void openChildForm(Form child)
        {
            panelchildform.Visible = true;
            if (activeForm != null)
                activeForm.Close();
            activeForm = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            panelchildform.Controls.Add(child);
            panelchildform.Tag = child;
            child.BringToFront();
            child.Show();
            
            // حفظ مرجع Dashboard إذا كان هو النموذج المفتوح
            if (child is Dashboard)
            {
                dashboardForm = child as Dashboard;
            }
        }
        public void CloseChildForm()
        {
            panelchildform.Visible = false;
        }
        
        private void RestoreDashboard()
        {
            // إذا كان panelchildform غير مرئي أو لا يحتوي على Dashboard، نعيد فتحه
            if (!panelchildform.Visible || activeForm == null || !(activeForm is Dashboard))
            {
                if (dashboardForm != null && !dashboardForm.IsDisposed)
                {
                    dashboardForm.Close();
                }
                Forms.Dashboard f = new Forms.Dashboard();
                openChildForm(f);
            }
            else if (activeForm is Dashboard)
            {
                // إذا كان Dashboard موجود، نحدث البيانات
                Dashboard dash = activeForm as Dashboard;
                dash.RefreshAll();
            }
        }

        private void تقريرالأرباحToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseChildForm();
            ProfitReport f = new ProfitReport();
            f.ShowDialog();
        }
        private void اضافةفاتورةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseChildForm();
            Forms.FatoraModule f = new Forms.FatoraModule();
            f.ShowDialog();
        }

        private void ادارةالفواتيرToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseChildForm();
            Forms.Fatora f = new Forms.Fatora();
            f.ShowDialog();
        }

        private void اضافةمنتجToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void اداToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseChildForm();
            Forms.Product f = new Forms.Product();
            f.ShowDialog();
        }

        private void اضافةاصنافالفاتورةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseChildForm();
            Forms.ProductModules f = new Forms.ProductModules("mohsen");
            f.ShowDialog();
        }

        private void صرفمنتجاتToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CloseChildForm();
            Forms.Cash f = new Forms.Cash();
            f.ShowDialog();
        }

        private void منتجاتالفاتورةالأصليةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseChildForm();
            Forms.Product f = new Forms.Product();
            f.groupBox2.Enabled = false;
            f.btnRefresh.Enabled = false;
            f.ShowDialog();
        }

        private void عملBackUPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseChildForm();
            RestoreBackUP f = new RestoreBackUP();
            f.ShowDialog();
        }

        private void بياناتالشركةToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CloseChildForm();
            Store f = new Store();
            f.ShowDialog();
        }

        private void استرجاعبياناتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseChildForm();
            GenerateBackUP f = new GenerateBackUP();
            f.ShowDialog();
        }

        private void ادارةالمستخدمينToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseChildForm();
            Clients f =new Clients();
            f.ShowDialog();

        }

        private void المبيعاتاليوميةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseChildForm();
            Record f = new Record();
            f.ShowDialog();

        }

        private void OpenExpenses(int tabIndex)
        {
            CloseChildForm();
            Expenses f = new Expenses(tabIndex);
            f.ShowDialog();
        }

        private void اضافةمصروفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenExpenses(0);
        }

        private void بحثمصروفاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenExpenses(1);
        }

        private void مجموعحسبالمدةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenExpenses(2);
        }
        private void dashboardToolStripMenuItem_MouseEnter(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            CloseChildForm();
            About f = new About();
            f.ShowDialog();

        }

        private void تسجيلالخروجToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد تسجيل الخروج من البرنامج؟", "تسجيل الخروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Hide();
                Login f = new Login();
                f.ShowDialog();
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void إدارةالمستخدمينToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseChildForm();
            Users f = new Users();
            f.ShowDialog();

        }

        private void اضافةمستخدمجديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Forms.Dashboard f = new Forms.Dashboard();
            openChildForm(f);
            //f.Show();            
        }

        private void التقاريرToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void استرجاعمنتجاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseChildForm();
            Damaged f = new Damaged();
            f.ShowDialog();
        }

        private void إغلاقToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Mainform_Load(object sender, EventArgs e)
        {
            //dashboardToolStripMenuItem.PerformClick();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Mainform_Shown(object sender, EventArgs e)
        {
           dashboardToolStripMenuItem.PerformClick();
           CheckLowStockAlert();
        }

        private void CheckLowStockAlert()
        {
            try
            {
                int count = 0;
                if (activeForm is Dashboard)
                    count = ((Dashboard)activeForm).GetLowStockCount();
                else
                {
                    using (var tmp = new Dashboard())
                        count = tmp.GetLowStockCount();
                }

                if (count > 0)
                {
                    MessageBox.Show(
                        "تنبيه نقص مخزون:\nيوجد " + count + " صنف وصلت كميته للحد الأدنى أو أقل.\nراجع لوحة التنبيهات في الشاشة الرئيسية.",
                        "تنبيه المخزون",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch
            {
                // لا نمنع فتح البرنامج لو فشل التنبيه
            }
        }

        private void Mainform_EnabledChanged(object sender, EventArgs e)
        {
            //dashboardToolStripMenuItem.PerformClick();
        }

        private void Mainform_Activated(object sender, EventArgs e)
        {
            // عندما يعود Mainform للعمل بعد إغلاق أي نموذج، نعيد فتح Dashboard
            RestoreDashboard();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
