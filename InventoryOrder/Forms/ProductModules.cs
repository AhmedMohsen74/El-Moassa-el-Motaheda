using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryOrder.Classes;
using System.Data.SqlClient;

namespace InventoryOrder.Forms
{
    public partial class ProductModules : Form
    {
        public string state = "add";
        string CS = Db.CS;
        public string fat_id;
        string title = "المؤسسة المتحدة للتكيف";
        private bool _updatingFromPurch;

        public ProductModules(string fatora_ID)
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            fat_id = fatora_ID;
        }

        /// <summary>الإجمالي = الكمية × سعر الشراء فقط (مش سعر البيع).</summary>
        private void RecalcTotal()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtpurch.Text) || string.IsNullOrWhiteSpace(txtQTY.Text))
                {
                    txttotal.Clear();
                    return;
                }

                if (!double.TryParse(txtpurch.Text, out double purch) || !int.TryParse(txtQTY.Text, out int qty))
                    return;

                txttotal.Text = (purch * qty).ToString("0.00");
            }
            catch
            {
                // تجاهل الأخطاء أثناء الكتابة
            }
        }

        private void ProductModules_Load(object sender, EventArgs e)
        {
            txtpurch.Enabled = false;
            txtQTY.Enabled = false;
            txtpurch.Enabled = false;
            txtsell.Enabled = false;
            txttotal.Enabled = false;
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
            txtID.Clear();
            txtname.Clear();
            txtpurch.Text = "0";
            txtQTY.Text = "0";
            txtsell.Clear();
            txttotal.Clear();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            if (fat_id == "mohsen")
            {
                txtFatId.Text = FatoraModule.Fatid;
            }
            else
            {
                txtFatId.Text = fat_id;
            }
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
          //  e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void txtQTY_KeyPress(object sender, KeyPressEventArgs e)
        {
            //e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void txtpurch_KeyPress(object sender, KeyPressEventArgs e)
        {
            //// only allow digit number
            //if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            //{
            //    e.Handled = true;
            //}
            //// only allow one decimal 
            //if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            //{
            //    e.Handled = true;
            //}
        }

        private void txtID_Validated_1(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                if (state == "add")
                {
                    SqlDataReader dr;
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    string quey = "SELECT * FROM tblProduct WHERE Product_id ='" + txtID.Text + "' AND" +
                        " fatora_id = '" + txtFatId.Text + "' AND pf_status = 1 and f_status = 1";
                    SqlCommand cmd = new SqlCommand(quey, cn);
                    cn.Open();
                    dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        AppMsg.Show("هذا المنتج قد تم اضافته مسبقاً في هذة الفاتورة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtID.Text = "";
                        txtpurch.Enabled = false;
                        txtQTY.Enabled = false;
                        txtpurch.Enabled = false;
                        txtsell.Enabled = false;
                        txttotal.Enabled = false;
                    }
                    else
                    {
                        txtpurch.Enabled = true;
                        txtQTY.Enabled = true;
                        txtpurch.Enabled = true;
                        txtsell.Enabled = true;
                        txttotal.Enabled = true;
                    }
                    cn.Close();
                    dr.Close();
                }
            }
        }

        private void txtID_KeyUp(object sender, KeyEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                txtname.Clear();
                return;
            }

            using (SqlConnection cn = new SqlConnection(CS))
            {
                string query = @"SELECT TOP 1 product_Name 
                         FROM tblProduct 
                         WHERE Product_id = @pid";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@pid", txtID.Text);

                cn.Open();
                object result = cmd.ExecuteScalar();
                cn.Close();

                if (result != null)
                {
                    txtname.Text = result.ToString();
                    txtname.ReadOnly = true;
                }
                else
                {
                    txtname.Clear();
                    txtname.ReadOnly = false;
                }
            }
        }

        private void txtFatId_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtID_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void txtID_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void txtQTY_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void txtpurch_KeyPress_1(object sender, KeyPressEventArgs e)
        {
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

        private void txtpurch_Validated(object sender, EventArgs e)
        {

        }

        private void txtpurch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(txtpurch.Text) && double.TryParse(txtpurch.Text, out double purch))
                {
                    _updatingFromPurch = true;
                    try
                    {
                        // اقتراح سعر البيع (+14%) — بدون ما يغيّر الإجمالي
                        txtsell.Text = (purch + (purch * 0.14)).ToString("0.00");
                    }
                    finally
                    {
                        _updatingFromPurch = false;
                    }
                }
                else if (string.IsNullOrWhiteSpace(txtpurch.Text))
                {
                    _updatingFromPurch = true;
                    try { txtsell.Clear(); }
                    finally { _updatingFromPurch = false; }
                }

                RecalcTotal();
            }
            catch
            {
                // تجاهل الأخطاء أثناء الكتابة
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    if (txtID.Text == "" || txtname.Text == "" || txtQTY.Text == "" || txtpurch.Text == "" || txtFatId.Text == "")
                    {
                        AppMsg.Show("قم بادخال البيانات ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        string query = "InsertProduct";
                        SqlCommand cmd = new SqlCommand(query, cn);
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlParameter[] param = new SqlParameter[9];

                        param[0] = new SqlParameter("@fatora_id", SqlDbType.VarChar, 50);

                        if (fat_id == "mohsen")
                        {
                            param[0].Value = FatoraModule.Fatid;
                            txtFatId.Text = FatoraModule.Fatid;
                        }
                        else
                        {
                            param[0].Value = fat_id;
                            txtFatId.Text = fat_id;
                        }
                        param[1] = new SqlParameter("@Product_id", SqlDbType.VarChar, 50);
                        param[1].Value = txtID.Text;

                        param[2] = new SqlParameter("@product_Name", SqlDbType.NVarChar, 100);
                        param[2].Value = txtname.Text;

                        param[3] = new SqlParameter("@product_QTY", SqlDbType.Int);
                        param[3].Value = txtQTY.Text;

                        param[4] = new SqlParameter("@realQTY", SqlDbType.Int);
                        param[4].Value = txtQTY.Text;

                        param[5] = new SqlParameter("@Product_PurchPrice", SqlDbType.VarChar, 100);
                        param[5].Value = txtpurch.Text;

                        param[6] = new SqlParameter("@Product_SellPrice", SqlDbType.VarChar, 100);
                        param[6].Value = txtsell.Text;

                        param[7] = new SqlParameter("@product_total", SqlDbType.VarChar, 100);
                        param[7].Value = txttotal.Text;

                        param[8] = new SqlParameter("@MinQty", SqlDbType.Int);
                        param[8].Value = AppSettings.GetDefaultMinQty();

                        cmd.Parameters.AddRange(param);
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
                            cmd2.Parameters.AddWithValue("@Fatora_id", txtFatId.Text);
                            cmd2.Parameters.AddWithValue("@Product_id", txtID.Text);
                            cmd2.ExecuteNonQuery();

                            tran.Commit();
                        }
                        catch
                        {
                            try { tran.Rollback(); } catch { }
                            throw;
                        }
                        finally
                        {
                            cn.Close();
                        }

                        AuditLog.Write("ProductAdd", "Product", txtID.Text, "فاتورة: " + txtFatId.Text + " | كمية: " + txtQTY.Text);
                        AppMsg.Show("تمت إضافة المنتج بنجاح", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Clear();
                    }
                }
                catch (Exception ex)
                {
                    AppMsg.Show("تعذر إضافة المنتج:\n" + ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
        }


        private void txtID_KeyUp_1(object sender, KeyEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                txtname.Clear();
                txtname.ReadOnly = false;

                txtpurch.Enabled = false;
                txtQTY.Enabled = false;
                txtsell.Enabled = false;
                txttotal.Enabled = false;

                return;
            }

            using (SqlConnection cn = new SqlConnection(CS))
            {
                cn.Open();

                // ✅ منع التكرار في نفس الفاتورة
                string checkQuery = @"SELECT COUNT(*) 
                              FROM tblProduct 
                              WHERE Product_id = @pid 
                                AND fatora_id = @fid 
                                AND pf_status = 1 
                                AND f_status = 1";

                SqlCommand checkCmd = new SqlCommand(checkQuery, cn);
                checkCmd.Parameters.AddWithValue("@pid", txtID.Text);
                checkCmd.Parameters.AddWithValue("@fid", txtFatId.Text);

                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    AppMsg.Show("هذا المنتج مضاف بالفعل في هذه الفاتورة", "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);

                    txtID.Clear();
                    txtname.Clear();

                    txtpurch.Enabled = false;
                    txtQTY.Enabled = false;
                    txtsell.Enabled = false;
                    txttotal.Enabled = false;

                    cn.Close();
                    return;
                }

                // ✅ جلب اسم المنتج
                string fillQuery = @"SELECT TOP 1 product_Name 
                             FROM tblProduct 
                             WHERE Product_id = @pid";

                SqlCommand fillCmd = new SqlCommand(fillQuery, cn);
                fillCmd.Parameters.AddWithValue("@pid", txtID.Text);

                object result = fillCmd.ExecuteScalar();

                if (result != null)
                {
                    txtname.Text = result.ToString();
                    txtname.ReadOnly = true;
                    // ✅ فتح الحقول فورًا
                    txtpurch.Enabled = true;
                    txtQTY.Enabled = true;
                    txtsell.Enabled = true;
                    txttotal.Enabled = true;
                }
                else
                {
                    txtname.Clear();
                    txtname.ReadOnly = false;
                }



                cn.Close();
            }
        }

        private void txtsell_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void txtsell_TextChanged(object sender, EventArgs e)
        {
            // سعر البيع مستقل عن الإجمالي — الإجمالي من الكمية × سعر الشراء فقط
            if (_updatingFromPurch)
                return;
        }


    }
}
