using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    /// <summary>
    /// Full client profile editor: name, phone, address, notes and status.
    /// </summary>
    public partial class ClientProfileDialog : Form
    {
        private readonly string _reportId;

        public ClientProfileDialog(string reportId)
        {
            _reportId = (reportId ?? "").Trim();
            InitializeComponent();
            Text = "ملف العميل: " + _reportId;
            KeyPreview = true;
            lblReport.Text = "رقم البلاغ: " + _reportId;
            LoadProfile();
        }

        private void ClientProfileDialog_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        private void LoadProfile()
        {
            try
            {
                BusinessSchema.Ensure();
                using (SqlConnection cn = new SqlConnection(Db.CS))
                using (SqlCommand cmd = new SqlCommand(@"
SELECT out_ClientName,
       ISNULL(ClientPhone, '') AS ClientPhone,
       ISNULL(ClientAddress, '') AS ClientAddress,
       ISNULL(ClientNotes, '') AS ClientNotes,
       ISNULL(ClientStatus, 1) AS ClientStatus
FROM dbo.tblClient
WHERE out_ClientReportnumb = @id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", _reportId);
                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtName.Text = Convert.ToString(dr["out_ClientName"]);
                            txtPhone.Text = Convert.ToString(dr["ClientPhone"]);
                            txtAddress.Text = Convert.ToString(dr["ClientAddress"]);
                            txtNotes.Text = Convert.ToString(dr["ClientNotes"]);
                            cmbStatus.SelectedIndex = Convert.ToInt32(dr["ClientStatus"]) == 0 ? 1 : 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, "تعذر تحميل ملف العميل:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                AppMsg.Show(this, "أدخل اسم العميل.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            try
            {
                BusinessSchema.Ensure();
                using (SqlConnection cn = new SqlConnection(Db.CS))
                using (SqlCommand cmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM dbo.tblClient WHERE out_ClientReportnumb = @id)
    UPDATE dbo.tblClient
    SET out_ClientName = @name,
        ClientPhone = @phone,
        ClientAddress = @address,
        ClientNotes = @notes,
        ClientStatus = @status
    WHERE out_ClientReportnumb = @id;
ELSE
    INSERT INTO dbo.tblClient
    (
        out_ClientReportnumb, out_ClientName, ClientPhone,
        ClientAddress, ClientNotes, ClientStatus
    )
    VALUES (@id, @name, @phone, @address, @notes, @status);", cn))
                {
                    cmd.Parameters.AddWithValue("@id", _reportId);
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@address", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text.Trim());
                    cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedIndex == 1 ? 0 : 1);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                AuditLog.Write("ClientProfileUpdate", "Client", _reportId,
                    "الاسم: " + txtName.Text.Trim() + " | الهاتف: " + txtPhone.Text.Trim() +
                    " | الحالة: " + cmbStatus.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                AppMsg.Show(this, "تعذر حفظ ملف العميل:\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
