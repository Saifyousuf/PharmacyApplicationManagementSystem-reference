using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace PMS
{
    internal sealed class AccountManagement : ModernForm
    {
        private readonly TextBox nameBox = new TextBox();
        private readonly TextBox usernameBox = new TextBox();
        private readonly TextBox emailBox = new TextBox();
        private readonly TextBox phoneBox = new TextBox();
        private readonly TextBox passwordBox = new TextBox();
        private readonly ComboBox departmentBox = new ComboBox();
        private readonly ComboBox genderBox = new ComboBox();
        private readonly DateTimePicker birthDateBox = new DateTimePicker();
        private readonly NumericUpDown salaryBox = new NumericUpDown();
        private readonly TextBox resetPasswordBox = new TextBox();
        private readonly DataGridView accountsGrid = new DataGridView();

        public AccountManagement()
        {
            Text = "User access management";
            ClientSize = new Size(1180, 790);
            MinimumSize = new Size(900, 650);
            if (!AccessControl.GuardAdminForm(this)) return;

            Label title = new Label { Text = "User access", AutoSize = true, Font = new Font("Segoe UI", 22f, FontStyle.Bold), Location = new Point(28, 20) };
            Label subtitle = new Label { Text = "Create employee logins and manage employee/customer access.", AutoSize = true, Location = new Point(32, 63) };
            Controls.Add(title);
            Controls.Add(subtitle);

            GroupBox createGroup = new GroupBox { Text = "Create employee account", Location = new Point(28, 100), Size = new Size(1110, 195) };
            Controls.Add(createGroup);
            AddField(createGroup, "Full name", nameBox, 20, 28, 300);
            AddField(createGroup, "Username", usernameBox, 365, 28, 250);
            AddField(createGroup, "Email", emailBox, 660, 28, 390);
            AddField(createGroup, "Phone", phoneBox, 20, 92, 300);
            AddField(createGroup, "Temporary password", passwordBox, 365, 92, 250);
            passwordBox.UseSystemPasswordChar = true;
            Label departmentLabel = new Label { Text = "Department", AutoSize = true, Location = new Point(660, 94) };
            departmentBox.Location = new Point(760, 90); departmentBox.Size = new Size(250, 28); departmentBox.DropDownStyle = ComboBoxStyle.DropDownList;
            Label salaryLabel = new Label { Text = "Daily salary", AutoSize = true, Location = new Point(20, 148) };
            salaryBox.Location = new Point(112, 143); salaryBox.Size = new Size(190, 28); salaryBox.DecimalPlaces = 2; salaryBox.Maximum = 10000000; salaryBox.ThousandsSeparator = true;
            Label genderLabel = new Label { Text = "Gender", AutoSize = true, Location = new Point(320, 148) };
            genderBox.Location = new Point(380, 143); genderBox.Size = new Size(170, 28); genderBox.DropDownStyle = ComboBoxStyle.DropDownList;
            genderBox.Items.AddRange(new object[] { "Female", "Male", "Other" });
            Label birthLabel = new Label { Text = "Birth date", AutoSize = true, Location = new Point(570, 148) };
            birthDateBox.Location = new Point(650, 143); birthDateBox.Size = new Size(170, 28); birthDateBox.Format = DateTimePickerFormat.Short; birthDateBox.MaxDate = DateTime.Today;
            Button createButton = new Button { Text = "Create employee", Size = new Size(190, 38), Location = new Point(850, 137) };
            createButton.Click += CreateEmployee_Click;
            createGroup.Controls.AddRange(new Control[] { departmentLabel, departmentBox, salaryLabel, salaryBox, genderLabel, genderBox, birthLabel, birthDateBox, createButton });

            Label listTitle = new Label { Text = "Accounts", AutoSize = true, Font = new Font("Segoe UI", 15f, FontStyle.Bold), Location = new Point(30, 310) };
            Controls.Add(listTitle);
            accountsGrid.Location = new Point(28, 345);
            accountsGrid.Size = new Size(1110, 335);
            accountsGrid.ReadOnly = true;
            accountsGrid.AllowUserToAddRows = false;
            accountsGrid.AllowUserToDeleteRows = false;
            accountsGrid.MultiSelect = false;
            accountsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            accountsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            accountsGrid.RowHeadersVisible = false;
            Controls.Add(accountsGrid);

            Button refreshButton = new Button { Text = "Refresh", Size = new Size(130, 40), Location = new Point(28, 700) };
            refreshButton.Click += delegate { LoadAccounts(); };
            Button toggleButton = new Button { Text = "Enable / disable selected", Size = new Size(220, 40), Location = new Point(174, 700) };
            toggleButton.Click += ToggleAccount_Click;
            Label resetLabel = new Label { Text = "New password", AutoSize = true, Location = new Point(422, 711) };
            resetPasswordBox.Location = new Point(520, 704); resetPasswordBox.Size = new Size(220, 28); resetPasswordBox.UseSystemPasswordChar = true;
            Button resetButton = new Button { Text = "Reset selected password", Size = new Size(235, 40), Location = new Point(755, 700) };
            resetButton.Click += ResetPassword_Click;
            Controls.AddRange(new Control[] { refreshButton, toggleButton, resetLabel, resetPasswordBox, resetButton });

            LoadDepartments();
            LoadAccounts();
        }

        private static void AddField(Control parent, string labelText, TextBox box, int x, int y, int width)
        {
            Label label = new Label { Text = labelText, AutoSize = true, Location = new Point(x, y + 4) };
            box.Location = new Point(x + 110, y); box.Size = new Size(width - 110, 28); box.MaxLength = 300;
            parent.Controls.Add(label);
            parent.Controls.Add(box);
        }

        private void LoadDepartments()
        {
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT DepartmentId, DepartmentName FROM dbo.Departments ORDER BY DepartmentName", connection))
            {
                DataTable departments = new DataTable();
                adapter.Fill(departments);
                departmentBox.DisplayMember = "DepartmentName";
                departmentBox.ValueMember = "DepartmentId";
                departmentBox.DataSource = departments;
            }
        }

        private void LoadAccounts()
        {
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT u.UserId, u.Username, u.FullName, u.Email, u.Role, u.IsActive, d.DepartmentName FROM dbo.Users u LEFT JOIN dbo.Employees e ON e.UserId=u.UserId LEFT JOIN dbo.Departments d ON d.DepartmentId=e.DepartmentId ORDER BY CASE UPPER(u.Role) WHEN N'ADMIN' THEN 0 WHEN N'EMPLOYEE' THEN 1 ELSE 2 END, u.FullName", connection))
            {
                DataTable accounts = new DataTable();
                adapter.Fill(accounts);
                accountsGrid.DataSource = accounts;
                if (accountsGrid.Columns.Contains("UserId")) accountsGrid.Columns["UserId"].Visible = false;
                if (accountsGrid.Columns.Contains("IsActive")) accountsGrid.Columns["IsActive"].HeaderText = "Active";
                if (accountsGrid.Columns.Contains("DepartmentName")) accountsGrid.Columns["DepartmentName"].HeaderText = "Department";
            }
        }

        private void CreateEmployee_Click(object sender, EventArgs e)
        {
            string fullName = nameBox.Text.Trim();
            string username = usernameBox.Text.Trim();
            string email = emailBox.Text.Trim();
            string phone = phoneBox.Text.Trim();
            string password = passwordBox.Text;
            decimal dailySalary;
            if (String.IsNullOrWhiteSpace(fullName) || fullName.Length > 200 || !Regex.IsMatch(username, @"^[A-Za-z0-9_.-]{3,50}$") ||
                !Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$") || email.Length > 300 || phone.Length > 20 || password.Length < 8 ||
                departmentBox.SelectedValue == null || genderBox.SelectedItem == null || birthDateBox.Value.Date > DateTime.Today ||
                !Decimal.TryParse(salaryBox.Value.ToString(CultureInfo.InvariantCulture), NumberStyles.Number, CultureInfo.InvariantCulture, out dailySalary))
            {
                MessageBox.Show("Enter the employee name, username, email, password, department, and salary. Password must be at least 8 characters.", "Check employee details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        using (SqlCommand duplicate = new SqlCommand("SELECT COUNT(*) FROM dbo.Users WHERE Email=@email OR Username=@username OR Email=@username OR Username=@email", connection, transaction))
                        {
                            duplicate.Parameters.AddWithValue("@email", email);
                            duplicate.Parameters.AddWithValue("@username", username);
                            if (Convert.ToInt32(duplicate.ExecuteScalar()) != 0)
                                throw new InvalidOperationException("That username or email is already in use.");
                        }

                        int userId;
                        using (SqlCommand createUser = new SqlCommand("INSERT INTO dbo.Users (FullName, Email, PasswordHash, Role, IsActive, CreatedAt, Username, Phone) VALUES (@name, @email, @hash, N'Employee', 1, SYSUTCDATETIME(), @username, @phone); SELECT CAST(SCOPE_IDENTITY() AS int);", connection, transaction))
                        {
                            createUser.Parameters.AddWithValue("@name", fullName);
                            createUser.Parameters.AddWithValue("@email", email);
                            createUser.Parameters.AddWithValue("@hash", PasswordHasher.Hash(password));
                            createUser.Parameters.AddWithValue("@username", username);
                            createUser.Parameters.AddWithValue("@phone", String.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone);
                            userId = Convert.ToInt32(createUser.ExecuteScalar());
                        }

                        using (SqlCommand createEmployee = new SqlCommand("INSERT INTO dbo.Employees (FullName, Phone, DepartmentId, DailySalary, JoiningDate, IsActive, UserId, DateOfBirth, Gender) VALUES (@name, @phone, @departmentId, @salary, @joiningDate, 1, @userId, @birthDate, @gender)", connection, transaction))
                        {
                            createEmployee.Parameters.AddWithValue("@name", fullName);
                            createEmployee.Parameters.AddWithValue("@phone", String.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone);
                            createEmployee.Parameters.AddWithValue("@departmentId", departmentBox.SelectedValue);
                            createEmployee.Parameters.AddWithValue("@salary", dailySalary);
                            createEmployee.Parameters.AddWithValue("@joiningDate", DateTime.Today);
                            createEmployee.Parameters.AddWithValue("@userId", userId);
                            createEmployee.Parameters.AddWithValue("@birthDate", birthDateBox.Value.Date);
                            createEmployee.Parameters.AddWithValue("@gender", genderBox.SelectedItem.ToString());
                            createEmployee.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                }

                nameBox.Clear(); usernameBox.Clear(); emailBox.Clear(); phoneBox.Clear(); passwordBox.Clear(); salaryBox.Value = 0; genderBox.SelectedIndex = -1; birthDateBox.Value = DateTime.Today;
                LoadAccounts();
                MessageBox.Show("Employee account created. Give the employee their username and temporary password securely.", "Employee added", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Account not created", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not create the employee account. Check the database and try again.", "Account not created", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataRow SelectedAccount()
        {
            if (accountsGrid.CurrentRow == null) return null;
            DataRowView view = accountsGrid.CurrentRow.DataBoundItem as DataRowView;
            return view == null ? null : view.Row;
        }

        private void ToggleAccount_Click(object sender, EventArgs e)
        {
            DataRow row = SelectedAccount();
            if (row == null) return;
            if (String.Equals(row["Role"].ToString(), "Admin", StringComparison.OrdinalIgnoreCase) || Convert.ToInt32(row["UserId"]) == sessionManager.UserId)
            {
                MessageBox.Show("Administrator accounts cannot be disabled here.", "Account protected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(row["UserId"]);
            string username = row["Username"] == DBNull.Value ? null : row["Username"].ToString();
            bool enable = !Convert.ToBoolean(row["IsActive"]);
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    using (SqlCommand updateUser = new SqlCommand("UPDATE dbo.Users SET IsActive=@active WHERE UserId=@id AND UPPER(Role)<>N'ADMIN'; UPDATE dbo.Employees SET IsActive=@active WHERE UserId=@id;", connection, transaction))
                    {
                        updateUser.Parameters.AddWithValue("@active", enable);
                        updateUser.Parameters.AddWithValue("@id", userId);
                        updateUser.ExecuteNonQuery();
                    }
                    if (!String.IsNullOrWhiteSpace(username))
                    {
                        using (SqlCommand updateCustomer = new SqlCommand("UPDATE dbo.SignUpTable SET IsActive=@active WHERE username=@username", connection, transaction))
                        {
                            updateCustomer.Parameters.AddWithValue("@active", enable);
                            updateCustomer.Parameters.AddWithValue("@username", username);
                            updateCustomer.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                }
            }
            LoadAccounts();
        }

        private void ResetPassword_Click(object sender, EventArgs e)
        {
            DataRow row = SelectedAccount();
            if (row == null || resetPasswordBox.Text.Length < 8)
            {
                MessageBox.Show("Select an employee/customer account and enter a password of at least 8 characters.", "Check password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (String.Equals(row["Role"].ToString(), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Use the administrator sign-in recovery option for admin accounts.", "Account protected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(row["UserId"]);
            string username = row["Username"] == DBNull.Value ? null : row["Username"].ToString();
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    using (SqlCommand reset = new SqlCommand("UPDATE dbo.Users SET PasswordHash=@hash WHERE UserId=@id AND UPPER(Role)<>N'ADMIN';", connection, transaction))
                    {
                        reset.Parameters.AddWithValue("@hash", PasswordHasher.Hash(resetPasswordBox.Text));
                        reset.Parameters.AddWithValue("@id", userId);
                        reset.ExecuteNonQuery();
                    }
                    if (!String.IsNullOrWhiteSpace(username))
                    {
                        using (SqlCommand mirror = new SqlCommand("UPDATE dbo.SignUpTable SET pass=@hash WHERE username=@username", connection, transaction))
                        {
                            mirror.Parameters.AddWithValue("@hash", PasswordHasher.Hash(resetPasswordBox.Text));
                            mirror.Parameters.AddWithValue("@username", username);
                            mirror.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                }
            }
            resetPasswordBox.Clear();
            MessageBox.Show("Password reset. Share the new password directly with the account owner.", "Password updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
