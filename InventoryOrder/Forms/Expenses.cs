using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class Expenses : Form
    {
        string CS = Db.CS;
        string title = "المصروفات";

        public Expenses() : this(1)
        {
        }

        private bool _suspendDateReload;
        private int? _editingExpenseId;

        public Expenses(int tabIndex)
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            CancelButton = btnClose;
            KeyPreview = true;
            EnsureExpensesTable();
            ApplyExcelIcons();
            _suspendDateReload = true;
            dtAddDate.Value = DateTime.Today;
            dtSearchDate.Value = DateTime.Today;
            dtFrom.Value = DateTime.Today;
            dtTo.Value = DateTime.Today;
            _suspendDateReload = false;

            btnShowAll.Text = "عرض الكل";
            UpdateAcceptButton();

            txtName.KeyDown += AddFields_KeyDown;
            txtPrice.KeyDown += AddFields_KeyDown;
            dtSearchDate.ValueChanged += (s, e) =>
            {
                if (_suspendDateReload || tabExpenses.SelectedIndex != 1) return;
                LoadExpensesByDate(dtSearchDate.Value.Date, dgvSearch, lblSearchTotal);
            };
            dtFrom.ValueChanged += RangeDate_ValueChanged;
            dtTo.ValueChanged += RangeDate_ValueChanged;
            tabExpenses.SelectedIndexChanged -= tabExpenses_SelectedIndexChanged;
            tabExpenses.SelectedIndexChanged += tabExpenses_SelectedIndexChanged;

            if (tabIndex < 0 || tabIndex > 2)
                tabIndex = 1;

            tabExpenses.SelectedIndex = tabIndex;

            // الديفولت: مصروفات اليوم — «عرض الكل» بيجيب كل الأيام
            if (tabIndex == 1)
                LoadExpensesByDate(DateTime.Today, dgvSearch, lblSearchTotal);
            else if (tabIndex == 2)
                LoadExpensesByRange(dtFrom.Value.Date, dtTo.Value.Date, dgvSum, lblSumTotal);
        }

        private void btnCancelEdit_Click(object sender, EventArgs e)
        {
            ResetEditMode();
            txtName.Focus();
        }

        private void AddFields_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                btnAdd_Click(sender, e);
            }
        }

        private void RangeDate_ValueChanged(object sender, EventArgs e)
        {
            if (_suspendDateReload || tabExpenses.SelectedIndex != 2) return;
            if (dtFrom.Value.Date > dtTo.Value.Date) return;
            LoadExpensesByRange(dtFrom.Value.Date, dtTo.Value.Date, dgvSum, lblSumTotal);
        }

        private void UpdateAcceptButton()
        {
            AcceptButton = tabExpenses.SelectedIndex == 0 ? btnAdd : null;
        }

        private void ApplyExcelIcons()
        {
            try
            {
                string iconPath = Path.Combine(Application.StartupPath, "images", "excel_icon.png");
                if (!File.Exists(iconPath))
                    iconPath = Path.Combine(Application.StartupPath, "excel_icon.png");
                if (!File.Exists(iconPath))
                    return;

                Image icon = Image.FromFile(iconPath);
                Image sized = new Bitmap(icon, new Size(40, 40));
                btnExportSearch.Image = sized;
                btnExportSearch.ImageAlign = ContentAlignment.MiddleCenter;
                btnExportSearch.Text = "";
                btnExportSearch.TextImageRelation = TextImageRelation.Overlay;

                btnExportSum.Image = sized;
                btnExportSum.ImageAlign = ContentAlignment.MiddleCenter;
                btnExportSum.Text = "";
                btnExportSum.TextImageRelation = TextImageRelation.Overlay;
            }
            catch
            {
                // لو الأيقونة مش موجودة يفضل الزر شغال بدون صورة
            }
        }

        private void EnsureExpensesTable()
        {
            string sql = @"
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tblExpenses]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[tblExpenses]
    (
        [Expense_id] INT IDENTITY(1,1) PRIMARY KEY,
        [Expense_Name] NVARCHAR(200) NOT NULL,
        [Expense_Price] DECIMAL(18, 2) NOT NULL,
        [Expense_Date] DATE NOT NULL DEFAULT (CONVERT(date, GETDATE())),
        [Expense_Notes] NVARCHAR(500) NULL,
        [AddedBy] NVARCHAR(100) NULL
    )
