using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SchoolSystem
{
    public partial class ParentsForm : UserControl
    {
        // تعريف العناصر الأساسية
        DataGridView dgv;
        TextBox txtSearch;
        Button btnAdd, btnExport;

        // --- العناصر دي لازم تكون هنا عشان الحفظ يشتغل ---
        Panel pnlModalOverlay;
        Panel pnlModalContent;
        TextBox txtId, txtName, txtPhone; // تعريف صناديق النص هنا
        ComboBox cmbRel;                  // تعريف القائمة هنا
        Button btnSaveInfo;

        public ParentsForm()
        {
            // إعدادات الصفحة الأساسية
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 247, 251);

            // استدعاء الدوال
            InitializeUI();
            LoadData();
            this.Resize += (s, e) => {
                if (pnlModalContent != null)
                {
                    // بيحسب نص العرض بالظبط ويطرح منه نص عرض الفورم البيضاء
                    pnlModalContent.Location = new Point(
                        (this.Width - pnlModalContent.Width) / 2,
                        (this.Height - pnlModalContent.Height) / 2
                    );
                }
            };
            // سطر لضمان ظهور العناصر فوق بعضها صح
            this.Load += (s, e) => { this.BringToFront(); };
        }

        void InitializeUI()

        {
         
            // 1. تنظيف أي بقايا قديمة
            this.Controls.Clear();

            // 2. العنوان (Title)
            Label title = new Label()
            {
                Text = "Parents List",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true,
                ForeColor = Color.Black
            };
            this.Controls.Add(title);

            // 3. مربع البحث (Search)
            txtSearch = new TextBox()
            {
                Text = "Search parents...",
                ForeColor = Color.Gray,
                Location = new Point(20, 65),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(txtSearch);
            // حدث عند تغيير النص في مربع البحث
            txtSearch.TextChanged += (s, e) => {
                if (dgv.DataSource is DataTable dt)
                {
                    // إذا كان المربع فارغاً أو به نص التلميح، شيل الفلتر
                    if (string.IsNullOrEmpty(txtSearch.Text) || txtSearch.Text == "Search parents...")
                    {
                        dt.DefaultView.RowFilter = "";
                    }
                    else
                    {
                        // الفلترة بناءً على الاسم أو رقم الهاتف
                        // الـ % معناها "يحتوي على"
                        dt.DefaultView.RowFilter = string.Format("Name LIKE '%{0}%' OR Phone LIKE '%{0}%'", txtSearch.Text);
                    }
                }
            };

            // حركة شيك: مسح نص التلميح عند الوقوف على المربع
            txtSearch.Enter += (s, e) => {
                if (txtSearch.Text == "Search parents...")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                }
            };

            txtSearch.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Search parents...";
                    txtSearch.ForeColor = Color.Gray;
                }
            };

            // 4. زر إضافة أب (Add Button)
            btnAdd = new Button()
            {
                Text = "+ Add Parent",
                BackColor = Color.FromArgb(0, 127, 120),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(450, 60), // مكان مناسب للشاشة
                Size = new Size(130, 35),
                Cursor = Cursors.Hand
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += (s, e) => {
                // خلق نافذة عائمة برمجياً
                Form modal = new Form();
                modal.FormBorderStyle = FormBorderStyle.None; // بدون إطار عشان تبان عايمة
                modal.Size = new Size(400, 550);
                modal.BackColor = Color.White;
                modal.StartPosition = FormStartPosition.Manual;
                modal.ShowInTaskbar = false;

                // --- تريك الشفافية الحقيقية ---
                // بنخلي النافذة نفسها شفافة بنسبة بسيطة عشان اللي وراها يبان "خيال"
                modal.Opacity = 0.97;

                // تحديد مكانها في نص الشاشة بالنسبة للفورم الأساسية
                Point parentLoc = this.PointToScreen(Point.Empty);
                modal.Location = new Point(parentLoc.X + (this.Width - modal.Width) / 2,
                                           parentLoc.Y + (this.Height - modal.Height) / 2);

                // إضافة الحقول (ID, Name, Relation, Phone)
                Label lblTitle = new Label { Text = "Add New Parent", Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true };
                TextBox tId = new TextBox { Location = new Point(30, 95), Width = 340, Font = new Font("Segoe UI", 11) };
                TextBox tName = new TextBox { Location = new Point(30, 175), Width = 340, Font = new Font("Segoe UI", 11) };
                ComboBox cRel = new ComboBox { Location = new Point(30, 255), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11) };
                cRel.Items.AddRange(new string[] { "Father", "Mother", "Guardian" });
                TextBox tPhone = new TextBox { Location = new Point(30, 335), Width = 340, Font = new Font("Segoe UI", 11) };

                modal.Controls.Add(lblTitle);
                modal.Controls.Add(new Label { Text = "ID:", Location = new Point(30, 70) }); modal.Controls.Add(tId);
                modal.Controls.Add(new Label { Text = "Name:", Location = new Point(30, 150) }); modal.Controls.Add(tName);
                modal.Controls.Add(new Label { Text = "Relation:", Location = new Point(30, 230) }); modal.Controls.Add(cRel);
                modal.Controls.Add(new Label { Text = "Phone:", Location = new Point(30, 310) }); modal.Controls.Add(tPhone);

                // زر الحفظ
                Button bSave = new Button
                {
                    Text = "Save Parent Information",
                    Dock = DockStyle.Bottom,
                    Height = 60,
                    BackColor = Color.FromArgb(0, 127, 120),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                bSave.Click += (sender, args) => {
                    if (dgv.DataSource is DataTable dt)
                    {
                        dt.Rows.Add(tId.Text, tName.Text, cRel.SelectedItem?.ToString(), tPhone.Text, "-");
                        modal.Close(); // يقفل النافذة العايمة
                    }
                };
                modal.Controls.Add(bSave);

                // زر الإغلاق X
                Button bClose = new Button { Text = "✕", Size = new Size(30, 30), Location = new Point(360, 10), FlatStyle = FlatStyle.Flat };
                bClose.FlatAppearance.BorderSize = 0;
                bClose.Click += (sender, args) => modal.Close();
                modal.Controls.Add(bClose);

                // عرضها كـ Dialog عشان تمنع التفاعل مع الجدول وراها لحد ما تخلص
                modal.ShowDialog();
            };
            this.Controls.Add(btnAdd);

            // 5. زر التصدير (Export Button)
            btnExport = new Button()
            {
                Text = "Export",
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(590, 60),
                Size = new Size(100, 35),
                Cursor = Cursors.Hand
            };
            btnExport.Click += (s, e) => {
                if (dgv.Rows.Count > 0)
                {
                    SaveFileDialog sfd = new SaveFileDialog();
                    sfd.Filter = "CSV (*.csv)|*.csv";
                    sfd.FileName = "Parents_Report.csv";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            int columnCount = dgv.Columns.Count;
                            string columnNames = "";
                            string[] outputCsv = new string[dgv.Rows.Count + 1];

                            // جلب أسماء الأعمدة (العناوين)
                            for (int i = 0; i < columnCount; i++)
                            {
                                // تخطي أعمدة الأزرار مثل Edit لو موجودة
                                if (dgv.Columns[i] is DataGridViewButtonColumn) continue;
                                columnNames += dgv.Columns[i].HeaderText + ",";
                            }
                            outputCsv[0] = columnNames.TrimEnd(',');

                            // جلب البيانات من كل سطر
                            for (int i = 0; i < dgv.Rows.Count; i++)
                            {
                                string rowData = "";
                                for (int j = 0; j < columnCount; j++)
                                {
                                    if (dgv.Columns[j] is DataGridViewButtonColumn) continue;
                                    rowData += dgv.Rows[i].Cells[j].Value?.ToString() + ",";
                                }
                                outputCsv[i + 1] = rowData.TrimEnd(',');
                            }

                            System.IO.File.WriteAllLines(sfd.FileName, outputCsv, System.Text.Encoding.UTF8);
                            MessageBox.Show("Data Exported Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error: " + ex.Message);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No Record To Export", "Info");
                }
            };
            this.Controls.Add(btnExport);

            // 6. الجدول (DataGridView) - أهم جزء
            dgv = new DataGridView()
            {
                Location = new Point(20, 110),
                Size = new Size(750, 450), // حجم كبير لضمان الرؤية
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            // تنسيق رأس الجدول
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 250);
            dgv.EnableHeadersVisualStyles = false;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            this.Controls.Add(dgv);
          
        }


     
        void LoadData()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("Name");
            dt.Columns.Add("Relation");
            dt.Columns.Add("Phone");
            dt.Columns.Add("Student(s)");

            // بيانات تجريبية للتأكد من الظهور
            dt.Rows.Add("1", "Omar Ahmed", "Father", "01012345678", "Ahmed Ali");
            dt.Rows.Add("2", "Sara Mohamed", "Mother", "01023456789", "Sara Mohamed");
            dt.Rows.Add("3", "Ali Hassan", "Father", "01034567890", "Ali Hassan");
            dt.Rows.Add("4", "Nour Mostafa", "Mother", "01045678901", "Nour Mostafa");
            dt.Rows.Add("5", "Mohamed Samir", "Father", "0105678910", "Mohamed Samir");
            dt.Rows.Add("6", "Hana Youssef", "Mother", "01067890123", "Hana Youssef");
            dt.Rows.Add("7", "Karim Salah", "father", "01078901234", "Karim Salah");
            dt.Rows.Add("8", "Mona Adel", "Mother", "01089012345", "Mona Adel");
            dgv.DataSource = dt;

            // إضافة أزرار الأكشن (اختياري)
            if (dgv.Columns["Edit"] == null)
            {
                dgv.Columns.Add(new DataGridViewButtonColumn() { Name = "Edit", Text = "✏", UseColumnTextForButtonValue = true, Width = 50 });
            }
        }
    }
}