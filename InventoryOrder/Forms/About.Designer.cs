namespace InventoryOrder.Forms
{
    partial class About
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(About));
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.panelBody = new System.Windows.Forms.Panel();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblSupport = new System.Windows.Forms.Label();
            this.lblContactHint = new System.Windows.Forms.Label();
            this.linkDeveloper = new System.Windows.Forms.LinkLabel();
            this.linkWhatsApp = new System.Windows.Forms.LinkLabel();
            this.lblWhatsAppHint = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.panelHeader.Controls.Add(this.lblAppTitle);
            this.panelHeader.Controls.Add(this.lblBrand);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(620, 110);
            this.panelHeader.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(0, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(620, 64);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "المؤسسة المتحدة للتكيف";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblAppTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(210)))), ((int)(((byte)(230)))));
            this.lblAppTitle.Location = new System.Drawing.Point(0, 64);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblAppTitle.Size = new System.Drawing.Size(620, 46);
            this.lblAppTitle.TabIndex = 1;
            this.lblAppTitle.Text = "نظام إدارة المخزون • المبيعات • المصروفات";
            this.lblAppTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.linkWhatsApp);
            this.panelBody.Controls.Add(this.lblWhatsAppHint);
            this.panelBody.Controls.Add(this.linkDeveloper);
            this.panelBody.Controls.Add(this.lblContactHint);
            this.panelBody.Controls.Add(this.lblSupport);
            this.panelBody.Controls.Add(this.lblVersion);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 110);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(28, 20, 28, 10);
            this.panelBody.Size = new System.Drawing.Size(620, 250);
            this.panelBody.TabIndex = 1;
            // 
            // lblVersion
            // 
            this.lblVersion.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblVersion.Location = new System.Drawing.Point(28, 20);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(564, 32);
            this.lblVersion.TabIndex = 0;
            this.lblVersion.Text = "إصدار البرنامج: ";
            this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSupport
            // 
            this.lblSupport.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSupport.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSupport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(75)))));
            this.lblSupport.Location = new System.Drawing.Point(28, 52);
            this.lblSupport.Name = "lblSupport";
            this.lblSupport.Size = new System.Drawing.Size(564, 56);
            this.lblSupport.TabIndex = 1;
            this.lblSupport.Text = "في حال واجهت أي مشكلة أثناء استخدام البرنامج، أو احتجت دعمًا أو استفسارًا، تواصل مع المطوّر:";
            this.lblSupport.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblContactHint
            // 
            this.lblContactHint.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblContactHint.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblContactHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(120)))));
            this.lblContactHint.Location = new System.Drawing.Point(28, 108);
            this.lblContactHint.Name = "lblContactHint";
            this.lblContactHint.Size = new System.Drawing.Size(564, 28);
            this.lblContactHint.TabIndex = 2;
            this.lblContactHint.Text = "صفحة فيسبوك";
            this.lblContactHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // linkDeveloper
            // 
            this.linkDeveloper.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(110)))), ((int)(((byte)(160)))));
            this.linkDeveloper.Dock = System.Windows.Forms.DockStyle.Top;
            this.linkDeveloper.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.linkDeveloper.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(140)))));
            this.linkDeveloper.Location = new System.Drawing.Point(28, 136);
            this.linkDeveloper.Name = "linkDeveloper";
            this.linkDeveloper.Size = new System.Drawing.Size(564, 36);
            this.linkDeveloper.TabIndex = 3;
            this.linkDeveloper.TabStop = true;
            this.linkDeveloper.Text = "م/ أحمد محسن محمد";
            this.linkDeveloper.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.linkDeveloper.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(140)))));
            this.linkDeveloper.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkDeveloper_LinkClicked);
            // 
            // lblWhatsAppHint
            // 
            this.lblWhatsAppHint.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWhatsAppHint.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblWhatsAppHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(120)))));
            this.lblWhatsAppHint.Location = new System.Drawing.Point(28, 172);
            this.lblWhatsAppHint.Name = "lblWhatsAppHint";
            this.lblWhatsAppHint.Size = new System.Drawing.Size(564, 28);
            this.lblWhatsAppHint.TabIndex = 4;
            this.lblWhatsAppHint.Text = "أو تواصل عبر واتساب";
            this.lblWhatsAppHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // linkWhatsApp
            // 
            this.linkWhatsApp.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(140)))), ((int)(((byte)(70)))));
            this.linkWhatsApp.Dock = System.Windows.Forms.DockStyle.Top;
            this.linkWhatsApp.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.linkWhatsApp.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(51)))));
            this.linkWhatsApp.Location = new System.Drawing.Point(28, 200);
            this.linkWhatsApp.Name = "linkWhatsApp";
            this.linkWhatsApp.Size = new System.Drawing.Size(564, 34);
            this.linkWhatsApp.TabIndex = 5;
            this.linkWhatsApp.TabStop = true;
            this.linkWhatsApp.Text = "01123723324";
            this.linkWhatsApp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.linkWhatsApp.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(51)))));
            this.linkWhatsApp.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkWhatsApp_LinkClicked);
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.panelFooter.Controls.Add(this.btnClose);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 360);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(620, 64);
            this.panelFooter.TabIndex = 2;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(210, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(200, 40);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "إغلاق (Esc)";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // About
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(620, 424);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "About";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "حول البرنامج";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.About_KeyDown);
            this.panelHeader.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblSupport;
        private System.Windows.Forms.Label lblContactHint;
        private System.Windows.Forms.LinkLabel linkDeveloper;
        private System.Windows.Forms.Label lblWhatsAppHint;
        private System.Windows.Forms.LinkLabel linkWhatsApp;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Button btnClose;
    }
}
