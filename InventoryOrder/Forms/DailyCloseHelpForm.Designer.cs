namespace InventoryOrder.Forms
{
    partial class DailyCloseHelpForm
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
            this.header = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtBody = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.header.SuspendLayout();
            this.SuspendLayout();
            // 
            // header
            // 
            this.header.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.header.Controls.Add(this.lblTitle);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(720, 48);
            this.header.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Century Gothic", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(720, 48);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "شرح شاشة القفل اليومي";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtBody
            // 
            this.txtBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.txtBody.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBody.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.txtBody.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(72)))), ((int)(((byte)(101)))));
            this.txtBody.Location = new System.Drawing.Point(0, 48);
            this.txtBody.Multiline = true;
            this.txtBody.Name = "txtBody";
            this.txtBody.ReadOnly = true;
            this.txtBody.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtBody.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBody.Size = new System.Drawing.Size(720, 528);
            this.txtBody.TabIndex = 1;
            this.txtBody.Text = "ما الغرض من الشاشة؟\r\nالقفل اليومي هو «جرد نهاية اليوم» المحاسبي: بعد ما البيع يقفل، بنقارن اللي قاله النظام عن المدفوعات مع اللي موجود فعلًا في الدرج، عشان نكتشف أي فرق (عجز أو زيادة) ونوثّق تقرير اليوم.\r\n\r\nخطوات الاستخدام:\r\n1) اختر التاريخ اللي عايز تقفله (غالبًا اليوم).\r\n2) عدّ النقد الموجود فعليًا في الدرج واكتبه في «النقد الفعلي بالدرج».\r\n3) اكتب أي ملاحظات (اختياري) واضغط «حساب» لعرض الأرقام، وبعدين «حفظ القفل» لتخزين تقرير اليوم في قاعدة البيانات.\r\n4) تقدر تصدّر الملخص إلى Excel بزر «تصدير Excel».\r\n\r\nمعنى كل سطر في الملخص:\r\n• إجمالي البيع: مجموع قيمة كل البيوع بتاعة اليوم (بعد الخصم).\r\n• المصروفات: مجموع مصروفات اليوم من شاشة المصروفات.\r\n• المدفوع نقدًا: الجزء من المبيعات اللي اتدفع كاش في الدرج.\r\n• المدفوع تحويل: الجزء اللي اتدفع تحويل بنكي.\r\n• الآجل المتبقي: المبالغ اللي لسه مستحقة على العملاء من بيع اليوم.\r\n• الصافي بعد المصروفات: إجمالي البيع − المصروفات (ربح اليوم قبل باقي المصاريف غير المسجلة).\r\n• فرق الجرد: النقد الفعلي في الدرج − المدفوع نقدًا (حسب النظام). لو طلع صفر يبقى الدرج مظبوط تمامًا؛ فرق موجب يعني زيادة، وسالب يعني عجز ولازم تدوّنه في الملاحظات.\r\n\r\nملحوظة: الحفظ بيعمل تحديث لليوم نفسه لو اتحفظ قبل كده (سمكة واحدة لكل تاريخ)، وبيُسجّل في سجل التدقيق باسم المستخدم.";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Maroon;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnClose.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(0, 576);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(720, 44);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "إغلاق";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // DailyCloseHelpForm
            // 
            this.ClientSize = new System.Drawing.Size(720, 620);
            this.Controls.Add(this.txtBody);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.header);
            this.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DailyCloseHelpForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "شرح القفل اليومي";
            this.header.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtBody;
        private System.Windows.Forms.Button btnClose;
    }
}
