/*using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace InventoryOrder.Forms
{
    public partial class Qty : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        private string pcode;
        private double price;
        private String transno;
        private string fatoracode;
        private int prodid;

        string stitle = "المؤسسة المتحدة";
        string CS = ConfigurationManager.ConnectionStrings["CS"].ConnectionString;

        private int qty;
        Cash cash;
        public Qty(Cash c)
        {
            InitializeComponent();
            cash = c;
        }

        private void Qty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        public void ProductDetails(int prodid , string fatoracode ,string pcode, double price, string transno, int qty)
        {
            this.prodid = prodid;
            this.fatoracode = fatoracode;
            this.pcode = pcode;
            this.price = price;
            this.transno = transno;
            this.qty = qty;
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

            using (SqlConnection cn = new SqlConnection(CS))
            {
                if ((e.KeyChar == 13) && (txtQty.Text != string.Empty))
                {
                    try
                    {
                        string id = "";
                        int cart_qty = 0;
                        bool found = false;
                        cn.Open();
                        cm = new SqlCommand(" SELECT * FROM tblCash WHERE transno = @transno AND product_id = @product_id", cn);
                        cm.Parameters.AddWithValue("@transno", transno);
                        cm.Parameters.AddWithValue("@product_id", pcode);
                        dr = cm.ExecuteReader();
                        dr.Read();
                        if (dr.HasRows)
                        {
                            id = dr["Cash_id"].ToString();
                            cart_qty = int.Parse(dr["QTY"].ToString());
                            found = true;
                        }
                        else found = false;
                        dr.Close();
                        cn.Close();

                        if (found)
                        {
                            // التحقق من أن الكمية المطلوبة + الكمية الموجودة في السلة لا تتجاوز الكمية المتاحة
                            if (qty < (int.Parse(txtQty.Text) + cart_qty))
                            {
                                MessageBox.Show("الكمية المتاحة: " + qty + " - الكمية في السلة: " + cart_qty + " - الكمية المطلوبة غير كافية", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            else
                            {
                                cn.Open();
                                cm = new SqlCommand("Update tblCash set QTY = (QTY + @qty) Where Cash_id = @id", cn);
                                cm.Parameters.AddWithValue("@qty", int.Parse(txtQty.Text));
                                cm.Parameters.AddWithValue("@id", id);
                                cm.ExecuteNonQuery();
                                cn.Close();
                                cash.txtBarcode.Clear();
                                cash.txtBarcode.Focus();
                                cash.LoadCart();
                                this.Close();
                            }
                        }
                        else
                        {
                            // عند إضافة منتج جديد، التحقق من الكمية المتاحة فقط
                            if (qty < int.Parse(txtQty.Text))
                            {
                                MessageBox.Show("الكمية المتاحة: " + qty + " - الكمية المطلوبة غير كافية", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            cn.Open();
                            cm = new SqlCommand("INSERT INTO tblCash(ProductID, transno, out_ClientReportnumb, product_id, price, QTY , sdate , fatora_id)VALUES(@ProductID, @transno, @out_ClientReportnumb, @product_id, @price, @QTY, @sdate, @fatora_id)", cn);
                            cm.Parameters.AddWithValue("@ProductID", prodid);
                            cm.Parameters.AddWithValue("@transno", cash.lblTranNo.Text);
                            cm.Parameters.AddWithValue("@out_ClientReportnumb", cash.lblCReport.Text);
                            cm.Parameters.AddWithValue("@product_id", pcode);
                            cm.Parameters.AddWithValue("@price", price);
                            cm.Parameters.AddWithValue("@QTY", int.Parse(txtQty.Text));
                            cm.Parameters.AddWithValue("@sdate", DateTime.Now);
                            cm.Parameters.AddWithValue("@fatora_id", fatoracode);
                            cm.ExecuteNonQuery();
                            cn.Close();
                            cash.txtBarcode.Clear();
                            cash.txtBarcode.Focus();
                            cash.LoadCart();
                            this.Close();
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
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                if (txtQty.Text != string.Empty)
                {
                    try
                    {
                        string id = "";
                        int cart_qty = 0;
                        bool found = false;
                        cn.Open();
                        cm = new SqlCommand(" SELECT * FROM tblCash WHERE transno = @transno AND product_id = @product_id AND fatora_id = @fatora_id ", cn);
                        cm.Parameters.AddWithValue("@transno", transno);
                        cm.Parameters.AddWithValue("@product_id", pcode);
                        cm.Parameters.AddWithValue("@fatora_id", fatoracode);

                        dr = cm.ExecuteReader();
                        dr.Read();
                        if (dr.HasRows)
                         {
                            id = dr["Cash_id"].ToString();
                            cart_qty = int.Parse(dr["QTY"].ToString());
                            found = true;
                         }
                        else
                           {
                            found = false;
                         }

                        dr.Close();
                        cn.Close();
                        if (found)
                        {
                            // التحقق من أن الكمية المطلوبة + الكمية الموجودة في السلة لا تتجاوز الكمية المتاحة
                            if (qty < (int.Parse(txtQty.Text) + cart_qty))
                            {
                                MessageBox.Show("الكمية المتاحة: " + qty + " - الكمية في السلة: " + cart_qty + " - الكمية المطلوبة غير كافية", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            cn.Open();
                            cm = new SqlCommand("Update tblCash set QTY = (QTY + @qty) Where Cash_id = @id", cn);
                            cm.Parameters.AddWithValue("@qty", int.Parse(txtQty.Text));
                            cm.Parameters.AddWithValue("@id", id);
                            cm.ExecuteNonQuery();
                            cn.Close();
                            cash.txtBarcode.Clear();
                            cash.txtBarcode.Focus();
                            cash.LoadCart();
                            this.Close();
                        }
                        else
                        {
                            // عند إضافة منتج جديد، التحقق من الكمية المتاحة فقط
                            if (qty < int.Parse(txtQty.Text))
                            {
                                MessageBox.Show("الكمية المتاحة: " + qty + " - الكمية المطلوبة غير كافية", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            cn.Open();
                            cm = new SqlCommand("INSERT INTO tblCash(ProductID, transno, out_ClientReportnumb, product_id, price, QTY , sdate , fatora_id)VALUES(@ProductID, @transno, @out_ClientReportnumb, @product_id, @price, @QTY, @sdate, @fatora_id)", cn);
                            cm.Parameters.AddWithValue("@ProductID", prodid);
                            cm.Parameters.AddWithValue("@transno", cash.lblTranNo.Text);
                            cm.Parameters.AddWithValue("@out_ClientReportnumb", cash.lblCReport.Text);
                            cm.Parameters.AddWithValue("@product_id", pcode);
                            cm.Parameters.AddWithValue("@price", price);
                            cm.Parameters.AddWithValue("@QTY", int.Parse(txtQty.Text));
                            cm.Parameters.AddWithValue("@sdate", DateTime.Now);
                            cm.Parameters.AddWithValue("@fatora_id", fatoracode);
                            cm.ExecuteNonQuery();
                            cn.Close();
                            cash.txtBarcode.Clear();
                            cash.txtBarcode.Focus();
                            cash.LoadCart();
                            this.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, stitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        cn.Close();
                    }
                }
            }
        }
    }
}
*/

