using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PMS
{
    public sealed class ProductSearch : ModernForm
    {
        private readonly TextBox searchBox;
        private readonly DataGridView results;
        private readonly Label status;

        public ProductSearch()
        {
            Text = "Search products | SINDROM";
            ClientSize = new Size(1000, 650);
            MinimumSize = new Size(760, 480);

            Label title = new Label
            {
                Text = "Find a product",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(34, 30)
            };
            Label subtitle = new Label
            {
                Text = "Search the current SINDROM catalog by product name.",
                AutoSize = true,
                ForeColor = Color.FromArgb(96, 112, 124),
                Location = new Point(38, 76)
            };
            searchBox = new TextBox
            {
                Font = new Font("Segoe UI", 12),
                Location = new Point(38, 120),
                Size = new Size(600, 36),
                MaxLength = 50
            };
            Button searchButton = MakeButton("Search", new Point(654, 118), new Size(130, 40));
            searchButton.Click += delegate { LoadProducts(); };
            Button addButton = MakeButton("Add selected to cart", new Point(798, 118), new Size(164, 40));
            addButton.Click += AddSelectedToCart;

            results = new DataGridView
            {
                Location = new Point(38, 178),
                Size = new Size(924, 390),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            status = new Label
            {
                Text = "Type a product name, or leave the field empty to see all items.",
                AutoSize = true,
                Location = new Point(40, 584),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                ForeColor = Color.FromArgb(96, 112, 124)
            };
            Button backButton = MakeButton("Back", new Point(850, 574), new Size(112, 42));
            backButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            backButton.Click += delegate { Home.ReturnToPrevious(this); };

            Controls.AddRange(new Control[] { title, subtitle, searchBox, searchButton, addButton, results, status, backButton });
            searchBox.TextChanged += delegate { LoadProducts(); };
            Shown += delegate { searchBox.Focus(); LoadProducts(); };
        }

        private static Button MakeButton(string text, Point location, Size size)
        {
            return new Button
            {
                Text = text,
                Location = location,
                Size = size,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = ModernTheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT pID AS [Product ID], pName AS [Product name], CAST(Price AS decimal(12,2)) AS [Price (BDT)] FROM dbo.mProduct WHERE @q=N'' OR pName LIKE @pattern ORDER BY pName", connection))
                {
                    string query = searchBox.Text.Trim();
                    adapter.SelectCommand.Parameters.Add("@q", SqlDbType.VarChar, 50).Value = query;
                    adapter.SelectCommand.Parameters.Add("@pattern", SqlDbType.VarChar, 102).Value = "%" + query + "%";
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    results.DataSource = table;
                    if (results.Columns.Contains("Product ID"))
                        results.Columns["Product ID"].Visible = false;
                    status.Text = table.Rows.Count + " product(s) found in the catalog.";
                }
            }
            catch (Exception)
            {
                results.DataSource = null;
                status.Text = "Could not load products. Check the database connection.";
            }
        }

        private void AddSelectedToCart(object sender, EventArgs e)
        {
            if (!sessionManager.IsCustomer || String.IsNullOrWhiteSpace(sessionManager.Username))
            {
                MessageBox.Show(this, "Sign in with a customer account to add products to your cart.", "Customer sign in required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (results.CurrentRow == null || results.CurrentRow.IsNewRow)
            {
                MessageBox.Show(this, "Select a product first.", "No product selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int productId = Convert.ToInt32(results.CurrentRow.Cells["Product ID"].Value);
                string productName = Convert.ToString(results.CurrentRow.Cells["Product name"].Value);
                decimal price = Convert.ToDecimal(results.CurrentRow.Cells["Price (BDT)"].Value);
                string cartRowId = "SINDROM-" + Guid.NewGuid().ToString("N");

                using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
                using (SqlCommand command = new SqlCommand("INSERT INTO dbo.ProductTable (pID, pName, price, pStatus, username) VALUES (@rowId, @name, @price, N'Cart', @username)", connection))
                {
                    command.Parameters.Add("@rowId", SqlDbType.VarChar, 50).Value = cartRowId;
                    command.Parameters.Add("@name", SqlDbType.VarChar, 50).Value = productName;
                    command.Parameters.Add("@price", SqlDbType.Float).Value = (double)price;
                    command.Parameters.Add("@username", SqlDbType.VarChar, 50).Value = sessionManager.Username;
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                MessageBox.Show(this, productName + " was added to your cart.", "Added to cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Could not add the product to your cart. Check the database connection and try again.", "Cart update failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
