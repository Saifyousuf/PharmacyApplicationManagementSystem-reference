using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PMS
{
    internal sealed class employeeDashboard : ModernForm
    {
        private readonly Label profile = new Label();
        private readonly Label department = new Label();
        private readonly Label joined = new Label();
        private readonly Label productCount = new Label();
        private readonly Label orderRequestCount = new Label();
        private readonly TextBox currentPassword = new TextBox();
        private readonly TextBox newPassword = new TextBox();
        private readonly TextBox confirmPassword = new TextBox();
        private readonly TextBox productSearch = new TextBox();
        private readonly DataGridView products = new DataGridView();

        public employeeDashboard()
        {
            Text = "Employee workspace";
            ClientSize = new Size(1150, 700);
            MinimumSize = new Size(900, 620);

            Label title = new Label { Text = "Employee workspace", AutoSize = true, Font = new Font("Segoe UI", 22f, FontStyle.Bold), Location = new Point(36, 24) };
            Label subtitle = new Label { Text = "Your profile and pharmacy product catalog", AutoSize = true, Location = new Point(40, 66) };
            profile.Location = new Point(44, 116); profile.Size = new Size(1040, 30); profile.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            department.Location = new Point(44, 151); department.Size = new Size(500, 26);
            joined.Location = new Point(44, 180); joined.Size = new Size(500, 26);
            productCount.Location = new Point(610, 125); productCount.Size = new Size(210, 54); productCount.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            orderRequestCount.Location = new Point(840, 125); orderRequestCount.Size = new Size(250, 54); orderRequestCount.Font = new Font("Segoe UI", 13f, FontStyle.Bold);

            Label catalogTitle = new Label { Text = "Product catalog", AutoSize = true, Font = new Font("Segoe UI", 15f, FontStyle.Bold), Location = new Point(40, 232) };
            Label catalogNote = new Label { Text = "Search the current item names and prices.", AutoSize = true, Location = new Point(42, 266) };
            productSearch.Location = new Point(42, 296); productSearch.Size = new Size(390, 30); productSearch.MaxLength = 50;
            Button refreshProducts = new Button { Text = "Refresh", Size = new Size(110, 34), Location = new Point(446, 293) };
            refreshProducts.Click += delegate { LoadProducts(); };
            products.Location = new Point(42, 340); products.Size = new Size(525, 300);
            products.ReadOnly = true; products.AllowUserToAddRows = false; products.AllowUserToDeleteRows = false;
            products.AllowUserToResizeRows = false; products.MultiSelect = false;
            products.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            products.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            products.RowHeadersVisible = false;

            GroupBox passwordGroup = new GroupBox { Text = "Change password", Location = new Point(605, 232), Size = new Size(500, 408) };
            AddPasswordField(passwordGroup, "Current password", currentPassword, 28);
            AddPasswordField(passwordGroup, "New password (8+ characters)", newPassword, 96);
            AddPasswordField(passwordGroup, "Confirm new password", confirmPassword, 164);
            Button changePassword = new Button { Text = "Update password", Size = new Size(176, 42), Location = new Point(28, 245) };
            changePassword.Click += ChangePassword_Click;
            Button logout = new Button { Text = "Sign out", Size = new Size(130, 42), Location = new Point(222, 245) };
            logout.Click += Logout_Click;
            Label help = new Label { Text = "For profile or role changes, contact your administrator.", AutoSize = true, Location = new Point(28, 316) };
            passwordGroup.Controls.AddRange(new Control[] { changePassword, logout, help });

            Controls.AddRange(new Control[] { title, subtitle, profile, department, joined, productCount, orderRequestCount, catalogTitle, catalogNote, productSearch, refreshProducts, products, passwordGroup });
            productSearch.TextChanged += delegate { LoadProducts(); };
            Load += EmployeeDashboard_Load;
        }

        private static void AddPasswordField(Control parent, string labelText, TextBox box, int y)
        {
            Label label = new Label { Text = labelText, AutoSize = true, Location = new Point(28, y) };
            box.Location = new Point(28, y + 23); box.Size = new Size(420, 28); box.UseSystemPasswordChar = true;
            parent.Controls.Add(label);
            parent.Controls.Add(box);
        }

        private void EmployeeDashboard_Load(object sender, EventArgs e)
        {
            if (!AccessControl.GuardRole(this, "Employee")) return;
            profile.Text = sessionManager.FullName + "   •   " + sessionManager.Email;
            department.Text = "Department: Not assigned";
            joined.Text = "Joined: Not listed";
            try
            {
                using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT TOP 1 d.DepartmentName, e.JoiningDate FROM dbo.Employees e LEFT JOIN dbo.Departments d ON d.DepartmentId=e.DepartmentId WHERE e.UserId=@userId", connection))
                {
                    command.Parameters.Add("@userId", SqlDbType.Int).Value = sessionManager.UserId;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            department.Text = "Department: " + (reader["DepartmentName"] == DBNull.Value ? "Not assigned" : reader["DepartmentName"].ToString());
                            joined.Text = reader["JoiningDate"] == DBNull.Value ? "Joined: Not listed" : "Joined: " + Convert.ToDateTime(reader["JoiningDate"]).ToString("d MMM yyyy");
                        }
                    }
                }
                LoadWorkspaceSummary();
                LoadProducts();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load employee information. Check the database connection and contact your administrator.", "Workspace unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadWorkspaceSummary()
        {
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            using (SqlCommand command = new SqlCommand("SELECT (SELECT COUNT(*) FROM dbo.mProduct), (SELECT COUNT(*) FROM dbo.RequestOrderTable)", connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        productCount.Text = "Catalog items\r\n" + Convert.ToInt32(reader[0]).ToString("N0");
                        orderRequestCount.Text = "Order requests\r\n" + Convert.ToInt32(reader[1]).ToString("N0");
                    }
                }
            }
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT pName AS [Product name], Price AS [Price (BDT)] FROM dbo.mProduct WHERE @search=N'' OR pName LIKE @pattern ORDER BY pName", connection))
                {
                    string search = productSearch.Text.Trim();
                    adapter.SelectCommand.Parameters.Add("@search", SqlDbType.VarChar, 50).Value = search;
                    adapter.SelectCommand.Parameters.Add("@pattern", SqlDbType.VarChar, 102).Value = "%" + search + "%";
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    products.DataSource = table;
                    products.ClearSelection();
                }
            }
            catch (Exception)
            {
                products.DataSource = null;
                MessageBox.Show("Could not load the product catalog. Check the database connection and try again.", "Catalog unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ChangePassword_Click(object sender, EventArgs e)
        {
            if (currentPassword.Text.Length == 0 || newPassword.Text.Length < 8 || newPassword.Text != confirmPassword.Text)
            {
                MessageBox.Show("Enter your current password and matching new passwords of at least 8 characters.", "Check password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                using (SqlCommand read = new SqlCommand("SELECT PasswordHash FROM dbo.Users WHERE UserId=@id AND UPPER(Role)=N'EMPLOYEE' AND IsActive=1", connection, transaction))
                {
                    read.Parameters.Add("@id", SqlDbType.Int).Value = sessionManager.UserId;
                    object stored = read.ExecuteScalar();
                    if (stored == null || stored == DBNull.Value || !PasswordHasher.Verify(currentPassword.Text, stored.ToString()))
                    {
                        transaction.Rollback();
                        MessageBox.Show("Current password is incorrect.", "Password not changed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    using (SqlCommand update = new SqlCommand("UPDATE dbo.Users SET PasswordHash=@hash WHERE UserId=@id", connection, transaction))
                    {
                        update.Parameters.Add("@hash", SqlDbType.NVarChar, 300).Value = PasswordHasher.Hash(newPassword.Text);
                        update.Parameters.Add("@id", SqlDbType.Int).Value = sessionManager.UserId;
                        update.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
            }
            currentPassword.Clear(); newPassword.Clear(); confirmPassword.Clear();
            MessageBox.Show("Password updated successfully.", "Password updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Logout_Click(object sender, EventArgs e)
        {
            sessionManager.Clear();
            Hide();
            using (Home home = new Home()) home.ShowDialog();
            Close();
        }
    }
}
