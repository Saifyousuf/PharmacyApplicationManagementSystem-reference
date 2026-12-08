using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PMS
{
    public partial class payment : ModernForm
    {
        Functions con;
        private Button printReceiptButton;
        private DataTable lastOrderItems;
        private string lastOrderReference;
        public payment()
        {
            InitializeComponent();
            con = new Functions();
            panelCard.Visible = false;
            mobileBankingPanel.Visible = false;

            Label paymentNotice = new Label();
            paymentNotice.AutoSize = false;
            paymentNotice.TextAlign = ContentAlignment.MiddleCenter;
            paymentNotice.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            paymentNotice.ForeColor = Color.DarkSlateGray;
            paymentNotice.Text = "Demo checkout only. Payment gateways are not connected; do not enter real payment details.";
            paymentNotice.Location = new Point(420, 380);
            paymentNotice.Size = new Size(1080, 60);
            Controls.Add(paymentNotice);
            paymentNotice.BringToFront();

            System.Windows.Forms.Button demoOrderButton = new System.Windows.Forms.Button();
            demoOrderButton.Text = "Place demo order";
            demoOrderButton.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            demoOrderButton.Size = new Size(230, 56);
            demoOrderButton.Location = new Point(845, 465);
            demoOrderButton.Click += (sender, args) => PlaceOrder();
            Controls.Add(demoOrderButton);
            demoOrderButton.BringToFront();

            printReceiptButton = new System.Windows.Forms.Button
            {
                Text = "Print demo receipt",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Size = new Size(230, 48),
                Location = new Point(845, 530),
                Visible = false
            };
            printReceiptButton.Click += delegate
            {
                if (lastOrderItems != null)
                    ReportPrinter.PreviewTable(this, "Purchase receipt", "" + lastOrderReference + "  |  DEMO ORDER — PAYMENT NOT PROCESSED", lastOrderItems, "Unit price (BDT)");
            };
            Controls.Add(printReceiptButton);
            printReceiptButton.BringToFront();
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

        private void bkashBtn_Click(object sender, EventArgs e)
        {
            ShowDemoPaymentNotice();
        }

        private void nagadBtn_Click(object sender, EventArgs e)
        {
            ShowDemoPaymentNotice();
        }

        private void rocketBtn_Click(object sender, EventArgs e)
        {
            ShowDemoPaymentNotice();
        }

        private void cardBtn_Click(object sender, EventArgs e)
        {
            ShowDemoPaymentNotice();
        }

        private static void ShowDemoPaymentNotice()
        {
            MessageBox.Show("Real card and mobile payments are not connected. Use the demo order button without entering payment credentials.", "Demo checkout", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Home.ReturnToPrevious(this);
        }
        string status = "Order placed";
        private void cardMakePaymentbtn_Click(object sender, EventArgs e)
        {
            try
            {
                PlaceOrder();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mobileBankingBtn_Click(object sender, EventArgs e)
        {
            try
            {
                PlaceOrder();
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PlaceOrder()
        {
            if (!sessionManager.IsCustomer || String.IsNullOrWhiteSpace(sessionManager.Username))
            {
                MessageBox.Show("Please sign in before placing an order.", "Sign-in required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable items = new DataTable();
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    using (SqlCommand select = new SqlCommand("SELECT pName AS [Product], CAST(price AS decimal(12,2)) AS [Unit price (BDT)] FROM dbo.ProductTable WHERE username=@username AND pStatus=N'Cart' ORDER BY pName", connection, transaction))
                    {
                        select.Parameters.Add("@username", SqlDbType.VarChar, 50).Value = sessionManager.Username;
                        using (SqlDataReader reader = select.ExecuteReader())
                            items.Load(reader);
                    }
                    if (items.Rows.Count == 0)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Your cart is empty or the order could not be saved.", "Order not placed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using (SqlCommand update = new SqlCommand("UPDATE dbo.ProductTable SET pStatus=@status WHERE username=@username AND pStatus=N'Cart'", connection, transaction))
                    {
                        update.Parameters.Add("@status", SqlDbType.VarChar, 50).Value = status;
                        update.Parameters.Add("@username", SqlDbType.VarChar, 50).Value = sessionManager.Username;
                        if (update.ExecuteNonQuery() < 1)
                        {
                            transaction.Rollback();
                            MessageBox.Show("Your cart is empty or the order could not be saved.", "Order not placed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    transaction.Commit();
                }
            }

            lastOrderItems = items;
            lastOrderReference = "SINDROM-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            printReceiptButton.Visible = true;
            MessageBox.Show("Order placed. This demo does not process real payments.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
