using AcademicWorkloadSystem.Controllers;
using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Models;

namespace AcademicWorkloadSystem.Views
{
    public class EvaluationsPanel : UserControl
    {
        private readonly EvaluationController _ctrl = new();
        private readonly LecturerController _lecCtrl = new();
        private readonly WorkloadController _workloadCtrl = new();
        private readonly NotificationController _notifCtrl = new();
        private DataGridView dgvEvals = null!;
        private ComboBox cmbFilterLec = null!;

        public EvaluationsPanel()
        {
            if (Session.IsLecturer)
            {
                // Lecturers can only VIEW their own evaluations
                BackColor = Color.FromArgb(248, 250, 252);
                BuildLecturerView();
                return;
            }
            BackColor = Color.FromArgb(248, 250, 252);
            BuildHODView();
        }

        // ─── HOD / ADMIN VIEW ─────────────────────────────────────────────
        private void BuildHODView()
        {
            var toolbar = new Panel { Height = 54, Dock = DockStyle.Top, BackColor = Color.Transparent, Padding = new Padding(0, 10, 0, 0) };

            var btnNew = MakeBtn("+ New Evaluation", Color.FromArgb(30, 58, 138), 0);
            btnNew.Click += (s, e) => OpenEvaluationForm();
            toolbar.Controls.Add(btnNew);

            var btnView = MakeBtn("👁 View Scores", Color.FromArgb(5, 150, 105), 160);
            btnView.Click += (s, e) => ViewScores();
            toolbar.Controls.Add(btnView);

            toolbar.Controls.Add(new Label { Text = "Filter Lecturer:", Location = new Point(320, 16), Size = new Size(100, 22), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81) });
            cmbFilterLec = new ComboBox { Location = new Point(424, 12), Size = new Size(200, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F), DisplayMember = "FullName", ValueMember = "LecturerID" };
            cmbFilterLec.Items.Add(new Lecturer { LecturerID = 0, FullName = "All Lecturers" });
            _lecCtrl.GetAll().ForEach(l => cmbFilterLec.Items.Add(l));
            cmbFilterLec.SelectedIndex = 0;
            cmbFilterLec.SelectedIndexChanged += (s, e) => LoadEvals();
            toolbar.Controls.Add(cmbFilterLec);

            dgvEvals = BuildGrid();
            dgvEvals.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ViewScores(); };

