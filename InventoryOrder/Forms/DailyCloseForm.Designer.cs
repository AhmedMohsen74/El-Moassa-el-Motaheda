namespace InventoryOrder.Forms
{
    partial class DailyCloseForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DailyCloseForm));
            this.header = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.inputs = new System.Windows.Forms.Panel();
            this.btnHelp = new System.Windows.Forms.Button();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtActualCash = new System.Windows.Forms.TextBox();
            this.lblActualCash = new System.Windows.Forms.Label();
            this.dtDate = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.info = new System.Windows.Forms.Panel();
            this.lblInfo = new System.Windows.Forms.Label();
            this.summary = new System.Windows.Forms.Panel();
            this.lblDifference = new System.Windows.Forms.Label();
            this.lblNet = new System.Windows.Forms.Label();
            this.lblDeferred = new System.Windows.Forms.Label();
            this.lblTransferPaid = new System.Windows.Forms.Label();
            this.lblCashPaid = new System.Windows.Forms.Label();
            this.lblExpenses = new System.Windows.Forms.Label();
            this.lblSales = new System.Windows.Forms.Label();
            this.footer = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.header.SuspendLayout();
            this.inputs.SuspendLayout();
            this.info.SuspendLayout();
            this.summary.SuspendLayout();
            this.footer.SuspendLayout();
            this.SuspendLayout();
            // 
            // header
            // 
            this.header.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.header.Controls.Add(this.lblTitle);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(860, 48);
            this.header.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Century Gothic", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(860, 48);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "القفل اليومي";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // inputs
            // 
            this.inputs.BackColor = System.Drawing.Color.White;
            this.inputs.Controls.Add(this.btnHelp);
            this.inputs.Controls.Add(this.btnCalculate);
            this.inputs.Controls.Add(this.txtNotes);
            this.inputs.Controls.Add(this.lblNotes);
            this.inputs.Controls.Add(this.txtActualCash);
            this.inputs.Controls.Add(this.lblActualCash);
            this.inputs.Controls.Add(this.dtDate);
            this.inputs.Controls.Add(this.lblDate);
            this.inputs.Dock = System.Windows.Forms.DockStyle.Top;
            this.inputs.Location = new System.Drawing.Point(0, 132);
            this.inputs.Name = "inputs";
            this.inputs.Size = new System.Drawing.Size(860, 150);
            this.inputs.TabIndex = 1;
            // 
            // btnHelp
            // 
            this.btnHelp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.btnHelp.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.btnHelp.ForeColor = System.Drawing.Color.White;
            this.btnHelp.Location = new System.Drawing.Point(30, 106);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(150, 38);
            this.btnHelp.TabIndex = 7;
            this.btnHelp.Text = "شرح الشاشة";
            this.btnHelp.UseVisualStyleBackColor = false;
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.btnCalculate.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(203, 106);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(150, 38);
            this.btnCalculate.TabIndex = 6;
            this.btnCalculate.Text = "حساب";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(390, 110);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(280, 30);
            this.txtNotes.TabIndex = 5;
            // 
            // lblNotes
            // 
            this.lblNotes.Location = new System.Drawing.Point(690, 112);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(100, 30);
            this.lblNotes.TabIndex = 4;
            this.lblNotes.Text = "ملاحظات:";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtActualCash
            // 
            this.txtActualCash.Location = new System.Drawing.Point(390, 68);
            this.txtActualCash.Name = "txtActualCash";
            this.txtActualCash.Size = new System.Drawing.Size(260, 30);
            this.txtActualCash.TabIndex = 3;
            this.txtActualCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtActualCash.TextChanged += new System.EventHandler(this.txtActualCash_TextChanged);
            this.txtActualCash.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtActualCash_KeyPress);
            // 
            // lblActualCash
            // 
            this.lblActualCash.Location = new System.Drawing.Point(660, 70);
            this.lblActualCash.Name = "lblActualCash";
            this.lblActualCash.Size = new System.Drawing.Size(160, 30);
            this.lblActualCash.TabIndex = 2;
            this.lblActualCash.Text = "النقد الفعلي بالدرج:";
            this.lblActualCash.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtDate
            // 
            this.dtDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtDate.Location = new System.Drawing.Point(390, 18);
            this.dtDate.Name = "dtDate";
            this.dtDate.Size = new System.Drawing.Size(280, 30);
            this.dtDate.TabIndex = 1;
            this.dtDate.Value = new System.DateTime(2026, 12, 2, 0, 0, 0, 0);
            // 
            // lblDate
            // 
            this.lblDate.Location = new System.Drawing.Point(690, 20);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(100, 30);
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "التاريخ:";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // info
            // 
            this.info.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(220)))));
            this.info.Controls.Add(this.lblInfo);
            this.info.Dock = System.Windows.Forms.DockStyle.Top;
            this.info.Location = new System.Drawing.Point(0, 48);
            this.info.Name = "info";
            this.info.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.info.Size = new System.Drawing.Size(860, 84);
            this.info.TabIndex = 4;
            // 
            // lblInfo
            // 
            this.lblInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInfo.Font = new System.Drawing.Font("Century Gothic", 11F);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblInfo.Location = new System.Drawing.Point(12, 6);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(836, 72);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = resources.GetString("lblInfo.Text");
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // summary
            // 
            this.summary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.summary.Controls.Add(this.lblDifference);
            this.summary.Controls.Add(this.lblNet);
            this.summary.Controls.Add(this.lblDeferred);
            this.summary.Controls.Add(this.lblTransferPaid);
            this.summary.Controls.Add(this.lblCashPaid);
            this.summary.Controls.Add(this.lblExpenses);
            this.summary.Controls.Add(this.lblSales);
            this.summary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.summary.Location = new System.Drawing.Point(0, 282);
            this.summary.Name = "summary";
            this.summary.Size = new System.Drawing.Size(860, 380);
            this.summary.TabIndex = 2;
            // 
            // lblDifference
            // 
            this.lblDifference.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Bold);
            this.lblDifference.ForeColor = System.Drawing.Color.Maroon;
            this.lblDifference.Location = new System.Drawing.Point(30, 308);
            this.lblDifference.Name = "lblDifference";
            this.lblDifference.Size = new System.Drawing.Size(800, 36);
            this.lblDifference.TabIndex = 6;
            this.lblDifference.Text = "—";
            this.lblDifference.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNet
            // 
            this.lblNet.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.lblNet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblNet.Location = new System.Drawing.Point(30, 260);
            this.lblNet.Name = "lblNet";
            this.lblNet.Size = new System.Drawing.Size(800, 36);
            this.lblNet.TabIndex = 5;
            this.lblNet.Text = "—";
            this.lblNet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDeferred
            // 
            this.lblDeferred.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.lblDeferred.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblDeferred.Location = new System.Drawing.Point(30, 212);
            this.lblDeferred.Name = "lblDeferred";
            this.lblDeferred.Size = new System.Drawing.Size(800, 36);
            this.lblDeferred.TabIndex = 4;
            this.lblDeferred.Text = "—";
            this.lblDeferred.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTransferPaid
            // 
            this.lblTransferPaid.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.lblTransferPaid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblTransferPaid.Location = new System.Drawing.Point(30, 164);
            this.lblTransferPaid.Name = "lblTransferPaid";
            this.lblTransferPaid.Size = new System.Drawing.Size(800, 36);
            this.lblTransferPaid.TabIndex = 3;
            this.lblTransferPaid.Text = "—";
            this.lblTransferPaid.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCashPaid
            // 
            this.lblCashPaid.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.lblCashPaid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblCashPaid.Location = new System.Drawing.Point(30, 116);
            this.lblCashPaid.Name = "lblCashPaid";
            this.lblCashPaid.Size = new System.Drawing.Size(800, 36);
            this.lblCashPaid.TabIndex = 2;
            this.lblCashPaid.Text = "—";
            this.lblCashPaid.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblExpenses
            // 
            this.lblExpenses.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.lblExpenses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblExpenses.Location = new System.Drawing.Point(30, 68);
            this.lblExpenses.Name = "lblExpenses";
            this.lblExpenses.Size = new System.Drawing.Size(800, 36);
            this.lblExpenses.TabIndex = 1;
            this.lblExpenses.Text = "—";
            this.lblExpenses.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSales
            // 
            this.lblSales.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.lblSales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.lblSales.Location = new System.Drawing.Point(30, 20);
            this.lblSales.Name = "lblSales";
            this.lblSales.Size = new System.Drawing.Size(800, 36);
            this.lblSales.TabIndex = 0;
            this.lblSales.Text = "—";
            this.lblSales.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // footer
            // 
            this.footer.BackColor = System.Drawing.Color.White;
            this.footer.Controls.Add(this.btnSave);
            this.footer.Controls.Add(this.btnExport);
            this.footer.Controls.Add(this.btnClose);
            this.footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footer.Location = new System.Drawing.Point(0, 662);
            this.footer.Name = "footer";
            this.footer.Size = new System.Drawing.Size(860, 58);
            this.footer.TabIndex = 3;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnSave.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(620, 10);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 38);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "حفظ القفل";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.btnExport.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(470, 10);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(150, 38);
            this.btnExport.TabIndex = 1;
            this.btnExport.Text = "تصدير Excel";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Maroon;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(30, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(150, 38);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "إغلاق";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // DailyCloseForm
            // 
            this.AcceptButton = this.btnCalculate;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(860, 720);
            this.Controls.Add(this.summary);
            this.Controls.Add(this.footer);
            this.Controls.Add(this.inputs);
            this.Controls.Add(this.info);
            this.Controls.Add(this.header);
            this.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DailyCloseForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "القفل اليومي";
            this.Load += new System.EventHandler(this.DailyCloseForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DailyCloseForm_KeyDown);
            this.header.ResumeLayout(false);
            this.inputs.ResumeLayout(false);
            this.inputs.PerformLayout();
            this.info.ResumeLayout(false);
            this.summary.ResumeLayout(false);
            this.footer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel inputs;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtDate;
        private System.Windows.Forms.Label lblActualCash;
        private System.Windows.Forms.TextBox txtActualCash;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Panel info;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Panel summary;
        private System.Windows.Forms.Label lblSales;
        private System.Windows.Forms.Label lblExpenses;
        private System.Windows.Forms.Label lblCashPaid;
        private System.Windows.Forms.Label lblTransferPaid;
        private System.Windows.Forms.Label lblDeferred;
        private System.Windows.Forms.Label lblNet;
        private System.Windows.Forms.Label lblDifference;
        private System.Windows.Forms.Panel footer;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnClose;
    }
}
