using AcademicWorkloadSystem.Controllers;
using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Models;

namespace AcademicWorkloadSystem.Views
{
    public class ActivitiesPanel : UserControl
    {
        private readonly ActivityController _ctrl = new();
        private readonly WorkloadController _workloadCtrl = new();
        private readonly LecturerController _lecCtrl = new();
        private DataGridView dgv = null!;
        private ComboBox cmbFilterTerm = null!, cmbFilterLec = null!;

        public ActivitiesPanel()
        {
            BackColor = Color.FromArgb(248, 250, 252);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var toolbar = new Panel { Height = 54, Dock = DockStyle.Top, BackColor = Color.Transparent, Padding = new Padding(0, 10, 0, 0) };

            // Lecturers can add their own; HOD/Admin can view all
            var btnAdd = MakeBtn("+ Log Activity", Color.FromArgb(30, 58, 138), 0);
            btnAdd.Click += (s, e) => OpenForm();
            toolbar.Controls.Add(btnAdd);

            if (Session.IsAdmin || Session.IsHOD)
            {
                var btnDel = MakeBtn("🗑 Delete", Color.FromArgb(185, 28, 28), 150);
                btnDel.Click += (s, e) => DeleteSelected();
                toolbar.Controls.Add(btnDel);
            }

            // Filter by term
            toolbar.Controls.Add(new Label { Text = "Term:", Location = new Point(310, 16), Size = new Size(40, 22), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81) });
            cmbFilterTerm = new ComboBox { Location = new Point(354, 12), Size = new Size(180, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F) };
            cmbFilterTerm.Items.Add(new AcademicTerm { TermID = 0, TermName = "All Terms", AcademicYear = "" });
            _workloadCtrl.GetAllTerms().ForEach(t => cmbFilterTerm.Items.Add(t));
            cmbFilterTerm.SelectedIndex = 0;
            cmbFilterTerm.SelectedIndexChanged += (s, e) => LoadData();
            toolbar.Controls.Add(cmbFilterTerm);

            // HOD/Admin can filter by lecturer
            if (Session.IsAdmin || Session.IsHOD)
            {
                toolbar.Controls.Add(new Label { Text = "Lecturer:", Location = new Point(548, 16), Size = new Size(65, 22), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81) });
                cmbFilterLec = new ComboBox { Location = new Point(616, 12), Size = new Size(180, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F), DisplayMember = "FullName", ValueMember = "LecturerID" };
                cmbFilterLec.Items.Add(new Lecturer { LecturerID = 0, FullName = "All Lecturers" });
                _lecCtrl.GetAll().ForEach(l => cmbFilterLec.Items.Add(l));
                cmbFilterLec.SelectedIndex = 0;
                cmbFilterLec.SelectedIndexChanged += (s, e) => LoadData();
                toolbar.Controls.Add(cmbFilterLec);
            }

