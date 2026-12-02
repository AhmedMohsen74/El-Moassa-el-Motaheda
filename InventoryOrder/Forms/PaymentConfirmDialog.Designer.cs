namespace InventoryOrder.Forms
{
    partial class PaymentConfirmDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtotalCaption = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDiscountCaption = new System.Windows.Forms.Label();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.cmbDiscountMode = new System.Windows.Forms.ComboBox();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblPaidCaption = new System.Windows.Forms.Label();
            this.txtPaid = new System.Windows.Forms.TextBox();
            this.lblRemainingCaption = new System.Windows.Forms.Label();
            this.lblRemaining = new System.Windows.Forms.Label();
            this.lblMethodCaption = new System.Windows.Forms.Label();
            this.cmbMethod = new System.Windows.Forms.ComboBox();
            this.lblNotesCaption = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Century Gothic", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(560, 48);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "بيانات الدفع";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtotalCaption
            // 
            this.lblSubtotalCaption.Location = new System.Drawing.Point(430, 62);
            this.lblSubtotalCaption.Name = "lblSubtotalCaption";
            this.lblSubtotalCaption.Size = new System.Drawing.Size(110, 30);
            this.lblSubtotalCaption.TabIndex = 1;
            this.lblSubtotalCaption.Text = "الإجمالي قبل الخصم:";
            this.lblSubtotalCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.lblSubtotal.Font = new System.Drawing.Font("Century Gothic", 13F, System.Drawing.FontStyle.Bold);
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblSubtotal.Location = new System.Drawing.Point(30, 62);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(380, 30);
            this.lblSubtotal.TabIndex = 2;
            this.lblSubtotal.Text = "0.00 ج.م";
            this.lblSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDiscountCaption
            // 
            this.lblDiscountCaption.Location = new System.Drawing.Point(430, 104);
            this.lblDiscountCaption.Name = "lblDiscountCaption";
            this.lblDiscountCaption.Size = new System.Drawing.Size(110, 30);
            this.lblDiscountCaption.TabIndex = 3;
            this.lblDiscountCaption.Text = "الخصم (مبلغ):";
            this.lblDiscountCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDiscount
            // 
            this.txtDiscount.Location = new System.Drawing.Point(30, 104);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(250, 30);
            this.txtDiscount.TabIndex = 4;
            this.txtDiscount.Text = "0.00";
            this.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDiscount.TextChanged += new System.EventHandler(this.txtDiscount_TextChanged);
            this.txtDiscount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.MoneyField_KeyPress);
            // 
            // cmbDiscountMode
            // 
            this.cmbDiscountMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiscountMode.Items.AddRange(new object[] {
            "مبلغ",
            "نسبة %"});
            this.cmbDiscountMode.Location = new System.Drawing.Point(290, 104);
            this.cmbDiscountMode.Name = "cmbDiscountMode";
            this.cmbDiscountMode.Size = new System.Drawing.Size(120, 29);
            this.cmbDiscountMode.TabIndex = 17;
            this.cmbDiscountMode.SelectedIndexChanged += new System.EventHandler(this.cmbDiscountMode_SelectedIndexChanged);
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.Location = new System.Drawing.Point(434, 147);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Size = new System.Drawing.Size(110, 30);
            this.lblTotalCaption.TabIndex = 5;
            this.lblTotalCaption.Text = "الإجمالي بعد الخصم:";
            this.lblTotalCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotal
            // 
            this.lblTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.lblTotal.Font = new System.Drawing.Font("Century Gothic", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblTotal.Location = new System.Drawing.Point(30, 146);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(380, 30);
            this.lblTotal.TabIndex = 6;
            this.lblTotal.Text = "0.00 ج.م";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPaidCaption
            // 
            this.lblPaidCaption.Location = new System.Drawing.Point(430, 188);
            this.lblPaidCaption.Name = "lblPaidCaption";
            this.lblPaidCaption.Size = new System.Drawing.Size(110, 30);
            this.lblPaidCaption.TabIndex = 7;
            this.lblPaidCaption.Text = "المبلغ المدفوع:";
            this.lblPaidCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPaid
            // 
            this.txtPaid.Location = new System.Drawing.Point(30, 188);
            this.txtPaid.Name = "txtPaid";
            this.txtPaid.Size = new System.Drawing.Size(380, 30);
            this.txtPaid.TabIndex = 8;
            this.txtPaid.Text = "0.00";
            this.txtPaid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPaid.TextChanged += new System.EventHandler(this.txtPaid_TextChanged);
            this.txtPaid.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.MoneyField_KeyPress);
            // 
            // lblRemainingCaption
            // 
            this.lblRemainingCaption.Location = new System.Drawing.Point(430, 230);
            this.lblRemainingCaption.Name = "lblRemainingCaption";
            this.lblRemainingCaption.Size = new System.Drawing.Size(110, 30);
            this.lblRemainingCaption.TabIndex = 9;
            this.lblRemainingCaption.Text = "المتبقي (آجل):";
            this.lblRemainingCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRemaining
            // 
            this.lblRemaining.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.lblRemaining.Font = new System.Drawing.Font("Century Gothic", 13F, System.Drawing.FontStyle.Bold);
            this.lblRemaining.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblRemaining.Location = new System.Drawing.Point(30, 230);
            this.lblRemaining.Name = "lblRemaining";
            this.lblRemaining.Size = new System.Drawing.Size(380, 30);
            this.lblRemaining.TabIndex = 10;
            this.lblRemaining.Text = "0.00 ج.م";
            this.lblRemaining.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMethodCaption
            // 
            this.lblMethodCaption.Location = new System.Drawing.Point(430, 272);
            this.lblMethodCaption.Name = "lblMethodCaption";
            this.lblMethodCaption.Size = new System.Drawing.Size(110, 30);
            this.lblMethodCaption.TabIndex = 11;
            this.lblMethodCaption.Text = "طريقة الدفع:";
            this.lblMethodCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbMethod
            // 
            this.cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMethod.Items.AddRange(new object[] {
            "نقدًا",
            "تحويل (انستاباي)",
            "آجل",
            "مختلط"});
            this.cmbMethod.Location = new System.Drawing.Point(30, 270);
            this.cmbMethod.Name = "cmbMethod";
            this.cmbMethod.Size = new System.Drawing.Size(380, 29);
            this.cmbMethod.TabIndex = 12;
            this.cmbMethod.SelectedIndexChanged += new System.EventHandler(this.cmbMethod_SelectedIndexChanged);
            // 
            // lblNotesCaption
            // 
            this.lblNotesCaption.Location = new System.Drawing.Point(380, 312);
            this.lblNotesCaption.Name = "lblNotesCaption";
            this.lblNotesCaption.Size = new System.Drawing.Size(160, 28);
            this.lblNotesCaption.TabIndex = 13;
            this.lblNotesCaption.Text = "ملاحظات البيع (اختياري):";
            this.lblNotesCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(30, 340);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(510, 30);
            this.txtNotes.TabIndex = 14;
            // 
            // btnOk
            // 
            this.btnOk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.btnOk.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.btnOk.ForeColor = System.Drawing.Color.White;
            this.btnOk.Location = new System.Drawing.Point(300, 386);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(150, 36);
            this.btnOk.TabIndex = 15;
            this.btnOk.Text = "تأكيد";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Maroon;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(110, 386);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(150, 36);
            this.btnCancel.TabIndex = 16;
            this.btnCancel.Text = "إلغاء";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // PaymentConfirmDialog
            // 
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(560, 430);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.lblNotesCaption);
            this.Controls.Add(this.cmbMethod);
            this.Controls.Add(this.lblMethodCaption);
            this.Controls.Add(this.lblRemaining);
            this.Controls.Add(this.lblRemainingCaption);
            this.Controls.Add(this.txtPaid);
            this.Controls.Add(this.lblPaidCaption);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblTotalCaption);
            this.Controls.Add(this.cmbDiscountMode);
            this.Controls.Add(this.txtDiscount);
            this.Controls.Add(this.lblDiscountCaption);
            this.Controls.Add(this.lblSubtotal);
            this.Controls.Add(this.lblSubtotalCaption);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PaymentConfirmDialog";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "تأكيد البيع";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtotalCaption;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDiscountCaption;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.ComboBox cmbDiscountMode;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblPaidCaption;
        private System.Windows.Forms.TextBox txtPaid;
        private System.Windows.Forms.Label lblRemainingCaption;
        private System.Windows.Forms.Label lblRemaining;
        private System.Windows.Forms.Label lblMethodCaption;
        private System.Windows.Forms.ComboBox cmbMethod;
        private System.Windows.Forms.Label lblNotesCaption;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}
