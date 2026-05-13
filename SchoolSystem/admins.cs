using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SchoolManagementSystem
{
    public partial class admins : UserControl
    {
        private DataGridView dgvAdmins;
        private TextBox txtSearch;
        private DataTable adminTable;
        private Color accentColor = Color.FromArgb(0, 121, 107); // لون الـ Teal المعتمد

        public admins()
        {
            this.Size = new Size(1100, 700);
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            InitializeCustomUI();
            InitializeData();
        }

        private void InitializeCustomUI()
        {
            // 1. العنوان
            Label lblTitle = new Label
            {
                Text = "Admin",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(40, 20),
                AutoSize = true
            };

            // 2. مربع البحث
            txtSearch = new TextBox
            {
                Location = new Point(40, 70),
                Width = 350,
                Font = new Font("Segoe UI", 12),
                Text = "Search admins..."
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // 3. زر الإضافة (Add Admin)
            Button btnAddAdmin = new Button
            {
                Text = "+ Add Admin",
                BackColor = accentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(810, 65), // تم تعديله ليناسب عرض الجدول الجديد
                Size = new Size(130, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAddAdmin.Click += BtnAddAdmin_Click;

            // 4. الجدول (DataGridView) - التعديل النهائي للمساحة والمحاذاة
            dgvAdmins = new DataGridView
            {
                Location = new Point(40, 130),
                Size = new Size(1000, 450), // عرض أكبر (1000) عشان الإيميل يبان كامل
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(230, 230, 230),
                RightToLeft = RightToLeft.No // تزقي الكلام شمال
            };

            // تنسيق الخلايا (تزقي الكلام شمال مع Padding)
            dgvAdmins.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvAdmins.DefaultCellStyle.Padding = new Padding(15, 0, 0, 0); // مسافة احترافية
            dgvAdmins.DefaultCellStyle.SelectionBackColor = accentColor;
            dgvAdmins.DefaultCellStyle.SelectionForeColor = Color.White;

            // تنسيق العناوين
            dgvAdmins.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvAdmins.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvAdmins.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvAdmins.ColumnHeadersDefaultCellStyle.Padding = new Padding(15, 0, 0, 0);
            dgvAdmins.ColumnHeadersHeight = 45;

            this.Controls.Add(dgvAdmins);
            this.Controls.Add(btnAddAdmin);
            this.Controls.Add(txtSearch);
            this.Controls.Add(lblTitle);
        }

        private void InitializeData()
        {
            adminTable = new DataTable();
            adminTable.Columns.Add("ID");
            adminTable.Columns.Add("Name");
            adminTable.Columns.Add("Username");
            adminTable.Columns.Add("Role");
            adminTable.Columns.Add("Phone");
            adminTable.Columns.Add("Email");

            // البيانات الافتراضية
            adminTable.Rows.Add("1", "Omar Ahmed", "omar.admin", "Super Admin", "01012345678", "omar@school.com");
            adminTable.Rows.Add("2", "Sara Mohamed", "sara.admin", "Admin", "01023456789", "sara@school.com");
            adminTable.Rows.Add("3", "Ali Hassan", "ali.admin", "Admin", "01034567890", "ali@school.com");
            adminTable.Rows.Add("4", "Nour Mostafa", "nour.admin", "Admin", "01045678901", "nour@school.com");
            adminTable.Rows.Add("5", "Ali Hassan", "ali.admin", "Admin", "01034567890", "ali@school.com");
            adminTable.Rows.Add("6", "Nour Mostafa", "nour.admin", "Admin", "01045678901", "nour@school.com");
            adminTable.Rows.Add("7", "Mohamed Samir", "mohamed.admin", "Admin", "0105678901", "mohamed@school.com");
            adminTable.Rows.Add("8", "Hana Youssef", "hana.admin", "Admin", "01045678901", "hana@school.com");

            dgvAdmins.DataSource = adminTable;

            // تعديل "وزن" عمود الإيميل عشان يظهر كامل
            dgvAdmins.Columns["Email"].FillWeight = 160;
            dgvAdmins.Columns["ID"].FillWeight = 50;
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            DataView dv = adminTable.DefaultView;
            dv.RowFilter = string.Format("Name LIKE '%{0}%' OR Username LIKE '%{0}%'", txtSearch.Text);
        }

        // برمجة زرار الإضافة ليفتح القائمة المرتبة
        private void BtnAddAdmin_Click(object sender, EventArgs e)
        {
            using (AddAdminForm addForm = new AddAdminForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    string newID = (adminTable.Rows.Count + 1).ToString();
                    adminTable.Rows.Add(newID, addForm.AdminName, addForm.Username, addForm.Role, addForm.Phone, addForm.Email);
                    MessageBox.Show("تمت الإضافة بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }

    // الكلاس الخاص بنافذة الإضافة (مرتبة ومنظمة)
    public class AddAdminForm : Form
    {
        public string AdminName, Username, Role, Phone, Email;
        private TextBox t1, t2, t3, t4, t5;

        public AddAdminForm()
        {
            this.Text = "Add New Admin";
            this.Size = new Size(400, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20;
            t1 = CreateInput("Full Name", ref y);
            t2 = CreateInput("Username", ref y);
            t3 = CreateInput("Role", ref y);
            t4 = CreateInput("Phone", ref y);
            t5 = CreateInput("Email", ref y);

            Button btn = new Button
            {
                Text = "Save",
                Size = new Size(100, 40),
                Location = new Point(140, y + 10),
                BackColor = Color.FromArgb(0, 121, 107),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btn.Click += (s, e) => {
                AdminName = t1.Text; Username = t2.Text; Role = t3.Text; Phone = t4.Text; Email = t5.Text;
                this.DialogResult = DialogResult.OK;
            };
            this.Controls.Add(btn);
        }

        private TextBox CreateInput(string hint, ref int y)
        {
            Label l = new Label { Text = hint, Location = new Point(30, y), AutoSize = true };
            TextBox t = new TextBox { Location = new Point(30, y + 20), Width = 320, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(l); this.Controls.Add(t);
            y += 65;
            return t;
        }
    }
}