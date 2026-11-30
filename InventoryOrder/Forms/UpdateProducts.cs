using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using InventoryOrder.Classes;
using System.Data.SqlClient;
namespace InventoryOrder.Forms
{
    public partial class UpdateProducts : Form
    {
        bool check = false;
        string CS = Db.CS;
        string _origPurch = "";
        string _origSell = "";
        bool _origCaptured;
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public UpdateProducts()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            // إلغاء يخرج من غير ما Validation يحبس المستخدم
            button1.CausesValidation = false;
            CancelButton = button1;
            AcceptButton = btnUpdate;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            // سعر البيع قابل للتعديل — متبقاش Locked على +14% فقط
            txtsell.ReadOnly = false;
            this.Shown += UpdateProducts_Shown;
        }

        private void UpdateProducts_Shown(object sender, EventArgs e)
        {
            // توحيد شكل الأرقام أول ما الشاشة تفتح (34.2 و 34.20 = نفس السعر)
            if (TryParseMoney(txtpurch.Text, out double purch))
                txtpurch.Text = FormatMoney(purch);
            if (TryParseMoney(txtsell.Text, out double sell))
                txtsell.Text = FormatMoney(sell);
            if (TryParseMoney(txttotal.Text, out double total))
                txttotal.Text = FormatMoney(total);
            CaptureOriginalPrices();
            if (txtname != null && txtname.CanFocus && !txtname.ReadOnly)
            {
                txtname.Focus();
                txtname.SelectAll();
            }
            else if (txtpurch != null && txtpurch.CanFocus)
            {
                txtpurch.Focus();
                txtpurch.SelectAll();
            }
        }

        private void CaptureOriginalPrices()
        {
            _origPurch = FormatMoneyText(txtpurch.Text);
            _origSell = FormatMoneyText(txtsell.Text);
            _origCaptured = true;
        }

        private static bool TryParseMoney(string text, out double value)
        {
            text = (text ?? "").Trim().Replace(',', '.');
            return double.TryParse(text, NumberStyles.Any, Inv, out value);
        }

        private static string FormatMoney(double value)
        {
            return value.ToString("0.00", Inv);
        }

        private static string FormatMoneyText(string text)
        {
            return TryParseMoney(text, out double v) ? FormatMoney(v) : (text ?? "").Trim();
        }

        private static bool MoneyChanged(string original, string current)
        {
            if (TryParseMoney(original, out double o) && TryParseMoney(current, out double c))
                return Math.Abs(o - c) > 0.0001;
            return !string.Equals((original ?? "").Trim(), (current ?? "").Trim(), StringComparison.OrdinalIgnoreCase);
        }

