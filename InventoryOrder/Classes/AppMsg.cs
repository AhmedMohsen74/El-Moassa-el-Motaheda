using System.Windows.Forms;

namespace InventoryOrder.Classes
{
    /// <summary>
    /// MessageBox موحّد باتجاه RTL لكل رسائل البرنامج.
    /// </summary>
    public static class AppMsg
    {
        private const MessageBoxOptions Rtl =
            MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign;

        public static DialogResult Show(string text)
        {
            return MessageBox.Show(text, string.Empty, MessageBoxButtons.OK,
                MessageBoxIcon.None, MessageBoxDefaultButton.Button1, Rtl);
        }

        public static DialogResult Show(string text, string caption)
        {
            return MessageBox.Show(text, caption, MessageBoxButtons.OK,
                MessageBoxIcon.None, MessageBoxDefaultButton.Button1, Rtl);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons)
        {
            return MessageBox.Show(text, caption, buttons,
                MessageBoxIcon.None, MessageBoxDefaultButton.Button1, Rtl);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return MessageBox.Show(text, caption, buttons, icon,
                MessageBoxDefaultButton.Button1, Rtl);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons,
            MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
        {
            return MessageBox.Show(text, caption, buttons, icon, defaultButton, Rtl);
        }

        public static DialogResult Show(IWin32Window owner, string text)
        {
            return MessageBox.Show(owner, text, string.Empty, MessageBoxButtons.OK,
                MessageBoxIcon.None, MessageBoxDefaultButton.Button1, Rtl);
        }

        public static DialogResult Show(IWin32Window owner, string text, string caption)
        {
            return MessageBox.Show(owner, text, caption, MessageBoxButtons.OK,
                MessageBoxIcon.None, MessageBoxDefaultButton.Button1, Rtl);
        }

        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons)
        {
            return MessageBox.Show(owner, text, caption, buttons,
                MessageBoxIcon.None, MessageBoxDefaultButton.Button1, Rtl);
        }

        public static DialogResult Show(IWin32Window owner, string text, string caption,
            MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return MessageBox.Show(owner, text, caption, buttons, icon,
                MessageBoxDefaultButton.Button1, Rtl);
        }

        public static DialogResult Show(IWin32Window owner, string text, string caption,
            MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
        {
            return MessageBox.Show(owner, text, caption, buttons, icon, defaultButton, Rtl);
        }
    }
}
