using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryOrder.Classes
{
    /// <summary>
    /// رسائل موحّدة: نص عربي باتجاه صحيح (النقط في آخر الجملة)،
    /// وشريط العنوان عادي (إكس يمين) من غير RtlReading بتاع MessageBox.
    /// </summary>
    public static class AppMsg
    {
        public static DialogResult Show(string text)
        {
            return Show(null, text, string.Empty, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        }

        public static DialogResult Show(string text, string caption)
        {
            return Show(null, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons)
        {
            return Show(null, text, caption, buttons, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return Show(null, text, caption, buttons, icon, MessageBoxDefaultButton.Button1);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons,
            MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
        {
            return Show(null, text, caption, buttons, icon, defaultButton);
        }

        public static DialogResult Show(IWin32Window owner, string text)
        {
            return Show(owner, text, string.Empty, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        }

        public static DialogResult Show(IWin32Window owner, string text, string caption)
        {
            return Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        }

        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons)
        {
            return Show(owner, text, caption, buttons, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        }

        public static DialogResult Show(IWin32Window owner, string text, string caption,
            MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return Show(owner, text, caption, buttons, icon, MessageBoxDefaultButton.Button1);
        }

        public static DialogResult Show(IWin32Window owner, string text, string caption,
            MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
        {
            return Show(owner, text, caption, buttons, icon, defaultButton, null, null, null);
        }

        /// <summary>نفس Show مع نصوص مخصصة لأزرار نعم/لا/إلغاء (أو أي زر مطابق).</summary>
        public static DialogResult Show(IWin32Window owner, string text, string caption,
            MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton,
            string yesText, string noText, string cancelText)
        {
            using (var dlg = new AppMsgForm(text ?? "", caption ?? "", buttons, icon, defaultButton,
                yesText, noText, cancelText))
            {
                dlg.StartPosition = (owner is Control)
                    ? FormStartPosition.CenterParent
                    : FormStartPosition.CenterScreen;
                if (owner != null)
                    return dlg.ShowDialog(owner);
                return dlg.ShowDialog();
            }
        }

        private sealed class AppMsgForm : Form
        {
            private readonly string _yesText;
            private readonly string _noText;
            private readonly string _cancelText;

            public AppMsgForm(string text, string caption, MessageBoxButtons buttons,
                MessageBoxIcon icon, MessageBoxDefaultButton defaultButton,
                string yesText = null, string noText = null, string cancelText = null)
            {
                _yesText = string.IsNullOrWhiteSpace(yesText) ? "نعم" : yesText;
                _noText = string.IsNullOrWhiteSpace(noText) ? "لا" : noText;
                _cancelText = string.IsNullOrWhiteSpace(cancelText) ? "إلغاء" : cancelText;
                Text = string.IsNullOrWhiteSpace(caption) ? "رسالة" : caption;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.CenterScreen;
                // فورم LTR عشان الإكس يمين والإحداثيات ثابتة — النص لوحده RTL
                RightToLeft = RightToLeft.No;
                RightToLeftLayout = false;
                AutoScaleMode = AutoScaleMode.Font;
                Font = new Font("Segoe UI", 10.5F);
                BackColor = Color.White;
                MinimumSize = new Size(360, 160);

                bool hasIcon = icon != MessageBoxIcon.None;
                const int pad = 24;
                const int gap = 16;
                const int iconSize = 40;
                // أعرض شوية لو الأزرار بنصوص طويلة
                int formWidth = 480;
                if (!string.IsNullOrWhiteSpace(yesText) || !string.IsNullOrWhiteSpace(noText) || !string.IsNullOrWhiteSpace(cancelText))
                    formWidth = 620;

                int textWidth = formWidth - pad * 2 - (hasIcon ? gap + iconSize : 0);
                Size textSize = TextRenderer.MeasureText(
                    text,
                    Font,
                    new Size(textWidth, int.MaxValue),
                    TextFormatFlags.RightToLeft | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
                int textHeight = Math.Max(52, textSize.Height + 12);

                var bottomHost = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 56,
                    BackColor = Color.White
                };

                var btnFlow = new FlowLayoutPanel
                {
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    WrapContents = false,
                    FlowDirection = FlowDirection.LeftToRight,
                    RightToLeft = RightToLeft.No,
                    Margin = new Padding(0),
                    Padding = new Padding(0)
                };
                AddButtons(btnFlow, buttons, defaultButton);
                bottomHost.Controls.Add(btnFlow);

                Action centerButtons = () =>
                {
                    btnFlow.Left = Math.Max(0, (bottomHost.ClientSize.Width - btnFlow.Width) / 2);
                    btnFlow.Top = Math.Max(0, (bottomHost.ClientSize.Height - btnFlow.Height) / 2);
                };
                bottomHost.Resize += (s, e) => centerButtons();
                Shown += (s, e) => centerButtons();

                var body = new Panel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(pad, 24, pad, 8)
                };

                var lbl = new Label
                {
                    Dock = DockStyle.Fill,
                    Text = text,
                    RightToLeft = RightToLeft.Yes,
                    TextAlign = ContentAlignment.MiddleCenter, // سنتر زي الأزرار
                    UseCompatibleTextRendering = true,
                    AutoEllipsis = false
                };
                // ترتيب الـ Dock: أضف Fill الأول، بعدين Left (يتعامل معاكوس في الـ z-order)
                body.Controls.Add(lbl);

                if (hasIcon)
                {
                    var spacer = new Panel { Dock = DockStyle.Left, Width = gap };
                    var pic = new PictureBox
                    {
                        Width = iconSize,
                        Dock = DockStyle.Left,
                        SizeMode = PictureBoxSizeMode.CenterImage,
                        Image = GetIcon(icon)
                    };
                    body.Controls.Add(spacer);
                    body.Controls.Add(pic);
                }

                Controls.Add(body);
                Controls.Add(bottomHost);

                ClientSize = new Size(formWidth, Math.Max(160, textHeight + bottomHost.Height + 48));
            }

            private static Image GetIcon(MessageBoxIcon icon)
            {
                // Error=Hand, Warning=Exclamation, Information=Asterisk (نفس القيمة الرقمية)
                if (icon == MessageBoxIcon.Error || icon == MessageBoxIcon.Hand)
                    return SystemIcons.Error.ToBitmap();
                if (icon == MessageBoxIcon.Warning || icon == MessageBoxIcon.Exclamation)
                    return SystemIcons.Warning.ToBitmap();
                if (icon == MessageBoxIcon.Information || icon == MessageBoxIcon.Asterisk)
                    return SystemIcons.Information.ToBitmap();
                if (icon == MessageBoxIcon.Question)
                    return SystemIcons.Question.ToBitmap();
                return null;
            }

            private void AddButtons(FlowLayoutPanel panel, MessageBoxButtons buttons,
                MessageBoxDefaultButton defaultButton)
            {
                switch (buttons)
                {
                    case MessageBoxButtons.OKCancel:
                        panel.Controls.Add(MakeButton("موافق", DialogResult.OK, defaultButton == MessageBoxDefaultButton.Button1));
                        panel.Controls.Add(MakeButton("إلغاء", DialogResult.Cancel, defaultButton == MessageBoxDefaultButton.Button2));
                        CancelButton = FindButton(panel, DialogResult.Cancel);
                        break;
                    case MessageBoxButtons.YesNo:
                        panel.Controls.Add(MakeButton(_yesText, DialogResult.Yes, defaultButton == MessageBoxDefaultButton.Button1));
                        panel.Controls.Add(MakeButton(_noText, DialogResult.No, defaultButton == MessageBoxDefaultButton.Button2));
                        break;
                    case MessageBoxButtons.YesNoCancel:
                        panel.Controls.Add(MakeButton(_yesText, DialogResult.Yes, defaultButton == MessageBoxDefaultButton.Button1));
                        panel.Controls.Add(MakeButton(_noText, DialogResult.No, defaultButton == MessageBoxDefaultButton.Button2));
                        panel.Controls.Add(MakeButton(_cancelText, DialogResult.Cancel, defaultButton == MessageBoxDefaultButton.Button3));
                        CancelButton = FindButton(panel, DialogResult.Cancel);
                        break;
                    case MessageBoxButtons.RetryCancel:
                        panel.Controls.Add(MakeButton("إعادة", DialogResult.Retry, defaultButton == MessageBoxDefaultButton.Button1));
                        panel.Controls.Add(MakeButton("إلغاء", DialogResult.Cancel, defaultButton == MessageBoxDefaultButton.Button2));
                        CancelButton = FindButton(panel, DialogResult.Cancel);
                        break;
                    case MessageBoxButtons.AbortRetryIgnore:
                        panel.Controls.Add(MakeButton("إيقاف", DialogResult.Abort, defaultButton == MessageBoxDefaultButton.Button1));
                        panel.Controls.Add(MakeButton("إعادة", DialogResult.Retry, defaultButton == MessageBoxDefaultButton.Button2));
                        panel.Controls.Add(MakeButton("تجاهل", DialogResult.Ignore, defaultButton == MessageBoxDefaultButton.Button3));
                        break;
                    default:
                        panel.Controls.Add(MakeButton("موافق", DialogResult.OK, true));
                        break;
                }

                if (AcceptButton == null)
                {
                    foreach (Control c in panel.Controls)
                    {
                        var b = c as Button;
                        if (b != null) { AcceptButton = b; break; }
                    }
                }
            }

            private Button MakeButton(string text, DialogResult result, bool isDefault)
            {
                Size textSize = TextRenderer.MeasureText(text ?? "", Font);
                int w = Math.Max(96, textSize.Width + 28);
                var b = new Button
                {
                    Text = text,
                    DialogResult = result,
                    Size = new Size(Math.Min(w, 260), 36),
                    Margin = new Padding(6, 0, 0, 0),
                    FlatStyle = FlatStyle.System,
                    RightToLeft = RightToLeft.Yes,
                    AutoEllipsis = true
                };
                if (isDefault)
                    AcceptButton = b;
                return b;
            }

            private static IButtonControl FindButton(Control panel, DialogResult result)
            {
                foreach (Control c in panel.Controls)
                {
                    var b = c as Button;
                    if (b != null && b.DialogResult == result)
                        return b;
                }
                return null;
            }
        }
    }
}
