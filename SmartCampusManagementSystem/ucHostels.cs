using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCampusManagementSystem
{
    public partial class ucHostels : UserControl
    {
        private readonly Color darkNavy = Color.FromArgb(15, 23, 42);
        private readonly Color navy = Color.FromArgb(30, 58, 138);
        private readonly Color emerald = Color.FromArgb(16, 185, 129);
        private readonly Color darkEmerald = Color.FromArgb(5, 150, 105);
        private readonly Color gold = Color.FromArgb(217, 119, 6);
        private readonly Color bgLight = Color.FromArgb(244, 247, 250);
        private readonly Color cardWhite = Color.White;
        private readonly Color textDark = Color.FromArgb(15, 23, 42);

        private ComboBox cmbHostelName, cmbStudentAssign, cmbRoomAssign;
        private TextBox txtRoomNumber, txtCapacity, txtRent, txtSearchHostel;
        private Button btnAddRoom, btnUpdateRoom, btnDeleteRoom, btnClearRoom, btnAssignHostel, btnVacateHostel;
        private DataGridView dgvRooms, dgvHostelizedStudents;
        private Label lblHostelCount;
        private int selectedHostelID = 0;

        public ucHostels()
        {
            SetupUI();
            LoadRoomsData();
            LoadHostelizedStudents();
            LoadDropdowns();
        }

        private Label MakeLabel(string text, Font font, Color color, Point loc)
        {
            return new Label { Text = text, Font = font, ForeColor = color, Location = loc, AutoSize = true };
        }

        private void SetupUI()
        {
            this.BackColor = bgLight;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.Padding = new Padding(20);

            // Header
            Panel pnlHeader = new Panel
            {
                Location = new Point(20, 14),
                Size = new Size(1060, 50),
                BackColor = cardWhite,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(pnlHeader);
            pnlHeader.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 5, BackColor = emerald });
            pnlHeader.Controls.Add(MakeLabel("🏨  Hostels Management & Hostelized Students Directory", new Font("Segoe UI", 12.5F, FontStyle.Bold), darkNavy, new Point(16, 12)));

            lblHostelCount = MakeLabel("Hostelized Students: 0", new Font("Segoe UI", 9.5F, FontStyle.Bold), darkEmerald, new Point(880, 16));
            lblHostelCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlHeader.Controls.Add(lblHostelCount);

            // Left Card: Hostel Room Form + Student Hostel Allocation
            Panel pnlLeft = new Panel
            {
                Location = new Point(20, 76),
                Size = new Size(345, 575),
                BackColor = cardWhite
            };
            this.Controls.Add(pnlLeft);
            pnlLeft.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 4, BackColor = navy });
            pnlLeft.Controls.Add(MakeLabel("Hostel Room Setup", new Font("Segoe UI", 10.5F, FontStyle.Bold), navy, new Point(16, 12)));

            int y = 42;
            pnlLeft.Controls.Add(MakeLabel("Hostel Block *", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
            cmbHostelName = new ComboBox { Location = new Point(16, y + 19), Size = new Size(310, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbHostelName.Items.AddRange(new string[] {
                "Jinnah Boys Hostel (Block A)",
                "Iqbal Boys Hostel (Block B)",
                "Fatima Girls Hostel (Block A)",
                "Ayesha Girls Hostel (Block B)"
            });
            cmbHostelName.SelectedIndex = 0;
            pnlLeft.Controls.Add(cmbHostelName);
            y += 52;

            pnlLeft.Controls.Add(MakeLabel("Room No * (e.g. B-104)", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
            txtRoomNumber = new TextBox { Location = new Point(16, y + 19), Size = new Size(150, 24) };
            pnlLeft.Controls.Add(txtRoomNumber);

            pnlLeft.Controls.Add(MakeLabel("Bed Capacity *", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(176, y)));
            txtCapacity = new TextBox { Location = new Point(176, y + 19), Size = new Size(150, 24), Text = "4" };
            pnlLeft.Controls.Add(txtCapacity);
            y += 52;

            pnlLeft.Controls.Add(MakeLabel("Monthly Hostel Rent (Rs) *", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
            txtRent = new TextBox { Location = new Point(16, y + 19), Size = new Size(310, 24), Text = "12000" };
            pnlLeft.Controls.Add(txtRent);
            y += 55;

            btnAddRoom = CreateButton("➕ Add Room", darkEmerald, new Point(16, y), new Size(150, 34), BtnAddRoom_Click);
            pnlLeft.Controls.Add(btnAddRoom);

            btnUpdateRoom = CreateButton("✏️ Update Room", navy, new Point(176, y), new Size(150, 34), BtnUpdateRoom_Click);
            btnUpdateRoom.Enabled = false;
            pnlLeft.Controls.Add(btnUpdateRoom);
            y += 42;

            btnDeleteRoom = CreateButton("🗑️ Delete Room", gold, new Point(16, y), new Size(150, 34), BtnDeleteRoom_Click);
            btnDeleteRoom.Enabled = false;
            pnlLeft.Controls.Add(btnDeleteRoom);

            btnClearRoom = CreateButton("🔄 Clear", Color.FromArgb(71, 85, 105), new Point(176, y), new Size(150, 34), (s, e) => ClearForm());
            pnlLeft.Controls.Add(btnClearRoom);
            y += 52;

            // Hostel Student Admission / Vacate Section
            pnlLeft.Controls.Add(new Panel { Location = new Point(16, y), Size = new Size(310, 2), BackColor = Color.FromArgb(226, 232, 240) });
            y += 10;
            pnlLeft.Controls.Add(MakeLabel("Admit / Vacate Hostel Student", new Font("Segoe UI", 10F, FontStyle.Bold), darkEmerald, new Point(16, y)));
            y += 25;

            pnlLeft.Controls.Add(MakeLabel("Select Student:", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
            cmbStudentAssign = new ComboBox { Location = new Point(16, y + 19), Size = new Size(310, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            pnlLeft.Controls.Add(cmbStudentAssign);
            y += 50;

            pnlLeft.Controls.Add(MakeLabel("Select Hostel Room:", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
            cmbRoomAssign = new ComboBox { Location = new Point(16, y + 19), Size = new Size(310, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            pnlLeft.Controls.Add(cmbRoomAssign);
            y += 52;

            btnAssignHostel = CreateButton("🏨 Admit to Hostel", darkEmerald, new Point(16, y), new Size(150, 35), BtnAssignHostel_Click);
            pnlLeft.Controls.Add(btnAssignHostel);

            btnVacateHostel = CreateButton("🚪 Vacate Hostel", gold, new Point(176, y), new Size(150, 35), BtnVacateHostel_Click);
            pnlLeft.Controls.Add(btnVacateHostel);

            // Right Card: Top Grid (Rooms) + Bottom Grid (Hostelized Students List)
            Panel pnlRight = new Panel
            {
                Location = new Point(380, 76),
                Size = new Size(700, 575),
                BackColor = cardWhite,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(pnlRight);
            pnlRight.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 4, BackColor = emerald });

            pnlRight.Controls.Add(MakeLabel("Hostel Rooms & Bed Occupancy", new Font("Segoe UI", 10F, FontStyle.Bold), navy, new Point(18, 12)));
            dgvRooms = CreateGrid(new Point(18, 36), new Size(664, 210));
            dgvRooms.CellClick += DgvRooms_CellClick;
            pnlRight.Controls.Add(dgvRooms);

            pnlRight.Controls.Add(MakeLabel("Hostelized Students List (Currently Residing in Campus Hostels)", new Font("Segoe UI", 10F, FontStyle.Bold), darkEmerald, new Point(18, 258)));
            txtSearchHostel = new TextBox { Location = new Point(450, 255), Size = new Size(232, 24) };
            txtSearchHostel.TextChanged += (s, e) => LoadHostelizedStudents();
            pnlRight.Controls.Add(txtSearchHostel);

            dgvHostelizedStudents = CreateGrid(new Point(18, 286), new Size(664, 270));
            dgvHostelizedStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlRight.Controls.Add(dgvHostelizedStudents);
        }

        private DataGridView CreateGrid(Point loc, Size size)
        {
            DataGridView g = new DataGridView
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
                ColumnHeadersHeight = 32,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            g.RowTemplate.Height = 29;
            g.ColumnHeadersDefaultCellStyle.BackColor = darkNavy;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            g.DefaultCellStyle.Font = new Font("Segoe UI", 8.8F);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            return g;
        }

        private Button CreateButton(string text, Color bg, Point loc, Size size, EventHandler onClick)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = bg,
                FlatStyle = FlatStyle.Flat,
                Location = loc,
                Size = size,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;
            return btn;
        }

        private void LoadRoomsData()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    string sql = @"SELECT h.HostelID,
                                          h.RoomNumber AS [Room No],
                                          h.HostelName AS [Hostel Block],
                                          CAST(COUNT(s.StudentID) AS VARCHAR) + ' / ' + CAST(h.BedCapacity AS VARCHAR) AS [Occupied / Capacity],
                                          h.MonthlyRent AS [Monthly Rent (Rs)],
                                          h.BedCapacity
                                   FROM Hostels h
                                   LEFT JOIN Students s ON h.HostelID = s.HostelID
                                   GROUP BY h.HostelID, h.RoomNumber, h.HostelName, h.BedCapacity, h.MonthlyRent
                                   ORDER BY h.RoomNumber ASC";

                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvRooms.DataSource = dt;
                    if (dgvRooms.Columns.Contains("HostelID")) dgvRooms.Columns["HostelID"].Visible = false;
                    if (dgvRooms.Columns.Contains("BedCapacity")) dgvRooms.Columns["BedCapacity"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading hostel rooms: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadHostelizedStudents()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    string sql = @"SELECT s.RollNumber AS [Roll No],
                                          s.FullName AS [Student Name],
                                          s.Gender,
                                          d.DepartmentName AS [Department],
                                          h.RoomNumber AS [Room No],
                                          h.HostelName AS [Hostel Block],
                                          h.MonthlyRent AS [Rent (Rs)],
                                          s.FeeStatus AS [Fee Status]
                                   FROM Students s
                                   INNER JOIN Hostels h ON s.HostelID = h.HostelID
                                   INNER JOIN Departments d ON s.DepartmentID = d.DepartmentID
                                   WHERE s.FullName LIKE @q OR s.RollNumber LIKE @q OR h.RoomNumber LIKE @q
                                   ORDER BY h.RoomNumber, s.RollNumber";

                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    da.SelectCommand.Parameters.AddWithValue("@q", "%" + txtSearchHostel.Text.Trim() + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvHostelizedStudents.DataSource = dt;
                    lblHostelCount.Text = $"Hostelized Students: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading hostelized students: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDropdowns()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    SqlDataAdapter daStu = new SqlDataAdapter("SELECT StudentID, RollNumber + ' - ' + FullName + ' (' + Gender + ')' AS DisplayStu FROM Students ORDER BY RollNumber", con);
                    DataTable dtStu = new DataTable();
                    daStu.Fill(dtStu);
                    cmbStudentAssign.DataSource = dtStu;
                    cmbStudentAssign.DisplayMember = "DisplayStu";
                    cmbStudentAssign.ValueMember = "StudentID";

                    SqlDataAdapter daRoom = new SqlDataAdapter("SELECT HostelID, RoomNumber + ' - ' + HostelName + ' (Rs. ' + CAST(MonthlyRent AS VARCHAR) + ')' AS DisplayRoom FROM Hostels ORDER BY RoomNumber", con);
                    DataTable dtRoom = new DataTable();
                    daRoom.Fill(dtRoom);
                    cmbRoomAssign.DataSource = dtRoom;
                    cmbRoomAssign.DisplayMember = "DisplayRoom";
                    cmbRoomAssign.ValueMember = "HostelID";
                }
            }
            catch { }
        }

        private void BtnAddRoom_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text) || !int.TryParse(txtCapacity.Text, out int cap) || !decimal.TryParse(txtRent.Text, out decimal rent))
            {
                MessageBox.Show("Please enter valid Room Number, Bed Capacity, and Monthly Rent.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO Hostels (HostelName, RoomNumber, BedCapacity, MonthlyRent) VALUES (@hname, @rno, @cap, @rent)", con);
                    cmd.Parameters.AddWithValue("@hname", cmbHostelName.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@rno", txtRoomNumber.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@cap", cap);
                    cmd.Parameters.AddWithValue("@rent", rent);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Hostel room added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadRoomsData();
                LoadDropdowns();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("This Room Number already exists.", "Duplicate Room", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdateRoom_Click(object sender, EventArgs e)
        {
            if (selectedHostelID == 0 || !int.TryParse(txtCapacity.Text, out int cap) || !decimal.TryParse(txtRent.Text, out decimal rent)) return;
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Hostels SET HostelName=@hname, RoomNumber=@rno, BedCapacity=@cap, MonthlyRent=@rent WHERE HostelID=@id", con);
                    cmd.Parameters.AddWithValue("@hname", cmbHostelName.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@rno", txtRoomNumber.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@cap", cap);
                    cmd.Parameters.AddWithValue("@rent", rent);
                    cmd.Parameters.AddWithValue("@id", selectedHostelID);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Hostel room updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadRoomsData();
                LoadHostelizedStudents();
                LoadDropdowns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteRoom_Click(object sender, EventArgs e)
        {
            if (selectedHostelID == 0) return;
            if (MessageBox.Show("Are you sure you want to delete this hostel room?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    SqlCommand chk = new SqlCommand("SELECT COUNT(*) FROM Students WHERE HostelID=@id", con);
                    chk.Parameters.AddWithValue("@id", selectedHostelID);
                    int count = Convert.ToInt32(chk.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show($"Cannot delete this room because {count} student(s) are currently residing in it.", "Foreign Key Protection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    SqlCommand cmd = new SqlCommand("DELETE FROM Hostels WHERE HostelID=@id", con);
                    cmd.Parameters.AddWithValue("@id", selectedHostelID);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Hostel room deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadRoomsData();
                LoadDropdowns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAssignHostel_Click(object sender, EventArgs e)
        {
            if (cmbStudentAssign.SelectedValue == null || cmbRoomAssign.SelectedValue == null) return;
            int stuId = Convert.ToInt32(cmbStudentAssign.SelectedValue);
            int roomId = Convert.ToInt32(cmbRoomAssign.SelectedValue);

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    SqlCommand capCmd = new SqlCommand("SELECT BedCapacity - (SELECT COUNT(*) FROM Students WHERE HostelID=@hid) FROM Hostels WHERE HostelID=@hid", con);
                    capCmd.Parameters.AddWithValue("@hid", roomId);
                    int freeBeds = Convert.ToInt32(capCmd.ExecuteScalar());
                    if (freeBeds <= 0)
                    {
                        MessageBox.Show("This hostel room has no vacant beds remaining.", "Room Full", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    SqlCommand cmd = new SqlCommand("UPDATE Students SET HostelID=@hid WHERE StudentID=@sid", con);
                    cmd.Parameters.AddWithValue("@hid", roomId);
                    cmd.Parameters.AddWithValue("@sid", stuId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Student admitted to hostel room successfully!", "Admitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoomsData();
                LoadHostelizedStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnVacateHostel_Click(object sender, EventArgs e)
        {
            if (cmbStudentAssign.SelectedValue == null) return;
            int stuId = Convert.ToInt32(cmbStudentAssign.SelectedValue);

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Students SET HostelID=NULL WHERE StudentID=@sid", con);
                    cmd.Parameters.AddWithValue("@sid", stuId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Student vacated from hostel successfully!", "Vacated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoomsData();
                LoadHostelizedStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvRooms.Rows[e.RowIndex];
            selectedHostelID = Convert.ToInt32(row.Cells["HostelID"].Value);
            cmbHostelName.SelectedItem = row.Cells["Hostel Block"].Value.ToString();
            txtRoomNumber.Text = row.Cells["Room No"].Value.ToString();
            txtCapacity.Text = row.Cells["BedCapacity"].Value.ToString();
            txtRent.Text = row.Cells["Monthly Rent (Rs)"].Value.ToString();

            btnAddRoom.Enabled = false;
            btnUpdateRoom.Enabled = true;
            btnDeleteRoom.Enabled = true;
        }

        private void ClearForm()
        {
            selectedHostelID = 0;
            txtRoomNumber.Clear();
            txtCapacity.Text = "4";
            txtRent.Text = "12000";
            btnAddRoom.Enabled = true;
            btnUpdateRoom.Enabled = false;
            btnDeleteRoom.Enabled = false;
        }
    }
}