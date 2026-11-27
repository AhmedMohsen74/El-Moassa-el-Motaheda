using System;
using System.Reflection;
using System.Windows.Forms;

namespace InventoryOrder.Forms
{
    public partial class About : Form
    {
        public About()
        {
            InitializeComponent();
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

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://api.whatsapp.com/send/?phone=%2B201123723324&text&type=phone_number&app_absent=0");
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.facebook.com/A.Mohsen74/");
        }
    }
}
