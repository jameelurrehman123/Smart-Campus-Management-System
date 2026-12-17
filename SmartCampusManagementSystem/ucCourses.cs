using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCampusManagementSystem
{
    public partial class ucCourses : UserControl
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

        // Input Controls
        private TextBox txtCourseCode;
        private TextBox txtCourseName;
        private ComboBox cmbCreditHours;
        private ComboBox cmbSemester;
        private ComboBox cmbDepartment;
        private ComboBox cmbTeacher;

        // Search & Filter Controls
        private TextBox txtSearch;
        private ComboBox cmbFilterDept;

        // Action Buttons
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        // Grid & Status
        private DataGridView dgvCourses;
        private Label lblCount;
        private int selectedCourseID = 0;

        public ucCourses()
        {
            SetupUI();
            LoadDropdowns();
            LoadCoursesData();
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

            pnlHeader.Controls.Add(MakeLabel("📚  College Subjects & Curriculum Management (Part-I & Part-II)", new Font("Segoe UI", 13F, FontStyle.Bold), darkNavy, new Point(18, 13)));

            lblCount = MakeLabel("Total Subjects: 0", new Font("Segoe UI", 9.5F, FontStyle.Bold), darkEmerald, new Point(900, 17));
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlHeader.Controls.Add(lblCount);

            // =================================================================
            // LEFT CARD: SUBJECT INPUT FORM (ADD / UPDATE / DELETE)
            // =================================================================
            Panel pnlForm = new Panel
            {
                Location = new Point(22, 84),
                Size = new Size(345, 520),
                BackColor = cardWhite
            };
            this.Controls.Add(pnlForm);

            Panel formTopLine = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = navy };
            pnlForm.Controls.Add(formTopLine);

            pnlForm.Controls.Add(MakeLabel("Subject Details Form", new Font("Segoe UI", 11F, FontStyle.Bold), navy, new Point(18, 16)));

            int y = 52;
            // Subject Code & Credit Hours Row
            pnlForm.Controls.Add(MakeLabel("Subject Code * (e.g. CSC-101)", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
            txtCourseCode = new TextBox { Location = new Point(18, y + 22), Size = new Size(185, 26) };
            pnlForm.Controls.Add(txtCourseCode);

            pnlForm.Controls.Add(MakeLabel("Credit Hrs *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(214, y)));
            cmbCreditHours = new ComboBox { Location = new Point(214, y + 22), Size = new Size(112, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCreditHours.Items.AddRange(new object[] { 1, 2, 3, 4 });
            cmbCreditHours.SelectedIndex = 3; // Default 4
            pnlForm.Controls.Add(cmbCreditHours);
            y += 58;

            // Subject Name
            pnlForm.Controls.Add(MakeLabel("Subject Title *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
            txtCourseName = new TextBox { Location = new Point(18, y + 22), Size = new Size(308, 26) };
            pnlForm.Controls.Add(txtCourseName);
            y += 58;

            // Class Year (1 = 1st Year, 2 = 2nd Year)
            pnlForm.Controls.Add(MakeLabel("Class / Part *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
            cmbSemester = new ComboBox { Location = new Point(18, y + 22), Size = new Size(308, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSemester.Items.Add("1st Year (Part-I)");
            cmbSemester.Items.Add("2nd Year (Part-II)");
            cmbSemester.SelectedIndex = 0;
            pnlForm.Controls.Add(cmbSemester);
            y += 58;

            // Academic Program
            pnlForm.Controls.Add(MakeLabel("Academic Program *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
            cmbDepartment = new ComboBox { Location = new Point(18, y + 22), Size = new Size(308, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            pnlForm.Controls.Add(cmbDepartment);
            y += 58;

            // Assigned Lecturer
            pnlForm.Controls.Add(MakeLabel("Assigned Lecturer *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
            cmbTeacher = new ComboBox { Location = new Point(18, y + 22), Size = new Size(308, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            pnlForm.Controls.Add(cmbTeacher);
            y += 66;

            // CRUD Buttons (Emerald, Navy, Gold & Slate - Zero Red)
            btnAdd = CreateActionButton("➕ Add Subject", darkEmerald, new Point(18, y), new Size(148, 38));
            btnAdd.Click += BtnAdd_Click;
            pnlForm.Controls.Add(btnAdd);

            btnUpdate = CreateActionButton("✏️ Update", navy, new Point(178, y), new Size(148, 38));
            btnUpdate.Enabled = false;
            btnUpdate.Click += BtnUpdate_Click;
            pnlForm.Controls.Add(btnUpdate);
            y += 48;

            btnDelete = CreateActionButton("🗑️ Delete", gold, new Point(18, y), new Size(148, 38));
            btnDelete.Enabled = false;
            btnDelete.Click += BtnDelete_Click;
            pnlForm.Controls.Add(btnDelete);

            btnClear = CreateActionButton("🔄 Clear Form", Color.FromArgb(71, 85, 105), new Point(178, y), new Size(148, 38));
            btnClear.Click += (s, e) => ClearForm();
            pnlForm.Controls.Add(btnClear);

            // =================================================================
            // RIGHT CARD: SEARCH (LIKE) + FILTER (WHERE) + DOUBLE JOIN GRID
            // =================================================================
            Panel pnlRight = new Panel
            {
                Location = new Point(384, 84),
                Size = new Size(693, 520),
                BackColor = cardWhite,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(pnlRight);

            Panel rightTopLine = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = emerald };
            pnlRight.Controls.Add(rightTopLine);

            // Search Box
            pnlRight.Controls.Add(MakeLabel("🔍 Search Subject (Code / Title / Lecturer):", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, 16)));
            txtSearch = new TextBox { Location = new Point(18, 38), Size = new Size(340, 26) };
            txtSearch.TextChanged += (s, e) => LoadCoursesData();
            pnlRight.Controls.Add(txtSearch);

            // Filter Dropdown
            pnlRight.Controls.Add(MakeLabel("🏛️ Filter by Program:", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(378, 16)));
            cmbFilterDept = new ComboBox { Location = new Point(378, 38), Size = new Size(295, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFilterDept.SelectedIndexChanged += (s, e) => LoadCoursesData();
            pnlRight.Controls.Add(cmbFilterDept);

            // DataGridView
            dgvCourses = new DataGridView
            {
                Location = new Point(18, 78),
                Size = new Size(655, 422),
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
            dgvCourses.RowTemplate.Height = 32;
            dgvCourses.ColumnHeadersDefaultCellStyle.BackColor = darkNavy;
            dgvCourses.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCourses.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvCourses.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvCourses.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvCourses.CellClick += DgvCourses_CellClick;
            pnlRight.Controls.Add(dgvCourses);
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
        // LOAD DEPARTMENTS & TEACHERS INTO DROPDOWNS
        // =====================================================================
        private void LoadDropdowns()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    // 1. Load Departments
                    SqlDataAdapter daDept = new SqlDataAdapter("SELECT DepartmentID, DepartmentName FROM Departments ORDER BY DepartmentName", con);
                    DataTable dtDept = new DataTable();
                    daDept.Fill(dtDept);

                    cmbDepartment.DataSource = dtDept;
                    cmbDepartment.DisplayMember = "DepartmentName";
                    cmbDepartment.ValueMember = "DepartmentID";

                    DataTable dtFilter = dtDept.Copy();
                    DataRow allRow = dtFilter.NewRow();
                    allRow["DepartmentID"] = 0;
                    allRow["DepartmentName"] = "All Academic Programs";
                    dtFilter.Rows.InsertAt(allRow, 0);

                    cmbFilterDept.DataSource = dtFilter;
                    cmbFilterDept.DisplayMember = "DepartmentName";
                    cmbFilterDept.ValueMember = "DepartmentID";
                    cmbFilterDept.SelectedIndex = 0;

                    // 2. Load Lecturers
                    SqlDataAdapter daTeacher = new SqlDataAdapter("SELECT TeacherID, FullName FROM Teachers ORDER BY FullName", con);
                    DataTable dtTeacher = new DataTable();
                    daTeacher.Fill(dtTeacher);

                    cmbTeacher.DataSource = dtTeacher;
                    cmbTeacher.DisplayMember = "FullName";
                    cmbTeacher.ValueMember = "TeacherID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load dropdown data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // SELECT + DOUBLE INNER JOIN (DEPARTMENTS & TEACHERS) + SEARCH + FILTER
        // =====================================================================
        private void LoadCoursesData()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    string sql = @"SELECT c.CourseID AS [ID],
                                          c.CourseCode AS [Code],
                                          c.CourseName AS [Subject Title],
                                          c.CreditHours AS [Cr. Hrs],
                                          CASE WHEN c.Semester = 1 THEN '1st Year' ELSE '2nd Year' END AS [Class],
                                          d.DepartmentName AS [Program],
                                          t.FullName AS [Assigned Lecturer],
                                          c.Semester, c.DepartmentID, c.TeacherID
                                   FROM Courses c
                                   INNER JOIN Departments d ON c.DepartmentID = d.DepartmentID
                                   INNER JOIN Teachers t    ON c.TeacherID    = t.TeacherID
                                   WHERE (c.CourseCode LIKE @search OR c.CourseName LIKE @search OR t.FullName LIKE @search)";

                    int filterDeptID = 0;
                    if (cmbFilterDept.SelectedValue != null && int.TryParse(cmbFilterDept.SelectedValue.ToString(), out filterDeptID) && filterDeptID > 0)
                    {
                        sql += " AND c.DepartmentID = @deptId";
                    }

                    sql += " ORDER BY c.CourseCode ASC";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");
                    if (filterDeptID > 0)
                    {
                        cmd.Parameters.AddWithValue("@deptId", filterDeptID);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvCourses.DataSource = dt;
                    if (dgvCourses.Columns.Contains("Semester")) dgvCourses.Columns["Semester"].Visible = false;
                    if (dgvCourses.Columns.Contains("DepartmentID")) dgvCourses.Columns["DepartmentID"].Visible = false;
                    if (dgvCourses.Columns.Contains("TeacherID")) dgvCourses.Columns["TeacherID"].Visible = false;
                    if (dgvCourses.Columns.Contains("ID")) dgvCourses.Columns["ID"].Width = 42;
                    if (dgvCourses.Columns.Contains("Cr. Hrs")) dgvCourses.Columns["Cr. Hrs"].Width = 65;

                    lblCount.Text = $"Total Subjects: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load subjects: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // VALIDATION
        // =====================================================================
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtCourseCode.Text))
            {
                MessageBox.Show("Please enter the Subject Code (e.g., CSC-101).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCourseCode.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtCourseName.Text))
            {
                MessageBox.Show("Please enter the Subject Title.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCourseName.Focus();
                return false;
            }
            if (cmbDepartment.SelectedValue == null || cmbTeacher.SelectedValue == null)
            {
                MessageBox.Show("Please select both an Academic Program and an Assigned Lecturer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // =====================================================================
        // INSERT (ADD NEW SUBJECT)
        // =====================================================================
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"INSERT INTO Courses (CourseCode, CourseName, CreditHours, Semester, DepartmentID, TeacherID)
                                   VALUES (@code, @name, @credits, @sem, @deptId, @teacherId)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@code", txtCourseCode.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@name", txtCourseName.Text.Trim());
                    cmd.Parameters.AddWithValue("@credits", Convert.ToInt32(cmbCreditHours.SelectedItem));
                    cmd.Parameters.AddWithValue("@sem", cmbSemester.SelectedIndex + 1);
                    cmd.Parameters.AddWithValue("@deptId", Convert.ToInt32(cmbDepartment.SelectedValue));
                    cmd.Parameters.AddWithValue("@teacherId", Convert.ToInt32(cmbTeacher.SelectedValue));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Subject added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadCoursesData();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("This Subject Code already exists in the database.", "Duplicate Subject Code", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // UPDATE SUBJECT
        // =====================================================================
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCourseID == 0 || !ValidateForm()) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"UPDATE Courses 
                                   SET CourseCode = @code, CourseName = @name, CreditHours = @credits, 
                                       Semester = @sem, DepartmentID = @deptId, TeacherID = @teacherId
                                   WHERE CourseID = @id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@code", txtCourseCode.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@name", txtCourseName.Text.Trim());
                    cmd.Parameters.AddWithValue("@credits", Convert.ToInt32(cmbCreditHours.SelectedItem));
                    cmd.Parameters.AddWithValue("@sem", cmbSemester.SelectedIndex + 1);
                    cmd.Parameters.AddWithValue("@deptId", Convert.ToInt32(cmbDepartment.SelectedValue));
                    cmd.Parameters.AddWithValue("@teacherId", Convert.ToInt32(cmbTeacher.SelectedValue));
                    cmd.Parameters.AddWithValue("@id", selectedCourseID);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Subject record updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadCoursesData();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("This Subject Code is already assigned to another subject.", "Duplicate Subject Code", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Update Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // DELETE SUBJECT (FOREIGN KEY SAFETY CHECK)
        // =====================================================================
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCourseID == 0) return;

            DialogResult confirm = MessageBox.Show($"Are you sure you want to delete '{txtCourseCode.Text} - {txtCourseName.Text}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();

                    SqlCommand checkEnroll = new SqlCommand("SELECT COUNT(*) FROM Enrollments WHERE CourseID = @id", con);
                    checkEnroll.Parameters.AddWithValue("@id", selectedCourseID);
                    int enrollCount = Convert.ToInt32(checkEnroll.ExecuteScalar());

                    if (enrollCount > 0)
                    {
                        MessageBox.Show($"Cannot delete this subject because {enrollCount} student(s) are currently enrolled in it.\nPlease remove those enrollments first.", "Foreign Key Protection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    SqlCommand cmd = new SqlCommand("DELETE FROM Courses WHERE CourseID = @id", con);
                    cmd.Parameters.AddWithValue("@id", selectedCourseID);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Subject deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadCoursesData();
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
        private void DgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCourses.Rows[e.RowIndex];
            selectedCourseID = Convert.ToInt32(row.Cells["ID"].Value);
            txtCourseCode.Text = row.Cells["Code"].Value.ToString();
            txtCourseName.Text = row.Cells["Subject Title"].Value.ToString();
            cmbCreditHours.SelectedItem = Convert.ToInt32(row.Cells["Cr. Hrs"].Value);

            int sem = Convert.ToInt32(row.Cells["Semester"].Value);
            cmbSemester.SelectedIndex = (sem == 2) ? 1 : 0;

            cmbDepartment.SelectedValue = Convert.ToInt32(row.Cells["DepartmentID"].Value);
            cmbTeacher.SelectedValue = Convert.ToInt32(row.Cells["TeacherID"].Value);

            btnAdd.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void ClearForm()
        {
            selectedCourseID = 0;
            txtCourseCode.Clear();
            txtCourseName.Clear();
            cmbCreditHours.SelectedIndex = 3;
            cmbSemester.SelectedIndex = 0;
            if (cmbDepartment.Items.Count > 0) cmbDepartment.SelectedIndex = 0;
            if (cmbTeacher.Items.Count > 0) cmbTeacher.SelectedIndex = 0;

            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }
    }
}