namespace AcademicWorkloadSystem.Views
{
    partial class MainDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlSidebar          = new Panel();
            pnlSidebarTop       = new Panel();
            lblAppName          = new Label();
            pnlUserInfo         = new Panel();
            lblAvatarCircle     = new Label();
            lblUserName         = new Label();
            lblUserRole         = new Label();
            pnlNavButtons       = new Panel();
            btnNavDashboard     = new Button();
            btnNavUsers         = new Button();
            btnNavDepartments   = new Button();
            btnNavLecturers     = new Button();
            btnNavCourses       = new Button();
            btnNavWorkload      = new Button();
            btnNavActivities    = new Button();
            btnNavEvaluations   = new Button();
            btnNavNotifications = new Button();
            btnNavReports       = new Button();
            btnLogout           = new Button();
            pnlTopBar           = new Panel();
            lblPageTitle        = new Label();
            pnlNotifWrap        = new Panel();
            btnNotifIcon        = new Button();
            lblNotifBadge       = new Label();
            pnlContent          = new Panel();

            SuspendLayout();

            // ── SIDEBAR ──────────────────────────────────────────────────
            pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
            pnlSidebar.Dock      = DockStyle.Left;
            pnlSidebar.Width     = 230;

            // Brand top strip
            pnlSidebarTop.BackColor = Color.FromArgb(10, 16, 30);
            pnlSidebarTop.Dock      = DockStyle.Top;
            pnlSidebarTop.Height    = 60;

            lblAppName.Text      = "AWS System";
            lblAppName.Font      = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblAppName.ForeColor = Color.White;
            lblAppName.Dock      = DockStyle.Fill;
            lblAppName.TextAlign = ContentAlignment.MiddleCenter;

            pnlSidebarTop.Controls.Add(lblAppName);

            // User info strip
            pnlUserInfo.BackColor = Color.FromArgb(20, 30, 50);
            pnlUserInfo.Dock      = DockStyle.Top;
            pnlUserInfo.Height    = 70;

            lblAvatarCircle.BackColor = Color.FromArgb(30, 58, 138);
            lblAvatarCircle.Font      = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblAvatarCircle.ForeColor = Color.White;
            lblAvatarCircle.Location  = new Point(16, 15);
            lblAvatarCircle.Size      = new Size(40, 40);
            lblAvatarCircle.TextAlign = ContentAlignment.MiddleCenter;

            lblUserName.Font         = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUserName.ForeColor    = Color.FromArgb(226, 232, 240);
            lblUserName.Location     = new Point(64, 18);
            lblUserName.Size         = new Size(154, 18);
            lblUserName.AutoEllipsis = true;

            lblUserRole.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblUserRole.ForeColor = Color.FromArgb(251, 191, 36);
            lblUserRole.Location  = new Point(64, 38);
            lblUserRole.Size      = new Size(154, 16);

            pnlUserInfo.Controls.Add(lblAvatarCircle);
            pnlUserInfo.Controls.Add(lblUserName);
            pnlUserInfo.Controls.Add(lblUserRole);

            // Nav buttons — plain text, no emojis
            pnlNavButtons.BackColor  = Color.Transparent;
            pnlNavButtons.Dock       = DockStyle.Fill;
            pnlNavButtons.Padding    = new Padding(0, 6, 0, 0);

            var navDefs = new (Button Btn, string Text)[]
            {
                (btnNavDashboard,     "Dashboard"),
                (btnNavUsers,         "Users"),
                (btnNavDepartments,   "Departments"),
                (btnNavLecturers,     "Lecturers"),
                (btnNavCourses,       "Courses"),
                (btnNavWorkload,      "Workload"),
                (btnNavActivities,    "Activities"),
                (btnNavEvaluations,   "Evaluations"),
                (btnNavNotifications, "Notifications"),
                (btnNavReports,       "Reports"),
            };

            foreach (var (btn, text) in navDefs)
            {
                btn.BackColor = Color.Transparent;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize         = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
                btn.Font      = new Font("Segoe UI", 10F);
                btn.ForeColor = Color.FromArgb(148, 163, 184);
                btn.Dock      = DockStyle.Top;
                btn.Height    = 44;
                btn.Text      = text;
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Padding   = new Padding(20, 0, 0, 0);
                btn.Cursor    = Cursors.Hand;
                btn.TabStop   = false;
            }

            // Add in REVERSE order — Dock=Top stacks bottom-up
            pnlNavButtons.Controls.Add(btnNavReports);
            pnlNavButtons.Controls.Add(btnNavNotifications);
            pnlNavButtons.Controls.Add(btnNavEvaluations);
            pnlNavButtons.Controls.Add(btnNavActivities);
            pnlNavButtons.Controls.Add(btnNavWorkload);
            pnlNavButtons.Controls.Add(btnNavCourses);
            pnlNavButtons.Controls.Add(btnNavLecturers);
            pnlNavButtons.Controls.Add(btnNavDepartments);
            pnlNavButtons.Controls.Add(btnNavUsers);
            pnlNavButtons.Controls.Add(btnNavDashboard);

