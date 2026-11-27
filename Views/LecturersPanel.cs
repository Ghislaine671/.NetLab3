using AcademicWorkloadSystem.Controllers;
using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Models;

namespace AcademicWorkloadSystem.Views
{
    public class LecturersPanel : UserControl
    {
        private readonly LecturerController _ctrl = new();
        private readonly DepartmentController _deptCtrl = new();
        private readonly UserController _userCtrl = new();
        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;

        public LecturersPanel()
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
                var btnAdd = MakeBtn("+ Add Lecturer", Color.FromArgb(30, 58, 138), 0);
                btnAdd.Click += (s, e) => OpenForm(null);
                toolbar.Controls.Add(btnAdd);

                var btnEdit = MakeBtn("✏ Edit", Color.FromArgb(5, 150, 105), 150);
                btnEdit.Click += (s, e) => OpenForm(GetSelected());
                toolbar.Controls.Add(btnEdit);

                var btnDel = MakeBtn("🗑 Delete", Color.FromArgb(185, 28, 28), 250);
                btnDel.Click += (s, e) => DeleteSelected();
                toolbar.Controls.Add(btnDel);
            }

            txtSearch = new TextBox
            {
                PlaceholderText = "Search lecturers...",
                Location = new Point(360, 14),
                Size = new Size(220, 28),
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
            dgv.DataSource = _ctrl.GetAll().Select(l => new
            {
                l.LecturerID,
                l.FullName,
                l.Email,
                Department = l.DepartmentName,
                l.Qualification,
                l.Specialization,
                Max_Hours = l.MaxWorkloadHours
            }).ToList();
            if (dgv.Columns.Contains("LecturerID")) dgv.Columns["LecturerID"].Visible = false;
        }

        private void FilterGrid()
        {
            var q = txtSearch.Text.ToLower();
            dgv.DataSource = _ctrl.GetAll()
                .Where(l => l.FullName.ToLower().Contains(q) || l.Email.ToLower().Contains(q) || l.DepartmentName.ToLower().Contains(q))
                .Select(l => new { l.LecturerID, l.FullName, l.Email, Department = l.DepartmentName, l.Qualification, l.Specialization, Max_Hours = l.MaxWorkloadHours })
                .ToList();
            if (dgv.Columns.Contains("LecturerID")) dgv.Columns["LecturerID"].Visible = false;
        }

        private Lecturer? GetSelected()
        {
            if (dgv.SelectedRows.Count == 0) return null;
            int id = (int)dgv.SelectedRows[0].Cells["LecturerID"].Value;
            return _ctrl.GetAll().FirstOrDefault(l => l.LecturerID == id);
        }

