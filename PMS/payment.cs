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

namespace PMS
{
    public partial class payment : ModernForm
    {
        Functions con;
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
            if (Home.stack.Count > 0)
            {
                Form previousForm = Home.stack.Pop();
                this.Hide();
                previousForm.Show();
            }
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

            string query = "UPDATE ProductTable SET pStatus = @pstatus WHERE username = @username AND pStatus = 'Cart'";
            var parameters = new Dictionary<string, object>
            {
                { "@pstatus", status },
                { "@username", sessionManager.Username }
            };
            int updatedRows = con.setData(query, parameters);
            if (updatedRows < 1)
            {
                MessageBox.Show("Your cart is empty or the order could not be saved.", "Order not placed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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
