using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCampusManagementSystem
{
    public partial class ucFees : UserControl
    {
        private readonly Color darkNavy = Color.FromArgb(15, 23, 42);
        private readonly Color navy = Color.FromArgb(30, 58, 138);
        private readonly Color emerald = Color.FromArgb(16, 185, 129);
        private readonly Color darkEmerald = Color.FromArgb(5, 150, 105);
        private readonly Color gold = Color.FromArgb(217, 119, 6);
        private readonly Color bgLight = Color.FromArgb(244, 247, 250);
        private readonly Color cardWhite = Color.White;
        private readonly Color textDark = Color.FromArgb(15, 23, 42);

        private string userRole = "Admin";
        private int currentStudentID = 0;

        private Panel pnlForm;
        private ComboBox cmbStudent, cmbFeeMonth, cmbPaymentMethod, cmbStatus, cmbFilterStatus;
        private TextBox txtChallanNo, txtTuition, txtHostelFee, txtTransportFee, txtTotal, txtPaidAmount, txtSearch;
        private Button btnGenerate, btnMarkPaid, btnDelete, btnClear;
        private DataGridView dgvFees;
        private Label lblCount, lblStudentFeeBanner;
        private int selectedFeeID = 0;

        public ucFees()
        {
            userRole = string.IsNullOrEmpty(Session.Role) ? "Admin" : Session.Role;
            LoadStudentID();
            SetupUI();
            LoadDropdowns();
            LoadFeesData();
        }

        private void LoadStudentID()
        {
            try
            {
                if (userRole != "Student" || string.IsNullOrEmpty(Session.FullName)) return;
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT ISNULL(StudentID, 0) FROM Users WHERE FullName=@fname", con);
                    cmd.Parameters.AddWithValue("@fname", Session.FullName);
                    object res = cmd.ExecuteScalar();
                    if (res != null) currentStudentID = Convert.ToInt32(res);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading student profile: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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

            Panel pnlHeader = new Panel
            {
                Location = new Point(20, 14),
                Size = new Size(1060, 50),
                BackColor = cardWhite,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(pnlHeader);
            pnlHeader.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 5, BackColor = emerald });

            string title = userRole == "Admin"
                ? "💳  Online Fee Management (Challans, Hostel/Transport Auto-Billing & Payment Status)"
                : "💳  My Fee Status & Online Payment History";
            pnlHeader.Controls.Add(MakeLabel(title, new Font("Segoe UI", 12.5F, FontStyle.Bold), darkNavy, new Point(16, 12)));

            lblCount = MakeLabel("Total Challans: 0", new Font("Segoe UI", 9.5F, FontStyle.Bold), darkEmerald, new Point(900, 16));
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlHeader.Controls.Add(lblCount);

            int rightX = 20;
            int rightWidth = 1060;

            if (userRole == "Admin")
            {
                rightX = 380;
                rightWidth = 700;

                pnlForm = new Panel
                {
                    Location = new Point(20, 76),
                    Size = new Size(345, 575),
                    BackColor = cardWhite
                };
                this.Controls.Add(pnlForm);
                pnlForm.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 4, BackColor = navy });
                pnlForm.Controls.Add(MakeLabel("Generate / Verify Fee Challan", new Font("Segoe UI", 10.5F, FontStyle.Bold), navy, new Point(16, 12)));

                int y = 42;
                pnlForm.Controls.Add(MakeLabel("Select Student *", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
                cmbStudent = new ComboBox { Location = new Point(16, y + 19), Size = new Size(310, 25), DropDownStyle = ComboBoxStyle.DropDownList };
                cmbStudent.SelectedIndexChanged += CmbStudent_SelectedIndexChanged;
                pnlForm.Controls.Add(cmbStudent);
                y += 50;

                pnlForm.Controls.Add(MakeLabel("Challan No *", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
                txtChallanNo = new TextBox { Location = new Point(16, y + 19), Size = new Size(150, 24) };
                pnlForm.Controls.Add(txtChallanNo);

                pnlForm.Controls.Add(MakeLabel("Fee Month *", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(176, y)));
                cmbFeeMonth = new ComboBox { Location = new Point(176, y + 19), Size = new Size(150, 24), DropDownStyle = ComboBoxStyle.DropDownList };
                cmbFeeMonth.Items.AddRange(new string[] { "December 2026", "January 2027", "February 2027", "March 2027", "Spring 2027" });
                cmbFeeMonth.SelectedIndex = 0;
                pnlForm.Controls.Add(cmbFeeMonth);
                y += 50;

                pnlForm.Controls.Add(MakeLabel("Tuition Fee (Rs) *", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
                txtTuition = new TextBox { Location = new Point(16, y + 19), Size = new Size(150, 24), Text = "25000" };
                txtTuition.TextChanged += (s, e) => CalculateTotal();
                pnlForm.Controls.Add(txtTuition);

                pnlForm.Controls.Add(MakeLabel("Hostel Fee (Auto)", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(176, y)));
                txtHostelFee = new TextBox { Location = new Point(176, y + 19), Size = new Size(150, 24), Text = "0", ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
                pnlForm.Controls.Add(txtHostelFee);
                y += 50;

                pnlForm.Controls.Add(MakeLabel("Transport Fee (Auto)", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
                txtTransportFee = new TextBox { Location = new Point(16, y + 19), Size = new Size(150, 24), Text = "0", ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
                pnlForm.Controls.Add(txtTransportFee);

                pnlForm.Controls.Add(MakeLabel("Total Payable (Rs)", new Font("Segoe UI", 8.5F, FontStyle.Bold), darkNavy, new Point(176, y)));
                txtTotal = new TextBox { Location = new Point(176, y + 19), Size = new Size(150, 24), ReadOnly = true, BackColor = Color.FromArgb(236, 253, 245), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
                pnlForm.Controls.Add(txtTotal);
                y += 50;

                pnlForm.Controls.Add(MakeLabel("Paid Amount (Rs)", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
                txtPaidAmount = new TextBox { Location = new Point(16, y + 19), Size = new Size(150, 24), Text = "0" };
                pnlForm.Controls.Add(txtPaidAmount);

                pnlForm.Controls.Add(MakeLabel("Payment Method", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(176, y)));
                cmbPaymentMethod = new ComboBox { Location = new Point(176, y + 19), Size = new Size(150, 24), DropDownStyle = ComboBoxStyle.DropDownList };
                cmbPaymentMethod.Items.AddRange(new string[] { "Online Transfer", "Bank Challan", "JazzCash / EasyPaisa", "Cash Counter" });
                cmbPaymentMethod.SelectedIndex = 0;
                pnlForm.Controls.Add(cmbPaymentMethod);
                y += 50;

                pnlForm.Controls.Add(MakeLabel("Fee Status *", new Font("Segoe UI", 8.5F, FontStyle.Bold), textDark, new Point(16, y)));
                cmbStatus = new ComboBox { Location = new Point(16, y + 19), Size = new Size(310, 25), DropDownStyle = ComboBoxStyle.DropDownList };
                cmbStatus.Items.AddRange(new string[] { "Paid", "Unpaid" });
                cmbStatus.SelectedIndex = 0;
                pnlForm.Controls.Add(cmbStatus);
                y += 56;

                btnGenerate = CreateButton("➕ Save Challan", darkEmerald, new Point(16, y), new Size(150, 36), BtnGenerate_Click);
                pnlForm.Controls.Add(btnGenerate);

                btnMarkPaid = CreateButton("✅ Update / Paid", navy, new Point(176, y), new Size(150, 36), BtnUpdateFee_Click);
                btnMarkPaid.Enabled = false;
                pnlForm.Controls.Add(btnMarkPaid);
                y += 44;

                btnDelete = CreateButton("🗑️ Delete", gold, new Point(16, y), new Size(150, 36), BtnDelete_Click);
                btnDelete.Enabled = false;
                pnlForm.Controls.Add(btnDelete);

                btnClear = CreateButton("🔄 Clear", Color.FromArgb(71, 85, 105), new Point(176, y), new Size(150, 36), (s, e) => ClearForm());
                pnlForm.Controls.Add(btnClear);
            }

            Panel pnlRight = new Panel
            {
                Location = new Point(rightX, 76),
                Size = new Size(rightWidth, 575),
                BackColor = cardWhite,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(pnlRight);
            pnlRight.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 4, BackColor = emerald });

            pnlRight.Controls.Add(MakeLabel("🔍 Search (Roll No / Student Name / Challan No):", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(18, 14)));
            txtSearch = new TextBox { Location = new Point(18, 36), Size = new Size(320, 25) };
            txtSearch.TextChanged += (s, e) => LoadFeesData();
            pnlRight.Controls.Add(txtSearch);

            pnlRight.Controls.Add(MakeLabel("Filter by Fee Status:", new Font("Segoe UI", 9F, FontStyle.Bold), textDark, new Point(360, 14)));
            cmbFilterStatus = new ComboBox { Location = new Point(360, 36), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFilterStatus.Items.AddRange(new string[] { "All Status", "Paid", "Unpaid" });
            cmbFilterStatus.SelectedIndex = 0;
            cmbFilterStatus.SelectedIndexChanged += (s, e) => LoadFeesData();
            pnlRight.Controls.Add(cmbFilterStatus);

            dgvFees = new DataGridView
            {
                Location = new Point(18, 74),
                Size = new Size(rightWidth - 36, 445),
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
            dgvFees.RowTemplate.Height = 32;
            dgvFees.ColumnHeadersDefaultCellStyle.BackColor = darkNavy;
            dgvFees.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFees.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvFees.DefaultCellStyle.Font = new Font("Segoe UI", 8.8F);
            dgvFees.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvFees.CellClick += DgvFees_CellClick;
            pnlRight.Controls.Add(dgvFees);

            lblStudentFeeBanner = MakeLabel("", new Font("Segoe UI", 10F, FontStyle.Bold), navy, new Point(18, 532));
            lblStudentFeeBanner.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pnlRight.Controls.Add(lblStudentFeeBanner);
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

        private void LoadDropdowns()
        {
            if (userRole != "Admin") return;
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT StudentID, RollNumber + ' - ' + FullName AS DisplayStu FROM Students ORDER BY RollNumber", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbStudent.DataSource = dt;
                    cmbStudent.DisplayMember = "DisplayStu";
                    cmbStudent.ValueMember = "StudentID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students list: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStudent.SelectedValue == null || !int.TryParse(cmbStudent.SelectedValue.ToString(), out int stuId)) return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"SELECT s.RollNumber,
                                          ISNULL(h.MonthlyRent, 0) AS HostelRent,
                                          ISNULL(t.MonthlyFee, 0) AS TransportFee
                                   FROM Students s
                                   LEFT JOIN Hostels h ON s.HostelID = h.HostelID
                                   LEFT JOIN Transport t ON s.TransportID = t.TransportID
                                   WHERE s.StudentID = @sid";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@sid", stuId);
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtChallanNo.Text = "CH-2027-" + dr["RollNumber"].ToString();
                            txtHostelFee.Text = dr["HostelRent"].ToString();
                            txtTransportFee.Text = dr["TransportFee"].ToString();
                            CalculateTotal();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading student fee details: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CalculateTotal()
        {
            decimal.TryParse(txtTuition.Text, out decimal t);
            decimal.TryParse(txtHostelFee.Text, out decimal h);
            decimal.TryParse(txtTransportFee.Text, out decimal tr);
            decimal total = t + h + tr;
            txtTotal.Text = total.ToString("0.00");
            if (selectedFeeID == 0) txtPaidAmount.Text = total.ToString("0.00");
        }

        private void LoadFeesData()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    string sql = @"SELECT f.FeeID,
                                          s.RollNumber AS [Roll No],
                                          s.FullName AS [Student Name],
                                          f.ChallanNo AS [Challan No],
                                          f.FeeMonth AS [Month],
                                          f.TuitionFee AS [Tuition],
                                          f.HostelFee AS [Hostel],
                                          f.TransportFee AS [Transport],
                                          f.TotalAmount AS [Total (Rs)],
                                          f.PaidAmount AS [Paid (Rs)],
                                          f.PaymentMethod AS [Method],
                                          f.Status,
                                          f.StudentID
                                   FROM Fees f
                                   INNER JOIN Students s ON f.StudentID = s.StudentID
                                   WHERE (s.RollNumber LIKE @q OR s.FullName LIKE @q OR f.ChallanNo LIKE @q)";

                    if (userRole == "Student")
                        sql += " AND f.StudentID = @sid";

                    if (cmbFilterStatus.SelectedIndex > 0)
                        sql += " AND f.Status = @st";

                    sql += " ORDER BY f.FeeID DESC";

                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    da.SelectCommand.Parameters.AddWithValue("@q", "%" + txtSearch.Text.Trim() + "%");
                    if (userRole == "Student")
                        da.SelectCommand.Parameters.AddWithValue("@sid", currentStudentID);
                    if (cmbFilterStatus.SelectedIndex > 0)
                        da.SelectCommand.Parameters.AddWithValue("@st", cmbFilterStatus.SelectedItem.ToString());

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvFees.DataSource = dt;

                    if (dgvFees.Columns.Contains("FeeID")) dgvFees.Columns["FeeID"].Visible = false;
                    if (dgvFees.Columns.Contains("StudentID")) dgvFees.Columns["StudentID"].Visible = false;
                    lblCount.Text = $"Total Challans: {dt.Rows.Count}";

                    if (userRole == "Student")
                    {
                        int unpaid = 0;
                        foreach (DataRow r in dt.Rows)
                            if (r["Status"].ToString() == "Unpaid") unpaid++;

                        lblStudentFeeBanner.Text = unpaid == 0
                            ? "Current Account Status: ALL FEES PAID (Clear)"
                            : $"Current Account Status: {unpaid} UNPAID CHALLAN(S) PENDING";
                        lblStudentFeeBanner.ForeColor = unpaid == 0 ? darkEmerald : gold;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading fee records: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            if (cmbStudent.SelectedValue == null || string.IsNullOrWhiteSpace(txtChallanNo.Text))
            {
                MessageBox.Show("Please select a student and enter a Challan Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string status = cmbStatus.SelectedItem.ToString();
                int studentId = Convert.ToInt32(cmbStudent.SelectedValue);
                decimal total = Convert.ToDecimal(txtTotal.Text);
                decimal paid = status == "Paid" ? total : Convert.ToDecimal(txtPaidAmount.Text);

                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        try
                        {
                            string sql = @"INSERT INTO Fees
                                               (StudentID, ChallanNo, FeeMonth, TuitionFee, HostelFee, TransportFee,
                                                TotalAmount, PaidAmount, PaymentMethod, PaymentDate, Status,
                                                FeeCategory, Amount, DueDate)
                                           VALUES
                                               (@sid, @cno, @month, @tuition, @hostel, @trans,
                                                @total, @paid, @method, GETDATE(), @status,
                                                'Monthly Challan', @amount, DATEADD(DAY, 10, GETDATE()))";

                            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
                            {
                                cmd.Parameters.AddWithValue("@sid", studentId);
                                cmd.Parameters.AddWithValue("@cno", txtChallanNo.Text.Trim().ToUpper());
                                cmd.Parameters.AddWithValue("@month", cmbFeeMonth.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@tuition", Convert.ToDecimal(txtTuition.Text));
                                cmd.Parameters.AddWithValue("@hostel", Convert.ToDecimal(txtHostelFee.Text));
                                cmd.Parameters.AddWithValue("@trans", Convert.ToDecimal(txtTransportFee.Text));
                                cmd.Parameters.AddWithValue("@total", total);
                                cmd.Parameters.AddWithValue("@paid", paid);
                                cmd.Parameters.AddWithValue("@method", cmbPaymentMethod.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@status", status);
                                cmd.Parameters.AddWithValue("@amount", total);
                                cmd.ExecuteNonQuery();
                            }

                            SyncStudentFeeStatus(con, tx, studentId);
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show($"Fee challan saved! Student Fee Status synced.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadFeesData();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("A fee challan already exists for this student and month (or duplicate Challan No).", "Duplicate Challan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdateFee_Click(object sender, EventArgs e)
        {
            if (selectedFeeID == 0 || cmbStudent.SelectedValue == null) return;
            try
            {
                string status = cmbStatus.SelectedItem.ToString();
                int studentId = Convert.ToInt32(cmbStudent.SelectedValue);
                decimal total = Convert.ToDecimal(txtTotal.Text);
                decimal paid = status == "Paid" ? total : Convert.ToDecimal(txtPaidAmount.Text);

                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        try
                        {
                            string sql = @"UPDATE Fees
                                           SET PaidAmount=@paid, PaymentMethod=@method, Status=@status, PaymentDate=GETDATE()
                                           WHERE FeeID=@id";
                            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
                            {
                                cmd.Parameters.AddWithValue("@paid", paid);
                                cmd.Parameters.AddWithValue("@method", cmbPaymentMethod.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@status", status);
                                cmd.Parameters.AddWithValue("@id", selectedFeeID);
                                cmd.ExecuteNonQuery();
                            }

                            SyncStudentFeeStatus(con, tx, studentId);
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show($"Fee record updated to '{status}' and synced with Student profile!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadFeesData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedFeeID == 0 || cmbStudent.SelectedValue == null) return;
            if (MessageBox.Show("Are you sure you want to delete this fee challan?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                int studentId = Convert.ToInt32(cmbStudent.SelectedValue);
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand cmd = new SqlCommand("DELETE FROM Fees WHERE FeeID=@id", con, tx))
                            {
                                cmd.Parameters.AddWithValue("@id", selectedFeeID);
                                cmd.ExecuteNonQuery();
                            }

                            SyncStudentFeeStatus(con, tx, studentId);
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
                MessageBox.Show("Fee challan deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadFeesData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SyncStudentFeeStatus(SqlConnection con, SqlTransaction tx, int studentId)
        {
            int unpaidCount = 0;
            using (SqlCommand countCmd = new SqlCommand("SELECT COUNT(*) FROM Fees WHERE StudentID=@sid AND Status='Unpaid'", con, tx))
            {
                countCmd.Parameters.AddWithValue("@sid", studentId);
                unpaidCount = Convert.ToInt32(countCmd.ExecuteScalar());
            }

            string newStatus = unpaidCount > 0 ? "Unpaid" : "Paid";
            using (SqlCommand updateCmd = new SqlCommand("UPDATE Students SET FeeStatus=@st WHERE StudentID=@sid", con, tx))
            {
                updateCmd.Parameters.AddWithValue("@st", newStatus);
                updateCmd.Parameters.AddWithValue("@sid", studentId);
                updateCmd.ExecuteNonQuery();
            }
        }

        private void DgvFees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || userRole != "Admin") return;
            DataGridViewRow row = dgvFees.Rows[e.RowIndex];
            selectedFeeID = Convert.ToInt32(row.Cells["FeeID"].Value);
            cmbStudent.SelectedValue = Convert.ToInt32(row.Cells["StudentID"].Value);
            txtChallanNo.Text = row.Cells["Challan No"].Value.ToString();
            cmbFeeMonth.SelectedItem = row.Cells["Month"].Value.ToString();
            txtTuition.Text = row.Cells["Tuition"].Value.ToString();
            txtHostelFee.Text = row.Cells["Hostel"].Value.ToString();
            txtTransportFee.Text = row.Cells["Transport"].Value.ToString();
            txtTotal.Text = row.Cells["Total (Rs)"].Value.ToString();
            txtPaidAmount.Text = row.Cells["Paid (Rs)"].Value.ToString();
            cmbPaymentMethod.SelectedItem = row.Cells["Method"].Value.ToString();
            cmbStatus.SelectedItem = row.Cells["Status"].Value.ToString();

            btnGenerate.Enabled = false;
            btnMarkPaid.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void ClearForm()
        {
            selectedFeeID = 0;
            txtTuition.Text = "25000";
            cmbStatus.SelectedIndex = 0;
            if (cmbStudent != null && cmbStudent.Items.Count > 0)
            {
                cmbStudent.SelectedIndex = 0;
                CmbStudent_SelectedIndexChanged(null, null);
            }
            if (btnGenerate != null) btnGenerate.Enabled = true;
            if (btnMarkPaid != null) btnMarkPaid.Enabled = false;
            if (btnDelete != null) btnDelete.Enabled = false;
        }
    }
}