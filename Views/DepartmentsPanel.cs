using AcademicWorkloadSystem.Controllers;
using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Models;

namespace AcademicWorkloadSystem.Views
{
    public class DepartmentsPanel : UserControl
    {
        private readonly DepartmentController _ctrl = new();
        private DataGridView dgv = null!;

        public DepartmentsPanel()
        {
            if (!Session.IsAdmin) { Controls.Add(new Label { Text = "Access Denied.", Font = new Font("Segoe UI", 12F), ForeColor = Color.Red, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }); return; }
            BackColor = Color.FromArgb(248, 250, 252);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var toolbar = new Panel { Height = 50, Dock = DockStyle.Top, BackColor = Color.Transparent };

            var btnAdd = MakeBtn("+ Add Department", Color.FromArgb(30, 58, 138), 0);
            btnAdd.Click += (s, e) => OpenForm(null);
            toolbar.Controls.Add(btnAdd);

            var btnEdit = MakeBtn("✏ Edit", Color.FromArgb(5, 150, 105), 140);
            btnEdit.Click += (s, e) => OpenForm(GetSelected());
            toolbar.Controls.Add(btnEdit);

            var btnDel = MakeBtn("🗑 Delete", Color.FromArgb(185, 28, 28), 240);
            btnDel.Click += (s, e) => DeleteSelected();
            toolbar.Controls.Add(btnDel);

            dgv = BuildGrid();
            dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenForm(GetSelected()); };

            Controls.Add(dgv);
            Controls.Add(toolbar);
        }

        private void LoadData()
        {
            dgv.DataSource = _ctrl.GetAll().Select(d => new { d.DepartmentID, d.DepartmentName, d.DepartmentCode }).ToList();
            if (dgv.Columns.Contains("DepartmentID")) dgv.Columns["DepartmentID"].Visible = false;
        }

        private Department? GetSelected()
        {
            if (dgv.SelectedRows.Count == 0) return null;
            int id = (int)dgv.SelectedRows[0].Cells["DepartmentID"].Value;
            return _ctrl.GetAll().FirstOrDefault(d => d.DepartmentID == id);
        }

        private void OpenForm(Department? dept)
        {
            var form = new DepartmentFormDialog(dept);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void DeleteSelected()
        {
            var d = GetSelected();
            if (d == null) return;
            if (MessageBox.Show($"Delete '{d.DepartmentName}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { _ctrl.Delete(d.DepartmentID); LoadData(); }
                catch { MessageBox.Show("Cannot delete: department has linked records.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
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
                Font = new Font("Segoe UI", 9.5F), GridColor = Color.FromArgb(226, 232, 240)
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 138);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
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

    public class DepartmentFormDialog : Form
    {
        private readonly DepartmentController _ctrl = new();
        private readonly Department? _dept;
        private TextBox txtName = null!, txtCode = null!;

        public DepartmentFormDialog(Department? dept)
        {
            _dept = dept;
            Text = dept == null ? "Add Department" : "Edit Department";
            Size = new Size(380, 220);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BuildUI();
            if (dept != null) { txtName.Text = dept.DepartmentName; txtCode.Text = dept.DepartmentCode; }
        }

        private void BuildUI()
        {
            int y = 20;
            AddLabelAndBox("Department Name:", ref txtName!, ref y);
            AddLabelAndBox("Department Code:", ref txtCode!, ref y);

            var btnSave = new Button { Text = "Save", BackColor = Color.FromArgb(30, 58, 138), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(20, y), Size = new Size(90, 30), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCode.Text))
                { MessageBox.Show("All fields required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                var d = new Department { DepartmentName = txtName.Text.Trim(), DepartmentCode = txtCode.Text.Trim().ToUpper() };
                if (_dept == null) _ctrl.Add(d);
                else { d.DepartmentID = _dept.DepartmentID; _ctrl.Update(d); }
                DialogResult = DialogResult.OK; Close();
            };
            Controls.Add(btnSave);
            var btnCancel = new Button { Text = "Cancel", Location = new Point(120, y), Size = new Size(80, 30), Font = new Font("Segoe UI", 10F) };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);
        }

        private void AddLabelAndBox(string label, ref TextBox txt, ref int y)
        {
            Controls.Add(new Label { Text = label, Location = new Point(20, y), Size = new Size(330, 18), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81) });
            y += 22;
            txt = new TextBox { Location = new Point(20, y), Size = new Size(330, 26), Font = new Font("Segoe UI", 10F) };
            Controls.Add(txt); y += 40;
        }
    }
}
