using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryOrder.Classes
{
    /// <summary>
    /// لودر نصي على الزر أثناء التصدير أو الطباعة (بدون سبنر).
    /// </summary>
    public static class ButtonLoader
    {
        public static async Task RunAsync(Control button, Action work, string busyText = "جاري التجهيز...")
        {
            if (button == null)
            {
                if (work != null) work();
                return;
            }

            if (Equals(button.Tag, "loading"))
                return;

            var hostForm = button.FindForm();
            object oldTag = button.Tag;
            bool oldEnabled = button.Enabled;
            string oldText = button is Button ? ((Button)button).Text : button.Text;
            Image oldImage = null;
            ContentAlignment oldImageAlign = ContentAlignment.MiddleCenter;
            TextImageRelation oldRelation = TextImageRelation.Overlay;
            Color oldFore = button.ForeColor;
            Color oldBack = button.BackColor;
            Font oldFont = button.Font;
            bool oldUseVisual = true;

            var btn = button as Button;
            if (btn != null)
            {
                oldImage = btn.Image;
                oldImageAlign = btn.ImageAlign;
                oldRelation = btn.TextImageRelation;
                oldUseVisual = btn.UseVisualStyleBackColor;
            }

            Color bg = SystemColors.Control;
            if (button.Parent != null)
            {
                Color parentBg = button.Parent.BackColor;
                if (parentBg.A > 0 && parentBg != Color.Transparent)
                    bg = parentBg;
            }

            button.Tag = "loading";
            button.Enabled = false;

            string text = busyText ?? "جاري التجهيز...";
            if (btn != null)
            {
                btn.Image = null;
                btn.TextImageRelation = TextImageRelation.Overlay;
                btn.TextAlign = ContentAlignment.MiddleCenter;
                btn.UseVisualStyleBackColor = false;
                btn.BackColor = bg;
                btn.ForeColor = Color.Black;
                btn.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
                btn.Text = text;
            }
            else
            {
                button.BackColor = bg;
                button.ForeColor = Color.Black;
                button.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
                button.Text = text;
            }

            try
            {
                if (hostForm != null)
                    hostForm.UseWaitCursor = true;

                button.Refresh();
                await Task.Delay(40);
                if (work != null)
                    work();
            }
            finally
            {
                if (hostForm != null)
                    hostForm.UseWaitCursor = false;

                if (btn != null)
                {
                    btn.Image = oldImage;
                    btn.ImageAlign = oldImageAlign;
                    btn.TextImageRelation = oldRelation;
                    btn.UseVisualStyleBackColor = oldUseVisual;
                    btn.Text = oldText;
                }
                else
                {
                    button.Text = oldText;
                }

                button.Font = oldFont;
                button.ForeColor = oldFore;
                button.BackColor = oldBack;
                button.Enabled = oldEnabled;
                button.Tag = oldTag;
            }
        }
    }
}
