using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    /// <summary>
    /// End-of-day close: compares system cash and totals with the actual cash
    /// counted by the operator and saves the result in tblDailyClose.
    /// </summary>
    public partial class DailyCloseForm : Form
    {
        public DailyCloseForm()
        {
            InitializeComponent();
            KeyPreview = true;
        }

        private void DailyCloseForm_Load(object sender, EventArgs e)
        {
            Calculate(false);
        }

        private void DailyCloseForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            Calculate(true);
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            using (DailyCloseHelpForm help = new DailyCloseHelpForm())
            {
                help.ShowDialog(this);
            }
        }

        private void txtActualCash_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',')
                e.Handled = true;
        }

        private void txtActualCash_TextChanged(object sender, EventArgs e)
        {
            UpdateDifference();
        }

        private decimal GetMoney(string source, decimal fallback)
        {
            decimal value;
            return decimal.TryParse(source, NumberStyles.Any, CultureInfo.InvariantCulture, out value)
                ? value
                : fallback;
        }

        private static decimal ReadMoney(SqlCommand cmd, SqlConnection cn)
        {
            object value = cmd.ExecuteScalar();
            return value == null || value == DBNull.Value ? 0m : Convert.ToDecimal(value);
        }

        private void Calculate(bool showErrors)
        {
            try
            {
                BusinessSchema.Ensure();
                DateTime date = dtDate.Value.Date;
                decimal salesTotal = 0m;
                decimal cashPaid = 0m;
                decimal transferPaid = 0m;
                decimal deferred = 0m;
                decimal expenses = 0m;

                using (SqlConnection cn = new SqlConnection(Db.CS))
                {
                    cn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT ISNULL(SUM(TotalAmount),0) FROM dbo.tblSale WHERE CONVERT(date, SaleDate) = @date", cn))
                    {
                        cmd.Parameters.AddWithValue("@date", date);
                        salesTotal = ReadMoney(cmd, cn);
                    }
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT ISNULL(SUM(PaidAmount),0) FROM dbo.tblSale WHERE CONVERT(date, SaleDate) = @date AND PaymentMethod = N'نقدًا'", cn))
                    {
                        cmd.Parameters.AddWithValue("@date", date);
                        cashPaid = ReadMoney(cmd, cn);
                    }
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT ISNULL(SUM(PaidAmount),0) FROM dbo.tblSale WHERE CONVERT(date, SaleDate) = @date AND PaymentMethod = N'تحويل'", cn))
                    {
                        cmd.Parameters.AddWithValue("@date", date);
                        transferPaid = ReadMoney(cmd, cn);
                    }
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT ISNULL(SUM(RemainingAmount),0) FROM dbo.tblSale WHERE CONVERT(date, SaleDate) = @date AND RemainingAmount > 0", cn))
                    {
                        cmd.Parameters.AddWithValue("@date", date);
                        deferred = ReadMoney(cmd, cn);
                    }
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT ISNULL(SUM(Expense_Price),0) FROM dbo.tblExpenses WHERE Expense_Date = @date", cn))
                    {
                        cmd.Parameters.AddWithValue("@date", date);
                        expenses = ReadMoney(cmd, cn);
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT ActualCash, Notes FROM dbo.tblDailyClose WHERE Close_Date = @date", cn))
                    {
                        cmd.Parameters.AddWithValue("@date", date);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtActualCash.Text = Convert.ToDecimal(dr[0]).ToString("0.00");
                                txtNotes.Text = Convert.ToString(dr[1]);
                            }
                        }
                    }
                }

                decimal net = salesTotal - expenses;
                lblSales.Text = "إجمالي البيع: " + FormatMoney(salesTotal);
                lblExpenses.Text = "المصروفات: " + FormatMoney(expenses);
                lblCashPaid.Text = "المدفوع نقدًا: " + FormatMoney(cashPaid);
                lblTransferPaid.Text = "المدفوع تحويل: " + FormatMoney(transferPaid);
                lblDeferred.Text = "الآجل المتبقي: " + FormatMoney(deferred);
                lblNet.Text = "الصافي بعد المصروفات: " + FormatMoney(net);
                UpdateDifference();
            }
            catch (Exception ex)
            {
                if (showErrors)
                {
                    AppMsg.Show(this, "تعذر حساب القفل اليومي:\n" + ex.Message, Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateDifference()
        {
            try
            {
                decimal cashPaid = GetMoney(lblCashPaid.Text.Replace("المدفوع نقدًا: ", "").Replace(" ج.م", ""), 0m);
                decimal actual = string.IsNullOrWhiteSpace(txtActualCash.Text)
                    ? 0m
                    : decimal.Parse(txtActualCash.Text.Trim().Replace(',', '.'), CultureInfo.InvariantCulture);
                decimal difference = actual - cashPaid;
                lblDifference.Text = "فرق الجرد: " + FormatMoney(difference);
            }
            catch
            {
                lblDifference.Text = "فرق الجرد: —";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                BusinessSchema.Ensure();
                decimal actual;
                if (!decimal.TryParse(txtActualCash.Text.Trim().Replace(',', '.'),
                        NumberStyles.Any, CultureInfo.InvariantCulture, out actual))
                {
                    AppMsg.Show(this, "أدخل النقد الفعلي رقمًا صحيحًا.", Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtActualCash.Focus();
                    return;
                }

                string notes = txtNotes.Text.Trim();
                Calculate(false);
                DateTime date = dtDate.Value.Date;
                decimal salesTotal = GetMoney(lblSales.Text.Replace("إجمالي البيع: ", "").Replace(" ج.م", ""), 0m);
                decimal expenses = GetMoney(lblExpenses.Text.Replace("المصروفات: ", "").Replace(" ج.م", ""), 0m);
                decimal cashPaid = GetMoney(lblCashPaid.Text.Replace("المدفوع نقدًا: ", "").Replace(" ج.م", ""), 0m);
                decimal transferPaid = GetMoney(lblTransferPaid.Text.Replace("المدفوع تحويل: ", "").Replace(" ج.م", ""), 0m);
                decimal deferred = GetMoney(lblDeferred.Text.Replace("الآجل المتبقي: ", "").Replace(" ج.م", ""), 0m);
                decimal net = GetMoney(lblNet.Text.Replace("الصافي بعد المصروفات: ", "").Replace(" ج.م", ""), 0m);
                decimal difference = actual - cashPaid;

                using (SqlConnection cn = new SqlConnection(Db.CS))
                using (SqlCommand cmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM dbo.tblDailyClose WHERE Close_Date = @date)
    UPDATE dbo.tblDailyClose
    SET SalesTotal = @sales,
        ExpensesTotal = @expenses,
        CashPaid = @cashPaid,
        TransferPaid = @transferPaid,
        DeferredTotal = @deferred,
        NetAfterExpenses = @net,
        ActualCash = @actual,
        Difference = @difference,
        Notes = @notes,
        CreatedBy = @user
    WHERE Close_Date = @date;
ELSE
    INSERT INTO dbo.tblDailyClose
    (
        Close_Date, SalesTotal, ExpensesTotal, CashPaid, TransferPaid,
        DeferredTotal, NetAfterExpenses, ActualCash, Difference, Notes, CreatedBy
    )
    VALUES
    (
        @date, @sales, @expenses, @cashPaid, @transferPaid,
        @deferred, @net, @actual, @difference, @notes, @user
    );", cn))
                {
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@sales", salesTotal);
                    cmd.Parameters.AddWithValue("@expenses", expenses);
                    cmd.Parameters.AddWithValue("@cashPaid", cashPaid);
                    cmd.Parameters.AddWithValue("@transferPaid", transferPaid);
                    cmd.Parameters.AddWithValue("@deferred", deferred);
                    cmd.Parameters.AddWithValue("@net", net);
                    cmd.Parameters.AddWithValue("@actual", actual);
                    cmd.Parameters.AddWithValue("@difference", difference);
                    cmd.Parameters.AddWithValue("@notes",
                        string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes);
                    cmd.Parameters.AddWithValue("@user",
                        string.IsNullOrWhiteSpace(Login.empname) ? (object)DBNull.Value : Login.empname.Trim());
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                AuditLog.Write("DailyCloseSave", "DailyClose", date.ToString("yyyy-MM-dd"),
                    "البيع: " + salesTotal.ToString("0.00") +
                    " | الصافي: " + net.ToString("0.00") +
                    " | الفرق: " + difference.ToString("0.00"));
                AppMsg.Show(this, "تم حفظ القفل اليومي بنجاح.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, "تعذر حفظ القفل اليومي:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            await ButtonLoader.RunAsync(btnExport, ExportToExcel, "جاري التصدير...");
        }

        private void ExportToExcel()
        {
            try
            {
                Microsoft.Office.Interop.Excel.Application app =
                    new Microsoft.Office.Interop.Excel.Application();
                app.Workbooks.Add(Type.Missing);
                Microsoft.Office.Interop.Excel.Worksheet sheet =
                    (Microsoft.Office.Interop.Excel.Worksheet)app.ActiveSheet;
                sheet.DisplayRightToLeft = true;
                sheet.Name = "القفل اليومي";

                string[,] rows = new string[,]
                {
                    { "التاريخ", dtDate.Value.ToString("yyyy-MM-dd") },
                    { "إجمالي البيع", lblSales.Text.Replace("إجمالي البيع: ", "") },
                    { "المصروفات", lblExpenses.Text.Replace("المصروفات: ", "") },
                    { "المدفوع نقدًا", lblCashPaid.Text.Replace("المدفوع نقدًا: ", "") },
                    { "المدفوع تحويل", lblTransferPaid.Text.Replace("المدفوع تحويل: ", "") },
                    { "الآجل المتبقي", lblDeferred.Text.Replace("الآجل المتبقي: ", "") },
                    { "الصافي", lblNet.Text.Replace("الصافي بعد المصروفات: ", "") },
                    { "النقد الفعلي", txtActualCash.Text },
                    { "فرق الجرد", lblDifference.Text.Replace("فرق الجرد: ", "") },
                    { "ملاحظات", txtNotes.Text }
                };

                for (int r = 0; r < rows.GetLength(0); r++)
                {
                    app.Cells[r + 1, 1] = ExcelExport.Text(rows[r, 0]);
                    app.Cells[r + 1, 2] = ExcelExport.Text(rows[r, 1]);
                }

                app.Columns.AutoFit();
                app.Visible = true;
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, "تعذر التصدير إلى Excel:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string FormatMoney(decimal value)
        {
            return value.ToString("#,##0.00", CultureInfo.InvariantCulture) + " ج.م";
        }
    }
}
