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
    public partial class order : ModernForm
    {
        Functions con;
        public order()
        {
            InitializeComponent();
            con = new Functions();
            ConfigureDataGridView();
            showData();
            Button printOrdersButton = new Button
            {
                Text = "Print order history",
                Size = new Size(190, 42),
                Location = new Point(ClientSize.Width - 220, 104),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            printOrdersButton.Click += delegate
            {
                DataTable table = orderTable.DataSource as DataTable;
                ReportPrinter.PreviewTable(this, "Customer order history", "Customer: " + sessionManager.Username, table, "Unit price (BDT)");
            };
            Controls.Add(printOrdersButton);
            printOrdersButton.BringToFront();
        }
        private void ConfigureDataGridView()
        {

            // Set alternating row colors for readability
            orderTable.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            // Set header styles
            orderTable.EnableHeadersVisualStyles = false;
            orderTable.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(255, 128, 0);
            orderTable.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            orderTable.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Set grid line color
            orderTable.GridColor = Color.Black;

            // Set default row styles
            orderTable.DefaultCellStyle.BackColor = Color.White;
            orderTable.DefaultCellStyle.ForeColor = Color.Black;
            orderTable.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            // Set selection styles
            orderTable.DefaultCellStyle.SelectionBackColor = Color.DarkOrange;
            orderTable.DefaultCellStyle.SelectionForeColor = Color.White;

            // Fit columns to the DataGridView
            orderTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Adjust row height to fit content
            orderTable.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Disable column resize by the user for a consistent layout
            orderTable.AllowUserToResizeColumns = false;

            // Set row and column headers visibility if needed
            orderTable.RowHeadersVisible = false;
            orderTable.ColumnHeadersVisible = true;
        }
        string currentUsername = sessionManager.Username;
        private void showData()
        {
            string Query = "SELECT pID AS [Item ID], pName AS [Product], CAST(price AS decimal(12,2)) AS [Unit price (BDT)], pStatus AS [Status] FROM dbo.ProductTable WHERE username = @username AND pStatus = N'Order placed' ORDER BY pName";
            var parameters = new Dictionary<string, object>
            {
                {"@username", currentUsername },
                
            };
            orderTable.DataSource = con.GetData(Query, parameters);
        }

        private void label26_Click(object sender, EventArgs e)
        {
            Home.ReturnToPrevious(this);
        }
    }
}
