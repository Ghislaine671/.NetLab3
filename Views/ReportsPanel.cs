using AcademicWorkloadSystem.Controllers;
using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Models;
using System.Text;

namespace AcademicWorkloadSystem.Views
{
    public class ReportsPanel : UserControl
    {
        private readonly WorkloadController _workloadCtrl = new();
        private readonly EvaluationController _evalCtrl = new();
        private readonly LecturerController _lecCtrl = new();

        public ReportsPanel()
        {
            if (Session.IsLecturer)
            {
                Controls.Add(new Label { Text = "Access Denied.", Font = new Font("Segoe UI", 12F), ForeColor = Color.Red, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter });
                return;
            }
            BackColor = Color.FromArgb(248, 250, 252);
            BuildUI();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "📊  Reports & Summaries",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(0, 10), Size = new Size(500, 32)
            };
            Controls.Add(lblTitle);

            // Report cards
            int x = 0;
            AddReportCard("📋  Workload Summary Report", "View all lecturers' workload for a selected term.", Color.FromArgb(30, 58, 138), x, 60, ShowWorkloadReport);
            x += 260;
            AddReportCard("⭐  Evaluation Report", "View performance evaluation results for all lecturers.", Color.FromArgb(124, 58, 237), x, 60, ShowEvaluationReport);
            x += 260;
            AddReportCard("👨🏫  Individual Lecturer Report", "Full report for a single lecturer (workload + evaluations).", Color.FromArgb(5, 150, 105), x, 60, ShowIndividualReport);

            // Preview area
            var lblPreview = new Label
            {
                Text = "Report Preview",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                Location = new Point(0, 220), Size = new Size(300, 26)
            };
            Controls.Add(lblPreview);

            _previewBox = new RichTextBox
            {
                Location = new Point(0, 252),
                Size = new Size(Width - 20, Height - 300),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                Font = new Font("Courier New", 9.5F),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            Controls.Add(_previewBox);

            var btnPrint = new Button
            {
                Text = "🖨  Print Report",
                BackColor = Color.FromArgb(30, 58, 138), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(0, 218), Size = new Size(140, 28),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand
            };
            btnPrint.Click += (s, e) => PrintReport();
            Controls.Add(btnPrint);
        }

        private RichTextBox _previewBox = null!;

