using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace SchoolSystem
{
    // ══════════════════════════════════════════════════════════════════════════
    //  TeachersForm
    // ══════════════════════════════════════════════════════════════════════════
    public class TeachersForm : UserControl
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeft, int nTop, int nRight, int nBottom, int nWidth, int nHeight);

        private Color clrTeal = Color.FromArgb(0, 127, 120);
        private Color clrBg = Color.FromArgb(245, 247, 251);
        private Color clrBlue = Color.FromArgb(40, 70, 120);

        private List<string[]> teacherData = new List<string[]>
        {
            new string[]{ "1", "Mr. Ahmed Ali",      "Math",      "01012345678", "ahmed@mail.com"   },
            new string[]{ "2", "Ms. Sara Mohamed",   "English",   "01023456789", "sara@email.com"   },
            new string[]{ "3", "Mr. Mohamed Hassan", "Physics",   "01034567890", "mohamed@mail.com" },
            new string[]{ "4", "Ms. Nour Mostafa",   "Chemistry", "01045678901", "nour@mail.com"    },
            new string[]{ "5", "Mr. Karim Salah",    "Biology",   "01056789012", "karim@mail.com"   },
            new string[]{ "6", "Ms. Mona Adel",      "Arabic",    "01067890123", "mona@mail.com"    },
        };

        private Panel tablePanel;
        private Panel content;
        private TextBox txtSearch;

        public TeachersForm()
        {
            this.Size = new Size(990, 780);
            this.BackColor = clrBg;
            
            InitializeLayout();
        }

        // ══════════════════════════════════════════════════════════════════════
        //  Layout
        // ══════════════════════════════════════════════════════════════════════
        private void InitializeLayout()
        {
            this.Controls.Clear();

            // ── Header ──────────────────────────────────────────────────────
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 70;
            header.BackColor = Color.White;
            this.Controls.Add(header);

            Label lblTitle = new Label();
            lblTitle.Text = "Teachers";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = clrBlue;
            lblTitle.Location = new Point(25, 20);
            lblTitle.AutoSize = true;
            header.Controls.Add(lblTitle);

            Label bell = new Label();
            bell.Text = "\uEA8F";
            bell.Font = new Font("Segoe MDL2 Assets", 14);
            bell.ForeColor = Color.Gray;
            bell.Location = new Point(810, 25);
            bell.AutoSize = true;
            header.Controls.Add(bell);

            Panel adminIcon = new Panel();
            adminIcon.Size = new Size(38, 38);
            adminIcon.Location = new Point(855, 16);
            adminIcon.BackColor = Color.FromArgb(240, 240, 240);
            adminIcon.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 38, 38, 38, 38));
            adminIcon.Paint += new PaintEventHandler(adminIcon_Paint);
            header.Controls.Add(adminIcon);

            Label lblAdmin = new Label();
            lblAdmin.Text = "Admin";
            lblAdmin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblAdmin.Location = new Point(905, 24);
            lblAdmin.AutoSize = true;
            header.Controls.Add(lblAdmin);

            // ── Content ──────────────────────────────────────────────────────
            content = new Panel();
            content.Dock = DockStyle.Fill;
            content.BackColor = clrBg;
            content.Padding = new Padding(25);
            this.Controls.Add(content);
            content.BringToFront();

            // ── Search Box ───────────────────────────────────────────────────
            Panel searchBox = new Panel();
            searchBox.Size = new Size(430, 44);
            searchBox.Location = new Point(25, 20);
            searchBox.BackColor = Color.White;
            searchBox.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 430, 44, 10, 10));

            Label searchIcon = new Label();
            searchIcon.Text = "\uE721";
            searchIcon.Font = new Font("Segoe MDL2 Assets", 11);
            searchIcon.ForeColor = Color.Gray;
            searchIcon.Location = new Point(12, 12);
            searchIcon.AutoSize = true;
            searchBox.Controls.Add(searchIcon);

            txtSearch = new TextBox();
            txtSearch.Text = "Search teachers...";
            txtSearch.Font = new Font("Segoe UI", 10);
            txtSearch.Location = new Point(38, 11);
            txtSearch.Size = new Size(380, 22);
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.BackColor = Color.White;
            txtSearch.ForeColor = Color.Gray;
            txtSearch.GotFocus += new EventHandler(txtSearch_GotFocus);
            txtSearch.LostFocus += new EventHandler(txtSearch_LostFocus);
            txtSearch.TextChanged += new EventHandler(txtSearch_TextChanged);
            searchBox.Controls.Add(txtSearch);
            content.Controls.Add(searchBox);

            // ── Add Teacher Button ────────────────────────────────────────────
            Button btnAdd = new Button();
            btnAdd.Text = "+ Add Teacher";
            btnAdd.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.BackColor = clrTeal;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Size = new Size(145, 44);
            btnAdd.Location = new Point(590, 20);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 145, 44, 10, 10));
            btnAdd.Click += new EventHandler(btnAdd_Click);
            content.Controls.Add(btnAdd);

            // ── Export Button ─────────────────────────────────────────────────
            Button btnExport = new Button();
            btnExport.Text = "Export";
            btnExport.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnExport.ForeColor = Color.FromArgb(40, 40, 40);
            btnExport.BackColor = Color.White;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Size = new Size(120, 44);
            btnExport.Location = new Point(745, 20);
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 220);
            btnExport.FlatAppearance.BorderSize = 1;
            btnExport.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 120, 44, 10, 10));
            btnExport.Click += new EventHandler(btnExport_Click);
            content.Controls.Add(btnExport);

            // ── Table Panel ───────────────────────────────────────────────────
            tablePanel = new Panel();
            tablePanel.Location = new Point(25, 85);
            tablePanel.Size = new Size(940, 430);
            tablePanel.BackColor = Color.White;
            tablePanel.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 940, 430, 15, 15));
            content.Controls.Add(tablePanel);

            BuildTable();
            BuildFooter();
        }

        // ══════════════════════════════════════════════════════════════════════
        //  Search Events
        // ══════════════════════════════════════════════════════════════════════
        private void txtSearch_GotFocus(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Text == "Search teachers...")
            {
                tb.Text = "";
                tb.ForeColor = Color.Black;
            }
        }

        private void txtSearch_LostFocus(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Text = "Search teachers...";
                tb.ForeColor = Color.Gray;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            string keyword = tb.Text.Trim().ToLower();

            // لو النص هو الـ placeholder أو فاضي ارجع للجدول الكامل
            if (keyword == "search teachers..." || string.IsNullOrEmpty(keyword))
            {
                BuildTableFromData(teacherData);
                BuildFooter();
                return;
            }

            // فلتر البيانات
            List<string[]> filtered = new List<string[]>();
            foreach (string[] row in teacherData)
            {
                if (row[1].ToLower().Contains(keyword) ||   // Name
                    row[2].ToLower().Contains(keyword) ||   // Subject
                    row[3].ToLower().Contains(keyword) ||   // Phone
                    row[4].ToLower().Contains(keyword))     // Email
                {
                    filtered.Add(row);
                }
            }

            BuildTableFromData(filtered);
            BuildFooter();
        }

        // ══════════════════════════════════════════════════════════════════════
        //  Button Events
        // ══════════════════════════════════════════════════════════════════════
        private void adminIcon_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            e.Graphics.DrawString("\uE77B", new Font("Segoe MDL2 Assets", 11), Brushes.DarkGray, 11, 11);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddEditTeacherForm addForm = new AddEditTeacherForm(null, teacherData.Count + 1);
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                teacherData.Add(addForm.TeacherResult);
                RefreshTable();
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportToCSV();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int rowIndex = (int)((Button)sender).Tag;
            AddEditTeacherForm editForm = new AddEditTeacherForm(teacherData[rowIndex], rowIndex + 1);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                teacherData[rowIndex] = editForm.TeacherResult;
                RefreshTable();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int rowIndex = (int)((Button)sender).Tag;
            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete " + teacherData[rowIndex][1] + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                teacherData.RemoveAt(rowIndex);
                for (int i = 0; i < teacherData.Count; i++)
                    teacherData[i][0] = (i + 1).ToString();
                RefreshTable();
            }
        }

        private void rowPanel_MouseEnter(object sender, EventArgs e)
        {
            ((Panel)sender).BackColor = Color.FromArgb(248, 251, 255);
        }

        private void rowPanel_MouseLeave(object sender, EventArgs e)
        {
            ((Panel)sender).BackColor = Color.White;
        }

        // ══════════════════════════════════════════════════════════════════════
        //  Build Table
        // ══════════════════════════════════════════════════════════════════════
        private void BuildTable()
        {
            BuildTableFromData(teacherData);
        }

        private void BuildTableFromData(List<string[]> data)
        {
            tablePanel.Controls.Clear();

            string[] colNames = { "ID", "Name", "Subject", "Phone", "Email", "Actions" };
            int[] colX = { 20, 80, 260, 420, 570, 810 };
            int[] colW = { 50, 170, 150, 140, 230, 110 };

            // Header row
            Panel headerRow = new Panel();
            headerRow.Location = new Point(0, 0);
            headerRow.Size = new Size(940, 48);
            headerRow.BackColor = Color.White;

            for (int c = 0; c < colNames.Length; c++)
            {
                Label lbl = new Label();
                lbl.Text = colNames[c];
                lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lbl.ForeColor = clrBlue;
                lbl.Location = new Point(colX[c], 14);
                lbl.Size = new Size(colW[c], 20);
                headerRow.Controls.Add(lbl);
            }
            tablePanel.Controls.Add(headerRow);

            // Header separator
            Panel sep = new Panel();
            sep.Location = new Point(0, 48);
            sep.Size = new Size(940, 1);
            sep.BackColor = Color.FromArgb(225, 230, 238);
            tablePanel.Controls.Add(sep);

            // لو مفيش نتايج
            if (data.Count == 0)
            {
                Label lblEmpty = new Label();
                lblEmpty.Text = "No teachers found.";
                lblEmpty.Font = new Font("Segoe UI", 10);
                lblEmpty.ForeColor = Color.Gray;
                lblEmpty.Location = new Point(350, 180);
                lblEmpty.AutoSize = true;
                tablePanel.Controls.Add(lblEmpty);
                return;
            }

            // Data rows
            for (int r = 0; r < data.Count; r++)
            {
                int realIndex = teacherData.IndexOf(data[r]);
                int rowY = 49 + r * 57;

                Panel rowPanel = new Panel();
                rowPanel.Location = new Point(0, rowY);
                rowPanel.Size = new Size(940, 56);
                rowPanel.BackColor = Color.White;
                rowPanel.Tag = realIndex;
                rowPanel.MouseEnter += new EventHandler(rowPanel_MouseEnter);
                rowPanel.MouseLeave += new EventHandler(rowPanel_MouseLeave);

                // ID
                Label lblId = new Label();
                lblId.Text = data[r][0];
                lblId.Font = new Font("Segoe UI", 9);
                lblId.ForeColor = clrBlue;
                lblId.Location = new Point(colX[0], 18);
                lblId.Size = new Size(colW[0], 20);
                rowPanel.Controls.Add(lblId);

                // Name, Subject, Phone, Email
                for (int col = 1; col <= 4; col++)
                {
                    Label lblCell = new Label();
                    lblCell.Text = data[r][col];
                    lblCell.Font = new Font("Segoe UI", 9);
                    lblCell.ForeColor = Color.FromArgb(40, 40, 40);
                    lblCell.Location = new Point(colX[col], 18);
                    lblCell.Size = new Size(colW[col], 20);
                    rowPanel.Controls.Add(lblCell);
                }

                // Edit Button
                Button btnEdit = new Button();
                btnEdit.Text = "\uE70F";
                btnEdit.Font = new Font("Segoe MDL2 Assets", 10);
                btnEdit.ForeColor = Color.FromArgb(80, 130, 200);
                btnEdit.BackColor = Color.Transparent;
                btnEdit.FlatStyle = FlatStyle.Flat;
                btnEdit.Size = new Size(32, 32);
                btnEdit.Location = new Point(colX[5], 12);
                btnEdit.Cursor = Cursors.Hand;
                btnEdit.FlatAppearance.BorderSize = 0;
                btnEdit.Tag = realIndex;
                btnEdit.Click += new EventHandler(btnEdit_Click);
                rowPanel.Controls.Add(btnEdit);

                // Delete Button
                Button btnDelete = new Button();
                btnDelete.Text = "\uE74D";
                btnDelete.Font = new Font("Segoe MDL2 Assets", 10);
                btnDelete.ForeColor = Color.FromArgb(210, 60, 60);
                btnDelete.BackColor = Color.Transparent;
                btnDelete.FlatStyle = FlatStyle.Flat;
                btnDelete.Size = new Size(32, 32);
                btnDelete.Location = new Point(colX[5] + 38, 12);
                btnDelete.Cursor = Cursors.Hand;
                btnDelete.FlatAppearance.BorderSize = 0;
                btnDelete.Tag = realIndex;
                btnDelete.Click += new EventHandler(btnDelete_Click);
                rowPanel.Controls.Add(btnDelete);

                // Row separator
                Panel rowLine = new Panel();
                rowLine.Location = new Point(0, 55);
                rowLine.Size = new Size(940, 1);
                rowLine.BackColor = Color.FromArgb(232, 236, 242);
                rowPanel.Controls.Add(rowLine);

                tablePanel.Controls.Add(rowPanel);
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        //  Footer
        // ══════════════════════════════════════════════════════════════════════
        private void BuildFooter()
        {
            List<Control> toRemove = new List<Control>();
            foreach (Control c in content.Controls)
            {
                if (c.Location.Y >= 520 && (c is Label || c is Button))
                    toRemove.Add(c);
            }
            foreach (Control c in toRemove)
                content.Controls.Remove(c);

            Label lblShowing = new Label();
            lblShowing.Text = "Showing 1 to " + teacherData.Count + " of " + teacherData.Count + " entries";
            lblShowing.Font = new Font("Segoe UI", 9);
            lblShowing.ForeColor = clrTeal;
            lblShowing.Location = new Point(25, 530);
            lblShowing.AutoSize = true;
            content.Controls.Add(lblShowing);

            string[] pageLabels = { "<", "1", "2", "3", ">" };
            for (int pg = 0; pg < pageLabels.Length; pg++)
            {
                bool isActive = (pg == 1);
                Button btnPage = new Button();
                btnPage.Text = pageLabels[pg];
                btnPage.Font = new Font("Segoe UI", 9, isActive ? FontStyle.Bold : FontStyle.Regular);
                btnPage.ForeColor = isActive ? Color.White : Color.FromArgb(80, 80, 80);
                btnPage.BackColor = isActive ? clrBlue : Color.White;
                btnPage.FlatStyle = FlatStyle.Flat;
                btnPage.Size = new Size(34, 34);
                btnPage.Location = new Point(650 + pg * 40, 524);
                btnPage.Cursor = Cursors.Hand;
                btnPage.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 220);
                btnPage.FlatAppearance.BorderSize = 1;
                btnPage.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 34, 34, 8, 8));
                content.Controls.Add(btnPage);
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        //  Refresh & Export
        // ══════════════════════════════════════════════════════════════════════
        private void RefreshTable()
        {
            // امسح نص البحث وارجع للجدول الكامل
            txtSearch.Text = "Search teachers...";
            txtSearch.ForeColor = Color.Gray;
            BuildTable();
            BuildFooter();
        }

        private void ExportToCSV()
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "CSV files (*.csv)|*.csv";
            dlg.FileName = "Teachers_Export.csv";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(dlg.FileName))
                {
                    writer.WriteLine("ID,Name,Subject,Phone,Email");
                    foreach (string[] row in teacherData)
                        writer.WriteLine(string.Join(",", row));
                }
                MessageBox.Show(
                    "Exported successfully!",
                    "Export",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // TeachersForm
            // 
            this.Name = "TeachersForm";
            this.Load += new System.EventHandler(this.TeachersForm_Load);
            this.ResumeLayout(false);

        }

        private void TeachersForm_Load(object sender, EventArgs e)
        {

        }
    }


    // ══════════════════════════════════════════════════════════════════════════
    //  AddEditTeacherForm
    // ══════════════════════════════════════════════════════════════════════════
    public class AddEditTeacherForm : Form
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeft, int nTop, int nRight, int nBottom, int nWidth, int nHeight);

        public string[] TeacherResult { get; private set; }

        private Color clrTeal = Color.FromArgb(0, 127, 120);
        private Color clrBlue = Color.FromArgb(40, 70, 120);

        private TextBox txtName, txtSubject, txtPhone, txtEmail;
        private bool isEdit;
        private int teacherId;

        public AddEditTeacherForm(string[] existingData, int id)
        {
            isEdit = existingData != null;
            teacherId = id;

            this.Size = new Size(460, 420);
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 20, 20));

            BuildForm(existingData);
        }

        private void BuildForm(string[] data)
        {
            // Title
            Label lblTitle = new Label();
            lblTitle.Text = isEdit ? "Edit Teacher" : "Add Teacher";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.ForeColor = clrBlue;
            lblTitle.Location = new Point(30, 25);
            lblTitle.AutoSize = true;
            this.Controls.Add(lblTitle);

            // Close button
            Button btnClose = new Button();
            btnClose.Text = "X";
            btnClose.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnClose.ForeColor = Color.Gray;
            btnClose.BackColor = Color.Transparent;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Size = new Size(30, 30);
            btnClose.Location = new Point(415, 15);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += new EventHandler(btnClose_Click);
            this.Controls.Add(btnClose);

            // Fields
            string[] labels = { "Name", "Subject", "Phone", "Email" };
            int[] yPos = { 80, 160, 240, 320 };
            TextBox[] boxes = new TextBox[4];

            for (int i = 0; i < labels.Length; i++)
            {
                Label lbl = new Label();
                lbl.Text = labels[i];
                lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lbl.ForeColor = Color.FromArgb(80, 80, 80);
                lbl.Location = new Point(30, yPos[i] - 22);
                lbl.AutoSize = true;
                this.Controls.Add(lbl);

                Panel fieldBox = new Panel();
                fieldBox.Size = new Size(395, 42);
                fieldBox.Location = new Point(30, yPos[i]);
                fieldBox.BackColor = Color.FromArgb(247, 249, 252);
                fieldBox.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 395, 42, 8, 8));

                TextBox tb = new TextBox();
                tb.Font = new Font("Segoe UI", 10);
                tb.Location = new Point(12, 10);
                tb.Size = new Size(370, 22);
                tb.BorderStyle = BorderStyle.None;
                tb.BackColor = Color.FromArgb(247, 249, 252);
                tb.Text = (data != null ? data[i + 1] : "");
                fieldBox.Controls.Add(tb);
                this.Controls.Add(fieldBox);
                boxes[i] = tb;
            }

            txtName = boxes[0];
            txtSubject = boxes[1];
            txtPhone = boxes[2];
            txtEmail = boxes[3];

            // Save Button
            Button btnSave = new Button();
            btnSave.Text = isEdit ? "Save Changes" : "Add Teacher";
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.BackColor = clrTeal;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Size = new Size(180, 44);
            btnSave.Location = new Point(140, 355);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 180, 44, 10, 10));
            btnSave.Click += new EventHandler(btnSave_Click);
            this.Controls.Add(btnSave);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text.Trim()))
            {
                MessageBox.Show(
                    "Please enter the teacher's name.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            TeacherResult = new string[]
            {
                teacherId.ToString(),
                txtName.Text.Trim(),
                txtSubject.Text.Trim(),
                txtPhone.Text.Trim(),
                txtEmail.Text.Trim()
            };
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}