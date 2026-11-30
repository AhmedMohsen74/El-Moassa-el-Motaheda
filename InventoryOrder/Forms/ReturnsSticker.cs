using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using InventoryOrder.Classes;
using Microsoft.Reporting.WinForms;

namespace InventoryOrder.Forms
{
    public partial class ReturnsSticker : Form
    {
        string CS = Db.CS;
        Returns returnsForm;

        public ReturnsSticker(Returns f)
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) { e.Handled = true; Close(); }
            };
            returnsForm = f;
        }

        public void LoadReturnsSticker()
        {
            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + @"\Reports\rptReturns.rdlc";
                    this.reportViewer1.LocalReport.DataSources.Clear();

                    ReportParameter pStoreName = new ReportParameter("pStoreName", Param(returnsForm.txtname.Text));
                    ReportParameter pStoreCode = new ReportParameter("pStoreCode", Param(returnsForm.txtCode.Text));
                    ReportParameter pValue1 = new ReportParameter("pValue1", Param(returnsForm.txtValue1.Text));
                    ReportParameter pValue2 = new ReportParameter("pValue2", Param(returnsForm.txtValue2.Text));
                    ReportParameter pValue3 = new ReportParameter("pValue3", Param(returnsForm.txtValue3.Text));
                    ReportParameter pLabel1 = new ReportParameter("pLabel1", FormatLabel(returnsForm.txtLabel1.Text));
                    ReportParameter pLabel2 = new ReportParameter("pLabel2", FormatLabel(returnsForm.txtLabel2.Text));
                    ReportParameter pLabel3 = new ReportParameter("pLabel3", FormatLabel(returnsForm.txtLabel3.Text));

                    reportViewer1.LocalReport.SetParameters(pStoreName);
                    reportViewer1.LocalReport.SetParameters(pStoreCode);
                    reportViewer1.LocalReport.SetParameters(pValue1);
                    reportViewer1.LocalReport.SetParameters(pValue2);
                    reportViewer1.LocalReport.SetParameters(pValue3);
                    reportViewer1.LocalReport.SetParameters(pLabel1);
                    reportViewer1.LocalReport.SetParameters(pLabel2);
                    reportViewer1.LocalReport.SetParameters(pLabel3);

                    reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                    reportViewer1.ZoomMode = ZoomMode.Percent;
                    reportViewer1.ZoomPercent = 235;

                    System.Drawing.Printing.PageSettings pg = new System.Drawing.Printing.PageSettings();
                    pg.Margins.Top = 16;
                    pg.Margins.Bottom = 10;
                    pg.Margins.Left = 6;
                    pg.Margins.Right = 6;
                    pg.Landscape = false;
                    reportViewer1.SetPageSettings(pg);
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

        private static string Param(string value)
        {
            return string.IsNullOrEmpty(value) ? " " : value;
        }

        private static string FormatLabel(string label)
        {
            label = (label ?? "").Trim();
            if (string.IsNullOrEmpty(label)) return " ";
            if (label.EndsWith(":")) return " " + label;
            return " :" + label;
        }

        private void ReturnsSticker_Load(object sender, EventArgs e)
        {
            this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_PrintingBegin(object sender, ReportPrintEventArgs e)
        {
            e.PrinterSettings.DefaultPageSettings.Landscape = false;
        }
    }
}
