using SchoolManagementSystem;
using SchoolSystem;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
namespace SchoolSystem
{
    public partial class DashboardForm : Form
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeft, int nTop, int nRight, int nBottom, int nWidth, int nHeight);

        Color clrSidebar = Color.FromArgb(10, 31, 42);
        Color clrTeal = Color.FromArgb(0, 127, 120);
        Color clrBg = Color.FromArgb(245, 247, 251);
        Color clrBlue = Color.FromArgb(45, 130, 255);
        Panel content;
        // دي الـ Panel اللي هنبدل فيها المحتوى
        Panel sidebar;
        Panel logoBox;
        public DashboardForm()
        {
            this.Size = new Size(1200, 780); // المساحة اللي طلبتيها
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = clrBg;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 30, 30));
            InitializeLayout();
        }

        private void InitializeLayout()
        {
            // 1. Sidebar
             sidebar = new Panel  { Dock = DockStyle.Left, Width = 210, BackColor = clrSidebar };
            this.Controls.Add(sidebar);

            // Logo Section
            logoBox = new Panel { Size = new Size(60, 60), Location = new Point(75, 25) };
            logoBox.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawEllipse(new Pen(Color.White, 2), 2, 2, 55, 55);
                e.Graphics.DrawString("\uE7BE", new Font("Segoe MDL2 Assets", 20), Brushes.White, 13, 15);
            };
            sidebar.Controls.Add(logoBox);
            sidebar.Controls.Add(new Label { Text = "School System", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.White, Location = new Point(0, 95), Size = new Size(210, 30), TextAlign = ContentAlignment.MiddleCenter });

            string[] items = { "Dashboard", "Students", "Teachers", "Parents", "Admins" };
            string[] icons = { "\uE7F8", "\uE77B", "\uE7BE", "\uE716", "\uE73E" };

            for (int i = 0; i < items.Length; i++)
            {
                Panel p = new Panel
                {
                    Size = new Size(210, 45),
                    Location = new Point(0, 150 + (i * 50)),
                    BackColor = (i == 0 ? clrTeal : Color.Transparent),
                    Cursor = Cursors.Hand,
                    Tag = items[i] // خزننا اسم الصفحة هنا عشان نعرف ضغطنا على إيه
                };

                // إضافة الأيقونة والاسم
                p.Controls.Add(new Label { Text = icons[i], Font = new Font("Segoe MDL2 Assets", 12), ForeColor = Color.White, Location = new Point(25, 12), AutoSize = true, Enabled = false });
                p.Controls.Add(new Label { Text = items[i], Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.White, Location = new Point(65, 12), AutoSize = true, Enabled = false });
                p.Click += Menu_Click;

                if (items[i] == "Admins")
                {
                    p.Click += (s, e) =>
                    {
                        // 1. تلوين الزرار المختار
                        foreach (Control c in sidebar.Controls) if (c is Panel) c.BackColor = Color.Transparent;
                        ((Panel)s).BackColor = clrTeal;

                        // 2. مسح الصفحة القديمة اللي كانت معروضة
                        content.Controls.Clear();

                        // 3. استدعاء صفحة الأدمن وعرضها
                       admins adPage = new admins();
                        adPage.Dock = DockStyle.Fill;
                        content.Controls.Add(adPage);

                        adPage.BringToFront(); // عشان نضمن إنها تظهر فوق أي حاجة تانية
                    };
                }
                if (items[i] == "Parents")
                {
                    p.Click += (s, e) =>
                    {
                        // 1. تلوين الزرار المختار (اختياري لو عايزة تحافظي على الشكل)
                        foreach (Control c in sidebar.Controls) if (c is Panel) c.BackColor = Color.Transparent;
                        ((Panel)s).BackColor = clrTeal;

                        // 2. مسح المحتوى القديم من الـ content
                        content.Controls.Clear();

                        // 3. استدعاء صفحة البيرنت وعرضها
                        ParentsForm pf = new ParentsForm(); // تأكدي إنها بقت UserControl
                        pf.Dock = DockStyle.Fill;
                        content.Controls.Add(pf);
                        // بنضيف الصفحة للبانل الأبيض اللي في النص
                        pf.BringToFront();
                    };
                }
                if (items[i] == "Teachers")
                {
                    p.Click += (s, e) =>
                    {
                        // 1. تلوين الزرار المختار (اختياري لو عايزة تحافظي على الشكل)
                        foreach (Control c in sidebar.Controls) if (c is Panel) c.BackColor = Color.Transparent;
                        ((Panel)s).BackColor = clrTeal;

                        // 2. مسح المحتوى القديم من الـ content
                        content.Controls.Clear();

                        // 3. استدعاء صفحة البيرنت وعرضها
                        TeachersForm pf = new TeachersForm(); // تأكدي إنها بقت UserControl
                        pf.Dock = DockStyle.Fill;
                        content.Controls.Add(pf);
                        // بنضيف الصفحة للبانل الأبيض اللي في النص
                        pf.BringToFront();
                    };
                }




                // حدث الضغط على الصف (الرابط السحري)


                sidebar.Controls.Add(p);
            }

            for (int i = 0; i < items.Length; i++)
            {

                Panel p = new Panel
                {
                    Size = new Size(210, 45),
                    Location = new Point(0, 150 + (i * 50)),
                    BackColor = (i == 0 ? clrTeal : Color.Transparent),
                    Cursor = Cursors.Hand,
                    Tag = items[i] // خزننا اسم الصفحة هنا عشان نعرف ضغطنا على إيه
                };

                // إضافة الأيقونة والاسم
                p.Controls.Add(new Label { Text = icons[i], Font = new Font("Segoe MDL2 Assets", 12), ForeColor = Color.White, Location = new Point(25, 12), AutoSize = true, Enabled = false });
                p.Controls.Add(new Label { Text = items[i], Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.White, Location = new Point(65, 12), AutoSize = true, Enabled = false });

                // حدث الضغط على الصف (الرابط السحري)
             
                sidebar.Controls.Add(p);
            }

            // Logout (ثابت تحت)
            Label lblLogout = new Label { Text = "\uE7E8  Logout", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.White, Location = new Point(30, 720), AutoSize = true };
            sidebar.Controls.Add(lblLogout);

            // 2. Header
            Panel header = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.White };
            this.Controls.Add(header);
            header.Controls.Add(new Label { Text = "Dashboard", Font = new Font("Segoe UI", 16, FontStyle.Bold), Location = new Point(25, 20), AutoSize = true });

            // Admin Info
            Label bell = new Label { Text = "\uEA8F", Font = new Font("Segoe MDL2 Assets", 14), ForeColor = Color.Gray, Location = new Point(1020, 25), AutoSize = true };
            Panel adminIcon = new Panel { Size = new Size(38, 38), Location = new Point(1065, 16), BackColor = Color.FromArgb(240, 240, 240) };
            adminIcon.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 38, 38, 38, 38));
            adminIcon.Paint += (s, e) => { e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias; e.Graphics.DrawString("\uE77B", new Font("Segoe MDL2 Assets", 11), Brushes.DarkGray, 11, 11); };
            Label adminName = new Label { Text = "Admin", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(1115, 24), AutoSize = true };
            header.Controls.AddRange(new Control[] { bell, adminIcon, adminName });

            content = new Panel { Dock = DockStyle.Fill, BackColor = clrBg, Padding = new Padding(25) };
            this.Controls.Add(content);
            content.BringToFront();
            ShowDashboardOverview();

            // Stats Row (Y=20)
            content.Controls.Add(CreateStatCard("Students", "1,250", Color.DodgerBlue, "\uE716", 25, 20));
            content.Controls.Add(CreateStatCard("Teachers", "85", Color.SeaGreen, "\uE77B", 265, 20));
            content.Controls.Add(CreateStatCard("Parents", "1,100", Color.Orange, "\uE715", 505, 20));
            content.Controls.Add(CreateStatCard("Admins", "12", Color.SteelBlue, "\uE73E", 745, 20));

            // Middle Row (Y=160) - رفعت الإحداثيات عشان مفيش حاجة تطير
            content.Controls.Add(CreateOverviewChart(600, 260, 25, 160));
            content.Controls.Add(CreateDistributionChart(310, 260, 640, 160));

            // Bottom Row (Y=435) - الجدول والمهام
            content.Controls.Add(CreateRecentUsersBox(600, 250, 25, 435));
            content.Controls.Add(CreateUpcomingBox(310, 250, 640, 435));
        }

        private Panel CreateStatCard(string t, string v, Color c, string i, int x, int y)
        {
            Panel p = new Panel { Size = new Size(225, 125), BackColor = Color.White, Location = new Point(x, y) };
            p.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 225, 125, 15, 15));
            Label ico = new Label { Text = i, Font = new Font("Segoe MDL2 Assets", 14), ForeColor = c, BackColor = Color.FromArgb(20, c), Size = new Size(45, 45), Location = new Point(20, 20), TextAlign = ContentAlignment.MiddleCenter };
            ico.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 45, 45, 45, 45));
            p.Controls.Add(ico);
            p.Controls.Add(new Label { Text = t, ForeColor = Color.Gray, Location = new Point(75, 20), AutoSize = true });
            p.Controls.Add(new Label { Text = v, Font = new Font("Segoe UI", 16, FontStyle.Bold), Location = new Point(75, 42), AutoSize = true });
            p.Controls.Add(new Label { Text = "+12 this month", ForeColor = Color.Green, Font = new Font("Segoe UI", 8, FontStyle.Bold), Location = new Point(75, 85), AutoSize = true });
            return p;
        }

        private Panel CreateOverviewChart(int w, int h, int x, int y)
        {
            Panel p = new Panel { Size = new Size(w, h), BackColor = Color.White, Location = new Point(x, y) };
            p.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, w, h, 20, 20));
            p.Controls.Add(new Label { Text = "Overview", Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true });
            p.Paint += (s, e) => {
                Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                Pen grid = new Pen(Color.FromArgb(245, 247, 251), 1);
                for (int i = 0; i < 4; i++) g.DrawLine(grid, 40, 70 + (i * 45), w - 40, 70 + (i * 45));
                Point[] pts = { new Point(50, 190), new Point(130, 110), new Point(210, 150), new Point(290, 100), new Point(370, 160), new Point(450, 90), new Point(550, 70) };
                g.DrawLines(new Pen(clrBlue, 3), pts);
                foreach (var pt in pts) g.FillEllipse(new SolidBrush(clrBlue), pt.X - 4, pt.Y - 4, 8, 8);
            };
            return p;
        }

        private Panel CreateDistributionChart(int w, int h, int x, int y)
        {
            Panel p = new Panel { Size = new Size(w, h), BackColor = Color.White, Location = new Point(x, y) };
            p.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, w, h, 20, 20));
            p.Controls.Add(new Label { Text = "Distribution", Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true });
            p.Paint += (s, e) => {
                Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                g.DrawArc(new Pen(clrBlue, 18), 40, 60, 120, 120, 0, 180);
                g.DrawArc(new Pen(Color.Orange, 18), 40, 60, 120, 120, 180, 90);
                g.DrawArc(new Pen(Color.SeaGreen, 18), 40, 60, 120, 120, 270, 90);
            };
            return p;
        }

        private Panel CreateRecentUsersBox(int w, int h, int x, int y)
        {
            Panel p = new Panel { Size = new Size(w, h), BackColor = Color.White, Location = new Point(x, y) };
            p.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, w, h, 20, 20));
            p.Controls.Add(new Label { Text = "Recent Users", Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true });

            DataGridView dg = new DataGridView
            {
                Location = new Point(20, 50),
                Size = new Size(w - 40, 150),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                GridColor = Color.FromArgb(240, 240, 240),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dg.Columns.Add("id", "ID"); dg.Columns.Add("name", "Name"); dg.Columns.Add("role", "Role");
            dg.Rows.Add("1", "Omar Ahmed", "Student"); dg.Rows.Add("2", "Sara Ali", "Teacher"); dg.Rows.Add("3", "Jana Ali gano", "Admin");
            p.Controls.Add(dg);
            return p;
        }

        private Panel CreateUpcomingBox(int w, int h, int x, int y)
        {
            Panel p = new Panel { Size = new Size(w, h), BackColor = Color.White, Location = new Point(x, y) };
            p.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, w, h, 20, 20));
            p.Controls.Add(new Label { Text = "Upcoming Events", Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true });
            string[] evs = { "Midterm Exams", "Teacher Meeting" };
            for (int i = 0; i < 2; i++)
            {
                Panel row = new Panel { Size = new Size(w - 40, 50), Location = new Point(20, 55 + (i * 60)) };
                Label ico = new Label { Text = "\uE787", Font = new Font("Segoe MDL2 Assets", 10), ForeColor = clrBlue, BackColor = Color.FromArgb(15, clrBlue), Size = new Size(35, 35), TextAlign = ContentAlignment.MiddleCenter };
                ico.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 35, 35, 8, 8));
                row.Controls.Add(ico);
                row.Controls.Add(new Label { Text = evs[i], Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(45, 3), AutoSize = true });
                row.Controls.Add(new Label { Text = "May 2024", Font = new Font("Segoe UI", 8), ForeColor = Color.Gray, Location = new Point(45, 20), AutoSize = true });
                p.Controls.Add(row);
            }
            return p;
        }
        private void Menu_Click(object sender, EventArgs e)
        {
            Panel clickedPanel = (Panel)sender;

            // 1. رجعي كل الزراير شفافة الأول
            foreach (Control c in sidebar.Controls)
            {
                if (c is Panel && c.Tag != null)
                    c.BackColor = Color.Transparent;
            }

            // 2. خلي اللي اضغط عليه بس هو اللي لونه Teal
            clickedPanel.BackColor = clrTeal;

            // باقي الكود بتاع التبديل زي ما هو...
            content.Controls.Clear();
            if (clickedPanel.Tag.ToString() == "Students")
            {
                StudentsControl students = new StudentsControl();
                content.Controls.Add(students);
            }
        }

        // ميثود لعرض محتويات الداش بورد (نفس الكود بتاعك القديم حطيناه هنا)
        private void ShowDashboardOverview()
        {
            content.Controls.Add(CreateStatCard("Students", "1,250", Color.DodgerBlue, "\uE716", 25, 20));
            content.Controls.Add(CreateStatCard("Teachers", "85", Color.SeaGreen, "\uE77B", 265, 20));
            content.Controls.Add(CreateStatCard("Parents", "1,100", Color.Orange, "\uE715", 505, 20));
            content.Controls.Add(CreateStatCard("Admins", "12", Color.SteelBlue, "\uE73E", 745, 20));
            content.Controls.Add(CreateOverviewChart(600, 260, 25, 160));
            content.Controls.Add(CreateDistributionChart(310, 260, 640, 160));
            content.Controls.Add(CreateRecentUsersBox(600, 250, 25, 435));
            content.Controls.Add(CreateUpcomingBox(310, 250, 640, 435));
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // DashboardForm
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "DashboardForm";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.ResumeLayout(false);

        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }
    }
}
