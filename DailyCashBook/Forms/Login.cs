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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim(); // plain password input

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Hash the entered password the same way new users are hashed
                string hashedPassword = DatabaseHelper.HashPassword(password);

                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT UserId, Username, FullName, Tel, Role FROM Users WHERE Username = @Username AND PasswordHash = @Password";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", hashedPassword);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Session.UserId = reader.GetInt32(0);
                                Session.Username = reader.GetString(1);
                                Session.FullName = reader.GetString(2);
                                Session.Tel = reader.GetString(3);
                                Session.Role = reader.GetString(4);

                                // log login
                                ActivityLogger.Log($"User logged in: {Session.Username} | Role: {Session.Role}");

                                // Open form based on role
                                if (string.Equals(Session.Role, "Cashier", StringComparison.OrdinalIgnoreCase))
                                {
                                    Main main = new Main();
                                    this.Hide();
                                    main.Show();
                                }
                                else // Administrator or other roles -> show dashboard
                                {
                                    Dashboard dashboard = new Dashboard();
                                    this.Hide();
                                    dashboard.Show();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login failed: " + ex.Message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }    
}
