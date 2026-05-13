using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace SchoolSystem
{
    public partial class StudentsControl : UserControl
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeft, int nTop, int nRight, int nBottom, int nWidth, int nHeight);

        DataGridView dg = new DataGridView();
        DataTable dtStudents = new DataTable();
        TextBox txtSearch = new TextBox();
        Color clrTeal = Color.FromArgb(0, 127, 120);
        Color clrDelete = Color.FromArgb(220, 53, 69);
        Color clrMauve = Color.FromArgb(186, 164, 231);

        public StudentsControl()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 247, 251);
            InitializeComponentCustom();
            LoadInitialData();
        }

        private void InitializeComponentCustom()
        {
            // 1. العنوان
            this.Controls.Add(new Label { Text = "Students List", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(10, 31, 42), Location = new Point(25, 20), AutoSize = true });

            // 2. حقل البحث
            Panel pnlSearch = new Panel { Size = new Size(350, 40), Location = new Point(30, 80), BackColor = Color.White };
            pnlSearch.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 350, 40, 15, 15));
            txtSearch = new TextBox { BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 11), Location = new Point(40, 10), Width = 290, Text = "Search students by name...", ForeColor = Color.Gray };
            txtSearch.TextChanged += (s, e) => { dtStudents.DefaultView.RowFilter = string.Format("Name LIKE '%{0}%'", txtSearch.Text.Replace("Search students by name...", "")); };
            pnlSearch.Controls.Add(txtSearch);
            this.Controls.Add(pnlSearch);

            // 3. الأزرار العلوية (تعديل المسافات - زقيناهم يمين شوية)
            Button btnAdd = CreateStyledButton("+ Add Student", clrTeal, Color.White, 600, 80); // مكان جديد
            btnAdd.Click += (s, e) => OpenStudentDialog("Add Student");
            this.Controls.Add(btnAdd);

            Button btnEditTop = CreateStyledButton("✎ Edit ", clrMauve, Color.White, 760, 80); // زقناه بعيد عن الـ Add
            btnEditTop.Click += (s, e) => {
                if (dg.CurrentRow != null) OpenStudentDialog("Edit Student", dg.CurrentRow);
                else MessageBox.Show("Select a student first!");
            };
            this.Controls.Add(btnEditTop);

            Button btnDeleteHeader = CreateStyledButton("🗑 Delete", clrDelete, Color.White, 1010, 80);
            btnDeleteHeader.Click += (s, e) => {
                if (dg.SelectedRows.Count > 0)
                {
                    if (MessageBox.Show("Delete selected?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        foreach (DataGridViewRow row in dg.SelectedRows) dg.Rows.Remove(row);
                }
            };
            this.Controls.Add(btnDeleteHeader);

            // 4. حاوية الجدول وتحسين شكله
            Panel pnlTable = new Panel { Size = new Size(1150, 520), Location = new Point(30, 140), BackColor = Color.White };
            pnlTable.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 1150, 520, 20, 20));

            dg.Dock = DockStyle.Fill;
            dg.BackgroundColor = Color.White;
            dg.BorderStyle = BorderStyle.None;
            dg.RowHeadersVisible = false;
            dg.AllowUserToAddRows = false;
            dg.ReadOnly = true;
            dg.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dg.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg.RowTemplate.Height = 50;
            dg.GridColor = Color.FromArgb(245, 245, 245);
            dg.EnableHeadersVisualStyles = false;

            // استايل الهيدر
            dg.ColumnHeadersHeight = 50;
            dg.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 252);
            dg.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(64, 80, 141);
            dg.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10);
            dg.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 251, 252);

            // استايل الصفوف
            dg.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dg.DefaultCellStyle.ForeColor = Color.FromArgb(70, 70, 70);
            dg.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 245, 255);
            dg.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 120, 215);

            pnlTable.Controls.Add(dg);
            this.Controls.Add(pnlTable);
        }

        private void OpenStudentDialog(string title, DataGridViewRow existingRow = null)
        {
            Form form = new Form { Text = title, Size = new Size(420, 580), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Color.White };

            int startY = 30;
            TextBox txtName = AddField(form, "Student Name:", (existingRow != null) ? existingRow.Cells["Name"].Value.ToString() : "", ref startY);
            TextBox txtAge = AddField(form, "Age:", (existingRow != null) ? existingRow.Cells["Age"].Value.ToString() : "", ref startY);
            TextBox txtClass = AddField(form, "Class:", (existingRow != null) ? existingRow.Cells["Class"].Value.ToString() : "", ref startY);
            TextBox txtPhone = AddField(form, "Phone:", (existingRow != null) ? existingRow.Cells["Phone"].Value.ToString() : "", ref startY);

            // حل مشكلة الـ Gender (إضافة ComboBox بدل TextBox)
            Label lblGender = new Label { Text = "Gender:", Location = new Point(20, startY), AutoSize = true, Font = new Font("Segoe UI", 9) };
            ComboBox cmbGender = new ComboBox { Location = new Point(20, startY + 25), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            cmbGender.Items.AddRange(new string[] { "Male", "Female" });
            cmbGender.Text = (existingRow != null) ? existingRow.Cells["Gender"].Value.ToString() : "Male";
            form.Controls.AddRange(new Control[] { lblGender, cmbGender });

            Button btnSave = new Button { Text = "Save Student Information", Dock = DockStyle.Bottom, Height = 60, BackColor = clrTeal, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSave.Click += (s, e) => {
                if (existingRow == null)
                {
                    dtStudents.Rows.Add(dtStudents.Rows.Count + 1, txtName.Text, txtAge.Text, txtClass.Text, cmbGender.Text, txtPhone.Text);
                }
                else
                {
                    existingRow.Cells["Name"].Value = txtName.Text;
                    existingRow.Cells["Age"].Value = txtAge.Text;
                    existingRow.Cells["Class"].Value = txtClass.Text;
                    existingRow.Cells["Gender"].Value = cmbGender.Text;
                    existingRow.Cells["Phone"].Value = txtPhone.Text;
                }
                form.Close();
            };
            form.Controls.Add(btnSave);
            form.ShowDialog();
        }

        private TextBox AddField(Form f, string lblText, string val, ref int y)
        {
            f.Controls.Add(new Label { Text = lblText, Location = new Point(20, y), AutoSize = true, Font = new Font("Segoe UI", 9) });
            TextBox tb = new TextBox { Text = val, Location = new Point(20, y + 25), Width = 340, Font = new Font("Segoe UI", 10) };
            f.Controls.Add(tb);
            y += 80;
            return tb;
        }

        private void LoadInitialData()
        {
            dtStudents = new DataTable();
            dtStudents.Columns.Add("ID"); dtStudents.Columns.Add("Name"); dtStudents.Columns.Add("Age");
            dtStudents.Columns.Add("Class"); dtStudents.Columns.Add("Gender"); dtStudents.Columns.Add("Phone");

            // بيانات متنوعة وكثيرة (حل مشكلة الـ Gender العشوائي)
            dtStudents.Rows.Add("1", "Omar Ahmed", "16", "10-A", "Male", "01011223344");
            dtStudents.Rows.Add("2", "Sara Mohamed", "15", "11-B", "Female", "01288776655");
            dtStudents.Rows.Add("3", "Ali Hassan", "17", "10-C", "Male", "01155443322");
            dtStudents.Rows.Add("4", "Nour Mostafa", "15", "12-A", "Female", "01599887766");
            dtStudents.Rows.Add("5", "Habiba Ahmed", "16", "10-B", "Female", "01033445566");
            dtStudents.Rows.Add("6", "Youssef Ali", "14", "9-C", "Male", "01200998877");
            dtStudents.Rows.Add("7", "Mona Zaki", "15", "10-A", "Female", "01144556677");
            dtStudents.Rows.Add("8", "Karim Adel", "17", "11-C", "Male", "01066554433");

            dg.DataSource = dtStudents;
        }

        private Button CreateStyledButton(string text, Color back, Color fore, int x, int y)
        {
            Button btn = new Button { Text = text, BackColor = back, ForeColor = fore, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Size = new Size(135, 40), Location = new Point(x, y), Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            btn.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 135, 40, 12, 12));
            return btn;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // StudentsControl
            // 
            this.Name = "StudentsControl";
            this.Load += new System.EventHandler(this.StudentsControl_Load);
            this.ResumeLayout(false);

        }

        private void StudentsControl_Load(object sender, EventArgs e)
        {

        }
    }
}

