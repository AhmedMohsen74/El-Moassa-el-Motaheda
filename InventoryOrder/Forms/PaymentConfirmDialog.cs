using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    /// <summary>
    /// Business payment confirmation: invoice discount, amount paid,
    /// deferred balance, payment method and optional sale notes.
    /// </summary>
    public partial class PaymentConfirmDialog : Form
    {
        public decimal SubtotalAmount { get; private set; }
        public decimal DiscountAmount { get; private set; }
        public decimal DiscountPercent { get; private set; }
        public bool DiscountIsPercent { get; private set; }
        public decimal TotalAmount { get; private set; }
        public decimal PaidAmount { get; private set; }
        public decimal RemainingAmount { get; private set; }
        public string PaymentMethod { get; private set; }
        public string SaleNotes { get; private set; }

        private readonly bool _printReceipt;
        private bool _discountIsPercent;
        private bool _updatingDiscount;
        private bool _updatingPaid;
        private bool _paidEdited;

        public PaymentConfirmDialog(decimal subtotal, bool printReceipt)
        {
            SubtotalAmount = subtotal < 0 ? 0 : subtotal;
            _printReceipt = printReceipt;

            InitializeComponent();
            cmbDiscountMode.SelectedIndex = 1;
            Text = printReceipt ? "تأكيد البيع وطباعة الريسيت" : "تأكيد البيع";
            lblSubtotal.Text = FormatMoney(SubtotalAmount);
            txtPaid.Text = FormatMoney(SubtotalAmount).Replace(" ج.م", "");
            _paidEdited = false;
            Recalc();
        }

        private void MoneyField_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',')
                e.Handled = true;
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            if (!_updatingDiscount)
                Recalc();
        }

        private void txtPaid_TextChanged(object sender, EventArgs e)
        {
            if (!_updatingPaid)
                _paidEdited = true;
            Recalc();
        }

        private void cmbMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMethod.SelectedIndex == 2)
            {
                _paidEdited = true;
                _updatingPaid = true;
                txtPaid.Text = "0.00";
                _updatingPaid = false;
            }
            Recalc();
        }

        private void cmbDiscountMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool newIsPercent = cmbDiscountMode.SelectedIndex == 1;
            if (newIsPercent == _discountIsPercent)
                return;

            decimal raw = ParseMoney(txtDiscount.Text);
            if (raw < 0) raw = 0;

            decimal converted;
            if (newIsPercent)
                converted = SubtotalAmount <= 0 ? 0 : raw / SubtotalAmount * 100m;
            else
                converted = SubtotalAmount * raw / 100m;

            _discountIsPercent = newIsPercent;
            lblDiscountCaption.Text = newIsPercent ? "الخصم (نسبة %):" : "الخصم (مبلغ):";

            _updatingDiscount = true;
            txtDiscount.Text = converted.ToString("0.00");
            _updatingDiscount = false;
            Recalc();
        }

        private static decimal ParseMoney(string text)
        {
            decimal value;
            if (decimal.TryParse((text ?? "").Trim().Replace(',', '.'),
                NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                return value < 0 ? 0 : value;
            return -1;
        }

        private bool TryReadDiscount(out decimal percent, out decimal amount)
        {
            percent = 0m;
            amount = 0m;
            decimal raw = ParseMoney(txtDiscount.Text);
            if (raw < 0)
                return false;

            if (_discountIsPercent)
            {
                percent = Math.Round(raw, 2);
                amount = Math.Round(SubtotalAmount * percent / 100m, 2);
            }
            else
            {
                amount = Math.Round(raw, 2);
                percent = SubtotalAmount <= 0 ? 0 : Math.Round(amount / SubtotalAmount * 100m, 2);
            }

            return true;
        }

        private void Recalc()
        {
            decimal percent;
            decimal discountAmount;
            if (!TryReadDiscount(out percent, out discountAmount))
            {
                discountAmount = 0m;
            }
            if (discountAmount > SubtotalAmount)
                discountAmount = SubtotalAmount;

            decimal total = SubtotalAmount - discountAmount;
            if (total < 0) total = 0;

            if (!_paidEdited)
            {
                _updatingPaid = true;
                txtPaid.Text = total.ToString("0.00");
                _updatingPaid = false;
            }

            decimal paid = ParseMoney(txtPaid.Text);
            if (paid < 0) paid = 0;
            if (paid > total) paid = total;

            decimal remaining = total - paid;
            if (remaining < 0) remaining = 0;

            lblTotal.Text = FormatMoney(total);
            lblRemaining.Text = FormatMoney(remaining);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            decimal percent;
            decimal discount;
            if (!TryReadDiscount(out percent, out discount))
            {
                AppMsg.Show(this, "أدخل أرقامًا صحيحة للخصم والمبلغ المدفوع.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal paid = ParseMoney(txtPaid.Text);
            if (paid < 0)
            {
                AppMsg.Show(this, "أدخل أرقامًا صحيحة للخصم والمبلغ المدفوع.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_discountIsPercent && percent > 100m)
            {
                AppMsg.Show(this, "نسبة الخصم لا يمكن أن تكون أكبر من 100٪.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiscount.Focus();
                txtDiscount.SelectAll();
                return;
            }

            if (!_discountIsPercent && discount > SubtotalAmount)
            {
                AppMsg.Show(this, "الخصم لا يمكن أن يكون أكبر من الإجمالي.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiscount.Focus();
                txtDiscount.SelectAll();
                return;
            }

            decimal total = Math.Round(SubtotalAmount - discount, 2);
            if (paid > total)
            {
                AppMsg.Show(this, "المبلغ المدفوع لا يمكن أن يكون أكبر من الإجمالي بعد الخصم.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPaid.Focus();
                txtPaid.SelectAll();
                return;
            }

            DiscountAmount = Math.Round(discount, 2);
            DiscountPercent = _discountIsPercent ? percent : 0m;
            DiscountIsPercent = _discountIsPercent;
            TotalAmount = total;
            PaidAmount = Math.Round(paid, 2);
            RemainingAmount = Math.Round(total - paid, 2);
            PaymentMethod = cmbMethod.Text;
            SaleNotes = txtNotes.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }

        private static string FormatMoney(decimal value)
        {
            return value.ToString("#,##0.00", CultureInfo.InvariantCulture) + " ج.م";
        }
    }
}
