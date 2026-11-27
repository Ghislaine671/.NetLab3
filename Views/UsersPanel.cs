using AcademicWorkloadSystem.Controllers;
using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Models;

namespace AcademicWorkloadSystem.Views
{
    public class UsersPanel : UserControl
    {
        private readonly UserController _ctrl = new();
        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;

        public UsersPanel()
        {
            if (!Session.IsAdmin) { Controls.Add(new Label { Text = "Access Denied.", Font = new Font("Segoe UI", 12F), ForeColor = Color.Red, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }); return; }
            BackColor = Color.FromArgb(248, 250, 252);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var toolbar = new Panel { Height = 50, Dock = DockStyle.Top, BackColor = Color.Transparent };

            var btnAdd = CreateButton("+ Add User", Color.FromArgb(30, 58, 138));
            btnAdd.Click += (s, e) => OpenForm(null);
            toolbar.Controls.Add(btnAdd);

            txtSearch = new TextBox { PlaceholderText = "Search users...", Location = new Point(130, 12), Size = new Size(220, 28), Font = new Font("Segoe UI", 10F) };
            txtSearch.TextChanged += (s, e) => FilterGrid();
            toolbar.Controls.Add(txtSearch);

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9.5F),
                GridColor = Color.FromArgb(226, 232, 240)
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 138);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenForm(GetSelected()); };

            var btnEdit = CreateButton("✏ Edit", Color.FromArgb(5, 150, 105));
            btnEdit.Location = new Point(360, 12);
            btnEdit.Click += (s, e) => OpenForm(GetSelected());
            toolbar.Controls.Add(btnEdit);

            var btnDelete = CreateButton("🗑 Delete", Color.FromArgb(185, 28, 28));
            btnDelete.Location = new Point(460, 12);
            btnDelete.Click += (s, e) => DeleteSelected();
            toolbar.Controls.Add(btnDelete);

            var btnReset = CreateButton("🔑 Reset Pwd", Color.FromArgb(124, 58, 237));
            btnReset.Location = new Point(560, 12);
            btnReset.Width = 110;
            btnReset.Click += (s, e) => ResetPassword();
            toolbar.Controls.Add(btnReset);

            Controls.Add(dgv);
            Controls.Add(toolbar);
        }

        private void LoadData()
        {
            var users = _ctrl.GetAllUsers();
            dgv.DataSource = users.Select(u => new
            {
                u.UserID, u.FullName, u.Email, u.Role,
                Status = u.IsActive ? "Active" : "Inactive",
                u.CreatedAt
            }).ToList();
            if (dgv.Columns.Contains("UserID")) dgv.Columns["UserID"].Visible = false;
        }

        private void FilterGrid()
        {
            var q = txtSearch.Text.ToLower();
            var users = _ctrl.GetAllUsers()
                .Where(u => u.FullName.ToLower().Contains(q) || u.Email.ToLower().Contains(q) || u.Role.ToLower().Contains(q))
                .Select(u => new { u.UserID, u.FullName, u.Email, u.Role, Status = u.IsActive ? "Active" : "Inactive", u.CreatedAt })
                .ToList();
            dgv.DataSource = users;
            if (dgv.Columns.Contains("UserID")) dgv.Columns["UserID"].Visible = false;
        }

        private User? GetSelected()
        {
            if (dgv.SelectedRows.Count == 0) return null;
            int id = (int)dgv.SelectedRows[0].Cells["UserID"].Value;
            return _ctrl.GetAllUsers().FirstOrDefault(u => u.UserID == id);
        }

        private void OpenForm(User? user)
        {
            var form = new UserFormDialog(user);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void DeleteSelected()
        {
            var user = GetSelected();
            if (user == null) return;
            if (user.UserID == Session.UserID) { MessageBox.Show("Cannot delete your own account.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (MessageBox.Show($"Delete user '{user.FullName}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _ctrl.DeleteUser(user.UserID);
                LoadData();
            }
        }

        private void ResetPassword()
        {
            var user = GetSelected();
            if (user == null) return;
            using var dlg = new InputDialog("Reset Password", $"Enter new password for {user.FullName}:");
            if (dlg.ShowDialog() != DialogResult.OK || string.IsNullOrWhiteSpace(dlg.InputValue)) return;
            _ctrl.ResetPassword(user.UserID, dlg.InputValue);
            MessageBox.Show("Password reset successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private Button CreateButton(string text, Color color)
        {
            return new Button
            {
                Text = text, BackColor = color, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(0, 12), Size = new Size(120, 28),
                FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand
            };
        }
    }

    public class UserFormDialog : Form
    {
        private readonly UserController _ctrl = new();
        private readonly User? _user;
        private TextBox txtName = null!, txtEmail = null!, txtPassword = null!;
        private ComboBox cmbRole = null!;
        private CheckBox chkActive = null!;

        public UserFormDialog(User? user)
        {
            _user = user;
            Text = user == null ? "Add User" : "Edit User";
            Size = new Size(420, 380);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BuildUI();
            if (user != null) PopulateFields();
        }

        private void BuildUI()
        {
            int y = 20;
            AddField("Full Name:", ref txtName!, ref y);
            AddField("Email:", ref txtEmail!, ref y);
            if (_user == null) AddField("Password:", ref txtPassword!, ref y, isPassword: true);

            AddLabel("Role:", y); y += 22;
            cmbRole = new ComboBox { Location = new Point(20, y), Size = new Size(360, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            cmbRole.Items.AddRange(new[] { "Admin", "HOD", "Lecturer" });
            Controls.Add(cmbRole); y += 40;

            chkActive = new CheckBox { Text = "Active", Location = new Point(20, y), Font = new Font("Segoe UI", 10F), Checked = true };
            Controls.Add(chkActive); y += 40;

            var btnSave = new Button { Text = "Save", BackColor = Color.FromArgb(30, 58, 138), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(20, y), Size = new Size(100, 32), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Cancel", Location = new Point(130, y), Size = new Size(80, 32), Font = new Font("Segoe UI", 10F) };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);
        }

        private void AddField(string label, ref TextBox txt, ref int y, bool isPassword = false)
        {
            AddLabel(label, y); y += 22;
            txt = new TextBox { Location = new Point(20, y), Size = new Size(360, 26), Font = new Font("Segoe UI", 10F) };
            if (isPassword) txt.PasswordChar = '●';
            Controls.Add(txt); y += 40;
        }

        private void AddLabel(string text, int y)
        {
            Controls.Add(new Label { Text = text, Location = new Point(20, y), Size = new Size(360, 18), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81) });
        }

        private void PopulateFields()
        {
            txtName.Text = _user!.FullName;
            txtEmail.Text = _user.Email;
            cmbRole.SelectedItem = _user.Role;
            chkActive.Checked = _user.IsActive;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || cmbRole.SelectedItem == null)
            { MessageBox.Show("Please fill all required fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (_ctrl.EmailExists(txtEmail.Text.Trim(), _user?.UserID ?? 0))
            { MessageBox.Show("Email already exists.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (_user == null)
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text)) { MessageBox.Show("Password is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                _ctrl.AddUser(new User { FullName = txtName.Text.Trim(), Email = txtEmail.Text.Trim(), Role = cmbRole.SelectedItem.ToString()!, IsActive = chkActive.Checked }, txtPassword.Text);
            }
            else
            {
                _user.FullName = txtName.Text.Trim();
                _user.Email = txtEmail.Text.Trim();
                _user.Role = cmbRole.SelectedItem.ToString()!;
                _user.IsActive = chkActive.Checked;
                _ctrl.UpdateUser(_user);
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

namespace AcademicWorkloadSystem.Views
{
    public class InputDialog : Form
    {
        public string InputValue => txtInput.Text;
        private TextBox txtInput = null!;

        public InputDialog(string title, string prompt)
        {
            Text = title;
            Size = new Size(380, 160);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;

            Controls.Add(new Label
            {
                Text = prompt, Location = new Point(16, 16),
                Size = new Size(340, 20), Font = new Font("Segoe UI", 9.5F)
            });
            txtInput = new TextBox
            {
                Location = new Point(16, 42), Size = new Size(340, 26),
                Font = new Font("Segoe UI", 10F), PasswordChar = '●'
            };
            Controls.Add(txtInput);

            var btnOk = new Button
            {
                Text = "OK", BackColor = Color.FromArgb(30, 58, 138), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(16, 80), Size = new Size(80, 30),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            Controls.Add(btnOk);

            var btnCancel = new Button
            {
                Text = "Cancel", Location = new Point(106, 80), Size = new Size(80, 30),
                Font = new Font("Segoe UI", 9.5F)
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);
            AcceptButton = btnOk;
        }
    }
}
