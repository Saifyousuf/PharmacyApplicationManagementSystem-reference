using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMS
{
    public partial class Employee : ModernForm
    {
        Functions con;
        public Employee()
        {
            InitializeComponent();
            if (!AccessControl.GuardAdminForm(this)) return;
            con = new Functions();
            ConfigureDataGridView();
            showEmployees();
            GetDept();
        }

        private void showEmployees()
        {
            string Query = "SELECT EmployeeId AS empID, FullName AS empName, Gender AS empGender, DepartmentId AS empDept, DateOfBirth AS empDob, JoiningDate AS empJDate, DailySalary AS empSal FROM dbo.Employees WHERE IsActive=1 ORDER BY FullName";
            empList.DataSource = con.GetData(Query);
        }

        private void GetDept()
        {
            string Query = "SELECT DepartmentId AS deptID, DepartmentName AS deptName FROM dbo.Departments ORDER BY DepartmentName";
            DataTable dt = con.GetData(Query);
            deptCb.DisplayMember = "deptName";
            deptCb.ValueMember = "deptID";
            deptCb.DataSource = dt;
        }

        int key = 0;
        private void empList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= empList.Rows.Count) return;
            DataGridViewRow row = empList.Rows[e.RowIndex];
            txtEmpName.Text = Convert.ToString(row.Cells[1].Value);
            genderCb.Text = Convert.ToString(row.Cells[2].Value);
            if (row.Cells[3].Value != DBNull.Value) deptCb.SelectedValue = row.Cells[3].Value;
            if (row.Cells[4].Value != DBNull.Value) dobDtp.Value = Convert.ToDateTime(row.Cells[4].Value);
            if (row.Cells[5].Value != DBNull.Value) jDateDtp.Value = Convert.ToDateTime(row.Cells[5].Value);
            txtSal.Text = Convert.ToString(row.Cells[6].Value);
            key = String.IsNullOrWhiteSpace(txtEmpName.Text) ? 0 : Convert.ToInt32(row.Cells[0].Value);
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            key = 0;
            try
            {
                if (String.IsNullOrWhiteSpace(txtEmpName.Text) || genderCb.SelectedIndex == -1 || !decimal.TryParse(txtSal.Text, out decimal salary) || salary < 0)
                {
                    MessageBox.Show("Data missing!!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string Name = txtEmpName.Text;
                string Gender = genderCb.SelectedItem.ToString();
                int Dept = Convert.ToInt32(deptCb.SelectedValue.ToString());
                string Dob = dobDtp.Value.ToString("yyyy-MM-dd");
                string jDate = jDateDtp.Value.ToString("yyyy-MM-dd");
                string Query = "INSERT INTO dbo.Employees (FullName, Gender, DepartmentId, DateOfBirth, JoiningDate, DailySalary, IsActive) VALUES (@Name, @Gender, @Dept, @Dob, @jDate, @Salary, 1)";
                Dictionary<string, object> parameters = new Dictionary<string, object>
                {
                    { "@Name", Name },
                    { "@Gender", Gender },
                    { "@Dept", Dept },
                    { "@Dob", Dob },
                    { "@jDate", jDate },
                    { "@Salary", salary }
                };

                con.setData(Query, parameters);
                showEmployees();
                MessageBox.Show("New employee added successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(txtEmpName.Text) || genderCb.SelectedIndex == -1 || !decimal.TryParse(txtSal.Text, out decimal salary) || salary < 0 || key == 0)
                {
                    MessageBox.Show("Data missing!!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string Name = txtEmpName.Text;
                string Gender = genderCb.SelectedItem.ToString();
                int Dept = Convert.ToInt32(deptCb.SelectedValue.ToString());
                string Dob = dobDtp.Value.ToString("yyyy-MM-dd");
                string jDate = jDateDtp.Value.ToString("yyyy-MM-dd");
                string Query = "UPDATE dbo.Employees SET FullName = @Name, Gender = @Gender, DepartmentId = @Dept, DateOfBirth = @Dob, JoiningDate = @jDate, DailySalary = @Salary WHERE EmployeeId = @ID AND IsActive=1";
                Dictionary<string, object> parameters = new Dictionary<string, object>
                {
                    { "@Name", Name },
                    { "@Gender", Gender },
                    { "@Dept", Dept },
                    { "@Dob", Dob },
                    { "@jDate", jDate },
                    { "@Salary", salary },
                    { "@ID", key }
                };

                con.setData(Query, parameters);
                showEmployees();
                MessageBox.Show("Employee's info updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (key == 0)
                {
                    MessageBox.Show("No employee selected!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string empQuery = "UPDATE dbo.Employees SET IsActive=0 WHERE EmployeeId=@empID; UPDATE dbo.Users SET IsActive=0 WHERE UserId=(SELECT UserId FROM dbo.Employees WHERE EmployeeId=@empID AND UserId IS NOT NULL);";
                Dictionary<string, object> empParams = new Dictionary<string, object>
                {
                    { "@empID", key }
                };
                con.setData(empQuery, empParams);
                showEmployees();
                MessageBox.Show("Employee's info deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            // Set alternating row colors for readability
            empList.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            // Set header styles
            empList.EnableHeadersVisualStyles = false;
            empList.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(255, 128, 0);
            empList.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            empList.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Set grid line color
            empList.GridColor = Color.Black;

            // Set default row styles
            empList.DefaultCellStyle.BackColor = Color.White;
            empList.DefaultCellStyle.ForeColor = Color.Black;
            empList.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            // Set selection styles
            empList.DefaultCellStyle.SelectionBackColor = Color.DarkOrange;
            empList.DefaultCellStyle.SelectionForeColor = Color.White;

            // Fit columns to the DataGridView
            empList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Adjust row height to fit content
            empList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Disable column resize by the user for a consistent layout
            empList.AllowUserToResizeColumns = false;

            // Set row and column headers visibility if needed
            empList.RowHeadersVisible = false;
            empList.ColumnHeadersVisible = true;
        }

        private void ClearFields()
        {
            txtEmpName.Text = "";
            txtSal.Text = "";
            genderCb.SelectedIndex = -1;
            deptCb.SelectedIndex = -1;
            dobDtp.Value = DateTime.Now;
            jDateDtp.Value = DateTime.Now;
            key = 0;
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

        private void label18_Click(object sender, EventArgs e)
        {
            Home fm = new Home();
            Home.stack.Push(this);
            this.Hide();
            fm.ShowDialog();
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

        private void label13_Click(object sender, EventArgs e)
        {
            Contacts cn = new Contacts();
            Home.stack.Push(this);
            this.Hide();
            cn.ShowDialog();
            this.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            adminDashboard ad = new adminDashboard();
            Home.stack.Push(this);
            this.Hide();
            ad.ShowDialog();
            this.Show();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee();
            Home.stack.Push(this);
            this.Hide();
            emp.ShowDialog();
            this.Show();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Department dpt = new Department();
            Home.stack.Push(this);
            this.Hide();
            dpt.ShowDialog();
            this.Show();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            salary sal = new salary();
            Home.stack.Push(this);
            this.Hide();
            sal.ShowDialog();
            this.Show();
        }
        //Design menuBtn
        private void label1_MouseEnter(object sender, EventArgs e)
        {
            categoriesBtn.ForeColor = ModernTheme.Primary;
        }

        private void label1_MouseLeave(object sender, EventArgs e)
        {
            categoriesBtn.ForeColor = Color.Black;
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
            label16.ForeColor = Color.Black;
        }

        private void label15_MouseEnter(object sender, EventArgs e)
        {
            label15.ForeColor = ModernTheme.Primary;
        }

        private void label15_MouseLeave(object sender, EventArgs e)
        {
            label15.ForeColor = Color.Black;
        }

        private void label13_MouseEnter(object sender, EventArgs e)
        {
            label13.ForeColor = ModernTheme.Primary;
        }

        private void label13_MouseLeave(object sender, EventArgs e)
        {
            label13.ForeColor = Color.Black;
        }



        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void categoriesBtn_Click(object sender, EventArgs e)
        {
            ddMenu.Visible = !ddMenu.Visible;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            prescriptionMedicine pm = new prescriptionMedicine();
            Home.stack.Push(this);
            this.Hide();
            pm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            surgicalProduct sp = new surgicalProduct();
            Home.stack.Push(this);
            this.Hide();
            sp.ShowDialog();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            otcMedicine otc = new otcMedicine();
            Home.stack.Push(this);
            this.Hide();
            otc.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            babyCare bc = new babyCare();
            Home.stack.Push(this);
            this.Hide();
            bc.ShowDialog();
        }

    }
}
