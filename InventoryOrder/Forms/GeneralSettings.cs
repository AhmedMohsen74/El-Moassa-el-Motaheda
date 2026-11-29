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
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int minQty = (int)numMinQty.Value;
                AppSettings.SetDefaultMinQty(minQty);

                DialogResult applyAll = AppMsg.Show(
                    "تم حفظ الحد الأدنى الافتراضي (" + minQty + ").\n\n" +
                    "هل تريد تطبيقه على كل المنتجات النشطة الآن؟",
                    Text,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (applyAll == DialogResult.Yes)
                {
                    AppSettings.ApplyMinQtyToAllProducts(minQty);
                    AppMsg.Show("تم تطبيق الحد الأدنى على كل المنتجات النشطة.", Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    AppMsg.Show("تم الحفظ. المنتجات الجديدة هتستخدم القيمة دي.", Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                AppMsg.Show("تعذر الحفظ:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
