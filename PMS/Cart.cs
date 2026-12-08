using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Xml.Linq;
using System.Text.RegularExpressions;

namespace PMS
{
    public partial class Cart : ModernForm
    {
        //FUnctions from Functions class where I define the database
        Functions con;
        private string selectedProductId;
        public Cart()
        {
            InitializeComponent();
            ConfigureDataGridView();
            con = new Functions();
            showData();
        }

        string currentUsername = sessionManager.Username;
        private void ConfigureDataGridView()
        {
            cartList.CellContentClick += new DataGridViewCellEventHandler(cartList_CellContentClick);

            // Set alternating row colors for readability
            cartList.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            // Set header styles
            cartList.EnableHeadersVisualStyles = false;
            cartList.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(255, 128, 0);
            cartList.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            cartList.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Set grid line color
            cartList.GridColor = Color.Black;

            // Set default row styles
            cartList.DefaultCellStyle.BackColor = Color.White;
            cartList.DefaultCellStyle.ForeColor = Color.Black;
            cartList.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            // Set selection styles
            cartList.DefaultCellStyle.SelectionBackColor = Color.DarkOrange;
            cartList.DefaultCellStyle.SelectionForeColor = Color.White;

            // Fit columns to the DataGridView
            cartList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Adjust row height to fit content
            cartList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Disable column resize by the user for a consistent layout
            cartList.AllowUserToResizeColumns = false;

            // Set row and column headers visibility if needed
            cartList.RowHeadersVisible = false;
            cartList.ColumnHeadersVisible = true;
        }
        private void showData()
        {
            string Query = "SELECT pID, pName AS [Product], CAST(price AS decimal(12,2)) AS [Unit price (BDT)] FROM dbo.ProductTable WHERE username = @username AND pStatus = N'Cart' ORDER BY pName";
            var parameters = new Dictionary<string, object>
            {
                {"@username", currentUsername }
            };
            cartList.DataSource = con.GetData(Query, parameters);
        }
        private void cartList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < cartList.Rows.Count)
            {
                var selectedRow = cartList.Rows[e.RowIndex];
                if (!selectedRow.IsNewRow && selectedRow.Cells["pID"].Value != null)
                    selectedProductId = Convert.ToString(selectedRow.Cells["pID"].Value);
            }
        }

        private void SumPrices()
        {
            double sum = 0;
            foreach (DataGridViewRow row in cartList.Rows)
            {
                if (row.Cells[2].Value != null)
                {
                    double value;
                    if (double.TryParse(row.Cells[2].Value.ToString(), out value))
                    {
                        sum += value;
                    }
                }
            }

            MessageBox.Show($"Your total bill is: {sum} bdt", "Success",MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void deleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(selectedProductId))
                {
                    MessageBox.Show("No item selected for deletion.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string Query = "DELETE FROM dbo.ProductTable WHERE pID = @pID AND username = @username AND pStatus = N'Cart'";
                var parameters = new Dictionary<string, object>
                {
                    { "@pID", selectedProductId },
                    { "@username", currentUsername }
                };

                con.setData(Query, parameters);
                showData();
                //Debugging
                MessageBox.Show("Item deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                selectedProductId = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void label26_Click(object sender, EventArgs e)
        {
            Home.ReturnToPrevious(this);
        }

        private void orderBtn_Click(object sender, EventArgs e)
        {
            SumPrices();
            payment payment = new payment();
            this.Hide();
            payment.ShowDialog();
        }

        private void categoriesBtn_Click(object sender, EventArgs e)
        {
            ddMenu.Visible = !ddMenu.Visible;   
        }

        private void button15_Click(object sender, EventArgs e)
        {
            prescriptionMedicine pm = new prescriptionMedicine();
            Home.stack.Push(this);
            this.Hide();
            pm.ShowDialog();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            surgicalProduct sp = new surgicalProduct();
            Home.stack.Push(this);
            this.Hide();
            sp.ShowDialog();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            otcMedicine om = new otcMedicine();
            Home.stack.Push(this);
            this.Hide();
            om.ShowDialog();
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
