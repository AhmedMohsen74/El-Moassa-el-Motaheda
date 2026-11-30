using System;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class GeneralSettings : Form
    {
        public GeneralSettings()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            KeyPreview = true;
        }

        private void GeneralSettings_Load(object sender, EventArgs e)
        {
            try
            {
                numMinQty.Value = AppSettings.GetDefaultMinQty();
            }
            catch
            {
                numMinQty.Value = 2;
            }

            try
            {
                decimal markup = AppSettings.GetSellMarkupPercent();
                if (markup < numSellMarkup.Minimum) markup = numSellMarkup.Minimum;
                if (markup > numSellMarkup.Maximum) markup = numSellMarkup.Maximum;
                numSellMarkup.Value = markup;
            }
            catch
            {
                numSellMarkup.Value = 14;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int minQty = (int)numMinQty.Value;
                decimal sellMarkup = numSellMarkup.Value;

                DialogResult choice = AppMsg.Show(this,
                    "القيم الجديدة:\n" +
                    "• الحد الأدنى: " + minQty + "\n" +
                    "• نسبة الزيادة على سعر البيع: " + sellMarkup.ToString("0.##") + " %\n\n" +
                    "اختر من الأزرار بالأسفل:",
                    Text,
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1,
                    "نعم — تطبيق على كل المنتجات",
                    "لا — حفظ الحد الأدنى فقط",
                    "إلغاء");

                if (choice == DialogResult.Cancel)
                    return;

                // الحد الأدنى يتحفظ في الحالتين (نعم / لا)
                AppSettings.SetDefaultMinQty(minQty);
                AppSettings.SetSellMarkupPercent(sellMarkup);

                if (choice == DialogResult.Yes)
                {
                    AppSettings.ApplyMinQtyToAllProducts(minQty);
                    AppMsg.Show(this,
                        "تم حفظ الإعدادات وتطبيق الحد الأدنى على كل المنتجات\n(النشطة وغير النشطة).",
                        Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    AppMsg.Show(this,
                        "تم حفظ الحد الأدنى ونسبة البيع فقط.\nلم يتم تعديل صفوف المنتجات الحالية.",
                        Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, "تعذر الحفظ:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
