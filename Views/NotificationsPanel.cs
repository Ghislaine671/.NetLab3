using AcademicWorkloadSystem.Controllers;
using AcademicWorkloadSystem.Database;

namespace AcademicWorkloadSystem.Views
{
    public class NotificationsPanel : UserControl
    {
        private readonly NotificationController _ctrl = new();
        private readonly MainDashboard _dashboard;
        private Panel pnlList = null!;

        public NotificationsPanel(MainDashboard dashboard)
        {
            _dashboard = dashboard;
            BackColor = Color.FromArgb(248, 250, 252);
            BuildUI();
            LoadNotifications();
        }

        private void BuildUI()
        {
            var toolbar = new Panel { Height = 54, Dock = DockStyle.Top, BackColor = Color.Transparent, Padding = new Padding(0, 10, 0, 0) };

            var btnMarkAll = new Button
            {
                Text = "✔ Mark All as Read",
                BackColor = Color.FromArgb(5, 150, 105), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(0, 12), Size = new Size(160, 28),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand
            };
            btnMarkAll.Click += (s, e) =>
            {
                _ctrl.MarkAllRead(Session.UserID);
                _dashboard.RefreshNotifBadge();
                LoadNotifications();
            };
            toolbar.Controls.Add(btnMarkAll);

            var btnRefresh = new Button
            {
                Text = "🔄 Refresh",
                BackColor = Color.FromArgb(30, 58, 138), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(170, 12), Size = new Size(100, 28),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand
            };
            btnRefresh.Click += (s, e) => { LoadNotifications(); _dashboard.RefreshNotifBadge(); };
            toolbar.Controls.Add(btnRefresh);

            pnlList = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.Transparent };

            Controls.Add(pnlList);
            Controls.Add(toolbar);
        }

        private void LoadNotifications()
        {
            pnlList.Controls.Clear();
            var notifs = _ctrl.GetForUser(Session.UserID);

            if (notifs.Count == 0)
            {
                pnlList.Controls.Add(new Label
                {
                    Text = "🔔  No notifications yet.",
                    Font = new Font("Segoe UI", 12F),
                    ForeColor = Color.Gray,
                    Dock = DockStyle.Top,
                    Height = 60,
                    TextAlign = ContentAlignment.MiddleCenter
                });
                return;
            }

            int y = 0;
            foreach (var n in notifs)
            {
                var card = new Panel
                {
                    BackColor = n.IsRead ? Color.White : Color.FromArgb(239, 246, 255),
                    BorderStyle = BorderStyle.FixedSingle,
                    Location = new Point(0, y),
                    Size = new Size(pnlList.Width - 20, 64),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Padding = new Padding(14, 8, 14, 8)
                };

                // Unread dot
                if (!n.IsRead)
                {
                    card.Controls.Add(new Label
                    {
                        Text = "●",
                        Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                        ForeColor = Color.FromArgb(30, 58, 138),
                        Location = new Point(10, 22), Size = new Size(16, 20)
                    });
                }

                card.Controls.Add(new Label
                {
                    Text = n.Message,
                    Font = new Font("Segoe UI", 9.5F, n.IsRead ? FontStyle.Regular : FontStyle.Bold),
                    ForeColor = Color.FromArgb(15, 23, 42),
                    Location = new Point(n.IsRead ? 14 : 30, 8),
                    Size = new Size(card.Width - 160, 28),
                    AutoEllipsis = true
                });

                card.Controls.Add(new Label
                {
                    Text = n.CreatedAt.ToString("MMM dd, yyyy  HH:mm"),
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = Color.Gray,
                    Location = new Point(n.IsRead ? 14 : 30, 36),
                    Size = new Size(200, 16)
                });

                // Status badge
                var badge = new Label
                {
                    Text = n.IsRead ? "Read" : "New",
                    BackColor = n.IsRead ? Color.FromArgb(226, 232, 240) : Color.FromArgb(30, 58, 138),
                    ForeColor = n.IsRead ? Color.Gray : Color.White,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    Location = new Point(card.Width - 70, 22),
                    Size = new Size(50, 20),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                card.Controls.Add(badge);

                pnlList.Controls.Add(card);
                y += 72;
            }
        }
    }
}
