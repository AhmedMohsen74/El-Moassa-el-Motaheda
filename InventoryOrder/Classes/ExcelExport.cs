using System;
using System.Text.RegularExpressions;

namespace InventoryOrder.Classes
{
    /// <summary>
    /// تنسيق موحّد لخلايا الإكسيل (RTL يُضبط في كل شاشة تصدير).
    /// </summary>
    public static class ExcelExport
    {
        // ض لوحدها فقط → # | ض جوه كلمة (زي أضيف) تتساب
        private static readonly Regex StandaloneDad =
            new Regex(@"(?<![\p{L}])ض(?![\p{L}])", RegexOptions.Compiled);

        public static string Text(object value)
        {
            if (value == null || value == DBNull.Value) return "";
            string text = Convert.ToString(value) ?? "";
            return StandaloneDad.Replace(text, "#");
        }
    }
}
