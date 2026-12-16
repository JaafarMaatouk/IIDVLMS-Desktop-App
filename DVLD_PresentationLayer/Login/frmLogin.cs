using DVLD_BussnessLayer;
using DVLD_PresentationLayer._Arabic_Forms_;
using DVLD_PresentationLayer.GlobalClasses;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Login
{
    public partial class frmLogin : Form
    {
        private Panel pnlBanner;
        private PictureBox pbBanner;
        private Panel pnlRight;
        private Button btnClose;

        // عناصر زر تبديل اللغة (EN | عربي)
        private Panel pnlLangSwitch;
        private Button btnLangEn;
        private Button btnLangAr;

        private Label lblWelcome;
        private Label lblSubtitle;
        private Panel pnlDivider;

        private Label lblUserTitle;
        private Panel pnlUserBox;
        private TextBox txtUserName;

        private Label lblPassTitle;
        private Panel pnlPassBox;
        private TextBox txtPassword;
        private Button btnToggleEye;
        private Label lblCapsWarning;

        private CheckBox chkRememberMe;
        private Button btnLogin;
        private Label lblFooter;

        private bool _isPasswordVisible = false;
        private bool _isArabicSelected = false;

        // ألوان الهوية البصرية للنظام
        private readonly Color _primaryNavy = Color.FromArgb(15, 28, 56);
        private readonly Color _accentCyan = Color.FromArgb(0, 150, 199);
        private readonly Color _bgLight = Color.FromArgb(248, 250, 252);
        private readonly Color _borderNormal = Color.FromArgb(203, 213, 225);
        private readonly Color _textMuted = Color.FromArgb(100, 116, 139);

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public frmLogin()
        {
            InitializeComponent();
            _BuildModernUI();
        }

        private void _BuildModernUI()
        {
            this.SuspendLayout();

            // إعدادات النافذة الأساسية
            this.Text = "IIDVLMS - System Login";
            this.Size = new Size(960, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = _bgLight;
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.Load += frmLogin_Load;
            this.KeyDown += (s, e) => _UpdateCapsLockIndicator();
            this.Activated += (s, e) => _UpdateCapsLockIndicator();

            // 1. اللوحة اليسرى (صورة البانر)
            pnlBanner = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(465, 620),
                BackColor = _primaryNavy
            };

            pbBanner = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = Properties.Resources.IIDVLMS_LoginBannerA
            };
            pbBanner.MouseDown += _DragForm_MouseDown;
            pnlBanner.Controls.Add(pbBanner);

            // 2. اللوحة اليمنى (نموذج تسجيل الدخول)
            pnlRight = new Panel
            {
                Location = new Point(465, 0),
                Size = new Size(495, 620),
                BackColor = _bgLight
            };
            pnlRight.MouseDown += _DragForm_MouseDown;
            pnlRight.Paint += (s, e) =>
            {
                using (Pen p = new Pen(_borderNormal, 1))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, pnlRight.Width - 1, pnlRight.Height - 1);
                }
            };

            // زر تبديل اللغة العلوي (EN | عربي)
            pnlLangSwitch = new Panel
            {
                Location = new Point(315, 12),
                Size = new Size(118, 32),
                BackColor = Color.White
            };
            pnlLangSwitch.Paint += (s, e) =>
            {
                using (Pen p = new Pen(_borderNormal, 1))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, pnlLangSwitch.Width - 1, pnlLangSwitch.Height - 1);
                }
            };

            btnLangEn = new Button
            {
                Text = "EN",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Size = new Size(56, 28),
                Location = new Point(2, 2),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnLangEn.FlatAppearance.BorderSize = 0;
            btnLangEn.Click += (s, e) =>
            {
                _isArabicSelected = false;
                _UpdateLanguageSwitchUI();
            };

            btnLangAr = new Button
            {
                Text = "عربي",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                Size = new Size(56, 28),
                Location = new Point(60, 2),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnLangAr.FlatAppearance.BorderSize = 0;
            btnLangAr.Click += (s, e) =>
            {
                _isArabicSelected = true;
                _UpdateLanguageSwitchUI();
            };

            pnlLangSwitch.Controls.Add(btnLangEn);
            pnlLangSwitch.Controls.Add(btnLangAr);
            _UpdateLanguageSwitchUI();

            // زر الإغلاق العلوي
            btnClose = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = _textMuted,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(42, 36),
                Location = new Point(445, 10),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 68, 68);
            btnClose.MouseEnter += (s, e) => btnClose.ForeColor = Color.White;
            btnClose.MouseLeave += (s, e) => btnClose.ForeColor = _textMuted;
            btnClose.Click += btnClose_Click;

            // العنوان والترحيب
            lblWelcome = new Label
            {
                Text = "Welcome Back",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = _primaryNavy,
                AutoSize = true,
                Location = new Point(55, 65)
            };

            lblSubtitle = new Label
            {
                Text = "Sign in to access the IIDVLMS control portal",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = _textMuted,
                AutoSize = true,
                Location = new Point(57, 108)
            };

            pnlDivider = new Panel
            {
                Location = new Point(58, 142),
                Size = new Size(65, 4),
                BackColor = _accentCyan
            };

            // 3. حقل اسم المستخدم
            lblUserTitle = new Label
            {
                Text = "USERNAME",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = _primaryNavy,
                AutoSize = true,
                Location = new Point(58, 175)
            };

            pnlUserBox = _CreateInputContainer(new Point(58, 198), new Size(380, 46));
            Label lblUserIcon = new Label
            {
                Text = "👤",
                Font = new Font("Segoe UI Emoji", 11F),
                ForeColor = _textMuted,
                Size = new Size(36, 44),
                Location = new Point(4, 0),
                TextAlign = ContentAlignment.MiddleCenter
            };

            txtUserName = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11.5F),
                ForeColor = _primaryNavy,
                BackColor = Color.White,
                Location = new Point(42, 11),
                Size = new Size(325, 24)
            };
            txtUserName.Enter += (s, e) => _SetBoxFocus(pnlUserBox, true);
            txtUserName.Leave += (s, e) => _SetBoxFocus(pnlUserBox, false);

            pnlUserBox.Controls.Add(lblUserIcon);
            pnlUserBox.Controls.Add(txtUserName);

            // 4. حقل كلمة المرور + زر العين 👁
            lblPassTitle = new Label
            {
                Text = "PASSWORD",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = _primaryNavy,
                AutoSize = true,
                Location = new Point(58, 268)
            };

            pnlPassBox = _CreateInputContainer(new Point(58, 291), new Size(380, 46));
            Label lblPassIcon = new Label
            {
                Text = "🔒",
                Font = new Font("Segoe UI Emoji", 11F),
                ForeColor = _textMuted,
                Size = new Size(36, 44),
                Location = new Point(4, 0),
                TextAlign = ContentAlignment.MiddleCenter
            };

            txtPassword = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11.5F),
                ForeColor = _primaryNavy,
                BackColor = Color.White,
                Location = new Point(42, 11),
                Size = new Size(288, 24),
                PasswordChar = '●'
            };
            txtPassword.Enter += (s, e) => { _SetBoxFocus(pnlPassBox, true); _UpdateCapsLockIndicator(); };
            txtPassword.Leave += (s, e) => _SetBoxFocus(pnlPassBox, false);

            btnToggleEye = new Button
            {
                Size = new Size(38, 38),
                Location = new Point(336, 4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                TabStop = false,
                Image = _DrawEyeIcon(false)
            };
            btnToggleEye.FlatAppearance.BorderSize = 0;
            btnToggleEye.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnToggleEye.Click += (s, e) =>
            {
                _isPasswordVisible = !_isPasswordVisible;
                txtPassword.PasswordChar = _isPasswordVisible ? '\0' : '●';
                btnToggleEye.Image = _DrawEyeIcon(_isPasswordVisible);
                txtPassword.Focus();
            };

            pnlPassBox.Controls.Add(lblPassIcon);
            pnlPassBox.Controls.Add(txtPassword);
            pnlPassBox.Controls.Add(btnToggleEye);

            // تحذير Caps Lock
            lblCapsWarning = new Label
            {
                Text = "⚠️ Caps Lock is currently ON",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(217, 119, 6),
                AutoSize = true,
                Location = new Point(58, 343),
                Visible = false
            };

            // 5. تذكرني (Remember Me)
            chkRememberMe = new CheckBox
            {
                Text = "Remember my credentials on this device",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = _textMuted,
                AutoSize = true,
                Location = new Point(58, 372),
                Cursor = Cursors.Hand
            };

            // 6. زر تسجيل الدخول
            btnLogin = new Button
            {
                Text = "SIGN IN  ➔",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = _primaryNavy,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(380, 48),
                Location = new Point(58, 420),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = _accentCyan;
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = _primaryNavy;
            btnLogin.Click += btnLogin_Click;

            // تذييل الشاشة
            lblFooter = new Label
            {
                Text = "IIDVLMS v2.0  •  SHA-256 Protected Authentication",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(148, 163, 184),
                Size = new Size(380, 22),
                Location = new Point(58, 565),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // دعم زر Enter للتسجيل المباشر
            this.AcceptButton = btnLogin;

            pnlRight.Controls.AddRange(new Control[]
            {
                pnlLangSwitch, btnClose, lblWelcome, lblSubtitle, pnlDivider,
                lblUserTitle, pnlUserBox,
                lblPassTitle, pnlPassBox, lblCapsWarning,
                chkRememberMe, btnLogin, lblFooter
            });

            this.Controls.Add(pnlBanner);
            this.Controls.Add(pnlRight);

            this.ResumeLayout(false);
        }

        private void _UpdateLanguageSwitchUI()
        {
            if (_isArabicSelected)
            {
                btnLangAr.BackColor = _accentCyan;
                btnLangAr.ForeColor = Color.White;
                btnLangAr.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

                btnLangEn.BackColor = Color.White;
                btnLangEn.ForeColor = _textMuted;
                btnLangEn.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            }
            else
            {
                btnLangEn.BackColor = _primaryNavy;
                btnLangEn.ForeColor = Color.White;
                btnLangEn.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

                btnLangAr.BackColor = Color.White;
                btnLangAr.ForeColor = _textMuted;
                btnLangAr.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            }
        }

        private Panel _CreateInputContainer(Point location, Size size)
        {
            Panel pnl = new Panel
            {
                Location = location,
                Size = size,
                BackColor = Color.White,
                Tag = false
            };
            pnl.Paint += (s, e) =>
            {
                bool focused = (bool)pnl.Tag;
                Color borderColor = focused ? _accentCyan : _borderNormal;
                int thickness = focused ? 2 : 1;
                using (Pen p = new Pen(borderColor, thickness))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, pnl.Width - 1, pnl.Height - 1);
                }
            };
            return pnl;
        }

        private void _SetBoxFocus(Panel pnl, bool isFocused)
        {
            pnl.Tag = isFocused;
            pnl.Invalidate();
        }

        private void _UpdateCapsLockIndicator()
        {
            if (lblCapsWarning != null)
                lblCapsWarning.Visible = Control.IsKeyLocked(Keys.CapsLock);
        }

        // رسم أيقونة العين بالرسوميات المتجهة (GDI+) بدقة عالية دون الحاجة لصور خارجية
        private Bitmap _DrawEyeIcon(bool isOpen)
        {
            Bitmap bmp = new Bitmap(24, 24);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Color iconColor = isOpen ? _accentCyan : _textMuted;
                using (Pen pen = new Pen(iconColor, 1.8f))
                using (SolidBrush brush = new SolidBrush(iconColor))
                {
                    // شكل العين الخارجي
                    g.DrawArc(pen, 2, 5, 20, 14, 190, 160);
                    g.DrawArc(pen, 2, 5, 20, 14, 10, 160);
                    // بؤبؤ العين
                    g.FillEllipse(brush, 9, 9, 6, 6);

                    // خط مائل عند الإخفاء
                    if (!isOpen)
                    {
                        g.DrawLine(pen, 4, 20, 20, 4);
                    }
                }
            }
            return bmp;
        }

        private void _DragForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter both Username and Password.", "Missing Credentials",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserName.Focus();
                return;
            }

            clsUser user = clsUser.FindByUsernameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim());

            if (user != null)
            {
                if (chkRememberMe.Checked)
                    clsGlobal.RememberUsernameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim());
                else
                    clsGlobal.RememberUsernameAndPassword("", "");

                if (!user.IsActive)
                {
                    txtUserName.Focus();
                    MessageBox.Show("Your account is not Active. Contact Administrator.", "Inactive Account",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                clsGlobal.CurrentUser = user;
                this.Hide();

                if (_isArabicSelected)
                {
                    frmMain_AR frmAr = new frmMain_AR(this);
                    frmAr.ShowDialog();
                }
                else
                {
                    frmMain frmEn = new frmMain(this);
                    frmEn.ShowDialog();
                }
                if (!this.Visible)
                {
                    Application.Exit();
                }
            }
            else
            {
                txtPassword.Clear();
                txtPassword.Focus();
                MessageBox.Show("Invalid Username or Password.", "Authentication Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            string UserName = "", Password = "";

            if (clsGlobal.GetStoredCredential(ref UserName, ref Password))
            {
                txtUserName.Text = UserName;
                txtPassword.Text = Password;
                chkRememberMe.Checked = true;
            }
            else
            {
                chkRememberMe.Checked = false;
            }

            _UpdateCapsLockIndicator();
        }
    }
}