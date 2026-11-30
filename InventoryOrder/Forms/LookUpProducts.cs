using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class LookUpProducts : Form
    {
        string CS = Db.CS;
        Classes.CLS_Products bs = new Classes.CLS_Products();

        SqlDataReader dr;
        Cash cash;

        public LookUpProducts(Cash c)
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            cash = c;
            CancelButton = button1;
            KeyPreview = true;
            KeyDown += LookUpProducts_KeyDown;
            loadprod();
            Shown += (s, e) =>
            {
                txtSearch.Focus();
                txtSearch.SelectAll();
            };
        }

        private void LookUpProducts_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                Close();
            }
            else if (e.KeyCode == Keys.Enter && dgvproduct.Focused && dgvproduct.CurrentRow != null)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                OpenQtyForRow(dgvproduct.CurrentRow.Index);
            }
        }

        public void loadprod()
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                int i = 0;
                dgvproduct.Rows.Clear();
                string query = @"SELECT p.ID, p.fatora_id, p.Product_id, p.product_Name, p.Product_SellPrice, p.product_QTY
                                 FROM tblProduct AS p
                                 WHERE p.pf_status = 1
                                   AND p.f_status = 1
                                   AND CONCAT(p.fatora_id, p.Product_id, p.product_Name) LIKE @search
                                 ORDER BY p.ID DESC";
                SqlCommand cm = new SqlCommand(query, cn);
                cm.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
                cn.Open();
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    dgvproduct.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString());
                }
                dr.Close();
                cn.Close();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            loadprod();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void OpenQtyForRow(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvproduct.Rows.Count)
                return;

            var row = dgvproduct.Rows[rowIndex];
            using (Qty qty = new Qty(cash))
            {
                qty.ProductDetails(
                    int.Parse(row.Cells[1].Value.ToString()),
                    row.Cells[2].Value.ToString(),
                    row.Cells[3].Value.ToString(),
                    double.Parse(row.Cells[5].Value.ToString()),
                    cash.lblTranNo.Text,
                    int.Parse(row.Cells[6].Value.ToString()));
                qty.ShowDialog(this);
            }
        }

        private void dgvproduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string colName = dgvproduct.Columns[e.ColumnIndex].Name;
            if (colName == "Select")
                OpenQtyForRow(e.RowIndex);
        }

        private void dgvproduct_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            OpenQtyForRow(e.RowIndex);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            loadprod();
        }

        private void gbProducts_Enter(object sender, EventArgs e)
        {
        }
    }
}
