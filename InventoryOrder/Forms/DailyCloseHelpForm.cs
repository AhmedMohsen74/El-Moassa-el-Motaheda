using System.Drawing;
using System.Windows.Forms;

namespace InventoryOrder.Forms
{
    /// <summary>
    /// شرح مبسط للغرض من شاشة القفل اليومي وطريقة استخدامها.
    /// </summary>
    public class DailyCloseHelpForm : Form
    {
        public DailyCloseHelpForm()
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(43, 72, 101),
                Height = 48
            };
            var lblTitle = new Label
            {
                Dock = DockStyle.Fill,
                Text = "شرح شاشة القفل اليومي",
                Font = new Font("Century Gothic", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var body = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Century Gothic", 12F),
                ForeColor = Color.FromArgb(43, 72, 101),
                BackColor = Color.FromArgb(245, 248, 252),
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.Yes,
                Text =
                    "ما الغرض من الشاشة؟\r\n" +
                    "القفل اليومي هو «جرد نهاية اليوم» المحاسبي: بعد ما البيع يقفل، بنقارن اللي قاله النظام عن المدفوعات مع اللي موجود فعلًا في الدرج، عشان نكتشف أي فرق (عجز أو زيادة) ونوثّق تقرير اليوم.\r\n\r\n" +
                    "خطوات الاستخدام:\r\n" +
                    "1) اختر التاريخ اللي عايز تقفله (غالبًا اليوم).\r\n" +
                    "2) عدّ النقد الموجود فعليًا في الدرج واكتبه في «النقد الفعلي بالدرج».\r\n" +
                    "3) اكتب أي ملاحظات (اختياري) واضغط «حساب» لعرض الأرقام، وبعدين «حفظ القفل» لتخزين تقرير اليوم في قاعدة البيانات.\r\n" +
                    "4) تقدر تصدّر الملخص إلى Excel بزر «تصدير Excel».\r\n\r\n" +
                    "معنى كل سطر في الملخص:\r\n" +
                    "• إجمالي البيع: مجموع قيمة كل البيوع بتاعة اليوم (بعد الخصم).\r\n" +
                    "• المصروفات: مجموع مصروفات اليوم من شاشة المصروفات.\r\n" +
                    "• المدفوع نقدًا: الجزء من المبيعات اللي اتدفع كاش في الدرج.\r\n" +
                    "• المدفوع تحويل: الجزء اللي اتدفع تحويل بنكي.\r\n" +
                    "• الآجل المتبقي: المبالغ اللي لسه مستحقة على العملاء من بيع اليوم.\r\n" +
                    "• الصافي بعد المصروفات: إجمالي البيع − المصروفات (ربح اليوم قبل باقي المصاريف غير المسجلة).\r\n" +
                    "• فرق الجرد: النقد الفعلي في الدرج − المدفوع نقدًا (حسب النظام). لو طلع صفر يبقى الدرج مظبوط تمامًا؛ فرق موجب يعني زيادة، وسالب يعني عجز ولازم تدوّنه في الملاحظات.\r\n\r\n" +
                    "ملحوظة: الحفظ بيعمل تحديث لليوم نفسه لو اتحفظ قبل كده (سمكة واحدة لكل تاريخ)، وبيُسجّل في سجل التدقيق باسم المستخدم."
            };

            var btnClose = new Button
            {
                Text = "إغلاق",
                Dock = DockStyle.Bottom,
                Height = 44,
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                Font = new Font("Century Gothic", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };

            Controls.Add(body);
            Controls.Add(btnClose);
            Controls.Add(header);
            header.Controls.Add(lblTitle);

            Text = "شرح القفل اليومي";
            ClientSize = new Size(720, 620);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            RightToLeft = RightToLeft.Yes;
            Font = new Font("Century Gothic", 12F);
        }
    }
}
