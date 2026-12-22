using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCampusManagementSystem
{
    public partial class frmLogin : Form
    {
        private readonly Color darkNavy = Color.FromArgb(15, 23, 42);
        private readonly Color darkEmerald = Color.FromArgb(5, 150, 105);
        private readonly Color brightGold = Color.FromArgb(251, 191, 36);
        private readonly Color bgLight = Color.FromArgb(241, 245, 249);
        private readonly Color textDark = Color.FromArgb(15, 23, 42);
        private readonly Color textMuted = Color.FromArgb(100, 116, 139);

        private ComboBox cmbPortal;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnShowPass;
        private Label lblError;

        public frmLogin()
        {
            SetupLoginForm();
            BuildCleanLoginUI();
        }

        private void SetupLoginForm()
        {
            this.Text = "Punjab Group of Colleges — Sign In";
            this.Size = new Size(900, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = bgLight;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.DoubleBuffered = true;
        }

        private void BuildCleanLoginUI()
        {
            Panel pnlLeft = new Panel
            {
                Dock = DockStyle.Left,
                Width = 340,
                BackColor = darkNavy
            };
            this.Controls.Add(pnlLeft);
            pnlLeft.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 5, BackColor = brightGold });

            pnlLeft.Controls.Add(new Label
            {
                Text = "🎓",
                Font = new Font("Segoe UI", 42F),
                ForeColor = brightGold,
                Location = new Point(28, 50),
                AutoSize = true
            });

            pnlLeft.Controls.Add(new Label
            {
                Text = "PUNJAB GROUP\nOF COLLEGES",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(30, 135),
                Size = new Size(290, 65)
            });

            pnlLeft.Controls.Add(new Label
            {
                Text = "Role-Based Portal for Admin, Administration\n(Staff & Faculty) & Students.",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(32, 208),
                Size = new Size(285, 48)
            });

            Panel pnlRight = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            this.Controls.Add(pnlRight);
            pnlRight.BringToFront();

            pnlRight.Controls.Add(new Label
            {
                Text = "Sign In to Your Portal",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = darkNavy,
                Location = new Point(48, 36),
                AutoSize = true
            });

            pnlRight.Controls.Add(new Label
            {
                Text = "Select your portal and enter your credentials",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = textMuted,
                Location = new Point(50, 70),
                AutoSize = true
            });

            pnlRight.Controls.Add(new Label
            {
                Text = "Select Portal",
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(50, 114),
                AutoSize = true
            });

            cmbPortal = new ComboBox
            {
                Location = new Point(50, 136),
                Width = 440,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F)
            };
            cmbPortal.Items.AddRange(new object[]
            {
                "Admin Login",
                "Administration Login",
                "Student Portal Login"
            });
            cmbPortal.SelectedIndex = 0;
            pnlRight.Controls.Add(cmbPortal);

            pnlRight.Controls.Add(new Label
            {
                Text = "Username / Roll Number / Emp ID",
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(50, 182),
                AutoSize = true
            });

            txtUsername = new TextBox
            {
                Location = new Point(50, 204),
                Width = 440,
                Font = new Font("Segoe UI", 10.5F),
                Text = ""
            };
            pnlRight.Controls.Add(txtUsername);

            pnlRight.Controls.Add(new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(50, 250),
                AutoSize = true
            });

            txtPassword = new TextBox
            {
                Location = new Point(50, 272),
                Width = 385,
                Font = new Font("Segoe UI", 10.5F),
                UseSystemPasswordChar = true,
                Text = ""
            };
            pnlRight.Controls.Add(txtPassword);

            btnShowPass = new Button
            {
                Text = "👁️",
                Location = new Point(440, 271),
                Size = new Size(50, 29),
                FlatStyle = FlatStyle.Flat,
                BackColor = bgLight,
                Cursor = Cursors.Hand
            };
            btnShowPass.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnShowPass.Click += (s, e) =>
            {
                txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            };
            pnlRight.Controls.Add(btnShowPass);

            lblError = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.Crimson,
                Location = new Point(50, 310),
                Size = new Size(440, 22)
            };
            pnlRight.Controls.Add(lblError);

            Button btnLogin = new Button
            {
                Text = "SIGN IN",
                Location = new Point(50, 342),
                Size = new Size(440, 44),
                BackColor = darkEmerald,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += (s, e) => PerformLogin();
            pnlRight.Controls.Add(btnLogin);

            cmbPortal.SelectedIndexChanged += (s, e) =>
            {
                lblError.Text = "";
                txtUsername.Clear();
                txtPassword.Clear();
                txtUsername.Focus();
            };

            txtUsername.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) PerformLogin(); };
            txtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) PerformLogin(); };
        }

        private void PerformLogin()
        {
            lblError.Text = "";
            string uname = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();
            string selectedPortal = cmbPortal.SelectedItem?.ToString() ?? "Admin Login";

            if (string.IsNullOrEmpty(uname) || string.IsNullOrEmpty(pass))
            {
                lblError.Text = "Please enter both Username and Password.";
                return;
            }

            try
            {
                int userId = 0;
                bool needsHashUpgrade = false;
                bool mustChangePassword = false;

                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"SELECT TOP 1 UserID, Username, ISNULL([Password], '') AS PlainPass,
                                          PasswordHash, PasswordSalt, FullName, [Role],
                                          ISNULL(StudentID, 0) AS StudentID,
                                          ISNULL(TeacherID, 0) AS TeacherID,
                                          ISNULL(EmployeeID, 0) AS EmployeeID,
                                          ISNULL(IsActive, 1) AS IsActive,
                                          ISNULL(MustChangePassword, 0) AS MustChangePassword
                                   FROM Users
                                   WHERE Username = @u";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@u", uname);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                lblError.Text = "Invalid Username. Please check and try again.";
                                return;
                            }

                            if (!Convert.ToBoolean(dr["IsActive"]))
                            {
                                lblError.Text = "This account is deactivated. Contact System Admin.";
                                return;
                            }

                            userId = Convert.ToInt32(dr["UserID"]);
                            string plainPass = dr["PlainPass"]?.ToString() ?? "";
                            string dbHash = dr["PasswordHash"]?.ToString() ?? "";
                            string dbSalt = dr["PasswordSalt"]?.ToString() ?? "";
                            string role = dr["Role"]?.ToString() ?? "Admin";
                            mustChangePassword = Convert.ToBoolean(dr["MustChangePassword"]);

                            if (selectedPortal == "Admin Login" && role != "Admin")
                            {
                                lblError.Text = "Only System Admin accounts can sign in here.";
                                return;
                            }
                            if (selectedPortal == "Student Portal Login" && role != "Student")
                            {
                                lblError.Text = "Please use Student Roll Number & Password for Student Portal.";
                                return;
                            }
                            if (selectedPortal == "Administration Login" && (role == "Student" || role == "Admin"))
                            {
                                lblError.Text = role == "Admin"
                                    ? "System Admin must sign in via 'Admin Login'."
                                    : "Students must sign in via 'Student Portal Login'.";
                                return;
                            }

                            if (string.IsNullOrEmpty(dbHash) || string.IsNullOrEmpty(dbSalt))
                            {
                                if (!string.IsNullOrEmpty(plainPass) && plainPass != "***HASHED***" && plainPass == pass)
                                {
                                    needsHashUpgrade = true;
                                }
                                else
                                {
                                    lblError.Text = "Incorrect Password. Please try again.";
                                    return;
                                }
                            }
                            else
                            {
                                bool validPassword = SecurityHelper.VerifyPassword(pass, dbSalt, dbHash);
                                if (!validPassword)
                                {
                                    lblError.Text = "Incorrect Password. Please try again.";
                                    return;
                                }
                            }

                            Session.UserID = userId;
                            Session.Username = dr["Username"].ToString();
                            Session.FullName = dr["FullName"].ToString();
                            Session.Role = role;
                            Session.PortalCategory = selectedPortal;
                            Session.StudentID = Convert.ToInt32(dr["StudentID"]);
                            Session.TeacherID = Convert.ToInt32(dr["TeacherID"]);
                            Session.EmployeeID = Convert.ToInt32(dr["EmployeeID"]);
                        }
                    }

                    if (needsHashUpgrade)
                    {
                        string newSalt = SecurityHelper.GenerateSalt();
                        string newHash = SecurityHelper.HashPassword(pass, newSalt);
                        string updSql = @"UPDATE Users
                                          SET PasswordHash = @h, PasswordSalt = @s, [Password] = '***HASHED***'
                                          WHERE UserID = @uid";
                        using (SqlCommand updCmd = new SqlCommand(updSql, con))
                        {
                            updCmd.Parameters.AddWithValue("@h", newHash);
                            updCmd.Parameters.AddWithValue("@s", newSalt);
                            updCmd.Parameters.AddWithValue("@uid", userId);
                            updCmd.ExecuteNonQuery();
                        }
                    }
                }

                if (mustChangePassword)
                {
                    using (frmChangePassword cp = new frmChangePassword(pass))
                    {
                        if (cp.ShowDialog(this) != DialogResult.OK)
                        {
                            Session.Clear();
                            lblError.Text = "You must change your temporary password to continue.";
                            return;
                        }
                    }
                }

                Session.LogAudit("LOGIN_SUCCESS", Session.Role, $"Logged in via {selectedPortal}");
                this.Hide();
                frmDashboard dash = new frmDashboard();
                dash.FormClosed += (s, args) => Application.Exit();
                dash.Show();
            }
            catch (Exception ex)
            {
                lblError.Text = "Database Error: " + ex.Message;
            }
        }
    }
}