using SchoolSystem;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public partial class LoginForm : Form
{
    // استيراد مكتبة لجعل حواف الفورم دائرية
    [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
    private static extern IntPtr CreateRoundRectRgn(int nLeft, int nTop, int nRight, int nBottom, int nWidth, int nHeight);

    public LoginForm()
    {
        this.Size = new Size(1000, 600);
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.White;
        this.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 30, 30));

        InitializeCustomComponents();
    }

    private void InitializeCustomComponents()
    {
        // 1. الجزء الأيسر (الخلفية الكحلية واللوجو)
        Panel leftPanel = new Panel
        {
            Dock = DockStyle.Left,
            Width = 430,
            BackColor = Color.FromArgb(0, 33, 55)
        };

        // صورة المدرسة (تأكدي من وضع الصورة الأصلية في مسارها أو استبدالها بـ PictureBox فارغ مؤقتاً)
        PictureBox schoolImg = new PictureBox
        {
            Size = new Size(430, 320),
            SizeMode = PictureBoxSizeMode.StretchImage,
            Dock = DockStyle.Top
        };
        try { schoolImg.Image = Image.FromFile(@"images\photo_2026-05-02_21-35-49.jpg"); } catch { schoolImg.BackColor = Color.FromArgb(20, 40, 70); }

        // أيقونة قبعة التخرج (رسم يدوي أو أيقونة مدمجة)
        Label lblLogoIcon = new Label
        {
            Text = "🎓",
            Font = new Font("Segoe UI Emoji", 40),
            ForeColor = Color.White,
            Location = new Point(40, 340),
            AutoSize = true
        };

        Label lblSystemName = new Label
        {
            Text = "School Management System\nنظام إدارة مدرسة ذكية",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            Location = new Point(140, 355),
            AutoSize = true
        };

        leftPanel.Controls.AddRange(new Control[] { lblLogoIcon, lblSystemName, schoolImg });

        // 2. الجزء الأيمن (عناصر تسجيل الدخول)
        Label lblWelcome = new Label
        {
            Text = "Welcome Back!",
            Font = new Font("Segoe UI Semibold", 26),
            ForeColor = Color.FromArgb(28, 38, 113),
            Location = new Point(580, 70),
            AutoSize = true
        };

        Label lblSub = new Label
        {
            Text = "Please login to your account",
            Font = new Font("Segoe UI", 12),
            ForeColor = Color.DimGray,
            Location = new Point(610, 130),
            AutoSize = true
        };

        // حقول الإدخال مع الأيقونات (الرموز التعبيرية كبديل للأيقونات الخارجية لضمان التشغيل الفوري)
        Panel pnlUser = CreateModernInput("👤", "Username", 210, false);
        Panel pnlPass = CreateModernInput("🔒", "Password", 280, true);

        // Remember me & Forgot Password
        CheckBox chkRemember = new CheckBox
        {
            Text = "Remember me",
            Location = new Point(530, 350),
            AutoSize = true,
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(28, 38, 113)
        };

        LinkLabel lnkForgot = new LinkLabel
        {
            Text = "Forgot Password?",
            Location = new Point(740, 350),
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            LinkColor = Color.FromArgb(28, 38, 113),
            LinkBehavior = LinkBehavior.NeverUnderline
        };

        // زر Login
        Button btnLogin = new Button
        {
            Text = "Login",
            Size = new Size(350, 55),
            Location = new Point(530, 420),
            BackColor = Color.FromArgb(0, 89, 85),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.Click += (s, e) => {
            // 1. هنجيب صناديق النصوص من غير وجع دماغ
            var userTxt = pnlUser.Controls.OfType<TextBox>().First();
            var passTxt = pnlPass.Controls.OfType<TextBox>().First();

            // 2. التحقق الذكي: لو المستخدم كتب "admin" أو الـ Placeholder لسه موجود وهو "admin"
            bool isUserValid = (userTxt.Text.Trim().ToLower() == "admin");
            bool isPassValid = (passTxt.Text.Trim() == "123");

            if (isUserValid && isPassValid)
            {
                DashboardForm dash = new DashboardForm();
                dash.Show();
                this.Hide();
            }
            else
            {
                // رسالة توضحلك البرنامج شايف إيه بالظبط عشان نقطع الشك باليقين
                MessageBox.Show("خطأ في اسم المستخدم أو كلمة المرور", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        // تذييل الصفحة
        Label lblCopyright = new Label
        {
            Text = "© 2024 School System. All rights reserved.",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.Gray,
            Location = new Point(610, 540),
            AutoSize = true
        };

        this.Controls.AddRange(new Control[] { leftPanel, lblWelcome, lblSub, pnlUser, pnlPass, chkRemember, lnkForgot, btnLogin, lblCopyright });
    }

    private Panel CreateModernInput(string iconSymbol, string placeholder, int y, bool isPass)
    {
        Panel pnl = new Panel { Size = new Size(360, 50), Location = new Point(530, y), BackColor = Color.White };

        // رسم الحواف الدائرية والظلال الخفيفة
        pnl.Paint += (s, e) => {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen p = new Pen(Color.FromArgb(200, 200, 200), 1))
            {
                GraphicsPath path = GetRoundedPath(new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 10);
                e.Graphics.DrawPath(p, path);
            }
        };

        Label lblIcon = new Label
        {
            Text = iconSymbol,
            Font = new Font("Segoe UI Emoji", 14),
            Location = new Point(10, 12),
            AutoSize = true,
            ForeColor = Color.Gray
        };

        TextBox txt = new TextBox
        {
            Text = placeholder,
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 12),
            ForeColor = Color.Gray,
            Location = new Point(45, 14),
            Width = 270
        };

        // إخفاء النص عند الكتابة (Placeholder Logic)
        txt.Enter += (s, e) => { if (txt.Text == placeholder) { txt.Text = ""; txt.ForeColor = Color.Black; if (isPass) txt.PasswordChar = '●'; } };
        txt.Leave += (s, e) => { if (txt.Text == "") { txt.Text = placeholder; txt.ForeColor = Color.Gray; if (isPass) txt.PasswordChar = '\0'; } };

        if (isPass)
        {
            Label lblEye = new Label
            {
                Text = "👁",
                Font = new Font("Segoe UI Emoji", 12),
                Cursor = Cursors.Hand,
                Location = new Point(325, 14),
                AutoSize = true,
                ForeColor = Color.Gray
            };
            lblEye.Click += (s, e) => { txt.PasswordChar = (txt.PasswordChar == '●') ? '\0' : '●'; };
            pnl.Controls.Add(lblEye);
        }

        pnl.Controls.Add(lblIcon);
        pnl.Controls.Add(txt);
        return pnl;
    }

    private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
    {
        GraphicsPath path = new GraphicsPath();
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
        path.AddArc(rect.Width - radius, rect.Y, radius, radius, 270, 90);
        path.AddArc(rect.Width - radius, rect.Height - radius, radius, radius, 0, 90);
        path.AddArc(rect.X, rect.Height - radius, radius, radius, 90, 90);
        path.CloseFigure();
        return path;
    }

    private void InitializeComponent()
    {
            this.SuspendLayout();
            // 
            // LoginForm
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "LoginForm";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.ResumeLayout(false);

    }

    private void LoginForm_Load(object sender, EventArgs e)
    {

    }
}
