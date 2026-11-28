using System.Drawing;
using System.Windows.Forms;

namespace InventoryOrder.Classes
{
    /// <summary>
    /// ألوان المينيو: عند الهوفر الخلفية زرقاء والنص أبيض عشان يبان.
    /// </summary>
    public sealed class MenuStripTheme : ProfessionalColorTable
    {
        private static readonly Color Bar = Color.FromArgb(43, 72, 101);
        private static readonly Color Hover = Color.FromArgb(70, 110, 155);
        private static readonly Color Pressed = Color.FromArgb(32, 55, 80);

        public override Color MenuStripGradientBegin => Bar;
        public override Color MenuStripGradientEnd => Bar;

        public override Color MenuItemSelected => Hover;
        public override Color MenuItemSelectedGradientBegin => Hover;
        public override Color MenuItemSelectedGradientEnd => Hover;
        public override Color MenuItemBorder => Hover;

        public override Color MenuItemPressedGradientBegin => Pressed;
        public override Color MenuItemPressedGradientMiddle => Pressed;
        public override Color MenuItemPressedGradientEnd => Pressed;

        public override Color ToolStripDropDownBackground => Color.White;
        public override Color ImageMarginGradientBegin => Color.White;
        public override Color ImageMarginGradientMiddle => Color.White;
        public override Color ImageMarginGradientEnd => Color.White;
        public override Color SeparatorDark => Color.FromArgb(200, 210, 220);
        public override Color SeparatorLight => Color.White;
    }

    public sealed class MenuStripRenderer : ToolStripProfessionalRenderer
    {
        public MenuStripRenderer() : base(new MenuStripTheme())
        {
            RoundedEdges = false;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            bool onMenuBar = e.ToolStrip is MenuStrip;
            bool highlight = e.Item.Selected || e.Item.Pressed;

            if (onMenuBar)
            {
                // شريط المينيو: نص أبيض دائمًا (عادي أو هوفر)
                e.TextColor = Color.White;
            }
            else if (highlight)
            {
                // عنصر داخل الدروب داون وهو محدد: أبيض على أزرق
                e.TextColor = Color.White;
            }
            else
            {
                e.TextColor = Color.FromArgb(30, 40, 50);
            }

            base.OnRenderItemText(e);
        }
    }
}
