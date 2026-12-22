using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SmartCampusManagementSystem
{
    public partial class ucStudents : UserControl
    {
        private readonly Color darkNavy = Color.FromArgb(15, 23, 42);
        private readonly Color navy = Color.FromArgb(30, 58, 138);
        private readonly Color darkEmerald = Color.FromArgb(5, 150, 105);
        private readonly Color gold = Color.FromArgb(217, 119, 6);

        private TextBox txtRoll, txtName, txtEmail, txtPhone, txtCity, txtSearch;
        private ComboBox cmbGender, cmbDept, cmbTransport, cmbHostel, cmbFilterDept;
        private DateTimePicker dtpDob;
        private NumericUpDown numSemester;
        private Button btnAdd, btnUpdate, btnDelete;
        private Label lblTotalCount;
        private DataGridView grid;
        private int selectedId = 0;

        public ucStudents()
        {
            this.Size = new Size(1080, 680);
            this.BackColor = Color.FromArgb(243, 244, 246);
            BuildScreen();
            LoadDropdowns();
            LoadStudents();
            ClearForm();
        }

        private Label MakeLabel(string text, int x, int y, float size, bool bold, Color color)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(x, y),
                ForeColor = color,
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular)
            };
        }

        private TextBox MakeTextBox(Panel parent, string caption, int x, int y, int width, int maxLen)
        {
            parent.Controls.Add(MakeLabel(caption, x, y, 9, true, Color.FromArgb(55, 65, 81)));
            TextBox t = new TextBox
            {
                Location = new Point(x, y + 20),
                Width = width,
                Font = new Font("Segoe UI", 10),
                MaxLength = maxLen
            };
            parent.Controls.Add(t);
            return t;
        }

        private ComboBox MakeCombo(Panel parent, string caption, int x, int y, int width)
        {
            parent.Controls.Add(MakeLabel(caption, x, y, 9, true, Color.FromArgb(55, 65, 81)));
            ComboBox c = new ComboBox
            {
                Location = new Point(x, y + 20),
                Width = width,
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            parent.Controls.Add(c);
            return c;
        }

        private Button MakeButton(Control parent, string text, int x, int y, int w, Color color, EventHandler click)
        {
            Button b = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, 34),
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += click;
            parent.Controls.Add(b);
            return b;
        }

        private void BuildScreen()
        {
            this.Controls.Add(MakeLabel("Students Management (4-Digit Roll No, Hostel, Transport & Fee Status)", 20, 12, 16, true, darkNavy));

            lblTotalCount = MakeLabel("Total Students: 0", 880, 16, 10.5F, true, darkEmerald);
            lblTotalCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.Controls.Add(lblTotalCount);

            Panel card = new Panel
            {
                Location = new Point(20, 50),
                Size = new Size(1040, 245),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(card);

            txtRoll = MakeTextBox(card, "Roll No * (4-Digit)", 18, 10, 235, 4);
            txtName = MakeTextBox(card, "Full Name *", 270, 10, 245, 100);
            cmbGender = MakeCombo(card, "Gender *", 532, 10, 235);
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });

            card.Controls.Add(MakeLabel("Date of Birth *", 784, 10, 9, true, Color.FromArgb(55, 65, 81)));
            dtpDob = new DateTimePicker
            {
                Location = new Point(784, 30),
                Width = 235,
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short
            };
            card.Controls.Add(dtpDob);

            txtEmail = MakeTextBox(card, "Email", 18, 68, 235, 100);
            txtPhone = MakeTextBox(card, "Phone", 270, 68, 245, 20);
            txtCity = MakeTextBox(card, "City", 532, 68, 235, 50);

            card.Controls.Add(MakeLabel("Semester (1-8) *", 784, 68, 9, true, Color.FromArgb(55, 65, 81)));
            numSemester = new NumericUpDown
            {
                Location = new Point(784, 88),
                Width = 235,
                Font = new Font("Segoe UI", 10),
                Minimum = 1,
                Maximum = 8
            };
            card.Controls.Add(numSemester);

            cmbDept = MakeCombo(card, "Department *", 18, 126, 320);
            cmbTransport = MakeCombo(card, "Transport Route (Optional)", 355, 126, 325);
            cmbHostel = MakeCombo(card, "Hostel Room (Optional)", 697, 126, 322);

            btnAdd = MakeButton(card, "ADD STUDENT", 18, 192, 145, darkEmerald, btnAdd_Click);
            btnUpdate = MakeButton(card, "UPDATE", 175, 192, 130, navy, btnUpdate_Click);
            btnDelete = MakeButton(card, "DELETE", 317, 192, 130, gold, btnDelete_Click);
            MakeButton(card, "CLEAR / NEXT ROLL", 459, 192, 165, Color.FromArgb(71, 85, 105), (s, e) => ClearForm());

            this.Controls.Add(MakeLabel("Search (Roll No, Name or City):", 20, 306, 9, true, Color.FromArgb(55, 65, 81)));
            txtSearch = new TextBox
            {
                Location = new Point(20, 327),
                Width = 300,
                Font = new Font("Segoe UI", 10)
            };
            txtSearch.TextChanged += (s, e) => LoadStudents();
            this.Controls.Add(txtSearch);

            this.Controls.Add(MakeLabel("Filter by Department:", 340, 306, 9, true, Color.FromArgb(55, 65, 81)));
            cmbFilterDept = new ComboBox
            {
                Location = new Point(340, 327),
                Width = 250,
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFilterDept.SelectedIndexChanged += (s, e) => LoadStudents();
            this.Controls.Add(cmbFilterDept);

            MakeButton(this, "SHOW ALL (500)", 610, 325, 140, navy, (s, e) =>
            {
                txtSearch.Clear();
                if (cmbFilterDept.Items.Count > 0) cmbFilterDept.SelectedIndex = 0;
                LoadStudents();
            });

            grid = new DataGridView
            {
                Location = new Point(20, 370),
                Size = new Size(1040, 295),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 36,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = darkNavy,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
                },
                DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 9F) },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 250, 252) }
            };
            grid.RowTemplate.Height = 30;
            grid.CellClick += Grid_CellClick;
            grid.DataBindingComplete += (s, e) => grid.ClearSelection();
            this.Controls.Add(grid);
        }

        private void LoadDropdowns()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    SqlDataAdapter daDept = new SqlDataAdapter("SELECT DepartmentID, DepartmentName FROM Departments ORDER BY DepartmentName", con);
                    DataTable dtDept = new DataTable();
                    daDept.Fill(dtDept);

                    cmbDept.DisplayMember = "DepartmentName";
                    cmbDept.ValueMember = "DepartmentID";
                    cmbDept.DataSource = dtDept;

                    DataTable dtFilter = dtDept.Copy();
                    DataRow all = dtFilter.NewRow();
                    all["DepartmentID"] = 0;
                    all["DepartmentName"] = "All Departments";
                    dtFilter.Rows.InsertAt(all, 0);

                    cmbFilterDept.DisplayMember = "DepartmentName";
                    cmbFilterDept.ValueMember = "DepartmentID";
                    cmbFilterDept.DataSource = dtFilter;
                    cmbFilterDept.SelectedIndex = 0;

                    SqlDataAdapter daTrans = new SqlDataAdapter("SELECT TransportID, RouteNumber + ' (' + BusNumber + ') - ' + RouteAreas AS DisplayRoute FROM Transport ORDER BY RouteNumber", con);
                    DataTable dtTrans = new DataTable();
                    daTrans.Fill(dtTrans);
                    DataRow noTrans = dtTrans.NewRow();
                    noTrans["TransportID"] = 0;
                    noTrans["DisplayRoute"] = "No Transport (Self)";
                    dtTrans.Rows.InsertAt(noTrans, 0);

                    cmbTransport.DisplayMember = "DisplayRoute";
                    cmbTransport.ValueMember = "TransportID";
                    cmbTransport.DataSource = dtTrans;

                    SqlDataAdapter daHostel = new SqlDataAdapter("SELECT HostelID, RoomNumber + ' - ' + HostelName AS DisplayHostel FROM Hostels ORDER BY RoomNumber", con);
                    DataTable dtHostel = new DataTable();
                    daHostel.Fill(dtHostel);
                    DataRow noHostel = dtHostel.NewRow();
                    noHostel["HostelID"] = 0;
                    noHostel["DisplayHostel"] = "Day Scholar (No Hostel)";
                    dtHostel.Rows.InsertAt(noHostel, 0);

                    cmbHostel.DisplayMember = "DisplayHostel";
                    cmbHostel.ValueMember = "HostelID";
                    cmbHostel.DataSource = dtHostel;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dropdown lists: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetNextRollNumber()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(CAST(RollNumber AS INT)), 0) + 1 FROM Students", con);
                    int next = Convert.ToInt32(cmd.ExecuteScalar());
                    return next.ToString("D4");
                }
            }
            catch
            {
                return "0001";
            }
        }

        private void LoadStudents()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    string sql = @"SELECT s.StudentID,
                                          s.RollNumber AS [Roll No],
                                          s.FullName AS [Full Name],
                                          s.Gender,
                                          s.City,
                                          s.Semester AS [Sem],
                                          d.DepartmentName AS [Department],
                                          CASE WHEN s.HostelID IS NULL THEN 'No' ELSE 'Yes (' + h.RoomNumber + ')' END AS [Hostel],
                                          CASE WHEN s.TransportID IS NULL THEN 'No' ELSE t.RouteNumber + ' (' + t.BusNumber + ')' END AS [Transport],
                                          s.FeeStatus AS [Fee Status],
                                          s.DateOfBirth, s.Email, s.Phone, s.DepartmentID,
                                          ISNULL(s.TransportID, 0) AS TransportID,
                                          ISNULL(s.HostelID, 0) AS HostelID
                                   FROM Students s
                                   INNER JOIN Departments d ON s.DepartmentID = d.DepartmentID
                                   LEFT JOIN Hostels h ON s.HostelID = h.HostelID
                                   LEFT JOIN Transport t ON s.TransportID = t.TransportID
                                   WHERE (s.FullName LIKE @q OR s.RollNumber LIKE @q OR ISNULL(s.City, '') LIKE @q)";

                    int deptId = 0;
                    if (cmbFilterDept.SelectedValue != null && int.TryParse(cmbFilterDept.SelectedValue.ToString(), out deptId) && deptId > 0)
                        sql += " AND s.DepartmentID = @d";

                    sql += " ORDER BY s.RollNumber ASC";

                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    da.SelectCommand.Parameters.AddWithValue("@q", "%" + txtSearch.Text.Trim() + "%");
                    if (deptId > 0)
                        da.SelectCommand.Parameters.AddWithValue("@d", deptId);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grid.DataSource = dt;

                    string[] hiddenCols = { "StudentID", "DateOfBirth", "Email", "Phone", "DepartmentID", "TransportID", "HostelID" };
                    foreach (string col in hiddenCols)
                    {
                        if (grid.Columns.Contains(col)) grid.Columns[col].Visible = false;
                    }
                    if (grid.Columns.Contains("Roll No")) grid.Columns["Roll No"].Width = 65;
                    if (grid.Columns.Contains("Gender")) grid.Columns["Gender"].Width = 65;
                    if (grid.Columns.Contains("Sem")) grid.Columns["Sem"].Width = 45;
                    if (grid.Columns.Contains("Fee Status")) grid.Columns["Fee Status"].Width = 85;

                    lblTotalCount.Text = $"Total Students: {dt.Rows.Count}";
                    grid.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = grid.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(r.Cells["StudentID"].Value);
            txtRoll.Text = Convert.ToString(r.Cells["Roll No"].Value);
            txtName.Text = Convert.ToString(r.Cells["Full Name"].Value);
            cmbGender.SelectedItem = Convert.ToString(r.Cells["Gender"].Value);
            dtpDob.Value = Convert.ToDateTime(r.Cells["DateOfBirth"].Value);
            txtEmail.Text = Convert.ToString(r.Cells["Email"].Value);
            txtPhone.Text = Convert.ToString(r.Cells["Phone"].Value);
            txtCity.Text = Convert.ToString(r.Cells["City"].Value);
            numSemester.Value = Convert.ToInt32(r.Cells["Sem"].Value);
            cmbDept.SelectedValue = Convert.ToInt32(r.Cells["DepartmentID"].Value);
            cmbTransport.SelectedValue = Convert.ToInt32(r.Cells["TransportID"].Value);
            cmbHostel.SelectedValue = Convert.ToInt32(r.Cells["HostelID"].Value);
            SetButtons();
        }

        private void ClearForm()
        {
            selectedId = 0;
            txtRoll.Text = GetNextRollNumber();
            txtName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtCity.Clear();
            cmbGender.SelectedIndex = 0;
            if (cmbDept.Items.Count > 0) cmbDept.SelectedIndex = 0;
            if (cmbTransport.Items.Count > 0) cmbTransport.SelectedIndex = 0;
            if (cmbHostel.Items.Count > 0) cmbHostel.SelectedIndex = 0;
            dtpDob.Value = new DateTime(2005, 1, 1);
            numSemester.Value = 1;
            grid.ClearSelection();
            SetButtons();
        }

        private void SetButtons()
        {
            btnAdd.Enabled = (selectedId == 0);
            btnUpdate.Enabled = (selectedId != 0);
            btnDelete.Enabled = (selectedId != 0);
        }

        private bool ValidateInput()
        {
            string roll = txtRoll.Text.Trim();
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (!Regex.IsMatch(roll, @"^\d{4}$"))
                return Warn("Roll Number must be a 4-digit number (e.g., 0501).");
            if (name == "")
                return Warn("Please enter the student's full name.");
            if (cmbGender.SelectedIndex < 0)
                return Warn("Please select the gender.");
            if (dtpDob.Value.Date >= DateTime.Today)
                return Warn("Date of birth must be in the past.");
            if (email != "" && (!email.Contains("@") || !email.Contains(".")))
                return Warn("Please enter a valid email address.");
            if (phone != "" && !Regex.IsMatch(phone, @"^[0-9\-]+$"))
                return Warn("Phone can contain only digits and '-'.");
            if (cmbDept.SelectedIndex < 0)
                return Warn("Please select a department.");
            return true;
        }

        private bool Warn(string msg)
        {
            MessageBox.Show(msg, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private object NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();

        private bool CheckCapacity(SqlConnection con, int hostelId, int transportId, int excludeStudentId)
        {
            if (hostelId > 0)
            {
                string sql = @"SELECT h.BedCapacity,
                                      (SELECT COUNT(*) FROM Students s WHERE s.HostelID = @hid AND s.StudentID <> @eid) AS UsedBeds
                               FROM Hostels h
                               WHERE h.HostelID = @hid";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@hid", hostelId);
                    cmd.Parameters.AddWithValue("@eid", excludeStudentId);
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            int cap = Convert.ToInt32(dr["BedCapacity"]);
                            int used = Convert.ToInt32(dr["UsedBeds"]);
                            if (used >= cap)
                            {
                                MessageBox.Show($"This hostel room is full ({used}/{cap} beds occupied). Please select another room.", "Hostel Capacity Full", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return false;
                            }
                        }
                    }
                }
            }

            if (transportId > 0)
            {
                string sql = @"SELECT t.TotalSeats,
                                      (SELECT COUNT(*) FROM Students s WHERE s.TransportID = @tid AND s.StudentID <> @eid) AS UsedSeats
                               FROM Transport t
                               WHERE t.TransportID = @tid";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@tid", transportId);
                    cmd.Parameters.AddWithValue("@eid", excludeStudentId);
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            int cap = Convert.ToInt32(dr["TotalSeats"]);
                            int used = Convert.ToInt32(dr["UsedSeats"]);
                            if (used >= cap)
                            {
                                MessageBox.Show($"This bus route is full ({used}/{cap} seats occupied). Please select another route.", "Transport Capacity Full", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return false;
                            }
                        }
                    }
                }
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            Save(true);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0 || !ValidateInput()) return;
            if (MessageBox.Show("Are you sure you want to update this student record?", "Confirm Update",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            Save(false);
        }

        private void Save(bool isNew)
        {
            string sql = isNew
                ? @"INSERT INTO Students (RollNumber, FullName, Gender, DateOfBirth, Email, Phone, City, Semester, DepartmentID, TransportID, HostelID)
                    VALUES (@roll, @name, @gender, @dob, @email, @phone, @city, @sem, @dept, @trans, @hostel)"
                : @"UPDATE Students SET RollNumber=@roll, FullName=@name, Gender=@gender, DateOfBirth=@dob,
                    Email=@email, Phone=@phone, City=@city, Semester=@sem, DepartmentID=@dept, TransportID=@trans, HostelID=@hostel
                    WHERE StudentID=@id";

            try
            {
                int transVal = Convert.ToInt32(cmbTransport.SelectedValue);
                int hostelVal = Convert.ToInt32(cmbHostel.SelectedValue);

                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    if (!CheckCapacity(con, hostelVal, transVal, isNew ? 0 : selectedId))
                        return;

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@roll", txtRoll.Text.Trim());
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@dob", dtpDob.Value.Date);
                        cmd.Parameters.AddWithValue("@email", NullIfEmpty(txtEmail.Text));
                        cmd.Parameters.AddWithValue("@phone", NullIfEmpty(txtPhone.Text));
                        cmd.Parameters.AddWithValue("@city", NullIfEmpty(txtCity.Text));
                        cmd.Parameters.AddWithValue("@sem", (int)numSemester.Value);
                        cmd.Parameters.AddWithValue("@dept", Convert.ToInt32(cmbDept.SelectedValue));
                        cmd.Parameters.AddWithValue("@trans", transVal == 0 ? (object)DBNull.Value : transVal);
                        cmd.Parameters.AddWithValue("@hostel", hostelVal == 0 ? (object)DBNull.Value : hostelVal);
                        if (!isNew) cmd.Parameters.AddWithValue("@id", selectedId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(isNew
                    ? $"Student added successfully! Portal Login Created (Username: {txtRoll.Text.Trim()}, Password: 1234)."
                    : "Student record updated successfully!",
                    isNew ? "Success" : "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
                LoadStudents();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("This 4-digit Roll Number already exists. Please use a unique Roll Number.", "Duplicate Roll Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) return;

            if (MessageBox.Show("Are you sure you want to delete this student record?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Students WHERE StudentID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Student record deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadStudents();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("Cannot delete this student because they have linked Enrollments, Fee records, or a User login account.", "Foreign Key Protection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}