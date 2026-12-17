using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCampusManagementSystem
{
    public partial class ucEnrollments : UserControl
    {
        // Luxury Royal Palette (Royal Navy, Emerald Green & Gold - Zero Red)
        private readonly Color darkNavy = Color.FromArgb(15, 23, 42);
        private readonly Color navy = Color.FromArgb(30, 58, 138);
        private readonly Color emerald = Color.FromArgb(16, 185, 129);
        private readonly Color darkEmerald = Color.FromArgb(5, 150, 105);
        private readonly Color gold = Color.FromArgb(217, 119, 6);
        private readonly Color bgLight = Color.FromArgb(244, 247, 250);
        private readonly Color cardWhite = Color.White;
        private readonly Color textDark = Color.FromArgb(15, 23, 42);

        // Role Context
        private string userRole = "Admin";
        private int currentTeacherID = 0;
        private int currentStudentID = 0;

        // Form Controls
        private Panel pnlForm;
        private ComboBox cmbStudent;
        private ComboBox cmbCourse;
        private DateTimePicker dtpEnrollDate;
        private TextBox txtMarks;
        private TextBox txtGrade;

        // Search & Filter Controls
        private TextBox txtSearch;
        private ComboBox cmbFilterCourse;

        // Action Buttons
        private Button btnEnroll;
        private Button btnSaveMarks;
        private Button btnDelete;
        private Button btnClear;

        // Grid & Status
        private DataGridView dgvEnrollments;
        private Label lblCount;
        private Label lblSummary;
        private int selectedEnrollmentID = 0;

        public ucEnrollments()
        {
            userRole = string.IsNullOrEmpty(Session.Role) ? "Admin" : Session.Role;
            LoadRoleIDs();
            SetupUI();
            LoadDropdowns();
            LoadEnrollmentsData();
        }

        private void LoadRoleIDs()
        {
            try
            {
                if (string.IsNullOrEmpty(Session.FullName)) return;
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT ISNULL(TeacherID, 0), ISNULL(StudentID, 0) FROM Users WHERE FullName = @fname", con);
                    cmd.Parameters.AddWithValue("@fname", Session.FullName);
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        currentTeacherID = Convert.ToInt32(dr[0]);
                        currentStudentID = Convert.ToInt32(dr[1]);
                    }
                }
            }
            catch { }
        }

        private Label MakeLabel(string text, Font font, Color color, Point loc)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = font;
            lbl.ForeColor = color;
            lbl.Location = loc;
            lbl.AutoSize = true;
            return lbl;
        }

        private void SetupUI()
        {
            this.BackColor = bgLight;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.Padding = new Padding(20);

            // =================================================================
            // TOP HEADER BANNER
            // =================================================================
            Panel pnlHeader = new Panel
            {
                Location = new Point(22, 16),
                Size = new Size(1055, 54),
                BackColor = cardWhite,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(pnlHeader);

            Panel emeraldBar = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = emerald };
            pnlHeader.Controls.Add(emeraldBar);

            string title = userRole == "Admin" ? "📝  Subject Enrollments & Exam Marks Management" :
                           userRole == "Teacher" ? "📝  Lecturer Marks Entry & Grade Portal" :
                           "📊  My Official College Result Card & Transcript";

            pnlHeader.Controls.Add(MakeLabel(title, new Font("Segoe UI", 13F, FontStyle.Bold), darkNavy, new Point(18, 13)));

            lblCount = MakeLabel("Total Records: 0", new Font("Segoe UI", 9.5F, FontStyle.Bold), darkEmerald, new Point(900, 17));
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlHeader.Controls.Add(lblCount);

            // =================================================================
            // LEFT CARD: ENROLLMENT & MARKS FORM (HIDDEN FOR STUDENT ROLE)
            // =================================================================
            int rightStartX = 22;
            int rightWidth = 1055;

            if (userRole != "Student")
            {
                rightStartX = 384;
                rightWidth = 693;

                pnlForm = new Panel
                {
                    Location = new Point(22, 84),
                    Size = new Size(345, 520),
                    BackColor = cardWhite
                };
                this.Controls.Add(pnlForm);

                Panel formTopLine = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = navy };
                pnlForm.Controls.Add(formTopLine);

                string formHeading = userRole == "Admin" ? "Enrollment & Marks Form" : "Enter Student Exam Marks";
                pnlForm.Controls.Add(MakeLabel(formHeading, new Font("Segoe UI", 11F, FontStyle.Bold), navy, new Point(18, 16)));

                int y = 52;
                // Student Dropdown
                pnlForm.Controls.Add(MakeLabel("Select Student *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
                cmbStudent = new ComboBox { Location = new Point(18, y + 22), Size = new Size(308, 26), DropDownStyle = ComboBoxStyle.DropDownList };
                pnlForm.Controls.Add(cmbStudent);
                y += 58;

                // Subject Dropdown
                pnlForm.Controls.Add(MakeLabel("Select Subject *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
                cmbCourse = new ComboBox { Location = new Point(18, y + 22), Size = new Size(308, 26), DropDownStyle = ComboBoxStyle.DropDownList };
                pnlForm.Controls.Add(cmbCourse);
                y += 58;

                // Enrollment Date
                pnlForm.Controls.Add(MakeLabel("Enrollment Date *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
                dtpEnrollDate = new DateTimePicker { Location = new Point(18, y + 22), Size = new Size(308, 26), Format = DateTimePickerFormat.Short };
                pnlForm.Controls.Add(dtpEnrollDate);
                y += 58;

                // Marks (0-100) & Auto-Calculated Grade
                pnlForm.Controls.Add(MakeLabel("Marks (0 - 100)", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
                txtMarks = new TextBox { Location = new Point(18, y + 22), Size = new Size(148, 26) };
                txtMarks.TextChanged += TxtMarks_TextChanged;
                pnlForm.Controls.Add(txtMarks);

                pnlForm.Controls.Add(MakeLabel("Auto Grade", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(178, y)));
                txtGrade = new TextBox { Location = new Point(178, y + 22), Size = new Size(148, 26), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
                pnlForm.Controls.Add(txtGrade);
                y += 66;

                // Buttons
                btnEnroll = CreateActionButton("➕ Enroll Student", darkEmerald, new Point(18, y), new Size(148, 38));
                btnEnroll.Click += BtnEnroll_Click;
                pnlForm.Controls.Add(btnEnroll);

                btnSaveMarks = CreateActionButton("✏️ Save Marks", navy, new Point(178, y), new Size(148, 38));
                btnSaveMarks.Enabled = false;
                btnSaveMarks.Click += BtnSaveMarks_Click;
                pnlForm.Controls.Add(btnSaveMarks);
                y += 48;

                btnDelete = CreateActionButton("🗑️ Remove", gold, new Point(18, y), new Size(148, 38));
                btnDelete.Enabled = false;
                btnDelete.Click += BtnDelete_Click;
                pnlForm.Controls.Add(btnDelete);

                btnClear = CreateActionButton("🔄 Clear Form", Color.FromArgb(71, 85, 105), new Point(178, y), new Size(148, 38));
                btnClear.Click += (s, e) => ClearForm();
                pnlForm.Controls.Add(btnClear);

                // Teacher Role Restrictions: Can only update marks, not enroll/delete
                if (userRole == "Teacher")
                {
                    cmbStudent.Enabled = false;
                    cmbCourse.Enabled = false;
                    dtpEnrollDate.Enabled = false;
                    btnEnroll.Visible = false;
                    btnDelete.Visible = false;
                    btnSaveMarks.Location = new Point(18, y - 48);
                    btnSaveMarks.Size = new Size(308, 40);
                }
            }

            // =================================================================
            // RIGHT CARD: MULTI-TABLE JOIN REPORT + SEARCH + FILTER
            // =================================================================
            Panel pnlRight = new Panel
            {
                Location = new Point(rightStartX, 84),
                Size = new Size(rightWidth, 520),
                BackColor = cardWhite,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(pnlRight);

            Panel rightTopLine = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = emerald };
            pnlRight.Controls.Add(rightTopLine);

            // Search Box
            pnlRight.Controls.Add(MakeLabel("🔍 Search (Roll No / Student Name / Subject):", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, 16)));
            txtSearch = new TextBox { Location = new Point(18, 38), Size = new Size(340, 26) };
            txtSearch.TextChanged += (s, e) => LoadEnrollmentsData();
            pnlRight.Controls.Add(txtSearch);

            // Subject Filter
            pnlRight.Controls.Add(MakeLabel("📚 Filter by Subject:", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(378, 16)));
            cmbFilterCourse = new ComboBox { Location = new Point(378, 38), Size = new Size(295, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFilterCourse.SelectedIndexChanged += (s, e) => LoadEnrollmentsData();
            pnlRight.Controls.Add(cmbFilterCourse);

            // DataGridView
            dgvEnrollments = new DataGridView
            {
                Location = new Point(18, 78),
                Size = new Size(rightWidth - 38, 392),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 36,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            dgvEnrollments.RowTemplate.Height = 32;
            dgvEnrollments.ColumnHeadersDefaultCellStyle.BackColor = darkNavy;
            dgvEnrollments.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEnrollments.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvEnrollments.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvEnrollments.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvEnrollments.CellClick += DgvEnrollments_CellClick;
            pnlRight.Controls.Add(dgvEnrollments);

            // Bottom GPA / Average Summary Strip
            lblSummary = MakeLabel("Overall Average: --", new Font("Segoe UI", 9.5F, FontStyle.Bold), navy, new Point(18, 482));
            pnlRight.Controls.Add(lblSummary);
        }

        private Button CreateActionButton(string text, Color bg, Point loc, Size size)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = bg,
                FlatStyle = FlatStyle.Flat,
                Location = loc,
                Size = size,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // =====================================================================
        // AUTO-CALCULATE GRADE FROM MARKS (85+ A+, 75+ A, 65+ B, 55+ C, 50+ D)
        // =====================================================================
        private void TxtMarks_TextChanged(object sender, EventArgs e)
        {
            string raw = txtMarks.Text.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                txtGrade.Text = "";
                return;
            }

            if (int.TryParse(raw, out int m) && m >= 0 && m <= 100)
            {
                if (m >= 85) txtGrade.Text = "A+";
                else if (m >= 75) txtGrade.Text = "A";
                else if (m >= 65) txtGrade.Text = "B";
                else if (m >= 55) txtGrade.Text = "C";
                else if (m >= 50) txtGrade.Text = "D";
                else txtGrade.Text = "F";
            }
            else
            {
                txtGrade.Text = "Invalid";
            }
        }

        // =====================================================================
        // LOAD DROPDOWNS
        // =====================================================================
        private void LoadDropdowns()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    if (userRole != "Student")
                    {
                        SqlDataAdapter daStu = new SqlDataAdapter("SELECT StudentID, RollNumber + ' - ' + FullName AS DisplayName FROM Students ORDER BY RollNumber", con);
                        DataTable dtStu = new DataTable();
                        daStu.Fill(dtStu);
                        cmbStudent.DataSource = dtStu;
                        cmbStudent.DisplayMember = "DisplayName";
                        cmbStudent.ValueMember = "StudentID";
                    }

                    string courseSql = userRole == "Teacher"
                        ? $"SELECT CourseID, CourseCode + ' - ' + CourseName AS DisplayCourse FROM Courses WHERE TeacherID = {currentTeacherID} ORDER BY CourseCode"
                        : "SELECT CourseID, CourseCode + ' - ' + CourseName AS DisplayCourse FROM Courses ORDER BY CourseCode";

                    SqlDataAdapter daCourse = new SqlDataAdapter(courseSql, con);
                    DataTable dtCourse = new DataTable();
                    daCourse.Fill(dtCourse);

                    if (userRole != "Student")
                    {
                        cmbCourse.DataSource = dtCourse;
                        cmbCourse.DisplayMember = "DisplayCourse";
                        cmbCourse.ValueMember = "CourseID";
                    }

                    DataTable dtFilter = dtCourse.Copy();
                    DataRow allRow = dtFilter.NewRow();
                    allRow["CourseID"] = 0;
                    allRow["DisplayCourse"] = "All College Subjects";
                    dtFilter.Rows.InsertAt(allRow, 0);

                    cmbFilterCourse.DataSource = dtFilter;
                    cmbFilterCourse.DisplayMember = "DisplayCourse";
                    cmbFilterCourse.ValueMember = "CourseID";
                    cmbFilterCourse.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load dropdown lists: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // 4-TABLE INNER JOIN REPORT (ENROLLMENTS + STUDENTS + COURSES + TEACHERS)
        // =====================================================================
        private void LoadEnrollmentsData()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    string sql = @"SELECT e.EnrollmentID AS [ID],
                                          s.RollNumber AS [Roll No],
                                          s.FullName AS [Student Name],
                                          c.CourseCode AS [Code],
                                          c.CourseName AS [Subject],
                                          t.FullName AS [Lecturer],
                                          e.EnrollmentDate AS [Enrolled On],
                                          e.Marks,
                                          ISNULL(e.Grade, 'Pending') AS [Grade],
                                          e.StudentID, e.CourseID
                                   FROM Enrollments e
                                   INNER JOIN Students s ON e.StudentID = s.StudentID
                                   INNER JOIN Courses c  ON e.CourseID  = c.CourseID
                                   INNER JOIN Teachers t ON c.TeacherID = t.TeacherID
                                   WHERE (s.RollNumber LIKE @search OR s.FullName LIKE @search OR c.CourseCode LIKE @search OR c.CourseName LIKE @search)";

                    if (userRole == "Teacher")
                    {
                        sql += $" AND c.TeacherID = {currentTeacherID}";
                    }
                    else if (userRole == "Student")
                    {
                        sql += $" AND e.StudentID = {currentStudentID}";
                    }

                    int filterCourseID = 0;
                    if (cmbFilterCourse.SelectedValue != null && int.TryParse(cmbFilterCourse.SelectedValue.ToString(), out filterCourseID) && filterCourseID > 0)
                    {
                        sql += " AND e.CourseID = @courseId";
                    }

                    sql += " ORDER BY e.EnrollmentID DESC";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");
                    if (filterCourseID > 0)
                    {
                        cmd.Parameters.AddWithValue("@courseId", filterCourseID);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvEnrollments.DataSource = dt;
                    if (dgvEnrollments.Columns.Contains("StudentID")) dgvEnrollments.Columns["StudentID"].Visible = false;
                    if (dgvEnrollments.Columns.Contains("CourseID")) dgvEnrollments.Columns["CourseID"].Visible = false;
                    if (dgvEnrollments.Columns.Contains("ID")) dgvEnrollments.Columns["ID"].Width = 42;

                    lblCount.Text = $"Total Records: {dt.Rows.Count}";

                    // Calculate Average Marks Summary
                    double totalMarks = 0;
                    int gradedCount = 0;
                    foreach (DataRow r in dt.Rows)
                    {
                        if (r["Marks"] != DBNull.Value)
                        {
                            totalMarks += Convert.ToDouble(r["Marks"]);
                            gradedCount++;
                        }
                    }

                    if (gradedCount > 0)
                    {
                        double avg = totalMarks / gradedCount;
                        lblSummary.Text = $"Declared Results: {gradedCount} of {dt.Rows.Count}   |   Overall Average Percentage: {avg:0.0}%";
                    }
                    else
                    {
                        lblSummary.Text = "Declared Results: 0 (All results pending)";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load enrollment records: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // VALIDATE MARKS (NULL OR 0-100)
        // =====================================================================
        private bool ValidateMarks(out object marksParam, out object gradeParam)
        {
            marksParam = DBNull.Value;
            gradeParam = DBNull.Value;

            string raw = txtMarks.Text.Trim();
            if (string.IsNullOrEmpty(raw)) return true;

            if (!int.TryParse(raw, out int m) || m < 0 || m > 100)
            {
                MessageBox.Show("Marks must be a valid number between 0 and 100 (or left blank).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMarks.Focus();
                return false;
            }

            marksParam = m;
            gradeParam = txtGrade.Text;
            return true;
        }

        // =====================================================================
        // INSERT (ENROLL STUDENT IN SUBJECT)
        // =====================================================================
        private void BtnEnroll_Click(object sender, EventArgs e)
        {
            if (cmbStudent.SelectedValue == null || cmbCourse.SelectedValue == null)
            {
                MessageBox.Show("Please select both a Student and a Subject.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateMarks(out object marksParam, out object gradeParam)) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"INSERT INTO Enrollments (StudentID, CourseID, EnrollmentDate, Marks, Grade)
                                   VALUES (@stuId, @courseId, @edate, @marks, @grade)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@stuId", Convert.ToInt32(cmbStudent.SelectedValue));
                    cmd.Parameters.AddWithValue("@courseId", Convert.ToInt32(cmbCourse.SelectedValue));
                    cmd.Parameters.AddWithValue("@edate", dtpEnrollDate.Value.Date);
                    cmd.Parameters.AddWithValue("@marks", marksParam);
                    cmd.Parameters.AddWithValue("@grade", gradeParam);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Student enrolled in subject successfully!", "Enrollment Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadEnrollmentsData();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("This student is already enrolled in the selected subject.", "Duplicate Enrollment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // UPDATE MARKS & GRADE
        // =====================================================================
        private void BtnSaveMarks_Click(object sender, EventArgs e)
        {
            if (selectedEnrollmentID == 0)
            {
                MessageBox.Show("Please select a student record from the table first.", "Select Record", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateMarks(out object marksParam, out object gradeParam)) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"UPDATE Enrollments 
                                   SET Marks = @marks, Grade = @grade, EnrollmentDate = @edate
                                   WHERE EnrollmentID = @id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@marks", marksParam);
                    cmd.Parameters.AddWithValue("@grade", gradeParam);
                    cmd.Parameters.AddWithValue("@edate", dtpEnrollDate.Value.Date);
                    cmd.Parameters.AddWithValue("@id", selectedEnrollmentID);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Exam marks and grade saved successfully!", "Marks Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadEnrollmentsData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // DELETE ENROLLMENT
        // =====================================================================
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedEnrollmentID == 0) return;

            DialogResult confirm = MessageBox.Show("Are you sure you want to remove this subject enrollment?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Enrollments WHERE EnrollmentID = @id", con);
                    cmd.Parameters.AddWithValue("@id", selectedEnrollmentID);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Enrollment record deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadEnrollmentsData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // ROW CLICK TO POPULATE FORM
        // =====================================================================
        private void DgvEnrollments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || userRole == "Student") return;

            DataGridViewRow row = dgvEnrollments.Rows[e.RowIndex];
            selectedEnrollmentID = Convert.ToInt32(row.Cells["ID"].Value);
            cmbStudent.SelectedValue = Convert.ToInt32(row.Cells["StudentID"].Value);
            cmbCourse.SelectedValue = Convert.ToInt32(row.Cells["CourseID"].Value);
            dtpEnrollDate.Value = Convert.ToDateTime(row.Cells["Enrolled On"].Value);

            txtMarks.Text = row.Cells["Marks"].Value == DBNull.Value ? "" : row.Cells["Marks"].Value.ToString();

            btnEnroll.Enabled = false;
            btnSaveMarks.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void ClearForm()
        {
            selectedEnrollmentID = 0;
            txtMarks.Clear();
            txtGrade.Clear();
            dtpEnrollDate.Value = DateTime.Today;
            if (cmbStudent != null && cmbStudent.Items.Count > 0) cmbStudent.SelectedIndex = 0;
            if (cmbCourse != null && cmbCourse.Items.Count > 0) cmbCourse.SelectedIndex = 0;

            if (btnEnroll != null) btnEnroll.Enabled = true;
            if (btnSaveMarks != null) btnSaveMarks.Enabled = false;
            if (btnDelete != null) btnDelete.Enabled = false;
        }
    }
}