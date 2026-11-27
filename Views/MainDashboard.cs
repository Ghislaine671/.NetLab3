using AcademicWorkloadSystem.Controllers;
using AcademicWorkloadSystem.Database;

namespace AcademicWorkloadSystem.Views
{
    public partial class MainDashboard : Form
    {
        private readonly NotificationController _notifCtrl = new();
        private UserControl? _currentPanel;

        public MainDashboard()
        {
            InitializeComponent();
            Load        += MainDashboard_Load;
            FormClosed  += (s, e) => Application.Exit();
        }

        private void MainDashboard_Load(object sender, EventArgs e)
        {
            // User info in sidebar
            lblUserName.Text     = Session.FullName;
            lblUserRole.Text     = Session.Role;
            lblAvatarCircle.Text = Session.FullName.Length > 0
                ? Session.FullName[0].ToString().ToUpper() : "?";

            ApplyRoleVisibility();
            RefreshNotifBadge();
            NavigateTo("Dashboard");
        }

        private void ApplyRoleVisibility()
        {
            btnNavUsers.Visible         = Session.IsAdmin;
            btnNavDepartments.Visible   = Session.IsAdmin;
            btnNavLecturers.Visible     = Session.IsAdmin || Session.IsHOD;
            btnNavCourses.Visible       = Session.IsAdmin || Session.IsHOD;
            btnNavWorkload.Visible      = true;
            btnNavActivities.Visible    = true;
            btnNavEvaluations.Visible   = Session.IsAdmin || Session.IsHOD || Session.IsLecturer;
            btnNavNotifications.Visible = true;
            btnNavReports.Visible       = Session.IsAdmin || Session.IsHOD;
        }

        public void NavigateTo(string page)
        {
            lblPageTitle.Text = page;
            _currentPanel?.Dispose();

            UserControl panel = page switch
            {
                "Dashboard"     => new DashboardPanel(),
                "Users"         => new UsersPanel(),
                "Departments"   => new DepartmentsPanel(),
                "Lecturers"     => new LecturersPanel(),
                "Courses"       => new CoursesPanel(),
                "Workload"      => new WorkloadPanel(),
                "Activities"    => new ActivitiesPanel(),
                "Evaluations"   => new EvaluationsPanel(),
                "Notifications" => new NotificationsPanel(this),
                "Reports"       => new ReportsPanel(),
                _               => new DashboardPanel()
            };

            panel.Dock = DockStyle.Fill;
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(panel);
            _currentPanel = panel;

            HighlightActiveNav(page);
        }

        public void RefreshNotifBadge()
        {
            int count = _notifCtrl.GetUnreadCount(Session.UserID);
            lblNotifBadge.Text    = count > 9 ? "9+" : count.ToString();
            lblNotifBadge.Visible = count > 0;
        }

        private void HighlightActiveNav(string page)
        {
            var map = new Dictionary<string, Button>
            {
                ["Dashboard"]     = btnNavDashboard,
                ["Users"]         = btnNavUsers,
                ["Departments"]   = btnNavDepartments,
                ["Lecturers"]     = btnNavLecturers,
                ["Courses"]       = btnNavCourses,
                ["Workload"]      = btnNavWorkload,
                ["Activities"]    = btnNavActivities,
                ["Evaluations"]   = btnNavEvaluations,
                ["Notifications"] = btnNavNotifications,
                ["Reports"]       = btnNavReports,
            };

            foreach (var kv in map)
            {
                bool active = kv.Key == page;
                kv.Value.BackColor = active
                    ? Color.FromArgb(30, 58, 138)
                    : Color.Transparent;
                kv.Value.ForeColor = active
                    ? Color.White
                    : Color.FromArgb(148, 163, 184);
                kv.Value.Font = new Font("Segoe UI",
                    active ? 10F : 10F,
                    active ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new AuthController().Logout();
                new LoginForm().Show();
                Close();
            }
        }
    }
}
