using DailyCashBook.Helpers;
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

namespace DailyCashBook.Forms
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            SetupListView();
            LoadUsers(); // Load users when form starts
            LoadTodaySales(); // Load today's sales into the sales list
            LoadActivityLogs(); // Load activity logs
        }

        private void SetupListView()
        {
            // Set the view to show details for employees
            lvEmployees.View = View.Details;
            
            // Add columns for employees
            lvEmployees.Columns.Clear();
            lvEmployees.Columns.Add("ID", 50);
            lvEmployees.Columns.Add("Username", 120);
            lvEmployees.Columns.Add("Full Name", 150);
            lvEmployees.Columns.Add("Role", 100);
            lvEmployees.Columns.Add("Tel", 120);

            // Enable full row select and grid lines
            lvEmployees.FullRowSelect = true;
            lvEmployees.GridLines = true;

            // Set up today's sales listview with columns (show rows & columns like lvEmployees)
            lvTodaySales.View = View.Details;
            lvTodaySales.FullRowSelect = true;
            lvTodaySales.GridLines = true;

            lvTodaySales.Columns.Clear();
            lvTodaySales.Columns.Add("Sale ID", 60);
            lvTodaySales.Columns.Add("Date", 90);
            lvTodaySales.Columns.Add("Username", 100);
            lvTodaySales.Columns.Add("Item No", 60);
            lvTodaySales.Columns.Add("Description", 180);
            lvTodaySales.Columns.Add("Qty", 60);
            lvTodaySales.Columns.Add("Unit Price", 90);
            lvTodaySales.Columns.Add("Amount", 90);
            lvTodaySales.Columns.Add("Profit", 90);

            // Activity logs columns
            lvActivityLogs.View = View.Details;
            lvActivityLogs.FullRowSelect = true;
            lvActivityLogs.GridLines = false;
            lvActivityLogs.Columns.Clear();
            lvActivityLogs.Columns.Add("Timestamp", 150);
            lvActivityLogs.Columns.Add("Message", 500);
        }

        private void LoadUsers()
        {
            try
            {
                lvEmployees.Items.Clear();
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT UserId, Username, FullName, Role, Tel 
                                   FROM Users 
                                   WHERE (@Search IS NULL 
                                         OR Username LIKE @Search 
                                         OR FullName LIKE @Search 
                                         OR Tel LIKE @Search)";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        string searchTerm = !string.IsNullOrWhiteSpace(txtSearch.Text) 
                            ? $"%{txtSearch.Text}%" 
                            : null;
                        cmd.Parameters.AddWithValue("@Search", (object)searchTerm ?? DBNull.Value);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ListViewItem item = new ListViewItem(reader["UserId"].ToString());
                                item.SubItems.Add(reader["Username"].ToString());
                                item.SubItems.Add(reader["FullName"].ToString());
                                item.SubItems.Add(reader["Role"].ToString());
                                item.SubItems.Add(reader["Tel"].ToString());
                                lvEmployees.Items.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Load today's sales into lvTodaySales as rows with columns
        // Optional searchTerm filters by username, description, or item number
        private void LoadTodaySales(string searchTerm = null)
        {
            try
            {
                lvTodaySales.Items.Clear();

                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();

                    string query = @"SELECT d.SaleId, d.SaleDate, d.UserId, u.Username, d.ItemNo, d.Description, d.Quantity, d.UnitPrice, d.Amount, d.Profit
                                     FROM DailySales d
                                     LEFT JOIN Users u ON d.UserId = u.UserId
                                     WHERE d.SaleDate = @Today
                                         AND (@Search IS NULL OR u.Username LIKE @Search OR d.Description LIKE @Search OR CONVERT(VARCHAR(50), d.ItemNo) LIKE @Search)
                                     ORDER BY d.SaleId ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Ensure parameter is sent as DATE (no time component)
                        cmd.Parameters.Add("@Today", SqlDbType.Date).Value = DateTime.Today;

                        string like = !string.IsNullOrWhiteSpace(searchTerm) ? $"%{searchTerm}%" : ( !string.IsNullOrWhiteSpace(txtSearch.Text) ? $"%{txtSearch.Text}%" : null );
                        if (like != null)
                            cmd.Parameters.AddWithValue("@Search", like);
                        else
                            cmd.Parameters.AddWithValue("@Search", DBNull.Value);

                        int rowCount = 0;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                rowCount++;

                                var saleId = reader["SaleId"] != DBNull.Value ? reader["SaleId"].ToString() : string.Empty;
                                var saleDate = reader["SaleDate"] != DBNull.Value ? Convert.ToDateTime(reader["SaleDate"]).ToShortDateString() : string.Empty;
                                var username = reader["Username"] != DBNull.Value ? reader["Username"].ToString() : string.Empty;
                                var itemNo = reader["ItemNo"] != DBNull.Value ? reader["ItemNo"].ToString() : string.Empty;
                                var desc = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : string.Empty;
                                var qty = reader["Quantity"] != DBNull.Value ? reader["Quantity"].ToString() : string.Empty;
                                var unitPrice = reader["UnitPrice"] != DBNull.Value ? Convert.ToDecimal(reader["UnitPrice"]).ToString("C") : string.Empty;
                                var amount = reader["Amount"] != DBNull.Value ? Convert.ToDecimal(reader["Amount"]).ToString("C") : string.Empty;
                                var profit = reader["Profit"] != DBNull.Value ? Convert.ToDecimal(reader["Profit"]).ToString("C") : string.Empty;

                                var item = new ListViewItem(saleId);
                                item.SubItems.Add(saleDate);
                                item.SubItems.Add(username);
                                item.SubItems.Add(itemNo);
                                item.SubItems.Add(desc);
                                item.SubItems.Add(qty);
                                item.SubItems.Add(unitPrice);
                                item.SubItems.Add(amount);
                                item.SubItems.Add(profit);

                                lvTodaySales.Items.Add(item);
                            }
                        }

                        // If there were no rows for today, show recent sales (as rows)
                        if (rowCount == 0)
                        {
                            // display a single row note
                            var note = new ListViewItem("-");
                            note.SubItems.Add("No sales for today. Showing recent sales");
                            // add empty subitems to match column count
                            for (int i = note.SubItems.Count; i < lvTodaySales.Columns.Count; i++)
                                note.SubItems.Add(string.Empty);
                            lvTodaySales.Items.Add(note);

                            string recentQuery = @"SELECT TOP 20 d.SaleId, d.SaleDate, d.UserId, u.Username, d.ItemNo, d.Description, d.Quantity, d.UnitPrice, d.Amount, d.Profit
                                                   FROM DailySales d
                                                   LEFT JOIN Users u ON d.UserId = u.UserId
                                                   ORDER BY d.SaleDate DESC, d.SaleId DESC";

                            using (SqlCommand recentCmd = new SqlCommand(recentQuery, conn))
                            using (SqlDataReader recentReader = recentCmd.ExecuteReader())
                            {
                                while (recentReader.Read())
                                {
                                    var saleId = recentReader["SaleId"] != DBNull.Value ? recentReader["SaleId"].ToString() : string.Empty;
                                    var saleDate = recentReader["SaleDate"] != DBNull.Value ? Convert.ToDateTime(recentReader["SaleDate"]).ToShortDateString() : string.Empty;
                                    var username = recentReader["Username"] != DBNull.Value ? recentReader["Username"].ToString() : string.Empty;
                                    var itemNo = recentReader["ItemNo"] != DBNull.Value ? recentReader["ItemNo"].ToString() : string.Empty;
                                    var desc = recentReader["Description"] != DBNull.Value ? recentReader["Description"].ToString() : string.Empty;
                                    var qty = recentReader["Quantity"] != DBNull.Value ? recentReader["Quantity"].ToString() : string.Empty;
                                    var unitPrice = recentReader["UnitPrice"] != DBNull.Value ? Convert.ToDecimal(recentReader["UnitPrice"]).ToString("C") : string.Empty;
                                    var amount = recentReader["Amount"] != DBNull.Value ? Convert.ToDecimal(recentReader["Amount"]).ToString("C") : string.Empty;
                                    var profit = recentReader["Profit"] != DBNull.Value ? Convert.ToDecimal(recentReader["Profit"]).ToString("C") : string.Empty;

                                    var item = new ListViewItem(saleId);
                                    item.SubItems.Add(saleDate);
                                    item.SubItems.Add(username);
                                    item.SubItems.Add(itemNo);
                                    item.SubItems.Add(desc);
                                    item.SubItems.Add(qty);
                                    item.SubItems.Add(unitPrice);
                                    item.SubItems.Add(amount);
                                    item.SubItems.Add(profit);

                                    lvTodaySales.Items.Add(item);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading today's sales: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // New: Activity log loader
        private void LoadActivityLogs()
        {
            try
            {
                lvActivityLogs.Items.Clear();

                var lines = ActivityLogger.ReadRecent(200);
                foreach (var line in lines)
                {
                    // each line: "yyyy-MM-dd HH:mm:ss | message"
                    var parts = line.Split(new[] { " | " }, StringSplitOptions.None);
                    var ts = parts.Length > 0 ? parts[0] : string.Empty;
                    var msg = parts.Length > 1 ? parts[1] : string.Empty;

                    var item = new ListViewItem(ts);
                    item.SubItems.Add(msg);
                    lvActivityLogs.Items.Add(item);
                }
            }
            catch
            {
                // ignore logging errors
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var frm = new frmNewEmp()) // We'll rename this to frmNewUser later
            {
                frm.Text = "New User";
                frm.ShowDialog();
                if (frm.DialogResult == DialogResult.OK)
                {
                    LoadUsers(); // Refresh the list after adding
                    ActivityLogger.Log($"User created: {frm.Username}");
                    LoadActivityLogs();
                }
            }
        }

        private void txtSearch_ContentChanged(object sender, EventArgs e)
        {
            LoadUsers(); // Reload with filter when search text changes
            LoadTodaySales(); // also filter today's sales by the same search text
        }
    }
}
