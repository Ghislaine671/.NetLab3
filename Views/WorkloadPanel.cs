using AcademicWorkloadSystem.Controllers;
using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Models;

namespace AcademicWorkloadSystem.Views
{
    public class WorkloadPanel : UserControl
    {
        private readonly WorkloadController _ctrl = new();
        private readonly LecturerController _lecCtrl = new();
        private readonly CourseController _courseCtrl = new();
        private readonly NotificationController _notifCtrl = new();

        private TabControl tabs = null!;

        public WorkloadPanel()
        {
            BackColor = Color.FromArgb(248, 250, 252);
            BuildUI();
        }

        private void BuildUI()
        {
            tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                Padding = new Point(16, 6)
            };

            var tabAssign = new TabPage("📋  Assignments") { BackColor = Color.White };
            var tabTerms = new TabPage("📅  Academic Terms") { BackColor = Color.White };
            var tabSummary = new TabPage("📊  Workload Summary") { BackColor = Color.White };

            BuildAssignmentsTab(tabAssign);
            BuildTermsTab(tabTerms);
            BuildSummaryTab(tabSummary);

            tabs.TabPages.Add(tabAssign);
            tabs.TabPages.Add(tabTerms);
            tabs.TabPages.Add(tabSummary);

            Controls.Add(tabs);
        }

        // ─── ASSIGNMENTS TAB ───────────────────────────────────────────────
        private DataGridView dgvAssign = null!;
        private ComboBox cmbFilterTerm = null!, cmbFilterLec = null!;

        private void BuildAssignmentsTab(TabPage tab)
        {
            var toolbar = new Panel { Height = 54, Dock = DockStyle.Top, BackColor = Color.Transparent, Padding = new Padding(0, 10, 0, 0) };

            if (Session.IsAdmin || Session.IsHOD)
            {
                var btnAssign = MakeBtn("+ Assign Workload", Color.FromArgb(30, 58, 138), 0);
                btnAssign.Click += (s, e) => OpenAssignForm();
                toolbar.Controls.Add(btnAssign);

                var btnRemove = MakeBtn("🗑 Remove", Color.FromArgb(185, 28, 28), 160);
                btnRemove.Click += (s, e) => RemoveAssignment();
                toolbar.Controls.Add(btnRemove);
            }

            toolbar.Controls.Add(new Label { Text = "Term:", Location = new Point(310, 16), Size = new Size(40, 22), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81) });
            cmbFilterTerm = new ComboBox { Location = new Point(354, 12), Size = new Size(180, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F), DisplayMember = "ToString", ValueMember = "TermID" };
            cmbFilterTerm.Items.Add(new AcademicTerm { TermID = 0, TermName = "All Terms", AcademicYear = "" });
            _ctrl.GetAllTerms().ForEach(t => cmbFilterTerm.Items.Add(t));
            cmbFilterTerm.SelectedIndex = 0;
            cmbFilterTerm.SelectedIndexChanged += (s, e) => LoadAssignments();
            toolbar.Controls.Add(cmbFilterTerm);

