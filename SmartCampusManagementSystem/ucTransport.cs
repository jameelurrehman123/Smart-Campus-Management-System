using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCampusManagementSystem
{
    public partial class ucTransport : UserControl
    {
        private readonly Color darkNavy = Color.FromArgb(15, 23, 42);
        private readonly Color navy = Color.FromArgb(30, 58, 138);
        private readonly Color emerald = Color.FromArgb(16, 185, 129);
        private readonly Color darkEmerald = Color.FromArgb(5, 150, 105);
        private readonly Color gold = Color.FromArgb(217, 119, 6);
        private readonly Color bgLight = Color.FromArgb(244, 247, 250);
        private readonly Color cardWhite = Color.White;
        private readonly Color textDark = Color.FromArgb(15, 23, 42);

        private TextBox txtRouteNumber, txtBusNumber, txtRouteAreas, txtMorning, txtReturn, txtDriverName, txtDriverPhone, txtFee, txtSeats, txtSearch;
        private ComboBox cmbAssignStudent, cmbAssignRoute;
        private Button btnAdd, btnUpdate, btnDelete, btnClear, btnAssignBus, btnRemoveBus;
        private DataGridView dgvTransport;
        private Label lblCount;
        private int selectedTransportID = 0;

        public ucTransport()
        {
            SetupUI();
            LoadTransportData();
            LoadAssignmentDropdowns();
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
            pnlHeader.Controls.Add(MakeLabel("🚌  Transport Management (Islamabad Routes, Timings & Student Allocation)", new Font("Segoe UI", 12.5F, FontStyle.Bold), darkNavy, new Point(16, 12)));

            lblCount = MakeLabel("Total Routes: 0", new Font("Segoe UI", 9.5F, FontStyle.Bold), darkEmerald, new Point(910, 16));
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlHeader.Controls.Add(lblCount);

            // Left Card: Route Form
            Panel pnlForm = new Panel
            {
                Location = new Point(20, 76),
                Size = new Size(345, 575),
                BackColor = cardWhite
            };
            this.Controls.Add(pnlForm);
            pnlForm.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 4, BackColor = navy });
            pnlForm.Controls.Add(MakeLabel("Route & Bus Details", new Font("Segoe UI", 10.5F, FontStyle.Bold), navy, new Point(16, 12)));

            int y = 42;
            pnlForm.Controls.Add(MakeLabel("Route No * (e.g. Route-09)", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
            txtRouteNumber = new TextBox { Location = new Point(16, y + 19), Size = new Size(150, 24) };
            pnlForm.Controls.Add(txtRouteNumber);

            pnlForm.Controls.Add(MakeLabel("Bus No * (e.g. ICT-109)", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(176, y)));
            txtBusNumber = new TextBox { Location = new Point(176, y + 19), Size = new Size(150, 24) };
            pnlForm.Controls.Add(txtBusNumber);
            y += 50;

            pnlForm.Controls.Add(MakeLabel("Islamabad Areas / Stops *", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
            txtRouteAreas = new TextBox { Location = new Point(16, y + 19), Size = new Size(310, 24) };
            pnlForm.Controls.Add(txtRouteAreas);
            y += 50;

            pnlForm.Controls.Add(MakeLabel("Morning Pickup *", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
            txtMorning = new TextBox { Location = new Point(16, y + 19), Size = new Size(150, 24), Text = "07:15 AM" };
            pnlForm.Controls.Add(txtMorning);

            pnlForm.Controls.Add(MakeLabel("Return Departure *", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(176, y)));
            txtReturn = new TextBox { Location = new Point(176, y + 19), Size = new Size(150, 24), Text = "02:15 PM" };
            pnlForm.Controls.Add(txtReturn);
            y += 50;

            pnlForm.Controls.Add(MakeLabel("Driver Name *", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
            txtDriverName = new TextBox { Location = new Point(16, y + 19), Size = new Size(150, 24) };
            pnlForm.Controls.Add(txtDriverName);

            pnlForm.Controls.Add(MakeLabel("Driver Phone *", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(176, y)));
            txtDriverPhone = new TextBox { Location = new Point(176, y + 19), Size = new Size(150, 24) };
            pnlForm.Controls.Add(txtDriverPhone);
            y += 50;

            pnlForm.Controls.Add(MakeLabel("Monthly Fee (Rs) *", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
            txtFee = new TextBox { Location = new Point(16, y + 19), Size = new Size(150, 24), Text = "4500" };
            pnlForm.Controls.Add(txtFee);

            pnlForm.Controls.Add(MakeLabel("Total Seats *", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(176, y)));
            txtSeats = new TextBox { Location = new Point(176, y + 19), Size = new Size(150, 24), Text = "45" };
            pnlForm.Controls.Add(txtSeats);
            y += 55;

            btnAdd = CreateButton("➕ Add Route", darkEmerald, new Point(16, y), new Size(150, 34), BtnAdd_Click);
            pnlForm.Controls.Add(btnAdd);

            btnUpdate = CreateButton("✏️ Update", navy, new Point(176, y), new Size(150, 34), BtnUpdate_Click);
            btnUpdate.Enabled = false;
            pnlForm.Controls.Add(btnUpdate);
            y += 42;

            btnDelete = CreateButton("🗑️ Delete", gold, new Point(16, y), new Size(150, 34), BtnDelete_Click);
            btnDelete.Enabled = false;
            pnlForm.Controls.Add(btnDelete);

            btnClear = CreateButton("🔄 Clear", Color.FromArgb(71, 85, 105), new Point(176, y), new Size(150, 34), (s, e) => ClearForm());
            pnlForm.Controls.Add(btnClear);
            y += 50;

            // Student Transport Allocation Box
            pnlForm.Controls.Add(new Panel { Location = new Point(16, y), Size = new Size(310, 2), BackColor = Color.FromArgb(226, 232, 240) });
            y += 8;
            pnlForm.Controls.Add(MakeLabel("Assign / Remove Student Transport", new Font("Segoe UI", 10F, FontStyle.Bold), darkEmerald, new Point(16, y)));
            y += 24;

            cmbAssignStudent = new ComboBox { Location = new Point(16, y), Size = new Size(310, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            pnlForm.Controls.Add(cmbAssignStudent);
            y += 32;

            cmbAssignRoute = new ComboBox { Location = new Point(16, y), Size = new Size(310, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            pnlForm.Controls.Add(cmbAssignRoute);
            y += 34;

            btnAssignBus = CreateButton("✅ Assign Bus", darkEmerald, new Point(16, y), new Size(150, 32), BtnAssignBus_Click);
            pnlForm.Controls.Add(btnAssignBus);

            btnRemoveBus = CreateButton("❌ Remove Bus", gold, new Point(176, y), new Size(150, 32), BtnRemoveBus_Click);
            pnlForm.Controls.Add(btnRemoveBus);

            // Right Card: Routes Grid
            Panel pnlRight = new Panel
            {
                Location = new Point(380, 76),
                Size = new Size(700, 575),
                BackColor = cardWhite,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(pnlRight);
            pnlRight.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 4, BackColor = emerald });

            pnlRight.Controls.Add(MakeLabel("🔍 Search Route (Route No / Islamabad Area / Bus No / Driver):", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, 14)));
            txtSearch = new TextBox { Location = new Point(18, 36), Size = new Size(420, 25) };
            txtSearch.TextChanged += (s, e) => LoadTransportData();
            pnlRight.Controls.Add(txtSearch);

            dgvTransport = new DataGridView
            {
                Location = new Point(18, 74),
                Size = new Size(664, 482),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 36,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            dgvTransport.RowTemplate.Height = 32;
            dgvTransport.ColumnHeadersDefaultCellStyle.BackColor = darkNavy;
            dgvTransport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTransport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvTransport.DefaultCellStyle.Font = new Font("Segoe UI", 8.8F);
            dgvTransport.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvTransport.CellClick += DgvTransport_CellClick;
            pnlRight.Controls.Add(dgvTransport);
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

        private void LoadTransportData()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    string sql = @"SELECT t.TransportID,
                                          t.RouteNumber AS [Route],
                                          t.BusNumber AS [Bus No],
                                          t.RouteAreas AS [Islamabad Areas],
                                          t.MorningTiming AS [Morning],
                                          t.ReturnTiming AS [Return],
                                          t.DriverName AS [Driver],
                                          t.DriverPhone AS [Phone],
                                          t.MonthlyFee AS [Fee (Rs)],
                                          CAST(COUNT(s.StudentID) AS VARCHAR) + ' / ' + CAST(t.TotalSeats AS VARCHAR) AS [Seats],
                                          t.TotalSeats
                                   FROM Transport t
                                   LEFT JOIN Students s ON t.TransportID = s.TransportID
                                   WHERE t.RouteNumber LIKE @q OR t.BusNumber LIKE @q OR t.RouteAreas LIKE @q OR t.DriverName LIKE @q
                                   GROUP BY t.TransportID, t.RouteNumber, t.BusNumber, t.RouteAreas, t.MorningTiming, t.ReturnTiming, t.DriverName, t.DriverPhone, t.MonthlyFee, t.TotalSeats
                                   ORDER BY t.RouteNumber ASC";

                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    da.SelectCommand.Parameters.AddWithValue("@q", "%" + txtSearch.Text.Trim() + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTransport.DataSource = dt;
                    if (dgvTransport.Columns.Contains("TransportID")) dgvTransport.Columns["TransportID"].Visible = false;
                    if (dgvTransport.Columns.Contains("TotalSeats")) dgvTransport.Columns["TotalSeats"].Visible = false;
                    lblCount.Text = $"Total Routes: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transport routes: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAssignmentDropdowns()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    SqlDataAdapter daStu = new SqlDataAdapter("SELECT StudentID, RollNumber + ' - ' + FullName AS DisplayStu FROM Students ORDER BY RollNumber", con);
                    DataTable dtStu = new DataTable();
                    daStu.Fill(dtStu);
                    cmbAssignStudent.DataSource = dtStu;
                    cmbAssignStudent.DisplayMember = "DisplayStu";
                    cmbAssignStudent.ValueMember = "StudentID";

                    SqlDataAdapter daRoute = new SqlDataAdapter("SELECT TransportID, RouteNumber + ' (' + BusNumber + ') - Rs. ' + CAST(MonthlyFee AS VARCHAR) AS DisplayRoute FROM Transport ORDER BY RouteNumber", con);
                    DataTable dtRoute = new DataTable();
                    daRoute.Fill(dtRoute);
                    cmbAssignRoute.DataSource = dtRoute;
                    cmbAssignRoute.DisplayMember = "DisplayRoute";
                    cmbAssignRoute.ValueMember = "TransportID";
                }
            }
            catch { }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtRouteNumber.Text) || string.IsNullOrWhiteSpace(txtBusNumber.Text) || string.IsNullOrWhiteSpace(txtRouteAreas.Text))
            {
                MessageBox.Show("Please enter Route Number, Bus Number, and Islamabad Route Areas.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(txtFee.Text.Trim(), out decimal fee) || fee < 0)
            {
                MessageBox.Show("Please enter a valid Monthly Fee.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtSeats.Text.Trim(), out int seats) || seats <= 0)
            {
                MessageBox.Show("Please enter valid Total Seats.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"INSERT INTO Transport (RouteNumber, BusNumber, RouteAreas, MorningTiming, ReturnTiming, DriverName, DriverPhone, MonthlyFee, TotalSeats)
                                   VALUES (@rno, @bno, @areas, @morn, @ret, @dname, @dphone, @fee, @seats)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@rno", txtRouteNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@bno", txtBusNumber.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@areas", txtRouteAreas.Text.Trim());
                    cmd.Parameters.AddWithValue("@morn", txtMorning.Text.Trim());
                    cmd.Parameters.AddWithValue("@ret", txtReturn.Text.Trim());
                    cmd.Parameters.AddWithValue("@dname", txtDriverName.Text.Trim());
                    cmd.Parameters.AddWithValue("@dphone", txtDriverPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@fee", Convert.ToDecimal(txtFee.Text.Trim()));
                    cmd.Parameters.AddWithValue("@seats", Convert.ToInt32(txtSeats.Text.Trim()));
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Transport route added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadTransportData();
                LoadAssignmentDropdowns();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Route Number or Bus Number already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedTransportID == 0 || !ValidateForm()) return;
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"UPDATE Transport SET RouteNumber=@rno, BusNumber=@bno, RouteAreas=@areas,
                                   MorningTiming=@morn, ReturnTiming=@ret, DriverName=@dname, DriverPhone=@dphone,
                                   MonthlyFee=@fee, TotalSeats=@seats WHERE TransportID=@id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@rno", txtRouteNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@bno", txtBusNumber.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@areas", txtRouteAreas.Text.Trim());
                    cmd.Parameters.AddWithValue("@morn", txtMorning.Text.Trim());
                    cmd.Parameters.AddWithValue("@ret", txtReturn.Text.Trim());
                    cmd.Parameters.AddWithValue("@dname", txtDriverName.Text.Trim());
                    cmd.Parameters.AddWithValue("@dphone", txtDriverPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@fee", Convert.ToDecimal(txtFee.Text.Trim()));
                    cmd.Parameters.AddWithValue("@seats", Convert.ToInt32(txtSeats.Text.Trim()));
                    cmd.Parameters.AddWithValue("@id", selectedTransportID);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Transport route updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadTransportData();
                LoadAssignmentDropdowns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedTransportID == 0) return;
            if (MessageBox.Show("Are you sure you want to delete this transport route?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    SqlCommand chk = new SqlCommand("SELECT COUNT(*) FROM Students WHERE TransportID=@id", con);
                    chk.Parameters.AddWithValue("@id", selectedTransportID);
                    int count = Convert.ToInt32(chk.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show($"Cannot delete this route because {count} student(s) are currently assigned to it.", "Foreign Key Protection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    SqlCommand cmd = new SqlCommand("DELETE FROM Transport WHERE TransportID=@id", con);
                    cmd.Parameters.AddWithValue("@id", selectedTransportID);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Transport route deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadTransportData();
                LoadAssignmentDropdowns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAssignBus_Click(object sender, EventArgs e)
        {
            if (cmbAssignStudent.SelectedValue == null || cmbAssignRoute.SelectedValue == null) return;
            int stuId = Convert.ToInt32(cmbAssignStudent.SelectedValue);
            int routeId = Convert.ToInt32(cmbAssignRoute.SelectedValue);

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    SqlCommand capCmd = new SqlCommand("SELECT TotalSeats - (SELECT COUNT(*) FROM Students WHERE TransportID=@tid) FROM Transport WHERE TransportID=@tid", con);
                    capCmd.Parameters.AddWithValue("@tid", routeId);
                    int available = Convert.ToInt32(capCmd.ExecuteScalar());
                    if (available <= 0)
                    {
                        MessageBox.Show("This bus has reached full seat capacity.", "Capacity Full", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    SqlCommand cmd = new SqlCommand("UPDATE Students SET TransportID=@tid WHERE StudentID=@sid", con);
                    cmd.Parameters.AddWithValue("@tid", routeId);
                    cmd.Parameters.AddWithValue("@sid", stuId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Student assigned to transport route successfully!", "Assigned", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTransportData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Assignment Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRemoveBus_Click(object sender, EventArgs e)
        {
            if (cmbAssignStudent.SelectedValue == null) return;
            int stuId = Convert.ToInt32(cmbAssignStudent.SelectedValue);
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Students SET TransportID=NULL WHERE StudentID=@sid", con);
                    cmd.Parameters.AddWithValue("@sid", stuId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Student removed from transport service.", "Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTransportData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvTransport_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvTransport.Rows[e.RowIndex];
            selectedTransportID = Convert.ToInt32(row.Cells["TransportID"].Value);
            txtRouteNumber.Text = row.Cells["Route"].Value.ToString();
            txtBusNumber.Text = row.Cells["Bus No"].Value.ToString();
            txtRouteAreas.Text = row.Cells["Islamabad Areas"].Value.ToString();
            txtMorning.Text = row.Cells["Morning"].Value.ToString();
            txtReturn.Text = row.Cells["Return"].Value.ToString();
            txtDriverName.Text = row.Cells["Driver"].Value.ToString();
            txtDriverPhone.Text = row.Cells["Phone"].Value.ToString();
            txtFee.Text = row.Cells["Fee (Rs)"].Value.ToString();
            txtSeats.Text = row.Cells["TotalSeats"].Value.ToString();

            btnAdd.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void ClearForm()
        {
            selectedTransportID = 0;
            txtRouteNumber.Clear();
            txtBusNumber.Clear();
            txtRouteAreas.Clear();
            txtMorning.Text = "07:15 AM";
            txtReturn.Text = "02:15 PM";
            txtDriverName.Clear();
            txtDriverPhone.Clear();
            txtFee.Text = "4500";
            txtSeats.Text = "45";
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }
    }
}