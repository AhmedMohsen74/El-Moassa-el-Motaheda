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
            // تلميح الاختصارات في شريط العنوان
            this.Text = "البيع السريع  |  F2 بحث  |  F5 تأكيد  |  F6 تأكيد وطباعة  |  Esc إلغاء  |  Enter بعد كود الصنف / الكمية";

            // مهم: الإضافة تتم بعد Enter فقط (مش أثناء الكتابة TextChanged)
            txtBarcode.TextChanged -= txtBarcode_TextChanged;
            txtBarcode.KeyDown -= txtBarcode_KeyDown;
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            Resize += Cash_ResizeLayout;
            Shown += (s, ev) => LayoutCashPanels();
        }

        private void Cash_ResizeLayout(object sender, EventArgs e)
        {
            LayoutCashPanels();
        }

        /// <summary>
        /// يظبط الجدول وشريط الأزرار مع أي حجم فورم من غير تداخل ولا سكرول.
        /// </summary>
        private void LayoutCashPanels()
        {
            if (gbCash == null || gbOrder == null || pItems == null) return;

            const int margin = 12;
            const int gap = 8;

            int rightColLeft = groupBox1.Left;
            int rightColWidth = groupBox1.Width;

            btnLookUpProd.Left = rightColLeft;
            btnLookUpProd.Width = rightColWidth;

            pItems.Left = rightColLeft;
            pItems.Width = rightColWidth;
            pItems.Top = btnLookUpProd.Bottom + gap;
            pItems.Height = Math.Max(120, ClientSize.Height - pItems.Top - margin);

            gbOrder.Left = gbCash.Left;
            gbOrder.Width = Math.Max(200, ClientSize.Width - gbCash.Left - margin);
            gbOrder.Top = Math.Max(gbCash.Top + 100, ClientSize.Height - gbOrder.Height - margin);

            gbCash.Width = Math.Max(200, gbOrder.Left + gbOrder.Width - gbCash.Left);
            gbCash.Height = Math.Max(100, gbOrder.Top - gbCash.Top - gap);
        }

        private void Cash_KeyDown(object sender, KeyEventArgs e)
        {
            // Enter بيتعامل من txtBarcode / txtQty فقط عشان مفيش إضافة مزدوجة مع KeyPreview
            if (e.KeyCode == Keys.F2)
            {
                e.Handled = true;
                if (btnLookUpProd.Enabled)
                    btnLookUpProd_Click_1(sender, e);
                else
                    AppMsg.Show("ابدأ عملية البيع أولًا ثم استخدم F2 للبحث عن صنف", stitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (e.KeyCode == Keys.F5)
            {
                e.Handled = true;
                if (gbOrder.Enabled)
                    ConfirmOrder(printReceipt: false);
                else
                    AppMsg.Show("لا توجد عملية بيع مفتوحة للتأكيد", stitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (e.KeyCode == Keys.F6)
            {
                e.Handled = true;
                if (gbOrder.Enabled)
                    ConfirmOrder(printReceipt: true);
                else
                    AppMsg.Show("لا توجد عملية بيع مفتوحة للتأكيد", stitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                if (btnCancel.Enabled)
                    btnCancel_Click_1(sender, e);
            }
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
            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    if (txtCname.Text == "" || txtCReportNumb.Text == "")
                    {
                        AppMsg.Show("قم بادخال البيانات ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        string query = "Sp_insertClient";
                        SqlCommand cmd = new SqlCommand(query, cn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlParameter[] param = new SqlParameter[2];

                        param[0] = new SqlParameter("@out_ClientReportnumb", SqlDbType.VarChar, 50);
                        param[0].Value = txtCReportNumb.Text;

                        param[1] = new SqlParameter("@out_ClientName", SqlDbType.NVarChar, 100);
                        param[1].Value = txtCname.Text;

                        cmd.Parameters.AddRange(param);
                        cn.Open();
                        cmd.ExecuteNonQuery();
                        cn.Close();
                        AppMsg.Show("تمت إضافة العميل بنجاح", "تمت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtCname.Enabled = false;
                        txtCReportNumb.Enabled = false;
                        btnAdd.Enabled = false;
                        gbCash.Enabled = true;
                        btnLookUpProd.Enabled = true;
                        pItems.Enabled = true;
                        EnableBarcodeEntry();

                        lblCReport.Text = txtCReportNumb.Text;
                    }
                }
                catch (Exception ex)
                {
                    AppMsg.Show(ex.Message);
                }
                finally
                {
                    cn.Close();
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
        }

        private void btncanOrder_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                if (AppMsg.Show("هل تريد إلغاء هذه العملية؟", stitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    cm = new SqlCommand("DELETE FROM tblCash WHERE transno = @transno AND C_Status = 'Pending'", cn);
                    cm.Parameters.AddWithValue("@transno", lblTranNo.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    AppMsg.Show("تم إلغاء العملية بنجاح", stitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCart();
                    txtBarcode.Clear();
                    ResetQtyToDefault();
                    if (pItems.Enabled)
                        txtBarcode.Focus();
                }
            }
        }

        private void txtCReportNumb_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                cn.Open();
                if (txtCReportNumb.Text != "")
                {
                    string query = " SELECT * FROM tblClient WHERE out_ClientReportnumb = @out_ClientReportnumb";
                    SqlCommand cmd = new SqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("@out_ClientReportnumb", txtCReportNumb.Text);
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        txtCname.Text = dr.GetValue(1).ToString();
                        txtCname.ReadOnly = true;
                        gbCash.Enabled = true;
                        pItems.Enabled = true;
                        btnLookUpProd.Enabled = true;
                        btnAdd.Enabled = false;
                        txtCReportNumb.Enabled = false;
                        lblCReport.Text = txtCReportNumb.Text;
                        EnableBarcodeEntry();
                    }
                    cn.Close();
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
                    if (hascart) { gbOrder.Enabled = true; }
                    else { gbOrder.Enabled = false; }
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
                AppMsg.Show("ابدأ عملية البيع أولًا (أدخل رقم العميل)", stitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                        AppMsg.Show("من فضلك أدخل كمية صحيحة قبل المسح (رقم أكبر من صفر)", stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtQty.Text = "1";
                        txtQty.Focus();
                        txtQty.SelectAll();
                        return;
                    }

                    if (requestedQty > 9999)
                    {
                        AppMsg.Show("الكمية كبيرة جدًا. الحد الأقصى 9999", stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        AppMsg.Show("كود الصنف غير موجود أو بدون كمية متاحة: " + barcode, stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtBarcode.SelectAll();
                        return;
                    }

                    if (totalAvailable < requestedQty)
                    {
                        cn.Close();
                        AppMsg.Show("الكمية غير كافية. المتاح إجماليًا: " + totalAvailable + " — المطلوب: " + requestedQty, stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        AppMsg.Show("تعذر إضافة الصنف للسلة", stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (remain > 0)
                    {
                        AppMsg.Show("تم إضافة " + added + " فقط من أصل " + requestedQty + " (الكمية المتاحة أقل من المطلوب)", stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    txtBarcode.Clear();
                    ResetQtyToDefault();
                    txtBarcode.Focus();
                }
                catch (Exception ex)
                {
                    cn.Close();
                    AppMsg.Show(ex.Message, stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                finally
                {
                    cn.Close();
                }
            }
        }

        private void dgvCash_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string colName = dgvCash.Columns[e.ColumnIndex].Name;

            if (colName == "Delete")
            {
                if (AppMsg.Show("هل تريد حذف هذا الصنف من السلة؟", stitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection cn = new SqlConnection(CS))
                    {
                        cn.Open();
                        cm = new SqlCommand("DELETE FROM tblCash WHERE Cash_id = @id AND C_Status = 'Pending'", cn);
                        cm.Parameters.AddWithValue("@id", dgvCash.Rows[e.RowIndex].Cells[1].Value.ToString());
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }
                    AppMsg.Show("تم الحذف بنجاح", stitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCart();
                }
            }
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
            LayoutCashPanels();
        }

        private void btnLookUpProd_Click_1(object sender, EventArgs e)
        {
            LookUpProducts lookUp = new LookUpProducts(this);
            lookUp.loadprod();
            lookUp.ShowDialog();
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
                AppMsg.Show("لا توجد أصناف في السلة", stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string confirmMsg = printReceipt
                ? "هل تريد تأكيد هذه العملية وطباعة الريسيت؟"
                : "هل تريد تأكيد هذه العملية؟";

            if (AppMsg.Show(confirmMsg, stitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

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

                    tran.Commit();

                    AuditLog.Write(printReceipt ? "SaleConfirmPrint" : "SaleConfirm", "Cash", lblTranNo.Text,
                        "أصناف: " + dgvCash.Rows.Count + " | الإجمالي: " + lbltotal.Text);

                    if (printReceipt)
                    {
                        Reciept recept = new Reciept(this);
                        recept.LoadRecept();
                        recept.ShowDialog();
                    }

                    AppMsg.Show("تمت العملية بنجاح", stitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    AppMsg.Show("تم إلغاء العملية بالكامل:\n" + ex.Message, stitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvCash_Validating(object sender, CancelEventArgs e)
        {
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            txtCname.Text = "";
            txtCReportNumb.Text = "";
            txtCname.ReadOnly = false;
            gbCash.Enabled = false;

            txtCname.Enabled = true;
            pItems.Enabled = false;
            txtCReportNumb.Enabled = true;
            btnLookUpProd.Enabled = false;
            btnAdd.Enabled = true;
            txtBarcode.Clear();
            ResetQtyToDefault();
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
        }
    }
}