            toolbar.Controls.Add(new Label { Text = "Lecturer:", Location = new Point(548, 16), Size = new Size(65, 22), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81) });
            cmbFilterLec = new ComboBox { Location = new Point(616, 12), Size = new Size(180, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F), DisplayMember = "FullName", ValueMember = "LecturerID" };
            cmbFilterLec.Items.Add(new Lecturer { LecturerID = 0, FullName = "All Lecturers" });
            _lecCtrl.GetAll().ForEach(l => cmbFilterLec.Items.Add(l));
            cmbFilterLec.SelectedIndex = 0;
            cmbFilterLec.SelectedIndexChanged += (s, e) => LoadAssignments();
            toolbar.Controls.Add(cmbFilterLec);

            dgvAssign = BuildGrid();
            tab.Controls.Add(dgvAssign);
            tab.Controls.Add(toolbar);
            LoadAssignments();
        }

        private void LoadAssignments()
        {
            int? termID = cmbFilterTerm.SelectedItem is AcademicTerm t && t.TermID != 0 ? t.TermID : null;
            int? lecID = cmbFilterLec.SelectedItem is Lecturer l && l.LecturerID != 0 ? l.LecturerID : null;

            // Lecturers only see their own
            if (Session.IsLecturer) lecID = Session.LecturerID;

            var data = _ctrl.GetAssignments(lecID, termID).Select(a => new
            {
                a.AssignmentID, a.LecturerName, a.CourseCode, a.CourseName,
                a.TermName, Hours_Per_Week = a.HoursPerWeek, a.AssignedDate
            }).ToList();
            dgvAssign.DataSource = data;
            if (dgvAssign.Columns.Contains("AssignmentID")) dgvAssign.Columns["AssignmentID"].Visible = false;
        }

        private void OpenAssignForm()
        {
            var form = new AssignWorkloadDialog(_ctrl, _lecCtrl, _courseCtrl, _notifCtrl);
            if (form.ShowDialog() == DialogResult.OK) LoadAssignments();
        }

        private void RemoveAssignment()
        {
            if (dgvAssign.SelectedRows.Count == 0) return;
            int id = (int)dgvAssign.SelectedRows[0].Cells["AssignmentID"].Value;
            if (MessageBox.Show("Remove this workload assignment?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _ctrl.DeleteAssignment(id);
                LoadAssignments();
            }
        }

        // ─── TERMS TAB ────────────────────────────────────────────────────
        private DataGridView dgvTerms = null!;

        private void BuildTermsTab(TabPage tab)
        {
            var toolbar = new Panel { Height = 54, Dock = DockStyle.Top, BackColor = Color.Transparent, Padding = new Padding(0, 10, 0, 0) };

            if (Session.IsAdmin || Session.IsHOD)
            {
                var btnAdd = MakeBtn("+ Add Term", Color.FromArgb(30, 58, 138), 0);
                btnAdd.Click += (s, e) => OpenTermForm();
                toolbar.Controls.Add(btnAdd);
            }

            dgvTerms = BuildGrid();
            tab.Controls.Add(dgvTerms);
            tab.Controls.Add(toolbar);
            LoadTerms();
        }

        private void LoadTerms()
        {
            dgvTerms.DataSource = _ctrl.GetAllTerms().Select(t => new
            {
                t.TermID, t.TermName, t.AcademicYear,
                Start = t.StartDate?.ToString("MMM dd, yyyy") ?? "-",
                End = t.EndDate?.ToString("MMM dd, yyyy") ?? "-"
            }).ToList();
            if (dgvTerms.Columns.Contains("TermID")) dgvTerms.Columns["TermID"].Visible = false;
        }

        private void OpenTermForm()
        {
            var form = new AcademicTermDialog(_ctrl);
            if (form.ShowDialog() == DialogResult.OK) LoadTerms();
        }

        // ─── SUMMARY TAB ──────────────────────────────────────────────────
        private DataGridView dgvSummary = null!;
        private ComboBox cmbSummaryTerm = null!;

        private void BuildSummaryTab(TabPage tab)
        {
            var toolbar = new Panel { Height = 54, Dock = DockStyle.Top, BackColor = Color.Transparent, Padding = new Padding(0, 10, 0, 0) };
            toolbar.Controls.Add(new Label { Text = "Select Term:", Location = new Point(0, 16), Size = new Size(90, 22), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81) });

            cmbSummaryTerm = new ComboBox
            {
                Location = new Point(94, 12), Size = new Size(200, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                DisplayMember = "ToString", ValueMember = "TermID"
            };
            _ctrl.GetAllTerms().ForEach(t => cmbSummaryTerm.Items.Add(t));
            if (cmbSummaryTerm.Items.Count > 0) cmbSummaryTerm.SelectedIndex = 0;
            cmbSummaryTerm.SelectedIndexChanged += (s, e) => LoadSummary();
            toolbar.Controls.Add(cmbSummaryTerm);

            var lblNote = new Label
            {
                Text = "🔴 Red = Overloaded  |  🟢 Green = Normal",
                Font = new Font("Segoe UI", 9F), ForeColor = Color.Gray,
                Location = new Point(310, 16), Size = new Size(300, 22)
            };
            toolbar.Controls.Add(lblNote);

            dgvSummary = BuildGrid();
            dgvSummary.CellFormatting += DgvSummary_CellFormatting;

            tab.Controls.Add(dgvSummary);
            tab.Controls.Add(toolbar);
            if (cmbSummaryTerm.Items.Count > 0) LoadSummary();
        }

        private void LoadSummary()
        {
            if (cmbSummaryTerm.SelectedItem is not AcademicTerm term) return;
            var summary = _ctrl.GetWorkloadSummary(term.TermID).Select(x => new
            {
                x.Lecturer.LecturerID,
                x.Lecturer.FullName,
                Department = x.Lecturer.DepartmentName,
                Total_Hours = x.TotalHours,
                Max_Hours = x.Lecturer.MaxWorkloadHours,
                Status = x.TotalHours > x.Lecturer.MaxWorkloadHours ? "⚠ OVERLOADED" : "✔ Normal"
            }).ToList();
            dgvSummary.DataSource = summary;
            if (dgvSummary.Columns.Contains("LecturerID")) dgvSummary.Columns["LecturerID"].Visible = false;
        }

        private void DgvSummary_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvSummary.Columns.Count == 0 || e.RowIndex < 0) return;
            if (!dgvSummary.Columns.Contains("Status")) return;
            var statusCell = dgvSummary.Rows[e.RowIndex].Cells["Status"];
            if (statusCell.Value?.ToString()?.Contains("OVERLOADED") == true)
                dgvSummary.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
            else
                dgvSummary.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(220, 252, 231);
        }

        // ─── HELPERS ──────────────────────────────────────────────────────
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
            Location = new Point(x, 12), Size = new Size(150, 28),
            FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand
        };
    }

    // ─── ASSIGN WORKLOAD DIALOG ───────────────────────────────────────────
    public class AssignWorkloadDialog : Form
    {
        private readonly WorkloadController _ctrl;
        private readonly LecturerController _lecCtrl;
        private readonly CourseController _courseCtrl;
        private readonly NotificationController _notifCtrl;
        private ComboBox cmbLec = null!, cmbCourse = null!, cmbTerm = null!;
        private TextBox txtHours = null!;
        private Label lblCurrentLoad = null!;

        public AssignWorkloadDialog(WorkloadController ctrl, LecturerController lecCtrl,
            CourseController courseCtrl, NotificationController notifCtrl)
        {
            _ctrl = ctrl; _lecCtrl = lecCtrl; _courseCtrl = courseCtrl; _notifCtrl = notifCtrl;
            Text = "Assign Workload to Lecturer";
            Size = new Size(460, 420);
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
                Text = "📋  Assign Academic Workload",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            });
            Controls.Add(header);

            var pnl = new Panel { Location = new Point(0, 60), Size = new Size(460, 340) };
            int y = 10;

            AddLbl(pnl, "Select Lecturer *", y); y += 22;
            cmbLec = new ComboBox
            {
                Location = new Point(20, y), Size = new Size(400, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                DisplayMember = "FullName", ValueMember = "LecturerID"
            };
            cmbLec.DataSource = _lecCtrl.GetAll();
            cmbLec.SelectedIndexChanged += (s, e) => UpdateCurrentLoad();
            pnl.Controls.Add(cmbLec); y += 40;

            lblCurrentLoad = new Label
            {
                Text = "", Location = new Point(20, y), Size = new Size(400, 20),
                Font = new Font("Segoe UI", 9F, FontStyle.Italic), ForeColor = Color.FromArgb(30, 58, 138)
            };
            pnl.Controls.Add(lblCurrentLoad); y += 28;

            AddLbl(pnl, "Select Course *", y); y += 22;
            cmbCourse = new ComboBox
            {
                Location = new Point(20, y), Size = new Size(400, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                DisplayMember = "ToString", ValueMember = "CourseID"
            };
            _courseCtrl.GetAll().ForEach(c => cmbCourse.Items.Add(c));
            if (cmbCourse.Items.Count > 0) cmbCourse.SelectedIndex = 0;
            pnl.Controls.Add(cmbCourse); y += 40;

            AddLbl(pnl, "Academic Term *", y); y += 22;
            cmbTerm = new ComboBox
            {
                Location = new Point(20, y), Size = new Size(400, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                DisplayMember = "ToString", ValueMember = "TermID"
            };
            _ctrl.GetAllTerms().ForEach(t => cmbTerm.Items.Add(t));
            if (cmbTerm.Items.Count > 0) cmbTerm.SelectedIndex = 0;
            cmbTerm.SelectedIndexChanged += (s, e) => UpdateCurrentLoad();
            pnl.Controls.Add(cmbTerm); y += 40;

            AddLbl(pnl, "Hours Per Week *", y); y += 22;
            txtHours = new TextBox { Location = new Point(20, y), Size = new Size(120, 26), Font = new Font("Segoe UI", 10F) };
            pnl.Controls.Add(txtHours); y += 44;

            var btnSave = new Button
            {
                Text = "💾  Assign", BackColor = Color.FromArgb(30, 58, 138), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(20, y), Size = new Size(130, 34),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            pnl.Controls.Add(btnSave);

            var btnCancel = new Button
            {
                Text = "Cancel", Location = new Point(160, y), Size = new Size(80, 34),
                Font = new Font("Segoe UI", 10F), Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            pnl.Controls.Add(btnCancel);

            Controls.Add(pnl);
            UpdateCurrentLoad();
        }

        private void UpdateCurrentLoad()
        {
            if (cmbLec.SelectedItem is not Lecturer lec || cmbTerm.SelectedItem is not AcademicTerm term) return;
            decimal current = _ctrl.GetTotalWorkload(lec.LecturerID, term.TermID);
            lblCurrentLoad.Text = $"Current load this term: {current} hrs/week  |  Max: {lec.MaxWorkloadHours} hrs/week";
            lblCurrentLoad.ForeColor = current >= lec.MaxWorkloadHours ? Color.FromArgb(185, 28, 28) : Color.FromArgb(5, 150, 105);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbLec.SelectedItem is not Lecturer lec || cmbCourse.SelectedItem is not Course course || cmbTerm.SelectedItem is not AcademicTerm term)
            { MessageBox.Show("Please select all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!decimal.TryParse(txtHours.Text, out decimal hours) || hours <= 0)
            { MessageBox.Show("Enter valid hours per week.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            _ctrl.AssignWorkload(new WorkloadAssignment
            {
                LecturerID = lec.LecturerID,
                CourseID = course.CourseID,
                TermID = term.TermID,
                HoursPerWeek = hours
            });

            // Notify lecturer
            _notifCtrl.Send(lec.UserID, $"New workload assigned: {course.CourseCode} - {course.CourseName} ({hours} hrs/week) for {term}.");

            // Check overload and notify HOD
            decimal total = _ctrl.GetTotalWorkload(lec.LecturerID, term.TermID);
            if (total > lec.MaxWorkloadHours)
            {
                MessageBox.Show($"⚠ Warning: {lec.FullName} now has {total} hrs/week which exceeds the limit of {lec.MaxWorkloadHours} hrs/week!", "Overload Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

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

    // ─── ACADEMIC TERM DIALOG ─────────────────────────────────────────────
    public class AcademicTermDialog : Form
    {
        private readonly WorkloadController _ctrl;
        private TextBox txtName = null!, txtYear = null!;
        private DateTimePicker dtpStart = null!, dtpEnd = null!;

        public AcademicTermDialog(WorkloadController ctrl)
        {
            _ctrl = ctrl;
            Text = "Add Academic Term";
            Size = new Size(400, 320);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;

            var header = new Panel { BackColor = Color.FromArgb(30, 58, 138), Dock = DockStyle.Top, Height = 50 };
            header.Controls.Add(new Label
            {
                Text = "📅  Add Academic Term",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            });
            Controls.Add(header);

            var pnl = new Panel { Location = new Point(0, 60), Size = new Size(400, 240) };
            int y = 10;

            AddRow(pnl, "Term Name (e.g. Semester 1) *", ref txtName!, ref y);
            AddRow(pnl, "Academic Year (e.g. 2024/2025) *", ref txtYear!, ref y);

            pnl.Controls.Add(new Label { Text = "Start Date:", Location = new Point(20, y), Size = new Size(340, 18), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81) }); y += 22;
            dtpStart = new DateTimePicker { Location = new Point(20, y), Size = new Size(340, 26), Font = new Font("Segoe UI", 10F), Format = DateTimePickerFormat.Short };
            pnl.Controls.Add(dtpStart); y += 40;

            pnl.Controls.Add(new Label { Text = "End Date:", Location = new Point(20, y), Size = new Size(340, 18), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81) }); y += 22;
            dtpEnd = new DateTimePicker { Location = new Point(20, y), Size = new Size(340, 26), Font = new Font("Segoe UI", 10F), Format = DateTimePickerFormat.Short };
            pnl.Controls.Add(dtpEnd); y += 44;

            var btnSave = new Button
            {
                Text = "💾  Save Term", BackColor = Color.FromArgb(30, 58, 138), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(20, y), Size = new Size(130, 32),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtYear.Text))
                { MessageBox.Show("Term name and year are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                _ctrl.AddTerm(new AcademicTerm { TermName = txtName.Text.Trim(), AcademicYear = txtYear.Text.Trim(), StartDate = dtpStart.Value, EndDate = dtpEnd.Value });
                DialogResult = DialogResult.OK; Close();
            };
            pnl.Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Cancel", Location = new Point(160, y), Size = new Size(80, 32), Font = new Font("Segoe UI", 10F), Cursor = Cursors.Hand };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            pnl.Controls.Add(btnCancel);

            Controls.Add(pnl);
        }

        private void AddRow(Panel p, string label, ref TextBox txt, ref int y)
        {
            p.Controls.Add(new Label { Text = label, Location = new Point(20, y), Size = new Size(340, 18), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81) }); y += 22;
            txt = new TextBox { Location = new Point(20, y), Size = new Size(340, 26), Font = new Font("Segoe UI", 10F) };
            p.Controls.Add(txt); y += 40;
        }
    }
}
