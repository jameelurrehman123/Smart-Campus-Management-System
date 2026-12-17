using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCampusManagementSystem
{
    public class frmChangePassword : Form
    {
        private TextBox txtNewPass, txtConfirmPass;
        private readonly string tempPasswordUsed;

        public frmChangePassword(string currentTempPassword)
        {
            tempPasswordUsed = currentTempPassword;
            this.Text = "Security Action Required — Change Temporary Password";
            this.Size = new Size(440, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);

            Panel topBar = new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Color.FromArgb(217, 119, 6) };
            this.Controls.Add(topBar);

            Label lblTitle = new Label
            {
                Text = "🔒 Set Your Personal Password",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(24, 18),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            Label lblInfo = new Label
            {
                Text = $"Welcome {Session.FullName} ({Session.Role}).\nYou signed in with a temporary initial password. Please set a new secure password to continue.",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 52),
                Size = new Size(380, 48)
            };
            this.Controls.Add(lblInfo);

            this.Controls.Add(new Label { Text = "New Password (min 6 chars) *", Location = new Point(24, 108), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) });
            txtNewPass = new TextBox { Location = new Point(24, 128), Width = 375, UseSystemPasswordChar = true };
            this.Controls.Add(txtNewPass);

            this.Controls.Add(new Label { Text = "Confirm New Password *", Location = new Point(24, 165), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) });
            txtConfirmPass = new TextBox { Location = new Point(24, 185), Width = 375, UseSystemPasswordChar = true };
            this.Controls.Add(txtConfirmPass);

            Button btnSave = new Button
            {
                Text = "UPDATE PASSWORD & CONTINUE",
                Location = new Point(24, 228),
                Size = new Size(375, 38),
                BackColor = Color.FromArgb(5, 150, 105),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);
            this.AcceptButton = btnSave;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string p1 = txtNewPass.Text.Trim();
            string p2 = txtConfirmPass.Text.Trim();

            if (p1.Length < 6)
            {
                MessageBox.Show("New password must be at least 6 characters long.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (p1 == tempPasswordUsed || p1 == "1234")
            {
                MessageBox.Show("You cannot reuse the temporary default password.", "Security Policy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (p1 != p2)
            {
                MessageBox.Show("Passwords do not match.", "Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string newSalt = SecurityHelper.GenerateSalt();
                string newHash = SecurityHelper.HashPassword(p1, newSalt);

                using (SqlConnection con = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(@"UPDATE Users 
                    SET PasswordSalt = @salt, PasswordHash = @hash, [Password] = '***HASHED***', MustChangePassword = 0 
                    WHERE UserID = @uid", con))
                {
                    cmd.Parameters.AddWithValue("@salt", newSalt);
                    cmd.Parameters.AddWithValue("@hash", newHash);
                    cmd.Parameters.AddWithValue("@uid", Session.UserID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                Session.LogAudit("PASSWORD_CHANGED", "Security", "User changed temporary initial password.");
                MessageBox.Show("Password updated successfully!", "Security Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating password: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}