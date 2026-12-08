using System;
using System.Configuration;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMS
{
    public partial class Home : ModernForm
    {
        public static Stack<Form> stack = new Stack<Form>();

        public static void ReturnToPrevious(Form current)
        {
            if (current == null || current.IsDisposed)
                return;

            Form previous = null;
            while (stack.Count > 0 && previous == null)
            {
                Form candidate = stack.Pop();
                if (candidate != null && !candidate.IsDisposed)
                    previous = candidate;
            }

            if (previous != null)
            {
                previous.Show();
                previous.Activate();
            }

            current.Close();
        }
        Functions con;
        private LinkLabel adminAccessLink;
        private Button adminSignInButton;
        private System.Windows.Forms.Label productSearchLink;
        private bool adminSignInMode;
        private bool administratorExists;
        private bool administratorNeedsRecovery;
        public Home()
        {
            InitializeComponent();
            con = new Functions();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            panel2.Height = 340;
            adminSignInButton = new Button
            {
                Name = "adminSignInButton",
                Text = "Admin sign in",
                Size = new Size(180, 32),
                Location = new Point((panel2.Width - 180) / 2, 302),
                TabIndex = 14
            };
            adminSignInButton.Click += adminSignInButton_Click;
            panel2.Controls.Add(adminSignInButton);
            productSearchLink = new System.Windows.Forms.Label
            {
                Name = "productSearchLink",
                Text = "Search",
                AutoSize = true,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = ModernTheme.Header
            };
            productSearchLink.Click += productSearchLink_Click;
            panel3.Controls.Add(productSearchLink);
            adminAccessLink = new LinkLabel { AutoSize = true, Text = "Set up or recover administrator access", Location = new Point(panel2.Left + 4, panel2.Bottom + 8), Visible = false };
            adminAccessLink.LinkClicked += adminAccessLink_LinkClicked;
            Controls.Add(adminAccessLink);
            label9.Text = "Username or email";
            linkLabel2.Text = "Need a password reset?";
            Shown += delegate { LayoutNavigation(); };
            Resize += delegate { LayoutNavigation(); };
            Load += Home_Load;
        }

        private void LayoutNavigation()
        {
            if (panel3 == null || label1 == null || cartBtn == null || ClientSize.Width < 1)
                return;

            panel3.SetBounds(0, 0, ClientSize.Width, panel3.Height);
            int edge = Math.Max(16, (int)Math.Round(24f * DeviceDpi / 96f));
            int gap = Math.Max(12, (int)Math.Round(20f * DeviceDpi / 96f));
            int navY = Math.Max(0, (panel3.ClientSize.Height - label18.Height) / 2);
            int cartY = Math.Max(0, (panel3.ClientSize.Height - cartBtn.Height) / 2);
            cartBtn.Location = new Point(panel3.ClientSize.Width - cartBtn.Width - edge, cartY);

            System.Windows.Forms.Label[] links = { productSearchLink, label18, label17, label16, label15, label13 };
            int linksWidth = links.Sum(link => link.Width);
            int available = cartBtn.Left - edge - (label1.Right + edge);
            if (available <= 0)
                return;
            int linkGap = Math.Min(gap, Math.Max(8, (available - linksWidth) / (links.Length + 1)));
            int x = label1.Right + edge + linkGap;
            foreach (System.Windows.Forms.Label link in links)
            {
                link.Location = new Point(x, navY);
                x += link.Width + linkGap;
            }

            int brandCenter = panel2.Left + (panel2.Width / 2);
            label7.AutoSize = true;
            label8.AutoSize = true;
            label7.Font = new Font("Segoe UI", 25f, FontStyle.Bold, GraphicsUnit.Point);
            label8.Font = new Font("Segoe UI", 16f, FontStyle.Bold, GraphicsUnit.Point);
            label7.ForeColor = ModernTheme.Header;
            label8.ForeColor = ModernTheme.Primary;
            label7.Left = brandCenter - (label7.Width / 2);
            label7.Top = Math.Max(panel3.Bottom + 16, panel2.Top - 112);
            label8.Left = brandCenter - (label8.Width / 2);
            label8.Top = label7.Bottom + 2;
        }

        private void Home_Load(object sender, EventArgs e)
        {
            if (sessionManager.IsLoggedIn)
            {
                panel2.Visible = false;
                adminAccessLink.Text = "Return to " + sessionManager.Role + " dashboard";
                adminAccessLink.Visible = true;
                return;
            }
            panel2.Visible = true;
            administratorExists = false;
            administratorNeedsRecovery = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT (SELECT COUNT(*) FROM dbo.Users WHERE UPPER(Role)=N'ADMIN'), (SELECT COUNT(*) FROM dbo.Users WHERE UPPER(Role)=N'ADMIN' AND IsActive=1), (SELECT COUNT(*) FROM dbo.Users WHERE UPPER(Role)=N'ADMIN' AND IsActive=1 AND PasswordHash LIKE N'$pbkdf2-sha256$%')", connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int admins = Convert.ToInt32(reader[0]);
                            int activeAdmins = Convert.ToInt32(reader[1]);
                            int compatibleHashes = Convert.ToInt32(reader[2]);
                            administratorExists = admins > 0;
                            administratorNeedsRecovery = admins == 0 || activeAdmins == 0 || compatibleHashes == 0;
                            adminAccessLink.Text = admins > 0 ? "Reset administrator access on this computer" : "Set up the first administrator";
                            adminAccessLink.Visible = administratorNeedsRecovery;
                        }
                    }
                }
            }
            catch (Exception)
            {
                adminAccessLink.Visible = false;
            }
        }

        private void adminSignInButton_Click(object sender, EventArgs e)
        {
            adminSignInMode = !adminSignInMode;
            label12.Text = adminSignInMode ? "Administrator login" : "Login";
            button3.Text = adminSignInMode ? "Admin login" : "Log In";
            adminSignInButton.Text = adminSignInMode ? "Back to customer login" : "Admin sign in";
            label11.Visible = !adminSignInMode;
            linkLabel1.Visible = !adminSignInMode;
            RefreshAdminRecoveryPrompt();
            txtUsername.Focus();
        }

        private void RefreshAdminRecoveryPrompt()
        {
            if (administratorExists && adminSignInMode)
            {
                adminAccessLink.Text = "Forgot admin password? Reset access";
                adminAccessLink.Location = new Point(panel2.Left + 4, panel2.Bottom + 8);
                adminAccessLink.Visible = true;
                adminAccessLink.LinkColor = ModernTheme.Primary;
                adminAccessLink.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point);
            }
            else
            {
                adminAccessLink.Text = administratorExists ? "Reset administrator access on this computer" : "Set up the first administrator";
                adminAccessLink.Location = new Point(panel2.Left + 4, panel2.Bottom + 8);
                adminAccessLink.Visible = administratorNeedsRecovery;
            }
        }

        private void adminAccessLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (sessionManager.IsLoggedIn)
            {
                if (Home.stack.Count > 0)
                {
                    Form previous = Home.stack.Pop();
                    Hide();
                    previous.Show();
                    Close();
                }
                return;
            }

            bool recovery = false;
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM dbo.Users WHERE UPPER(Role)=N'ADMIN'", connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                    if (reader.Read()) recovery = Convert.ToInt32(reader[0]) > 0;
            }

            using (AdminAccessForm form = new AdminAccessForm(recovery))
                form.ShowDialog(this);
            Home_Load(this, EventArgs.Empty);
            RefreshAdminRecoveryPrompt();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Home frm = new Home();
            this.Hide();
            frm.ShowDialog();
        }

        private void productSearchLink_Click(object sender, EventArgs e)
        {
            ProductSearch search = new ProductSearch();
            Home.stack.Push(this);
            Hide();
            search.ShowDialog();
            Show();
        }


        private void button3_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear(); errorProvider2.Clear();
            string username = txtUsername.Text.Trim();
            string password = txtPass.Text;
            if (String.IsNullOrWhiteSpace(username)) { txtUsername.Focus(); errorProvider1.SetError(txtUsername, "Enter your username."); return; }
            if (String.IsNullOrEmpty(password)) { txtPass.Focus(); errorProvider2.SetError(txtPass, "Enter your password."); return; }

            try
            {
                if (TryAccountLogin(username, password)) return;
                MessageBox.Show("Invalid username or password.", "Sign-in failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not sign in. Check the database configuration and try again.", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryAccountLogin(string identifier, string password)
        {
            int userId;
            string username, fullName, email, contact, birth, gender, address, storedPassword, role;
            bool isActive;
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            using (SqlCommand command = new SqlCommand("SELECT TOP (2) UserId, Username, FullName, Email, Phone, DateOfBirth, Gender, Address, PasswordHash, Role, IsActive FROM dbo.Users WHERE Username=@identifier OR Email=@identifier ORDER BY UserId", connection))
            {
                command.Parameters.AddWithValue("@identifier", identifier);
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return false;
                    userId = Convert.ToInt32(reader["UserId"]);
                    username = reader["Username"] == DBNull.Value ? identifier : reader["Username"].ToString();
                    fullName = reader["FullName"].ToString();
                    email = reader["Email"].ToString();
                    contact = reader["Phone"] == DBNull.Value ? String.Empty : reader["Phone"].ToString();
                    birth = reader["DateOfBirth"] == DBNull.Value ? String.Empty : Convert.ToDateTime(reader["DateOfBirth"]).ToString("d MMM yyyy");
                    gender = reader["Gender"] == DBNull.Value ? String.Empty : reader["Gender"].ToString();
                    address = reader["Address"] == DBNull.Value ? String.Empty : reader["Address"].ToString();
                    storedPassword = reader["PasswordHash"].ToString();
                    role = reader["Role"].ToString();
                    isActive = Convert.ToBoolean(reader["IsActive"]);
                    if (reader.Read()) return false;
                    if (!isActive)
                    {
                        MessageBox.Show("This account is disabled. Please contact the administrator.", "Account disabled", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return true;
                    }
                    if (!PasswordHasher.Verify(password, storedPassword)) return false;
                }
                if (!PasswordHasher.IsHashed(storedPassword))
                {
                    string upgradedHash = PasswordHasher.Hash(password);
                    using (SqlCommand upgrade = new SqlCommand("UPDATE dbo.Users SET PasswordHash=@hash WHERE UserId=@id", connection))
                    {
                        upgrade.Parameters.AddWithValue("@hash", upgradedHash);
                        upgrade.Parameters.AddWithValue("@id", userId);
                        upgrade.ExecuteNonQuery();
                    }
                    if (String.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase))
                    {
                        using (SqlCommand upgradeLegacy = new SqlCommand("UPDATE dbo.SignUpTable SET pass=@hash WHERE username=@username", connection))
                        {
                            upgradeLegacy.Parameters.AddWithValue("@hash", upgradedHash);
                            upgradeLegacy.Parameters.AddWithValue("@username", username);
                            upgradeLegacy.ExecuteNonQuery();
                        }
                    }
                }
            }

            if (!String.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) &&
                !String.Equals(role, "Employee", StringComparison.OrdinalIgnoreCase) &&
                !String.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("This account has no valid application role. Ask an administrator to review it.", "Role unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }

            if (adminSignInMode && !String.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("This sign-in is for administrator accounts. Use the regular sign-in for employee and customer accounts.", "Admin sign-in", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }

            sessionManager.IsLoggedIn = true;
            sessionManager.UserId = userId;
            sessionManager.Username = username;
            sessionManager.Email = email;
            sessionManager.FullName = fullName;
            sessionManager.Role = role;
            string[] nameParts = (fullName ?? String.Empty).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string firstName = nameParts.Length == 0 ? fullName : nameParts[0];
            string lastName = nameParts.Length < 2 ? String.Empty : String.Join(" ", nameParts, 1, nameParts.Length - 1);

            Form dashboard;
            if (String.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                dashboard = new adminDashboard(fullName, email, contact, birth, gender, address);
            else if (String.Equals(role, "Employee", StringComparison.OrdinalIgnoreCase))
                dashboard = new employeeDashboard();
            else
            {
                MessageBox.Show("Welcome " + fullName, "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dashboard = new userDashboard(firstName, lastName, email, contact, birth, gender, address);
            }

            Home.stack.Push(this); this.Hide(); dashboard.ShowDialog();
            return true;
        }
        


        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            signUp su = new signUp();
            Home.stack.Push(this);
            this.Hide();
            su.ShowDialog();  
        }
        
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked)
            {
                txtPass.UseSystemPasswordChar = false;
            }
            else
            {
                txtPass.UseSystemPasswordChar=true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            prescriptionMedicine pm = new prescriptionMedicine();
            Home.stack.Push(this);
            this.Hide();
            pm.ShowDialog();
        }


        private void label1_Click_2(object sender, EventArgs e)
        {
            panel1.Visible = !panel1.Visible;
        }



        private void label13_Click(object sender, EventArgs e)
        {
            Contacts cn = new Contacts();
            Home.stack.Push(this);
            this.Hide();
            cn.ShowDialog();
        }

        private void label17_Click(object sender, EventArgs e)
        { 
            requestOrder ro = new requestOrder();
            Home.stack.Push(this);
            this.Hide();
            ro.ShowDialog();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("For account security, ask an administrator to reset your password.", "Password reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label16_Click(object sender, EventArgs e)
        {
            offer of = new offer();
            Home.stack.Push(this);
            this.Hide();
            of.ShowDialog();
            
        }

        private void label15_Click(object sender, EventArgs e)
        {
            location lc = new location();
            Home.stack.Push(this);
            this.Hide();
            lc.ShowDialog();
        }

        private void label18_MouseHover(object sender, EventArgs e)
        {
            label18.ForeColor = ModernTheme.Primary;
        }

        private void label18_MouseEnter(object sender, EventArgs e)
        {
            label18.ForeColor = ModernTheme.Primary;
        }

        private void label18_MouseLeave(object sender, EventArgs e)
        {
            label18.ForeColor = Color.Black;
        }


        private void label18_MouseEnter_1(object sender, EventArgs e)
        {
            label18.ForeColor = ModernTheme.Primary;
        }

        private void label18_MouseLeave_1(object sender, EventArgs e)
        {
            label18.ForeColor = Color.Black;
        }

        private void label17_MouseEnter(object sender, EventArgs e)
        {
            label17.ForeColor = ModernTheme.Primary;
        }

        private void label17_MouseLeave(object sender, EventArgs e)
        {
            label17.ForeColor= Color.Black;
        }

        private void label16_MouseEnter(object sender, EventArgs e)
        {
            label16.ForeColor = ModernTheme.Primary;
        }

        private void label16_MouseLeave(object sender, EventArgs e)
        {
            label16.ForeColor= Color.Black;
        }

        private void label15_MouseEnter(object sender, EventArgs e)
        {
            label15.ForeColor = ModernTheme.Primary;
        }

        private void label15_MouseLeave(object sender, EventArgs e)
        {
            label15.ForeColor= Color.Black;
        }



        private void label13_MouseEnter(object sender, EventArgs e)
        {
            label13.ForeColor = ModernTheme.Primary;
        }

        private void label13_MouseLeave(object sender, EventArgs e)
        {
            label13.ForeColor= Color.Black;
        }

        private void label1_MouseEnter(object sender, EventArgs e)
        {
            label1.ForeColor = ModernTheme.Primary;
        }

        private void label1_MouseLeave(object sender, EventArgs e)
        {
            label1.ForeColor= Color.Black;

        }

        private void label1_MouseHover(object sender, EventArgs e)
        {

        }

        private void panel1_MouseLeave(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            surgicalProduct surgicalProduct = new surgicalProduct();
            Home.stack.Push(this);
            this.Hide();
            surgicalProduct.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            babyCare babycare = new babyCare();
            Home.stack.Push(this);
            this.Hide();
            babycare.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            otcMedicine otcMedicine = new otcMedicine();
            Home.stack.Push(this);
            this.Hide();
            otcMedicine.ShowDialog();
        }

        private void cartBtn_Click(object sender, EventArgs e)
        {
            if (sessionManager.IsCustomer)
            {
                Cart cart = new Cart();
                Home.stack.Push(this);
                this.Hide();
                cart.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please login or Sign up", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