            dgv = BuildGrid();
            Controls.Add(dgv);
            Controls.Add(toolbar);
        }

        private void LoadData()
        {
            int? termID = cmbFilterTerm.SelectedItem is AcademicTerm t && t.TermID != 0 ? t.TermID : null;
            int? lecID = null;

            if (Session.IsLecturer)
                lecID = Session.LecturerID;
            else if (cmbFilterLec?.SelectedItem is Lecturer l && l.LecturerID != 0)
                lecID = l.LecturerID;

            dgv.DataSource = _ctrl.GetActivities(lecID, termID).Select(a => new
            {
                a.ActivityID, a.LecturerName, a.ActivityType,
                a.Description, Hours = a.HoursSpent,
                Date = a.ActivityDate.ToString("MMM dd, yyyy"), a.TermName
            }).ToList();
            if (dgv.Columns.Contains("ActivityID")) dgv.Columns["ActivityID"].Visible = false;
        }

        private void OpenForm()
        {
            var form = new ActivityFormDialog(_ctrl, _workloadCtrl, _lecCtrl);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void DeleteSelected()
        {
            if (dgv.SelectedRows.Count == 0) return;
            int id = (int)dgv.SelectedRows[0].Cells["ActivityID"].Value;
            if (MessageBox.Show("Delete this activity record?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _ctrl.Delete(id);
                LoadData();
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

    public class ActivityFormDialog : Form
    {
        private readonly ActivityController _ctrl;
        private readonly WorkloadController _workloadCtrl;
        private readonly LecturerController _lecCtrl;
        private ComboBox cmbLec = null!, cmbTerm = null!, cmbType = null!;
        private TextBox txtDesc = null!, txtHours = null!;
        private DateTimePicker dtpDate = null!;

        public ActivityFormDialog(ActivityController ctrl, WorkloadController workloadCtrl, LecturerController lecCtrl)
        {
            _ctrl = ctrl; _workloadCtrl = workloadCtrl; _lecCtrl = lecCtrl;
            Text = "Log Academic Activity";
            Size = new Size(460, 480);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;
            BuildUI();
        }

        private void BuildUI()
        {
            var header = new Panel { BackColor = Color.FromArgb(30, 58, 138), Dock = DockStyle.Top, Height = 50 };
            header.Controls.Add(new Label
            {
                Text = "📝  Log Academic Activity",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            });
            Controls.Add(header);

            var pnl = new Panel { Location = new Point(0, 60), Size = new Size(460, 400), AutoScroll = true };
            int y = 10;

            // Lecturer selector — if lecturer, auto-select self
            AddLbl(pnl, "Lecturer *", y); y += 22;
            cmbLec = new ComboBox
            {
                Location = new Point(20, y), Size = new Size(400, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                DisplayMember = "FullName", ValueMember = "LecturerID"
            };
            var lecs = _lecCtrl.GetAll();
            cmbLec.DataSource = lecs;
            if (Session.IsLecturer && Session.LecturerID.HasValue)
            {
                cmbLec.SelectedValue = Session.LecturerID.Value;
                cmbLec.Enabled = false;
            }
            pnl.Controls.Add(cmbLec); y += 40;

            AddLbl(pnl, "Academic Term *", y); y += 22;
            cmbTerm = new ComboBox
            {
                Location = new Point(20, y), Size = new Size(400, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                DisplayMember = "ToString", ValueMember = "TermID"
            };
            _workloadCtrl.GetAllTerms().ForEach(t => cmbTerm.Items.Add(t));
            if (cmbTerm.Items.Count > 0) cmbTerm.SelectedIndex = 0;
            pnl.Controls.Add(cmbTerm); y += 40;

            AddLbl(pnl, "Activity Type *", y); y += 22;
            cmbType = new ComboBox
            {
                Location = new Point(20, y), Size = new Size(400, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F)
            };
            cmbType.Items.AddRange(new[] { "Teaching", "Research", "Supervision", "Administrative" });
            cmbType.SelectedIndex = 0;
            pnl.Controls.Add(cmbType); y += 40;

            AddLbl(pnl, "Description", y); y += 22;
            txtDesc = new TextBox
            {
                Location = new Point(20, y), Size = new Size(400, 60),
                Font = new Font("Segoe UI", 10F), Multiline = true
            };
            pnl.Controls.Add(txtDesc); y += 72;

            AddLbl(pnl, "Hours Spent *", y); y += 22;
            txtHours = new TextBox { Location = new Point(20, y), Size = new Size(120, 26), Font = new Font("Segoe UI", 10F) };
            pnl.Controls.Add(txtHours); y += 40;

            AddLbl(pnl, "Activity Date *", y); y += 22;
            dtpDate = new DateTimePicker
            {
                Location = new Point(20, y), Size = new Size(200, 26),
                Font = new Font("Segoe UI", 10F), Format = DateTimePickerFormat.Short, Value = DateTime.Today
            };
            pnl.Controls.Add(dtpDate); y += 44;

            var btnSave = new Button
            {
                Text = "💾  Save Activity", BackColor = Color.FromArgb(30, 58, 138), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(20, y), Size = new Size(150, 34),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            pnl.Controls.Add(btnSave);

            var btnCancel = new Button
            {
                Text = "Cancel", Location = new Point(180, y), Size = new Size(80, 34),
                Font = new Font("Segoe UI", 10F), Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            pnl.Controls.Add(btnCancel);

            Controls.Add(pnl);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbLec.SelectedItem is not Lecturer lec || cmbTerm.SelectedItem is not AcademicTerm term || cmbType.SelectedItem == null)
            { MessageBox.Show("Please fill all required fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!decimal.TryParse(txtHours.Text, out decimal hours) || hours <= 0)
            { MessageBox.Show("Enter valid hours spent.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            _ctrl.Add(new LecturerActivity
            {
                LecturerID = lec.LecturerID,
                TermID = term.TermID,
                ActivityType = cmbType.SelectedItem.ToString()!,
                Description = txtDesc.Text.Trim(),
                HoursSpent = hours,
                ActivityDate = dtpDate.Value
            });
            DialogResult = DialogResult.OK;
            Close();
        }

        private void AddLbl(Panel p, string text, int y) =>
            p.Controls.Add(new Label
            {
                Text = text, Location = new Point(20, y), Size = new Size(400, 18),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81)
            });
    }
}