using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventoryOrder.Forms
{
    public partial class Qty : Form
    {
        private string pcode;
        private double price;
        private string transno;
        private string fatoracode;
        private int prodid;
        private int qty; // الكمية المتاحة في المخزن

        string stitle = "المؤسسة المتحدة";
        string CS = ConfigurationManager.ConnectionStrings["CS"].ConnectionString;

        Cash cash;

        public Qty(Cash c)
        {
            InitializeComponent();
            cash = c;
        }

        private void Qty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }

        public void ProductDetails(int prodid, string fatoracode, string pcode, double price, string transno, int qty)
        {
            this.prodid = prodid;
            this.fatoracode = fatoracode;
            this.pcode = pcode;
            this.price = price;
            this.transno = transno;
            this.qty = qty;
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام فقط (بدون -)
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

            if (e.KeyChar == (char)Keys.Enter)
            {
                SaveQty();
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            SaveQty();
        }

        // ===========================
        // الدالة الأساسية لحفظ الكمية
        // ===========================
        private void SaveQty()
        {

            if (string.IsNullOrWhiteSpace(txtQty.Text))
                return;

            if (!int.TryParse(txtQty.Text, out int requestedQty))
            {
                MessageBox.Show("من فضلك أدخل رقم صحيح", stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (requestedQty <= 0)
            {
                MessageBox.Show("الكمية يجب أن تكون أكبر من صفر", stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQty.Focus();
                txtQty.SelectAll();
                return;
            }
            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    string cashId = "";
                    int cartQty = 0;
                    bool found = false;

                    cn.Open();

                    SqlCommand checkCmd = new SqlCommand(
                        @"SELECT Cash_id, QTY 
                          FROM tblCash 
                          WHERE transno = @transno 
                          AND product_id = @product_id 
                          AND fatora_id = @fatora_id", cn);

                    checkCmd.Parameters.AddWithValue("@transno", transno);
                    checkCmd.Parameters.AddWithValue("@product_id", pcode);
                    checkCmd.Parameters.AddWithValue("@fatora_id", fatoracode);

                    SqlDataReader dr = checkCmd.ExecuteReader();
                    if (dr.Read())
                    {
                        cashId = dr["Cash_id"].ToString();
                        cartQty = Convert.ToInt32(dr["QTY"]);
                        found = true;
                    }
                    dr.Close();

                    // ===========================
                    // المنتج موجود في السلة
                    // ===========================
                    if (found)
                    {
                        if (qty < requestedQty + cartQty)
                        {
                            MessageBox.Show(
                                $"الكمية المتاحة: {qty}\nالكمية في السلة: {cartQty}\nالكمية المطلوبة غير كافية",
                                "Warning",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }

                        SqlCommand updateCmd = new SqlCommand(
                            "UPDATE tblCash SET QTY = QTY + @qty WHERE Cash_id = @id", cn);

                        updateCmd.Parameters.AddWithValue("@qty", requestedQty);
                        updateCmd.Parameters.AddWithValue("@id", cashId);
                        updateCmd.ExecuteNonQuery();
                    }
                    // ===========================
                    // المنتج جديد في السلة
                    // ===========================
                    else
                    {
                        if (qty < requestedQty)
                        {
                            MessageBox.Show(
                                $"الكمية المتاحة: {qty}\nالكمية المطلوبة غير كافية",
                                "Warning",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }

                        SqlCommand insertCmd = new SqlCommand(
                            @"INSERT INTO tblCash
                              (ProductID, transno, out_ClientReportnumb, product_id, price, QTY, sdate, fatora_id)
                              VALUES
                              (@ProductID, @transno, @out_ClientReportnumb, @product_id, @price, @QTY, @sdate, @fatora_id)", cn);

                        insertCmd.Parameters.AddWithValue("@ProductID", prodid);
                        insertCmd.Parameters.AddWithValue("@transno", cash.lblTranNo.Text);
                        insertCmd.Parameters.AddWithValue("@out_ClientReportnumb", cash.lblCReport.Text);
                        insertCmd.Parameters.AddWithValue("@product_id", pcode);
                        insertCmd.Parameters.AddWithValue("@price", price);
                        insertCmd.Parameters.AddWithValue("@QTY", requestedQty);
                        insertCmd.Parameters.AddWithValue("@sdate", DateTime.Now);
                        insertCmd.Parameters.AddWithValue("@fatora_id", fatoracode);

                        insertCmd.ExecuteNonQuery();
                    }

                    // ===========================
                    // تحديث الواجهة
                    // ===========================
                    cash.txtBarcode.Clear();
                    cash.txtBarcode.Focus();
                    cash.LoadCart();
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, stitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
