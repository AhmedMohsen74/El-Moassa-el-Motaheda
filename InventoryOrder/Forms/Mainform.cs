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
    public partial class Mainform : Form
    {
        public Mainform()
        {
            InitializeComponent();
            FormUi.PreferCaptionButtonsOnRight(this);
            menuStrip1.Renderer = new MenuStripRenderer();
            lblName.Text = Login.empname;
            ApplyRoleVisibility();
            KeyPreview = true;
            KeyDown += Mainform_KeyDown;
        }

        private void Mainform_KeyDown(object sender, KeyEventArgs e)
        {
            // شاشة البيع لها اختصاراتها (F2/F5/F6/F9/Esc) — متتداخلش معاها
            if (activeForm is Cash)
            {
                if (e.KeyCode == Keys.F2 || e.KeyCode == Keys.F5 ||
                    e.KeyCode == Keys.F6 || e.KeyCode == Keys.F9 ||
                    e.KeyCode == Keys.Escape)
                    return;
            }

            // اختصارات رئيسية — تفتح الشاشات مباشرة
            if (e.KeyCode == Keys.F1)
            {
                e.Handled = true;
                OpenExpenses(1);
            }
            else if (e.KeyCode == Keys.F2)
            {
                e.Handled = true;
                صرفمنتجاتToolStripMenuItem1_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F3)
            {
                e.Handled = true;
                استرجاعمنتجاتToolStripMenuItem_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F4)
            {
                e.Handled = true;
                مرتجعاتToolStripMenuItem_Click(sender, e);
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
            else if (e.KeyCode == Keys.F8)
            {
                e.Handled = true;
                المبيعاتاليوميةToolStripMenuItem_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F9)
            {
                e.Handled = true;
                OpenPendingSales();
            }
        }

        private void miPendingSales_Click(object sender, EventArgs e)
        {
            OpenPendingSales();
        }

        private void miPurchaseReorder_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new PurchaseReorderForm());
        }

        private void miDailyClose_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new DailyCloseForm());
        }

        private void miBusinessReports_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new BusinessReportsForm());
        }

        private void ApplyRoleVisibility()
        {
            bool admin = Login.IsAdmin;
            إدارةالمستخدمينToolStripMenuItem.Enabled = admin;
            سجلToolStripMenuItem.Enabled = admin;
            ريسايكلToolStripMenuItem.Enabled = admin;
            قاعدةالبياناتToolStripMenuItem.Enabled = admin;
            الإعداداتالعامةToolStripMenuItem.Enabled = admin;
            toolStripMenuItem1.Enabled = admin;
        }

        private void OpenPendingSales()
        {
            using (PendingSalesForm pending = new PendingSalesForm())
            {
                if (pending.ShowDialog(this) != DialogResult.OK)
                    return;

                Cash cash = new Cash();
                cash.ResumePendingSale(pending.SelectedTransNo, pending.SelectedClientReport);
                ShowAppDialog(cash);
            }
        }
        private Form activeForm = null;
        private Dashboard dashboardForm = null;
        private bool isShowingAppDialog = false;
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
            // متخفيش البانل عشان متظهرش الخلفية الغامقة ورا الديالوجات
            // سيّب آخر شاشة (عادة Dashboard) ظاهرة في الخلفية
            EnsureBackgroundForm();
        }

        private void EnsureBackgroundForm()
        {
            panelchildform.Visible = true;

            if (activeForm != null && !activeForm.IsDisposed)
            {
                activeForm.BringToFront();
                return;
            }

            Forms.Dashboard f = new Forms.Dashboard();
            openChildForm(f);
        }

        /// <summary>
        /// يفتح صفحة فوق الداشبورد مع تعتيم شفاف (الداشبورد يبان وراه).
        /// </summary>
        private void ShowAppDialog(Form dialog)
        {
            EnsureBackgroundForm();
            isShowingAppDialog = true;
            Form dimmer = null;
            try
            {
                dimmer = CreateDimmer();
                // Owner = this عشان الطبقة تبقى فوق الرئيسية وتحت الديالوج
                dimmer.Show(this);
                Application.DoEvents();
                FormUi.PreferCaptionButtonsOnRight(dialog);
                FormUi.DisableResize(dialog);
                dialog.ShowDialog(this);
            }
            finally
            {
                if (dimmer != null && !dimmer.IsDisposed)
                {
                    dimmer.Close();
                    dimmer.Dispose();
                }
                isShowingAppDialog = false;
                // بعد ما تتقفل أي صفحة: حدّث الداشبورد تلقائيًا (من غير F5)
                RefreshDashboardAfterClose();
            }
        }

        private void RefreshDashboardAfterClose()
        {
            try
            {
                Dashboard dash = null;
                if (activeForm is Dashboard)
                    dash = activeForm as Dashboard;
                else if (dashboardForm != null && !dashboardForm.IsDisposed)
                    dash = dashboardForm;

                if (dash != null && !dash.IsDisposed)
                    dash.RefreshAll();
                LoadCompanyMenuTitle();
            }
            catch
            {
                // تجاهل أخطاء التحديث — متمنعش الرجوع للشاشة
            }
        }

        private Form CreateDimmer()
        {
            Form dimmer = new Form();
            dimmer.FormBorderStyle = FormBorderStyle.None;
            dimmer.ShowInTaskbar = false;
            dimmer.StartPosition = FormStartPosition.Manual;
            dimmer.ControlBox = false;
            dimmer.MaximizeBox = false;
            dimmer.MinimizeBox = false;
            dimmer.BackColor = Color.Black;
            dimmer.Opacity = 0.45; // تعتيم خفيف — الداشبورد يفضل باين
            dimmer.Bounds = GetDimmerBounds();
            return dimmer;
        }

        private Rectangle GetDimmerBounds()
        {
            Rectangle area = panelchildform.RectangleToScreen(panelchildform.ClientRectangle);
            if (panel1 != null && panel1.Visible)
                area = Rectangle.Union(area, panel1.RectangleToScreen(panel1.ClientRectangle));
            return area;
        }
        
        private void RestoreDashboard()
        {
            // إذا كان panelchildform غير مرئي أو لا يحتوي على Dashboard، نعيد فتحه
            if (!panelchildform.Visible || activeForm == null || activeForm.IsDisposed || !(activeForm is Dashboard))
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
            ShowAppDialog(new ProfitReport());
        }
        private void اضافةفاتورةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new Forms.FatoraModule());
        }

        private void ادارةالفواتيرToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new Forms.Fatora());
        }

        private void اداToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new Forms.Product());
        }

        private void صرفمنتجاتToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new Forms.Cash());
        }

        private void منتجاتالفاتورةالأصليةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Forms.Product f = new Forms.Product();
            f.Text = "عرض المنتجات المتبقية (بدون تعديل)";
            f.groupBox2.Enabled = false; // إخفاء حذف/تعديل — عرض فقط
            f.btnRefresh.Enabled = true;  // التحديث مسموح في وضع العرض
            ShowAppDialog(f);
        }

        private void عملBackUPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new RestoreBackUP());
        }

        private void بياناتالشركةToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new Store());
        }

        private void استرجاعبياناتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new GenerateBackUP());
        }

        private void ادارةالمستخدمينToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new Clients());
        }

        private void المبيعاتاليوميةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new Record());
        }

        private void تقريرالمخازنToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new StockReport());
        }

        private void الإعداداتالعامةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new GeneralSettings());
        }

        private void LoadCompanyMenuTitle()
        {
            try
            {
                string name = AppSettings.GetCompanyName("المؤسسة المتحدة");
                ملفToolStripMenuItem.Text = name;
            }
            catch
            {
                ملفToolStripMenuItem.Text = "المؤسسة المتحدة";
            }
        }

        private void OpenExpenses(int tabIndex)
        {
            ShowAppDialog(new Expenses(tabIndex));
        }

        public void OpenCashDialog()
        {
            ShowAppDialog(new Forms.Cash());
        }

        public void OpenFatoraDialog()
        {
            ShowAppDialog(new Forms.Fatora());
        }

        public void OpenProductsDialog()
        {
            ShowAppDialog(new Forms.Product());
        }

        public void OpenClientsDialog()
        {
            ShowAppDialog(new Clients());
        }

        public void OpenExpensesDialog(int tabIndex)
        {
            OpenExpenses(tabIndex);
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
            ShowAppDialog(new About());
        }

        private void تسجيلالخروجToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (AppMsg.Show("هل تريد تسجيل الخروج من البرنامج؟", "تسجيل الخروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close(); // يرجع لشاشة Login تلقائيًا
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void إدارةالمستخدمينToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new Users());
        }

        private void سجلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new AuditLogForm());
        }

        private void ريسايكلمنتجاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new RecycleProductsForm());
        }

        private void ريسايكلفواتيرToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new RecycleFatoraForm());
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
            ShowAppDialog(new Damaged());
        }

        private void مرتجعاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAppDialog(new Returns());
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
           try
           {
               BusinessSchema.Ensure();
           }
           catch
           {
           }
           LoadCompanyMenuTitle();
           dashboardToolStripMenuItem.PerformClick();
           CheckLowStockAlert();
           StartAutoBackup();
        }

        private void StartAutoBackup()
        {
            Task.Run(() =>
            {
                try
                {
                    BackupService.EnsureDailyBackup();
                }
                catch
                {
                    // لا نمنع فتح البرنامج لو فشل النسخ التلقائي
                }
            });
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
                    AppMsg.Show(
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
            // متلمسش الداشبورد وإحنا فاتحين ديالوج (F2 وغيره)
            if (isShowingAppDialog) return;
            RestoreDashboard();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
