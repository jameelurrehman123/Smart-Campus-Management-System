using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace SmartCampusManagementSystem
{
    public partial class frmDashboard : Form
    {
        private readonly Color darkNavy = Color.FromArgb(15, 23, 42);
        private readonly Color navy = Color.FromArgb(30, 58, 138);
        private readonly Color emerald = Color.FromArgb(16, 185, 129);
        private readonly Color darkEmerald = Color.FromArgb(5, 150, 105);
        private readonly Color gold = Color.FromArgb(217, 119, 6);
        private readonly Color brightGold = Color.FromArgb(251, 191, 36);
        private readonly Color crimson = Color.FromArgb(220, 38, 38);
        private readonly Color bgLight = Color.FromArgb(244, 247, 250);
        private readonly Color cardWhite = Color.White;
        private readonly Color textDark = Color.FromArgb(15, 23, 42);
        private readonly Color textMuted = Color.FromArgb(100, 116, 139);

        private Panel pnlSidebar;
        private Panel pnlContent;
        private HeroCoverPanel pnlHeroBanner;
        private MarqueePanel pnlFooterMarquee;

        private Label lblClock;
        private Label lblQuote;
        private Label lblDbStatus;
        private Label lblCountdown;
        private System.Windows.Forms.Timer tmrLive;

        private System.Windows.Forms.Timer tmrCountUp;
        private List<Label> statLabels = new List<Label>();
        private List<double> statTargets = new List<double>();
        private List<bool> statIsDecimal = new List<bool>();
        private int animStep = 0;
        private const int animTotalSteps = 25;

        private int currentTeacherID = 0;
        private int currentStudentID = 0;
        private int currentEmployeeID = 0;
        private int lastKnownWidth = 0;

        private string[] quotes = new string[]
        {
            "\"Empowering Youth with Quality Education & Modern Technology.\" — Punjab Group of Colleges",
            "\"Excellence in Academics, Innovation in Practical Labs.\"",
            "\"Success is the sum of daily discipline and consistent hard work.\"",
            "\"Shaping Future Leaders in Computer Science, Engineering & Medical.\"",
            "\"Education is the most powerful weapon to change the world.\""
        };
        private int quoteIndex = 0;
        private int quoteSeconds = 0;
        private DateTime nextSessionDate = new DateTime(2027, 4, 15, 9, 0, 0);

        public frmDashboard()
        {
            EnsureImagesFolderExists();
            SetupForm();
            LoadCurrentUserRoleIDs();
            BuildSidebar();
            BuildFooterMarquee();
            LoadDashboardHome();
            StartTimers();
        }

        private void EnsureImagesFolderExists()
        {
            try
            {
                string folder = Path.Combine(Application.StartupPath, "CampusImages");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            }
            catch { }
        }

        private void SetupForm()
        {
            string role = string.IsNullOrEmpty(Session.Role) ? "Admin" : Session.Role;
            this.Text = $"Punjab Group of Colleges — {role} Portal";
            this.Size = new Size(1366, 768);
            this.MinimumSize = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = bgLight;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.DoubleBuffered = true;
        }

        private void LoadCurrentUserRoleIDs()
        {
            try
            {
                currentStudentID = Session.StudentID;
                currentTeacherID = Session.TeacherID;
                currentEmployeeID = Session.EmployeeID;

                if (currentStudentID == 0 && currentTeacherID == 0 && !string.IsNullOrEmpty(Session.Username))
                {
                    using (SqlConnection con = DbHelper.GetConnection())
                    {
                        con.Open();
                        string sql = @"SELECT ISNULL(u.TeacherID, ISNULL(e.LegacyTeacherID, 0)),
                                              ISNULL(u.StudentID, 0),
                                              ISNULL(u.EmployeeID, 0)
                                       FROM Users u
                                       LEFT JOIN Employees e ON u.EmployeeID = e.EmployeeID
                                       WHERE u.Username = @uname";
                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            cmd.Parameters.AddWithValue("@uname", Session.Username);
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    currentTeacherID = Convert.ToInt32(dr[0]);
                                    currentStudentID = Convert.ToInt32(dr[1]);
                                    currentEmployeeID = Convert.ToInt32(dr[2]);
                                }
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private Label MakeLabel(string text, Font font, Color color, Point location, Size? size = null, bool transparent = false)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = font;
            lbl.ForeColor = color;
            lbl.Location = location;
            if (transparent) lbl.BackColor = Color.Transparent;
            if (size.HasValue)
            {
                lbl.AutoSize = false;
                lbl.Size = size.Value;
            }
            else
            {
                lbl.AutoSize = true;
            }
            return lbl;
        }

        private void BuildSidebar()
        {
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = darkNavy
            };
            this.Controls.Add(pnlSidebar);

            Panel pnlGoldStrip = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = brightGold };
            pnlSidebar.Controls.Add(pnlGoldStrip);

            LogoBoxPanel logoBox = new LogoBoxPanel { Location = new Point(88, 10), Size = new Size(70, 70) };
            pnlSidebar.Controls.Add(logoBox);

            Label lblCollegeName = MakeLabel("PUNJAB GROUP\nOF COLLEGES", new Font("Segoe UI", 12.5F, FontStyle.Bold), Color.White, new Point(10, 84), new Size(230, 44));
            lblCollegeName.TextAlign = ContentAlignment.MiddleCenter;
            pnlSidebar.Controls.Add(lblCollegeName);

            string userRole = string.IsNullOrEmpty(Session.Role) ? "Admin" : Session.Role;
            Label lblRoleTag = MakeLabel($"Role: {userRole.ToUpper()}", new Font("Segoe UI", 8.5F, FontStyle.Bold), brightGold, new Point(10, 130), new Size(230, 20));
            lblRoleTag.TextAlign = ContentAlignment.MiddleCenter;
            pnlSidebar.Controls.Add(lblRoleTag);

            Panel divider = new Panel { Location = new Point(25, 154), Size = new Size(200, 1), BackColor = Color.FromArgb(51, 65, 85) };
            pnlSidebar.Controls.Add(divider);

            int btnY = 162;
            int stepY = 38;
            AddNavButton("🏠   Dashboard", btnY, (s, e) => LoadDashboardHome());
            btnY += stepY;

            switch (userRole)
            {
                case "Admin":
                    AddNavButton("🛡️   Staff & Login Control", btnY, (s, e) => ShowAdminStaffControlView()); btnY += stepY;
                    AddNavButton("👥   Staff Directory", btnY, (s, e) => ShowCategorizedStaffDirectory()); btnY += stepY;
                    AddNavButton("👨‍🎓   Students (Full CRUD)", btnY, (s, e) => OpenUserControl(new ucStudents())); btnY += stepY;
                    AddNavButton("👩‍🏫   Teachers (Full CRUD)", btnY, (s, e) => OpenUserControl(new ucTeachers())); btnY += stepY;
                    AddNavButton("🏛️   Departments", btnY, (s, e) => OpenUserControl(new ucDepartments())); btnY += stepY;
                    AddNavButton("📚   Courses", btnY, (s, e) => OpenUserControl(new ucCourses())); btnY += stepY;
                    AddNavButton("📝   Enrollments", btnY, (s, e) => OpenUserControl(new ucEnrollments())); btnY += stepY;
                    AddNavButton("💳   Fees & Challans", btnY, (s, e) => ShowAccountantChallanManager()); btnY += stepY;
                    AddNavButton("🏨   Hostels", btnY, (s, e) => OpenUserControl(new ucHostels())); btnY += stepY;
                    AddNavButton("🚌   Transport", btnY, (s, e) => OpenUserControl(new ucTransport())); btnY += stepY;
                    AddNavButton("📜   Security Audit Logs", btnY, (s, e) => ShowReadOnlyReportView("📜  System Security & Login Audit Logs",
                        "SELECT TOP 200 LogID AS [ID], CreatedAt AS [Timestamp], Username, RoleName AS [Role], ActionType AS [Action], ModuleName AS [Module], Details FROM AuditLogs ORDER BY LogID DESC")); btnY += stepY;
                    break;

                case "Principal":
                    AddNavButton("✅   Institutional Approvals", btnY, (s, e) => ShowPrincipalApprovalsView()); btnY += stepY;
                    AddNavButton("👥   Staff Directory", btnY, (s, e) => ShowCategorizedStaffDirectory()); btnY += stepY;
                    AddNavButton("👨‍🎓   Students Directory", btnY, (s, e) => ShowReadOnlyReportView("👨‍🎓  All Enrolled Students",
                        "SELECT s.RollNumber AS [Roll No], s.FullName AS [Student Name], s.Gender, d.DepartmentName AS [Department], s.Semester, s.FeeStatus AS [Fee Status], s.AccountStatus AS [Status] FROM Students s INNER JOIN Departments d ON s.DepartmentID = d.DepartmentID ORDER BY s.RollNumber")); btnY += stepY;
                    AddNavButton("📚   Courses & Faculty", btnY, (s, e) => ShowReadOnlyReportView("📚  Courses & Assigned Teaching Faculty",
                        "SELECT c.CourseCode AS [Code], c.CourseName AS [Course], c.CreditHours AS [Credits], d.DepartmentName AS [Department], ISNULL(t.FullName, 'Unassigned') AS [Teacher] FROM Courses c INNER JOIN Departments d ON c.DepartmentID = d.DepartmentID LEFT JOIN Teachers t ON c.TeacherID = t.TeacherID ORDER BY d.DepartmentName, c.CourseCode")); btnY += stepY;
                    AddNavButton("📊   Examination Reports", btnY, (s, e) => ShowReadOnlyReportView("📊  Institutional Examination Performance",
                        @"SELECT c.CourseCode AS [Code], c.CourseName AS [Course], COUNT(e.EnrollmentID) AS [Students],
                                 CAST(AVG(CAST(ISNULL(e.Marks,0) AS FLOAT)) AS DECIMAL(5,1)) AS [Avg Marks %],
                                 SUM(CASE WHEN e.Marks >= 50 THEN 1 ELSE 0 END) AS [Passed]
                          FROM Courses c LEFT JOIN Enrollments e ON c.CourseID = e.CourseID
                          GROUP BY c.CourseCode, c.CourseName ORDER BY c.CourseCode")); btnY += stepY;
                    AddNavButton("💰   Financial Summary", btnY, (s, e) => ShowReadOnlyReportView("💰  Campus Fee & Revenue Summary",
                        "SELECT FeeCategory AS [Fee Type], Status AS [Challan Status], COUNT(*) AS [Total Challans], SUM(Amount) AS [Total Amount (PKR)] FROM Fees GROUP BY FeeCategory, Status")); btnY += stepY;
                    break;

                case "Accountant":
                    AddNavButton("🧾   Create & Manage Challans", btnY, (s, e) => ShowAccountantChallanManager()); btnY += stepY;
                    AddNavButton("💳   Bulk Fee Records (Grid)", btnY, (s, e) => OpenUserControl(new ucFees())); btnY += stepY;
                    AddNavButton("⚠️   Unpaid Fee Defaulters", btnY, (s, e) => ShowReadOnlyReportView("⚠️  Unpaid Fee Challans & Defaulters",
                        @"SELECT f.FeeID AS [Challan #], s.RollNumber AS [Roll No], s.FullName AS [Student Name], d.DepartmentName AS [Department],
                                 f.FeeCategory AS [Fee Type], f.FeeMonth AS [Term/Month], f.Amount AS [Amount (PKR)], f.DueDate AS [Due Date], f.Status
                          FROM Fees f INNER JOIN Students s ON f.StudentID = s.StudentID INNER JOIN Departments d ON s.DepartmentID = d.DepartmentID
                          WHERE f.Status <> 'Paid' ORDER BY s.RollNumber")); btnY += stepY;
                    AddNavButton("📊   Revenue by Category", btnY, (s, e) => ShowReadOnlyReportView("📊  Fee Collection Breakdown by Category",
                        @"SELECT FeeCategory AS [Fee Category],
                                 SUM(CASE WHEN Status = 'Paid' THEN Amount ELSE 0 END) AS [Collected (PKR)],
                                 SUM(CASE WHEN Status <> 'Paid' THEN Amount ELSE 0 END) AS [Pending (PKR)],
                                 COUNT(*) AS [Total Challans]
                          FROM Fees GROUP BY FeeCategory")); btnY += stepY;
                    break;

                case "Admission Officer":
                    AddNavButton("👨‍🎓   Student Admissions", btnY, (s, e) => OpenUserControl(new ucStudents())); btnY += stepY;
                    AddNavButton("📝   Course Enrollments", btnY, (s, e) => OpenUserControl(new ucEnrollments())); btnY += stepY;
                    AddNavButton("🏛️   Departments", btnY, (s, e) => OpenUserControl(new ucDepartments())); btnY += stepY;
                    break;

                case "Exam Officer":
                    AddNavButton("🗓️   Exam Schedules & Publish", btnY, (s, e) => ShowExamOfficerScheduleView()); btnY += stepY;
                    AddNavButton("📝   Marks & Grades (Full)", btnY, (s, e) => OpenUserControl(new ucEnrollments())); btnY += stepY;
                    AddNavButton("📚   Courses Directory", btnY, (s, e) => ShowReadOnlyReportView("📚  Courses & Exam Weightage",
                        "SELECT c.CourseCode AS [Code], c.CourseName AS [Course], c.CreditHours AS [Credits], d.DepartmentName AS [Department], ISNULL(t.FullName, 'Unassigned') AS [Teacher] FROM Courses c INNER JOIN Departments d ON c.DepartmentID = d.DepartmentID LEFT JOIN Teachers t ON c.TeacherID = t.TeacherID")); btnY += stepY;
                    break;

                case "Hostel Warden":
                    AddNavButton("🏨   Hostels & Rooms", btnY, (s, e) => OpenUserControl(new ucHostels())); btnY += stepY;
                    AddNavButton("🛏️   Hostel Residents", btnY, (s, e) => ShowReadOnlyReportView("🛏️  All Registered Hostel Residents",
                        @"SELECT s.RollNumber AS [Roll No], s.FullName AS [Student Name], d.DepartmentName AS [Department],
                                 h.HostelName AS [Hostel], h.RoomNumber AS [Room No], s.Phone AS [Contact]
                          FROM Students s INNER JOIN Hostels h ON s.HostelID = h.HostelID INNER JOIN Departments d ON s.DepartmentID = d.DepartmentID
                          ORDER BY h.HostelName, h.RoomNumber")); btnY += stepY;
                    break;

                case "Transport Incharge":
                    AddNavButton("🚌   Buses & Routes", btnY, (s, e) => OpenUserControl(new ucTransport())); btnY += stepY;
                    AddNavButton("🎫   Transport Students", btnY, (s, e) => ShowReadOnlyReportView("🎫  Students Registered for Campus Transport",
                        @"SELECT s.RollNumber AS [Roll No], s.FullName AS [Student Name], d.DepartmentName AS [Department],
                                 t.RouteNumber AS [Route], t.BusNumber AS [Bus No], t.RouteAreas AS [Stops]
                          FROM Students s INNER JOIN Transport t ON s.TransportID = t.TransportID INNER JOIN Departments d ON s.DepartmentID = d.DepartmentID
                          ORDER BY t.RouteNumber")); btnY += stepY;
                    break;

                case "Teacher":
                    AddNavButton("📝   Enrollments (Marks)", btnY, (s, e) => OpenUserControl(new ucEnrollments())); btnY += stepY;
                    AddNavButton("📚   Courses (Assigned)", btnY, (s, e) => ShowFacultySubjectsView()); btnY += stepY;
                    AddNavButton("👨‍🎓   Students (My Class)", btnY, (s, e) => ShowFacultyStudentsView()); btnY += stepY;
                    break;

                case "Security Staff":
                    AddNavButton("🚧   Gate Visitors & Incidents", btnY, (s, e) => ShowSecurityVisitorsView()); btnY += stepY;
                    AddNavButton("🪪   Student ID Check", btnY, (s, e) => ShowReadOnlyReportView("🪪  Student Identity Verification Directory",
                        "SELECT s.RollNumber AS [Roll No], s.FullName AS [Student Name], d.DepartmentName AS [Department], s.Semester, s.Phone, s.AccountStatus AS [Status] FROM Students s INNER JOIN Departments d ON s.DepartmentID = d.DepartmentID ORDER BY s.RollNumber")); btnY += stepY;
                    AddNavButton("👔   Staff ID Check", btnY, (s, e) => ShowReadOnlyReportView("👔  Campus Staff Verification Directory",
                        "SELECT EmpCode AS [Emp ID], FullName AS [Name], Designation, Category, Phone, EmploymentStatus AS [Status] FROM Employees ORDER BY EmpCode")); btnY += stepY;
                    break;

                default:
                    AddNavButton("📊   Enrollments (Results)", btnY, (s, e) => ShowReadOnlyReportView("📊  My Examination Results & Grades",
                        $@"SELECT c.CourseCode AS [Course Code], c.CourseName AS [Course Title], c.CreditHours AS [Credits],
                                  CASE WHEN EXISTS (SELECT 1 FROM ExamSchedules es WHERE es.CourseID = c.CourseID AND es.ResultStatus = 'Published')
                                       THEN ISNULL(CAST(e.Marks AS VARCHAR), 'Pending') ELSE 'Pending' END AS [Marks],
                                  CASE WHEN EXISTS (SELECT 1 FROM ExamSchedules es WHERE es.CourseID = c.CourseID AND es.ResultStatus = 'Published')
                                       THEN ISNULL(e.Grade, 'Pending') ELSE 'Pending' END AS [Grade]
                           FROM Enrollments e INNER JOIN Courses c ON e.CourseID = c.CourseID
                           WHERE e.StudentID = {currentStudentID}")); btnY += stepY;
                    AddNavButton("💳   Fees (My Challans)", btnY, (s, e) => ShowReadOnlyReportView("💳  My Fee Challans & Payment Status",
                        $@"SELECT FeeID AS [Challan #], FeeCategory AS [Fee Type], FeeMonth AS [Term / Month], Amount AS [Amount (PKR)], DueDate AS [Due Date], Status AS [Status]
                           FROM Fees WHERE StudentID = {currentStudentID} ORDER BY FeeID DESC")); btnY += stepY;
                    AddNavButton("🎓   Scholarships", btnY, (s, e) => ShowStudentScholarshipView()); btnY += stepY;
                    AddNavButton("📅   Courses & Faculty", btnY, (s, e) => ShowStudentTimetableView()); btnY += stepY;
                    break;
            }

            Button btnLogout = new Button
            {
                Text = "🚪   Sign Out",
                Font = new Font("Segoe UI", 9.8F, FontStyle.Bold),
                ForeColor = brightGold,
                BackColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(220, 36),
                Location = new Point(15, this.ClientSize.Height - 50),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderColor = brightGold;
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.Click += (s, e) =>
            {
                Session.LogAudit("LOGOUT", userRole, "User signed out.");
                Session.Clear();
                frmLogin login = new frmLogin();
                login.Show();
                this.Close();
            };
            pnlSidebar.Controls.Add(btnLogout);
        }

        private void AddNavButton(string text, int y, EventHandler onClick)
        {
            Button btn = new Button
            {
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                Font = new Font("Segoe UI", 9.3F, FontStyle.Regular),
                ForeColor = Color.FromArgb(226, 232, 240),
                BackColor = darkNavy,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(250, 36),
                Location = new Point(0, y),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = darkEmerald;
            btn.Click += onClick;
            pnlSidebar.Controls.Add(btn);
        }

        private void BuildFooterMarquee()
        {
            pnlFooterMarquee = new MarqueePanel
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                BackColor = darkNavy,
                MarqueeText = "★ PUNJAB GROUP OF COLLEGES (PGC) • DEVELOPED BY Muhammad Jameel Ur Rehman & Sulaiman Abbasi • AI Department 3rd Semester • DBMS Lab Project ★"
            };
            this.Controls.Add(pnlFooterMarquee);
        }

        private void OpenUserControl(UserControl uc)
        {
            pnlContent.Controls.Clear();
            pnlContent.AutoScroll = false;
            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);

            FitUserControlToScreen(uc);
            uc.SizeChanged += (s, e) => FitUserControlToScreen(uc);
        }

        private void FitUserControlToScreen(UserControl uc)
        {
            if (uc == null || uc.ClientSize.Width <= 400) return;
            int totalW = uc.ClientSize.Width;
            int totalH = uc.ClientSize.Height;

            Panel leftFormPanel = null;
            Panel rightGridPanel = null;

            foreach (Control c in uc.Controls)
            {
                if (c is Panel p && p.Height > 300 && p.Dock != DockStyle.Top)
                {
                    if (p.Left < 100) leftFormPanel = p;
                    else rightGridPanel = p;
                }
            }

            if (leftFormPanel != null && rightGridPanel != null)
            {
                int margin = 16;
                int gap = 16;
                int formW = 335;
                int gridPanelW = totalW - formW - (margin * 2) - gap;
                int panelH = totalH - leftFormPanel.Top - margin;

                leftFormPanel.Location = new Point(margin, leftFormPanel.Top);
                leftFormPanel.Size = new Size(formW, panelH);

                rightGridPanel.Location = new Point(margin + formW + gap, rightGridPanel.Top);
                rightGridPanel.Size = new Size(gridPanelW, panelH);

                foreach (Control child in rightGridPanel.Controls)
                {
                    if (child is DataGridView dgv && dgv.Anchor.HasFlag(AnchorStyles.Bottom))
                    {
                        dgv.Location = new Point(14, dgv.Top);
                        dgv.Size = new Size(gridPanelW - 28, panelH - dgv.Top - 42);
                        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        dgv.ScrollBars = ScrollBars.Both;
                    }
                    else if (child is Label lbl && lbl.Top > 300)
                    {
                        lbl.Top = panelH - 30;
                    }
                }
            }
        }

        private int GetAvailableContentWidth()
        {
            int w = pnlContent != null && pnlContent.ClientSize.Width > 100
                    ? pnlContent.ClientSize.Width
                    : (this.ClientSize.Width - 250);
            return Math.Max(960, w);
        }

        private void LoadDashboardHome()
        {
            if (pnlContent == null)
            {
                pnlContent = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = bgLight,
                    AutoScroll = true
                };
                this.Controls.Add(pnlContent);
                pnlContent.BringToFront();

                pnlContent.SizeChanged += (s, e) =>
                {
                    int newW = GetAvailableContentWidth();
                    if (Math.Abs(newW - lastKnownWidth) > 15 && pnlHeroBanner != null && pnlContent.Controls.Contains(pnlHeroBanner))
                    {
                        LoadDashboardHome();
                    }
                };
            }

            pnlContent.Controls.Clear();
            pnlContent.AutoScroll = true;
            statLabels.Clear();
            statTargets.Clear();
            statIsDecimal.Clear();

            int fullWidth = GetAvailableContentWidth();
            lastKnownWidth = fullWidth;
            int margin = 24;
            int innerWidth = fullWidth - (margin * 2);

            string role = string.IsNullOrEmpty(Session.Role) ? "Admin" : Session.Role;

            BuildCleanHeroCover(margin, innerWidth);
            BuildPortalInfoBarBelowCover(role, 326, margin, innerWidth);
            BuildQuickActionsBar(role, 444, margin, innerWidth);

            int afterKpiY = BuildStatCards(role, 514, margin, innerWidth);

            string graphSectionTitle = $"📊  {role} Analytics & Visual Graphs (4 Live Charts)";
            pnlContent.Controls.Add(MakeLabel(graphSectionTitle, new Font("Segoe UI", 12.5F, FontStyle.Bold), darkNavy, new Point(margin, afterKpiY + 14)));
            BuildRoleBasedGraphsSection(role, afterKpiY + 52, margin, innerWidth);

            int afterGraphsY = afterKpiY + 52 + (285 * 2) + 44;

            pnlContent.Controls.Add(MakeLabel("🔔  Live Campus Updates & Top Position Holders", new Font("Segoe UI", 12.5F, FontStyle.Bold), darkNavy, new Point(margin, afterGraphsY)));
            BuildActivityAndLeaderboardSection(afterGraphsY + 37, margin, innerWidth);

            int afterFeedY = afterGraphsY + 320;

            string gridHeading = GetRoleBottomGridTitle(role);
            pnlContent.Controls.Add(MakeLabel(gridHeading, new Font("Segoe UI", 12.5F, FontStyle.Bold), darkNavy, new Point(margin, afterFeedY)));
            BuildBottomGrid(role, afterFeedY + 37, margin, innerWidth);

            Panel pnlBottomSpace = new Panel { Location = new Point(margin, afterFeedY + 285), Size = new Size(100, 35), BackColor = Color.Transparent };
            pnlContent.Controls.Add(pnlBottomSpace);

            animStep = 0;
            if (tmrCountUp == null)
            {
                tmrCountUp = new System.Windows.Forms.Timer { Interval = 30 };
                tmrCountUp.Tick += TmrCountUp_Tick;
            }
            tmrCountUp.Start();
        }

        private void BuildCleanHeroCover(int margin, int innerWidth)
        {
            pnlHeroBanner = new HeroCoverPanel
            {
                Location = new Point(margin, 12),
                Size = new Size(innerWidth, 298)
            };
            pnlContent.Controls.Add(pnlHeroBanner);

            Panel pnlBannerBorder = new Panel { Dock = DockStyle.Bottom, Height = 4, BackColor = emerald };
            pnlHeroBanner.Controls.Add(pnlBannerBorder);
        }

        private void BuildPortalInfoBarBelowCover(string role, int yPos, int margin, int innerWidth)
        {
            Panel pnlInfoCard = new Panel
            {
                Location = new Point(margin, yPos),
                Size = new Size(innerWidth, 104),
                BackColor = cardWhite
            };
            pnlContent.Controls.Add(pnlInfoCard);

            pnlInfoCard.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 5, BackColor = darkEmerald });

            string portalTag = $"{role.ToUpper()} PORTAL ({(string.IsNullOrEmpty(Session.PortalCategory) ? role : Session.PortalCategory).ToUpper()}) • PUNJAB GROUP OF COLLEGES";
            string portalTitle = $"{role} Portal — {Session.FullName}";

            pnlInfoCard.Controls.Add(MakeLabel(portalTag, new Font("Segoe UI", 8.5F, FontStyle.Bold), gold, new Point(20, 12)));
            pnlInfoCard.Controls.Add(MakeLabel(portalTitle, new Font("Segoe UI", 13.5F, FontStyle.Bold), darkNavy, new Point(18, 32)));

            lblQuote = MakeLabel(quotes[0], new Font("Segoe UI", 9F, FontStyle.Italic), textMuted, new Point(20, 68), new Size(520, 22));
            pnlInfoCard.Controls.Add(lblQuote);

            int rightAlignX = innerWidth - 385;

            lblClock = MakeLabel(DateTime.Now.ToString("dddd, dd MMM yyyy | hh:mm:ss tt"), new Font("Segoe UI", 9.5F, FontStyle.Bold), navy, new Point(rightAlignX, 12), new Size(365, 22));
            lblClock.TextAlign = ContentAlignment.MiddleRight;
            pnlInfoCard.Controls.Add(lblClock);

            lblCountdown = MakeLabel("⏳ Board Exams: Calculating...", new Font("Segoe UI", 8.8F, FontStyle.Bold), gold, new Point(rightAlignX, 36), new Size(365, 20));
            lblCountdown.TextAlign = ContentAlignment.MiddleRight;
            pnlInfoCard.Controls.Add(lblCountdown);
            UpdateCountdownText();

            Button btnHeroVideo = new Button
            {
                Text = "▶  Campus Tour Video",
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = darkNavy,
                BackColor = brightGold,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(165, 28),
                Location = new Point(innerWidth - 185, 63),
                Cursor = Cursors.Hand
            };
            btnHeroVideo.FlatAppearance.BorderSize = 0;
            btnHeroVideo.Click += (s, e) => PlayCampusVideo();
            pnlInfoCard.Controls.Add(btnHeroVideo);

            lblDbStatus = new Label
            {
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(8, 4, 8, 4),
                Location = new Point(innerWidth - 365, 65)
            };
            pnlInfoCard.Controls.Add(lblDbStatus);
            CheckDatabasePing();
        }

        private void CheckDatabasePing()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    lblDbStatus.Text = "● ONLINE | DB: SCMS_DB";
                    lblDbStatus.BackColor = Color.FromArgb(209, 250, 229);
                    lblDbStatus.ForeColor = Color.FromArgb(6, 78, 59);
                }
            }
            catch
            {
                lblDbStatus.Text = "● OFFLINE | Check SQL";
                lblDbStatus.BackColor = Color.FromArgb(254, 243, 199);
                lblDbStatus.ForeColor = Color.FromArgb(146, 64, 14);
            }
        }

        private void BuildQuickActionsBar(string role, int yPos, int margin, int innerWidth)
        {
            Panel pnlActions = new Panel { Location = new Point(margin, yPos), Size = new Size(innerWidth, 54), BackColor = cardWhite };
            pnlContent.Controls.Add(pnlActions);

            pnlActions.Controls.Add(MakeLabel("⚡ Quick Actions:", new Font("Segoe UI", 10F, FontStyle.Bold), navy, new Point(18, 17)));

            int startX = 165;
            int gap = 14;
            int btnW = (innerWidth - startX - 18 - (gap * 3)) / 4;

            switch (role)
            {
                case "Admin":
                    AddActionChip(pnlActions, "🛡️ Hire Staff & Logins", navy, ref startX, btnW, gap, (s, e) => ShowAdminStaffControlView());
                    AddActionChip(pnlActions, "👨‍🎓 Manage Students", darkEmerald, ref startX, btnW, gap, (s, e) => OpenUserControl(new ucStudents()));
                    AddActionChip(pnlActions, "🧾 Fees & Challans", gold, ref startX, btnW, gap, (s, e) => ShowAccountantChallanManager());
                    AddActionChip(pnlActions, "📜 Security Audit Logs", Color.FromArgb(51, 65, 85), ref startX, btnW, gap, (s, e) => ShowReadOnlyReportView("📜  System Audit Logs", "SELECT TOP 200 LogID, CreatedAt, Username, RoleName, ActionType, Details FROM AuditLogs ORDER BY LogID DESC"));
                    break;

                case "Principal":
                    AddActionChip(pnlActions, "✅ Institutional Approvals", navy, ref startX, btnW, gap, (s, e) => ShowPrincipalApprovalsView());
                    AddActionChip(pnlActions, "👥 Staff Directory", darkEmerald, ref startX, btnW, gap, (s, e) => ShowCategorizedStaffDirectory());
                    AddActionChip(pnlActions, "📊 Exam Reports", gold, ref startX, btnW, gap, (s, e) => ShowReadOnlyReportView("📊  Institutional Examination Report", "SELECT c.CourseCode, c.CourseName, COUNT(e.EnrollmentID) AS Students, CAST(AVG(CAST(ISNULL(e.Marks,0) AS FLOAT)) AS DECIMAL(5,1)) AS AvgMarks FROM Courses c LEFT JOIN Enrollments e ON c.CourseID = e.CourseID GROUP BY c.CourseCode, c.CourseName"));
                    AddActionChip(pnlActions, "💰 Financial Summary", Color.FromArgb(51, 65, 85), ref startX, btnW, gap, (s, e) => ShowReadOnlyReportView("💰  Fee Collection Summary", "SELECT FeeCategory, Status, COUNT(*) AS Challans, SUM(Amount) AS TotalPKR FROM Fees GROUP BY FeeCategory, Status"));
                    break;

                case "Accountant":
                    AddActionChip(pnlActions, "🧾 Create / Manage Challans", darkEmerald, ref startX, btnW, gap, (s, e) => ShowAccountantChallanManager());
                    AddActionChip(pnlActions, "⚠️ Unpaid Defaulters", crimson, ref startX, btnW, gap, (s, e) => ShowReadOnlyReportView("⚠️  Unpaid Fee Defaulters", "SELECT f.FeeID AS [Challan #], s.RollNumber, s.FullName, f.FeeCategory, f.FeeMonth, f.Amount, f.DueDate, f.Status FROM Fees f INNER JOIN Students s ON f.StudentID = s.StudentID WHERE f.Status <> 'Paid'"));
                    AddActionChip(pnlActions, "📊 Revenue Breakdown", navy, ref startX, btnW, gap, (s, e) => ShowReadOnlyReportView("📊  Revenue by Fee Category", "SELECT FeeCategory, SUM(CASE WHEN Status='Paid' THEN Amount ELSE 0 END) AS CollectedPKR, SUM(CASE WHEN Status<>'Paid' THEN Amount ELSE 0 END) AS PendingPKR FROM Fees GROUP BY FeeCategory"));
                    AddActionChip(pnlActions, "🔄 Refresh Finance", Color.FromArgb(51, 65, 85), ref startX, btnW, gap, (s, e) => LoadDashboardHome());
                    break;

                case "Admission Officer":
                    AddActionChip(pnlActions, "👨‍🎓 New Student Admission", navy, ref startX, btnW, gap, (s, e) => OpenUserControl(new ucStudents()));
                    AddActionChip(pnlActions, "📝 Course Enrollments", darkEmerald, ref startX, btnW, gap, (s, e) => OpenUserControl(new ucEnrollments()));
                    AddActionChip(pnlActions, "🏛️ Departments", gold, ref startX, btnW, gap, (s, e) => OpenUserControl(new ucDepartments()));
                    AddActionChip(pnlActions, "🔄 Refresh", Color.FromArgb(51, 65, 85), ref startX, btnW, gap, (s, e) => LoadDashboardHome());
                    break;

                case "Exam Officer":
                    AddActionChip(pnlActions, "🗓️ Exam Schedules & Publish", navy, ref startX, btnW, gap, (s, e) => ShowExamOfficerScheduleView());
                    AddActionChip(pnlActions, "📝 Marks & Grades (CRUD)", darkEmerald, ref startX, btnW, gap, (s, e) => OpenUserControl(new ucEnrollments()));
                    AddActionChip(pnlActions, "📚 Courses Directory", gold, ref startX, btnW, gap, (s, e) => ShowReadOnlyReportView("📚  Courses & Faculty", "SELECT CourseCode, CourseName, CreditHours FROM Courses"));
                    AddActionChip(pnlActions, "🔄 Refresh", Color.FromArgb(51, 65, 85), ref startX, btnW, gap, (s, e) => LoadDashboardHome());
                    break;

                case "Hostel Warden":
                    AddActionChip(pnlActions, "🏨 Manage Hostels & Rooms", navy, ref startX, btnW, gap, (s, e) => OpenUserControl(new ucHostels()));
                    AddActionChip(pnlActions, "🛏️ Hostel Residents", darkEmerald, ref startX, btnW, gap, (s, e) => ShowReadOnlyReportView("🛏️  Hostel Residents", "SELECT s.RollNumber, s.FullName, h.HostelName, h.RoomNumber FROM Students s INNER JOIN Hostels h ON s.HostelID = h.HostelID"));
                    AddActionChip(pnlActions, "📊 Vacancy Overview", gold, ref startX, btnW, gap, (s, e) => LoadDashboardHome());
                    AddActionChip(pnlActions, "🔄 Refresh", Color.FromArgb(51, 65, 85), ref startX, btnW, gap, (s, e) => LoadDashboardHome());
                    break;

                case "Transport Incharge":
                    AddActionChip(pnlActions, "🚌 Manage Buses & Routes", navy, ref startX, btnW, gap, (s, e) => OpenUserControl(new ucTransport()));
                    AddActionChip(pnlActions, "🎫 Transport Students", darkEmerald, ref startX, btnW, gap, (s, e) => ShowReadOnlyReportView("🎫  Transport Students", "SELECT s.RollNumber, s.FullName, t.RouteNumber, t.BusNumber FROM Students s INNER JOIN Transport t ON s.TransportID = t.TransportID"));
                    AddActionChip(pnlActions, "📊 Seat Availability", gold, ref startX, btnW, gap, (s, e) => LoadDashboardHome());
                    AddActionChip(pnlActions, "🔄 Refresh", Color.FromArgb(51, 65, 85), ref startX, btnW, gap, (s, e) => LoadDashboardHome());
                    break;

                case "Teacher":
                    AddActionChip(pnlActions, "📝 Enrollments (Marks)", navy, ref startX, btnW, gap, (s, e) => OpenUserControl(new ucEnrollments()));
                    AddActionChip(pnlActions, "📚 Assigned Courses", darkEmerald, ref startX, btnW, gap, (s, e) => ShowFacultySubjectsView());
                    AddActionChip(pnlActions, "👨‍🎓 My Class Students", gold, ref startX, btnW, gap, (s, e) => ShowFacultyStudentsView());
                    AddActionChip(pnlActions, "🔄 Refresh", Color.FromArgb(51, 65, 85), ref startX, btnW, gap, (s, e) => LoadDashboardHome());
                    break;

                case "Security Staff":
                    AddActionChip(pnlActions, "🚧 Gate Visitors & Incidents", navy, ref startX, btnW, gap, (s, e) => ShowSecurityVisitorsView());
                    AddActionChip(pnlActions, "🪪 Verify Student ID", darkEmerald, ref startX, btnW, gap, (s, e) => ShowReadOnlyReportView("🪪  Student ID Verification", "SELECT RollNumber, FullName, Semester, Phone, AccountStatus FROM Students ORDER BY RollNumber"));
                    AddActionChip(pnlActions, "👔 Verify Staff ID", gold, ref startX, btnW, gap, (s, e) => ShowReadOnlyReportView("👔  Staff Verification", "SELECT EmpCode, FullName, Designation, Phone, EmploymentStatus FROM Employees"));
                    AddActionChip(pnlActions, "🔄 Refresh", Color.FromArgb(51, 65, 85), ref startX, btnW, gap, (s, e) => LoadDashboardHome());
                    break;

                default:
                    AddActionChip(pnlActions, "📊 My Exam Results", navy, ref startX, btnW, gap, (s, e) => ShowReadOnlyReportView("📊  My Examination Results",
                        $@"SELECT c.CourseCode, c.CourseName,
                                  CASE WHEN EXISTS (SELECT 1 FROM ExamSchedules es WHERE es.CourseID = c.CourseID AND es.ResultStatus = 'Published')
                                       THEN ISNULL(CAST(e.Marks AS VARCHAR),'Pending') ELSE 'Pending' END AS Marks,
                                  CASE WHEN EXISTS (SELECT 1 FROM ExamSchedules es WHERE es.CourseID = c.CourseID AND es.ResultStatus = 'Published')
                                       THEN ISNULL(e.Grade,'Pending') ELSE 'Pending' END AS Grade
                           FROM Enrollments e INNER JOIN Courses c ON e.CourseID=c.CourseID
                           WHERE e.StudentID={currentStudentID}"));
                    AddActionChip(pnlActions, "💳 My Fee Challans", darkEmerald, ref startX, btnW, gap, (s, e) => ShowReadOnlyReportView("💳  My Fee Challans", $"SELECT FeeID, FeeCategory, FeeMonth, Amount, DueDate, Status FROM Fees WHERE StudentID={currentStudentID}"));
                    AddActionChip(pnlActions, "🎓 Scholarships", gold, ref startX, btnW, gap, (s, e) => ShowStudentScholarshipView());
                    AddActionChip(pnlActions, "📅 Courses & Faculty", Color.FromArgb(51, 65, 85), ref startX, btnW, gap, (s, e) => ShowStudentTimetableView());
                    break;
            }
        }

        private int BuildStatCards(string role, int yPos, int margin, int innerWidth)
        {
            int gap = 16;
            int w = (innerWidth - (gap * 3)) / 4;

            if (role == "Admin")
            {
                CreateKpiCard("TOTAL EMPLOYEES", GetScalarInt("SELECT COUNT(*) FROM Employees"), false, "👔", navy, new Point(margin + (w + gap) * 0, yPos), w);
                CreateKpiCard("ACTIVE LOGINS", GetScalarInt("SELECT COUNT(*) FROM Users WHERE IsActive = 1"), false, "🛡️", darkEmerald, new Point(margin + (w + gap) * 1, yPos), w);
                CreateKpiCard("ENROLLED STUDENTS", GetScalarInt("SELECT COUNT(*) FROM Students"), false, "👨‍🎓", gold, new Point(margin + (w + gap) * 2, yPos), w);
                CreateKpiCard("TEACHING FACULTY", GetScalarInt("SELECT COUNT(*) FROM Employees WHERE Designation = 'Teacher'"), false, "👩‍🏫", Color.FromArgb(14, 116, 144), new Point(margin + (w + gap) * 3, yPos), w);

                int yPos2 = yPos + 122;
                CreateKpiCard("DEPARTMENTS", GetScalarInt("SELECT COUNT(*) FROM Departments"), false, "🏛️", darkEmerald, new Point(margin + (w + gap) * 0, yPos2), w);
                CreateKpiCard("ACTIVE COURSES", GetScalarInt("SELECT COUNT(*) FROM Courses"), false, "📚", navy, new Point(margin + (w + gap) * 1, yPos2), w);
                CreateKpiCard("COLLECTED FEES (PKR)", GetScalarDouble("SELECT ISNULL(SUM(Amount),0) FROM Fees WHERE Status = 'Paid'"), false, "💰", gold, new Point(margin + (w + gap) * 2, yPos2), w);
                CreateKpiCard("AUDIT LOG EVENTS", GetScalarInt("SELECT COUNT(*) FROM AuditLogs"), false, "📜", Color.FromArgb(67, 56, 202), new Point(margin + (w + gap) * 3, yPos2), w);

                return yPos2 + 114;
            }
            else if (role == "Principal")
            {
                CreateKpiCard("ENROLLED STUDENTS", GetScalarInt("SELECT COUNT(*) FROM Students"), false, "👨‍🎓", navy, new Point(margin + (w + gap) * 0, yPos), w);
                CreateKpiCard("TEACHING FACULTY", GetScalarInt("SELECT COUNT(*) FROM Employees WHERE Designation = 'Teacher'"), false, "👩‍🏫", darkEmerald, new Point(margin + (w + gap) * 1, yPos), w);
                CreateKpiCard("PENDING APPROVALS", GetScalarInt("SELECT COUNT(*) FROM InstitutionalRequests WHERE ApprovalStatus = 'Pending'"), false, "⏳", gold, new Point(margin + (w + gap) * 2, yPos), w);
                CreateKpiCard("COLLECTED FEES (PKR)", GetScalarDouble("SELECT ISNULL(SUM(Amount),0) FROM Fees WHERE Status = 'Paid'"), false, "💰", Color.FromArgb(14, 116, 144), new Point(margin + (w + gap) * 3, yPos), w);
                return yPos + 114;
            }
            else if (role == "Accountant")
            {
                CreateKpiCard("COLLECTED REVENUE (PKR)", GetScalarDouble("SELECT ISNULL(SUM(Amount),0) FROM Fees WHERE Status = 'Paid'"), false, "💰", darkEmerald, new Point(margin + (w + gap) * 0, yPos), w);
                CreateKpiCard("PENDING RECEIVABLES (PKR)", GetScalarDouble("SELECT ISNULL(SUM(Amount),0) FROM Fees WHERE Status <> 'Paid'"), false, "⚠️", crimson, new Point(margin + (w + gap) * 1, yPos), w);
                CreateKpiCard("PAID CHALLANS", GetScalarInt("SELECT COUNT(*) FROM Fees WHERE Status = 'Paid'"), false, "✅", navy, new Point(margin + (w + gap) * 2, yPos), w);
                CreateKpiCard("UNPAID CHALLANS", GetScalarInt("SELECT COUNT(*) FROM Fees WHERE Status <> 'Paid'"), false, "🧾", gold, new Point(margin + (w + gap) * 3, yPos), w);
                return yPos + 114;
            }
            else if (role == "Admission Officer")
            {
                CreateKpiCard("TOTAL STUDENTS", GetScalarInt("SELECT COUNT(*) FROM Students"), false, "👨‍🎓", navy, new Point(margin + (w + gap) * 0, yPos), w);
                CreateKpiCard("ACTIVE ACCOUNTS", GetScalarInt("SELECT COUNT(*) FROM Students WHERE AccountStatus = 'Active'"), false, "✅", darkEmerald, new Point(margin + (w + gap) * 1, yPos), w);
                CreateKpiCard("DEPARTMENTS", GetScalarInt("SELECT COUNT(*) FROM Departments"), false, "🏛️", gold, new Point(margin + (w + gap) * 2, yPos), w);
                CreateKpiCard("COURSE ENROLLMENTS", GetScalarInt("SELECT COUNT(*) FROM Enrollments"), false, "📝", Color.FromArgb(14, 116, 144), new Point(margin + (w + gap) * 3, yPos), w);
                return yPos + 114;
            }
            else if (role == "Exam Officer")
            {
                CreateKpiCard("SCHEDULED EXAMS", GetScalarInt("SELECT COUNT(*) FROM ExamSchedules"), false, "🗓️", navy, new Point(margin + (w + gap) * 0, yPos), w);
                CreateKpiCard("MARKS SUBMITTED", GetScalarInt("SELECT COUNT(*) FROM Enrollments WHERE Marks IS NOT NULL"), false, "✅", darkEmerald, new Point(margin + (w + gap) * 1, yPos), w);
                CreateKpiCard("PENDING MARKS", GetScalarInt("SELECT COUNT(*) FROM Enrollments WHERE Marks IS NULL"), false, "⏳", gold, new Point(margin + (w + gap) * 2, yPos), w);
                CreateKpiCard("PUBLISHED RESULTS", GetScalarInt("SELECT COUNT(*) FROM ExamSchedules WHERE ResultStatus = 'Published'"), false, "🏆", Color.FromArgb(14, 116, 144), new Point(margin + (w + gap) * 3, yPos), w);
                return yPos + 114;
            }
            else if (role == "Hostel Warden")
            {
                int cap = GetScalarInt("SELECT ISNULL(SUM(Capacity),0) FROM Hostels");
                int occ = GetScalarInt("SELECT COUNT(*) FROM Students WHERE HostelID IS NOT NULL");
                CreateKpiCard("TOTAL HOSTEL ROOMS", GetScalarInt("SELECT COUNT(*) FROM Hostels"), false, "🏨", navy, new Point(margin + (w + gap) * 0, yPos), w);
                CreateKpiCard("TOTAL BED CAPACITY", cap, false, "🛏️", darkEmerald, new Point(margin + (w + gap) * 1, yPos), w);
                CreateKpiCard("HOSTEL RESIDENTS", occ, false, "👨‍🎓", gold, new Point(margin + (w + gap) * 2, yPos), w);
                CreateKpiCard("VACANT BEDS", Math.Max(0, cap - occ), false, "✅", Color.FromArgb(14, 116, 144), new Point(margin + (w + gap) * 3, yPos), w);
                return yPos + 114;
            }
            else if (role == "Transport Incharge")
            {
                int cap = GetScalarInt("SELECT ISNULL(SUM(Capacity),0) FROM Transport");
                int reg = GetScalarInt("SELECT COUNT(*) FROM Students WHERE TransportID IS NOT NULL");
                CreateKpiCard("ACTIVE BUS ROUTES", GetScalarInt("SELECT COUNT(*) FROM Transport"), false, "🚌", navy, new Point(margin + (w + gap) * 0, yPos), w);
                CreateKpiCard("TOTAL SEAT CAPACITY", cap, false, "💺", darkEmerald, new Point(margin + (w + gap) * 1, yPos), w);
                CreateKpiCard("REGISTERED STUDENTS", reg, false, "🎫", gold, new Point(margin + (w + gap) * 2, yPos), w);
                CreateKpiCard("AVAILABLE SEATS", Math.Max(0, cap - reg), false, "✅", Color.FromArgb(14, 116, 144), new Point(margin + (w + gap) * 3, yPos), w);
                return yPos + 114;
            }
            else if (role == "Teacher")
            {
                int tid = currentTeacherID;
                CreateKpiCard("MY COURSES", GetScalarInt($"SELECT COUNT(*) FROM Courses WHERE TeacherID = {tid}"), false, "📚", navy, new Point(margin + (w + gap) * 0, yPos), w);
                CreateKpiCard("MY STUDENTS", GetScalarInt($"SELECT COUNT(DISTINCT e.StudentID) FROM Enrollments e JOIN Courses c ON e.CourseID = c.CourseID WHERE c.TeacherID = {tid}"), false, "👨‍🎓", darkEmerald, new Point(margin + (w + gap) * 1, yPos), w);
                CreateKpiCard("PENDING MARKS", GetScalarInt($"SELECT COUNT(*) FROM Enrollments e JOIN Courses c ON e.CourseID = c.CourseID WHERE c.TeacherID = {tid} AND e.Marks IS NULL"), false, "⏳", gold, new Point(margin + (w + gap) * 2, yPos), w);
                CreateKpiCard("CLASS AVERAGE %", GetScalarDouble($"SELECT ISNULL(AVG(CAST(e.Marks AS FLOAT)), 0) FROM Enrollments e JOIN Courses c ON e.CourseID = c.CourseID WHERE c.TeacherID = {tid} AND e.Marks IS NOT NULL"), true, "📈", Color.FromArgb(14, 116, 144), new Point(margin + (w + gap) * 3, yPos), w);
                return yPos + 114;
            }
            else if (role == "Security Staff")
            {
                CreateKpiCard("VISITORS INSIDE CAMPUS", GetScalarInt("SELECT COUNT(*) FROM Visitors WHERE Status = 'Inside Campus'"), false, "🚧", gold, new Point(margin + (w + gap) * 0, yPos), w);
                CreateKpiCard("TOTAL VISITOR LOGS", GetScalarInt("SELECT COUNT(*) FROM Visitors"), false, "🪪", darkEmerald, new Point(margin + (w + gap) * 1, yPos), w);
                CreateKpiCard("OPEN INCIDENTS", GetScalarInt("SELECT COUNT(*) FROM SecurityIncidents WHERE Status = 'Open'"), false, "⚠️", crimson, new Point(margin + (w + gap) * 2, yPos), w);
                CreateKpiCard("ACTIVE GUARDS", GetScalarInt("SELECT COUNT(*) FROM Employees WHERE Designation = 'Security Staff' AND EmploymentStatus = 'Active'"), false, "🛡️", navy, new Point(margin + (w + gap) * 3, yPos), w);
                return yPos + 114;
            }
            else
            {
                int sid = currentStudentID;
                CreateKpiCard("ENROLLMENTS", GetScalarInt($"SELECT COUNT(*) FROM Enrollments WHERE StudentID = {sid}"), false, "📚", navy, new Point(margin + (w + gap) * 0, yPos), w);
                CreateKpiCard("AVERAGE MARKS %", GetScalarDouble($"SELECT ISNULL(AVG(CAST(Marks AS FLOAT)), 0) FROM Enrollments WHERE StudentID = {sid} AND Marks IS NOT NULL"), true, "🏆", darkEmerald, new Point(margin + (w + gap) * 1, yPos), w);
                CreateKpiCard("PAID FEE CHALLANS", GetScalarInt($"SELECT COUNT(*) FROM Fees WHERE StudentID = {sid} AND Status = 'Paid'"), false, "✅", Color.FromArgb(14, 116, 144), new Point(margin + (w + gap) * 2, yPos), w);
                CreateKpiCard("UNPAID FEE CHALLANS", GetScalarInt($"SELECT COUNT(*) FROM Fees WHERE StudentID = {sid} AND Status <> 'Paid'"), false, "💳", gold, new Point(margin + (w + gap) * 3, yPos), w);
                return yPos + 114;
            }
        }

        private void CreateKpiCard(string title, double targetVal, bool isDecimal, string icon, Color accent, Point loc, int width)
        {
            Panel card = new Panel { Location = loc, Size = new Size(width, 108), BackColor = cardWhite };
            pnlContent.Controls.Add(card);

            card.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 4, BackColor = accent });
            card.Controls.Add(MakeLabel(title, new Font("Segoe UI", 8.5F, FontStyle.Bold), textMuted, new Point(16, 16)));
            card.Controls.Add(MakeLabel(icon, new Font("Segoe UI", 20F, FontStyle.Regular), accent, new Point(width - 52, 42)));

            Label lblVal = MakeLabel("0", new Font("Segoe UI", 21F, FontStyle.Bold), textDark, new Point(16, 44));
            card.Controls.Add(lblVal);

            statLabels.Add(lblVal);
            statTargets.Add(targetVal);
            statIsDecimal.Add(isDecimal);
        }

        private void BuildRoleBasedGraphsSection(string role, int yPos, int margin, int innerWidth)
        {
            int gapX = 22, gapY = 22, cardH = 285;
            int cardW = (innerWidth - gapX) / 2;

            if (role == "Student")
            {
                pnlContent.Controls.Add(new ChartPanel
                {
                    Location = new Point(margin, yPos),
                    Size = new Size(cardW, cardH),
                    BackColor = cardWhite,
                    ChartTitle = "1. My Exam Marks by Course (%)",
                    ChartType = "Bar",
                    DataItems = GetChartData($"SELECT c.CourseCode, ISNULL(e.Marks, 0) AS M FROM Enrollments e JOIN Courses c ON e.CourseID = c.CourseID WHERE e.StudentID = {currentStudentID}")
                });
                pnlContent.Controls.Add(new ChartPanel
                {
                    Location = new Point(margin + cardW + gapX, yPos),
                    Size = new Size(cardW, cardH),
                    BackColor = cardWhite,
                    ChartTitle = "2. My Fees Payment Status (Paid vs Unpaid)",
                    ChartType = "Donut",
                    DataItems = GetChartData($"SELECT Status, COUNT(*) FROM Fees WHERE StudentID = {currentStudentID} GROUP BY Status")
                });
                pnlContent.Controls.Add(new ChartPanel
                {
                    Location = new Point(margin, yPos + cardH + gapY),
                    Size = new Size(cardW, cardH),
                    BackColor = cardWhite,
                    ChartTitle = "3. Course Score Trend Curve",
                    ChartType = "Line",
                    DataItems = GetChartData($"SELECT c.CourseCode, ISNULL(e.Marks, 0) AS M FROM Enrollments e JOIN Courses c ON e.CourseID = c.CourseID WHERE e.StudentID = {currentStudentID} AND e.Marks IS NOT NULL")
                });
                pnlContent.Controls.Add(new ChartPanel
                {
                    Location = new Point(margin + cardW + gapX, yPos + cardH + gapY),
                    Size = new Size(cardW, cardH),
                    BackColor = cardWhite,
                    ChartTitle = "4. My Grades Summary",
                    ChartType = "HorizontalBar",
                    DataItems = GetChartData($"SELECT ISNULL(Grade, 'Pending') AS Grd, COUNT(*) FROM Enrollments WHERE StudentID = {currentStudentID} GROUP BY Grade")
                });
                return;
            }

            if (role == "Accountant")
            {
                pnlContent.Controls.Add(new ChartPanel
                {
                    Location = new Point(margin, yPos),
                    Size = new Size(cardW, cardH),
                    BackColor = cardWhite,
                    ChartTitle = "1. Challans Generated by Fee Category",
                    ChartType = "Bar",
                    DataItems = GetChartData("SELECT FeeCategory, COUNT(*) FROM Fees GROUP BY FeeCategory")
                });
                pnlContent.Controls.Add(new ChartPanel
                {
                    Location = new Point(margin + cardW + gapX, yPos),
                    Size = new Size(cardW, cardH),
                    BackColor = cardWhite,
                    ChartTitle = "2. Fee Payment Status (Paid vs Unpaid)",
                    ChartType = "Donut",
                    DataItems = GetChartData("SELECT Status, COUNT(*) FROM Fees GROUP BY Status")
                });
                pnlContent.Controls.Add(new ChartPanel
                {
                    Location = new Point(margin, yPos + cardH + gapY),
                    Size = new Size(cardW, cardH),
                    BackColor = cardWhite,
                    ChartTitle = "3. Department Collection Rate (%)",
                    ChartType = "Line",
                    DataItems = GetChartData("SELECT d.DepartmentName, CAST(ISNULL(SUM(CASE WHEN f.Status='Paid' THEN 100.0 ELSE 0 END)/NULLIF(COUNT(f.FeeID),0),0) AS INT) FROM Departments d LEFT JOIN Students s ON d.DepartmentID=s.DepartmentID LEFT JOIN Fees f ON s.StudentID=f.StudentID GROUP BY d.DepartmentName")
                });
                pnlContent.Controls.Add(new ChartPanel
                {
                    Location = new Point(margin + cardW + gapX, yPos + cardH + gapY),
                    Size = new Size(cardW, cardH),
                    BackColor = cardWhite,
                    ChartTitle = "4. Student Fee Standing Overview",
                    ChartType = "HorizontalBar",
                    DataItems = GetChartData("SELECT FeeStatus, COUNT(*) FROM Students GROUP BY FeeStatus")
                });
                return;
            }

            pnlContent.Controls.Add(new ChartPanel
            {
                Location = new Point(margin, yPos),
                Size = new Size(cardW, cardH),
                BackColor = cardWhite,
                ChartTitle = role == "Teacher" ? "1. Students Enrolled in My Courses" :
                             role == "Admin" ? "1. Institutional Staff by Category" :
                             "1. Students Enrolled per Department",
                ChartType = "Bar",
                DataItems = role == "Teacher"
                    ? GetChartData($"SELECT c.CourseCode, COUNT(e.EnrollmentID) FROM Courses c LEFT JOIN Enrollments e ON c.CourseID = e.CourseID WHERE c.TeacherID = {currentTeacherID} GROUP BY c.CourseCode")
                    : role == "Admin"
                    ? GetChartData("SELECT Category, COUNT(*) FROM Employees GROUP BY Category")
                    : GetChartData("SELECT d.DepartmentName, COUNT(s.StudentID) AS Cnt FROM Departments d LEFT JOIN Students s ON d.DepartmentID = s.DepartmentID GROUP BY d.DepartmentName")
            });

            pnlContent.Controls.Add(new ChartPanel
            {
                Location = new Point(margin + cardW + gapX, yPos),
                Size = new Size(cardW, cardH),
                BackColor = cardWhite,
                ChartTitle = role == "Admin" ? "2. User Accounts Status (Active vs Inactive)" : "2. Students Fee Status (Paid vs Unpaid)",
                ChartType = "Donut",
                DataItems = role == "Admin"
                    ? GetChartData("SELECT CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Inactive' END, COUNT(*) FROM Users GROUP BY IsActive")
                    : GetChartData("SELECT FeeStatus, COUNT(*) AS Cnt FROM Students GROUP BY FeeStatus")
            });

            pnlContent.Controls.Add(new ChartPanel
            {
                Location = new Point(margin, yPos + cardH + gapY),
                Size = new Size(cardW, cardH),
                BackColor = cardWhite,
                ChartTitle = "3. Course-Wise Average Exam Percentage (%)",
                ChartType = "Line",
                DataItems = GetChartData(@"SELECT TOP 6 c.CourseCode, CAST(ISNULL(AVG(e.Marks), 0) AS INT) AS AvgM
                                           FROM Courses c INNER JOIN Enrollments e ON c.CourseID = e.CourseID
                                           WHERE e.Marks IS NOT NULL GROUP BY c.CourseCode ORDER BY AvgM DESC")
            });

            pnlContent.Controls.Add(new ChartPanel
            {
                Location = new Point(margin + cardW + gapX, yPos + cardH + gapY),
                Size = new Size(cardW, cardH),
                BackColor = cardWhite,
                ChartTitle = "4. Exam Grade Distribution (A+, A, B, C)",
                ChartType = "HorizontalBar",
                DataItems = GetChartData("SELECT ISNULL(Grade, 'Pending') AS Grd, COUNT(*) AS Cnt FROM Enrollments GROUP BY Grade ORDER BY Cnt DESC")
            });
        }

        private void BuildActivityAndLeaderboardSection(int yPos, int margin, int innerWidth)
        {
            int gapX = 22;
            int cardW = (innerWidth - gapX) / 2;

            Panel pnlFeed = new Panel { Location = new Point(margin, yPos), Size = new Size(cardW, 260), BackColor = cardWhite };
            pnlContent.Controls.Add(pnlFeed);
            pnlFeed.Controls.Add(MakeLabel("🔔  Recent Campus Activity Feed", new Font("Segoe UI", 10.5F, FontStyle.Bold), navy, new Point(18, 14)));

            List<string> activities = GetRecentActivities();
            int feedY = 48;
            foreach (string act in activities)
            {
                Panel itemRow = new Panel { Location = new Point(16, feedY), Size = new Size(cardW - 32, 36), BackColor = Color.FromArgb(248, 250, 252) };
                pnlFeed.Controls.Add(itemRow);
                itemRow.Controls.Add(new Panel { Location = new Point(10, 14), Size = new Size(8, 8), BackColor = emerald });
                itemRow.Controls.Add(MakeLabel(act, new Font("Segoe UI", 9F, FontStyle.Regular), textDark, new Point(26, 9), new Size(cardW - 68, 20)));
                feedY += 40;
            }

            Panel pnlTop = new Panel { Location = new Point(margin + cardW + gapX, yPos), Size = new Size(cardW, 260), BackColor = cardWhite };
            pnlContent.Controls.Add(pnlTop);
            pnlTop.Controls.Add(MakeLabel("🏆  Campus Top Position Holders (Merit Board)", new Font("Segoe UI", 10.5F, FontStyle.Bold), gold, new Point(18, 14)));

            List<string> toppers = GetTopPerformers();
            int topY = 48, rank = 1;
            foreach (string top in toppers)
            {
                Panel itemRow = new Panel { Location = new Point(16, topY), Size = new Size(cardW - 32, 36), BackColor = Color.FromArgb(254, 252, 232) };
                pnlTop.Controls.Add(itemRow);

                Label badge = MakeLabel($"#{rank}", new Font("Segoe UI", 9F, FontStyle.Bold), Color.White, new Point(8, 7), new Size(28, 22));
                badge.BackColor = rank == 1 ? gold : navy;
                badge.TextAlign = ContentAlignment.MiddleCenter;
                itemRow.Controls.Add(badge);

                itemRow.Controls.Add(MakeLabel(top, new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(44, 9), new Size(cardW - 86, 20)));
                topY += 40;
                rank++;
            }
        }

        private string GetRoleBottomGridTitle(string role)
        {
            switch (role)
            {
                case "Admin": return "🛡️  Recent Employees & System Login Credentials";
                case "Principal": return "✅  Institutional Requests Awaiting Principal Approval";
                case "Accountant": return "🧾  Recent Fee Challans (Tuition, Hostel, Security & Transport)";
                case "Admission Officer": return "🆕  Recently Admitted Students";
                case "Exam Officer": return "🗓️  Scheduled Examinations & Result Status";
                case "Hostel Warden": return "🏨  Hostel Rooms & Current Occupancy";
                case "Transport Incharge": return "🚌  Campus Bus Routes & Seat Availability";
                case "Teacher": return "📋  My Assigned Courses & Student Strength";
                case "Security Staff": return "🚧  Recent Gate Visitors Log";
                default: return "📊  My Enrolled Courses, Faculty & Result Status";
            }
        }

        private void BuildBottomGrid(string role, int yPos, int margin, int innerWidth)
        {
            Panel pnlTableCard = new Panel { Location = new Point(margin, yPos), Size = new Size(innerWidth, 230), BackColor = cardWhite };
            pnlContent.Controls.Add(pnlTableCard);

            DataGridView dgv = CreateStyledGrid(new Point(18, 18), new Size(innerWidth - 36, 192));
            pnlTableCard.Controls.Add(dgv);

            string query = "";
            switch (role)
            {
                case "Admin":
                    query = @"SELECT TOP 10 e.EmpCode AS [Emp ID], e.FullName AS [Employee Name], e.Designation, e.Category,
                                     ISNULL(u.Username, 'No Login') AS [Login ID], e.EmploymentStatus AS [Status]
                              FROM Employees e LEFT JOIN Users u ON u.EmployeeID = e.EmployeeID ORDER BY e.EmployeeID DESC";
                    break;
                case "Principal":
                    query = "SELECT TOP 10 RequestID, RequestTitle AS [Request], DepartmentOrUnit AS [Unit], RequestedBy, RequestDate AS [Date], ApprovalStatus AS [Status] FROM InstitutionalRequests ORDER BY RequestID DESC";
                    break;
                case "Accountant":
                    query = @"SELECT TOP 10 f.FeeID AS [Challan #], s.RollNumber AS [Roll No], s.FullName AS [Student Name],
                                     f.FeeCategory AS [Fee Type], f.FeeMonth AS [Term], f.Amount AS [Amount (PKR)], f.DueDate AS [Due Date], f.Status
                              FROM Fees f INNER JOIN Students s ON f.StudentID = s.StudentID ORDER BY f.FeeID DESC";
                    break;
                case "Admission Officer":
                    query = @"SELECT TOP 10 s.RollNumber AS [Roll No], s.FullName AS [Student Name], d.DepartmentName AS [Department],
                                     s.Semester, s.FeeStatus AS [Fee Status], s.AccountStatus AS [Account]
                              FROM Students s INNER JOIN Departments d ON s.DepartmentID = d.DepartmentID ORDER BY s.StudentID DESC";
                    break;
                case "Exam Officer":
                    query = @"SELECT es.ExamID, c.CourseCode AS [Code], c.CourseName AS [Course], es.ExamType, es.ExamDate, es.RoomNo, es.ResultStatus
                              FROM ExamSchedules es INNER JOIN Courses c ON es.CourseID = c.CourseID ORDER BY es.ExamDate";
                    break;
                case "Hostel Warden":
                    query = @"SELECT h.HostelName AS [Hostel], h.RoomNumber AS [Room], h.Capacity,
                                     (SELECT COUNT(*) FROM Students s WHERE s.HostelID = h.HostelID) AS [Occupied],
                                     h.Capacity - (SELECT COUNT(*) FROM Students s WHERE s.HostelID = h.HostelID) AS [Vacant]
                              FROM Hostels h ORDER BY h.HostelName, h.RoomNumber";
                    break;
                case "Transport Incharge":
                    query = @"SELECT t.RouteNumber AS [Route], t.BusNumber AS [Bus], t.RouteAreas AS [Stops], t.Capacity,
                                     (SELECT COUNT(*) FROM Students s WHERE s.TransportID = t.TransportID) AS [Registered],
                                     t.Capacity - (SELECT COUNT(*) FROM Students s WHERE s.TransportID = t.TransportID) AS [Available]
                              FROM Transport t ORDER BY t.RouteNumber";
                    break;
                case "Teacher":
                    query = $@"SELECT c.CourseCode AS [Code], c.CourseName AS [Course], d.DepartmentName AS [Department],
                                      COUNT(e.EnrollmentID) AS [Total Students]
                               FROM Courses c INNER JOIN Departments d ON c.DepartmentID = d.DepartmentID
                               LEFT JOIN Enrollments e ON c.CourseID = e.CourseID
                               WHERE c.TeacherID = {currentTeacherID}
                               GROUP BY c.CourseCode, c.CourseName, d.DepartmentName";
                    break;
                case "Security Staff":
                    query = "SELECT TOP 10 GatePassNo AS [Pass #], VisitorName, CNIC, Purpose, PersonToMeet, EntryTime, Status FROM Visitors ORDER BY VisitorID DESC";
                    break;
                default:
                    query = $@"SELECT c.CourseCode AS [Code], c.CourseName AS [Course], t.FullName AS [Teacher],
                                      CASE WHEN EXISTS (SELECT 1 FROM ExamSchedules es WHERE es.CourseID = c.CourseID AND es.ResultStatus = 'Published')
                                           THEN ISNULL(CAST(e.Marks AS VARCHAR), 'Pending') ELSE 'Pending' END AS [Marks],
                                      CASE WHEN EXISTS (SELECT 1 FROM ExamSchedules es WHERE es.CourseID = c.CourseID AND es.ResultStatus = 'Published')
                                           THEN ISNULL(e.Grade, 'Pending') ELSE 'Pending' END AS [Grade]
                               FROM Enrollments e INNER JOIN Courses c ON e.CourseID = c.CourseID
                               INNER JOIN Teachers t ON c.TeacherID = t.TeacherID
                               WHERE e.StudentID = {currentStudentID}";
                    break;
            }

            dgv.DataSource = GetDataTable(query);
        }

        private void ShowAccountantChallanManager()
        {
            int margin = 20;
            int innerWidth = GetAvailableContentWidth() - (margin * 2);
            pnlContent.Controls.Clear();
            pnlContent.AutoScroll = true;

            pnlContent.Controls.Add(MakeLabel("🧾  Student Fee Challan Generator & Payment Management (Tuition, Hostel, Security & Transport)",
                new Font("Segoe UI", 13.5F, FontStyle.Bold), darkNavy, new Point(margin, 14)));

            Panel pnlForm = new Panel { Location = new Point(margin, 52), Size = new Size(365, 575), BackColor = cardWhite };
            pnlContent.Controls.Add(pnlForm);
            pnlForm.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 4, BackColor = darkEmerald });
            pnlForm.Controls.Add(MakeLabel("Generate / Edit Student Challan", new Font("Segoe UI", 11F, FontStyle.Bold), navy, new Point(16, 14)));

            int y = 46;
            pnlForm.Controls.Add(MakeLabel("Student Roll Number (e.g. 0001) *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, y)));
            TextBox txtRoll = new TextBox { Location = new Point(16, y + 20), Width = 215 };
            Button btnLookup = new Button { Text = "Find", Location = new Point(238, y + 19), Size = new Size(105, 27), BackColor = navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnLookup.FlatAppearance.BorderSize = 0;
            pnlForm.Controls.Add(txtRoll);
            pnlForm.Controls.Add(btnLookup);
            y += 52;

            Label lblStudentInfo = MakeLabel("Student: Enter Roll No and click Find", new Font("Segoe UI", 8.8F, FontStyle.Bold), darkEmerald, new Point(16, y), new Size(330, 36));
            pnlForm.Controls.Add(lblStudentInfo);
            y += 40;

            pnlForm.Controls.Add(MakeLabel("Fee Category *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, y)));
            ComboBox cmbFeeCat = new ComboBox { Location = new Point(16, y + 20), Width = 327, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFeeCat.Items.AddRange(new object[] {
                "Tuition Fee",
                "Hostel Fee",
                "Security & Lab Fee",
                "Transport Fee",
                "Admission & Registration Fee",
                "Examination Fee",
                "All-Inclusive Semester Package"
            });
            cmbFeeCat.SelectedIndex = 0;
            pnlForm.Controls.Add(cmbFeeCat); y += 52;

            pnlForm.Controls.Add(MakeLabel("Term / Billing Month *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, y)));
            TextBox txtTerm = new TextBox { Location = new Point(16, y + 20), Width = 327, Text = "Spring 2027" };
            pnlForm.Controls.Add(txtTerm); y += 52;

            pnlForm.Controls.Add(MakeLabel("Challan Amount (PKR) *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, y)));
            TextBox txtAmount = new TextBox { Location = new Point(16, y + 20), Width = 327, Text = "35000" };
            pnlForm.Controls.Add(txtAmount); y += 52;

            cmbFeeCat.SelectedIndexChanged += (s, e) =>
            {
                switch (cmbFeeCat.SelectedItem.ToString())
                {
                    case "Tuition Fee": txtAmount.Text = "35000"; break;
                    case "Hostel Fee": txtAmount.Text = "18000"; break;
                    case "Security & Lab Fee": txtAmount.Text = "5000"; break;
                    case "Transport Fee": txtAmount.Text = "9000"; break;
                    case "Admission & Registration Fee": txtAmount.Text = "15000"; break;
                    case "Examination Fee": txtAmount.Text = "4500"; break;
                    default: txtAmount.Text = "62000"; break;
                }
            };

            pnlForm.Controls.Add(MakeLabel("Due Date *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, y)));
            DateTimePicker dtpDue = new DateTimePicker { Location = new Point(16, y + 20), Width = 327, Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddDays(15) };
            pnlForm.Controls.Add(dtpDue); y += 52;

            pnlForm.Controls.Add(MakeLabel("Payment Status *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, y)));
            ComboBox cmbStatus = new ComboBox { Location = new Point(16, y + 20), Width = 327, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "Unpaid", "Paid" });
            cmbStatus.SelectedIndex = 0;
            pnlForm.Controls.Add(cmbStatus); y += 58;

            Button btnGenerate = new Button
            {
                Text = "🧾  GENERATE NEW CHALLAN",
                Location = new Point(16, y),
                Size = new Size(327, 40),
                BackColor = darkEmerald,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGenerate.FlatAppearance.BorderSize = 0;
            pnlForm.Controls.Add(btnGenerate);

            int foundStudentId = 0;
            btnLookup.Click += (s, e) =>
            {
                string roll = txtRoll.Text.Trim();
                if (string.IsNullOrEmpty(roll)) return;
                using (SqlConnection con = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(@"SELECT s.StudentID, s.FullName, d.DepartmentName,
                                                                 CASE WHEN s.HostelID IS NULL THEN 'Day Scholar' ELSE 'Hostel Resident' END AS HostelInfo,
                                                                 CASE WHEN s.TransportID IS NULL THEN 'No Bus' ELSE 'Transport User' END AS TransInfo
                                                          FROM Students s INNER JOIN Departments d ON s.DepartmentID = d.DepartmentID
                                                          WHERE s.RollNumber = @r", con))
                {
                    cmd.Parameters.AddWithValue("@r", roll);
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            foundStudentId = Convert.ToInt32(dr["StudentID"]);
                            lblStudentInfo.ForeColor = darkEmerald;
                            lblStudentInfo.Text = $"{dr["FullName"]} ({dr["DepartmentName"]})\n{dr["HostelInfo"]} | {dr["TransInfo"]}";
                        }
                        else
                        {
                            foundStudentId = 0;
                            lblStudentInfo.ForeColor = crimson;
                            lblStudentInfo.Text = "No student found with this Roll Number.";
                        }
                    }
                }
            };

            int rightX = margin + 380;
            int rightW = innerWidth - 380;
            Panel pnlRight = new Panel { Location = new Point(rightX, 52), Size = new Size(rightW, 575), BackColor = cardWhite };
            pnlContent.Controls.Add(pnlRight);

            TextBox txtSearchChallan = new TextBox { Location = new Point(14, 14), Width = 220 };
            Button btnSearchChallan = new Button { Text = "🔍 Search Roll/Name", Location = new Point(242, 13), Size = new Size(155, 28), BackColor = navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSearchChallan.FlatAppearance.BorderSize = 0;

            Button btnMarkPaid = new Button { Text = "✅ Mark Paid", Location = new Point(408, 13), Size = new Size(125, 28), BackColor = darkEmerald, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnMarkPaid.FlatAppearance.BorderSize = 0;

            Button btnMarkUnpaid = new Button { Text = "⏳ Mark Unpaid", Location = new Point(540, 13), Size = new Size(130, 28), BackColor = gold, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnMarkUnpaid.FlatAppearance.BorderSize = 0;

            Button btnDeleteChallan = new Button { Text = "🗑️ Delete", Location = new Point(678, 13), Size = new Size(105, 28), BackColor = crimson, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnDeleteChallan.FlatAppearance.BorderSize = 0;

            pnlRight.Controls.AddRange(new Control[] { txtSearchChallan, btnSearchChallan, btnMarkPaid, btnMarkUnpaid, btnDeleteChallan });

            DataGridView dgvFees = CreateStyledGrid(new Point(14, 54), new Size(rightW - 28, 505));
            pnlRight.Controls.Add(dgvFees);

            Action<string> loadChallans = (search) =>
            {
                string filter = string.IsNullOrWhiteSpace(search) ? "" : $"WHERE s.RollNumber LIKE '%{search.Replace("'", "''")}%' OR s.FullName LIKE '%{search.Replace("'", "''")}%'";
                dgvFees.DataSource = GetDataTable($@"
                    SELECT f.FeeID AS [Challan #], f.StudentID, s.RollNumber AS [Roll No], s.FullName AS [Student Name],
                           f.FeeCategory AS [Fee Type], f.FeeMonth AS [Term / Month], f.Amount AS [Amount (PKR)],
                           f.DueDate AS [Due Date], f.Status
                    FROM Fees f
                    INNER JOIN Students s ON f.StudentID = s.StudentID
                    {filter}
                    ORDER BY f.FeeID DESC");
                if (dgvFees.Columns.Contains("StudentID")) dgvFees.Columns["StudentID"].Visible = false;
            };
            loadChallans("");

            Action<int> syncStudentOverallFeeStatus = (stuId) =>
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmdCnt = new SqlCommand("SELECT COUNT(*) FROM Fees WHERE StudentID = @sid AND Status <> 'Paid'", con))
                    {
                        cmdCnt.Parameters.AddWithValue("@sid", stuId);
                        int unpaid = Convert.ToInt32(cmdCnt.ExecuteScalar());
                        string st = unpaid > 0 ? "Unpaid" : "Paid";
                        using (SqlCommand cmdStu = new SqlCommand("UPDATE Students SET FeeStatus = @st WHERE StudentID = @sid", con))
                        {
                            cmdStu.Parameters.AddWithValue("@st", st);
                            cmdStu.Parameters.AddWithValue("@sid", stuId);
                            cmdStu.ExecuteNonQuery();
                        }
                    }
                }
            };

            btnSearchChallan.Click += (s, e) => loadChallans(txtSearchChallan.Text.Trim());

            btnGenerate.Click += (s, e) =>
            {
                if (foundStudentId == 0)
                {
                    btnLookup.PerformClick();
                    if (foundStudentId == 0)
                    {
                        MessageBox.Show("Please enter a valid Student Roll Number first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                if (!decimal.TryParse(txtAmount.Text.Trim(), out decimal amt) || amt <= 0)
                {
                    MessageBox.Show("Please enter a valid positive fee amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string cat = cmbFeeCat.SelectedItem.ToString();
                string term = txtTerm.Text.Trim();
                string status = cmbStatus.SelectedItem.ToString();

                using (SqlConnection con = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(@"INSERT INTO Fees (StudentID, FeeMonth, FeeCategory, Amount, DueDate, Status)
                                                         VALUES (@sid, @m, @cat, @amt, @due, @st)", con))
                {
                    cmd.Parameters.AddWithValue("@sid", foundStudentId);
                    cmd.Parameters.AddWithValue("@m", term);
                    cmd.Parameters.AddWithValue("@cat", cat);
                    cmd.Parameters.AddWithValue("@amt", amt);
                    cmd.Parameters.AddWithValue("@due", dtpDue.Value.Date);
                    cmd.Parameters.AddWithValue("@st", status);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                syncStudentOverallFeeStatus(foundStudentId);
                Session.LogAudit("CREATE_CHALLAN", Session.Role, $"Created {cat} challan (PKR {amt}) for Roll {txtRoll.Text.Trim()}");
                MessageBox.Show($"Challan generated successfully for Roll No {txtRoll.Text.Trim()}!", "Challan Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadChallans(txtSearchChallan.Text.Trim());
            };

            btnMarkPaid.Click += (s, e) =>
            {
                if (dgvFees.SelectedRows.Count == 0) return;
                int feeId = Convert.ToInt32(dgvFees.SelectedRows[0].Cells["Challan #"].Value);
                int stuId = Convert.ToInt32(dgvFees.SelectedRows[0].Cells["StudentID"].Value);
                try
                {
                    using (SqlConnection con = DbHelper.GetConnection())
                    {
                        con.Open();
                        using (SqlTransaction tx = con.BeginTransaction())
                        {
                            try
                            {
                                using (SqlCommand cmd = new SqlCommand("UPDATE Fees SET Status = 'Paid', PaidAmount = TotalAmount, PaymentDate = GETDATE() WHERE FeeID = @fid", con, tx))
                                {
                                    cmd.Parameters.AddWithValue("@fid", feeId);
                                    cmd.ExecuteNonQuery();
                                }

                                int unpaid = 0;
                                using (SqlCommand cmdCnt = new SqlCommand("SELECT COUNT(*) FROM Fees WHERE StudentID = @sid AND Status <> 'Paid'", con, tx))
                                {
                                    cmdCnt.Parameters.AddWithValue("@sid", stuId);
                                    unpaid = Convert.ToInt32(cmdCnt.ExecuteScalar());
                                }

                                using (SqlCommand cmdStu = new SqlCommand("UPDATE Students SET FeeStatus = @st WHERE StudentID = @sid", con, tx))
                                {
                                    cmdStu.Parameters.AddWithValue("@st", unpaid > 0 ? "Unpaid" : "Paid");
                                    cmdStu.Parameters.AddWithValue("@sid", stuId);
                                    cmdStu.ExecuteNonQuery();
                                }
                                tx.Commit();
                            }
                            catch { tx.Rollback(); throw; }
                        }
                    }
                    Session.LogAudit("FEE_PAID", Session.Role, $"Marked Challan #{feeId} as Paid");
                    loadChallans(txtSearchChallan.Text.Trim());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error marking fee as Paid: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnMarkUnpaid.Click += (s, e) =>
            {
                if (dgvFees.SelectedRows.Count == 0) return;
                int feeId = Convert.ToInt32(dgvFees.SelectedRows[0].Cells["Challan #"].Value);
                int stuId = Convert.ToInt32(dgvFees.SelectedRows[0].Cells["StudentID"].Value);
                try
                {
                    using (SqlConnection con = DbHelper.GetConnection())
                    {
                        con.Open();
                        using (SqlTransaction tx = con.BeginTransaction())
                        {
                            try
                            {
                                using (SqlCommand cmd = new SqlCommand("UPDATE Fees SET Status = 'Unpaid', PaidAmount = 0 WHERE FeeID = @fid", con, tx))
                                {
                                    cmd.Parameters.AddWithValue("@fid", feeId);
                                    cmd.ExecuteNonQuery();
                                }

                                int unpaid = 0;
                                using (SqlCommand cmdCnt = new SqlCommand("SELECT COUNT(*) FROM Fees WHERE StudentID = @sid AND Status <> 'Paid'", con, tx))
                                {
                                    cmdCnt.Parameters.AddWithValue("@sid", stuId);
                                    unpaid = Convert.ToInt32(cmdCnt.ExecuteScalar());
                                }

                                using (SqlCommand cmdStu = new SqlCommand("UPDATE Students SET FeeStatus = @st WHERE StudentID = @sid", con, tx))
                                {
                                    cmdStu.Parameters.AddWithValue("@st", unpaid > 0 ? "Unpaid" : "Paid");
                                    cmdStu.Parameters.AddWithValue("@sid", stuId);
                                    cmdStu.ExecuteNonQuery();
                                }
                                tx.Commit();
                            }
                            catch { tx.Rollback(); throw; }
                        }
                    }
                    Session.LogAudit("FEE_UNPAID", Session.Role, $"Marked Challan #{feeId} as Unpaid");
                    loadChallans(txtSearchChallan.Text.Trim());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error marking fee as Unpaid: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnDeleteChallan.Click += (s, e) =>
            {
                if (dgvFees.SelectedRows.Count == 0) return;
                int feeId = Convert.ToInt32(dgvFees.SelectedRows[0].Cells["Challan #"].Value);
                int stuId = Convert.ToInt32(dgvFees.SelectedRows[0].Cells["StudentID"].Value);
                if (MessageBox.Show($"Delete Challan #{feeId} permanently?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

                try
                {
                    using (SqlConnection con = DbHelper.GetConnection())
                    {
                        con.Open();
                        using (SqlTransaction tx = con.BeginTransaction())
                        {
                            try
                            {
                                using (SqlCommand cmd = new SqlCommand("DELETE FROM Fees WHERE FeeID = @fid", con, tx))
                                {
                                    cmd.Parameters.AddWithValue("@fid", feeId);
                                    cmd.ExecuteNonQuery();
                                }

                                int unpaid = 0;
                                using (SqlCommand cmdCnt = new SqlCommand("SELECT COUNT(*) FROM Fees WHERE StudentID = @sid AND Status <> 'Paid'", con, tx))
                                {
                                    cmdCnt.Parameters.AddWithValue("@sid", stuId);
                                    unpaid = Convert.ToInt32(cmdCnt.ExecuteScalar());
                                }

                                using (SqlCommand cmdStu = new SqlCommand("UPDATE Students SET FeeStatus = @st WHERE StudentID = @sid", con, tx))
                                {
                                    cmdStu.Parameters.AddWithValue("@st", unpaid > 0 ? "Unpaid" : "Paid");
                                    cmdStu.Parameters.AddWithValue("@sid", stuId);
                                    cmdStu.ExecuteNonQuery();
                                }
                                tx.Commit();
                            }
                            catch { tx.Rollback(); throw; }
                        }
                    }
                    Session.LogAudit("DELETE_CHALLAN", Session.Role, $"Deleted Challan #{feeId}");
                    loadChallans(txtSearchChallan.Text.Trim());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting challan: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
        }

        private void ShowAdminStaffControlView()
        {
            if (Session.Role != "Admin") return;
            int margin = 20;
            int innerWidth = GetAvailableContentWidth() - (margin * 2);
            pnlContent.Controls.Clear();
            pnlContent.AutoScroll = true;

            pnlContent.Controls.Add(MakeLabel("🛡️  Admin Staff Hiring, Role Promotion/Transfer & Login Credential Control",
                new Font("Segoe UI", 14F, FontStyle.Bold), darkNavy, new Point(margin, 14)));

            Panel pnlAdd = new Panel { Location = new Point(margin, 52), Size = new Size(360, 565), BackColor = cardWhite };
            pnlContent.Controls.Add(pnlAdd);
            pnlAdd.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 4, BackColor = darkEmerald });
            pnlAdd.Controls.Add(MakeLabel("Hire Staff & Issue Auto-Login", new Font("Segoe UI", 11F, FontStyle.Bold), navy, new Point(16, 14)));

            int y = 48;
            pnlAdd.Controls.Add(MakeLabel("Full Name *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, y)));
            TextBox txtName = new TextBox { Location = new Point(16, y + 20), Width = 325 };
            pnlAdd.Controls.Add(txtName); y += 54;

            pnlAdd.Controls.Add(MakeLabel("Designation / Role *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, y)));
            ComboBox cmbRole = new ComboBox { Location = new Point(16, y + 20), Width = 325, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new object[] {
                "Principal", "Accountant", "Admission Officer", "Exam Officer",
                "Hostel Warden", "Transport Incharge", "Teacher", "Security Staff"
            });
            cmbRole.SelectedIndex = 6;
            pnlAdd.Controls.Add(cmbRole); y += 54;

            pnlAdd.Controls.Add(MakeLabel("Category *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, y)));
            ComboBox cmbCat = new ComboBox { Location = new Point(16, y + 20), Width = 325, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCat.Items.AddRange(new object[] { "Teaching Staff", "Administration Staff", "Operations & Support Staff" });
            cmbCat.SelectedIndex = 0;
            cmbRole.SelectedIndexChanged += (s, e) =>
            {
                string r = cmbRole.SelectedItem.ToString();
                if (r == "Teacher") cmbCat.SelectedIndex = 0;
                else if (r == "Security Staff" || r == "Hostel Warden" || r == "Transport Incharge") cmbCat.SelectedIndex = 2;
                else cmbCat.SelectedIndex = 1;
            };
            pnlAdd.Controls.Add(cmbCat); y += 54;

            pnlAdd.Controls.Add(MakeLabel("Department", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, y)));
            ComboBox cmbDept = new ComboBox { Location = new Point(16, y + 20), Width = 325, DropDownStyle = ComboBoxStyle.DropDownList };
            DataTable dtDepts = GetDataTable("SELECT DepartmentID, DepartmentName FROM Departments ORDER BY DepartmentName");
            cmbDept.DataSource = dtDepts;
            cmbDept.DisplayMember = "DepartmentName";
            cmbDept.ValueMember = "DepartmentID";
            pnlAdd.Controls.Add(cmbDept); y += 54;

            pnlAdd.Controls.Add(MakeLabel("Phone Number", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, y)));
            TextBox txtPhone = new TextBox { Location = new Point(16, y + 20), Width = 325, Text = "0300-" };
            pnlAdd.Controls.Add(txtPhone); y += 54;

            pnlAdd.Controls.Add(MakeLabel("Email Address", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, y)));
            TextBox txtEmail = new TextBox { Location = new Point(16, y + 20), Width = 325 };
            pnlAdd.Controls.Add(txtEmail); y += 54;

            pnlAdd.Controls.Add(MakeLabel("CNIC (Optional)", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, y)));
            TextBox txtCnic = new TextBox { Location = new Point(16, y + 20), Width = 325 };
            pnlAdd.Controls.Add(txtCnic); y += 62;

            Button btnHire = new Button
            {
                Text = "✅  SAVE EMPLOYEE & GENERATE LOGIN",
                Location = new Point(16, y),
                Size = new Size(325, 42),
                BackColor = darkEmerald,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnHire.FlatAppearance.BorderSize = 0;
            pnlAdd.Controls.Add(btnHire);

            int rightX = margin + 376;
            int rightW = innerWidth - 376;
            Panel pnlRight = new Panel { Location = new Point(rightX, 52), Size = new Size(rightW, 565), BackColor = cardWhite };
            pnlContent.Controls.Add(pnlRight);

            DataGridView dgvStaff = CreateStyledGrid(new Point(14, 56), new Size(rightW - 28, 492));
            pnlRight.Controls.Add(dgvStaff);

            Action reloadGrid = () =>
            {
                dgvStaff.DataSource = GetDataTable(@"
                    SELECT e.EmployeeID, u.UserID, e.EmpCode AS [Emp ID], e.FullName AS [Full Name],
                           e.Designation AS [Role], e.Category, ISNULL(u.Username, '') AS [Username],
                           e.EmploymentStatus AS [Status],
                           CASE WHEN u.MustChangePassword = 1 THEN 'Temp (Must Change)' ELSE 'Personal Set' END AS [Password State]
                    FROM Employees e
                    LEFT JOIN Users u ON u.EmployeeID = e.EmployeeID
                    ORDER BY e.EmployeeID DESC");
                if (dgvStaff.Columns.Contains("EmployeeID")) dgvStaff.Columns["EmployeeID"].Visible = false;
                if (dgvStaff.Columns.Contains("UserID")) dgvStaff.Columns["UserID"].Visible = false;
            };
            reloadGrid();

            Button btnToggleStatus = new Button
            {
                Text = "🔄 Activate / Deactivate",
                Location = new Point(14, 12),
                Size = new Size(175, 34),
                BackColor = gold,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnToggleStatus.FlatAppearance.BorderSize = 0;
            btnToggleStatus.Click += (s, e) =>
            {
                if (dgvStaff.SelectedRows.Count == 0) return;
                int empId = Convert.ToInt32(dgvStaff.SelectedRows[0].Cells["EmployeeID"].Value);
                string curStatus = dgvStaff.SelectedRows[0].Cells["Status"].Value.ToString();
                string newStatus = curStatus == "Active" ? "Inactive" : "Active";
                int isAct = newStatus == "Active" ? 1 : 0;

                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd1 = new SqlCommand("UPDATE Employees SET EmploymentStatus = @st WHERE EmployeeID = @eid", con))
                    {
                        cmd1.Parameters.AddWithValue("@st", newStatus);
                        cmd1.Parameters.AddWithValue("@eid", empId);
                        cmd1.ExecuteNonQuery();
                    }
                    using (SqlCommand cmd2 = new SqlCommand("UPDATE Users SET IsActive = @act WHERE EmployeeID = @eid", con))
                    {
                        cmd2.Parameters.AddWithValue("@act", isAct);
                        cmd2.Parameters.AddWithValue("@eid", empId);
                        cmd2.ExecuteNonQuery();
                    }
                }
                Session.LogAudit("ACCOUNT_STATUS_CHANGE", "Admin", $"Set EmployeeID {empId} to {newStatus}");
                reloadGrid();
            };
            pnlRight.Controls.Add(btnToggleStatus);

            Button btnResetPass = new Button
            {
                Text = "🔑 Reset Temp Password",
                Location = new Point(198, 12),
                Size = new Size(175, 34),
                BackColor = navy,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnResetPass.FlatAppearance.BorderSize = 0;
            btnResetPass.Click += (s, e) =>
            {
                if (dgvStaff.SelectedRows.Count == 0) return;
                int empId = Convert.ToInt32(dgvStaff.SelectedRows[0].Cells["EmployeeID"].Value);
                string roleName = dgvStaff.SelectedRows[0].Cells["Role"].Value.ToString();
                string uname = dgvStaff.SelectedRows[0].Cells["Username"].Value.ToString();
                string tempPass = SecurityHelper.GenerateTempPassword(10);
                string salt = SecurityHelper.GenerateSalt();
                string hash = SecurityHelper.HashPassword(tempPass, salt);

                using (SqlConnection con = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand("UPDATE Users SET PasswordSalt=@s, PasswordHash=@h, [Password]='***HASHED***', MustChangePassword=1 WHERE EmployeeID=@eid", con))
                {
                    cmd.Parameters.AddWithValue("@s", salt);
                    cmd.Parameters.AddWithValue("@h", hash);
                    cmd.Parameters.AddWithValue("@eid", empId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                Session.LogAudit("PASSWORD_RESET", "Admin", $"Reset password for {uname}");
                MessageBox.Show($"Password reset for '{uname}'.\nNew Temporary Password: {tempPass}", "Credentials Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
                reloadGrid();
            };
            pnlRight.Controls.Add(btnResetPass);

            ComboBox cmbNewRole = new ComboBox { Location = new Point(384, 15), Width = 155, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbNewRole.Items.AddRange(new object[] { "Principal", "Accountant", "Admission Officer", "Exam Officer", "Hostel Warden", "Transport Incharge", "Teacher", "Security Staff" });
            cmbNewRole.SelectedIndex = 0;
            pnlRight.Controls.Add(cmbNewRole);

            Button btnChangeRole = new Button
            {
                Text = "⬆️ Change Role",
                Location = new Point(546, 12),
                Size = new Size(135, 34),
                BackColor = darkEmerald,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnChangeRole.FlatAppearance.BorderSize = 0;
            btnChangeRole.Click += (s, e) =>
            {
                if (dgvStaff.SelectedRows.Count == 0) return;
                int empId = Convert.ToInt32(dgvStaff.SelectedRows[0].Cells["EmployeeID"].Value);
                string newRole = cmbNewRole.SelectedItem.ToString();
                string newCat = newRole == "Teacher" ? "Teaching Staff" : (newRole == "Security Staff" || newRole == "Hostel Warden" || newRole == "Transport Incharge" ? "Operations & Support Staff" : "Administration Staff");

                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        try
                        {
                            int roleId = 0;
                            using (SqlCommand cmdR = new SqlCommand("SELECT TOP 1 RoleID FROM Roles WHERE RoleName = @r", con, tx))
                            {
                                cmdR.Parameters.AddWithValue("@r", newRole);
                                object ro = cmdR.ExecuteScalar();
                                if (ro != null && ro != DBNull.Value) roleId = Convert.ToInt32(ro);
                            }

                            int? teacherId = null;
                            if (newRole == "Teacher")
                            {
                                using (SqlCommand cmdChk = new SqlCommand("SELECT LegacyTeacherID, FullName, Email, Phone, DepartmentID FROM Employees WHERE EmployeeID = @eid", con, tx))
                                {
                                    cmdChk.Parameters.AddWithValue("@eid", empId);
                                    using (SqlDataReader dr = cmdChk.ExecuteReader())
                                    {
                                        if (dr.Read())
                                        {
                                            if (dr["LegacyTeacherID"] != DBNull.Value)
                                            {
                                                teacherId = Convert.ToInt32(dr["LegacyTeacherID"]);
                                            }
                                            else
                                            {
                                                string fn = dr["FullName"].ToString();
                                                string em = dr["Email"] == DBNull.Value ? "" : dr["Email"].ToString();
                                                string ph = dr["Phone"] == DBNull.Value ? "" : dr["Phone"].ToString();
                                                int did = dr["DepartmentID"] == DBNull.Value ? 1 : Convert.ToInt32(dr["DepartmentID"]);
                                                dr.Close();

                                                using (SqlCommand cmdT = new SqlCommand("INSERT INTO Teachers (FullName, Designation, Email, Phone, DepartmentID) OUTPUT INSERTED.TeacherID VALUES (@n, 'Lecturer', @em, @ph, @d)", con, tx))
                                                {
                                                    cmdT.Parameters.AddWithValue("@n", fn);
                                                    cmdT.Parameters.AddWithValue("@em", em);
                                                    cmdT.Parameters.AddWithValue("@ph", ph);
                                                    cmdT.Parameters.AddWithValue("@d", did);
                                                    teacherId = Convert.ToInt32(cmdT.ExecuteScalar());
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                            using (SqlCommand cmdE = new SqlCommand("UPDATE Employees SET Designation = @r, Category = @c, LegacyTeacherID = COALESCE(@tid, LegacyTeacherID) WHERE EmployeeID = @eid", con, tx))
                            {
                                cmdE.Parameters.AddWithValue("@r", newRole);
                                cmdE.Parameters.AddWithValue("@c", newCat);
                                cmdE.Parameters.AddWithValue("@tid", (object)teacherId ?? DBNull.Value);
                                cmdE.Parameters.AddWithValue("@eid", empId);
                                cmdE.ExecuteNonQuery();
                            }

                            using (SqlCommand cmdU = new SqlCommand("UPDATE Users SET [Role] = @r, RoleID = @rid, TeacherID = COALESCE(@tid, TeacherID) WHERE EmployeeID = @eid", con, tx))
                            {
                                cmdU.Parameters.AddWithValue("@r", newRole);
                                cmdU.Parameters.AddWithValue("@rid", roleId);
                                cmdU.Parameters.AddWithValue("@tid", (object)teacherId ?? DBNull.Value);
                                cmdU.Parameters.AddWithValue("@eid", empId);
                                cmdU.ExecuteNonQuery();
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
                Session.LogAudit("ROLE_UPDATED", "Admin", $"Changed EmployeeID {empId} role to {newRole}");
                reloadGrid();
            };
            pnlRight.Controls.Add(btnChangeRole);

            btnHire.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please enter employee full name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string fullName = txtName.Text.Trim();
                string desig = cmbRole.SelectedItem.ToString();
                string cat = cmbCat.SelectedItem.ToString();
                int deptId = cmbDept.SelectedValue != null ? Convert.ToInt32(cmbDept.SelectedValue) : 1;

                try
                {
                    using (SqlConnection con = DbHelper.GetConnection())
                    {
                        con.Open();
                        using (SqlTransaction tx = con.BeginTransaction())
                        {
                            int nextEmpNum = Convert.ToInt32(new SqlCommand("SELECT ISNULL(MAX(EmployeeID),0) + 1 FROM Employees", con, tx).ExecuteScalar());
                            string empCode = "EMP-" + nextEmpNum.ToString("D3");

                            int? legacyTeacherId = null;
                            if (desig == "Teacher")
                            {
                                SqlCommand cmdT = new SqlCommand("INSERT INTO Teachers (FullName, Designation, Email, Phone, DepartmentID) OUTPUT INSERTED.TeacherID VALUES (@n, 'Lecturer', @em, @ph, @d)", con, tx);
                                cmdT.Parameters.AddWithValue("@n", fullName);
                                cmdT.Parameters.AddWithValue("@em", txtEmail.Text.Trim());
                                cmdT.Parameters.AddWithValue("@ph", txtPhone.Text.Trim());
                                cmdT.Parameters.AddWithValue("@d", deptId);
                                legacyTeacherId = Convert.ToInt32(cmdT.ExecuteScalar());
                            }

                            SqlCommand cmdEmp = new SqlCommand(@"INSERT INTO Employees (EmpCode, FullName, Designation, Category, DepartmentID, Phone, Email, CNIC, EmploymentStatus, LegacyTeacherID)
                                                                 OUTPUT INSERTED.EmployeeID
                                                                 VALUES (@code, @n, @des, @cat, @dept, @ph, @em, @cnic, 'Active', @tid)", con, tx);
                            cmdEmp.Parameters.AddWithValue("@code", empCode);
                            cmdEmp.Parameters.AddWithValue("@n", fullName);
                            cmdEmp.Parameters.AddWithValue("@des", desig);
                            cmdEmp.Parameters.AddWithValue("@cat", cat);
                            cmdEmp.Parameters.AddWithValue("@dept", deptId);
                            cmdEmp.Parameters.AddWithValue("@ph", txtPhone.Text.Trim());
                            cmdEmp.Parameters.AddWithValue("@em", txtEmail.Text.Trim());
                            cmdEmp.Parameters.AddWithValue("@cnic", txtCnic.Text.Trim());
                            cmdEmp.Parameters.AddWithValue("@tid", (object)legacyTeacherId ?? DBNull.Value);
                            int newEmpId = Convert.ToInt32(cmdEmp.ExecuteScalar());

                            var creds = SecurityHelper.GenerateEmployeeCredentials(con, tx, desig);
                            string salt = SecurityHelper.GenerateSalt();
                            string hash = SecurityHelper.HashPassword(creds.TempPassword, salt);

                            SqlCommand cmdRole = new SqlCommand("SELECT TOP 1 RoleID FROM Roles WHERE RoleName = @rn", con, tx);
                            cmdRole.Parameters.AddWithValue("@rn", desig);
                            object roleObj = cmdRole.ExecuteScalar();
                            int roleId = roleObj != null && roleObj != DBNull.Value ? Convert.ToInt32(roleObj) : 2;

                            SqlCommand cmdUser = new SqlCommand(@"INSERT INTO Users (Username, [Password], PasswordHash, PasswordSalt, FullName, [Role], RoleID, EmployeeID, TeacherID, IsActive, MustChangePassword)
                                                                  VALUES (@u, '***HASHED***', @h, @s, @fn, @r, @rid, @eid, @tid, 1, 1)", con, tx);
                            cmdUser.Parameters.AddWithValue("@u", creds.Username);
                            cmdUser.Parameters.AddWithValue("@h", hash);
                            cmdUser.Parameters.AddWithValue("@s", salt);
                            cmdUser.Parameters.AddWithValue("@fn", fullName);
                            cmdUser.Parameters.AddWithValue("@r", desig);
                            cmdUser.Parameters.AddWithValue("@rid", roleId);
                            cmdUser.Parameters.AddWithValue("@eid", newEmpId);
                            cmdUser.Parameters.AddWithValue("@tid", (object)legacyTeacherId ?? DBNull.Value);
                            cmdUser.ExecuteNonQuery();

                            tx.Commit();
                            Session.LogAudit("HIRE_EMPLOYEE", "Admin", $"Hired {fullName} ({desig}) -> Username: {creds.Username}");

                            MessageBox.Show($"Employee Registered Successfully!\n\n" +
                                            $"Employee ID: {empCode}\n" +
                                            $"Role: {desig}\n" +
                                            $"Portal: Administration Login\n" +
                                            $"Auto Username: {creds.Username}\n" +
                                            $"Temporary Password: {creds.TempPassword}",
                                            "Auto-Credentials Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtName.Clear();
                            txtEmail.Clear();
                            txtCnic.Clear();
                            reloadGrid();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error hiring employee: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
        }

        private void ShowCategorizedStaffDirectory()
        {
            int margin = 20;
            int innerWidth = GetAvailableContentWidth() - (margin * 2);
            pnlContent.Controls.Clear();
            pnlContent.AutoScroll = true;

            pnlContent.Controls.Add(MakeLabel("👥  Categorized Institutional Staff Directory", new Font("Segoe UI", 14F, FontStyle.Bold), darkNavy, new Point(margin, 14)));

            ComboBox cmbFilter = new ComboBox { Location = new Point(margin, 52), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFilter.Items.AddRange(new object[] { "All Categories", "Teaching Staff", "Administration Staff", "Operations & Support Staff" });
            cmbFilter.SelectedIndex = 0;
            pnlContent.Controls.Add(cmbFilter);

            Panel card = new Panel { Location = new Point(margin, 92), Size = new Size(innerWidth, 520), BackColor = cardWhite };
            pnlContent.Controls.Add(card);
            DataGridView dgv = CreateStyledGrid(new Point(14, 14), new Size(innerWidth - 28, 490));
            card.Controls.Add(dgv);

            Action loadDir = () =>
            {
                string filter = cmbFilter.SelectedItem.ToString();
                string where = filter == "All Categories" ? "" : $"WHERE e.Category = '{filter.Replace("'", "''")}'";
                dgv.DataSource = GetDataTable($@"
                    SELECT e.EmpCode AS [Emp ID], e.FullName AS [Full Name], e.Designation, e.Category,
                           ISNULL(d.DepartmentName, 'General') AS [Department], e.Phone AS [Contact], e.Email,
                           e.JoiningDate AS [Joining Date], e.EmploymentStatus AS [Status], ISNULL(u.Username, '') AS [Username]
                    FROM Employees e
                    LEFT JOIN Departments d ON e.DepartmentID = d.DepartmentID
                    LEFT JOIN Users u ON u.EmployeeID = e.EmployeeID
                    {where}
                    ORDER BY e.Category, e.EmpCode");
            };
            cmbFilter.SelectedIndexChanged += (s, e) => loadDir();
            loadDir();
        }

        private void ShowPrincipalApprovalsView()
        {
            int margin = 20;
            int innerWidth = GetAvailableContentWidth() - (margin * 2);
            pnlContent.Controls.Clear();
            pnlContent.AutoScroll = true;

            pnlContent.Controls.Add(MakeLabel("✅  Principal Institutional Approvals & Policy Supervision", new Font("Segoe UI", 14F, FontStyle.Bold), darkNavy, new Point(margin, 14)));

            Panel card = new Panel { Location = new Point(margin, 54), Size = new Size(innerWidth, 540), BackColor = cardWhite };
            pnlContent.Controls.Add(card);

            DataGridView dgv = CreateStyledGrid(new Point(16, 56), new Size(innerWidth - 32, 466));
            card.Controls.Add(dgv);

            Action loadReqs = () => dgv.DataSource = GetDataTable("SELECT RequestID, RequestTitle AS [Request], DepartmentOrUnit AS [Department], RequestedBy, Details, RequestDate AS [Date], ApprovalStatus AS [Status] FROM InstitutionalRequests ORDER BY RequestID DESC");
            loadReqs();

            Button btnApprove = new Button { Text = "✅ Approve Selected", Location = new Point(16, 12), Size = new Size(175, 34), BackColor = darkEmerald, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnApprove.FlatAppearance.BorderSize = 0;
            btnApprove.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0) return;
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["RequestID"].Value);
                using (SqlConnection con = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand("UPDATE InstitutionalRequests SET ApprovalStatus = 'Approved', ApprovedBy = @by, ApprovedDate = GETDATE() WHERE RequestID = @id", con))
                {
                    cmd.Parameters.AddWithValue("@by", Session.FullName ?? "");
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                Session.LogAudit("APPROVE_REQUEST", "Principal", $"Approved RequestID {id}");
                loadReqs();
            };
            card.Controls.Add(btnApprove);

            Button btnReject = new Button { Text = "❌ Reject Selected", Location = new Point(202, 12), Size = new Size(175, 34), BackColor = crimson, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnReject.FlatAppearance.BorderSize = 0;
            btnReject.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0) return;
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["RequestID"].Value);
                using (SqlConnection con = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand("UPDATE InstitutionalRequests SET ApprovalStatus = 'Rejected', ApprovedBy = @by, ApprovedDate = GETDATE() WHERE RequestID = @id", con))
                {
                    cmd.Parameters.AddWithValue("@by", Session.FullName ?? "");
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                Session.LogAudit("REJECT_REQUEST", "Principal", $"Rejected RequestID {id}");
                loadReqs();
            };
            card.Controls.Add(btnReject);
        }

        private void ShowExamOfficerScheduleView()
        {
            int margin = 20;
            int innerWidth = GetAvailableContentWidth() - (margin * 2);
            pnlContent.Controls.Clear();
            pnlContent.AutoScroll = true;

            pnlContent.Controls.Add(MakeLabel("🗓️  Examination Schedules & Result Publication", new Font("Segoe UI", 14F, FontStyle.Bold), darkNavy, new Point(margin, 14)));

            Panel pnlForm = new Panel { Location = new Point(margin, 54), Size = new Size(340, 460), BackColor = cardWhite };
            pnlContent.Controls.Add(pnlForm);
            pnlForm.Controls.Add(MakeLabel("Schedule New Exam", new Font("Segoe UI", 11F, FontStyle.Bold), navy, new Point(16, 14)));

            ComboBox cmbCourse = new ComboBox { Location = new Point(16, 68), Width = 305, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCourse.DataSource = GetDataTable("SELECT CourseID, CourseCode + ' - ' + CourseName AS Title FROM Courses ORDER BY CourseCode");
            cmbCourse.DisplayMember = "Title";
            cmbCourse.ValueMember = "CourseID";

            ComboBox cmbType = new ComboBox { Location = new Point(16, 126), Width = 305, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new object[] { "Mid-Term Exam", "Final-Term Exam", "Practical Viva", "Quiz / Assessment" });
            cmbType.SelectedIndex = 1;

            DateTimePicker dtpExam = new DateTimePicker { Location = new Point(16, 184), Width = 305, Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddDays(10) };
            TextBox txtRoom = new TextBox { Location = new Point(16, 242), Width = 305, Text = "Exam Hall-A" };

            pnlForm.Controls.Add(MakeLabel("Select Course *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, 46)));
            pnlForm.Controls.Add(cmbCourse);
            pnlForm.Controls.Add(MakeLabel("Exam Type *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, 104)));
            pnlForm.Controls.Add(cmbType);
            pnlForm.Controls.Add(MakeLabel("Exam Date *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, 162)));
            pnlForm.Controls.Add(dtpExam);
            pnlForm.Controls.Add(MakeLabel("Examination Hall / Room *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, 220)));
            pnlForm.Controls.Add(txtRoom);

            Button btnAddExam = new Button { Text = "➕ SCHEDULE EXAM", Location = new Point(16, 290), Size = new Size(305, 40), BackColor = navy, ForeColor = Color.White, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnAddExam.FlatAppearance.BorderSize = 0;
            pnlForm.Controls.Add(btnAddExam);

            Panel card = new Panel { Location = new Point(margin + 356, 54), Size = new Size(innerWidth - 356, 540), BackColor = cardWhite };
            pnlContent.Controls.Add(card);

            DataGridView dgv = CreateStyledGrid(new Point(16, 56), new Size(innerWidth - 388, 466));
            card.Controls.Add(dgv);

            Action loadExams = () => dgv.DataSource = GetDataTable("SELECT es.ExamID, c.CourseCode AS [Code], c.CourseName AS [Course], es.ExamType, es.ExamDate, es.StartTime, es.RoomNo, es.ResultStatus FROM ExamSchedules es INNER JOIN Courses c ON es.CourseID = c.CourseID ORDER BY es.ExamDate");
            loadExams();

            btnAddExam.Click += (s, e) =>
            {
                if (cmbCourse.SelectedValue == null) return;
                using (SqlConnection con = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand("INSERT INTO ExamSchedules (CourseID, ExamType, ExamDate, StartTime, RoomNo, ResultStatus) VALUES (@cid, @t, @d, '09:00 AM', @r, 'Scheduled')", con))
                {
                    cmd.Parameters.AddWithValue("@cid", Convert.ToInt32(cmbCourse.SelectedValue));
                    cmd.Parameters.AddWithValue("@t", cmbType.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@d", dtpExam.Value.Date);
                    cmd.Parameters.AddWithValue("@r", txtRoom.Text.Trim());
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                loadExams();
            };

            Button btnPublish = new Button { Text = "🏆 Publish Result", Location = new Point(16, 12), Size = new Size(175, 34), BackColor = darkEmerald, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnPublish.FlatAppearance.BorderSize = 0;
            btnPublish.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0) return;
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["ExamID"].Value);
                using (SqlConnection con = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand("UPDATE ExamSchedules SET ResultStatus = 'Published' WHERE ExamID = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                Session.LogAudit("PUBLISH_RESULT", "Exam Officer", $"Published ExamID {id}");
                loadExams();
            };
            card.Controls.Add(btnPublish);

            Button btnDelExam = new Button { Text = "🗑️ Delete Schedule", Location = new Point(202, 12), Size = new Size(165, 34), BackColor = crimson, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnDelExam.FlatAppearance.BorderSize = 0;
            btnDelExam.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0) return;
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["ExamID"].Value);
                using (SqlConnection con = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand("DELETE FROM ExamSchedules WHERE ExamID = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                loadExams();
            };
            card.Controls.Add(btnDelExam);
        }

        private void ShowSecurityVisitorsView()
        {
            int margin = 20;
            int innerWidth = GetAvailableContentWidth() - (margin * 2);
            pnlContent.Controls.Clear();
            pnlContent.AutoScroll = true;

            pnlContent.Controls.Add(MakeLabel("🚧  Campus Gate Visitor Entry / Exit & Security Monitoring", new Font("Segoe UI", 14F, FontStyle.Bold), darkNavy, new Point(margin, 14)));

            Panel pnlForm = new Panel { Location = new Point(margin, 54), Size = new Size(340, 460), BackColor = cardWhite };
            pnlContent.Controls.Add(pnlForm);
            pnlForm.Controls.Add(MakeLabel("Register Visitor Entry", new Font("Segoe UI", 11F, FontStyle.Bold), navy, new Point(16, 14)));

            TextBox txtVName = new TextBox { Location = new Point(16, 68), Width = 305 };
            TextBox txtVCnic = new TextBox { Location = new Point(16, 126), Width = 305 };
            TextBox txtVPurp = new TextBox { Location = new Point(16, 184), Width = 305 };
            TextBox txtVMeet = new TextBox { Location = new Point(16, 242), Width = 305 };

            pnlForm.Controls.Add(MakeLabel("Visitor Name *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, 46)));
            pnlForm.Controls.Add(txtVName);
            pnlForm.Controls.Add(MakeLabel("CNIC *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, 104)));
            pnlForm.Controls.Add(txtVCnic);
            pnlForm.Controls.Add(MakeLabel("Purpose *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, 162)));
            pnlForm.Controls.Add(txtVPurp);
            pnlForm.Controls.Add(MakeLabel("Person / Office to Meet", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(16, 220)));
            pnlForm.Controls.Add(txtVMeet);

            Button btnAddVis = new Button { Text = "✅ ISSUE GATE PASS", Location = new Point(16, 290), Size = new Size(305, 40), BackColor = darkEmerald, ForeColor = Color.White, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnAddVis.FlatAppearance.BorderSize = 0;
            pnlForm.Controls.Add(btnAddVis);

            Panel pnlGrid = new Panel { Location = new Point(margin + 356, 54), Size = new Size(innerWidth - 356, 540), BackColor = cardWhite };
            pnlContent.Controls.Add(pnlGrid);
            DataGridView dgvVis = CreateStyledGrid(new Point(14, 56), new Size(innerWidth - 384, 466));
            pnlGrid.Controls.Add(dgvVis);

            Action loadVis = () => dgvVis.DataSource = GetDataTable("SELECT VisitorID, GatePassNo AS [Pass #], VisitorName, CNIC, Purpose, PersonToMeet, EntryTime, ExitTime, Status FROM Visitors ORDER BY VisitorID DESC");
            loadVis();

            btnAddVis.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtVName.Text) || string.IsNullOrWhiteSpace(txtVCnic.Text)) return;
                string passNo = "GP-" + DateTime.Now.ToString("HHmmss");
                using (SqlConnection con = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Visitors (GatePassNo, VisitorName, CNIC, Purpose, PersonToMeet, Status) VALUES (@p, @n, @c, @pur, @m, 'Inside Campus')", con))
                {
                    cmd.Parameters.AddWithValue("@p", passNo);
                    cmd.Parameters.AddWithValue("@n", txtVName.Text.Trim());
                    cmd.Parameters.AddWithValue("@c", txtVCnic.Text.Trim());
                    cmd.Parameters.AddWithValue("@pur", txtVPurp.Text.Trim());
                    cmd.Parameters.AddWithValue("@m", txtVMeet.Text.Trim());
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                txtVName.Clear(); txtVCnic.Clear(); txtVPurp.Clear(); txtVMeet.Clear();
                loadVis();
            };

            Button btnExit = new Button { Text = "🚪 Mark Selected Visitor Exit", Location = new Point(14, 12), Size = new Size(210, 34), BackColor = gold, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += (s, e) =>
            {
                if (dgvVis.SelectedRows.Count == 0) return;
                int id = Convert.ToInt32(dgvVis.SelectedRows[0].Cells["VisitorID"].Value);
                using (SqlConnection con = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand("UPDATE Visitors SET ExitTime = GETDATE(), Status = 'Exited' WHERE VisitorID = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                loadVis();
            };
            pnlGrid.Controls.Add(btnExit);
        }

        private void ShowReadOnlyReportView(string title, string sql)
        {
            int margin = 24;
            int innerWidth = GetAvailableContentWidth() - (margin * 2);
            pnlContent.Controls.Clear();
            pnlContent.AutoScroll = true;
            pnlContent.Controls.Add(MakeLabel(title, new Font("Segoe UI", 14F, FontStyle.Bold), darkNavy, new Point(margin, 20)));

            Panel card = new Panel { Location = new Point(margin, 64), Size = new Size(innerWidth, 540), BackColor = cardWhite };
            pnlContent.Controls.Add(card);

            DataGridView dgv = CreateStyledGrid(new Point(16, 16), new Size(innerWidth - 32, 505));
            card.Controls.Add(dgv);
            dgv.DataSource = GetDataTable(sql);
        }

        private void ShowFacultySubjectsView()
        {
            ShowReadOnlyReportView("📚  My Assigned Courses & Class Details",
                $@"SELECT c.CourseCode AS [Course Code], c.CourseName AS [Course Name],
                          c.CreditHours AS [Credit Hours], c.Semester, d.DepartmentName AS [Department],
                          COUNT(e.EnrollmentID) AS [Enrolled Students],
                          ISNULL(CAST(AVG(e.Marks) AS VARCHAR) + '%', 'No Marks Yet') AS [Class Average]
                   FROM Courses c
                   INNER JOIN Departments d ON c.DepartmentID = d.DepartmentID
                   LEFT JOIN Enrollments e ON c.CourseID = e.CourseID
                   WHERE c.TeacherID = {currentTeacherID}
                   GROUP BY c.CourseCode, c.CourseName, c.CreditHours, c.Semester, d.DepartmentName");
        }

        private void ShowFacultyStudentsView()
        {
            ShowReadOnlyReportView("👨‍🎓  Students Enrolled in My Courses",
                $@"SELECT s.RollNumber AS [Roll No], s.FullName AS [Student Name], s.Gender,
                          d.DepartmentName AS [Department], c.CourseCode AS [Course],
                          s.Phone AS [Contact], ISNULL(CAST(e.Marks AS VARCHAR), 'Pending') AS [Marks],
                          ISNULL(e.Grade, 'N/A') AS [Grade]
                   FROM Enrollments e
                   INNER JOIN Students s ON e.StudentID = s.StudentID
                   INNER JOIN Courses c ON e.CourseID = c.CourseID
                   INNER JOIN Departments d ON s.DepartmentID = d.DepartmentID
                   WHERE c.TeacherID = {currentTeacherID}
                   ORDER BY c.CourseCode, s.RollNumber");
        }

        private void ShowStudentScholarshipView()
        {
            int margin = 24;
            int innerWidth = GetAvailableContentWidth() - (margin * 2);
            pnlContent.Controls.Clear();
            pnlContent.AutoScroll = true;
            pnlContent.Controls.Add(MakeLabel("🎓  Merit Scholarships & Eligibility Status", new Font("Segoe UI", 14F, FontStyle.Bold), darkNavy, new Point(margin, 22)));

            double avg = GetScalarDouble($"SELECT ISNULL(AVG(CAST(Marks AS FLOAT)), 0) FROM Enrollments WHERE StudentID = {currentStudentID} AND Marks IS NOT NULL");
            string statusText = avg >= 85 ? "ELIGIBLE FOR 100% PLATINUM MERIT SCHOLARSHIP" :
                                avg >= 75 ? "ELIGIBLE FOR 50% GOLD MERIT SCHOLARSHIP" :
                                avg > 0 ? "ELIGIBLE FOR 25% KINSHIP / NEED-BASED CONCESSION" :
                                            "RESULT PENDING — SCHOLARSHIP WILL UPDATE AFTER EXAM MARKS";
            Color badgeColor = avg >= 75 ? darkEmerald : gold;

            Panel statusCard = new Panel { Location = new Point(margin, 68), Size = new Size(innerWidth, 115), BackColor = cardWhite };
            pnlContent.Controls.Add(statusCard);
            statusCard.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 6, BackColor = badgeColor });

            statusCard.Controls.Add(MakeLabel("YOUR LIVE SCHOLARSHIP ELIGIBILITY STATUS", new Font("Segoe UI", 9.5F, FontStyle.Bold), textMuted, new Point(24, 16)));
            statusCard.Controls.Add(MakeLabel(statusText, new Font("Segoe UI", 13.5F, FontStyle.Bold), badgeColor, new Point(24, 42)));
            statusCard.Controls.Add(MakeLabel($"Current Declared Exam Percentage: {avg:0.0}%   |   Session: 2026–2027", new Font("Segoe UI", 9.5F, FontStyle.Regular), textDark, new Point(24, 78)));

            Panel listCard = new Panel { Location = new Point(margin, 202), Size = new Size(innerWidth, 340), BackColor = cardWhite };
            pnlContent.Controls.Add(listCard);
            listCard.Controls.Add(MakeLabel("Available Campus Scholarship Schemes", new Font("Segoe UI", 11F, FontStyle.Bold), navy, new Point(18, 14)));

            DataGridView dgv = CreateStyledGrid(new Point(18, 48), new Size(innerWidth - 36, 270));
            listCard.Controls.Add(dgv);

            DataTable dt = new DataTable();
            dt.Columns.Add("Scholarship Title");
            dt.Columns.Add("Required Percentage");
            dt.Columns.Add("Fee Waiver / Benefit");
            dt.Columns.Add("Application Status");

            dt.Rows.Add("Platinum Merit Scholarship", "85% and Above", "100% Tuition Fee Waiver", avg >= 85 ? "Qualified ✅" : "Requires 85%+");
            dt.Rows.Add("Gold Excellence Scholarship", "75% to 84.9%", "50% Tuition Fee Waiver", (avg >= 75 && avg < 85) ? "Qualified ✅" : "Requires 75%+");
            dt.Rows.Add("Kinship & Alumni Concession", "60% and Above", "25% Tuition Fee Concession", avg >= 60 ? "Eligible ✅" : "Requires 60%+");
            dt.Rows.Add("Need-Based Financial Assistance", "Regular Attendance", "Up to 50% Financial Support", "Open for Application");
            dgv.DataSource = dt;
        }

        private void ShowStudentTimetableView()
        {
            ShowReadOnlyReportView("📅  My Courses & Teachers Directory",
                $@"SELECT c.CourseCode AS [Course Code], c.CourseName AS [Course Name],
                          t.FullName AS [Teacher Name], t.Designation,
                          t.Email AS [Teacher Email],
                          'Mon - Fri (08:30 AM - 01:30 PM)' AS [Schedule],
                          'Block A - Lecture Hall' AS [Room]
                   FROM Enrollments e
                   INNER JOIN Courses c ON e.CourseID = c.CourseID
                   INNER JOIN Teachers t ON c.TeacherID = t.TeacherID
                   WHERE e.StudentID = {currentStudentID}");
        }

        private DataGridView CreateStyledGrid(Point loc, Size size)
        {
            DataGridView dgv = new DataGridView
            {
                Location = loc,
                Size = size,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 36
            };
            dgv.RowTemplate.Height = 34;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = darkNavy;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.2F);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            return dgv;
        }

        private void PlayCampusVideo()
        {
            string videoPath = Path.Combine(Application.StartupPath, "CampusImages", "campus_tour.mp4");
            if (File.Exists(videoPath))
            {
                System.Diagnostics.Process.Start(videoPath);
            }
            else
            {
                MessageBox.Show("Campus Tour Video not found!\n\nPlace 'campus_tour.mp4' inside:\n" + Path.Combine(Application.StartupPath, "CampusImages"), "Punjab Group of Colleges");
            }
        }

        private void AddActionChip(Panel parent, string text, Color bgColor, ref int xPos, int btnW, int gap, EventHandler clickAction)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = bgColor,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(btnW, 34),
                Location = new Point(xPos, 10),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += clickAction;
            parent.Controls.Add(btn);
            xPos += btnW + gap;
        }

        private void StartTimers()
        {
            tmrLive = new System.Windows.Forms.Timer { Interval = 1000 };
            tmrLive.Tick += (s, e) =>
            {
                if (lblClock != null) lblClock.Text = DateTime.Now.ToString("dddd, dd MMM yyyy | hh:mm:ss tt");
                UpdateCountdownText();

                quoteSeconds++;
                if (quoteSeconds >= 12)
                {
                    quoteSeconds = 0;
                    quoteIndex = (quoteIndex + 1) % quotes.Length;
                    if (lblQuote != null) lblQuote.Text = quotes[quoteIndex];
                }
            };
            tmrLive.Start();
        }

        private void UpdateCountdownText()
        {
            if (lblCountdown == null) return;
            TimeSpan diff = nextSessionDate - DateTime.Now;
            if (diff.TotalSeconds > 0)
                lblCountdown.Text = $"⏳ Board Exams: {diff.Days}d {diff.Hours:D2}h {diff.Minutes:D2}m {diff.Seconds:D2}s";
            else
                lblCountdown.Text = "🎓 Annual Board Exams Live!";
        }

        private void TmrCountUp_Tick(object sender, EventArgs e)
        {
            animStep++;
            double ratio = Math.Min(1.0, (double)animStep / animTotalSteps);
            for (int i = 0; i < statLabels.Count; i++)
            {
                double current = statTargets[i] * ratio;
                statLabels[i].Text = statIsDecimal[i] ? current.ToString("0.0") : Math.Round(current).ToString("N0");
            }
            if (animStep >= animTotalSteps) tmrCountUp.Stop();
        }

        private int GetScalarInt(string sql)
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    object res = new SqlCommand(sql, con).ExecuteScalar();
                    return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 0;
                }
            }
            catch { return 0; }
        }

        private double GetScalarDouble(string sql)
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    object res = new SqlCommand(sql, con).ExecuteScalar();
                    return res != null && res != DBNull.Value ? Convert.ToDouble(res) : 0.0;
                }
            }
            catch { return 0.0; }
        }

        private DataTable GetDataTable(string sql)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    new SqlDataAdapter(sql, con).Fill(dt);
                }
            }
            catch { }
            return dt;
        }

        private Dictionary<string, int> GetChartData(string sql)
        {
            Dictionary<string, int> dict = new Dictionary<string, int>();
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    SqlDataReader dr = new SqlCommand(sql, con).ExecuteReader();
                    while (dr.Read())
                    {
                        string key = dr[0].ToString();
                        if (key.StartsWith("ICS") || key.StartsWith("Computer")) key = "ICS";
                        else if (key.Contains("Engineering") || key.StartsWith("Software")) key = "FSc Eng";
                        else if (key.Contains("Medical") || key.StartsWith("Artificial")) key = "FSc Med";
                        else if (key.StartsWith("I.Com") || key.StartsWith("BBA")) key = "I.Com";
                        else if (key.StartsWith("FA")) key = "FA";
                        else if (key.StartsWith("Teaching")) key = "Teaching";
                        else if (key.StartsWith("Administration")) key = "Admin Staff";
                        else if (key.StartsWith("Operations")) key = "Operations";
                        else if (key.Contains("Tuition")) key = "Tuition";
                        else if (key.Contains("Hostel")) key = "Hostel";
                        else if (key.Contains("Transport")) key = "Transport";
                        else if (key.Contains("Security")) key = "Security";
                        dict[key] = Convert.ToInt32(dr[1]);
                    }
                }
            }
            catch { }
            return dict;
        }

        private List<string> GetRecentActivities()
        {
            List<string> list = new List<string>();
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"SELECT TOP 5 s.FullName, c.CourseCode, e.Marks
                                   FROM Enrollments e INNER JOIN Students s ON e.StudentID = s.StudentID
                                   INNER JOIN Courses c ON e.CourseID = c.CourseID ORDER BY e.EnrollmentID DESC";
                    SqlDataReader dr = new SqlCommand(sql, con).ExecuteReader();
                    while (dr.Read())
                    {
                        string status = dr["Marks"] == DBNull.Value ? "Enrolled in" : $"Scored {dr["Marks"]}% in";
                        list.Add($"{dr["FullName"]} {status} {dr["CourseCode"]}");
                    }
                }
            }
            catch { }
            if (list.Count == 0) { list.Add("Punjab Group of Colleges Portal Active"); }
            return list;
        }

        private List<string> GetTopPerformers()
        {
            List<string> list = new List<string>();
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"SELECT TOP 5 s.FullName, c.CourseCode, e.Marks, e.Grade
                                   FROM Enrollments e INNER JOIN Students s ON e.StudentID = s.StudentID
                                   INNER JOIN Courses c ON e.CourseID = c.CourseID
                                   WHERE e.Marks IS NOT NULL ORDER BY e.Marks DESC";
                    SqlDataReader dr = new SqlCommand(sql, con).ExecuteReader();
                    while (dr.Read())
                    {
                        list.Add($"{dr["FullName"]} — {dr["Marks"]}% ({dr["Grade"]}) in {dr["CourseCode"]}");
                    }
                }
            }
            catch { }
            return list;
        }
    }

    public class HeroCoverPanel : Panel
    {
        private List<Image> slideImages = new List<Image>();
        private int currentIndex = 0;
        private System.Windows.Forms.Timer tmrSlideHold;

        private readonly string welcomeText = "Welcome to Smart Campus Management System";
        private System.Windows.Forms.Timer tmrAnim;
        private int animTick = 0;
        private bool showBanner = true;

        private const int delayBetweenLetters = 2;
        private const int letterAnimDuration = 12;
        private const int holdTicks = 112;
        private const int fadeOutTicks = 20;

        public HeroCoverPanel()
        {
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            ReloadSlides();

            tmrSlideHold = new System.Windows.Forms.Timer { Interval = 4500 };
            tmrSlideHold.Tick += (s, e) =>
            {
                if (slideImages.Count > 1)
                {
                    currentIndex = (currentIndex + 1) % slideImages.Count;
                    this.Invalidate();
                }
            };
            tmrSlideHold.Start();

            tmrAnim = new System.Windows.Forms.Timer { Interval = 40 };
            tmrAnim.Tick += (s, e) =>
            {
                animTick++;
                int totalAnimInTicks = (welcomeText.Length * delayBetweenLetters) + letterAnimDuration;
                int totalEndTicks = totalAnimInTicks + holdTicks + fadeOutTicks;

                if (animTick >= totalEndTicks)
                {
                    showBanner = false;
                    tmrAnim.Stop();
                }
                this.Invalidate();
            };
            tmrAnim.Start();
        }

        public void ReloadSlides()
        {
            foreach (var img in slideImages) img.Dispose();
            slideImages.Clear();
            currentIndex = 0;

            string folder = Path.Combine(Application.StartupPath, "CampusImages");
            if (Directory.Exists(folder))
            {
                string[] files = Directory.GetFiles(folder, "slide*.*");
                Array.Sort(files, (a, b) =>
                {
                    string numA = System.Text.RegularExpressions.Regex.Match(Path.GetFileNameWithoutExtension(a), @"\d+").Value;
                    string numB = System.Text.RegularExpressions.Regex.Match(Path.GetFileNameWithoutExtension(b), @"\d+").Value;
                    int n1 = string.IsNullOrEmpty(numA) ? 999 : int.Parse(numA);
                    int n2 = string.IsNullOrEmpty(numB) ? 999 : int.Parse(numB);
                    return n1.CompareTo(n2);
                });

                foreach (string f in files)
                {
                    string ext = Path.GetExtension(f).ToLower();
                    if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp")
                    {
                        try
                        {
                            using (var fs = new FileStream(f, FileMode.Open, FileAccess.Read))
                            {
                                slideImages.Add(Image.FromStream(fs));
                            }
                        }
                        catch { }
                    }
                }
            }
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            if (slideImages.Count > 0)
            {
                g.DrawImage(slideImages[currentIndex], new Rectangle(0, 0, this.Width, this.Height));

                int dotX = this.Width - (slideImages.Count * 24) - 25;
                int dotY = this.Height - 22;

                for (int i = 0; i < slideImages.Count; i++)
                {
                    if (i == currentIndex)
                    {
                        using (SolidBrush goldBrush = new SolidBrush(Color.FromArgb(251, 191, 36)))
                            g.FillRectangle(goldBrush, dotX + (i * 22) - 4, dotY + 1, 18, 8);
                    }
                    else
                    {
                        using (SolidBrush whiteBrush = new SolidBrush(Color.FromArgb(190, 255, 255, 255)))
                            g.FillEllipse(whiteBrush, dotX + (i * 22), dotY, 10, 10);
                    }
                }
            }
            else
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, Color.FromArgb(15, 23, 42), Color.FromArgb(6, 78, 59), 20F))
                    g.FillRectangle(brush, this.ClientRectangle);
            }

            if (showBanner)
            {
                int totalAnimInTicks = (welcomeText.Length * delayBetweenLetters) + letterAnimDuration;
                float masterOpacity = 1f;

                if (animTick > totalAnimInTicks + holdTicks)
                {
                    int fadeStep = animTick - (totalAnimInTicks + holdTicks);
                    masterOpacity = Math.Max(0f, 1f - (float)fadeStep / fadeOutTicks);
                }

                using (Font stylishFont = new Font("Georgia", 22F, FontStyle.Bold | FontStyle.Italic))
                {
                    StringFormat sfMeasure = new StringFormat(StringFormat.GenericTypographic);
                    sfMeasure.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;

                    float totalTextWidth = 0f;
                    float[] charWidths = new float[welcomeText.Length];
                    for (int i = 0; i < welcomeText.Length; i++)
                    {
                        string ch = welcomeText[i].ToString();
                        float cw = g.MeasureString(ch, stylishFont, 1000, sfMeasure).Width;
                        charWidths[i] = cw;
                        totalTextWidth += cw;
                    }

                    SizeF fullHeightSize = g.MeasureString("W", stylishFont, 1000, sfMeasure);
                    float pillW = totalTextWidth + 56f;
                    float pillH = fullHeightSize.Height + 20f;
                    float pillX = (this.Width - pillW) / 2f;
                    float pillY = 18f;

                    int bgAlpha = (int)(175 * masterOpacity);
                    int borderAlpha = (int)(255 * masterOpacity);

                    using (GraphicsPath path = CreateRoundedRect(new RectangleF(pillX, pillY, pillW, pillH), 26f))
                    using (SolidBrush pillBg = new SolidBrush(Color.FromArgb(bgAlpha, 15, 23, 42)))
                    using (Pen goldBorder = new Pen(Color.FromArgb(borderAlpha, 251, 191, 36), 2f))
                    {
                        g.FillPath(pillBg, path);
                        g.DrawPath(goldBorder, path);
                    }

                    float currentX = (this.Width - totalTextWidth) / 2f;
                    float baseTextY = pillY + 10f;

                    for (int i = 0; i < welcomeText.Length; i++)
                    {
                        string ch = welcomeText[i].ToString();
                        float cw = charWidths[i];

                        if (ch != " ")
                        {
                            int charStartTick = i * delayBetweenLetters;
                            float progress = Math.Min(1f, Math.Max(0f, (float)(animTick - charStartTick) / letterAnimDuration));

                            if (progress > 0f)
                            {
                                float ease = 1f - (float)Math.Pow(1f - progress, 3);
                                float yOffset = -34f * (1f - ease);
                                float alphaFloat = ease * masterOpacity;

                                int textAlpha = (int)(255 * alphaFloat);
                                int shadowAlpha = (int)(180 * alphaFloat);

                                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(shadowAlpha, 0, 0, 0)))
                                    g.DrawString(ch, stylishFont, shadowBrush, currentX + 2, baseTextY + yOffset + 2, sfMeasure);

                                using (LinearGradientBrush textGrad = new LinearGradientBrush(
                                    new RectangleF(currentX, baseTextY + yOffset, Math.Max(1f, cw + 4f), fullHeightSize.Height),
                                    Color.FromArgb(textAlpha, 255, 255, 255),
                                    Color.FromArgb(textAlpha, 254, 240, 138), 90f))
                                {
                                    g.DrawString(ch, stylishFont, textGrad, currentX, baseTextY + yOffset, sfMeasure);
                                }
                            }
                        }

                        currentX += cw;
                    }
                }
            }

            base.OnPaint(e);
        }

        private GraphicsPath CreateRoundedRect(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class LogoBoxPanel : Panel
    {
        private Image logoImg = null;
        public LogoBoxPanel()
        {
            this.DoubleBuffered = true;
            string path = Path.Combine(Application.StartupPath, "CampusImages", "logo.png");
            if (File.Exists(path)) { try { using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read)) { logoImg = Image.FromStream(fs); } } catch { } }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            if (logoImg != null) e.Graphics.DrawImage(logoImg, 0, 0, Width, Height);
            else
            {
                using (SolidBrush emeraldBg = new SolidBrush(Color.FromArgb(5, 150, 105))) e.Graphics.FillEllipse(emeraldBg, 2, 2, Width - 4, Height - 4);
                using (Pen goldBorder = new Pen(Color.FromArgb(251, 191, 36), 3)) e.Graphics.DrawEllipse(goldBorder, 2, 2, Width - 4, Height - 4);
                using (Font f = new Font("Segoe UI", 14F, FontStyle.Bold)) using (SolidBrush fg = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    e.Graphics.DrawString("PGC", f, fg, new RectangleF(0, 0, Width, Height), sf);
                }
            }
        }
    }

    public class MarqueePanel : Panel
    {
        public string MarqueeText { get; set; } = "PUNJAB GROUP OF COLLEGES (PGC)";
        private float textX = 900;
        private System.Windows.Forms.Timer tmrScroll;
        public MarqueePanel()
        {
            this.DoubleBuffered = true;
            tmrScroll = new System.Windows.Forms.Timer { Interval = 25 };
            tmrScroll.Tick += (s, e) =>
            {
                textX -= 2.2f;
                using (Graphics g = this.CreateGraphics())
                {
                    float width = g.MeasureString(MarqueeText, new Font("Segoe UI", 9.5F, FontStyle.Bold)).Width;
                    if (textX < -width) textX = this.Width;
                }
                this.Invalidate();
            };
            tmrScroll.Start();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Font f = new Font("Segoe UI", 9.5F, FontStyle.Bold)) using (SolidBrush brush = new SolidBrush(Color.FromArgb(251, 191, 36)))
                e.Graphics.DrawString(MarqueeText, f, brush, textX, 6);
        }
    }

    public class ChartPanel : Panel
    {
        public string ChartTitle { get; set; } = "Chart";
        public string ChartType { get; set; } = "Bar";
        public Dictionary<string, int> DataItems { get; set; } = new Dictionary<string, int>();
        private Color[] palette = new Color[] { Color.FromArgb(30, 58, 138), Color.FromArgb(16, 185, 129), Color.FromArgb(217, 119, 6), Color.FromArgb(14, 116, 144), Color.FromArgb(79, 70, 229) };
        public ChartPanel() { this.DoubleBuffered = true; }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Font titleFont = new Font("Segoe UI", 10.5F, FontStyle.Bold)) using (SolidBrush navyBrush = new SolidBrush(Color.FromArgb(15, 23, 42)))
                g.DrawString(ChartTitle, titleFont, navyBrush, 18, 14);
            if (DataItems == null || DataItems.Count == 0) return;
            if (ChartType == "Bar") DrawBarChart(g);
            else if (ChartType == "Donut") DrawDonutChart(g);
            else if (ChartType == "Line") DrawLineAreaGraph(g);
            else DrawHorizontalBarChart(g);
        }

        private void DrawBarChart(Graphics g)
        {
            int maxVal = 1;
            foreach (var v in DataItems.Values) if (v > maxVal) maxVal = v;
            int startX = 55, baseY = this.Height - 45, chartHeight = this.Height - 105, barWidth = 54, gap = 46, idx = 0;
            using (Pen gridPen = new Pen(Color.FromArgb(226, 232, 240), 1)) { g.DrawLine(gridPen, 30, baseY, this.Width - 30, baseY); g.DrawLine(gridPen, 30, baseY - chartHeight / 2, this.Width - 30, baseY - chartHeight / 2); }
            using (Font lblFont = new Font("Segoe UI", 9F, FontStyle.Bold)) using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(51, 65, 85)))
            {
                foreach (var kv in DataItems)
                {
                    int barH = Math.Max(10, (int)((double)kv.Value / maxVal * chartHeight));
                    int x = startX + idx * (barWidth + gap), y = baseY - barH;
                    using (SolidBrush b = new SolidBrush(palette[idx % palette.Length])) g.FillRectangle(b, x, y, barWidth, barH);
                    g.DrawString(kv.Value.ToString(), lblFont, textBrush, x + 16, y - 22);
                    g.DrawString(kv.Key, lblFont, textBrush, x + 6, baseY + 8);
                    idx++;
                }
            }
        }

        private void DrawDonutChart(Graphics g)
        {
            int total = 0;
            foreach (var v in DataItems.Values) total += v;
            if (total == 0) return;
            Rectangle pieRect = new Rectangle(55, 62, 165, 165);
            float startAngle = 0f; int idx = 0, legendY = 95;
            using (Font legFont = new Font("Segoe UI", 10F, FontStyle.Bold)) using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(51, 65, 85)))
            {
                foreach (var kv in DataItems)
                {
                    float sweep = (float)kv.Value / total * 360f;
                    Color c = palette[idx % palette.Length];
                    using (SolidBrush b = new SolidBrush(c)) { g.FillPie(b, pieRect, startAngle, sweep); g.FillRectangle(b, 260, legendY + 4, 14, 14); }
                    g.DrawString($"{kv.Key}: {kv.Value}", legFont, textBrush, 282, legendY);
                    startAngle += sweep; legendY += 36; idx++;
                }
            }
            using (SolidBrush hole = new SolidBrush(Color.White)) g.FillEllipse(hole, 97, 104, 81, 81);
            using (Font centerFont = new Font("Segoe UI", 10F, FontStyle.Bold)) using (SolidBrush navyBrush = new SolidBrush(Color.FromArgb(15, 23, 42)))
                g.DrawString($"Total\n  {total}", centerFont, navyBrush, 117, 125);
        }

        private void DrawLineAreaGraph(Graphics g)
        {
            int startX = 45, baseY = this.Height - 45, chartHeight = this.Height - 105;
            int stepX = DataItems.Count > 1 ? (this.Width - 100) / (DataItems.Count - 1) : 60;
            List<Point> pts = new List<Point>(); List<string> labels = new List<string>(); List<int> vals = new List<int>();
            int idx = 0;
            foreach (var kv in DataItems)
            {
                int val = Math.Min(100, Math.Max(0, kv.Value));
                pts.Add(new Point(startX + idx * stepX, baseY - (int)((double)val / 100.0 * chartHeight)));
                labels.Add(kv.Key); vals.Add(val); idx++;
            }
            using (Pen gridPen = new Pen(Color.FromArgb(226, 232, 240), 1)) { g.DrawLine(gridPen, 30, baseY, this.Width - 30, baseY); g.DrawLine(gridPen, 30, baseY - chartHeight / 2, this.Width - 30, baseY - chartHeight / 2); }
            if (pts.Count >= 2)
            {
                List<Point> polyPts = new List<Point>(pts) { new Point(pts[pts.Count - 1].X, baseY), new Point(pts[0].X, baseY) };
                using (SolidBrush areaBrush = new SolidBrush(Color.FromArgb(45, 16, 185, 129))) g.FillPolygon(areaBrush, polyPts.ToArray());
                using (Pen linePen = new Pen(Color.FromArgb(16, 185, 129), 3)) g.DrawLines(linePen, pts.ToArray());
            }
            using (Font lblFont = new Font("Segoe UI", 8.5F, FontStyle.Bold)) using (SolidBrush dotBrush = new SolidBrush(Color.FromArgb(217, 119, 6))) using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(51, 65, 85)))
            {
                for (int i = 0; i < pts.Count; i++)
                {
                    g.FillEllipse(dotBrush, pts[i].X - 5, pts[i].Y - 5, 10, 10);
                    g.DrawString(vals[i] + "%", lblFont, textBrush, pts[i].X - 14, pts[i].Y - 22);
                    g.DrawString(labels[i], lblFont, textBrush, pts[i].X - 20, baseY + 8);
                }
            }
        }

        private void DrawHorizontalBarChart(Graphics g)
        {
            int maxVal = 1;
            foreach (var v in DataItems.Values) if (v > maxVal) maxVal = v;
            int startX = 115, maxBarW = this.Width - 175, y = 58, idx = 0;
            using (Font lblFont = new Font("Segoe UI", 9F, FontStyle.Bold)) using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(51, 65, 85))) using (SolidBrush trackBrush = new SolidBrush(Color.FromArgb(241, 245, 249)))
            {
                foreach (var kv in DataItems)
                {
                    g.DrawString(kv.Key, lblFont, textBrush, 22, y + 3);
                    g.FillRectangle(trackBrush, startX, y, maxBarW, 22);
                    int barW = Math.Max(12, (int)((double)kv.Value / maxVal * maxBarW));
                    using (SolidBrush b = new SolidBrush(palette[idx % palette.Length])) g.FillRectangle(b, startX, y, barW, 22);
                    g.DrawString(kv.Value + " Records", lblFont, textBrush, startX + barW + 8, y + 3);
                    y += 38; idx++;
                }
            }
        }
    }
}