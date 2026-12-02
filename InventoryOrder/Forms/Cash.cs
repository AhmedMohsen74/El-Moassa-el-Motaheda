using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class Cash : Form
    {
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;

        int qty;
        string cashid;
        string price;
        string stitle = "المؤسسة المتحدة للتكيف";
        private bool _suspendClientLookup;
        private bool _saleStarted;

        Classes.CLS_Products bs = new Classes.CLS_Products();
        string CS = Db.CS;

        public Cash()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            KeyPreview = true;
            KeyDown += Cash_KeyDown;
            GetTranNo();
            date.Text = DateTime.Now.ToShortDateString();
            gbCash.Enabled = false;
            pItems.Enabled = false;
            gbOrder.Enabled = false;
            btnLookUpProd.Enabled = false;

            this.Text = "البيع السريع  |  F2 بحث  |  دبل كليك تعديل كمية  |  F5 تأكيد  |  F6 تأكيد وطباعة  |  Esc إلغاء";

            // الإضافة تتم بعد Enter فقط (مش أثناء الكتابة TextChanged)
            txtBarcode.TextChanged -= txtBarcode_TextChanged;
            txtBarcode.KeyDown -= txtBarcode_KeyDown;
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            // بحث العميل أثناء الكتابة (زي السلوك القديم) + Enter للاسم/الإضافة
            txtCReportNumb.TextChanged -= txtCReportNumb_TextChanged;
            txtCReportNumb.TextChanged += txtCReportNumb_TextChanged;
            txtCReportNumb.KeyDown += txtCReportNumb_KeyDown;
            txtCname.KeyDown += txtCname_KeyDown;

            btnCancel.CausesValidation = false;
            btncanOrder.CausesValidation = false;
            SetClientEntryMode(true);

            Shown += (s, ev) =>
            {
                BeginInvoke(new Action(() =>
                {
                    txtCReportNumb.Focus();
                    txtCReportNumb.SelectAll();
                }));
            };
        }

        private void SetClientEntryMode(bool on)
        {
            // Enter يحفظ العميل فقط أثناء إدخال بيانات العميل — بعد بدء البيع Enter للصنف/الكمية
            AcceptButton = on ? btnAdd : null;
        }

        private void Cash_KeyDown(object sender, KeyEventArgs e)
        {
            // Enter بيتعامل من txtBarcode / txtQty / العميل فقط عشان مفيش إضافة مزدوجة مع KeyPreview
            if (e.KeyCode == Keys.F2)
            {
                e.Handled = true;
                if (btnLookUpProd.Enabled)
                    btnLookUpProd_Click_1(sender, e);
                else
                    AppMsg.Show(this, "ابدأ عملية البيع أولًا ثم استخدم F2 للبحث عن صنف", stitle,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (e.KeyCode == Keys.F5)
            {
                e.Handled = true;
                if (gbOrder.Enabled)
                    ConfirmOrder(printReceipt: false);
                else
                    AppMsg.Show(this, "لا توجد أصناف في السلة للتأكيد", stitle,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (e.KeyCode == Keys.F6)
            {
                e.Handled = true;
                if (gbOrder.Enabled)
                    ConfirmOrder(printReceipt: true);
                else
                    AppMsg.Show(this, "لا توجد أصناف في السلة للتأكيد", stitle,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                HandleEscape();
            }
        }

        private void HandleEscape()
        {
            int cartCount = dgvCash.Rows.Count;

            if (cartCount > 0)
            {
                // زي حذف الفاتورة: تأكيد بعدد + إجمالي — ومسّح السلة المعلّقة
                if (AppMsg.Show(this,
                        "إلغاء العملية الحالية؟\n" +
                        "عدد الأصناف في السلة: " + cartCount + "\n" +
                        "الإجمالي: " + (lbltotal.Text ?? "0.00") + "\n" +
                        "سيتم تفريغ السلة وإعادة إدخال العميل.",
                        stitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                ClearPendingCart();
                ResetClientSession(focusReport: true);
                return;
            }

            if (_saleStarted)
            {
                ResetClientSession(focusReport: true);
                return;
            }

            // وضع الخمول — Esc يقفل الشاشة
            Close();
        }

        private void EnableBarcodeEntry()
        {
            txtBarcode.Enabled = true;
            txtBarcode.ReadOnly = false;
            txtQty.Enabled = true;
            txtQty.ReadOnly = false;
            if (string.IsNullOrWhiteSpace(txtQty.Text) || !int.TryParse(txtQty.Text, out int q) || q <= 0)
                txtQty.Text = "1";
            txtBarcode.Focus();
            txtBarcode.SelectAll();
        }

        private void StartSaleSession()
        {
            _saleStarted = true;
            gbCash.Enabled = true;
            btnLookUpProd.Enabled = true;
            pItems.Enabled = true;
            SetClientEntryMode(false);
            EnableBarcodeEntry();
            LoadCart();
        }

        /// <summary>إكمال سلة معلقة محفوظة في DB برقم عملية موجود.</summary>
        public void ResumePendingSale(string transno, string clientReport)
        {
            transno = (transno ?? "").Trim();
            clientReport = (clientReport ?? "").Trim();
            if (string.IsNullOrWhiteSpace(transno) || string.IsNullOrWhiteSpace(clientReport))
                return;

            lblTranNo.Text = transno;
            _suspendClientLookup = true;
            try
            {
                txtCReportNumb.Text = clientReport;
                lblCReport.Text = clientReport;

                using (SqlConnection cn = new SqlConnection(CS))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT out_ClientName FROM tblClient WHERE out_ClientReportnumb = @id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", clientReport);
                    cn.Open();
                    object nameObj = cmd.ExecuteScalar();
                    txtCname.Text = nameObj == null || nameObj == DBNull.Value ? "" : Convert.ToString(nameObj);
                }

                txtCname.ReadOnly = true;
                txtCname.Enabled = false;
                txtCReportNumb.Enabled = false;
                btnAdd.Enabled = false;
            }
            finally
            {
                _suspendClientLookup = false;
            }

            _saleStarted = true;
            gbCash.Enabled = true;
            btnLookUpProd.Enabled = true;
            pItems.Enabled = true;
            SetClientEntryMode(false);
            EnableBarcodeEntry();
            LoadCart();
        }

        private void ResetClientSession(bool focusReport)
        {
            _suspendClientLookup = true;
            try
            {
                txtCname.Text = "";
                txtCReportNumb.Text = "";
                txtCname.ReadOnly = false;
                txtCname.BackColor = SystemColors.Window;
                txtCReportNumb.BackColor = SystemColors.Window;
                txtCname.Enabled = true;
                txtCReportNumb.Enabled = true;
                btnAdd.Enabled = true;
                btnLookUpProd.Enabled = false;
                pItems.Enabled = false;
                gbCash.Enabled = false;
                gbOrder.Enabled = false;
                lblCReport.Text = "{?}";
                txtBarcode.Clear();
                ResetQtyToDefault();
                _saleStarted = false;
                SetClientEntryMode(true);
                LoadCart();
            }
            finally
            {
                _suspendClientLookup = false;
            }

            if (focusReport)
            {
                BeginInvoke(new Action(() =>
                {
                    txtCReportNumb.Focus();
                    txtCReportNumb.SelectAll();
                }));
            }
        }

        private void ClearPendingCart()
        {
            using (SqlConnection cn = new SqlConnection(CS))
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM tblCash WHERE transno = @transno AND C_Status = 'Pending'", cn))
            {
                cmd.Parameters.AddWithValue("@transno", lblTranNo.Text);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            e.SuppressKeyPress = true;
            ProcessBarcodeScan();
        }

        private void txtQty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            e.SuppressKeyPress = true;

            if (string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                txtBarcode.Focus();
                return;
            }

            ProcessBarcodeScan();
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void ResetQtyToDefault()
        {
            txtQty.Text = "1";
        }

        private void txtSearchprod_TextChanged(object sender, EventArgs e)
        {
        }

        public void GetTranNo()
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                string sdate = DateTime.Now.ToString("yyyyMMdd");
                int count;
                string transno;
                cn.Open();
                cm = new SqlCommand("SELECT TOP 1 transno FROM tblCash WHERE transno LIKE @prefix ORDER BY Cash_id DESC", cn);
                cm.Parameters.AddWithValue("@prefix", sdate + "%");
                dr = cm.ExecuteReader();
                dr.Read();
                if (dr.HasRows)
                {
                    transno = dr[0].ToString();
                    count = int.Parse(transno.Substring(8, 4));
                    lblTranNo.Text = sdate + (count + 1);
                }
                else
                {
                    transno = sdate + "1001";
                    lblTranNo.Text = transno;
                }
                dr.Close();
                cn.Close();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string report = (txtCReportNumb.Text ?? "").Trim();
            string name = (txtCname.Text ?? "").Trim();

            bool missingReport = string.IsNullOrEmpty(report);
            bool missingName = string.IsNullOrEmpty(name);
            txtCReportNumb.BackColor = missingReport ? Color.MistyRose : SystemColors.Window;
            txtCname.BackColor = missingName ? Color.MistyRose : SystemColors.Window;

            if (missingReport || missingName)
            {
                AppMsg.Show(this, "أدخل رقم البلاغ واسم العميل", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (missingReport) { txtCReportNumb.Focus(); return; }
                txtCname.Focus();
                return;
            }

            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    // لو العميل موجود بالفعل — نكمّل من غير Insert مكرر
                    if (TryLoadExistingClient(report))
                        return;

                    string query = "Sp_insertClient";
                    SqlCommand cmd = new SqlCommand(query, cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter[] param = new SqlParameter[2];

                    param[0] = new SqlParameter("@out_ClientReportnumb", SqlDbType.VarChar, 50);
                    param[0].Value = report;

                    param[1] = new SqlParameter("@out_ClientName", SqlDbType.NVarChar, 100);
                    param[1].Value = name;

                    cmd.Parameters.AddRange(param);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();

                    txtCname.Enabled = false;
                    txtCReportNumb.Enabled = false;
                    btnAdd.Enabled = false;
                    lblCReport.Text = report;
                    StartSaleSession();
                }
                catch (Exception ex)
                {
                    // لو الرقم موجود (سباق) — نحمّل العميل الموجود
                    if (TryLoadExistingClient(report))
                        return;

                    AppMsg.Show(this, "تعذر إضافة العميل:\n" + ex.Message, stitle,
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
        }

        private void btncanOrder_Click(object sender, EventArgs e)
        {
            if (dgvCash.Rows.Count == 0)
            {
                AppMsg.Show(this, "السلة فاضية — مفيش حاجة للإلغاء", stitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string confirm =
                "هل تريد إلغاء هذه العملية؟\n" +
                "عدد الأصناف: " + dgvCash.Rows.Count + "\n" +
                "الإجمالي: " + (lbltotal.Text ?? "0.00");

            if (AppMsg.Show(this, confirm, stitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return; // منغير رسالة «تم الإلغاء»

            try
            {
                ClearPendingCart();
                LoadCart();
                txtBarcode.Clear();
                ResetQtyToDefault();
                if (pItems.Enabled)
                    txtBarcode.Focus();
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, "تعذر إلغاء العملية:\n" + ex.Message, stitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCReportNumb_TextChanged(object sender, EventArgs e)
        {
            if (_suspendClientLookup || _saleStarted)
                return;

            string report = (txtCReportNumb.Text ?? "").Trim();
            if (string.IsNullOrEmpty(report))
                return;

            TryLoadExistingClient(report);
        }

        private void txtCReportNumb_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || _saleStarted) return;
            e.Handled = true;
            e.SuppressKeyPress = true;

            string report = (txtCReportNumb.Text ?? "").Trim();
            if (string.IsNullOrEmpty(report))
            {
                txtCReportNumb.BackColor = Color.MistyRose;
                return;
            }

            if (TryLoadExistingClient(report))
                return;

            // عميل جديد — روح للاسم ثم Enter / إضافة
            txtCname.ReadOnly = false;
            txtCname.Focus();
            txtCname.SelectAll();
        }

        private void txtCname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || _saleStarted) return;
            e.Handled = true;
            e.SuppressKeyPress = true;
            btnAdd_Click(btnAdd, EventArgs.Empty);
        }

        /// <returns>true لو العميل موجود واتفتحت جلسة البيع</returns>
        private bool TryLoadExistingClient(string report)
        {
            report = (report ?? "").Trim();
            if (string.IsNullOrEmpty(report))
                return false;

            try
            {
                BusinessSchema.Ensure();
            }
            catch
            {
            }

            using (SqlConnection cn = new SqlConnection(CS))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT out_ClientName, ISNULL(ClientStatus, 1) FROM tblClient WHERE out_ClientReportnumb = @id", cn))
            {
                cmd.Parameters.AddWithValue("@id", report);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                        return false;

                    object nameObj = dr[0];
                    int status = dr[1] == null || dr[1] == DBNull.Value ? 1 : Convert.ToInt32(dr[1]);
                    if (nameObj == null || nameObj == DBNull.Value)
                        return false;

                    if (status == 0)
                    {
                        AppMsg.Show(this,
                            "العميل موقوف ولا يمكن فتح عملية بيع جديدة له.\n" +
                            "راجع ملف العميل من شاشة العملاء.",
                            stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    _suspendClientLookup = true;
                    try
                    {
                        txtCReportNumb.Text = report;
                        txtCname.Text = Convert.ToString(nameObj);
                        txtCname.ReadOnly = true;
                        txtCname.BackColor = SystemColors.Window;
                        txtCReportNumb.BackColor = SystemColors.Window;
                        txtCReportNumb.Enabled = false;
                        txtCname.Enabled = false;
                        btnAdd.Enabled = false;
                        lblCReport.Text = report;
                        StartSaleSession();
                    }
                    finally
                    {
                        _suspendClientLookup = false;
                    }
                    return true;
                }
            }
        }

        #region method
        public void ShowData(string query)
        {
            using (SqlConnection con = new SqlConnection(CS))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataAdapter Da = new SqlDataAdapter(cmd);
                    DataTable Dt = new DataTable();
                    Da.Fill(Dt);
                }
                catch (Exception ex)
                {
                    AppMsg.Show(ex.Message, stitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void LoadCart()
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    Boolean hascart = false;
                    int i = 0;
                    double total = 0;
                    dgvCash.Rows.Clear();
                    cn.Open();

                    string query = @"SELECT c.Cash_id, c.ProductID, c.product_id, c.fatora_id, p.product_Name, c.price, c.QTY, c.total
                                     FROM tblCash AS c
                                     INNER JOIN tblProduct AS p
                                       ON c.ProductID = p.ID
                                      AND c.product_id = p.Product_id
                                      AND c.fatora_id = p.fatora_id
                                      AND p.pf_status = 1
                                      AND p.f_status = 1
                                     WHERE c.transno = @transno
                                       AND c.C_Status = 'Pending'
                                     ORDER BY c.Cash_id DESC";

                    cm = new SqlCommand(query, cn);
                    cm.Parameters.AddWithValue("@transno", lblTranNo.Text);

                    dr = cm.ExecuteReader();

                    while (dr.Read())
                    {
                        i++;
                        total += Convert.ToDouble(dr["total"].ToString());
                        dgvCash.Rows.Add(i,
                                dr["Cash_id"].ToString(),
                                dr["ProductID"].ToString(),
                                dr["fatora_id"].ToString(),
                                dr["product_id"].ToString(),
                                dr["product_Name"].ToString(),
                                dr["price"].ToString(),
                                dr["QTY"].ToString(),
                                double.Parse(dr["total"].ToString()).ToString("#,##0.00"));
                        hascart = true;
                    }
                    dr.Close();
                    cn.Close();
                    lbltotal.Text = total.ToString("#,##0.00");
                    gbCash.Text = hascart
                        ? "سلة البيع (" + i + ")  |  الإجمالي: " + lbltotal.Text
                        : "المنتجات التي تم اخذها بواسطة العميل:";
                    gbOrder.Enabled = hascart && _saleStarted;
                }
                catch (Exception ex)
                {
                    AppMsg.Show(ex.Message, stitle);
                }
                finally
                {
                    cn.Close();
                }
            }
        }
        #endregion

        /// <param name="availableStock">كمية المخزون المتاحة لهذا الصف (ID/فاتورة) تحديدًا</param>
        /// <returns>true لو الإضافة/التحديث تمت بنجاح</returns>
        public bool AddToCart(int _pid, string _pcode, string _fatoracode, double _price, int _qty, int availableStock)
        {
            if (_qty <= 0)
            {
                AppMsg.Show("الكمية يجب أن تكون أكبر من صفر", stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    // اقرأ الكمية الحقيقية من DB لهذا الصف فقط (أضمن من المتغير العام qty)
                    cn.Open();
                    cm = new SqlCommand(@"SELECT ISNULL(product_QTY,0)
                                         FROM tblProduct
                                         WHERE ID = @id
                                           AND Product_id = @product_id
                                           AND fatora_id = @fatora_id
                                           AND f_status = 1
                                           AND pf_status = 1", cn);
                    cm.Parameters.AddWithValue("@id", _pid);
                    cm.Parameters.AddWithValue("@product_id", _pcode);
                    cm.Parameters.AddWithValue("@fatora_id", _fatoracode);
                    object stockObj = cm.ExecuteScalar();
                    cn.Close();

                    if (stockObj == null || stockObj == DBNull.Value)
                    {
                        AppMsg.Show("الصنف غير متاح في هذه الفاتورة", stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    int stockQty = Convert.ToInt32(stockObj);
                    if (availableStock > 0 && availableStock < stockQty)
                        stockQty = availableStock;

                    string id = "";
                    int cart_qty = 0;
                    bool found = false;
                    cn.Open();
                    cm = new SqlCommand(@"SELECT Cash_id, QTY
                                         FROM tblCash
                                         WHERE transno = @transno
                                           AND out_ClientReportnumb = @out_ClientReportnumb
                                           AND product_id = @product_id
                                           AND ProductID = @ProductID
                                           AND fatora_id = @fatora_id
                                           AND C_Status = 'Pending'", cn);
                    cm.Parameters.AddWithValue("@out_ClientReportnumb", lblCReport.Text);
                    cm.Parameters.AddWithValue("@fatora_id", _fatoracode);
                    cm.Parameters.AddWithValue("@product_id", _pcode);
                    cm.Parameters.AddWithValue("@ProductID", _pid);
                    cm.Parameters.AddWithValue("@transno", lblTranNo.Text);

                    dr = cm.ExecuteReader();
                    if (dr.Read())
                    {
                        id = dr["Cash_id"].ToString();
                        cart_qty = int.Parse(dr["QTY"].ToString());
                        found = true;
                    }
                    dr.Close();
                    cn.Close();

                    if (found)
                    {
                        if (stockQty < (_qty + cart_qty))
                        {
                            AppMsg.Show(
                                "الكمية غير كافية لهذه الفاتورة.\nالمتاح: " + stockQty + " | في السلة: " + cart_qty + " | المطلوب إضافة: " + _qty,
                                stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                        cn.Open();
                        cm = new SqlCommand("UPDATE tblCash SET QTY = QTY + @qty WHERE Cash_id = @id AND C_Status = 'Pending'", cn);
                        cm.Parameters.AddWithValue("@qty", _qty);
                        cm.Parameters.AddWithValue("@id", id);
                        cm.ExecuteNonQuery();
                        cn.Close();
                        LoadCart();
                        return true;
                    }
                    else
                    {
                        if (stockQty < _qty)
                        {
                            AppMsg.Show(
                                "لا يمكن الإضافة. الكمية المتبقية في هذه الفاتورة: " + stockQty,
                                stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                        cn.Open();

                        cm = new SqlCommand(@"INSERT INTO tblCash(out_ClientReportnumb, transno, product_id, ProductID, price, QTY, sdate, fatora_id)
                                              VALUES(@out_ClientReportnumb, @transno, @product_id, @ProductID, @price, @QTY, @sdate, @fatora_id)", cn);
                        cm.Parameters.AddWithValue("@out_ClientReportnumb", lblCReport.Text);
                        cm.Parameters.AddWithValue("@transno", lblTranNo.Text);
                        cm.Parameters.AddWithValue("@product_id", _pcode);
                        cm.Parameters.AddWithValue("@ProductID", _pid);
                        cm.Parameters.AddWithValue("@price", _price);
                        cm.Parameters.AddWithValue("@QTY", _qty);
                        cm.Parameters.AddWithValue("@sdate", DateTime.Now);
                        cm.Parameters.AddWithValue("@fatora_id", _fatoracode);
                        cm.ExecuteNonQuery();
                        cn.Close();
                        LoadCart();
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    AppMsg.Show(ex.Message, stitle);
                    return false;
                }
                finally
                {
                    cn.Close();
                }
            }
        }

        private void btnLookUpProd_Click(object sender, EventArgs e)
        {
        }

        // متسابش يتنادى أثناء الكتابة — موجود للتوافق لو Designer مربوط قديم
        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {
        }

        private void ProcessBarcodeScan()
        {
            if (!pItems.Enabled || !txtBarcode.Enabled)
            {
                AppMsg.Show(this, "ابدأ عملية البيع أولًا (أدخل رقم العميل)", stitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    string barcode = txtBarcode.Text.Trim();
                    if (string.IsNullOrWhiteSpace(barcode)) return;

                    int requestedQty;
                    if (!int.TryParse((txtQty.Text ?? "").Trim(), out requestedQty) || requestedQty <= 0)
                    {
                        AppMsg.Show(this, "من فضلك أدخل كمية صحيحة قبل المسح (رقم أكبر من صفر)", stitle,
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtQty.Text = "1";
                        txtQty.Focus();
                        txtQty.SelectAll();
                        return;
                    }

                    if (requestedQty > 9999)
                    {
                        AppMsg.Show(this, "الكمية كبيرة جدًا. الحد الأقصى 9999", stitle,
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtQty.Focus();
                        txtQty.SelectAll();
                        return;
                    }

                    // FIFO: أقدم صف فيه كمية كافية؛ لو مفيش، نجمع من أكتر من صف بنفس كود الصنف
                    cn.Open();
                    string query = @"SELECT TOP 1 ID, Product_id, fatora_id, Product_SellPrice, product_QTY
                                     FROM tblProduct
                                     WHERE f_status = 1
                                       AND pf_status = 1
                                       AND Product_id = @barcode
                                       AND product_QTY >= @needQty
                                     ORDER BY ID ASC";
                    cm = new SqlCommand(query, cn);
                    cm.Parameters.AddWithValue("@barcode", barcode);
                    cm.Parameters.AddWithValue("@needQty", requestedQty);
                    dr = cm.ExecuteReader();

                    if (dr.Read())
                    {
                        int lotStock = Convert.ToInt32(dr["product_QTY"]);
                        qty = lotStock;
                        int _pid = Convert.ToInt32(dr["ID"]);
                        string _pcode = dr["Product_id"].ToString();
                        string _fatoracode = dr["fatora_id"].ToString();
                        double _price = Convert.ToDouble(dr["Product_SellPrice"]);
                        dr.Close();
                        cn.Close();

                        if (AddToCart(_pid, _pcode, _fatoracode, _price, requestedQty, lotStock))
                        {
                            txtBarcode.Clear();
                            ResetQtyToDefault();
                            txtBarcode.Focus();
                        }
                        else
                        {
                            // فشل — متسمسحش الكود (زي دروس الجلسة)
                            txtBarcode.SelectAll();
                        }
                        return;
                    }
                    dr.Close();

                    // المتاح الفعلي = مخزون - اللي في السلة المعلّقة لنفس كود الصنف
                    cm = new SqlCommand(@"
SELECT ISNULL((
    SELECT SUM(product_QTY) FROM tblProduct
    WHERE f_status = 1 AND pf_status = 1 AND Product_id = @barcode AND product_QTY > 0
), 0)
-
ISNULL((
    SELECT SUM(QTY) FROM tblCash
    WHERE C_Status = 'Pending' AND transno = @transno AND product_id = @barcode
), 0)", cn);
                    cm.Parameters.AddWithValue("@barcode", barcode);
                    cm.Parameters.AddWithValue("@transno", lblTranNo.Text);
                    int totalAvailable = Convert.ToInt32(cm.ExecuteScalar());
                    if (totalAvailable < 0) totalAvailable = 0;

                    if (totalAvailable <= 0)
                    {
                        cn.Close();
                        AppMsg.Show(this, "كود الصنف غير موجود أو بدون كمية متاحة: " + barcode, stitle,
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtBarcode.SelectAll();
                        return;
                    }

                    if (totalAvailable < requestedQty)
                    {
                        cn.Close();
                        AppMsg.Show(this,
                            "الكمية غير كافية. المتاح إجماليًا: " + totalAvailable + " — المطلوب: " + requestedQty,
                            stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtBarcode.SelectAll();
                        return;
                    }

                    // توزيع الكمية على عدة صفوف FIFO — كل صف بكمية مخزونه هو
                    cm = new SqlCommand(@"SELECT ID, Product_id, fatora_id, Product_SellPrice, product_QTY
                                         FROM tblProduct
                                         WHERE f_status = 1 AND pf_status = 1 AND Product_id = @barcode AND product_QTY > 0
                                         ORDER BY ID ASC", cn);
                    cm.Parameters.AddWithValue("@barcode", barcode);
                    DataTable lots = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cm))
                        da.Fill(lots);
                    cn.Close();

                    int remain = requestedQty;
                    int added = 0;
                    foreach (DataRow row in lots.Rows)
                    {
                        if (remain <= 0) break;
                        int lotQty = Convert.ToInt32(row["product_QTY"]);
                        int take = Math.Min(lotQty, remain);
                        if (take <= 0) continue;

                        bool ok = AddToCart(
                            Convert.ToInt32(row["ID"]),
                            row["Product_id"].ToString(),
                            row["fatora_id"].ToString(),
                            Convert.ToDouble(row["Product_SellPrice"]),
                            take,
                            lotQty);
                        if (ok)
                        {
                            remain -= take;
                            added += take;
                        }
                    }

                    if (added <= 0)
                    {
                        AppMsg.Show(this, "تعذر إضافة الصنف للسلة", stitle,
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtBarcode.SelectAll();
                        return;
                    }

                    if (remain > 0)
                    {
                        AppMsg.Show(this,
                            "تم إضافة " + added + " فقط من أصل " + requestedQty + " (الكمية المتاحة أقل من المطلوب)",
                            stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    txtBarcode.Clear();
                    ResetQtyToDefault();
                    txtBarcode.Focus();
                }
                catch (Exception ex)
                {
                    cn.Close();
                    AppMsg.Show(this, ex.Message, stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBarcode.SelectAll();
                }
                finally
                {
                    cn.Close();
                }
            }
        }

        private void dgvCash_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvCash.Columns[e.ColumnIndex].Name == "Delete") return;
            if (!_saleStarted || !pItems.Enabled) return;

            EditCartQtyAt(e.RowIndex);
        }

        private void EditCartQtyAt(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvCash.Rows.Count) return;

            var row = dgvCash.Rows[rowIndex];
            string rowCashId = Convert.ToString(row.Cells[1].Value);
            string productDbId = Convert.ToString(row.Cells[2].Value);
            string fatoraId = Convert.ToString(row.Cells[3].Value);
            string productCode = Convert.ToString(row.Cells[4].Value);
            string currentQtyText = Convert.ToString(row.Cells[7].Value);

            if (string.IsNullOrWhiteSpace(rowCashId) || string.IsNullOrWhiteSpace(productDbId))
            {
                AppMsg.Show(this, "تعذر تحديد الصنف", stitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(currentQtyText, out int currentQty) || currentQty <= 0)
                currentQty = 1;

            int availableStock = 0;
            using (SqlConnection cn = new SqlConnection(CS))
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT ISNULL(product_QTY,0)
                  FROM tblProduct
                  WHERE ID = @id
                    AND Product_id = @product_id
                    AND fatora_id = @fatora_id
                    AND f_status = 1
                    AND pf_status = 1", cn))
            {
                cmd.Parameters.AddWithValue("@id", productDbId);
                cmd.Parameters.AddWithValue("@product_id", productCode ?? "");
                cmd.Parameters.AddWithValue("@fatora_id", fatoraId ?? "");
                cn.Open();
                object stockObj = cmd.ExecuteScalar();
                if (stockObj != null && stockObj != DBNull.Value)
                    availableStock = Convert.ToInt32(stockObj);
            }

            using (Qty qtyForm = new Qty(this))
            {
                qtyForm.PrepareEdit(rowCashId, availableStock, currentQty);
                qtyForm.ShowDialog(this);
            }

            if (pItems.Enabled)
                txtBarcode.Focus();
        }

        private void dgvCash_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string colName = dgvCash.Columns[e.ColumnIndex].Name;

            if (colName != "Delete")
                return;

            string rowCashId = Convert.ToString(dgvCash.Rows[e.RowIndex].Cells[1].Value);
            string prodName = Convert.ToString(dgvCash.Rows[e.RowIndex].Cells[5].Value);
            if (string.IsNullOrWhiteSpace(rowCashId))
            {
                AppMsg.Show(this, "تعذر تحديد الصنف", stitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AppMsg.Show(this,
                    "حذف من السلة؟\n" + (prodName ?? ""),
                    stitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (SqlConnection cn = new SqlConnection(CS))
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM tblCash WHERE Cash_id = @id AND C_Status = 'Pending'", cn))
            {
                cmd.Parameters.AddWithValue("@id", rowCashId);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
            // منغير رسالة نجاح مزعجة — التحديث يكفي
            LoadCart();
            if (pItems.Enabled)
                txtBarcode.Focus();
        }

        private void dgvCash_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCash.CurrentRow == null || dgvCash.CurrentRow.Index < 0) return;
            int i = dgvCash.CurrentRow.Index;
            cashid = dgvCash[1, i].Value?.ToString();
            price = dgvCash[6, i].Value?.ToString(); // السعر (مش الاسم)
        }

        private void Cash_Load(object sender, EventArgs e)
        {
        }

        private void btnLookUpProd_Click_1(object sender, EventArgs e)
        {
            if (!btnLookUpProd.Enabled)
            {
                AppMsg.Show(this, "ابدأ عملية البيع أولًا", stitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (LookUpProducts lookUp = new LookUpProducts(this))
            {
                lookUp.loadprod();
                lookUp.ShowDialog(this);
            }
            LoadCart();
            if (pItems.Enabled)
                txtBarcode.Focus();
        }

        private void btnAddorder_Click(object sender, EventArgs e)
        {
            ConfirmOrder(printReceipt: false);
        }

        private void btnConfirmPrint_Click(object sender, EventArgs e)
        {
            ConfirmOrder(printReceipt: true);
        }

        private void ConfirmOrder(bool printReceipt)
        {
            if (dgvCash.Rows.Count == 0)
            {
                AppMsg.Show(this, "لا توجد أصناف في السلة", stitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subtotal = 0m;
            for (int i = 0; i < dgvCash.Rows.Count; i++)
            {
                decimal rowTotal;
                if (decimal.TryParse(Convert.ToString(dgvCash.Rows[i].Cells[8].Value),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out rowTotal))
                    subtotal += rowTotal;
            }

            using (PaymentConfirmDialog paymentDialog = new PaymentConfirmDialog(subtotal, printReceipt))
            {
                if (paymentDialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    BusinessSchema.Ensure();
                }
                catch (Exception ex)
                {
                    AppMsg.Show(this, "تعذر تجهيز جدول الدفع:\n" + ex.Message, stitle,
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (SqlConnection cn = new SqlConnection(CS))
            {
                cn.Open();
                SqlTransaction tran = cn.BeginTransaction();
                try
                {
                    for (int i = 0; i < dgvCash.Rows.Count; i++)
                    {
                        int productId = int.Parse(dgvCash.Rows[i].Cells[2].Value.ToString());
                        string fatoraId = dgvCash.Rows[i].Cells[3].Value.ToString();
                        string productCode = dgvCash.Rows[i].Cells[4].Value.ToString();
                        int saleQty = int.Parse(dgvCash.Rows[i].Cells[7].Value.ToString());
                        string cashRowId = dgvCash.Rows[i].Cells[1].Value.ToString();

                        // قفل الصف والتحقق من الكمية قبل الخصم
                        cm = new SqlCommand(@"SELECT product_QTY
                                              FROM tblProduct WITH (UPDLOCK, ROWLOCK)
                                              WHERE ID = @id
                                                AND Product_id = @product_id
                                                AND fatora_id = @fatora_id
                                                AND f_status = 1
                                                AND pf_status = 1", cn, tran);
                        cm.Parameters.AddWithValue("@id", productId);
                        cm.Parameters.AddWithValue("@product_id", productCode);
                        cm.Parameters.AddWithValue("@fatora_id", fatoraId);

                        object stockObj = cm.ExecuteScalar();
                        if (stockObj == null)
                        {
                            throw new Exception("الصنف غير موجود أو غير نشط: " + productCode + " / فاتورة " + fatoraId);
                        }

                        int stockQty = Convert.ToInt32(stockObj);
                        if (stockQty < saleQty)
                        {
                            throw new Exception("الكمية غير كافية للصنف " + productCode + " (المتاح: " + stockQty + ")");
                        }

                        cm = new SqlCommand(@"UPDATE tblProduct
                                              SET product_QTY = product_QTY - @qty
                                              WHERE ID = @id
                                                AND Product_id = @product_id
                                                AND fatora_id = @fatora_id
                                                AND product_QTY >= @qty
                                                AND f_status = 1
                                                AND pf_status = 1", cn, tran);
                        cm.Parameters.AddWithValue("@qty", saleQty);
                        cm.Parameters.AddWithValue("@id", productId);
                        cm.Parameters.AddWithValue("@product_id", productCode);
                        cm.Parameters.AddWithValue("@fatora_id", fatoraId);

                        if (cm.ExecuteNonQuery() == 0)
                        {
                            throw new Exception("فشل خصم المخزون للصنف: " + productCode);
                        }

                        cm = new SqlCommand(@"UPDATE tblCash
                                              SET C_Status = 'Sold'
                                              WHERE Cash_id = @cashId
                                                AND C_Status = 'Pending'", cn, tran);
                        cm.Parameters.AddWithValue("@cashId", cashRowId);

                        if (cm.ExecuteNonQuery() == 0)
                        {
                            throw new Exception("تعذر تأكيد عنصر في السلة (ربما تم تأكيده من قبل).");
                        }
                    }

                    string saleClient = (lblCReport.Text ?? "").Trim();
                    if (string.IsNullOrWhiteSpace(saleClient) || saleClient == "{?}")
                        saleClient = txtCReportNumb.Text.Trim();

                    cm = new SqlCommand(@"INSERT INTO dbo.tblSale
                                          (
                                              TransNo, ClientReport, SaleDate, Subtotal,
                                              DiscountAmount, TotalAmount, PaidAmount,
                                              RemainingAmount, PaymentMethod, SaleNotes, UserName
                                          )
                                          VALUES
                                          (
                                              @trans, @client, GETDATE(), @subtotal,
                                              @discount, @total, @paid,
                                              @remaining, @method, @notes, @user
                                          )", cn, tran);
                    cm.Parameters.AddWithValue("@trans", lblTranNo.Text.Trim());
                    cm.Parameters.AddWithValue("@client", string.IsNullOrWhiteSpace(saleClient) ? (object)DBNull.Value : saleClient);
                    cm.Parameters.AddWithValue("@subtotal", paymentDialog.SubtotalAmount);
                    cm.Parameters.AddWithValue("@discount", paymentDialog.DiscountAmount);
                    cm.Parameters.AddWithValue("@total", paymentDialog.TotalAmount);
                    cm.Parameters.AddWithValue("@paid", paymentDialog.PaidAmount);
                    cm.Parameters.AddWithValue("@remaining", paymentDialog.RemainingAmount);
                    cm.Parameters.AddWithValue("@method", paymentDialog.PaymentMethod);
                    cm.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(paymentDialog.SaleNotes) ? (object)DBNull.Value : paymentDialog.SaleNotes);
                    cm.Parameters.AddWithValue("@user", string.IsNullOrWhiteSpace(Login.empname) ? (object)DBNull.Value : Login.empname.Trim());

                    if (cm.ExecuteNonQuery() <= 0)
                    {
                        throw new Exception("تعذر حفظ بيانات الدفع للعملية.");
                    }

                    tran.Commit();

                    string discountText = paymentDialog.DiscountIsPercent && paymentDialog.DiscountPercent > 0
                        ? paymentDialog.DiscountAmount.ToString("0.00") + " (" + paymentDialog.DiscountPercent.ToString("0.##") + "%)"
                        : paymentDialog.DiscountAmount.ToString("0.00");
                    AuditLog.Write("SalePaymentConfirm", "Cash", lblTranNo.Text,
                        "أصناف: " + dgvCash.Rows.Count +
                        " | الإجمالي قبل الخصم: " + paymentDialog.SubtotalAmount.ToString("0.00") +
                        " | الخصم: " + discountText +
                        " | الإجمالي: " + paymentDialog.TotalAmount.ToString("0.00") +
                        " | المدفوع: " + paymentDialog.PaidAmount.ToString("0.00") +
                        " | المتبقي: " + paymentDialog.RemainingAmount.ToString("0.00") +
                        " | الطريقة: " + paymentDialog.PaymentMethod);

                    if (printReceipt)
                    {
                        using (Reciept recept = new Reciept(this))
                        {
                            recept.LoadRecept();
                            recept.ShowDialog(this);
                        }
                    }

                    AppMsg.Show(this, "تمت العملية بنجاح", stitle,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    GetTranNo();
                    LoadCart();
                    txtBarcode.Clear();
                    ResetQtyToDefault();
                    if (pItems.Enabled)
                        txtBarcode.Focus();
                }
                catch (Exception ex)
                {
                    try { tran.Rollback(); } catch { }
                    AppMsg.Show(this, "تم إلغاء العملية بالكامل:\n" + ex.Message, stitle,
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            }
        }

        private void dgvCash_Validating(object sender, CancelEventArgs e)
        {
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            HandleEscape();
        }

        private void btnPrintOrd_Click(object sender, EventArgs e)
        {
        }

        private void txtCReportNumb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void Cash_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (dgvCash.Rows.Count == 0)
                return;

            DialogResult ans = AppMsg.Show(this,
                "هناك أصناف في السلة لم تُؤكَّد بعد (" + dgvCash.Rows.Count + ").\n" +
                "هل تريد تفريغ السلة وإغلاق الشاشة؟",
                stitle, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

            if (ans == DialogResult.Cancel)
            {
                e.Cancel = true;
                return;
            }

            if (ans == DialogResult.Yes)
            {
                try { ClearPendingCart(); }
                catch { /* الإغلاق أولوية */ }
            }
            // No = إغلاق مع الإبقاء على السلة المعلّقة في DB لنفس رقم العملية
        }
    }
}
