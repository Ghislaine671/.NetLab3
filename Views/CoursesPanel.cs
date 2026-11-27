using AcademicWorkloadSystem.Controllers;
using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Models;

namespace AcademicWorkloadSystem.Views
{
    public class CoursesPanel : UserControl
    {
        private readonly CourseController _ctrl = new();
        private readonly DepartmentController _deptCtrl = new();
        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;

        public CoursesPanel()
        {
            if (Session.IsLecturer)
            {
                Controls.Add(new Label { Text = "Access Denied.", Font = new Font("Segoe UI", 12F), ForeColor = Color.Red, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter });
                return;
            }
            BackColor = Color.FromArgb(248, 250, 252);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var toolbar = new Panel { Height = 50, Dock = DockStyle.Top, BackColor = Color.Transparent };

            if (Session.IsAdmin)
            {
                var btnAdd = MakeBtn("+ Add Course", Color.FromArgb(30, 58, 138), 0);
                btnAdd.Click += (s, e) => OpenForm(null);
                toolbar.Controls.Add(btnAdd);

                var btnEdit = MakeBtn("✏ Edit", Color.FromArgb(5, 150, 105), 140);
                btnEdit.Click += (s, e) => OpenForm(GetSelected());
                toolbar.Controls.Add(btnEdit);

                var btnDel = MakeBtn("🗑 Delete", Color.FromArgb(185, 28, 28), 240);
                btnDel.Click += (s, e) => DeleteSelected();
                toolbar.Controls.Add(btnDel);
            }

            txtSearch = new TextBox
            {
                PlaceholderText = "Search by name or code...",
                Location = new Point(360, 14), Size = new Size(220, 28),
                Font = new Font("Segoe UI", 10F)
            };
            txtSearch.TextChanged += (s, e) => FilterGrid();
            toolbar.Controls.Add(txtSearch);

            dgv = BuildGrid();
            dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && Session.IsAdmin) OpenForm(GetSelected()); };

            Controls.Add(dgv);
            Controls.Add(toolbar);
        }

        private void LoadData()
        {
            dgv.DataSource = _ctrl.GetAll().Select(c => new
            {
                c.CourseID, c.CourseCode, c.CourseName,
                Department = c.DepartmentName, Credit_Hours = c.CreditHours
            }).ToList();
            if (dgv.Columns.Contains("CourseID")) dgv.Columns["CourseID"].Visible = false;
        }

        private void FilterGrid()
        {
            var q = txtSearch.Text.ToLower();
            dgv.DataSource = _ctrl.GetAll()
                .Where(c => c.CourseName.ToLower().Contains(q) || c.CourseCode.ToLower().Contains(q) || c.DepartmentName.ToLower().Contains(q))
                .Select(c => new { c.CourseID, c.CourseCode, c.CourseName, Department = c.DepartmentName, Credit_Hours = c.CreditHours })
                .ToList();
            if (dgv.Columns.Contains("CourseID")) dgv.Columns["CourseID"].Visible = false;
        }

        private Course? GetSelected()
        {
            if (dgv.SelectedRows.Count == 0) return null;
            int id = (int)dgv.SelectedRows[0].Cells["CourseID"].Value;
            return _ctrl.GetAll().FirstOrDefault(c => c.CourseID == id);
        }

        private void OpenForm(Course? course)
        {
            var form = new CourseFormDialog(course, _deptCtrl.GetAll());
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void DeleteSelected()
        {
            var c = GetSelected();
            if (c == null) return;
            if (MessageBox.Show($"Delete course '{c.CourseName}'?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { _ctrl.Delete(c.CourseID); LoadData(); }
                catch { MessageBox.Show("Cannot delete: course has linked workload assignments.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private DataGridView BuildGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9.5F), GridColor = Color.FromArgb(226, 232, 240),
                RowTemplate = { Height = 36 }
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 138);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            g.ColumnHeadersHeight = 38;
            g.EnableHeadersVisualStyles = false;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            return g;
        }

        private Button MakeBtn(string text, Color color, int x) => new()
        {
            Text = text, BackColor = color, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Location = new Point(x, 12), Size = new Size(130, 28),
            FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand
        };
    }

    public class CourseFormDialog : Form
    {
        private readonly CourseController _ctrl = new();
        private readonly Course? _course;
        private TextBox txtName = null!, txtCode = null!, txtCredits = null!;
        private ComboBox cmbDept = null!;

        public CourseFormDialog(Course? course, List<Department> depts)
        {
            _course = course;
            Text = course == null ? "Add Course" : "Edit Course";
            Size = new Size(440, 360);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;

            var header = new Panel { BackColor = Color.FromArgb(30, 58, 138), Dock = DockStyle.Top, Height = 50 };
            header.Controls.Add(new Label
            {
                Text = course == null ? "➕  Add New Course" : "✏  Edit Course",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            });
            Controls.Add(header);

            var pnl = new Panel { Location = new Point(0, 60), Size = new Size(440, 280) };
            int y = 10;

            AddLbl(pnl, "Course Name *", y); y += 22;
            txtName = AddTxt(pnl, y); y += 40;

            AddLbl(pnl, "Course Code *", y); y += 22;
            txtCode = AddTxt(pnl, y); y += 40;

            AddLbl(pnl, "Department *", y); y += 22;
            cmbDept = new ComboBox
            {
                Location = new Point(20, y), Size = new Size(390, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                DisplayMember = "DepartmentName", ValueMember = "DepartmentID"
            };
            cmbDept.DataSource = depts;
            pnl.Controls.Add(cmbDept); y += 40;

            AddLbl(pnl, "Credit Hours *", y); y += 22;
            txtCredits = AddTxt(pnl, y); y += 40;

            var btnSave = new Button
            {
                Text = "💾  Save Course", BackColor = Color.FromArgb(30, 58, 138), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(20, y), Size = new Size(150, 34),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCode.Text) || cmbDept.SelectedItem == null)
                { MessageBox.Show("All fields are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!int.TryParse(txtCredits.Text, out int credits) || credits <= 0)
                { MessageBox.Show("Enter valid credit hours.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                var c = new Course
                {
                    CourseName = txtName.Text.Trim(),
                    CourseCode = txtCode.Text.Trim().ToUpper(),
                    DepartmentID = (int)cmbDept.SelectedValue!,
                    CreditHours = credits
                };
                if (_course == null) _ctrl.Add(c);
                else { c.CourseID = _course.CourseID; _ctrl.Update(c); }
                DialogResult = DialogResult.OK; Close();
            };
            pnl.Controls.Add(btnSave);

            var btnCancel = new Button
            {
                Text = "Cancel", Location = new Point(180, y), Size = new Size(80, 34),
                Font = new Font("Segoe UI", 10F), Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            pnl.Controls.Add(btnCancel);

            Controls.Add(pnl);

            if (course != null)
            {
                txtName.Text = course.CourseName;
                txtCode.Text = course.CourseCode;
                cmbDept.SelectedValue = course.DepartmentID;
                txtCredits.Text = course.CreditHours.ToString();
            }
        }

        private void AddLbl(Panel p, string text, int y) =>
            p.Controls.Add(new Label
            {
                Text = text, Location = new Point(20, y), Size = new Size(390, 18),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81)
            });

        private TextBox AddTxt(Panel p, int y)
        {
            var t = new TextBox { Location = new Point(20, y), Size = new Size(390, 26), Font = new Font("Segoe UI", 10F) };
            p.Controls.Add(t); return t;
        }
    }
}
