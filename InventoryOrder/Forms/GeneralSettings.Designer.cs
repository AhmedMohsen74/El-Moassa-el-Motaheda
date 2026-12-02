namespace InventoryOrder.Forms
{
    partial class GeneralSettings
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMinQty = new System.Windows.Forms.Label();
            this.numMinQty = new System.Windows.Forms.NumericUpDown();
            this.lblSellMarkup = new System.Windows.Forms.Label();
            this.numSellMarkup = new System.Windows.Forms.NumericUpDown();
            this.lblSellMarkupUnit = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblBackupFolder = new System.Windows.Forms.Label();
            this.txtBackupFolder = new System.Windows.Forms.TextBox();
            this.btnBrowseBackup = new System.Windows.Forms.Button();
            this.chkAutoBackup = new System.Windows.Forms.CheckBox();
            this.lblLastBackup = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numMinQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSellMarkup)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(398, 13);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(438, 44);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "الإعدادات العامة";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMinQty
            // 
            this.lblMinQty.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblMinQty.Location = new System.Drawing.Point(550, 88);
            this.lblMinQty.Name = "lblMinQty";
            this.lblMinQty.Size = new System.Drawing.Size(258, 38);
            this.lblMinQty.TabIndex = 1;
            this.lblMinQty.Text = "الحد الأدنى للمنتجات:";
            this.lblMinQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numMinQty
            // 
            this.numMinQty.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.numMinQty.Location = new System.Drawing.Point(277, 90);
            this.numMinQty.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numMinQty.Name = "numMinQty";
            this.numMinQty.Size = new System.Drawing.Size(158, 36);
            this.numMinQty.TabIndex = 2;
            this.numMinQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numMinQty.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // lblSellMarkup
            // 
            this.lblSellMarkup.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSellMarkup.Location = new System.Drawing.Point(490, 148);
            this.lblSellMarkup.Name = "lblSellMarkup";
            this.lblSellMarkup.Size = new System.Drawing.Size(318, 38);
            this.lblSellMarkup.TabIndex = 6;
            this.lblSellMarkup.Text = "نسبة الزيادة على سعر البيع:";
            this.lblSellMarkup.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numSellMarkup
            // 
            this.numSellMarkup.DecimalPlaces = 2;
            this.numSellMarkup.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.numSellMarkup.Location = new System.Drawing.Point(277, 150);
            this.numSellMarkup.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numSellMarkup.Name = "numSellMarkup";
            this.numSellMarkup.Size = new System.Drawing.Size(158, 36);
            this.numSellMarkup.TabIndex = 7;
            this.numSellMarkup.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numSellMarkup.Value = new decimal(new int[] {
            14,
            0,
            0,
            0});
            // 
            // lblSellMarkupUnit
            // 
            this.lblSellMarkupUnit.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSellMarkupUnit.Location = new System.Drawing.Point(221, 150);
            this.lblSellMarkupUnit.Name = "lblSellMarkupUnit";
            this.lblSellMarkupUnit.Size = new System.Drawing.Size(50, 36);
            this.lblSellMarkupUnit.TabIndex = 8;
            this.lblSellMarkupUnit.Text = "%";
            this.lblSellMarkupUnit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(479, 400);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(158, 50);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "حفظ";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Maroon;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(319, 400);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(158, 50);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "إلغاء";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblHint
            // 
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(175, 220);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(659, 60);
            this.lblHint.TabIndex = 3;
            this.lblHint.Text = "الحد الأدنى للمنتجات الجديدة وتنبيهات المخزون.\nنسبة الزيادة تُقترح تلقائيًا على س" +
    "عر البيع عند إضافة/تعديل صنف (يمكن تعديل البيع يدويًا).";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBackupFolder
            // 
            this.lblBackupFolder.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblBackupFolder.Location = new System.Drawing.Point(668, 296);
            this.lblBackupFolder.Name = "lblBackupFolder";
            this.lblBackupFolder.Size = new System.Drawing.Size(258, 38);
            this.lblBackupFolder.TabIndex = 9;
            this.lblBackupFolder.Text = "مجلد النسخ الاحتياطي:";
            this.lblBackupFolder.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtBackupFolder
            // 
            this.txtBackupFolder.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtBackupFolder.Location = new System.Drawing.Point(263, 300);
            this.txtBackupFolder.Name = "txtBackupFolder";
            this.txtBackupFolder.Size = new System.Drawing.Size(374, 32);
            this.txtBackupFolder.TabIndex = 10;
            // 
            // btnBrowseBackup
            // 
            this.btnBrowseBackup.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnBrowseBackup.Location = new System.Drawing.Point(135, 300);
            this.btnBrowseBackup.Name = "btnBrowseBackup";
            this.btnBrowseBackup.Size = new System.Drawing.Size(110, 36);
            this.btnBrowseBackup.TabIndex = 11;
            this.btnBrowseBackup.Text = "اختيار";
            this.btnBrowseBackup.UseVisualStyleBackColor = true;
            this.btnBrowseBackup.Click += new System.EventHandler(this.btnBrowseBackup_Click);
            // 
            // chkAutoBackup
            // 
            this.chkAutoBackup.AutoSize = true;
            this.chkAutoBackup.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.chkAutoBackup.Location = new System.Drawing.Point(658, 352);
            this.chkAutoBackup.Name = "chkAutoBackup";
            this.chkAutoBackup.Size = new System.Drawing.Size(280, 29);
            this.chkAutoBackup.TabIndex = 12;
            this.chkAutoBackup.Text = "النسخ الاحتياطي التلقائي اليومي";
            this.chkAutoBackup.UseVisualStyleBackColor = true;
            // 
            // lblLastBackup
            // 
            this.lblLastBackup.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLastBackup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblLastBackup.Location = new System.Drawing.Point(118, 346);
            this.lblLastBackup.Name = "lblLastBackup";
            this.lblLastBackup.Size = new System.Drawing.Size(519, 42);
            this.lblLastBackup.TabIndex = 13;
            this.lblLastBackup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // GeneralSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(990, 493);
            this.Controls.Add(this.lblSellMarkupUnit);
            this.Controls.Add(this.numSellMarkup);
            this.Controls.Add(this.lblSellMarkup);
            this.Controls.Add(this.lblLastBackup);
            this.Controls.Add(this.chkAutoBackup);
            this.Controls.Add(this.btnBrowseBackup);
            this.Controls.Add(this.txtBackupFolder);
            this.Controls.Add(this.lblBackupFolder);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.numMinQty);
            this.Controls.Add(this.lblMinQty);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GeneralSettings";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "الإعدادات العامة | Esc إغلاق";
            this.Load += new System.EventHandler(this.GeneralSettings_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numMinQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSellMarkup)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMinQty;
        private System.Windows.Forms.NumericUpDown numMinQty;
        private System.Windows.Forms.Label lblSellMarkup;
        private System.Windows.Forms.NumericUpDown numSellMarkup;
        private System.Windows.Forms.Label lblSellMarkupUnit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblBackupFolder;
        private System.Windows.Forms.TextBox txtBackupFolder;
        private System.Windows.Forms.Button btnBrowseBackup;
        private System.Windows.Forms.CheckBox chkAutoBackup;
        private System.Windows.Forms.Label lblLastBackup;
    }
}
