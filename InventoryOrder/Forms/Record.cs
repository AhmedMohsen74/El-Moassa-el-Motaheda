using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class Record : Form
    {
        string CS = Db.CS;
        SqlDataReader dr;
        public Record()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            AcceptButton = btnLoadSoldItems;
            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) { e.Handled = true; Close(); }
            };
            Shown += (s, e) => LoadSoldItems();
        }

        private void btnLoadCancel_Click(object sender, EventArgs e)
        {
        }

        public void LoadSoldItems()
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    dgvSoldItems.Rows.Clear();
                    int i = 0;
                    cn.Open();

                    string query = @"SELECT p.fatora_id, c.product_id, p.product_Name, c.price,
                                            SUM(c.QTY) AS qty, SUM(c.total) AS Total
                                     FROM tblCash AS c
                                     INNER JOIN tblProduct AS p
                                       ON c.ProductID = p.ID
                                      AND c.product_id = p.Product_id
                                      AND c.fatora_id = p.fatora_id
                                     WHERE c.C_Status = 'Sold'
                                       AND CONVERT(date, c.sdate) BETWEEN @from AND @to
                                     GROUP BY p.fatora_id, c.product_id, p.product_Name, c.price
                                     ORDER BY p.fatora_id, c.product_id";

                    SqlCommand cmd = new SqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("@from", dtFromSoldItems.Value.Date);
                    cmd.Parameters.AddWithValue("@to", dtToSoldItems.Value.Date);
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        i++;
                        dgvSoldItems.Rows.Add(
                            i,
                            dr["fatora_id"].ToString(),
                            dr["product_id"].ToString(),
                            dr["product_Name"].ToString(),
                            double.Parse(dr["price"].ToString()).ToString("#,##0.00"),
                            dr["qty"].ToString(),
                            double.Parse(dr["Total"].ToString()).ToString("#,##0.00"));
                    }
                    dr.Close();
                    cn.Close();

                    cn.Open();
                    cmd = new SqlCommand(@"SELECT ISNULL(SUM(total),0)
                                          FROM tblCash
                                          WHERE C_Status = 'Sold'
                                            AND CONVERT(date, sdate) BETWEEN @from AND @to", cn);
                    cmd.Parameters.AddWithValue("@from", dtFromSoldItems.Value.Date);
                    cmd.Parameters.AddWithValue("@to", dtToSoldItems.Value.Date);
                    lblTotal.Text = double.Parse(cmd.ExecuteScalar().ToString()).ToString("#,##0.00");
                    cn.Close();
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

        private void btnLoadSoldItems_Click_2(object sender, EventArgs e)
        {
            LoadSoldItems();
        }

        private async void btnPrintSoldItems_Click(object sender, EventArgs e)
        {
            string param = "From : " + dtFromSoldItems.Value.ToString("dd/MM/yyyy") + " To : " + dtToSoldItems.Value.ToString("dd/MM/yyyy");
            string from = dtFromSoldItems.Value.ToString("yyyy-MM-dd");
            string to = dtToSoldItems.Value.ToString("yyyy-MM-dd");

            string query = @"SELECT p.fatora_id, c.product_id, p.product_Name, c.price,
                                    SUM(c.QTY) AS qty, SUM(c.total) AS Total
                             FROM tblCash AS c
                             INNER JOIN tblProduct AS p
                               ON c.ProductID = p.ID
                              AND c.product_id = p.Product_id
                              AND c.fatora_id = p.fatora_id
                             WHERE c.C_Status = 'Sold'
                               AND CONVERT(date, c.sdate) BETWEEN '" + from + "' AND '" + to + @"'
                             GROUP BY p.fatora_id, c.product_id, p.product_Name, c.price";

            Reports report = null;
            await ButtonLoader.RunAsync(btnPrintSoldItems, () =>
            {
                report = new Reports("");
                report.LoadSoldItems(query, param);
            }, "جاري التجهيز...");

            if (report != null)
                report.ShowDialog();
        }
    }
}
