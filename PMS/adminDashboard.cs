using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PMS
{
    public partial class adminDashboard : ModernForm
    {
        private System.Windows.Forms.Button accountAccessButton;

        public adminDashboard()
        {
            InitializeComponent();
            if (!AccessControl.GuardAdminForm(this)) return;
            ConfigureAdminMenu();
        }

        private string name;
        private string email;
        private string contactno;
        private string dateofbirth;
        private string gender;
        private string address;

        public adminDashboard(string name, string email, string contactno, string dateofbirth, string gender, string adress)
        {
            InitializeComponent();
            if (!AccessControl.GuardAdminForm(this)) return;
            ConfigureAdminMenu();
            this.name = name;
            this.email = email;
            this.contactno = contactno;
            this.dateofbirth = dateofbirth;
            this.gender = gender;
            this.address = adress;
        }

        private void ConfigureAdminMenu()
        {
            UpdatePassBtn.Click += UpdateAdminPassword_Click;
            accountAccessButton = new System.Windows.Forms.Button { Name = "accountAccessButton", Text = "USER ACCESS", FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            accountAccessButton.Click += accountAccessButton_Click;
            panel5.Controls.Add(accountAccessButton);

            System.Windows.Forms.Button[] menu = { button9, manageEmpBtn, manageDeptBtn, button7, manageProductBtn, accountAccessButton, button5, button8 };
            for (int i = 0; i < menu.Length; i++)
            {
                menu[i].SetBounds(4, 4 + (i * 49), 394, 43);
                menu[i].Font = new Font("Segoe UI", 10.5f, FontStyle.Bold, GraphicsUnit.Point);
            }
        }

        private void adminDashboard_Load(object sender, EventArgs e)
        {
            // Display all of the information according to database
            
            lblfullNameMain.Text = name;
            lbladminFullName.Text = name;
            lblPhoneNo.Text = contactno;
            lblphoneNumberMain.Text = contactno;
            lblEmailAdd.Text = email;
            lblemailMain.Text = email;
            lblGender.Text = gender;
            lblDoB.Text = dateofbirth;
            lblAdress.Text = address;
            txtUsername.Text = sessionManager.Username;
         }
        

        private void button5_Click(object sender, EventArgs e)
        {
            panel14.Visible = !panel14.Visible;
        }

        private void label26_Click(object sender, EventArgs e)
        {
            if (Home.stack.Count > 0)
            {
                Form previousForm = Home.stack.Pop();
                this.Hide();
                previousForm.Show();
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            sessionManager.Clear();
            Home frm = new Home();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Employee employee = new Employee();
            Home.stack.Push(this);
            this.Hide();
            employee.ShowDialog();
            this.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Department dpt = new Department();
            Home.stack.Push(this);
            this.Hide();
            dpt.ShowDialog();
            this.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            salary sal = new salary();
            Home.stack.Push(this);
            this.Hide();
            sal.ShowDialog();
            this.Show();
        }

        private void label18_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            Home.stack.Push(this);
            this.Hide();
            home.ShowDialog();
            this.Show();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            requestOrder ro = new requestOrder();
            this.Hide();
            ro.ShowDialog();
        }

        private void label16_Click(object sender, EventArgs e)
        {
            offer of = new offer();
            this.Hide();
            of.ShowDialog();
        }

        private void categoriesBtn_Click(object sender, EventArgs e)
        {
            ddMenu.Visible = !ddMenu.Visible;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            otcMedicine otc = new otcMedicine();
            Home.stack.Push(this);
            this.Hide();
            otc.ShowDialog();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            prescriptionMedicine p = new prescriptionMedicine();
            Home.stack.Push(this);
            this.Hide();
            p.ShowDialog();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            surgicalProduct o = new surgicalProduct();
            Home.stack.Push(this);
            this.Hide();
            o.ShowDialog();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            babyCare bc = new babyCare();
            Home.stack.Push(this);
            this.Hide();
            bc.ShowDialog();
        }


        private void manageProductBtn_Click(object sender, EventArgs e)
        {
            manageProduct manageProduct = new manageProduct();
            Home.stack.Push(this);
            this.Hide();
            manageProduct.ShowDialog();
        }

        private void accountAccessButton_Click(object sender, EventArgs e)
        {
            using (AccountManagement accounts = new AccountManagement())
                accounts.ShowDialog(this);
        }

        private void UpdateAdminPassword_Click(object sender, EventArgs e)
        {
            string identifier = txtUsername.Text.Trim();
            if (!String.Equals(identifier, sessionManager.Username, StringComparison.OrdinalIgnoreCase) &&
                !String.Equals(identifier, sessionManager.Email, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Enter your own username or email.", "Check account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtCurPass.Text.Length == 0 || txtNewPass.Text.Length < 8 || txtNewPass.Text != txtConPass.Text)
            {
                MessageBox.Show("Enter your current password, then matching new passwords of at least 8 characters.", "Check password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                using (SqlCommand read = new SqlCommand("SELECT PasswordHash FROM dbo.Users WHERE UserId=@id AND UPPER(Role)=N'ADMIN' AND IsActive=1", connection, transaction))
                {
                    read.Parameters.AddWithValue("@id", sessionManager.UserId);
                    object stored = read.ExecuteScalar();
                    if (stored == null || stored == DBNull.Value || !PasswordHasher.Verify(txtCurPass.Text, stored.ToString()))
                    {
                        transaction.Rollback();
                        MessageBox.Show("Current password is incorrect.", "Password not changed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    using (SqlCommand update = new SqlCommand("UPDATE dbo.Users SET PasswordHash=@hash WHERE UserId=@id", connection, transaction))
                    {
                        update.Parameters.AddWithValue("@hash", PasswordHasher.Hash(txtNewPass.Text));
                        update.Parameters.AddWithValue("@id", sessionManager.UserId);
                        update.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
            }

            txtCurPass.Clear(); txtNewPass.Clear(); txtConPass.Clear();
            MessageBox.Show("Password changed successfully.", "Password updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
