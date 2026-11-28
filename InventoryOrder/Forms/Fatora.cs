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
    public partial class Fatora : Form
    {
        SqlDataReader dr;
        public static string fatora_id;
        Classes.CLS_Fatora getfatora = new Classes.CLS_Fatora();
        public Fatora()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            //this.dgvfatora.DataSource = getfatora.loadFatora();
            Loadfatora();
        }
        string CS = Db.CS;

        private void button2_Click(object sender, EventArgs e)
        {
            Forms.FatoraModule f = new Forms.FatoraModule();
            f.ShowDialog();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (lblfatora.Text != "label2")
            {
                Forms.ProductModules fm = new Forms.ProductModules(lblfatora.Text);
                fm.ShowDialog();
            }
            else
            {
                AppMsg.Show("من فضلك اختار كود الفاتورة من الجدول");
            }
          
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Forms.FatoraModule d = new Forms.FatoraModule();
            txtfatoraSearch.Text = d.txtfatoraid.Text;       
        }

        private void txtfatora_TextChanged(object sender, EventArgs e)
        {
            Loadfatora();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            
        }

        #region method
        public void Loadfatora()
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                int i = 0;
                dgvfatora.Rows.Clear();

                // آخر فاتورة اتضافت تظهر الأول (حسب تاريخ الإضافة)
                string query = @"Select fat.Fatora_ID,
                                fat.Fatora_Date
                         from tblFatora as fat
                         where fat.f_status = 1 
                           and fat.Fatora_ID like @search
                         order by fat.Fatora_Date desc, fat.Fatora_ID desc";

                SqlCommand cm = new SqlCommand(query, cn);
                cm.Parameters.AddWithValue("@search", "%" + txtfatoraSearch.Text + "%");

                cn.Open();
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    dgvfatora.Rows.Add(i, dr[0].ToString(), dr[1].ToString());
                }
                dr.Close();
                cn.Close();
            }
        }
        #endregion

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvfatora_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvfatora.SelectedRows.Count != 0) 
            {
                fatora_id = dgvfatora.SelectedRows[0].Cells[1].Value.ToString();
                lblfatora.Text = fatora_id;
            }
        }

        private void btnUpdaFatora_Click(object sender, EventArgs e)
        {

        }

        private void dgvfatora_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dgvfatora.Columns[e.ColumnIndex].Name;
            if (colName == "View")
            {
                Forms.ReturnRealdataaboutfatora real = new Forms.ReturnRealdataaboutfatora(fatora_id);
                real.ShowDialog();
            }
        }

        private void btnDelfatora_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(CS)) 
            {
                try
                {
                    if (AppMsg.Show("هل تريد حذف الفاتورة؟\nسيتم إخفاء جميع الأصناف التابعة لهذه الفاتورة.", "حذف فاتورة", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        AppMsg.Show("تم إلغاء حذف الفاتورة", "حذف فاتورة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    string fatId = lblfatora.Text;
                    cn.Open();
                    SqlTransaction tran = cn.BeginTransaction();
                    try
                    {
                        SqlCommand cmd = new SqlCommand(
                            "UPDATE tblFatora SET f_status = 0 WHERE Fatora_ID = @id", cn, tran);
                        cmd.Parameters.AddWithValue("@id", fatId);
                        cmd.ExecuteNonQuery();

                        SqlCommand cmd2 = new SqlCommand(
                            "UPDATE tblProduct SET f_status = 0 WHERE fatora_id = @id", cn, tran);
                        cmd2.Parameters.AddWithValue("@id", fatId);
                        cmd2.ExecuteNonQuery();

                        tran.Commit();
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        throw;
                    }

                    AuditLog.Write("FatoraDelete", "Fatora", fatId, "حذف الفاتورة وأصنافها");
                    AppMsg.Show("تم حذف الفاتورة بنجاح", "حذف فاتورة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Loadfatora();
                    Classes.CLS_Products cs = new Classes.CLS_Products();
                    cs.loadproducts();
                }
                catch(Exception ex)
                {
                    AppMsg.Show("تعذر حذف الفاتورة:\n" + ex.Message, "حذف فاتورة", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    cn.Close();
                }
            }
        }

        private async void btnprintFatoras_Click(object sender, EventArgs e)
        {
            Reports reports = null;
            await ButtonLoader.RunAsync(btnprintFatoras, () =>
            {
                reports = new Reports("");
                reports.LoadFatora();
            }, "جاري التجهيز...");

            if (reports != null)
                reports.ShowDialog();
        }
    }
}
