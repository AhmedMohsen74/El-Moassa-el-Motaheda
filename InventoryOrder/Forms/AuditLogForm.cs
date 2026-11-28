using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class AuditLogForm : Form
    {
        public AuditLogForm()
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            ApplyExcelIcon();
        }

        private void ApplyExcelIcon()
        {
            try
            {
                string iconPath = Path.Combine(Application.StartupPath, "images", "excel_icon.png");
                if (!File.Exists(iconPath))
                    iconPath = Path.Combine(Application.StartupPath, "excel_icon.png");
                if (!File.Exists(iconPath))
                    return;

                Image icon = Image.FromFile(iconPath);
                Image sized = new Bitmap(icon, new Size(40, 40));
                btnExport.Image = sized;
                btnExport.ImageAlign = ContentAlignment.MiddleCenter;
                btnExport.Text = "";
                btnExport.TextImageRelation = TextImageRelation.Overlay;
            }
            catch
            {
            }
        }

        private void AuditLogForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void AuditLogForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        private void txtUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                LoadData();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            chkDay.Checked = false;
            txtUser.Clear();
            LoadData();
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            if (dgv.Rows.Count == 0)
            {
                AppMsg.Show("لا توجد بيانات للتصدير", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ButtonLoader.RunAsync(btnExport, ExportToExcel, "جاري التصدير...");
        }

        private void ExportToExcel()
        {
            try
            {
                Microsoft.Office.Interop.Excel.Application XcelApp = new Microsoft.Office.Interop.Excel.Application();
                XcelApp.Application.Workbooks.Add(Type.Missing);
                Microsoft.Office.Interop.Excel.Worksheet sheet =
                    (Microsoft.Office.Interop.Excel.Worksheet)XcelApp.ActiveSheet;
                sheet.DisplayRightToLeft = true;
                sheet.Name = "سجل العمليات";

                List<int> cols = new List<int>();
                for (int c = 0; c < dgv.Columns.Count; c++)
                {
                    if (dgv.Columns[c].Visible)
                        cols.Add(c);
                }

                for (int i = 0; i < cols.Count; i++)
                    XcelApp.Cells[1, i + 1] = ExcelExport.Text(dgv.Columns[cols[i]].HeaderText);

                for (int r = 0; r < dgv.Rows.Count; r++)
                {
                    for (int j = 0; j < cols.Count; j++)
                        XcelApp.Cells[r + 2, j + 1] = ExcelExport.Text(dgv.Rows[r].Cells[cols[j]].Value);
                }

                XcelApp.Columns.AutoFit();
                XcelApp.Visible = true;
            }
            catch (Exception ex)
            {
                AppMsg.Show("تعذر التصدير إلى Excel. تأكد من تثبيت Microsoft Excel.\n" + ex.Message,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                DateTime? day = chkDay.Checked ? (DateTime?)dtDay.Value.Date : null;
                dgv.DataSource = AuditLog.Search(day, txtUser.Text);
            }
            catch (Exception ex)
            {
                AppMsg.Show("تعذر تحميل السجل:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
