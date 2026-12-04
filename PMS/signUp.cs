using System;
using System.Configuration;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Data.SqlClient;

namespace PMS
{
    
    public partial class signUp : ModernForm
    {
        public signUp()
        {
            InitializeComponent();
        }
        string mailFormat = "^([0-9a-zA-Z]([-\\.\\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\\w]*[0-9a-zA-Z]\\.)+[a-zA-Z]{2,9})$";
        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openfd = new OpenFileDialog();
            openfd.Filter = "Image Files| *.jpg;*.jpeg;*.png;*.svg;*.bmp|All Files|*.*";

            if(openfd.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openfd.FileName;
                PictureBox pb = new PictureBox();
                pb.Image = Image.FromFile(selectedFilePath);
            }
            
        }
        private void button3_Click(object sender, EventArgs e)
        {
            ClearValidationErrors();
            string firstName = txtFname.Text.Trim();
            string lastName = txtLname.Text.Trim();
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string contactNo = txtConNo.Text.Trim();
            string address = txtAddress.Text.Trim();

            if (String.IsNullOrWhiteSpace(firstName) || firstName.Length > 50) { SetValidationError(txtFname, errorProvider1, "Enter a first name of 1–50 characters."); return; }
            if (String.IsNullOrWhiteSpace(lastName) || lastName.Length > 50) { SetValidationError(txtLname, errorProvider2, "Enter a last name of 1–50 characters."); return; }
            if (!Regex.IsMatch(username, @"^[A-Za-z0-9_.-]{3,50}$")) { SetValidationError(txtUsername, errorProvider3, "Use 3–50 letters, numbers, dots, underscores, or hyphens."); return; }
            if (!Regex.IsMatch(email, mailFormat) || email.Length > 50) { SetValidationError(txtEmail, errorProvider4, "Enter a valid email address of at most 50 characters."); return; }
            if (!Regex.IsMatch(contactNo, @"^\+?[0-9]{7,15}$")) { SetValidationError(txtConNo, errorProvider5, "Enter a phone number with 7–15 digits."); return; }
            if (txtNPass.Text.Length < 8) { SetValidationError(txtNPass, errorProvider6, "Password must be at least 8 characters."); return; }
            if (txtCPass.Text.Length == 0) { SetValidationError(txtCPass, errorProvider7, "Confirm your password."); return; }
            if (!String.Equals(txtNPass.Text, txtCPass.Text, StringComparison.Ordinal)) { SetValidationError(txtCPass, errorProvider9, "Passwords do not match."); return; }
            if (String.IsNullOrWhiteSpace(address) || address.Length > 50) { SetValidationError(txtAddress, errorProvider8, "Enter an address of 1–50 characters."); return; }
            if (!DoBpicker.Checked || DoBpicker.Value.Date > DateTime.Today) { SetValidationError(DoBpicker, errorProvider10, "Choose a valid date of birth."); return; }

            string selectedGender = radioButton1.Checked ? radioButton1.Text :
                                    radioButton2.Checked ? radioButton2.Text :
                                    radioButton3.Checked ? radioButton3.Text : String.Empty;
            if (String.IsNullOrEmpty(selectedGender)) { SetValidationError(lblGender, errorProvider9, "Select a gender option."); return; }

            try
            {
                string passwordHash = PasswordHasher.Hash(txtNPass.Text);
                using (SqlConnection con = new SqlConnection(Database.ConnectionString))
                {
                    con.Open();
                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        using (SqlCommand duplicate = new SqlCommand("SELECT COUNT(*) FROM dbo.Users WHERE Email=@email OR Username=@username OR Email=@username OR Username=@email", con, transaction))
                        {
                            duplicate.Parameters.AddWithValue("@email", email);
                            duplicate.Parameters.AddWithValue("@username", username);
                            if (Convert.ToInt32(duplicate.ExecuteScalar()) != 0)
                                throw new InvalidOperationException("That username or email is already in use.");
                        }

                        using (SqlCommand user = new SqlCommand("INSERT INTO dbo.Users (FullName, Email, PasswordHash, Role, IsActive, CreatedAt, Username, Phone, DateOfBirth, Gender, Address) VALUES (@fullName, @email, @pass, N'Customer', 1, SYSUTCDATETIME(), @username, @phone, @dateOfBirth, @gender, @address)", con, transaction))
                        {
                            user.Parameters.AddWithValue("@fullName", firstName + " " + lastName);
                            user.Parameters.AddWithValue("@email", email);
                            user.Parameters.AddWithValue("@pass", passwordHash);
                            user.Parameters.AddWithValue("@username", username);
                            user.Parameters.AddWithValue("@phone", contactNo);
                            user.Parameters.AddWithValue("@dateOfBirth", DoBpicker.Value.Date);
                            user.Parameters.AddWithValue("@gender", selectedGender);
                            user.Parameters.AddWithValue("@address", address);
                            user.ExecuteNonQuery();
                        }

                        using (SqlCommand legacy = new SqlCommand("INSERT INTO dbo.SignUpTable(firstname, lastname, username, email, contactno, pass, dateofbirth, gender, address, IsActive) VALUES(@firstname, @lastname, @username, @email, @contactno, @pass, @dateofbirth, @gender, @address, 1)", con, transaction))
                        {
                            legacy.Parameters.AddWithValue("@firstname", firstName);
                            legacy.Parameters.AddWithValue("@lastname", lastName);
                            legacy.Parameters.AddWithValue("@username", username);
                            legacy.Parameters.AddWithValue("@email", email);
                            legacy.Parameters.AddWithValue("@contactno", contactNo);
                            legacy.Parameters.AddWithValue("@pass", passwordHash);
                            legacy.Parameters.AddWithValue("@dateofbirth", DoBpicker.Value.Date);
                            legacy.Parameters.AddWithValue("@gender", selectedGender);
                            legacy.Parameters.AddWithValue("@address", address);
                            legacy.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show("Account created successfully. You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (Home.stack.Count > 0)
                {
                    Form previousForm = Home.stack.Pop();
                    this.Hide();
                    previousForm.Show();
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Account exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    MessageBox.Show("That username is already in use. Choose another one.", "Account exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Could not create the account. Check the database connection and try again.", "Sign-up failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not create the account. Check the database configuration and try again.", "Sign-up failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearValidationErrors()
        {
            errorProvider1.Clear(); errorProvider2.Clear(); errorProvider3.Clear(); errorProvider4.Clear();
            errorProvider5.Clear(); errorProvider6.Clear(); errorProvider7.Clear(); errorProvider8.Clear();
            errorProvider9.Clear(); errorProvider10.Clear();
        }

        private static void SetValidationError(Control control, ErrorProvider provider, string message)
        {
            control.Focus();
            provider.SetError(control, message);
        }
      


        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtNPass.UseSystemPasswordChar = !checkBox1.Checked;
            txtCPass.UseSystemPasswordChar= !checkBox1.Checked;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            this.Hide();
            home.ShowDialog();
            this.Show();

        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            panel1.Visible = !panel1.Visible;
        }

        //Esc btn event
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if(keyData == Keys.Escape)
            {
                if(Home.stack.Count>0)
                {
                    Form previousForm = Home.stack.Pop();
                    this.Hide();
                    previousForm.Show();
                }
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }


        private void label2_Click(object sender, EventArgs e)
        {
            Contacts cn = new Contacts();
            Home.stack.Push(this);
            this.Hide();
            cn.ShowDialog();
            this.Show();
        }

        private void label18_Click(object sender, EventArgs e)
        {
            Home frm = new Home();
            Home.stack.Push(this);
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            prescriptionMedicine pm = new prescriptionMedicine();
            Home.stack.Push(this);
            this.Hide();
            pm.ShowDialog();
            this.Show();
        }


        private void label17_Click(object sender, EventArgs e)
        {
            requestOrder ro = new requestOrder();
            Home.stack.Push(this);
            this.Hide();
            ro.ShowDialog();
            this.Show();
        }

        private void label16_Click(object sender, EventArgs e)
        {
            offer of = new offer();
            Home.stack.Push(this);
            this.Hide();
            of.ShowDialog();
            this.Show();
        }

        private void label15_Click(object sender, EventArgs e)
        {
            location lc = new location();
            Home.stack.Push(this);
            this.Hide();
            lc.ShowDialog();
            this.Show();
        }

        //First Name
        private void txtFname_Leave(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtFname.Text) == true)
            {
                txtFname.Focus();
                errorProvider1.SetError(this.txtFname, "Please fill First Name");
            }
            else
            {
                errorProvider1.Clear();
            }
        }


        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (Home.stack.Count > 0)
            {
                Form previousForm = Home.stack.Pop();
                this.Hide();
                previousForm.Show();
            }
        }


        private void label18_MouseEnter(object sender, EventArgs e)
        {
            label18.ForeColor = ModernTheme.Primary;
        }

        private void label18_MouseLeave(object sender, EventArgs e)
        {
            label18.ForeColor = Color.Black;
        }

        private void label17_MouseEnter(object sender, EventArgs e)
        {
            label17.ForeColor = ModernTheme.Primary;
        }

        private void label17_MouseLeave(object sender, EventArgs e)
        {
            label17.ForeColor = Color.Black;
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
            label15.ForeColor = Color.Black;
        }



        private void label2_MouseEnter(object sender, EventArgs e)
        {
            label2.ForeColor = ModernTheme.Primary;
        }

        private void label2_MouseLeave(object sender, EventArgs e)
        {
            label2.ForeColor = Color.Black;
        }

        private void label1_MouseEnter(object sender, EventArgs e)
        {
            label1.ForeColor = ModernTheme.Primary;
        }

        private void label1_MouseLeave(object sender, EventArgs e)
        {
            label1.ForeColor = Color.Black;
        }
        private void label26_Click_1(object sender, EventArgs e)
        {
            if (Home.stack.Count > 0)
            {
                Form previousForm = Home.stack.Pop();
                this.Hide();
                previousForm.Show();
            }
        }

        private void button1_Click(object sender, EventArgs e)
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

        private void button4_Click(object sender, EventArgs e)
        {
            surgicalProduct su = new surgicalProduct();
            Home.stack.Push(this);
            this.Hide();
            su.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            otcMedicine otcMedicine = new otcMedicine();
            Home.stack.Push(this);
            this.Hide();
            otcMedicine.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            babyCare babyCare = new babyCare();
            Home.stack.Push(this);
            this.Hide();
            babyCare.ShowDialog();
        }

    }
}
