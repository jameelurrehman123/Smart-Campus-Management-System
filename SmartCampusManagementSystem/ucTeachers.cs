using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SmartCampusManagementSystem
{
    public partial class ucTeachers : UserControl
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

        // Form Input Controls
        private TextBox txtFullName;
        private ComboBox cmbGender;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private ComboBox cmbDesignation;
        private DateTimePicker dtpJoiningDate;
        private ComboBox cmbDepartment;

        // Search & Filter Controls
        private TextBox txtSearch;
        private ComboBox cmbFilterDept;

        // Action Buttons
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        // Grid & Status
        private DataGridView dgvTeachers;
        private Label lblCount;
        private int selectedTeacherID = 0;

        public ucTeachers()
        {
            SetupUI();
            LoadDepartments();
            LoadTeachersData();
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

            pnlHeader.Controls.Add(MakeLabel("👩‍🏫  Lecturers & Faculty Management (Punjab Group of Colleges)", new Font("Segoe UI", 13F, FontStyle.Bold), darkNavy, new Point(18, 13)));

            lblCount = MakeLabel("Total Lecturers: 0", new Font("Segoe UI", 9.5F, FontStyle.Bold), darkEmerald, new Point(900, 17));
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlHeader.Controls.Add(lblCount);

            // =================================================================
            // LEFT CARD: LECTURER INPUT FORM (INSERT / UPDATE / DELETE)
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

            pnlForm.Controls.Add(MakeLabel("Lecturer Information", new Font("Segoe UI", 11F, FontStyle.Bold), navy, new Point(18, 16)));

            int y = 52;
            // Full Name
            pnlForm.Controls.Add(MakeLabel("Full Name *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
            txtFullName = new TextBox { Location = new Point(18, y + 22), Size = new Size(308, 26) };
            pnlForm.Controls.Add(txtFullName);
            y += 58;

            // Gender & Designation
            pnlForm.Controls.Add(MakeLabel("Gender *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
            cmbGender = new ComboBox { Location = new Point(18, y + 22), Size = new Size(112, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGender.Items.AddRange(new string[] { "Male", "Female", "Other" });
            cmbGender.SelectedIndex = 0;
            pnlForm.Controls.Add(cmbGender);

            pnlForm.Controls.Add(MakeLabel("Designation *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(140, y)));
            cmbDesignation = new ComboBox { Location = new Point(140, y + 22), Size = new Size(186, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDesignation.Items.AddRange(new string[] {
                "Lecturer",
                "Senior Lecturer",
                "Head of Department",
                "Principal & Senior Lecturer",
                "Lab Instructor"
            });
            cmbDesignation.SelectedIndex = 0;
            pnlForm.Controls.Add(cmbDesignation);
            y += 58;

            // Email
            pnlForm.Controls.Add(MakeLabel("College Email *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
            txtEmail = new TextBox { Location = new Point(18, y + 22), Size = new Size(308, 26) };
            pnlForm.Controls.Add(txtEmail);
            y += 58;

            // Phone & Joining Date
            pnlForm.Controls.Add(MakeLabel("Phone Number", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
            txtPhone = new TextBox { Location = new Point(18, y + 22), Size = new Size(148, 26) };
            pnlForm.Controls.Add(txtPhone);

            pnlForm.Controls.Add(MakeLabel("Joining Date *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(176, y)));
            dtpJoiningDate = new DateTimePicker { Location = new Point(176, y + 22), Size = new Size(150, 26), Format = DateTimePickerFormat.Short };
            pnlForm.Controls.Add(dtpJoiningDate);
            y += 58;

            // Academic Program
            pnlForm.Controls.Add(MakeLabel("Academic Program *", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
            cmbDepartment = new ComboBox { Location = new Point(18, y + 22), Size = new Size(308, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            pnlForm.Controls.Add(cmbDepartment);
            y += 68;

            // CRUD Buttons (Royal Navy, Emerald, Gold & Slate - Zero Red)
            btnAdd = CreateActionButton("➕ Add Lecturer", darkEmerald, new Point(18, y), new Size(148, 38));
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
            // RIGHT CARD: SEARCH (LIKE) + FILTER (WHERE) + DATA GRID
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

            // Search Box (LIKE)
            pnlRight.Controls.Add(MakeLabel("🔍 Search Lecturer (Name / Email / Phone):", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, 16)));
            txtSearch = new TextBox { Location = new Point(18, 38), Size = new Size(340, 26) };
            txtSearch.TextChanged += (s, e) => LoadTeachersData();
            pnlRight.Controls.Add(txtSearch);

            // Filter Dropdown (WHERE DepartmentID)
            pnlRight.Controls.Add(MakeLabel("🏛️ Filter by Program:", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(378, 16)));
            cmbFilterDept = new ComboBox { Location = new Point(378, 38), Size = new Size(295, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFilterDept.SelectedIndexChanged += (s, e) => LoadTeachersData();
            pnlRight.Controls.Add(cmbFilterDept);

            // DataGridView
            dgvTeachers = new DataGridView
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
            dgvTeachers.RowTemplate.Height = 32;
            dgvTeachers.ColumnHeadersDefaultCellStyle.BackColor = darkNavy;
            dgvTeachers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTeachers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvTeachers.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvTeachers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvTeachers.CellClick += DgvTeachers_CellClick;
            pnlRight.Controls.Add(dgvTeachers);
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
        // LOAD DEPARTMENTS INTO COMBOBOXES
        // =====================================================================
        private void LoadDepartments()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT DepartmentID, DepartmentName FROM Departments ORDER BY DepartmentName", con);
                    DataTable dtForm = new DataTable();
                    da.Fill(dtForm);

                    cmbDepartment.DataSource = dtForm;
                    cmbDepartment.DisplayMember = "DepartmentName";
                    cmbDepartment.ValueMember = "DepartmentID";

                    // Filter ComboBox with "All Programs" option
                    DataTable dtFilter = dtForm.Copy();
                    DataRow allRow = dtFilter.NewRow();
                    allRow["DepartmentID"] = 0;
                    allRow["DepartmentName"] = "All Academic Programs";
                    dtFilter.Rows.InsertAt(allRow, 0);

                    cmbFilterDept.DataSource = dtFilter;
                    cmbFilterDept.DisplayMember = "DepartmentName";
                    cmbFilterDept.ValueMember = "DepartmentID";
                    cmbFilterDept.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load academic programs: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // SELECT + INNER JOIN + LIKE SEARCH + WHERE FILTER
        // =====================================================================
        private void LoadTeachersData()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    string sql = @"SELECT t.TeacherID AS [ID], t.FullName AS [Full Name], t.Gender, 
                                          t.Designation, d.DepartmentName AS [Program], 
                                          t.Email, t.Phone, t.JoiningDate AS [Joined On], t.DepartmentID
                                   FROM Teachers t
                                   INNER JOIN Departments d ON t.DepartmentID = d.DepartmentID
                                   WHERE (t.FullName LIKE @search OR t.Email LIKE @search OR ISNULL(t.Phone,'') LIKE @search)";

                    int filterDeptID = 0;
                    if (cmbFilterDept.SelectedValue != null && int.TryParse(cmbFilterDept.SelectedValue.ToString(), out filterDeptID) && filterDeptID > 0)
                    {
                        sql += " AND t.DepartmentID = @deptId";
                    }

                    sql += " ORDER BY t.TeacherID DESC";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");
                    if (filterDeptID > 0)
                    {
                        cmd.Parameters.AddWithValue("@deptId", filterDeptID);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTeachers.DataSource = dt;
                    if (dgvTeachers.Columns.Contains("DepartmentID"))
                        dgvTeachers.Columns["DepartmentID"].Visible = false;
                    if (dgvTeachers.Columns.Contains("ID"))
                        dgvTeachers.Columns["ID"].Width = 45;

                    lblCount.Text = $"Total Lecturers: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load lecturer records: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // FORM VALIDATION
        // =====================================================================
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Please enter the lecturer's full name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !Regex.IsMatch(txtEmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Please enter a valid college email address (e.g., name@pgc.edu.pk).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }
            if (!string.IsNullOrWhiteSpace(txtPhone.Text) && !Regex.IsMatch(txtPhone.Text.Trim(), @"^[0-9\-]+$"))
            {
                MessageBox.Show("Phone number can contain only digits and hyphens (-).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return false;
            }
            return true;
        }

        // =====================================================================
        // INSERT (ADD NEW LECTURER)
        // =====================================================================
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"INSERT INTO Teachers (FullName, Gender, Email, Phone, Designation, JoiningDate, DepartmentID)
                                   VALUES (@name, @gender, @email, @phone, @desig, @jdate, @deptId)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@name", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@desig", cmbDesignation.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@jdate", dtpJoiningDate.Value.Date);
                    cmd.Parameters.AddWithValue("@deptId", Convert.ToInt32(cmbDepartment.SelectedValue));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Lecturer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadTeachersData();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("This email address is already registered to another lecturer.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // UPDATE LECTURER
        // =====================================================================
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedTeacherID == 0 || !ValidateForm()) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"UPDATE Teachers 
                                   SET FullName = @name, Gender = @gender, Email = @email, 
                                       Phone = @phone, Designation = @desig, JoiningDate = @jdate, DepartmentID = @deptId
                                   WHERE TeacherID = @id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@name", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@desig", cmbDesignation.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@jdate", dtpJoiningDate.Value.Date);
                    cmd.Parameters.AddWithValue("@deptId", Convert.ToInt32(cmbDepartment.SelectedValue));
                    cmd.Parameters.AddWithValue("@id", selectedTeacherID);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Lecturer record updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadTeachersData();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("This email address is already registered to another lecturer.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Update Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // DELETE LECTURER (WITH FOREIGN KEY SAFETY CHECK)
        // =====================================================================
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedTeacherID == 0) return;

            DialogResult confirm = MessageBox.Show($"Are you sure you want to delete '{txtFullName.Text}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();

                    // Foreign Key Check 1: Courses table
                    SqlCommand checkCourses = new SqlCommand("SELECT COUNT(*) FROM Courses WHERE TeacherID = @id", con);
                    checkCourses.Parameters.AddWithValue("@id", selectedTeacherID);
                    int courseCount = Convert.ToInt32(checkCourses.ExecuteScalar());

                    if (courseCount > 0)
                    {
                        MessageBox.Show($"Cannot delete this lecturer because they are assigned to {courseCount} college subject(s).\nPlease reassign those subjects first.", "Foreign Key Protection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Foreign Key Check 2: Users table
                    SqlCommand checkUsers = new SqlCommand("SELECT COUNT(*) FROM Users WHERE TeacherID = @id", con);
                    checkUsers.Parameters.AddWithValue("@id", selectedTeacherID);
                    int userCount = Convert.ToInt32(checkUsers.ExecuteScalar());

                    if (userCount > 0)
                    {
                        MessageBox.Show("Cannot delete this lecturer because they have an active portal account in the Users table.", "Foreign Key Protection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    SqlCommand cmd = new SqlCommand("DELETE FROM Teachers WHERE TeacherID = @id", con);
                    cmd.Parameters.AddWithValue("@id", selectedTeacherID);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Lecturer record deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadTeachersData();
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
        private void DgvTeachers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvTeachers.Rows[e.RowIndex];
            selectedTeacherID = Convert.ToInt32(row.Cells["ID"].Value);
            txtFullName.Text = row.Cells["Full Name"].Value.ToString();
            cmbGender.SelectedItem = row.Cells["Gender"].Value.ToString();
            cmbDesignation.SelectedItem = row.Cells["Designation"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            dtpJoiningDate.Value = Convert.ToDateTime(row.Cells["Joined On"].Value);
            cmbDepartment.SelectedValue = Convert.ToInt32(row.Cells["DepartmentID"].Value);

            btnAdd.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void ClearForm()
        {
            selectedTeacherID = 0;
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            cmbGender.SelectedIndex = 0;
            cmbDesignation.SelectedIndex = 0;
            dtpJoiningDate.Value = DateTime.Today;
            if (cmbDepartment.Items.Count > 0) cmbDepartment.SelectedIndex = 0;

            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }
    }
}