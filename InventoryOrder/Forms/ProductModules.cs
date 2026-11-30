using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class ProductModules : Form
    {
        public string state = "add";
        string CS = Db.CS;
        public string fat_id;
        string title = "المؤسسة المتحدة للتكيف";
        private bool _updatingFromPurch;
        private bool _suppressSellSuggest;
        private bool _userEditedSell;
        private bool _suspendProductIdHandler;
        private bool _isClosing;
        private string _lastMatchedId = "";
        private string _pricesAppliedForId = "";
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private sealed class ProductDefaults
        {
            public string Name;
            public string PurchPrice;
            public string SellPrice;
        }

        public ProductModules(string fatora_ID)
        {
            InitializeComponent();
            FormUi.DisableResize(this);

            fat_id = (fatora_ID ?? "").Trim();
            if (string.IsNullOrWhiteSpace(fat_id) ||
                string.Equals(fat_id, "mohsen", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("يجب تحديد رقم فاتورة صالح قبل إضافة الأصناف.", nameof(fatora_ID));
            }

            // إلغاء يخرج فورًا من غير Validation (عشان التكرار ميمنعش الإغلاق)
            button1.CausesValidation = false;
            CancelButton = button1;
            AcceptButton = button3;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            Shown += (s, e) =>
            {
                if (txtID != null && txtID.CanFocus)
                {
                    txtID.Focus();
                    txtID.SelectAll();
                }
            };
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _isClosing = true;
            _suspendProductIdHandler = true;
            base.OnFormClosing(e);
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

        private void SetHint(string text, Color color)
        {
            if (lblHint == null)
                return;
            lblHint.Text = text ?? "";
            lblHint.ForeColor = color;
        }

        /// <summary>الإجمالي = الكمية × سعر الشراء فقط.</summary>
        private void RecalcTotal()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtpurch.Text) || string.IsNullOrWhiteSpace(txtQTY.Text))
                {
                    txttotal.Clear();
                    return;
                }

                if (!TryParseMoney(txtpurch.Text, out double purch) || !int.TryParse(txtQTY.Text.Trim(), out int qty))
                    return;

                txttotal.Text = FormatMoney(purch * qty);
            }
            catch
            {
            }
        }

        private void SetEntryFieldsEnabled(bool enabled)
        {
            txtname.Enabled = enabled;
            txtpurch.Enabled = enabled;
            txtQTY.Enabled = enabled;
            txtsell.Enabled = enabled;
            // الإجمالي للعرض فقط
            txttotal.Enabled = false;
            button3.Enabled = enabled;
        }

        private bool ProductExistsInFatora(string productId, string fatoraId)
        {
            if (string.IsNullOrWhiteSpace(productId) || string.IsNullOrWhiteSpace(fatoraId))
                return false;

            using (SqlConnection cn = new SqlConnection(CS))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(1)
FROM tblProduct
WHERE Product_id = @pid
  AND fatora_id = @fid
  AND pf_status = 1
  AND f_status = 1", cn))
            {
                cmd.Parameters.AddWithValue("@pid", productId.Trim());
                cmd.Parameters.AddWithValue("@fid", fatoraId.Trim());
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private ProductDefaults LookupProductDefaults(string productId)
        {
            if (string.IsNullOrWhiteSpace(productId))
                return null;

            using (SqlConnection cn = new SqlConnection(CS))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1 product_Name, Product_PurchPrice, Product_SellPrice
FROM tblProduct
WHERE Product_id = @pid
  AND pf_status = 1
  AND f_status = 1
ORDER BY ID DESC", cn))
            {
                cmd.Parameters.AddWithValue("@pid", productId.Trim());
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                        return null;

                    return new ProductDefaults
                    {
                        Name = Convert.ToString(dr["product_Name"]),
                        PurchPrice = Convert.ToString(dr["Product_PurchPrice"]),
                        SellPrice = Convert.ToString(dr["Product_SellPrice"])
                    };
                }
            }
        }

        private void LoadFatoraItems()
        {
            if (dgvFatoraItems == null)
                return;

            dgvFatoraItems.Rows.Clear();
            string fid = (txtFatId.Text ?? fat_id ?? "").Trim();
            if (string.IsNullOrWhiteSpace(fid))
                return;

            using (SqlConnection cn = new SqlConnection(CS))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT Product_id, product_Name, product_QTY,
       Product_PurchPrice, Product_SellPrice, product_total
FROM tblProduct
WHERE fatora_id = @fid
  AND pf_status = 1
  AND f_status = 1
ORDER BY ID DESC", cn))
            {
                cmd.Parameters.AddWithValue("@fid", fid);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    int i = 0;
                    while (dr.Read())
                    {
                        i++;
                        dgvFatoraItems.Rows.Add(
                            i,
                            Convert.ToString(dr["Product_id"]),
                            Convert.ToString(dr["product_Name"]),
                            Convert.ToString(dr["product_QTY"]),
                            Convert.ToString(dr["Product_PurchPrice"]),
                            Convert.ToString(dr["Product_SellPrice"]),
                            Convert.ToString(dr["product_total"]));
                    }
                }
            }

            grpFatoraItems.Text = "أصناف الفاتورة الحالية (" + dgvFatoraItems.Rows.Count + ") — دبل كليك للتعديل";
        }

        private void dgvFatoraItems_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvFatoraItems.Rows[e.RowIndex].IsNewRow)
                return;

            string fid = (txtFatId.Text ?? fat_id ?? "").Trim();
            string pid = Convert.ToString(dgvFatoraItems.Rows[e.RowIndex].Cells["colProductId"].Value);
            if (string.IsNullOrWhiteSpace(fid) || string.IsNullOrWhiteSpace(pid))
            {
                AppMsg.Show(this, "تعذر تحديد الصنف", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(CS))
                using (SqlCommand cmd = new SqlCommand(@"
SELECT fatora_id, Product_id, product_Name, realQTY, product_QTY,
       Product_PurchPrice, Product_SellPrice, product_total
FROM tblProduct
WHERE Product_id = @pid AND fatora_id = @fid
  AND f_status = 1 AND pf_status = 1", cn))
                {
                    cmd.Parameters.AddWithValue("@pid", pid);
                    cmd.Parameters.AddWithValue("@fid", fid);
                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            AppMsg.Show(this, "تعذر العثور على المنتج", "تنبيه",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        UpdateProducts p = new UpdateProducts();
                        p.txtFatId.Text = Convert.ToString(dr["fatora_id"]);
                        p.txtID.Text = Convert.ToString(dr["Product_id"]);
                        p.txtname.Text = Convert.ToString(dr["product_Name"]);
                        p.txtrealQTY.Text = Convert.ToString(dr["realQTY"]);
                        p.txtQTY.Text = Convert.ToString(dr["product_QTY"]);
                        p.txtpurch.Text = Convert.ToString(dr["Product_PurchPrice"]);
                        p.txtsell.Text = Convert.ToString(dr["Product_SellPrice"]);
                        p.txttotal.Text = Convert.ToString(dr["product_total"]);
                        p.Text = "تحديث المنتج: " + p.txtID.Text;
                        p.txtFatId.ReadOnly = true;
                        p.txtID.ReadOnly = true;
                        p.ShowDialog(this);
                    }
                }

                LoadFatoraItems();
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, "تعذر فتح تعديل المنتج:\n" + ex.Message, "تعديل منتج",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProductModules_Load(object sender, EventArgs e)
        {
            txtFatId.Text = fat_id;
            txtFatId.ReadOnly = true;
            txttotal.ReadOnly = true;
            SetEntryFieldsEnabled(false);
            SetHint("أدخل كود الصنف للبدء", Color.DimGray);
            LoadFatoraItems();
            BeginInvoke(new Action(() => txtID.Focus()));
        }

        public DataTable FatoraNumb()
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblFatora", cn);
                SqlDataAdapter adapter = new SqlDataAdapter();
                DataTable dataTable = new DataTable();
                adapter.SelectCommand = cmd;
                adapter.Fill(dataTable);
                return dataTable;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
        }

        public void Clear()
        {
            _lastMatchedId = "";
            _pricesAppliedForId = "";
            _userEditedSell = false;
            _suspendProductIdHandler = true;
            _suppressSellSuggest = true;
            try
            {
                txtID.Clear();
                txtname.Clear();
                txtname.ReadOnly = false;
                txtpurch.Clear();
                txtQTY.Clear();
                txtsell.Clear();
                txttotal.Clear();
            }
            finally
            {
                _suppressSellSuggest = false;
                _suspendProductIdHandler = false;
            }

            SetEntryFieldsEnabled(false);
            SetHint("أدخل كود الصنف للبدء", Color.DimGray);
            txtID.Focus();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFatId.Text))
                txtFatId.Text = fat_id;
        }

        private void txtpuch_TextChanged(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtQTY_TextChanged(object sender, EventArgs e)
        {
            RecalcTotal();
        }

        private void txtname_MouseClick(object sender, MouseEventArgs e)
        {
        }

        private void txtID_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        private void txtQTY_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        private void txtpurch_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        /// <summary>
        /// عند مغادرة كود الصنف: تلميح فقط — بدون MessageBox هنا
        /// (الرسائل أثناء Validated كانت تسبب مسح الحقول بعد OK).
        /// </summary>
        private void txtID_Validated_1(object sender, EventArgs e)
        {
            if (state != "add" || _suspendProductIdHandler || _isClosing)
                return;

            ResolveProductId();
        }

        private void ResolveProductId()
        {
            string pid = (txtID.Text ?? "").Trim();
            string fid = (txtFatId.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(pid))
            {
                SetEntryFieldsEnabled(false);
                SetHint("أدخل كود الصنف للبدء", Color.DimGray);
                return;
            }

            SetEntryFieldsEnabled(true);

            if (!string.IsNullOrWhiteSpace(fid) && ProductExistsInFatora(pid, fid))
            {
                // متلمسش الاسم/الكمية/الأسعار — تنبيه بصري فقط
                ApplyProductLookup(pid, overwritePrices: false);
                SetHint("هذا الصنف مضاف بالفعل في هذه الفاتورة — غيّر الكود أو اختر صنف آخر", Color.Firebrick);
                return;
            }

            ApplyProductLookup(pid, overwritePrices: true);
        }

        private void ApplyProductLookup(string pid, bool overwritePrices)
        {
            ProductDefaults defaults = LookupProductDefaults(pid);
            if (defaults != null)
            {
                txtname.Text = defaults.Name ?? "";
                txtname.ReadOnly = true;

                if (overwritePrices &&
                    !string.Equals(_pricesAppliedForId, pid, StringComparison.Ordinal))
                {
                    ApplyLastPrices(defaults.PurchPrice, defaults.SellPrice);
                    _pricesAppliedForId = pid;
                    _userEditedSell = false;
                }

                _lastMatchedId = pid;
                SetHint("صنف معروف — تم جلب الاسم وآخر الأسعار", Color.ForestGreen);
            }
            else
            {
                PrepareNewProductFields(pid);
            }
        }

        /// <summary>صنف جديد: فضّي الوصف والكمية والأسعار زي ما الوصف كان بيتفضى.</summary>
        private void PrepareNewProductFields(string pid)
        {
            txtname.ReadOnly = false;

            bool stillEditingPreviousCode =
                !string.IsNullOrEmpty(_pricesAppliedForId) &&
                (pid.StartsWith(_pricesAppliedForId, StringComparison.Ordinal) ||
                 _pricesAppliedForId.StartsWith(pid, StringComparison.Ordinal));

            if (stillEditingPreviousCode)
            {
                if (!string.Equals(_lastMatchedId, pid, StringComparison.Ordinal))
                    txtname.Clear();
                SetHint("جاري إدخال الكود...", Color.DimGray);
                return;
            }

            ClearEntryFieldsForNewProduct();
            _lastMatchedId = "";
            _pricesAppliedForId = "";
            SetHint("صنف جديد — اكتب الوصف والأسعار", Color.DarkOrange);
        }

        private void ClearEntryFieldsForNewProduct()
        {
            _userEditedSell = false;
            _suppressSellSuggest = true;
            try
            {
                txtname.Clear();
                txtname.ReadOnly = false;
                txtQTY.Clear();
                txtpurch.Clear();
                txtsell.Clear();
                txttotal.Clear();
            }
            finally
            {
                _suppressSellSuggest = false;
            }
        }

        /// <summary>يُستدعى فقط عندما المستخدم يمسح كود الصنف بالكامل.</summary>
        private void ClearDependentFieldsKeepId()
        {
            _lastMatchedId = "";
            _pricesAppliedForId = "";
            _userEditedSell = false;
            _suppressSellSuggest = true;
            try
            {
                txtname.Clear();
                txtname.ReadOnly = false;
                // الكمية والأسعار تتشال فقط مع مسح الكود بالكامل — مش مع رسالة تكرار
                txtpurch.Clear();
                txtQTY.Clear();
                txtsell.Clear();
                txttotal.Clear();
            }
            finally
            {
                _suppressSellSuggest = false;
            }
        }

        private void txtID_KeyUp(object sender, KeyEventArgs e)
        {
        }

        private void txtFatId_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtID_TextChanged_1(object sender, EventArgs e)
        {
            if (_suspendProductIdHandler)
                return;

            string pid = (txtID.Text ?? "").Trim();

            if (string.IsNullOrEmpty(pid))
            {
                ClearDependentFieldsKeepId();
                SetEntryFieldsEnabled(false);
                SetHint("أدخل كود الصنف للبدء", Color.DimGray);
                return;
            }

            // أثناء الكتابة: فعّل الحقول.
            // لو الكود مطابق لمنتج: عبّي الاسم والأسعار (مرة واحدة لكل كود).
            // لو مش مطابق: متلمسش الكمية ولا الأسعار.
            SetEntryFieldsEnabled(true);

            ProductDefaults defaults = LookupProductDefaults(pid);
            if (defaults != null)
            {
                txtname.Text = defaults.Name ?? "";
                txtname.ReadOnly = true;

                if (!string.Equals(_pricesAppliedForId, pid, StringComparison.Ordinal))
                {
                    ApplyLastPrices(defaults.PurchPrice, defaults.SellPrice);
                    _pricesAppliedForId = pid;
                    _userEditedSell = false;
                }

                _lastMatchedId = pid;

                string fid = (txtFatId.Text ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(fid) && ProductExistsInFatora(pid, fid))
                    SetHint("تنبيه: الصنف مضاف في هذه الفاتورة", Color.Firebrick);
                else
                    SetHint("صنف معروف — تم جلب الاسم وآخر الأسعار", Color.ForestGreen);
            }
            else
            {
                PrepareNewProductFields(pid);
            }
        }

        private void txtID_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || _isClosing)
                return;

            e.SuppressKeyPress = true;
            ResolveProductId();

            // التكرار: تلميح أحمر فقط — الرسالة المنبثقة عند الحفظ فقط
            string pid = (txtID.Text ?? "").Trim();
            string fid = (txtFatId.Text ?? "").Trim();
            if (!string.IsNullOrWhiteSpace(pid) &&
                !string.IsNullOrWhiteSpace(fid) &&
                ProductExistsInFatora(pid, fid))
            {
                txtID.SelectAll();
                return;
            }

            if (txtname.Enabled)
            {
                if (txtname.ReadOnly)
                    txtQTY.Focus();
                else
                    txtname.Focus();
            }
        }

        private void MoveNextOnEnter(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || _isClosing)
                return;

            e.SuppressKeyPress = true;
            Control c = sender as Control;
            if (c == txtname)
                txtQTY.Focus();
            else if (c == txtQTY)
                txtpurch.Focus();
            else if (c == txtpurch)
                txtsell.Focus();
            else if (c == txtsell)
                button3_Click_1(button3, EventArgs.Empty);
        }

        private void txtQTY_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtpurch_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
                e.Handled = true;

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
                e.Handled = true;
        }

        private void txtpurch_Validated(object sender, EventArgs e)
        {
            if (TryParseMoney(txtpurch.Text, out double purch))
                txtpurch.Text = FormatMoney(purch);
        }

        private void txtsell_Validated(object sender, EventArgs e)
        {
            if (TryParseMoney(txtsell.Text, out double sell))
                txtsell.Text = FormatMoney(sell);
        }

        private void txtpurch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (_suppressSellSuggest)
                {
                    RecalcTotal();
                    return;
                }

                if (!string.IsNullOrWhiteSpace(txtpurch.Text) && TryParseMoney(txtpurch.Text, out double purch))
                {
                    // اقتراح بيع +14% فقط لو المستخدم معدّلش سعر البيع يدويًا
                    if (!_userEditedSell)
                    {
                        _updatingFromPurch = true;
                        try
                        {
                            txtsell.Text = FormatMoney(AppSettings.SuggestSellPrice(purch));
                        }
                        finally
                        {
                            _updatingFromPurch = false;
                        }
                    }
                }
                else if (string.IsNullOrWhiteSpace(txtpurch.Text) && !_userEditedSell)
                {
                    _updatingFromPurch = true;
                    try { txtsell.Clear(); }
                    finally { _updatingFromPurch = false; }
                }

                RecalcTotal();
            }
            catch
            {
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            string fid = (txtFatId.Text ?? "").Trim();
            string pid = (txtID.Text ?? "").Trim();
            string name = (txtname.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(pid))
            {
                AppMsg.Show("أدخل كود الصنف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtID.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                AppMsg.Show("أدخل وصف الصنف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtname.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtQTY.Text) || !int.TryParse(txtQTY.Text.Trim(), out int qty) || qty <= 0)
            {
                AppMsg.Show("الكمية يجب أن تكون رقمًا صحيحًا أكبر من صفر", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQTY.Focus();
                return;
            }

            if (!TryParseMoney(txtpurch.Text, out double purch) || purch < 0)
            {
                AppMsg.Show("سعر الشراء غير صحيح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtpurch.Focus();
                return;
            }

            if (!TryParseMoney(txtsell.Text, out double sell) || sell < 0)
            {
                AppMsg.Show("سعر البيع غير صحيح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtsell.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(fid))
            {
                AppMsg.Show("رقم الفاتورة غير محدد", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ProductExistsInFatora(pid, fid))
            {
                SetHint("هذا الصنف مضاف بالفعل في هذه الفاتورة", Color.Firebrick);
                AppMsg.Show(this,
                    "هذا المنتج مضاف بالفعل في هذه الفاتورة.\nلم يتم مسح الكمية أو الأسعار.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtID.Focus();
                txtID.SelectAll();
                return;
            }

            string purchText = FormatMoney(purch);
            string sellText = FormatMoney(sell);
            string totalText = FormatMoney(purch * qty);

            button3.Enabled = false;
            try
            {
                using (SqlConnection cn = new SqlConnection(CS))
                {
                    SqlCommand cmd = new SqlCommand("InsertProduct", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@fatora_id", SqlDbType.VarChar, 50).Value = fid;
                    cmd.Parameters.Add("@Product_id", SqlDbType.VarChar, 50).Value = pid;
                    cmd.Parameters.Add("@product_Name", SqlDbType.NVarChar, 100).Value = name;
                    cmd.Parameters.Add("@product_QTY", SqlDbType.Int).Value = qty;
                    cmd.Parameters.Add("@realQTY", SqlDbType.Int).Value = qty;
                    cmd.Parameters.Add("@Product_PurchPrice", SqlDbType.VarChar, 100).Value = purchText;
                    cmd.Parameters.Add("@Product_SellPrice", SqlDbType.VarChar, 100).Value = sellText;
                    cmd.Parameters.Add("@product_total", SqlDbType.VarChar, 100).Value = totalText;
                    cmd.Parameters.Add("@MinQty", SqlDbType.Int).Value = AppSettings.GetDefaultMinQty();

                    cn.Open();
                    SqlTransaction tran = cn.BeginTransaction();
                    try
                    {
                        cmd.Transaction = tran;
                        cmd.ExecuteNonQuery();

                        string query2 = @"IF NOT EXISTS (
                                              SELECT 1 FROM tblFatoraItem
                                              WHERE Fatora_id = @Fatora_id AND Product_id = @Product_id
                                          )
                                          INSERT INTO tblFatoraItem(Fatora_id, Product_id)
                                          VALUES(@Fatora_id, @Product_id)";
                        SqlCommand cmd2 = new SqlCommand(query2, cn, tran);
                        cmd2.Parameters.AddWithValue("@Fatora_id", fid);
                        cmd2.Parameters.AddWithValue("@Product_id", pid);
                        cmd2.ExecuteNonQuery();

                        tran.Commit();
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        throw;
                    }
                }

                AuditLog.Write("ProductAdd", "Product", pid, "فاتورة: " + fid + " | كمية: " + qty);
                LoadFatoraItems();
                Clear();
                SetHint("تمت الإضافة — أدخل الصنف التالي", Color.ForestGreen);
            }
            catch (Exception ex)
            {
                AppMsg.Show("تعذر إضافة المنتج:\n" + ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                button3.Enabled = true;
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            _isClosing = true;
            _suspendProductIdHandler = true;
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ApplyLastPrices(string purchText, string sellText)
        {
            _suppressSellSuggest = true;
            try
            {
                if (TryParseMoney(purchText, out double purch))
                    txtpurch.Text = FormatMoney(purch);
                else
                    txtpurch.Clear();

                if (TryParseMoney(sellText, out double sell))
                    txtsell.Text = FormatMoney(sell);
                else if (TryParseMoney(purchText, out purch))
                    txtsell.Text = FormatMoney(AppSettings.SuggestSellPrice(purch));
                else
                    txtsell.Clear();
            }
            finally
            {
                _suppressSellSuggest = false;
            }

            RecalcTotal();
        }

        private void txtID_KeyUp_1(object sender, KeyEventArgs e)
        {
            // البحث بقى على TextChanged / Validated / Enter — من غير مسح للحقول
        }

        private void txtsell_TextChanged_1(object sender, EventArgs e)
        {
        }

        private void txtsell_TextChanged(object sender, EventArgs e)
        {
            if (_updatingFromPurch || _suppressSellSuggest)
                return;

            _userEditedSell = !string.IsNullOrWhiteSpace(txtsell.Text);
        }
    }
}
