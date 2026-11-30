using System;
using System.Globalization;
using System.Windows.Forms;
using InventoryOrder.Classes;
using System.Data.SqlClient;

namespace InventoryOrder.Forms
{
    public partial class ReturnRealdataaboutfatora : Form
    {
        string CS = Db.CS;
        string fatID;
        private bool _offeredEmptyAdd;
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public ReturnRealdataaboutfatora(string fatoraid)
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            button1.CausesValidation = false;
            CancelButton = button1;
            fatID = fatoraid;
            Loadfatora();
            lblfat.Text = fatID;
            Shown += ReturnRealdataaboutfatora_Shown;
        }

        private void ReturnRealdataaboutfatora_Shown(object sender, EventArgs e)
        {
            OfferAddIfEmpty();
        }

        private void OfferAddIfEmpty()
        {
            if (_offeredEmptyAdd || dgvReturn.Rows.Count > 0)
                return;

            _offeredEmptyAdd = true;
            if (AppMsg.Show(this,
                    "لا توجد أصناف في هذه الفاتورة.\nهل تريد إضافة أصناف الآن؟",
                    "فاتورة فارغة",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
            {
                btnAddProducts_Click(btnAddProducts, EventArgs.Empty);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnAddProducts_Click(object sender, EventArgs e)
        {
            string id = (fatID ?? lblfat.Text ?? "").Trim();
            if (string.IsNullOrEmpty(id) || id == "{?}")
            {
                AppMsg.Show(this, "رقم الفاتورة غير محدد", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (ProductModules pm = new ProductModules(id))
                pm.ShowDialog(this);

            Loadfatora();
        }

        public void Loadfatora()
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                int i = 0;

                // آخر منتج اتضاف في الفاتورة يظهر الأول
                string query = @"SELECT p.Product_id, p.product_Name, p.realQTY, p.product_QTY,
                                        p.Product_PurchPrice, p.Product_SellPrice, p.product_total
                                 FROM tblProduct AS p
                                 WHERE p.fatora_id = @fatora_id
                                   AND p.pf_status = 1
                                   AND p.f_status = 1
                                 ORDER BY p.ID DESC";
                SqlCommand cm = new SqlCommand(query, cn);
                cm.Parameters.AddWithValue("@fatora_id", fatID);
                dgvReturn.Rows.Clear();
                cn.Open();
                SqlDataReader dr;
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    dgvReturn.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString());
                }
                dr.Close();
                cn.Close();
            }

            UpdateTotals();
        }

        private void UpdateTotals()
        {
            int count = 0;
            decimal sumQty = 0;
            decimal sumTotal = 0;

            foreach (DataGridViewRow row in dgvReturn.Rows)
            {
                if (row.IsNewRow) continue;
                count++;

                // 4 = الكمية المتبقية ، 7 = الإجمالي
                if (TryParseNum(Convert.ToString(row.Cells[4].Value), out decimal qty))
                    sumQty += qty;
                if (TryParseNum(Convert.ToString(row.Cells[7].Value), out decimal total))
                    sumTotal += total;
            }

            if (lblTotals != null)
            {
                lblTotals.Text = count == 0
                    ? "لا توجد أصناف في هذه الفاتورة"
                    : "الأصناف: " + count +
                      "  |  الكمية المتبقية: " + sumQty.ToString("0.##", Inv) +
                      "  |  الإجمالي: " + sumTotal.ToString("0.00", Inv);
            }
        }

        private static bool TryParseNum(string text, out decimal value)
        {
            text = (text ?? "").Trim().Replace(',', '.');
            return decimal.TryParse(text, NumberStyles.Any, Inv, out value);
        }

        private void dgvReturn_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            OpenEditProduct(dgvReturn.Rows[e.RowIndex]);
        }

        private void OpenEditProduct(DataGridViewRow row)
        {
            if (row == null || row.IsNewRow)
                return;

            string prodId = Convert.ToString(row.Cells[1].Value);
            string id = (fatID ?? lblfat.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(prodId) || string.IsNullOrWhiteSpace(id))
            {
                AppMsg.Show(this, "تعذر تحديد الصنف", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UpdateProducts p = new UpdateProducts();
            p.txtFatId.Text = id;
            p.txtID.Text = prodId;
            p.txtname.Text = Convert.ToString(row.Cells[2].Value);
            p.txtrealQTY.Text = Convert.ToString(row.Cells[3].Value);
            p.txtQTY.Text = Convert.ToString(row.Cells[4].Value);
            p.txtpurch.Text = Convert.ToString(row.Cells[5].Value);
            p.txtsell.Text = Convert.ToString(row.Cells[6].Value);
            p.txttotal.Text = Convert.ToString(row.Cells[7].Value);
            p.Text = "تحديث المنتج: " + prodId;
            p.txtFatId.ReadOnly = true;
            p.txtID.ReadOnly = true;

            p.ShowDialog(this);
            Loadfatora();
        }

        private async void btnprint_Click(object sender, EventArgs e)
        {
            if (dgvReturn.Rows.Count == 0)
            {
                if (AppMsg.Show(this,
                        "لا توجد أصناف للطباعة.\nهل تريد إضافة أصناف الآن؟",
                        "فاتورة فارغة",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnAddProducts_Click(btnAddProducts, EventArgs.Empty);
                }
                return;
            }

            string param = lblfat.Text;
            string safeFatId = (lblfat.Text ?? "").Replace("'", "''");
            string query = @"SELECT p.Product_id, p.product_Name, p.realQTY, p.product_QTY,
                                    p.Product_PurchPrice, p.Product_SellPrice, p.product_total
                             FROM tblProduct AS p
                             WHERE p.fatora_id = '" + safeFatId + @"'
                               AND p.pf_status = 1
                               AND p.f_status = 1
                             ORDER BY p.ID DESC";

            Reports report = null;
            await ButtonLoader.RunAsync(btnprint, () =>
            {
                report = new Reports(fatID);
                report.LoadFatoraItems(query, param);
            }, "جاري التجهيز...");

            if (report != null)
                report.ShowDialog(this);
        }
    }
}
