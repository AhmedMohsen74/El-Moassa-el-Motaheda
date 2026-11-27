using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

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
        string CS = ConfigurationManager.ConnectionStrings["CS"].ConnectionString;
        public Cash()
        {
            InitializeComponent();
            GetTranNo();
            date.Text = DateTime.Now.ToShortDateString();
            gbCash.Enabled = false;
            pItems.Enabled = false;
            gbOrder.Enabled = false;
            btnLookUpProd.Enabled = false;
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
                        MessageBox.Show("قم بادخال البيانات ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                        MessageBox.Show("تمت إضافة العميل بنجاح", "تمت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtCname.Enabled = false;
                        txtCReportNumb.Enabled = false;
                        btnAdd.Enabled = false;
                        gbCash.Enabled = true;
                        btnLookUpProd.Enabled = true;
                        pItems.Enabled = true;

                        lblCReport.Text = txtCReportNumb.Text;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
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
                if (MessageBox.Show("هل تريد إلغاء هذه العملية؟", stitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    cm = new SqlCommand("DELETE FROM tblCash WHERE transno = @transno AND C_Status = 'Pending'", cn);
                    cm.Parameters.AddWithValue("@transno", lblTranNo.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("تم إلغاء العملية بنجاح", stitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCart();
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
                    }
                    cn.Close();
                }
            }
        }

        #region method
        public void ShowData(string query)
        {
            string CS = ConfigurationManager.ConnectionStrings["CS"].ConnectionString;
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
                    MessageBox.Show(ex.Message, stitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                                       AND c.C_Status = 'Pending'";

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
                    MessageBox.Show(ex.Message, stitle);
                }
                finally
                {
                    cn.Close();
                }
            }
        }
        #endregion

        public void AddToCart(int _pid, string _pcode, string _fatoracode, double _price, int _qty)
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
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
                        if (qty < (_qty + cart_qty))
                        {
                            MessageBox.Show("نفذت الكمية " + qty, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        cn.Open();
                        cm = new SqlCommand("UPDATE tblCash SET QTY = QTY + @qty WHERE Cash_id = @id", cn);
                        cm.Parameters.AddWithValue("@qty", _qty);
                        cm.Parameters.AddWithValue("@id", id);
                        cm.ExecuteNonQuery();
                        cn.Close();
                        txtBarcode.SelectionStart = 0;
                        txtBarcode.SelectionLength = txtBarcode.Text.Length;
                        LoadCart();
                    }
                    else
                    {
                        if (qty < _qty)
                        {
                            MessageBox.Show("غير قادر على التقديم. الكمية المتبقية في متناول اليد " + qty, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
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
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, stitle);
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

        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtBarcode.Text)) return;

                    int requestedQty;
                    if (!int.TryParse(txtQty.Text, out requestedQty) || requestedQty <= 0)
                    {
                        MessageBox.Show("من فضلك أدخل كمية صحيحة", stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // نفس الباركود ممكن يكون في أكتر من فاتورة:
                    // ناخد أقدم صف (FIFO حسب ID) اللي فيه كمية كافية
                    cn.Open();
                    string query = @"SELECT TOP 1 ID, Product_id, fatora_id, Product_SellPrice, product_QTY
                                     FROM tblProduct
                                     WHERE f_status = 1
                                       AND pf_status = 1
                                       AND Product_id = @barcode
                                       AND product_QTY >= @needQty
                                     ORDER BY ID ASC";
                    cm = new SqlCommand(query, cn);
                    cm.Parameters.AddWithValue("@barcode", txtBarcode.Text.Trim());
                    cm.Parameters.AddWithValue("@needQty", requestedQty);
                    dr = cm.ExecuteReader();

                    if (dr.Read())
                    {
                        qty = Convert.ToInt32(dr["product_QTY"]);
                        int _pid = Convert.ToInt32(dr["ID"]);
                        string _pcode = dr["Product_id"].ToString();
                        string _fatoracode = dr["fatora_id"].ToString();
                        double _price = Convert.ToDouble(dr["Product_SellPrice"]);
                        dr.Close();
                        cn.Close();

                        AddToCart(_pid, _pcode, _fatoracode, _price, requestedQty);
                        txtBarcode.Text = "";
                    }
                    else
                    {
                        dr.Close();

                        // لو مفيش صف فيه كمية كافية، نشوف هل الباركود موجود أصلًا
                        cm = new SqlCommand(@"SELECT COUNT(*) FROM tblProduct
                                              WHERE f_status = 1 AND pf_status = 1 AND Product_id = @barcode AND product_QTY > 0", cn);
                        cm.Parameters.AddWithValue("@barcode", txtBarcode.Text.Trim());
                        int availableRows = Convert.ToInt32(cm.ExecuteScalar());
                        cn.Close();

                        if (availableRows > 0)
                        {
                            MessageBox.Show("الكمية غير كافية في صف واحد. استخدم البحث لاختيار الفاتورة المناسبة أو قلل الكمية.", stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    cn.Close();
                    MessageBox.Show(ex.Message, stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                if (MessageBox.Show("Remove this item", "Remove item", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection cn = new SqlConnection(CS))
                    {
                        cn.Open();
                        cm = new SqlCommand("DELETE FROM tblCash WHERE Cash_id = @id AND C_Status = 'Pending'", cn);
                        cm.Parameters.AddWithValue("@id", dgvCash.Rows[e.RowIndex].Cells[1].Value.ToString());
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }
                    MessageBox.Show("تم الحذف بنجاح", stitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        }

        private void btnLookUpProd_Click_1(object sender, EventArgs e)
        {
            LookUpProducts lookUp = new LookUpProducts(this);
            lookUp.loadprod();
            lookUp.ShowDialog();
        }

        private void btnAddorder_Click(object sender, EventArgs e)
        {
            if (dgvCash.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد أصناف في السلة", stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل تريد تأكيد هذه العملية؟", stitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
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

                    Reciept recept = new Reciept(this);
                    recept.LoadRecept();
                    recept.ShowDialog();
                    MessageBox.Show("تمت العملية بنجاح", stitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    GetTranNo();
                    LoadCart();
                }
                catch (Exception ex)
                {
                    try { tran.Rollback(); } catch { }
                    MessageBox.Show("تم إلغاء العملية بالكامل:\n" + ex.Message, stitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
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
