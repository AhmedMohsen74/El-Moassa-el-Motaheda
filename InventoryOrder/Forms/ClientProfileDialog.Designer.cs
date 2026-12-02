namespace InventoryOrder.Forms
{
    partial class ClientProfileDialog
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
            this.lblReport = new System.Windows.Forms.Label();
            this.lblNameCaption = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPhoneCaption = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblAddressCaption = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblNotesCaption = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblStatusCaption = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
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
            this.lblTitle.Size = new System.Drawing.Size(620, 48);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ملف العميل";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblReport
            // 
            this.lblReport.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.lblReport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblReport.Location = new System.Drawing.Point(40, 60);
            this.lblReport.Name = "lblReport";
            this.lblReport.Size = new System.Drawing.Size(560, 30);
            this.lblReport.TabIndex = 1;
            this.lblReport.Text = "رقم البلاغ:";
            this.lblReport.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNameCaption
            // 
            this.lblNameCaption.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.lblNameCaption.Location = new System.Drawing.Point(510, 148);
            this.lblNameCaption.Name = "lblNameCaption";
            this.lblNameCaption.Size = new System.Drawing.Size(100, 30);
            this.lblNameCaption.TabIndex = 2;
            this.lblNameCaption.Text = "اسم العميل:";
            this.lblNameCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(40, 148);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(450, 30);
            this.txtName.TabIndex = 3;
            // 
            // lblPhoneCaption
            // 
            this.lblPhoneCaption.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.lblPhoneCaption.Location = new System.Drawing.Point(510, 194);
            this.lblPhoneCaption.Name = "lblPhoneCaption";
            this.lblPhoneCaption.Size = new System.Drawing.Size(100, 30);
            this.lblPhoneCaption.TabIndex = 4;
            this.lblPhoneCaption.Text = "الهاتف:";
            this.lblPhoneCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(40, 194);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(450, 30);
            this.txtPhone.TabIndex = 5;
            // 
            // lblAddressCaption
            // 
            this.lblAddressCaption.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.lblAddressCaption.Location = new System.Drawing.Point(510, 240);
            this.lblAddressCaption.Name = "lblAddressCaption";
            this.lblAddressCaption.Size = new System.Drawing.Size(100, 30);
            this.lblAddressCaption.TabIndex = 6;
            this.lblAddressCaption.Text = "العنوان:";
            this.lblAddressCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(40, 240);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(450, 30);
            this.txtAddress.TabIndex = 7;
            // 
            // lblNotesCaption
            // 
            this.lblNotesCaption.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.lblNotesCaption.Location = new System.Drawing.Point(508, 300);
            this.lblNotesCaption.Name = "lblNotesCaption";
            this.lblNotesCaption.Size = new System.Drawing.Size(100, 30);
            this.lblNotesCaption.TabIndex = 8;
            this.lblNotesCaption.Text = "ملاحظات:";
            this.lblNotesCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(40, 286);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(450, 54);
            this.txtNotes.TabIndex = 9;
            // 
            // lblStatusCaption
            // 
            this.lblStatusCaption.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.lblStatusCaption.Location = new System.Drawing.Point(510, 356);
            this.lblStatusCaption.Name = "lblStatusCaption";
            this.lblStatusCaption.Size = new System.Drawing.Size(100, 30);
            this.lblStatusCaption.TabIndex = 10;
            this.lblStatusCaption.Text = "الحالة:";
            this.lblStatusCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new object[] {
            "نشط",
            "موقوف"});
            this.cmbStatus.Location = new System.Drawing.Point(40, 356);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(450, 29);
            this.cmbStatus.TabIndex = 11;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.btnSave.Font = new System.Drawing.Font("Century Gothic", 13F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(311, 412);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 42);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "حفظ";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Maroon;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Century Gothic", 13F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(141, 412);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(150, 42);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "إلغاء";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // ClientProfileDialog
            // 
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(620, 520);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.lblStatusCaption);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.lblNotesCaption);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblAddressCaption);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPhoneCaption);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblNameCaption);
            this.Controls.Add(this.lblReport);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ClientProfileDialog";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ملف العميل";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ClientProfileDialog_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblReport;
        private System.Windows.Forms.Label lblNameCaption;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPhoneCaption;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblAddressCaption;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblNotesCaption;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblStatusCaption;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
