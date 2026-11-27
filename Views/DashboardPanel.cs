using AcademicWorkloadSystem.Controllers;
using AcademicWorkloadSystem.Database;
using MySql.Data.MySqlClient;

namespace AcademicWorkloadSystem.Views
{
    public class DashboardPanel : UserControl
    {
        public DashboardPanel()
        {
            BackColor  = Color.FromArgb(243, 244, 246);
            AutoScroll = true;
            Dock       = DockStyle.Fill;
            Load      += (s, e) => BuildUI();
        }

        private void BuildUI()
        {
            Controls.Clear();

            // ── WELCOME BANNER ────────────────────────────────────────────
            var pnlBanner = new Panel
            {
                BackColor = Color.FromArgb(30, 58, 138),
                Dock      = DockStyle.Top,
                Height    = 76
            };
            pnlBanner.Controls.Add(new Label
            {
                Text      = $"Welcome back, {Session.FullName}",
                Font      = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location  = new Point(20, 8),
                Size      = new Size(900, 36),
                AutoSize  = false,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            });
            pnlBanner.Controls.Add(new Label
            {
                Text      = $"{Session.Role}   |   {DateTime.Now:dddd, MMMM dd, yyyy}",
                Font      = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(187, 210, 250),
                Location  = new Point(20, 44),
                Size      = new Size(700, 24),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            });

            // ── STAT CARDS ROW ────────────────────────────────────────────
            // Height = 4px bar + 10px top gap + 36px number + 6px gap + 20px label + 10px bottom = 86px minimum
            // Use 100px to be safe
            var pnlCards = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 100,
                BackColor = Color.Transparent,
                Padding   = new Padding(0, 10, 0, 0)
            };

            var tbl = new TableLayoutPanel
            {
                Dock            = DockStyle.Fill,
                ColumnCount     = 4,
                RowCount        = 1,
                BackColor       = Color.Transparent,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None,
                Padding         = new Padding(0)
            };
            for (int i = 0; i < 4; i++)
                tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var stats = GetStats();
            var colors = new[]
            {
                Color.FromArgb(30, 58, 138),
                Color.FromArgb(5, 150, 105),
                Color.FromArgb(217, 119, 6),
                Color.FromArgb(124, 58, 237)
            };

            for (int i = 0; i < stats.Count; i++)
                tbl.Controls.Add(MakeStatCard(stats[i].Title, stats[i].Value, colors[i]), i, 0);

            pnlCards.Controls.Add(tbl);

            // ── LOWER SECTION ─────────────────────────────────────────────
            var pnlLower = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 400,
                BackColor = Color.Transparent,
                Padding   = new Padding(0, 10, 0, 0)
            };

