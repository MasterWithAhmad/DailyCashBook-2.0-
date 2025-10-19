// Ignore Spelling: frm Emp

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Cryptography;
using DailyCashBook.Helpers;

namespace DailyCashBook.Forms
{
    public partial class frmNewEmp : Form
    {
        // expose created username to callers
        public string Username { get; private set; }

        public frmNewEmp()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            // Populate roles combo box
            string[] roles = new[] { "Administrator", "Cashier" };
            cmbRole.Items.AddRange(roles);
            cmbRole.SelectedIndex = 1; // Default to Cashier

            // Set password mode
            txtPassword.UseSystemPasswordChar = true;

            // Generate next user ID
            GenerateNextUserId();

            // Set focus to username
            txtUsername.Focus();
        }

        private void GenerateNextUserId()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(UserId), 0) + 1 FROM Users", conn))
                    {
                        int nextId = (int)cmd.ExecuteScalar();
                        txtUserId.Text = nextId.ToString();
                        txtUserId.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating user ID: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter a username", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter a password", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Please enter the full name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTel.Text))
            {
                MessageBox.Show("Please enter a telephone number", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTel.Focus();
                return false;
            }

            // Check if username already exists
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username = @Username", conn))
                {
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("This username is already taken. Please choose another one.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtUsername.Focus();
                        return false;
                    }
                }
            }

            return true;
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Users (Username, PasswordHash, FullName, Role, Tel) 
                                   VALUES (@Username, @PasswordHash, @FullName, @Role, @Tel)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(txtPassword.Text));
                        cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                        cmd.Parameters.AddWithValue("@Role", cmbRole.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Tel", txtTel.Text);

                        cmd.ExecuteNonQuery();

                        // set public property so caller can read created username
                        this.Username = txtUsername.Text;

                        // log activity
                        ActivityLogger.Log($"User created: {this.Username} | Role: {cmbRole.SelectedItem}");

                        MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
