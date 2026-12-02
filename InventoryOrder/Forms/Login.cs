using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using InventoryOrder.Classes;

namespace InventoryOrder.Forms
{
    public partial class Login : Form
    {
        string CS = Db.CS;
        SqlDataReader dr;
        public static string empname = "";
        public static string userRole = "موظف";
        public static bool IsAdmin => userRole == "مدير";

        private static readonly Color BrandDark = Color.FromArgb(22, 36, 52);
        private static readonly Color BrandMid = Color.FromArgb(32, 58, 86);
        private static readonly Color Accent = Color.FromArgb(41, 128, 185);

        public Login()
        {
            InitializeComponent();
            SetupHiddenQuickLogin();
            ApplyCompanyBrand();
            // Enter من اليوزر أو الباسورد = دخول
            AcceptButton = btnLogin;
            CancelButton = btnCancel;
            txtName.KeyDown += LoginFields_KeyDown;
            txtPassword.KeyDown += LoginFields_KeyDown;
            Shown += (s, e) =>
            {
                txtName.Focus();
                txtName.SelectAll();
            };
        }

        private void LoginFields_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.Handled = true;
            e.SuppressKeyPress = true;

            // على اليوزر ولو الباسورد فاضي → انقل للباسورد؛ غير كده دخول
            if (ReferenceEquals(sender, txtName) && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.Focus();
                txtPassword.SelectAll();
                return;
            }

            btnLogin.PerformClick();
        }

        private void ApplyCompanyBrand()
        {
            string company = null;
            try
            {
                using (SqlConnection cn = new SqlConnection(CS))
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 S_name FROM dbo.tblStore", cn))
                {
                    cn.Open();
                    object v = cmd.ExecuteScalar();
                    if (v != null && v != DBNull.Value)
                        company = v.ToString().Trim();
                }
            }
            catch
            {
            }

            if (string.IsNullOrWhiteSpace(company))
                company = AppSettings.GetCompanyName("المؤسسة المتحدة للتكيف");

            lblBrandTitle.Text = company;
            lblBrandTitle.AutoSize = true;
            brandPanel_Resize(brandPanel, EventArgs.Empty);
        }

        /// <summary>
        /// دخول سريع مخفي: ثلاث ضغطات متتالية أعلى شمال الجزء الغامق.
        /// الدخول ده خاص بمحسن ويمنحه صلاحية المدير.
        /// </summary>
        private int _quickLoginClicks;
        private DateTime _quickLoginLastClick = DateTime.MinValue;

        private void SetupHiddenQuickLogin()
        {
            brandPanel.MouseClick += BrandPanel_HiddenQuickLoginClick;
        }

        private void BrandPanel_HiddenQuickLoginClick(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || e.X > 30 || e.Y > 30)
            {
                _quickLoginClicks = 0;
                return;
            }

            if ((DateTime.Now - _quickLoginLastClick).TotalSeconds > 1.5)
                _quickLoginClicks = 0;

            _quickLoginLastClick = DateTime.Now;
            _quickLoginClicks++;