        private void AddReportCard(string title, string desc, Color color, int x, int y, Action onClick)
        {
            var card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(x, y),
                Size = new Size(245, 130),
                Cursor = Cursors.Hand
            };
            var bar = new Panel { BackColor = color, Dock = DockStyle.Top, Height = 5 };
            var lblTitle = new Label
            {
                Text = title, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = color, Location = new Point(12, 14), Size = new Size(220, 36),
                AutoEllipsis = true
            };
            var lblDesc = new Label
            {
                Text = desc, Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.Gray, Location = new Point(12, 52), Size = new Size(220, 40)
            };
            var btnOpen = new Button
            {
                Text = "Generate →", BackColor = color, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(12, 96), Size = new Size(110, 24),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand
            };
            btnOpen.Click += (s, e) => onClick();
            card.Controls.Add(bar);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblDesc);
            card.Controls.Add(btnOpen);
            Controls.Add(card);
        }

        private void ShowWorkloadReport()
        {
            var terms = _workloadCtrl.GetAllTerms();
            if (terms.Count == 0) { MessageBox.Show("No academic terms found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            using var picker = new TermPickerDialog(terms);
            if (picker.ShowDialog() != DialogResult.OK) return;
            var term = picker.SelectedTerm!;

            var sb = new StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════════════════");
            sb.AppendLine($"  WORKLOAD SUMMARY REPORT");
            sb.AppendLine($"  Term: {term}");
            sb.AppendLine($"  Generated: {DateTime.Now:MMM dd, yyyy HH:mm}");
            sb.AppendLine("═══════════════════════════════════════════════════════════════");
            sb.AppendLine($"  {"Lecturer",-30} {"Department",-20} {"Total Hrs",-12} {"Max Hrs",-10} {"Status"}");
            sb.AppendLine("───────────────────────────────────────────────────────────────");

            var summary = _workloadCtrl.GetWorkloadSummary(term.TermID);
            foreach (var (lec, total) in summary)
            {
                string status = total > lec.MaxWorkloadHours ? "⚠ OVERLOADED" : "✔ Normal";
                sb.AppendLine($"  {lec.FullName,-30} {lec.DepartmentName,-20} {total,-12} {lec.MaxWorkloadHours,-10} {status}");
            }
            sb.AppendLine("═══════════════════════════════════════════════════════════════");
            sb.AppendLine($"  Total Lecturers: {summary.Count}  |  Overloaded: {summary.Count(x => x.TotalHours > x.Lecturer.MaxWorkloadHours)}");

            _previewBox.Text = sb.ToString();
        }

        private void ShowEvaluationReport()
        {
            var evals = _evalCtrl.GetEvaluations();
            var sb = new StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════════════════");
            sb.AppendLine("  LECTURER PERFORMANCE EVALUATION REPORT");
            sb.AppendLine($"  Generated: {DateTime.Now:MMM dd, yyyy HH:mm}");
            sb.AppendLine("═══════════════════════════════════════════════════════════════");
            sb.AppendLine($"  {"Lecturer",-28} {"Term",-20} {"Score",-10} {"Evaluated By",-22} {"Date"}");
            sb.AppendLine("───────────────────────────────────────────────────────────────");

            foreach (var e in evals)
            {
                string score = e.TotalScore.HasValue ? $"{e.TotalScore:F2}" : "Pending";
                sb.AppendLine($"  {e.LecturerName,-28} {e.TermName,-20} {score,-10} {e.EvaluatedByName,-22} {e.EvaluationDate:MMM dd, yyyy}");
            }
            sb.AppendLine("═══════════════════════════════════════════════════════════════");
            sb.AppendLine($"  Total Evaluations: {evals.Count}");

            _previewBox.Text = sb.ToString();
        }

        private void ShowIndividualReport()
        {
            var lecs = _lecCtrl.GetAll();
            if (lecs.Count == 0) { MessageBox.Show("No lecturers found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            using var picker = new LecturerPickerDialog(lecs);
            if (picker.ShowDialog() != DialogResult.OK) return;
            var lec = picker.SelectedLecturer!;

            var sb = new StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════════════════");
            sb.AppendLine($"  INDIVIDUAL LECTURER REPORT");
            sb.AppendLine($"  Name:       {lec.FullName}");
            sb.AppendLine($"  Email:      {lec.Email}");
            sb.AppendLine($"  Department: {lec.DepartmentName}");
            sb.AppendLine($"  Qualification: {lec.Qualification}");
            sb.AppendLine($"  Generated:  {DateTime.Now:MMM dd, yyyy HH:mm}");
            sb.AppendLine("═══════════════════════════════════════════════════════════════");

            sb.AppendLine("\n  ── WORKLOAD ASSIGNMENTS ──");
            sb.AppendLine($"  {"Course",-30} {"Term",-20} {"Hrs/Week"}");
            sb.AppendLine("  ─────────────────────────────────────────────────────");
            var assignments = _workloadCtrl.GetAssignments(lec.LecturerID);
            foreach (var a in assignments)
                sb.AppendLine($"  {a.CourseCode + " " + a.CourseName,-30} {a.TermName,-20} {a.HoursPerWeek}");

            sb.AppendLine("\n  ── PERFORMANCE EVALUATIONS ──");
            sb.AppendLine($"  {"Term",-20} {"Score",-10} {"Evaluated By",-22} {"Date"}");
            sb.AppendLine("  ─────────────────────────────────────────────────────");
            var evals = _evalCtrl.GetEvaluations(lec.LecturerID);
            foreach (var e in evals)
            {
                string score = e.TotalScore.HasValue ? $"{e.TotalScore:F2}" : "Pending";
                sb.AppendLine($"  {e.TermName,-20} {score,-10} {e.EvaluatedByName,-22} {e.EvaluationDate:MMM dd, yyyy}");
            }
            sb.AppendLine("═══════════════════════════════════════════════════════════════");

            _previewBox.Text = sb.ToString();
        }

        private void PrintReport()
        {
            if (string.IsNullOrWhiteSpace(_previewBox.Text)) { MessageBox.Show("Generate a report first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            var pd = new System.Drawing.Printing.PrintDocument();
            string text = _previewBox.Text;
            pd.PrintPage += (s, e) =>
            {
                e.Graphics!.DrawString(text, new Font("Courier New", 8F), Brushes.Black, e.MarginBounds);
            };
            var dlg = new PrintDialog { Document = pd };
            if (dlg.ShowDialog() == DialogResult.OK) pd.Print();
        }
    }

    // ─── TERM PICKER DIALOG ───────────────────────────────────────────────
    public class TermPickerDialog : Form
    {
        public AcademicTerm? SelectedTerm { get; private set; }
        private ComboBox cmb = null!;

        public TermPickerDialog(List<AcademicTerm> terms)
        {
            Text = "Select Academic Term";
            Size = new Size(340, 160);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;

            Controls.Add(new Label { Text = "Select Term:", Location = new Point(20, 20), Size = new Size(280, 18), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81) });
            cmb = new ComboBox { Location = new Point(20, 42), Size = new Size(280, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F), DisplayMember = "ToString", ValueMember = "TermID" };
            terms.ForEach(t => cmb.Items.Add(t));
            if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
            Controls.Add(cmb);

            var btnOk = new Button { Text = "Generate", BackColor = Color.FromArgb(30, 58, 138), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(20, 80), Size = new Size(100, 30), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += (s, e) => { SelectedTerm = cmb.SelectedItem as AcademicTerm; DialogResult = DialogResult.OK; Close(); };
            Controls.Add(btnOk);
        }
    }

    // ─── LECTURER PICKER DIALOG ───────────────────────────────────────────
    public class LecturerPickerDialog : Form
    {
        public Lecturer? SelectedLecturer { get; private set; }
        private ComboBox cmb = null!;

        public LecturerPickerDialog(List<Lecturer> lecs)
        {
            Text = "Select Lecturer";
            Size = new Size(340, 160);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;

            Controls.Add(new Label { Text = "Select Lecturer:", Location = new Point(20, 20), Size = new Size(280, 18), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(55, 65, 81) });
            cmb = new ComboBox { Location = new Point(20, 42), Size = new Size(280, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F), DisplayMember = "FullName", ValueMember = "LecturerID" };
            lecs.ForEach(l => cmb.Items.Add(l));
            if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
            Controls.Add(cmb);

            var btnOk = new Button { Text = "Generate", BackColor = Color.FromArgb(30, 58, 138), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(20, 80), Size = new Size(100, 30), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += (s, e) => { SelectedLecturer = cmb.SelectedItem as Lecturer; DialogResult = DialogResult.OK; Close(); };
            Controls.Add(btnOk);
        }
    }
}