END

IF COL_LENGTH('dbo.tblExpenses', 'Expense_Notes') IS NULL
    ALTER TABLE dbo.tblExpenses ADD Expense_Notes NVARCHAR(500) NULL;

IF COL_LENGTH('dbo.tblExpenses', 'AddedBy') IS NULL
    ALTER TABLE dbo.tblExpenses ADD AddedBy NVARCHAR(100) NULL;

IF COL_LENGTH('dbo.tblExpenses', 'Expense_Category') IS NULL
    ALTER TABLE dbo.tblExpenses ADD Expense_Category NVARCHAR(100) NULL;

UPDATE tblExpenses
SET Expense_Category = N'عام'
WHERE Expense_Category IS NULL OR LTRIM(RTRIM(Expense_Category)) = '';
";
            try
            {
                using (SqlConnection cn = new SqlConnection(CS))
                {
                    cn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                AppMsg.Show("تعذر تجهيز جدول المصروفات: " + ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                AppMsg.Show("من فضلك أدخل اسم المصروف", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            decimal price;
            string priceText = txtPrice.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out price) || price <= 0)
            {
                AppMsg.Show("من فضلك أدخل مبلغًا صحيحًا أكبر من صفر", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return;
            }

            string addedBy = string.IsNullOrWhiteSpace(Login.empname) ? Environment.UserName : Login.empname.Trim();
            string notes = txtNotes.Text.Trim();
            string category = cmbCategory == null ? "عام" : cmbCategory.Text.Trim();
            if (string.IsNullOrWhiteSpace(category))
                category = "عام";
            bool isEdit = _editingExpenseId.HasValue;
            int editingId = _editingExpenseId ?? 0;

            try
            {
                using (SqlConnection cn = new SqlConnection(CS))
                {
                    string query = isEdit
                        ? @"UPDATE tblExpenses
                            SET Expense_Name = @name,
                                Expense_Price = @price,
                                Expense_Date = @date,
                                Expense_Notes = @notes,
                                Expense_Category = @category
                            WHERE Expense_id = @id"
                        : @"INSERT INTO tblExpenses (Expense_Name, Expense_Price, Expense_Date, Expense_Notes, AddedBy, Expense_Category)
                            VALUES (@name, @price, @date, @notes, @addedBy, @category)";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@date", dtAddDate.Value.Date);
                        cmd.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);
                        cmd.Parameters.AddWithValue("@category", category);
                        if (isEdit)
                            cmd.Parameters.AddWithValue("@id", editingId);
                        else
                            cmd.Parameters.AddWithValue("@addedBy", addedBy);
                        cn.Open();
                        int affected = cmd.ExecuteNonQuery();
                        if (isEdit && affected <= 0)
                            throw new InvalidOperationException("المصروف لم يعد موجودًا في قاعدة البيانات.");
                    }
                }

                Classes.AuditLog.Write(
                    isEdit ? "ExpenseUpdate" : "ExpenseAdd",
                    "Expenses",
                    isEdit ? editingId.ToString() : txtName.Text.Trim(),
                    "الاسم: " + txtName.Text.Trim() +
                    " | الفئة: " + category +
                    " | السعر: " + price.ToString("0.00") +
                    " | التاريخ: " + dtAddDate.Value.ToString("yyyy-MM-dd"));

                AppMsg.Show(isEdit ? "تم تحديث المصروف بنجاح" : "تمت إضافة المصروف بنجاح",
                    title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtName.Clear();
                txtPrice.Clear();
                txtNotes.Clear();
                dtAddDate.Value = DateTime.Today;
                ResetEditMode();
                txtName.Focus();

                tabExpenses.SelectedIndex = 1;
                if (isEdit)
                {
                    LoadAllExpenses();
                }
                else
                {
                    // تحديث جدول البحث بمصروفات اليوم (الديفولت)
                    LoadExpensesByDate(DateTime.Today, dgvSearch, lblSearchTotal);
                    dtSearchDate.Value = DateTime.Today;
                }
            }
            catch (Exception ex)
            {
                AppMsg.Show(ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearAdd_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtPrice.Clear();
            txtNotes.Clear();
            if (cmbCategory != null)
                cmbCategory.SelectedIndex = 0;
            dtAddDate.Value = DateTime.Today;
            ResetEditMode();
            txtName.Focus();
        }

        private void ResetEditMode()
        {
            _editingExpenseId = null;
            btnAdd.Text = "حفظ";
            if (btnCancelEdit != null)
                btnCancelEdit.Visible = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadExpensesByDate(dtSearchDate.Value.Date, dgvSearch, lblSearchTotal);
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            LoadAllExpenses();
        }

        private void btnSumSearch_Click(object sender, EventArgs e)
        {
            if (dtFrom.Value.Date > dtTo.Value.Date)
            {
                AppMsg.Show("تاريخ البداية يجب أن يكون قبل أو يساوي تاريخ النهاية", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadExpensesByRange(dtFrom.Value.Date, dtTo.Value.Date, dgvSum, lblSumTotal);
        }

        private void LoadAllExpenses()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(CS))
                {
                    string query = @"SELECT Expense_id, Expense_Name,
                                            ISNULL(Expense_Category, N'عام') AS Expense_Category,
                                            Expense_Price, Expense_Date,
                                            ISNULL(Expense_Notes, '') AS Expense_Notes,
                                            ISNULL(AddedBy, '') AS AddedBy
                                     FROM tblExpenses
                                     ORDER BY Expense_Date DESC, Expense_id DESC";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cn.Open();
                        FillGrid(cmd, dgvSearch, lblSearchTotal);
                    }
                }
            }
            catch (Exception ex)
            {
                AppMsg.Show(ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadExpensesByDate(DateTime date, DataGridView dgv, Label lblTotal)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(CS))
                {
                    string query = @"SELECT Expense_id, Expense_Name,
                                            ISNULL(Expense_Category, N'عام') AS Expense_Category,
                                            Expense_Price, Expense_Date,
                                            ISNULL(Expense_Notes, '') AS Expense_Notes,
                                            ISNULL(AddedBy, '') AS AddedBy
                                     FROM tblExpenses
                                     WHERE CONVERT(date, Expense_Date) = @date
                                     ORDER BY Expense_id DESC";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@date", date);
                        cn.Open();
                        FillGrid(cmd, dgv, lblTotal);
                    }
                }
            }
            catch (Exception ex)
            {
                AppMsg.Show(ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadExpensesByRange(DateTime from, DateTime to, DataGridView dgv, Label lblTotal)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(CS))
                {
                    string query = @"SELECT Expense_id, Expense_Name,
                                            ISNULL(Expense_Category, N'عام') AS Expense_Category,
                                            Expense_Price, Expense_Date,
                                            ISNULL(Expense_Notes, '') AS Expense_Notes,
                                            ISNULL(AddedBy, '') AS AddedBy
                                     FROM tblExpenses
                                     WHERE CONVERT(date, Expense_Date) BETWEEN @from AND @to
                                     ORDER BY Expense_Date DESC, Expense_id DESC";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@from", from);
                        cmd.Parameters.AddWithValue("@to", to);
                        cn.Open();
                        FillGrid(cmd, dgv, lblTotal);
                    }
                }
            }
            catch (Exception ex)
            {
                AppMsg.Show(ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillGrid(SqlCommand cmd, DataGridView dgv, Label lblTotal)
        {
            dgv.Rows.Clear();
            decimal total = 0;
            int i = 0;
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    i++;
                    decimal price = Convert.ToDecimal(dr["Expense_Price"]);
                    total += price;
                    DateTime date = Convert.ToDateTime(dr["Expense_Date"]);
                    string category = Convert.ToString(dr["Expense_Category"]);
                    if (string.IsNullOrWhiteSpace(category))
                        category = "عام";
                    dgv.Rows.Add(
                        i,
                        dr["Expense_id"].ToString(),
                        dr["Expense_Name"].ToString(),
                        category,
                        FormatMoney(price),
                        date.ToString("dd/MM/yyyy"),
                        dr["Expense_Notes"].ToString(),
                        dr["AddedBy"].ToString());
                }
            }
            lblTotal.Text = FormatMoney(total);
            Label countLabel = dgv == dgvSearch ? lblSearchCount : lblSumCount;
            if (countLabel != null)
                countLabel.Text = i == 0 ? "لا توجد مصروفات" : ("عدد: " + i);

            Button exportBtn = dgv == dgvSearch ? btnExportSearch : btnExportSum;
            if (exportBtn != null)
                exportBtn.Enabled = i > 0;
        }

        private static string FormatMoney(decimal value)
        {
            // نقطة للفاصل العشري + فاصلة للآلاف عشان مفيش لبس مع الـ 340 ألف
            return value.ToString("#,##0.00", CultureInfo.InvariantCulture) + " ج.م";
        }

        private async void btnExportSearch_Click(object sender, EventArgs e)
        {
            await ExportToExcelAsync(btnExportSearch, dgvSearch, "مصروفات_بحث");
        }

        private async void btnExportSum_Click(object sender, EventArgs e)
        {
            await ExportToExcelAsync(btnExportSum, dgvSum,
                "مصروفات_" + dtFrom.Value.ToString("yyyyMMdd") + "_" + dtTo.Value.ToString("yyyyMMdd"));
        }

        private async Task ExportToExcelAsync(Control button, DataGridView dgv, string sheetHint)
        {
            if (dgv.Rows.Count == 0)
            {
                AppMsg.Show("لا توجد بيانات للتصدير", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ButtonLoader.RunAsync(button, () => ExportToExcel(dgv, sheetHint), "جاري التصدير...");
        }

        private void ExportToExcel(DataGridView dgv, string sheetHint)
        {
            try
            {
                Microsoft.Office.Interop.Excel.Application XcelApp = new Microsoft.Office.Interop.Excel.Application();
                XcelApp.Application.Workbooks.Add(Type.Missing);
                ((Microsoft.Office.Interop.Excel.Worksheet)XcelApp.ActiveSheet).DisplayRightToLeft = true;
                ((Microsoft.Office.Interop.Excel.Worksheet)XcelApp.ActiveSheet).Name = "المصروفات";

                List<int> cols = new List<int>();
                for (int c = 0; c < dgv.Columns.Count; c++)
                {
                    if (dgv.Columns[c].Visible)
                        cols.Add(c);
                }

                for (int i = 0; i < cols.Count; i++)
                {
                    //يعني لو غيّرت اسم العمود في الـ Designer، هيتغيّر في الإكسيل أوتوماتيك.
                    XcelApp.Cells[1, i + 1] = ExcelExport.Text(dgv.Columns[cols[i]].HeaderText);
                }

                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    for (int j = 0; j < cols.Count; j++)
                    {
                        XcelApp.Cells[i + 2, j + 1] = ExcelExport.Text(dgv.Rows[i].Cells[cols[j]].Value);
                    }
                }

                int totalRow = dgv.Rows.Count + 2;
                XcelApp.Cells[totalRow, 1] = ExcelExport.Text("الإجمالي");
                if (dgv == dgvSearch)
                    XcelApp.Cells[totalRow, 5] = ExcelExport.Text(lblSearchTotal.Text);
                else
                    XcelApp.Cells[totalRow, 5] = ExcelExport.Text(lblSumTotal.Text);

                XcelApp.Columns.AutoFit();
                XcelApp.Visible = true;
            }
            catch (Exception ex)
            {
                AppMsg.Show("تعذر التصدير إلى Excel. تأكد من تثبيت Microsoft Excel.\n" + ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvExpenses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            if (dgv == null || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string colName = dgv.Columns[e.ColumnIndex].Name;
            bool isEdit = colName == "colSearchEdit" || colName == "colSumEdit";
            bool isDelete = colName == "colSearchDelete" || colName == "colSumDelete";
            if (!isEdit && !isDelete)
                return;

            string expenseId = Convert.ToString(dgv.Rows[e.RowIndex].Cells[
                dgv == dgvSearch ? "colSearchId" : "colSumId"].Value);
            if (isEdit)
            {
                StartEditExpense(expenseId);
                return;
            }
            string expenseName = Convert.ToString(dgv.Rows[e.RowIndex].Cells[
                dgv == dgvSearch ? "colSearchName" : "colSumName"].Value);
            string expensePrice = Convert.ToString(dgv.Rows[e.RowIndex].Cells[
                dgv == dgvSearch ? "colSearchPrice" : "colSumPrice"].Value);

            if (string.IsNullOrWhiteSpace(expenseId))
            {
                AppMsg.Show(this, "تعذر تحديد المصروف", title,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AppMsg.Show(this,
                    "هل تريد حذف المصروف؟\n" + (expenseName ?? "") + "\n" + (expensePrice ?? ""),
                    title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection cn = new SqlConnection(CS))
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM tblExpenses WHERE Expense_id = @id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", expenseId);
                    cn.Open();
                    if (cmd.ExecuteNonQuery() <= 0)
                    {
                        AppMsg.Show(this, "لم يتم الحذف — المصروف غير موجود", title,
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                AuditLog.Write("ExpenseDelete", "Expenses", expenseId,
                    "الاسم: " + (expenseName ?? "") + " | المبلغ: " + (expensePrice ?? ""));

                if (dgv == dgvSearch)
                    LoadExpensesByDate(dtSearchDate.Value.Date, dgvSearch, lblSearchTotal);
                else
                    LoadExpensesByRange(dtFrom.Value.Date, dtTo.Value.Date, dgvSum, lblSumTotal);
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StartEditExpense(string expenseId)
        {
            if (string.IsNullOrWhiteSpace(expenseId) || !int.TryParse(expenseId, out int id))
            {
                AppMsg.Show(this, "تعذر تحديد المصروف", title,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(CS))
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT Expense_Name, Expense_Price, Expense_Date,
                             ISNULL(Expense_Notes, '') AS Expense_Notes,
                             ISNULL(Expense_Category, N'عام') AS Expense_Category
                      FROM tblExpenses
                      WHERE Expense_id = @id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            AppMsg.Show(this, "المصروف غير موجود", title,
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        txtName.Text = Convert.ToString(dr["Expense_Name"]);
                        txtPrice.Text = Convert.ToString(dr["Expense_Price"]);
                        dtAddDate.Value = Convert.ToDateTime(dr["Expense_Date"]);
                        txtNotes.Text = Convert.ToString(dr["Expense_Notes"]);
                        string category = Convert.ToString(dr["Expense_Category"]);
                        if (string.IsNullOrWhiteSpace(category))
                            category = "عام";
                        if (cmbCategory != null)
                        {
                            if (!cmbCategory.Items.Contains(category))
                                cmbCategory.Items.Add(category);
                            cmbCategory.Text = category;
                        }
                    }
                }

                _editingExpenseId = id;
                btnAdd.Text = "حفظ التعديل";
                if (btnCancelEdit != null)
                    btnCancelEdit.Visible = true;
                tabExpenses.SelectedIndex = 0;
                txtName.Focus();
                txtName.SelectAll();
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tabExpenses_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabExpenses.SelectedIndex != 0 && _editingExpenseId.HasValue)
                ResetEditMode();
            UpdateAcceptButton();
            if (tabExpenses.SelectedIndex == 0)
            {
                BeginInvoke(new Action(() => txtName.Focus()));
            }
            else if (tabExpenses.SelectedIndex == 1)
            {
                // حمّل فقط لو الشبكة فاضية — متجبرش تاريخ اليوم لو المستخدم اختار يوم تاني
                if (dgvSearch.Rows.Count == 0)
                    LoadExpensesByDate(dtSearchDate.Value.Date, dgvSearch, lblSearchTotal);
            }
            else if (tabExpenses.SelectedIndex == 2)
            {
                if (dgvSum.Rows.Count == 0)
                    LoadExpensesByRange(dtFrom.Value.Date, dtTo.Value.Date, dgvSum, lblSumTotal);
            }
        }
    }
}
