using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;

using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class About : Form
    {
        public About()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            CancelButton = btnClose;
            KeyPreview = true;
            lblBrand.Text = AppSettings.GetCompanyName("المؤسسة المتحدة للتكيف");
            ShowVersion();
        }

        private void ShowVersion()
        {
            string ver = Application.ProductVersion;
            try
            {
                var asm = Assembly.GetExecutingAssembly().GetName().Version;
                if (asm != null) ver = asm.ToString();
            }
            catch { }

            lblVersion.Text = "إصدار البرنامج: " + ver;
        }

        private void linkDeveloper_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenUrl("https://www.facebook.com/A.Mohsen74/");
        }

        private void linkWhatsApp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenUrl("https://api.whatsapp.com/send/?phone=%2B201123723324&text&type=phone_number&app_absent=0");
        }

        private static void OpenUrl(string url)
        {
            try
            {
                Process.Start(url);
            }
            catch (Exception ex)
            {
                AppMsg.Show("تعذر فتح الرابط:\n" + ex.Message, "حول البرنامج",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void About_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                Close();
            }
        }
    }
}
