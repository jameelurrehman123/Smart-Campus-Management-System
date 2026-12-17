using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SmartCampusManagementSystem
{
    public partial class ucDepartments : UserControl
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
        private TextBox txtDeptName;
        private TextBox txtHeadOfDept;
        private TextBox txtPhone;

        // Search Control
        private TextBox txtSearch;

        // Action Buttons
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        // Grid & Status
        private DataGridView dgvDepartments;
        private Label lblCount;
        private int selectedDeptID = 0;

        public ucDepartments()
        {
            SetupUI();
            LoadDepartmentsData();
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

            pnlHeader.Controls.Add(MakeLabel("🏛️  Academic Programs Management (ICS, FSc & I.Com)", new Font("Segoe UI", 13F, FontStyle.Bold), darkNavy, new Point(18, 13)));

            lblCount = MakeLabel("Total Programs: 0", new Font("Segoe UI", 9.5F, FontStyle.Bold), darkEmerald, new Point(900, 17));
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlHeader.Controls.Add(lblCount);

            // =================================================================
            // LEFT CARD: PROGRAM FORM (ADD / UPDATE / DELETE)
            // =================================================================
            Panel pnlForm = new Panel
            {
                Location = new Point(22, 84),
                Size = new Size(345, 480),
                BackColor = cardWhite
            };
            this.Controls.Add(pnlForm);

            Panel formTopLine = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = navy };
            pnlForm.Controls.Add(formTopLine);

            pnlForm.Controls.Add(MakeLabel("Academic Program Details", new Font("Segoe UI", 11F, FontStyle.Bold), navy, new Point(18, 16)));

            int y = 56;
            // Program Name
            pnlForm.Controls.Add(MakeLabel("Program Name * (e.g. ICS, FSc Medical)", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
            txtDeptName = new TextBox { Location = new Point(18, y + 22), Size = new Size(308, 26) };
            pnlForm.Controls.Add(txtDeptName);
            y += 66;

            // Head of Program
            pnlForm.Controls.Add(MakeLabel("Head of Program / Coordinator", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
            txtHeadOfDept = new TextBox { Location = new Point(18, y + 22), Size = new Size(308, 26) };
            pnlForm.Controls.Add(txtHeadOfDept);
            y += 66;

            // Office Extension / Phone
            pnlForm.Controls.Add(MakeLabel("Program Office Phone", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, y)));
            txtPhone = new TextBox { Location = new Point(18, y + 22), Size = new Size(308, 26) };
            pnlForm.Controls.Add(txtPhone);
            y += 78;

            // CRUD Buttons (Emerald, Navy, Gold & Slate - Zero Red)
            btnAdd = CreateActionButton("➕ Add Program", darkEmerald, new Point(18, y), new Size(148, 38));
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
            // RIGHT CARD: SEARCH (LIKE) + DATA GRID WITH LIVE COUNTS
            // =================================================================
            Panel pnlRight = new Panel
            {
                Location = new Point(384, 84),
                Size = new Size(693, 480),
                BackColor = cardWhite,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(pnlRight);

            Panel rightTopLine = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = emerald };
            pnlRight.Controls.Add(rightTopLine);

            // Search Box
            pnlRight.Controls.Add(MakeLabel("🔍 Search Academic Program (Name / Coordinator / Phone):", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, 16)));
            txtSearch = new TextBox { Location = new Point(18, 38), Size = new Size(420, 26) };
            txtSearch.TextChanged += (s, e) => LoadDepartmentsData();
            pnlRight.Controls.Add(txtSearch);

            // DataGridView
            dgvDepartments = new DataGridView
            {
                Location = new Point(18, 78),
                Size = new Size(655, 382),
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
            dgvDepartments.RowTemplate.Height = 34;
            dgvDepartments.ColumnHeadersDefaultCellStyle.BackColor = darkNavy;
            dgvDepartments.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDepartments.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvDepartments.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvDepartments.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvDepartments.CellClick += DgvDepartments_CellClick;
            pnlRight.Controls.Add(dgvDepartments);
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
        // SELECT + LEFT JOIN + GROUP BY + LIKE SEARCH
        // =====================================================================
        private void LoadDepartmentsData()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    string sql = @"SELECT d.DepartmentID AS [ID], 
                                          d.DepartmentName AS [Program Name], 
                                          ISNULL(d.HeadOfDepartment, 'Not Assigned') AS [Head of Program], 
                                          ISNULL(d.Phone, 'N/A') AS [Office Phone],
                                          COUNT(DISTINCT s.StudentID) AS [Total Students],
                                          COUNT(DISTINCT t.TeacherID) AS [Total Lecturers]
                                   FROM Departments d
                                   LEFT JOIN Students s ON d.DepartmentID = s.DepartmentID
                                   LEFT JOIN Teachers t ON d.DepartmentID = t.DepartmentID
                                   WHERE d.DepartmentName LIKE @search 
                                      OR ISNULL(d.HeadOfDepartment, '') LIKE @search 
                                      OR ISNULL(d.Phone, '') LIKE @search
                                   GROUP BY d.DepartmentID, d.DepartmentName, d.HeadOfDepartment, d.Phone
                                   ORDER BY d.DepartmentID ASC";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvDepartments.DataSource = dt;
                    if (dgvDepartments.Columns.Contains("ID"))
                        dgvDepartments.Columns["ID"].Width = 45;

                    lblCount.Text = $"Total Programs: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load academic programs: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // VALIDATION
        // =====================================================================
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtDeptName.Text))
            {
                MessageBox.Show("Please enter the Academic Program name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDeptName.Focus();
                return false;
            }
            if (!string.IsNullOrWhiteSpace(txtPhone.Text) && !Regex.IsMatch(txtPhone.Text.Trim(), @"^[0-9\-]+$"))
            {
                MessageBox.Show("Office Phone can contain only digits and hyphens (-).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return false;
            }
            return true;
        }

        // =====================================================================
        // INSERT (ADD NEW PROGRAM)
        // =====================================================================
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"INSERT INTO Departments (DepartmentName, HeadOfDepartment, Phone)
                                   VALUES (@name, @head, @phone)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@name", txtDeptName.Text.Trim());
                    cmd.Parameters.AddWithValue("@head", string.IsNullOrWhiteSpace(txtHeadOfDept.Text) ? (object)DBNull.Value : txtHeadOfDept.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Academic program added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadDepartmentsData();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("This academic program already exists in the database.", "Duplicate Program", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // UPDATE PROGRAM
        // =====================================================================
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedDeptID == 0 || !ValidateForm()) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"UPDATE Departments 
                                   SET DepartmentName = @name, HeadOfDepartment = @head, Phone = @phone
                                   WHERE DepartmentID = @id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@name", txtDeptName.Text.Trim());
                    cmd.Parameters.AddWithValue("@head", string.IsNullOrWhiteSpace(txtHeadOfDept.Text) ? (object)DBNull.Value : txtHeadOfDept.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", selectedDeptID);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Academic program updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadDepartmentsData();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("An academic program with this name already exists.", "Duplicate Program", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Update Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // DELETE PROGRAM (FOREIGN KEY SAFETY CHECK)
        // =====================================================================
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedDeptID == 0) return;

            DialogResult confirm = MessageBox.Show($"Are you sure you want to delete the '{txtDeptName.Text}' program?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();

                    SqlCommand checkCmd = new SqlCommand(@"SELECT 
                        (SELECT COUNT(*) FROM Students WHERE DepartmentID = @id) +
                        (SELECT COUNT(*) FROM Teachers WHERE DepartmentID = @id) +
                        (SELECT COUNT(*) FROM Courses  WHERE DepartmentID = @id)", con);
                    checkCmd.Parameters.AddWithValue("@id", selectedDeptID);
                    int linkedRecords = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (linkedRecords > 0)
                    {
                        MessageBox.Show($"Cannot delete this program because {linkedRecords} student(s), lecturer(s), or subject(s) are currently linked to it.", "Foreign Key Protection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    SqlCommand cmd = new SqlCommand("DELETE FROM Departments WHERE DepartmentID = @id", con);
                    cmd.Parameters.AddWithValue("@id", selectedDeptID);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Academic program deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadDepartmentsData();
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
        private void DgvDepartments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDepartments.Rows[e.RowIndex];
            selectedDeptID = Convert.ToInt32(row.Cells["ID"].Value);
            txtDeptName.Text = row.Cells["Program Name"].Value.ToString();

            string head = row.Cells["Head of Program"].Value.ToString();
            txtHeadOfDept.Text = head == "Not Assigned" ? "" : head;

            string phone = row.Cells["Office Phone"].Value.ToString();
            txtPhone.Text = phone == "N/A" ? "" : phone;

            btnAdd.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void ClearForm()
        {
            selectedDeptID = 0;
            txtDeptName.Clear();
            txtHeadOfDept.Clear();
            txtPhone.Clear();

            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }
    }
}