        private void OpenForm(Lecturer? lec)
        {
            var form = new LecturerFormDialog(lec, _deptCtrl.GetAll(), _userCtrl.GetAllUsers());
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void DeleteSelected()
        {
            var l = GetSelected();
            if (l == null) return;
            if (MessageBox.Show($"Delete lecturer '{l.FullName}'?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { _ctrl.Delete(l.LecturerID); LoadData(); }
                catch { MessageBox.Show("Cannot delete: lecturer has linked records.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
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
            Location = new Point(x, 12), Size = new Size(140, 28),
            FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand
        };
    }

    public class LecturerFormDialog : Form
    {
        private readonly LecturerController _ctrl = new();
        private readonly Lecturer? _lec;
        private readonly List<Department> _depts;
        private readonly List<User> _users;
        private TextBox txtName = null!, txtEmail = null!, txtQual = null!, txtSpec = null!, txtMaxHours = null!;
        private ComboBox cmbDept = null!, cmbUser = null!;

        public LecturerFormDialog(Lecturer? lec, List<Department> depts, List<User> users)
        {
            _lec = lec; _depts = depts; _users = users;
            Text = lec == null ? "Add Lecturer" : "Edit Lecturer";
            Size = new Size(460, 500);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;
            BuildUI();
            if (lec != null) Populate();
        }

        private void BuildUI()
        {
            // Header bar
            var header = new Panel { BackColor = Color.FromArgb(30, 58, 138), Dock = DockStyle.Top, Height = 50 };
            header.Controls.Add(new Label
            {
                Text = _lec == null ? "➕  Register New Lecturer" : "✏  Edit Lecturer Profile",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            });
            Controls.Add(header);

            var pnl = new Panel { Location = new Point(0, 60), Size = new Size(460, 380), AutoScroll = true };

            int y = 10;
            AddRow(pnl, "Full Name *", ref txtName!, ref y);
            AddRow(pnl, "Email Address *", ref txtEmail!, ref y);

            AddLbl(pnl, "Department *", y); y += 22;
            cmbDept = new ComboBox
            {
                Location = new Point(20, y), Size = new Size(400, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                DisplayMember = "DepartmentName", ValueMember = "DepartmentID"
            };
            cmbDept.DataSource = _depts;
            pnl.Controls.Add(cmbDept); y += 40;

            if (_lec == null)
            {
                AddLbl(pnl, "Link to User Account (Lecturer role) *", y); y += 22;
                var lecturerUsers = _users.Where(u => u.Role == "Lecturer").ToList();
                cmbUser = new ComboBox
                {
                    Location = new Point(20, y), Size = new Size(400, 26),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 10F),
                    DisplayMember = "FullName", ValueMember = "UserID"
                };
                cmbUser.DataSource = lecturerUsers;
                pnl.Controls.Add(cmbUser); y += 40;
            }

            AddRow(pnl, "Qualification (e.g. PhD, MSc)", ref txtQual!, ref y);
            AddRow(pnl, "Specialization", ref txtSpec!, ref y);
            AddRow(pnl, "Max Workload Hours/Week *", ref txtMaxHours!, ref y);
            txtMaxHours.Text = "40";

            // Buttons
            var btnSave = new Button
            {
                Text = "💾  Save Lecturer",
                BackColor = Color.FromArgb(30, 58, 138), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(20, y),
                Size = new Size(160, 34), Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            pnl.Controls.Add(btnSave);

            var btnCancel = new Button
            {
                Text = "Cancel", Location = new Point(190, y), Size = new Size(90, 34),
                Font = new Font("Segoe UI", 10F), Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            pnl.Controls.Add(btnCancel);

            Controls.Add(pnl);
        }

        private void Populate()
        {
            txtName.Text = _lec!.FullName;
            txtEmail.Text = _lec.Email;
            cmbDept.SelectedValue = _lec.DepartmentID;
            txtQual.Text = _lec.Qualification;
            txtSpec.Text = _lec.Specialization;
            txtMaxHours.Text = _lec.MaxWorkloadHours.ToString();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || cmbDept.SelectedItem == null)
            { MessageBox.Show("Name, Email and Department are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!int.TryParse(txtMaxHours.Text, out int maxH) || maxH <= 0)
            { MessageBox.Show("Enter a valid max workload hours.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var l = new Lecturer
            {
                FullName = txtName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                DepartmentID = (int)cmbDept.SelectedValue!,
                Qualification = txtQual.Text.Trim(),
                Specialization = txtSpec.Text.Trim(),
                MaxWorkloadHours = maxH
            };

            if (_lec == null)
            {
                if (cmbUser?.SelectedItem == null)
                { MessageBox.Show("Select a user account to link.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                l.UserID = (int)cmbUser.SelectedValue!;
                _ctrl.Add(l);
            }
            else
            {
                l.LecturerID = _lec.LecturerID;
                l.UserID = _lec.UserID;
                _ctrl.Update(l);
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void AddRow(Panel p, string label, ref TextBox txt, ref int y)
        {
            AddLbl(p, label, y); y += 22;
            txt = new TextBox { Location = new Point(20, y), Size = new Size(400, 26), Font = new Font("Segoe UI", 10F) };
            p.Controls.Add(txt); y += 40;
        }

        private void AddLbl(Panel p, string text, int y) =>
            p.Controls.Add(new Label
            {
                Text = text, Location = new Point(20, y), Size = new Size(400, 18),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81)
            });
    }
}