            btnNavDashboard.Click     += (s, e) => NavigateTo("Dashboard");
            btnNavUsers.Click         += (s, e) => NavigateTo("Users");
            btnNavDepartments.Click   += (s, e) => NavigateTo("Departments");
            btnNavLecturers.Click     += (s, e) => NavigateTo("Lecturers");
            btnNavCourses.Click       += (s, e) => NavigateTo("Courses");
            btnNavWorkload.Click      += (s, e) => NavigateTo("Workload");
            btnNavActivities.Click    += (s, e) => NavigateTo("Activities");
            btnNavEvaluations.Click   += (s, e) => NavigateTo("Evaluations");
            btnNavNotifications.Click += (s, e) => NavigateTo("Notifications");
            btnNavReports.Click       += (s, e) => NavigateTo("Reports");

            // Logout
            btnLogout.BackColor = Color.FromArgb(127, 29, 29);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle  = FlatStyle.Flat;
            btnLogout.Font       = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor  = Color.White;
            btnLogout.Dock       = DockStyle.Bottom;
            btnLogout.Height     = 44;
            btnLogout.Text       = "Logout";
            btnLogout.TextAlign  = ContentAlignment.MiddleCenter;
            btnLogout.Cursor     = Cursors.Hand;
            btnLogout.TabStop    = false;
            btnLogout.Click     += btnLogout_Click;

            // Assemble sidebar
            pnlSidebar.Controls.Add(pnlNavButtons);
            pnlSidebar.Controls.Add(pnlUserInfo);
            pnlSidebar.Controls.Add(pnlSidebarTop);
            pnlSidebar.Controls.Add(btnLogout);

            // ── TOP BAR ──────────────────────────────────────────────────
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.Dock      = DockStyle.Top;
            pnlTopBar.Height    = 56;
            pnlTopBar.Paint    += (s, e) =>
                e.Graphics.DrawLine(new Pen(Color.FromArgb(226, 232, 240)),
                    0, pnlTopBar.Height - 1, pnlTopBar.Width, pnlTopBar.Height - 1);

            lblPageTitle.Font      = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblPageTitle.Location  = new Point(24, 0);
            lblPageTitle.Size      = new Size(500, 56);
            lblPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblPageTitle.Text      = "Dashboard";

            // Notification bell — plain text "[ ]" style button, no emoji
            pnlNotifWrap.BackColor = Color.Transparent;
            pnlNotifWrap.Size      = new Size(50, 40);
            pnlNotifWrap.Anchor    = AnchorStyles.Top | AnchorStyles.Right;

            btnNotifIcon.BackColor = Color.Transparent;
            btnNotifIcon.FlatAppearance.BorderSize = 0;
            btnNotifIcon.FlatStyle  = FlatStyle.Flat;
            btnNotifIcon.Font       = new Font("Webdings", 14F);
            btnNotifIcon.ForeColor  = Color.FromArgb(30, 58, 138);
            btnNotifIcon.Location   = new Point(0, 0);
            btnNotifIcon.Size       = new Size(40, 40);
            btnNotifIcon.Text       = "5";   // Webdings "5" = bell shape
            btnNotifIcon.Cursor     = Cursors.Hand;
            btnNotifIcon.TabStop    = false;
            btnNotifIcon.Click     += (s, e) => NavigateTo("Notifications");

            lblNotifBadge.BackColor  = Color.FromArgb(220, 38, 38);
            lblNotifBadge.Font       = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblNotifBadge.ForeColor  = Color.White;
            lblNotifBadge.Location   = new Point(24, 2);
            lblNotifBadge.Size       = new Size(18, 18);
            lblNotifBadge.TextAlign  = ContentAlignment.MiddleCenter;
            lblNotifBadge.Visible    = false;

            pnlNotifWrap.Controls.Add(btnNotifIcon);
            pnlNotifWrap.Controls.Add(lblNotifBadge);

            pnlTopBar.Controls.Add(lblPageTitle);
            pnlTopBar.Controls.Add(pnlNotifWrap);

            pnlTopBar.Resize += (s, e) =>
                pnlNotifWrap.Location = new Point(pnlTopBar.Width - 58, 8);

            // ── CONTENT ───────────────────────────────────────────────────
            pnlContent.BackColor = Color.FromArgb(243, 244, 246);
            pnlContent.Dock      = DockStyle.Fill;
            pnlContent.Padding   = new Padding(20);

            // ── FORM ──────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(1280, 760);
            MinimumSize         = new Size(1024, 680);
            Controls.Add(pnlContent);
            Controls.Add(pnlTopBar);
            Controls.Add(pnlSidebar);
            Name          = "MainDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text          = "Academic Workload & Performance System";
            WindowState   = FormWindowState.Maximized;

            ResumeLayout(false);
        }

        private Panel  pnlSidebar, pnlSidebarTop, pnlUserInfo, pnlNavButtons;
        private Panel  pnlTopBar, pnlContent, pnlNotifWrap;
        private Label  lblAppName, lblAvatarCircle;
        private Label  lblUserName, lblUserRole, lblPageTitle, lblNotifBadge;
        private Button btnNavDashboard, btnNavUsers, btnNavDepartments, btnNavLecturers;
        private Button btnNavCourses, btnNavWorkload, btnNavActivities, btnNavEvaluations;
        private Button btnNavNotifications, btnNavReports, btnLogout, btnNotifIcon;
    }
}
