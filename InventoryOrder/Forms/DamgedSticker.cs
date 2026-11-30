using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryOrder.Classes;
using Microsoft.Reporting.WinForms;


namespace InventoryOrder.Forms
{
    public partial class DamgedSticker : Form
    {
        string CS = Db.CS;

        Damaged damge;
        public DamgedSticker(Damaged d)
        {
            InitializeComponent();
            FormUi.DisableResize(this);
            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) { e.Handled = true; Close(); }
            };
            damge = d;
        }
        public void LoadDamgedSticker()
        {
            //ReportDataSource rptDataSourece;
            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + @"\Reports\rptDamged.rdlc";
                    this.reportViewer1.LocalReport.DataSources.Clear();

                    DataSet1 ds = new DataSet1();
                    SqlDataAdapter da = new SqlDataAdapter();

                    ReportParameter pStoreName = new ReportParameter("pStoreName", Param(damge.txtname.Text));
                    ReportParameter pStoreCode = new ReportParameter("pStoreCode", Param(damge.txtCode.Text));
                    ReportParameter pClientReport = new ReportParameter("pClientReport", Param(damge.txtReport.Text));
                    ReportParameter pProductCode = new ReportParameter("pProductCode", Param(damge.txtProductid.Text));
                    ReportParameter pFatoraCode = new ReportParameter("pFatoraCode", Param(damge.txtFatoraid.Text));

                    reportViewer1.LocalReport.SetParameters(pStoreName);
                    reportViewer1.LocalReport.SetParameters(pStoreCode);
                    reportViewer1.LocalReport.SetParameters(pClientReport);
                    reportViewer1.LocalReport.SetParameters(pProductCode);
                    reportViewer1.LocalReport.SetParameters(pFatoraCode);

                    reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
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
                    cn.Close();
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

        void rpvInformes_PrintingBegin(object sender, ReportPrintEventArgs e)
        {
            e.PrinterSettings.DefaultPageSettings.Landscape = false;
        }
        private void DamgedSticker_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_PrintingBegin(object sender, ReportPrintEventArgs e)
        {
            e.PrinterSettings.DefaultPageSettings.Landscape = false;
        }
    }
}
