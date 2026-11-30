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
            ((System.ComponentModel.ISupportInitialize)(this.numMinQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSellMarkup)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(357, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(438, 44);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "الإعدادات العامة";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMinQty
            // 
            this.lblMinQty.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblMinQty.Location = new System.Drawing.Point(509, 84);
            this.lblMinQty.Name = "lblMinQty";
            this.lblMinQty.Size = new System.Drawing.Size(258, 38);
            this.lblMinQty.TabIndex = 1;
            this.lblMinQty.Text = "الحد الأدنى للمنتجات:";
            this.lblMinQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numMinQty
            // 
            this.numMinQty.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.numMinQty.Location = new System.Drawing.Point(236, 86);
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
            this.lblSellMarkup.Location = new System.Drawing.Point(449, 144);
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
            this.numSellMarkup.Location = new System.Drawing.Point(236, 146);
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
            this.lblSellMarkupUnit.Location = new System.Drawing.Point(180, 146);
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
            this.btnSave.Location = new System.Drawing.Point(438, 309);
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
            this.btnCancel.Location = new System.Drawing.Point(278, 309);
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
            this.lblHint.Location = new System.Drawing.Point(107, 216);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(659, 60);
            this.lblHint.TabIndex = 3;
            this.lblHint.Text = "الحد الأدنى للمنتجات الجديدة وتنبيهات المخزون.\nنسبة الزيادة تُقترح تلقائيًا على س" +
    "عر البيع عند إضافة/تعديل صنف (يمكن تعديل البيع يدويًا).";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // GeneralSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(847, 420);
            this.Controls.Add(this.lblSellMarkupUnit);
            this.Controls.Add(this.numSellMarkup);
            this.Controls.Add(this.lblSellMarkup);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.numMinQty);
            this.Controls.Add(this.lblMinQty);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GeneralSettings";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.KeyPreview = true;
            this.Text = "الإعدادات العامة | Esc إغلاق";
            this.Load += new System.EventHandler(this.GeneralSettings_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numMinQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSellMarkup)).EndInit();
            this.ResumeLayout(false);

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
    }
}