            Controls.Add(dgvEvals);
            Controls.Add(toolbar);
            LoadEvals();
        }

        private void LoadEvals()
        {
            int? lecID = cmbFilterLec?.SelectedItem is Lecturer l && l.LecturerID != 0 ? l.LecturerID : null;
            dgvEvals.DataSource = _ctrl.GetEvaluations(lecID).Select(e => new
            {
                e.EvaluationID, e.LecturerName, e.TermName,
                Evaluated_By = e.EvaluatedByName,
                Total_Score = e.TotalScore.HasValue ? $"{e.TotalScore:F2}" : "Pending",
                Date = e.EvaluationDate.ToString("MMM dd, yyyy"),
                e.Remarks
            }).ToList();
            if (dgvEvals.Columns.Contains("EvaluationID")) dgvEvals.Columns["EvaluationID"].Visible = false;
        }

        private void OpenEvaluationForm()
        {
            var form = new EvaluationFormDialog(_ctrl, _lecCtrl, _workloadCtrl, _notifCtrl);
            if (form.ShowDialog() == DialogResult.OK) LoadEvals();
        }

        private void ViewScores()
        {
            if (dgvEvals.SelectedRows.Count == 0) return;
            int id = (int)dgvEvals.SelectedRows[0].Cells["EvaluationID"].Value;
            new EvaluationScoresDialog(_ctrl, id).ShowDialog();
        }

        // ─── LECTURER VIEW ────────────────────────────────────────────────
        private void BuildLecturerView()
        {
            var lbl = new Label
            {
                Text = "My Performance Evaluations",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(0, 10), Size = new Size(500, 30)
            };
            Controls.Add(lbl);

            var dgv = BuildGrid();
            dgv.Location = new Point(0, 50);
            dgv.Size = new Size(Width - 20, Height - 70);
            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dgv.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                int id = (int)dgv.SelectedRows[0].Cells["EvaluationID"].Value;
                new EvaluationScoresDialog(_ctrl, id).ShowDialog();
            };

            var evals = _ctrl.GetEvaluations(Session.LecturerID);
            dgv.DataSource = evals.Select(e => new
            {
                e.EvaluationID, e.TermName,
                Evaluated_By = e.EvaluatedByName,
                Total_Score = e.TotalScore.HasValue ? $"{e.TotalScore:F2}" : "Pending",
                Date = e.EvaluationDate.ToString("MMM dd, yyyy"),
                e.Remarks
            }).ToList();
            if (dgv.Columns.Contains("EvaluationID")) dgv.Columns["EvaluationID"].Visible = false;

            Controls.Add(dgv);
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
            Location = new Point(x, 12), Size = new Size(150, 28),
            FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand
        };
    }

    // ─── EVALUATION FORM — HOD enters scores per criteria ─────────────────
    public class EvaluationFormDialog : Form
    {
        private readonly EvaluationController _ctrl;
        private readonly LecturerController _lecCtrl;
        private readonly WorkloadController _workloadCtrl;
        private readonly NotificationController _notifCtrl;
        private ComboBox cmbLec = null!, cmbTerm = null!;
        private TextBox txtRemarks = null!;
        private readonly List<(EvaluationCriteria Criteria, TextBox ScoreBox)> _scoreRows = new();

        public EvaluationFormDialog(EvaluationController ctrl, LecturerController lecCtrl,
            WorkloadController workloadCtrl, NotificationController notifCtrl)
        {
            _ctrl = ctrl; _lecCtrl = lecCtrl; _workloadCtrl = workloadCtrl; _notifCtrl = notifCtrl;
            Text = "New Lecturer Evaluation";
            Size = new Size(520, 620);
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
                Text = "⭐  Evaluate Lecturer Performance",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            });
            Controls.Add(header);

            var scroll = new Panel { Location = new Point(0, 60), Size = new Size(520, 520), AutoScroll = true };
            int y = 10;

            AddLbl(scroll, "Select Lecturer *", y); y += 22;
            cmbLec = new ComboBox
            {
                Location = new Point(20, y), Size = new Size(460, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                DisplayMember = "FullName", ValueMember = "LecturerID"
            };
            cmbLec.DataSource = _lecCtrl.GetAll();
            scroll.Controls.Add(cmbLec); y += 40;

            AddLbl(scroll, "Academic Term *", y); y += 22;
            cmbTerm = new ComboBox
            {
                Location = new Point(20, y), Size = new Size(460, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                DisplayMember = "ToString", ValueMember = "TermID"
            };
            _workloadCtrl.GetAllTerms().ForEach(t => cmbTerm.Items.Add(t));
            if (cmbTerm.Items.Count > 0) cmbTerm.SelectedIndex = 0;
            scroll.Controls.Add(cmbTerm); y += 40;

            // Criteria scoring section
            var criteria = _ctrl.GetCriteria();
            var sepLabel = new Label
            {
                Text = "── Performance Scores (enter score out of max) ──",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic),
                ForeColor = Color.FromArgb(30, 58, 138),
                Location = new Point(20, y), Size = new Size(460, 20)
            };
            scroll.Controls.Add(sepLabel); y += 28;

            foreach (var c in criteria)
            {
                // Criteria row with label + score box + max info
                var rowPanel = new Panel
                {
                    Location = new Point(20, y), Size = new Size(460, 50),
                    BackColor = Color.FromArgb(248, 250, 252),
                    BorderStyle = BorderStyle.FixedSingle
                };

                rowPanel.Controls.Add(new Label
                {
                    Text = c.CriteriaName,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(15, 23, 42),
                    Location = new Point(10, 6), Size = new Size(240, 18)
                });
                rowPanel.Controls.Add(new Label
                {
                    Text = $"Weight: {c.Weight * 100:F0}%  |  Max: {c.MaxScore}",
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = Color.Gray,
                    Location = new Point(10, 26), Size = new Size(200, 16)
                });

                var scoreBox = new TextBox
                {
                    Location = new Point(360, 14), Size = new Size(80, 24),
                    Font = new Font("Segoe UI", 10F),
                    TextAlign = HorizontalAlignment.Center,
                    PlaceholderText = $"0–{c.MaxScore}"
                };
                rowPanel.Controls.Add(scoreBox);
                scroll.Controls.Add(rowPanel);
                _scoreRows.Add((c, scoreBox));
                y += 58;
            }

            AddLbl(scroll, "Remarks / Comments", y); y += 22;
            txtRemarks = new TextBox
            {
                Location = new Point(20, y), Size = new Size(460, 60),
                Font = new Font("Segoe UI", 10F), Multiline = true
            };
            scroll.Controls.Add(txtRemarks); y += 72;

            var btnSave = new Button
            {
                Text = "💾  Submit Evaluation", BackColor = Color.FromArgb(30, 58, 138), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(20, y), Size = new Size(180, 34),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            scroll.Controls.Add(btnSave);

            var btnCancel = new Button
            {
                Text = "Cancel", Location = new Point(210, y), Size = new Size(80, 34),
                Font = new Font("Segoe UI", 10F), Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            scroll.Controls.Add(btnCancel);

            Controls.Add(scroll);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbLec.SelectedItem is not Lecturer lec || cmbTerm.SelectedItem is not AcademicTerm term)
            { MessageBox.Show("Select lecturer and term.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            // Validate all scores
            var scores = new List<(EvaluationCriteria, decimal)>();
            foreach (var (criteria, box) in _scoreRows)
            {
                if (!decimal.TryParse(box.Text, out decimal score) || score < 0 || score > criteria.MaxScore)
                {
                    MessageBox.Show($"Enter a valid score for '{criteria.CriteriaName}' (0 – {criteria.MaxScore}).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    box.Focus(); return;
                }
                scores.Add((criteria, score));
            }

            // Calculate weighted total score
            decimal total = scores.Sum(s => (s.Item2 / s.Item1.MaxScore) * s.Item1.Weight * 100);

            // Save evaluation
            int evalID = _ctrl.CreateEvaluation(new Evaluation
            {
                LecturerID = lec.LecturerID,
                TermID = term.TermID,
                EvaluatedByUserID = Session.UserID,
                TotalScore = total,
                Remarks = txtRemarks.Text.Trim()
            });

            // Save individual scores
            foreach (var (criteria, score) in scores)
                _ctrl.SaveScore(new EvaluationScore { EvaluationID = evalID, CriteriaID = criteria.CriteriaID, Score = score });

            _ctrl.UpdateTotalScore(evalID, total);

            // Notify lecturer
            _notifCtrl.Send(lec.UserID, $"Your performance evaluation for {term} has been completed. Total Score: {total:F2}/100.");

            MessageBox.Show($"Evaluation submitted!\nTotal Score: {total:F2} / 100", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void AddLbl(Panel p, string text, int y) =>
            p.Controls.Add(new Label
            {
                Text = text, Location = new Point(20, y), Size = new Size(460, 18),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81)
            });
    }

    // ─── VIEW SCORES DIALOG ───────────────────────────────────────────────
    public class EvaluationScoresDialog : Form
    {
        public EvaluationScoresDialog(EvaluationController ctrl, int evaluationID)
        {
            Text = "Evaluation Score Details";
            Size = new Size(560, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;

            var header = new Panel { BackColor = Color.FromArgb(30, 58, 138), Dock = DockStyle.Top, Height = 50 };
            header.Controls.Add(new Label
            {
                Text = "📊  Evaluation Score Breakdown",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            });
            Controls.Add(header);

            var scores = ctrl.GetScores(evaluationID);
            var dgv = new DataGridView
            {
                Location = new Point(10, 60), Size = new Size(520, 280),
                ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9.5F), GridColor = Color.FromArgb(226, 232, 240),
                RowTemplate = { Height = 36 }
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 138);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 38;
            dgv.EnableHeadersVisualStyles = false;

            dgv.DataSource = scores.Select(s => new
            {
                Criteria = s.CriteriaName,
                Score = s.Score,
                Max = s.MaxScore,
                Weight = $"{s.Weight * 100:F0}%",
                Weighted_Score = $"{(s.Score / s.MaxScore) * s.Weight * 100:F2}"
            }).ToList();
            Controls.Add(dgv);

            decimal total = scores.Sum(s => (s.Score / s.MaxScore) * s.Weight * 100);
            Controls.Add(new Label
            {
                Text = $"Total Score:  {total:F2} / 100",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = total >= 70 ? Color.FromArgb(5, 150, 105) : total >= 50 ? Color.FromArgb(217, 119, 6) : Color.FromArgb(185, 28, 28),
                Location = new Point(10, 350), Size = new Size(300, 28)
            });
        }
    }
}