        #region methods
        public void checkField()
        {
            if (txtsell.Text == "" || txtID.Text == "" || txtname.Text == "" || txtpurch.Text == "" || txtQTY.Text == ""||txttotal.Text=="")
            {
                AppMsg.Show("قم بإدخال البيانات كاملة", "تعديل منتج", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            check = true;
        }

        private int CountProductFatoras(SqlConnection cn, string productId)
        {
            using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(*) FROM tblProduct
WHERE Product_id = @pid AND f_status = 1 AND pf_status = 1", cn))
            {
                cmd.Parameters.AddWithValue("@pid", productId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void ApplyPricesToAllFatoras(SqlConnection cn, SqlTransaction tran, string productId, string purch, string sell)
        {
            // يحدّث السعر فقط في كل الفواتير لنفس كود الصنف (الكميات تفضل لكل فاتورة)
            using (SqlCommand cmd = new SqlCommand(@"
UPDATE tblProduct
SET Product_PurchPrice = @purch,
    Product_SellPrice = @sell,
    product_total = CONVERT(varchar(100),
        CASE WHEN ISNUMERIC(@purch) = 1
             THEN CONVERT(float, @purch) * ISNULL(product_QTY, 0)
             ELSE 0 END)
WHERE Product_id = @pid
  AND f_status = 1
  AND pf_status = 1", cn, tran))
            {
                cmd.Parameters.AddWithValue("@purch", purch);
                cmd.Parameters.AddWithValue("@sell", sell);
                cmd.Parameters.AddWithValue("@pid", productId);
                cmd.ExecuteNonQuery();
            }
        }
        #endregion

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!_origCaptured) CaptureOriginalPrices();

            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    check = false;
                    checkField();
                    if (!check) return;

                    string productId = txtID.Text.Trim();
                    string fatId = txtFatId.Text.Trim();
                    string newPurch = FormatMoneyText(txtpurch.Text);
                    string newSell = FormatMoneyText(txtsell.Text);
                    txtpurch.Text = newPurch;
                    txtsell.Text = newSell;
                    bool priceChanged = MoneyChanged(_origPurch, newPurch) || MoneyChanged(_origSell, newSell);

                    cn.Open();
                    int fatoraCount = CountProductFatoras(cn, productId);
                    bool applyPriceToAll = false;

                    if (priceChanged && fatoraCount > 1)
                    {
                        DialogResult ans = AppMsg.Show(
                            "تنبيه مهم:\n" +
                            "هذا المنتج (كود الصنف: " + productId + ") موجود في " + fatoraCount + " فاتورة.\n\n" +
                            "لو أكدت تطبيق السعر على الكل، سعر الشراء/البيع هيتغيّر في كل الفواتير اللي فيها المنتج ده.\n\n" +
                            "هل تريد تطبيق السعر الجديد على كل الفواتير؟\n\n" +
                            "نعم = كل الفواتير\n" +
                            "لا = الفاتورة الحالية فقط (" + fatId + ")",
                            "تعديل السعر — منتج في أكثر من فاتورة",
                            MessageBoxButtons.YesNoCancel,
                            MessageBoxIcon.Warning);

                        if (ans == DialogResult.Cancel) return;

                        if (ans == DialogResult.Yes)
                        {
                            // تأكيد ثاني إجباري قبل التعديل الجماعي
                            DialogResult confirm2 = AppMsg.Show(
                                "تأكيد أخير:\n\n" +
                                "هيتغيّر السعر في " + fatoraCount + " فاتورة للمنتج " + productId + ".\n" +
                                "شراء: " + newPurch + "\n" +
                                "بيع: " + newSell + "\n\n" +
                                "متأكد إنك عايز تطبّق على الكل؟",
                                "تأكيد تطبيق السعر على كل الفواتير",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Exclamation);

                            if (confirm2 != DialogResult.Yes) return;
                            applyPriceToAll = true;
                        }
                    }

                    SqlTransaction tran = cn.BeginTransaction();
                    try
                    {
                        // تحديث صف الفاتورة الحالية (كمية + اسم + أسعار هذه الفاتورة)
                        SqlCommand cmd = new SqlCommand("Sp_UpdateProduct", cn, tran);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@fatora_id", fatId);
                        cmd.Parameters.AddWithValue("@Product_id", productId);
                        cmd.Parameters.AddWithValue("@product_Name", txtname.Text.Trim());
                        cmd.Parameters.AddWithValue("@realQTY", int.Parse(txtrealQTY.Text));
                        cmd.Parameters.AddWithValue("@product_QTY", int.Parse(txtQTY.Text));
                        cmd.Parameters.AddWithValue("@Product_PurchPrice", newPurch);
                        cmd.Parameters.AddWithValue("@Product_SellPrice", newSell);
                        cmd.Parameters.AddWithValue("@product_total", txttotal.Text.Trim());
                        cmd.Parameters.AddWithValue("@MinQty", AppSettings.GetDefaultMinQty());
                        cmd.ExecuteNonQuery();

                        if (applyPriceToAll)
                        {
                            ApplyPricesToAllFatoras(cn, tran, productId, newPurch, newSell);
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        throw;
                    }

                    string scope = applyPriceToAll
                        ? "الأسعار طُبقت على كل الفواتير (" + fatoraCount + ")"
                        : "التعديل على الفاتورة الحالية فقط";
                    AuditLog.Write("ProductUpdate", "Product", productId,
                        "فاتورة: " + fatId + " | " + scope + " | شراء: " + newPurch + " | بيع: " + newSell);

                    AppMsg.Show("تم التعديل بنجاح.\n" + scope, "تعديل منتج",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Classes.CLS_Products bs = new Classes.CLS_Products();
                    bs.loadproducts();
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    AppMsg.Show("تعذر تعديل المنتج:\n" + ex.Message, "تعديل منتج",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    cn.Close();
                }
            }
        }

        private void txtpurch_TextChanged(object sender, EventArgs e)
        {
            
        }



        private void txtQTY_Validating(object sender, CancelEventArgs e)
        {
            if (int.TryParse(txtQTY.Text, out int qty) && int.TryParse(txtrealQTY.Text, out int realQty))
            {
                if (qty > realQty)
                {
                    AppMsg.Show("الكمية المتبقية لديك في المخزن لا يمكن أن تكون أكبر من الكمية الأصلية التي قمت باضافتها في الفاتورة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = true;
                    return;
                }

                // تحديث الإجمالي فقط — منغيرش سعر البيع عشان 34.2 و 34.20 ميبانوش تعديل
                if (TryParseMoney(txtpurch.Text, out double purch))
                {
                    txtpurch.Text = FormatMoney(purch);
                    txttotal.Text = FormatMoney(purch * qty);
                    if (TryParseMoney(txtsell.Text, out double sell))
                        txtsell.Text = FormatMoney(sell);
                }
                else
                {
                    AppMsg.Show("الرجاء إدخال سعر شراء صحيح.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = true;
                }
            }
            else
            {
                AppMsg.Show("الرجاء إدخال قيم صحيحة للكمية.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
            }
        }


        private void txtpurch_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtpurch.Text) || string.IsNullOrWhiteSpace(txtQTY.Text))
                    return;

                if (!TryParseMoney(txtpurch.Text, out double purch) || !int.TryParse(txtQTY.Text, out int qty))
                {
                    AppMsg.Show("ادخل السعر والكمية بشكل صحيح", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = true;
                    return;
                }

                txtpurch.Text = FormatMoney(purch);
                txttotal.Text = FormatMoney(purch * qty);

                // متكتبش فوق سعر البيع لو العميل معدّله — اقتراح من نسبة الإعدادات فقط لو البيع فاضي
                if (string.IsNullOrWhiteSpace(txtsell.Text))
                    txtsell.Text = FormatMoney(AppSettings.SuggestSellPrice(purch));
            }
            catch
            {
                AppMsg.Show("ادخل السعر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtQTY_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AutoValidate = AutoValidate.Disable;
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtID_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void txtQTY_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtpurch_KeyPress(object sender, KeyPressEventArgs e)
        {
            // only allow digit number
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
            // only allow one decimal 
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }


        private void txtrealQTY_Validating(object sender, CancelEventArgs e)
        {
            // نحاول نحول النصوص في حقل كمية البيع (txtQTY) والكمية الأصلية (txtrealQTY) لأعداد صحيحة
            if (int.TryParse(txtQTY.Text, out int qty) && int.TryParse(txtrealQTY.Text, out int realQty))
            {
                // نتحقق هل الكمية الأصلية في المخزن أقل من كمية البيع
                if (realQty < qty)
                {
                    // لو الكمية الأصلية أقل من كمية البيع، نعرض رسالة خطأ توضح أن هذا غير مسموح
                    AppMsg.Show("الكمية الأصلية لا يمكن أن تكون أقل من الكمية المتبقية في المخزن.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    // نمنع المستخدم من الخروج من حقل الكمية الأصلية حتى يصحح الخطأ
                    e.Cancel = true;
                }
            }
            else
            {
                // لو لم نستطع تحويل النصوص لأعداد صحيحة (أي أن الإدخال غير صالح)
                AppMsg.Show("الرجاء إدخال قيم صحيحة للكمية.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // نمنع المستخدم من الخروج من الحقل حتى يدخل قيم صحيحة
                e.Cancel = true;
            }
        }


        private void txtrealQTY_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
