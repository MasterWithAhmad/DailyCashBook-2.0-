using DailyCashBook.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DailyCashBook.Forms
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
            lblLoggedInUser.Text = Session.FullName;
            lblTel.Text = Session.Tel;
            LoadSales();
            UpdateTotals();
            GenerateNextItemNo();

            // Subscribe to events that should trigger total updates
            dgvSales.RowsAdded += (s, e) => UpdateTotals();
            dgvSales.RowsRemoved += (s, e) => UpdateTotals();
            dgvSales.CellValueChanged += (s, e) => UpdateTotals();

            // Add event handlers for automatic calculation
            txtQuantity.ValueChanged += (s, e) => CalculateRowTotals();
            txtUnitPrice.ValueChanged += (s, e) => CalculateRowTotals();
        }

        private void UpdateTotals()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT 
                                ISNULL(SUM(Amount), 0) AS TotalAmount, 
                                ISNULL(SUM(Profit), 0) AS TotalProfit 
                             FROM DailySales";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        decimal totalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount"));
                        decimal totalProfit = reader.GetDecimal(reader.GetOrdinal("TotalProfit"));

                        lblTotalAmount.Text = totalAmount.ToString("C2");
                        lblTotalProfit.Text = totalProfit.ToString("C2");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to calculate totals: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateNextItemNo()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT ISNULL(MAX(ItemNo), 0) + 1 FROM DailySales";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        int nextNo = Convert.ToInt32(cmd.ExecuteScalar());
                        lblNo.Text = nextNo.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating Item No: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSales()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    string query = @"SELECT 
                                ItemNo, 
                                Description, 
                                Quantity, 
                                UnitPrice, 
                                Amount, 
                                Profit, 
                                SaleDate, 
                                (SELECT FullName FROM Users WHERE Users.UserId = DailySales.UserId) AS FullName
                             FROM DailySales
                             ORDER BY SaleDate DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvSales.DataSource = dt;

                    dgvSales.Columns["Amount"].DefaultCellStyle.Format = "C2"; // Adds $ symbol
                    dgvSales.Columns["Profit"].DefaultCellStyle.Format = "C2";

                    dgvSales.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load sales: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateRowTotals()
        {
            try
            {
                decimal quantity = txtQuantity.Value;
                decimal unitPrice = txtUnitPrice.Value;
                
                // Calculate total amount
                decimal totalAmount = quantity * unitPrice;
                lblAmount.Text = totalAmount.ToString("C2");

                // Calculate profit (assuming 20% profit margin - adjust as needed)
                decimal profitMargin = 0.20m; // 20%
                decimal profit = totalAmount * profitMargin;
                lblProfit.Text = profit.ToString("C2");
            }
            catch (Exception)
            {
                // Silent handling as this is a live calculation
                lblAmount.Text = "0.00";
                lblProfit.Text = "0.00";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string description = txtDescription.Text.Trim();
                decimal quantity = txtQuantity.Value;
                decimal unitPrice = txtUnitPrice.Value;
                decimal amount = decimal.Parse(lblAmount.Text.Replace("$", ""));
                decimal profit = decimal.Parse(lblProfit.Text.Replace("$", ""));

                if (quantity <= 0)
                {
                    MessageBox.Show("Please enter a valid quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (unitPrice <= 0)
                {
                    MessageBox.Show("Please enter a valid unit price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (amount <= 0)
                {
                    MessageBox.Show("Please enter a valid amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (profit <= 0)
                {
                    MessageBox.Show("Please enter a valid profit.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO DailySales (SaleDate, UserId, ItemNo, Description, Quantity, UnitPrice, Amount, Profit) 
                                   VALUES (@SaleDate, @UserId, @ItemNo, @Description, @Quantity, @UnitPrice, @Amount, @Profit)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SaleDate", dtpSaleDate.Value);
                        cmd.Parameters.AddWithValue("@UserId", Session.UserId);
                        cmd.Parameters.AddWithValue("@ItemNo", Convert.ToInt32(lblNo.Text));
                        cmd.Parameters.AddWithValue("@Description", description);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);
                        cmd.Parameters.AddWithValue("@UnitPrice", unitPrice);
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@Profit", profit);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Sale saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSales();
                        UpdateTotals();
                        GenerateNextItemNo();
                        ResetFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving sale: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetFields()
        {
            txtDescription.Clear();
            txtQuantity.Value = 0;
            txtUnitPrice.Value = 0;
            lblAmount.Text = "0.00";
            lblProfit.Text = "0.00";
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        private void btnPrintSummary_Click(object sender, EventArgs e)
        {
            try
            {
                // Set document first
                printPreviewDialog1.Document = printDocument1;

                DialogResult result = MessageBox.Show("Do you want to preview the print before printing?", "Print Preview",
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    printPreviewDialog1.ShowDialog();
                }
                else if (result == DialogResult.No)
                {
                    PrintDialog pd = new PrintDialog();
                    pd.Document = printDocument1;

                    if (pd.ShowDialog() == DialogResult.OK)
                    {
                        printDocument1.Print();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Print failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.UserId = 0;
            Session.FullName = "";
            Session.Tel = "";

            this.Hide();
            new Login().Show();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font fontTitle = new Font("Arial", 16, FontStyle.Bold);
            Font fontHeader = new Font("Arial", 10, FontStyle.Bold);
            Font fontBody = new Font("Arial", 10);
            int y = 40;

            // Centered Title
            string title = "Daily Cash Book";
            SizeF titleSize = g.MeasureString(title, fontTitle);
            float titleX = (e.PageBounds.Width - titleSize.Width) / 2;
            g.DrawString(title, fontTitle, Brushes.Black, titleX, y);

            y += 40;
            g.DrawString($"Sales Summary - {DateTime.Now.ToShortDateString()}", fontHeader, Brushes.Black, new Point(50, y));
            y += 30;

            // Table Headers
            int startX = 80;
            int[] columnWidths = { 60, 80, 150, 70, 70, 70 };
            string[] headers = { "No", "Qty", "Description", "U.Price", "Amount", "Profit" };

            for (int i = 0; i < headers.Length; i++)
            {
                g.DrawString(headers[i], fontHeader, Brushes.Black, new Point(startX, y));
                startX += columnWidths[i];
            }

            y += 25;
            g.DrawLine(Pens.Black, 80, y, 600, y); // line under header
            y += 5;

            // Table Rows
            foreach (DataGridViewRow row in dgvSales.Rows)
            {
                if (row.IsNewRow) continue;

                startX = 80;

                g.DrawString(row.Cells["ItemNo"].Value?.ToString(), fontBody, Brushes.Black, new Point(startX, y));
                startX += columnWidths[0];

                g.DrawString(row.Cells["Quantity"].Value?.ToString(), fontBody, Brushes.Black, new Point(startX, y));
                startX += columnWidths[1];

                // Description truncation
                string description = row.Cells["Description"].Value?.ToString();
                if (!string.IsNullOrEmpty(description) && description.Length > 25)
                    description = description.Substring(0, 25) + "...";
                g.DrawString(description, fontBody, Brushes.Black, new Point(startX, y));
                startX += columnWidths[2];

                // Currency format
                string unitPrice = string.Format("${0:N2}", Convert.ToDecimal(row.Cells["UnitPrice"].Value));
                string amount = string.Format("${0:N2}", Convert.ToDecimal(row.Cells["Amount"].Value));
                string profit = string.Format("${0:N2}", Convert.ToDecimal(row.Cells["Profit"].Value));

                g.DrawString(unitPrice, fontBody, Brushes.Black, new Point(startX, y));
                startX += columnWidths[3];

                g.DrawString(amount, fontBody, Brushes.Black, new Point(startX, y));
                startX += columnWidths[4];

                g.DrawString(profit, fontBody, Brushes.Black, new Point(startX, y));

                y += 25;
                g.DrawLine(Pens.LightGray, 80, y, 600, y); // row separator
            }

            // Totals
            y += 10;
            g.DrawLine(Pens.Black, 400, y, 600, y);
            y += 10;
            g.DrawString("Total Amount: " + lblTotalAmount.Text, fontHeader, Brushes.Black, new Point(400, y));
            y += 20;
            g.DrawString("Total Profit: " + lblTotalProfit.Text, fontHeader, Brushes.Black, new Point(400, y));

            // Footer
            y += 30;
            g.DrawString("Generated by: " + lblLoggedInUser.Text, fontBody, Brushes.Black, new PointF(50, y));
            y += 20;
            g.DrawString("Printed on: " + DateTime.Now.ToString("f"), fontBody, Brushes.Black, new PointF(50, y));

            // Optional Page Number (for future multi-page support)
            // g.DrawString("Page 1", fontBody, Brushes.Black, e.MarginBounds.Right - 60, e.MarginBounds.Bottom + 20);
        }
    }
}
