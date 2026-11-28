using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryOrder.Classes
{
    /// <summary>
    /// تهيئة الصفحات: منع السحب من الكورنر.
    /// شاشة البيع السريع (Cash) فقط: تتكيّف مع أي ريزوليوشن من غير AutoScroll.
    /// </summary>
    public static class FormUi
    {
        private const int LargeFormMinWidth = 700;
        private const int LargeFormMinHeight = 450;
        private static readonly HashSet<Form> FittedForms = new HashSet<Form>();

        // شاشات تصميمها معتمد على قلب الـ layout — متجبرهاش على Caption يمين
        private static readonly HashSet<string> KeepMirroredLayout = new HashSet<string>
        {
            "Store"
        };

        /// <summary>
        /// أزرار النافذة (ميني/ماكس/إكس) على اليمين.
        /// يفضل RightToLeft للمحتوى العربي، ويعطّل RightToLeftLayout عشان شريط العنوان متتقلبش.
        /// </summary>
        public static void PreferCaptionButtonsOnRight(Form form)
        {
            if (form == null || form.IsDisposed) return;
            if (form.FormBorderStyle == FormBorderStyle.None) return;

            string name = form.GetType().Name;
            if (KeepMirroredLayout.Contains(name))
                return;

            if (form.RightToLeft != RightToLeft.Yes)
                form.RightToLeft = RightToLeft.Yes;
            form.RightToLeftLayout = false;
        }

        public static void DisableResize(Form form)
        {
            if (form == null || form.IsDisposed) return;

            PreferCaptionButtonsOnRight(form);

            string name = form.GetType().Name;
            if (name == "Mainform" || name == "Login" || name == "Dashboard")
                return;

            form.SizeGripStyle = SizeGripStyle.Hide;

            if (form.FormBorderStyle == FormBorderStyle.None)
                return;

            Size design = form.Size;
            bool isLargeForm = design.Width >= LargeFormMinWidth || design.Height >= LargeFormMinHeight;
            bool isCash = name == "Cash";

            if (form.FormBorderStyle == FormBorderStyle.SizableToolWindow)
                form.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            else if (isLargeForm)
                form.FormBorderStyle = FormBorderStyle.FixedSingle;
            else
                form.FormBorderStyle = FormBorderStyle.FixedDialog;

            if (!isLargeForm)
            {
                form.MaximizeBox = false;
                form.MinimizeBox = false;
                form.MinimumSize = design;
                form.MaximumSize = design;
                form.AutoScroll = false;
                return;
            }

            form.MaximizeBox = true;
            form.MinimizeBox = true;
            form.AutoScroll = false;

            if (isCash)
            {
                // البيع السريع: متقفلش Minimum كبير قبل الملاءمة
                form.MinimumSize = Size.Empty;
                form.MaximumSize = Size.Empty;
                form.Shown -= Form_ShownFitCash;
                form.Shown += Form_ShownFitCash;
                form.Disposed -= Form_Disposed;
                form.Disposed += Form_Disposed;
                return;
            }

            form.MinimumSize = design;
            form.MaximumSize = design;
        }

        private static void Form_Disposed(object sender, EventArgs e)
        {
            var form = sender as Form;
            if (form != null)
                FittedForms.Remove(form);
        }

        private static void Form_ShownFitCash(object sender, EventArgs e)
        {
            FitCashToScreen(sender as Form);
        }

        /// <summary>
        /// البيع السريع فقط: يصغّر بنسبة واحدة لو أكبر من الشاشة — من غير سكرول على الفورم.
        /// </summary>
        public static void FitCashToScreen(Form form)
        {
            if (form == null || form.IsDisposed) return;
            if (!form.TopLevel) return;
            if (FittedForms.Contains(form)) return;

            FittedForms.Add(form);
            form.AutoScroll = false;
            form.AutoScrollMinSize = Size.Empty;

            Rectangle wa = Screen.FromControl(form).WorkingArea;
            const int margin = 8;
            float maxW = Math.Max(640, wa.Width - margin * 2);
            float maxH = Math.Max(480, wa.Height - margin * 2);

            float scaleX = maxW / Math.Max(1, form.Width);
            float scaleY = maxH / Math.Max(1, form.Height);
            float scale = Math.Min(1f, Math.Min(scaleX, scaleY));

            // شاشة كافية (1920 وغيرها): سيبه زي التصميم
            if (scale >= 0.98f)
            {
                CenterOn(form, wa);
                form.MinimumSize = form.Size;
                return;
            }

            scale = Math.Max(0.65f, scale);

            form.MinimumSize = Size.Empty;
            form.MaximumSize = Size.Empty;
            form.SuspendLayout();
            try
            {
                form.Scale(new SizeF(scale, scale));
            }
            finally
            {
                form.ResumeLayout(true);
            }

            form.MinimumSize = form.Size;
            form.MaximumSize = new Size((int)maxW, (int)maxH);
            CenterOn(form, wa);
        }

        private static void CenterOn(Form form, Rectangle wa)
        {
            int x = wa.Left + Math.Max(0, (wa.Width - form.Width) / 2);
            int y = wa.Top + Math.Max(0, (wa.Height - form.Height) / 2);
            form.Location = new Point(x, y);
        }
    }
}