            if (_quickLoginClicks >= 3)
            {
                _quickLoginClicks = 0;
                QuickLogin();
            }
        }

        private void QuickLogin()
        {
            empname = "Mohsen";
            userRole = "مدير";
            try
            {
                using (SqlConnection cn = new SqlConnection(CS))
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT TOP 1 name FROM tbluser
                      WHERE username = N'Mohsen' OR name = N'Mohsen'
                      ORDER BY userID", cn))
                {
                    cn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value
                        && !string.IsNullOrWhiteSpace(result.ToString()))
                        empname = result.ToString();
                }
            }
            catch
            {
                empname = "Mohsen";
            }

            OpenMainForm();
        }

        private void CenterCard()
        {
            if (cardPanel == null || formPanel == null) return;

            // طول الكارت يتناسب مع المساحة مع هامش متساوي فوق وتحت
            int margin = 28;
            int targetHeight = Math.Max(520, formPanel.ClientSize.Height - (margin * 2));
            if (targetHeight > formPanel.ClientSize.Height - 16)
                targetHeight = Math.Max(480, formPanel.ClientSize.Height - 16);
            cardPanel.Height = targetHeight;

            cardPanel.Left = Math.Max(20, (formPanel.ClientSize.Width - cardPanel.Width) / 2);
            cardPanel.Top = Math.Max(margin, (formPanel.ClientSize.Height - cardPanel.Height) / 2);
            button4.Left = formPanel.ClientSize.Width - button4.Width - 14;
            button4.Top = 10;
        }

        private void formPanel_Resize(object sender, EventArgs e)
        {
            CenterCard();
        }

        private void brandPanel_Resize(object sender, EventArgs e)
        {
            pictureBox1.Left = Math.Max(0, (brandPanel.Width - pictureBox1.Width) / 2);
            lblBrandTitle.Left = Math.Max(10, (brandPanel.Width - lblBrandTitle.Width) / 2);
            lblBrandSub.Left = Math.Max(10, (brandPanel.Width - lblBrandSub.Width) / 2);
            lblBrandHint.Left = Math.Max(10, (brandPanel.Width - lblBrandHint.Width) / 2);
            lblBrandHint.Top = Math.Max(500, brandPanel.Height - 55);
        }

        private void BrandPanel_Paint(object sender, PaintEventArgs e)
        {
            var r = brandPanel.ClientRectangle;
            using (var brush = new LinearGradientBrush(r, BrandDark, BrandMid, LinearGradientMode.Vertical))
                e.Graphics.FillRectangle(brush, r);

            using (var pen = new Pen(Accent, 4))
                e.Graphics.DrawLine(pen, r.Width - 2, 0, r.Width - 2, r.Height);

            using (var b = new SolidBrush(Color.FromArgb(18, 255, 255, 255)))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(b, -80, -60, 220, 220);
                e.Graphics.FillEllipse(b, r.Width - 140, r.Height - 160, 200, 200);
            }
        }

        private void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            // soft top highlight only — layout stays Designer-editable
            using (var pen = new Pen(Color.FromArgb(40, 255, 255, 255), 2))
                e.Graphics.DrawLine(pen, 1, 1, cardPanel.Width - 2, 1);
        }

        private void Login_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                button4_Click(sender, e);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.facebook.com/A.Mohsen74/");
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                AppMsg.Show("من فضلك أدخل اسم المستخدم وكلمة المرور", "تسجيل الدخول",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            using (SqlConnection cn = new SqlConnection(CS))
            {
                try
                {
                    try { BusinessSchema.Ensure(); } catch { }
                    string query = @"SELECT username, name, ISNULL(UserRole, N'موظف')
                                     FROM tbluser
                                     WHERE username = @u AND user_password = @p";
                    SqlCommand cmd = new SqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("@u", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPassword.Text);
                    cn.Open();
                    dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        empname = dr[1].ToString();
                        string role = dr[2] == null || dr[2] == DBNull.Value ? "موظف" : dr[2].ToString();
                        userRole = string.IsNullOrWhiteSpace(role) ? "موظف" : role.Trim();
                        AppMsg.Show("أهلًا بك يا " + empname, "تم تسجيل الدخول",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dr.Close();
                        cn.Close();

                        // مهم: Show مش ShowDialog — عشان الاختصارات والصفحات المتداخلة متتكسرش
                        OpenMainForm();
                        return;
                    }

                    AppMsg.Show("اسم المستخدم أو كلمة المرور غير صحيحة", "فشل تسجيل الدخول",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.SelectAll();
                    txtPassword.Focus();
                    dr.Close();
                    cn.Close();
                }
                catch (Exception ex)
                {
                    AppMsg.Show("تعذر الاتصال أو تسجيل الدخول:\n" + ex.Message, "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void OpenMainForm()
        {
            this.Hide();
            Mainform main = new Mainform();
            main.FormClosed += (s, e) =>
            {
                // رجوع لشاشة الدخول بعد إغلاق الرئيسية (تسجيل خروج)
                // أو إنهاء البرنامج لو مفيش Login
                bool shown = false;
                foreach (Form f in Application.OpenForms)
                {
                    if (f is Login)
                    {
                        f.Show();
                        shown = true;
                        break;
                    }
                }
                if (!shown)
                    Application.Exit();
            };
            main.Show();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !ShowPass.Checked;
        }

        private void lblForgotPass_Click(object sender, EventArgs e)
        {
            Forgetpass f = new Forgetpass(this);
            f.ShowDialog();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            ApplyCompanyBrand();
            CenterCard();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (AppMsg.Show("هل تريد إغلاق البرنامج؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://api.whatsapp.com/send/?phone=%2B201123723324&text&type=phone_number&app_absent=0");
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            // الدخول بقى على KeyDown / AcceptButton
            if (e.KeyChar == (char)Keys.Enter)
                e.Handled = true;
        }

        private void Login_Shown(object sender, EventArgs e)
        {
            ApplyCompanyBrand();
            CenterCard();
            txtName.Focus();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("https://www.facebook.com/A.Mohsen74/");
            }
            catch { }
        }
    }
}