            var tblLower = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 2,
                RowCount    = 1,
                BackColor   = Color.Transparent
            };
            tblLower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tblLower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tblLower.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            tblLower.Controls.Add(MakeNotificationsCard(), 0, 0);
            tblLower.Controls.Add(MakeQuickInfoCard(), 1, 0);
            pnlLower.Controls.Add(tblLower);

            // Dock=Top stacks bottom-up so add in reverse
            Controls.Add(pnlLower);
            Controls.Add(pnlCards);
            Controls.Add(pnlBanner);
        }

        // ── STAT CARD ─────────────────────────────────────────────────────
        private Panel MakeStatCard(string title, string value, Color accent)
        {
            var card = new Panel
            {
                BackColor = Color.White,
                Margin    = new Padding(0, 0, 8, 0),
                Dock      = DockStyle.Fill
            };

            // Top accent bar
            card.Controls.Add(new Panel
            {
                BackColor = accent,
                Dock      = DockStyle.Top,
                Height    = 4
            });

            // Number — use AutoSize=false with enough height, centered vertically
            card.Controls.Add(new Label
            {
                Text      = value,
                Font      = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = accent,
                Location  = new Point(16, 8),
                Size      = new Size(180, 46),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize  = false
            });

            // Label text below number
            card.Controls.Add(new Label
            {
                Text      = title,
                Font      = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location  = new Point(16, 56),
                Size      = new Size(220, 26),
                AutoSize  = false,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            });

            return card;
        }

        // ── NOTIFICATIONS CARD ────────────────────────────────────────────
        private Panel MakeNotificationsCard()
        {
            var card = new Panel
            {
                BackColor = Color.White,
                Margin    = new Padding(0, 0, 8, 0),
                Dock      = DockStyle.Fill
            };

            // Header
            var pnlHeader = new Panel
            {
                BackColor = Color.White,
                Dock      = DockStyle.Top,
                Height    = 40,
                Padding   = new Padding(16, 0, 16, 0)
            };
            pnlHeader.Controls.Add(new Label
            {
                Text      = "Recent Notifications",
                Font      = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            });
            card.Controls.Add(pnlHeader);

            card.Controls.Add(new Panel
            {
                BackColor = Color.FromArgb(226, 232, 240),
                Dock      = DockStyle.Top,
                Height    = 1
            });

            var notifCtrl = new NotificationController();
            var notifs    = notifCtrl.GetForUser(Session.UserID).Take(5).ToList();

            var pnlList = new Panel
            {
                Dock       = DockStyle.Fill,
                BackColor  = Color.Transparent,
                AutoScroll = true,
                Padding    = new Padding(0)
            };

            if (notifs.Count == 0)
            {
                pnlList.Controls.Add(new Label
                {
                    Text      = "No notifications yet.",
                    Font      = new Font("Segoe UI", 10F),
                    ForeColor = Color.Gray,
                    Dock      = DockStyle.Top,
                    Height    = 40,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding   = new Padding(16, 0, 0, 0)
                });
            }
            else
            {
                foreach (var n in notifs)
                {
                    var row = new Panel
                    {
                        BackColor = n.IsRead
                            ? Color.White
                            : Color.FromArgb(239, 246, 255),
                        Dock   = DockStyle.Top,
                        Height = 54
                    };

                    // Blue unread bar on left
                    if (!n.IsRead)
                        row.Controls.Add(new Panel
                        {
                            BackColor = Color.FromArgb(30, 58, 138),
                            Location  = new Point(0, 0),
                            Size      = new Size(3, 54)
                        });

                    int lx = n.IsRead ? 16 : 20;
                    row.Controls.Add(new Label
                    {
                        Text         = n.Message,
                        Font         = new Font("Segoe UI", 9F,
                            n.IsRead ? FontStyle.Regular : FontStyle.Bold),
                        ForeColor    = Color.FromArgb(30, 41, 59),
                        Location     = new Point(lx, 8),
                        Size         = new Size(500, 20),
                        AutoEllipsis = true,
                        AutoSize     = false
                    });
                    row.Controls.Add(new Label
                    {
                        Text      = n.CreatedAt.ToString("MMM dd, yyyy   HH:mm"),
                        Font      = new Font("Segoe UI", 8F),
                        ForeColor = Color.Gray,
                        Location  = new Point(lx, 30),
                        Size      = new Size(250, 16),
                        AutoSize  = false
                    });

                    pnlList.Controls.Add(row);
                    pnlList.Controls.Add(new Panel
                    {
                        BackColor = Color.FromArgb(226, 232, 240),
                        Dock      = DockStyle.Top,
                        Height    = 1
                    });
                }
            }

            card.Controls.Add(pnlList);
            return card;
        }

        // ── QUICK INFO CARD ───────────────────────────────────────────────
        private Panel MakeQuickInfoCard()
        {
            var card = new Panel
            {
                BackColor = Color.White,
                Dock      = DockStyle.Fill
            };

            // Header
            var pnlHeader = new Panel
            {
                BackColor = Color.White,
                Dock      = DockStyle.Top,
                Height    = 40,
                Padding   = new Padding(16, 0, 16, 0)
            };
            pnlHeader.Controls.Add(new Label
            {
                Text      = "Quick Info",
                Font      = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            });
            card.Controls.Add(pnlHeader);

            card.Controls.Add(new Panel
            {
                BackColor = Color.FromArgb(226, 232, 240),
                Dock      = DockStyle.Top,
                Height    = 1
            });

            var items = GetQuickInfo();

            // Each item as a simple row: label on top, big number below
            // Fixed height per row so nothing gets clipped
            int rowH = 86;
            var pnlItems = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.Transparent,
                AutoScroll = true
            };

            for (int i = 0; i < items.Count; i++)
            {
                var (lbl, val, color) = items[i];

                var row = new Panel
                {
                    BackColor = i % 2 == 0 ? Color.White : Color.FromArgb(249, 250, 251),
                    Dock      = DockStyle.Top,
                    Height    = rowH,
                    Padding   = new Padding(16, 8, 16, 8)
                };

                // Label text
                row.Controls.Add(new Label
                {
                    Text      = lbl,
                    Font      = new Font("Segoe UI", 8.5F),
                    ForeColor = Color.FromArgb(107, 114, 128),
                    Location  = new Point(16, 8),
                    Size      = new Size(260, 22),
                    AutoSize  = false,
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoEllipsis = true
                });

                // Value number
                row.Controls.Add(new Label
                {
                    Text      = val,
                    Font      = new Font("Segoe UI", 20F, FontStyle.Bold),
                    ForeColor = color,
                    Location  = new Point(16, 30),
                    Size      = new Size(260, 42),
                    AutoSize  = false,
                    TextAlign = ContentAlignment.MiddleLeft
                });

                // Left accent line
                row.Controls.Add(new Panel
                {
                    BackColor = color,
                    Location  = new Point(0, 0),
                    Size      = new Size(3, rowH)
                });

                pnlItems.Controls.Add(row);

                // Separator
                pnlItems.Controls.Add(new Panel
                {
                    BackColor = Color.FromArgb(226, 232, 240),
                    Dock      = DockStyle.Top,
                    Height    = 1
                });
            }

            card.Controls.Add(pnlItems);
            return card;
        }

        // ── DATA ──────────────────────────────────────────────────────────
        private record StatItem(string Title, string Value, Color Color);

        private List<StatItem> GetStats()
        {
            var r = new List<StatItem>();
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                r.Add(new StatItem("Total Lecturers",  Q(conn, "SELECT COUNT(*) FROM Lecturers"),   Color.FromArgb(30, 58, 138)));
                r.Add(new StatItem("Total Courses",    Q(conn, "SELECT COUNT(*) FROM Courses"),     Color.FromArgb(5, 150, 105)));
                r.Add(new StatItem("Departments",      Q(conn, "SELECT COUNT(*) FROM Departments"), Color.FromArgb(217, 119, 6)));
                r.Add(new StatItem("Evaluations Done", Q(conn, "SELECT COUNT(*) FROM Evaluations"), Color.FromArgb(124, 58, 237)));
            }
            catch { }
            return r;
        }

        private List<(string, string, Color)> GetQuickInfo()
        {
            var r = new List<(string, string, Color)>();
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                r.Add(("Active Terms",
                    Q(conn, "SELECT COUNT(*) FROM AcademicTerms"),
                    Color.FromArgb(30, 58, 138)));
                r.Add(("Total Workload Assignments",
                    Q(conn, "SELECT COUNT(*) FROM WorkloadAssignments"),
                    Color.FromArgb(5, 150, 105)));
                r.Add(("Overloaded Lecturers",
                    Q(conn, "SELECT COUNT(*) FROM (SELECT l.LecturerID FROM Lecturers l JOIN WorkloadAssignments wa ON wa.LecturerID=l.LecturerID GROUP BY l.LecturerID,l.MaxWorkloadHours HAVING SUM(wa.HoursPerWeek)>l.MaxWorkloadHours) x"),
                    Color.FromArgb(220, 38, 38)));
                r.Add(("Activities Logged",
                    Q(conn, "SELECT COUNT(*) FROM LecturerActivities"),
                    Color.FromArgb(124, 58, 237)));
            }
            catch { }
            return r;
        }

        private string Q(MySqlConnection conn, string sql)
        {
            try { using var cmd = new MySqlCommand(sql, conn); return cmd.ExecuteScalar()?.ToString() ?? "0"; }
            catch { return "0"; }
        }
    }
}
