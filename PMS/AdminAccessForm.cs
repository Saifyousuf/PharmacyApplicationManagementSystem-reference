using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace PMS
{
    internal sealed class AdminAccessForm : ModernForm
    {
        private readonly bool recoveryMode;
        private readonly TextBox fullNameBox = new TextBox();
        private readonly TextBox usernameBox = new TextBox();
        private readonly TextBox emailBox = new TextBox();
        private readonly TextBox passwordBox = new TextBox();
        private readonly TextBox confirmBox = new TextBox();

        public AdminAccessForm(bool recoveryMode)
        {
            this.recoveryMode = recoveryMode;
            Text = recoveryMode ? "Reset administrator access" : "Set up the first administrator";
            ClientSize = new Size(560, recoveryMode ? 390 : 470);
            MinimumSize = new Size(560, recoveryMode ? 390 : 470);

            Label title = new Label { Text = recoveryMode ? "Reset administrator password" : "Create administrator account", AutoSize = true, Font = new Font("Segoe UI", 18f, FontStyle.Bold), Location = new Point(28, 24) };
            Controls.Add(title);
            Label note = new Label { Text = recoveryMode ? "Local database owner recovery. This sets a new password for the single active Admin account." : "This setup is available only while the database has no administrator account.", AutoSize = false, Size = new Size(490, 42), Location = new Point(30, 62) };
            Controls.Add(note);

            int y = 118;
            if (!recoveryMode)
            {
                AddField("Full name", fullNameBox, ref y);
                AddField("Username", usernameBox, ref y);
                AddField("Administrator email", emailBox, ref y);
            }
            AddField("New password (8+ characters)", passwordBox, ref y, true);
            AddField("Confirm password", confirmBox, ref y, true);

            Button save = new Button { Text = recoveryMode ? "Reset access" : "Create admin", Size = new Size(180, 42), Location = new Point(30, y + 12) };
            save.Click += Save_Click;
            Controls.Add(save);
            Button cancel = new Button { Text = "Cancel", Size = new Size(140, 42), Location = new Point(224, y + 12) };
            cancel.Click += delegate { Close(); };
            Controls.Add(cancel);
        }

        private void AddField(string labelText, TextBox box, ref int top, bool secret = false)
        {
            Label label = new Label { Text = labelText, AutoSize = true, Location = new Point(32, top) };
            box.Location = new Point(220, top - 4);
            box.Size = new Size(315, 28);
            box.MaxLength = 300;
            if (secret) box.UseSystemPasswordChar = true;
            Controls.Add(label);
            Controls.Add(box);
            top += 46;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            string fullName = fullNameBox.Text.Trim();
            string username = usernameBox.Text.Trim();
            string email = emailBox.Text.Trim();
            string password = passwordBox.Text;
            if ((!recoveryMode && (String.IsNullOrWhiteSpace(fullName) || !Regex.IsMatch(username, @"^[A-Za-z0-9_.-]{3,50}$") || !Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))) ||
                password.Length < 8 || password != confirmBox.Text)
            {
                MessageBox.Show("Check the name, username, email, and password fields. Passwords must match and contain at least 8 characters.", "Check your details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string recoveredUsername = null;
                using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        int adminCount;
                        using (SqlCommand count = new SqlCommand("SELECT COUNT(*) FROM dbo.Users WHERE UPPER(Role)=N'ADMIN'", connection, transaction))
                            adminCount = Convert.ToInt32(count.ExecuteScalar());

                        if (recoveryMode)
                        {
                            if (adminCount != 1)
                                throw new InvalidOperationException(adminCount == 0 ? "No administrator account exists. Use first-admin setup instead." : "More than one administrator exists. Ask an administrator to reset access.");
                            using (SqlCommand reset = new SqlCommand("UPDATE dbo.Users SET PasswordHash=@hash, IsActive=1, Username=COALESCE(Username,N'admin') WHERE UPPER(Role)=N'ADMIN'", connection, transaction))
                            {
                                reset.Parameters.AddWithValue("@hash", PasswordHasher.Hash(password));
                                if (reset.ExecuteNonQuery() != 1)
                                    throw new InvalidOperationException("Could not reset administrator access.");
                            }
                            using (SqlCommand readUsername = new SqlCommand("SELECT Username FROM dbo.Users WHERE UPPER(Role)=N'ADMIN'", connection, transaction))
                                recoveredUsername = Convert.ToString(readUsername.ExecuteScalar());
                        }
                        else
                        {
                            if (adminCount != 0)
                                throw new InvalidOperationException("An administrator already exists. Use the administrator reset option.");
                            using (SqlCommand create = new SqlCommand("INSERT INTO dbo.Users (FullName, Email, PasswordHash, Role, IsActive, CreatedAt, Username) VALUES (@name, @email, @hash, N'Admin', 1, SYSUTCDATETIME(), @username)", connection, transaction))
                            {
                                create.Parameters.AddWithValue("@name", fullName);
                                create.Parameters.AddWithValue("@email", email);
                                create.Parameters.AddWithValue("@hash", PasswordHasher.Hash(password));
                                create.Parameters.AddWithValue("@username", username);
                                create.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                }

                string completionMessage = recoveryMode
                    ? "Administrator access restored. Sign in with username '" + recoveredUsername + "' and the new password."
                    : "Administrator account created. Sign in to continue.";
                MessageBox.Show(completionMessage, "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex is InvalidOperationException ? ex.Message : "Could not save administrator access. Check the database connection and try again.", "Administrator setup", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
