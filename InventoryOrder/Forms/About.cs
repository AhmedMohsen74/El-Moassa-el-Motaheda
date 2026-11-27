using System;
using System.Drawing;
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

            var lblVersion = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Location = new Point(28, 20),
                Text = "إصدار البرنامج: " + ver
            };
            Controls.Add(lblVersion);
            lblVersion.BringToFront();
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
