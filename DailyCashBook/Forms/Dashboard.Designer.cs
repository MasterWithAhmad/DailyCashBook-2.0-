namespace DailyCashBook.Forms
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.cuiGroupBox1 = new CuoreUI.Controls.cuiGroupBox();
            this.cuiGroupBox2 = new CuoreUI.Controls.cuiGroupBox();
            this.cuiGroupBox3 = new CuoreUI.Controls.cuiGroupBox();
            this.lvTodaySales = new System.Windows.Forms.ListView();
            this.lvActivityLogs = new System.Windows.Forms.ListView();
            this.btnAdd = new CuoreUI.Controls.cuiButton();
            this.txtSearch = new CuoreUI.Controls.cuiTextBox();
            this.cuiLabel1 = new CuoreUI.Controls.cuiLabel();
            this.cuiSeparator1 = new CuoreUI.Controls.cuiSeparator();
            this.lvEmployees = new System.Windows.Forms.ListView();
            this.cuiGroupBox1.SuspendLayout();
            this.cuiGroupBox2.SuspendLayout();
            this.cuiGroupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // cuiGroupBox1
            // 
            this.cuiGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.cuiGroupBox1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.cuiGroupBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.cuiGroupBox1.Content = "Employees";
            this.cuiGroupBox1.Controls.Add(this.lvEmployees);
            this.cuiGroupBox1.Controls.Add(this.txtSearch);
            this.cuiGroupBox1.Controls.Add(this.btnAdd);
            this.cuiGroupBox1.ForeColor = System.Drawing.Color.White;
            this.cuiGroupBox1.Location = new System.Drawing.Point(12, 120);
            this.cuiGroupBox1.Name = "cuiGroupBox1";
            this.cuiGroupBox1.Padding = new System.Windows.Forms.Padding(4, 38, 4, 4);
            this.cuiGroupBox1.Rounding = new System.Windows.Forms.Padding(4);
            this.cuiGroupBox1.Size = new System.Drawing.Size(443, 462);
            this.cuiGroupBox1.TabIndex = 0;
            // 
            // cuiGroupBox2
            // 
            this.cuiGroupBox2.BackColor = System.Drawing.Color.Transparent;
            this.cuiGroupBox2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.cuiGroupBox2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.cuiGroupBox2.Content = "Today's Sales";
            this.cuiGroupBox2.Controls.Add(this.lvTodaySales);
            this.cuiGroupBox2.ForeColor = System.Drawing.Color.White;
            this.cuiGroupBox2.Location = new System.Drawing.Point(477, 120);
            this.cuiGroupBox2.Name = "cuiGroupBox2";
            this.cuiGroupBox2.Padding = new System.Windows.Forms.Padding(4, 38, 4, 4);
            this.cuiGroupBox2.Rounding = new System.Windows.Forms.Padding(4);
            this.cuiGroupBox2.Size = new System.Drawing.Size(431, 462);
            this.cuiGroupBox2.TabIndex = 0;
            // 
            // cuiGroupBox3
            // 
            this.cuiGroupBox3.BackColor = System.Drawing.Color.Transparent;
            this.cuiGroupBox3.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.cuiGroupBox3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.cuiGroupBox3.Content = "Activity Logs";
            this.cuiGroupBox3.Controls.Add(this.lvActivityLogs);
            this.cuiGroupBox3.ForeColor = System.Drawing.Color.White;
            this.cuiGroupBox3.Location = new System.Drawing.Point(927, 120);
            this.cuiGroupBox3.Name = "cuiGroupBox3";
            this.cuiGroupBox3.Padding = new System.Windows.Forms.Padding(4, 38, 4, 4);
            this.cuiGroupBox3.Rounding = new System.Windows.Forms.Padding(4);
            this.cuiGroupBox3.Size = new System.Drawing.Size(431, 453);
            this.cuiGroupBox3.TabIndex = 0;
            // 
            // lvTodaySales
            // 
            this.lvTodaySales.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lvTodaySales.FullRowSelect = true;
            this.lvTodaySales.GridLines = true;
            this.lvTodaySales.HideSelection = false;
            this.lvTodaySales.Location = new System.Drawing.Point(17, 145);
            this.lvTodaySales.Name = "lvTodaySales";
            this.lvTodaySales.Size = new System.Drawing.Size(425, 306);
            this.lvTodaySales.TabIndex = 0;
            this.lvTodaySales.UseCompatibleStateImageBehavior = false;
            this.lvTodaySales.View = System.Windows.Forms.View.Details;
            // 
            // lvActivityLogs
            // 
            this.lvActivityLogs.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lvActivityLogs.FullRowSelect = true;
            this.lvActivityLogs.GridLines = true;
            this.lvActivityLogs.HideSelection = false;
            this.lvActivityLogs.Location = new System.Drawing.Point(7, 136);
            this.lvActivityLogs.Name = "lvActivityLogs";
            this.lvActivityLogs.Size = new System.Drawing.Size(425, 306);
            this.lvActivityLogs.TabIndex = 0;
            this.lvActivityLogs.UseCompatibleStateImageBehavior = false;
            this.lvActivityLogs.View = System.Windows.Forms.View.Details;
            // 
            // btnAdd
            // 
            this.btnAdd.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.btnAdd.CheckButton = false;
            this.btnAdd.Checked = false;
            this.btnAdd.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.btnAdd.CheckedForeColor = System.Drawing.Color.White;
            this.btnAdd.CheckedImageTint = System.Drawing.Color.White;
            this.btnAdd.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.btnAdd.Content = "ADD NEW ";
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.HoverBackground = System.Drawing.Color.White;
            this.btnAdd.HoveredImageTint = System.Drawing.Color.White;
            this.btnAdd.HoverForeColor = System.Drawing.Color.Black;
            this.btnAdd.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAutoCenter = true;
            this.btnAdd.ImageExpand = new System.Drawing.Point(0, 0);
            this.btnAdd.ImageOffset = new System.Drawing.Point(0, 0);
            this.btnAdd.Location = new System.Drawing.Point(330, 93);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.NormalBackground = System.Drawing.Color.Transparent;
            this.btnAdd.NormalForeColor = System.Drawing.Color.White;
            this.btnAdd.NormalImageTint = System.Drawing.Color.White;
            this.btnAdd.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnAdd.OutlineThickness = 1F;
            this.btnAdd.PressedBackground = System.Drawing.Color.WhiteSmoke;
            this.btnAdd.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.btnAdd.PressedImageTint = System.Drawing.Color.White;
            this.btnAdd.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnAdd.Rounding = new System.Windows.Forms.Padding(8);
            this.btnAdd.Size = new System.Drawing.Size(102, 45);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnAdd.TextOffset = new System.Drawing.Point(0, 0);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.BackgroundColor = System.Drawing.Color.White;
            this.txtSearch.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.txtSearch.Content = "";
            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearch.FocusBackgroundColor = System.Drawing.Color.White;
            this.txtSearch.FocusBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.txtSearch.FocusImageTint = System.Drawing.Color.White;
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.ForeColor = System.Drawing.Color.Black;
            this.txtSearch.Image = null;
            this.txtSearch.ImageExpand = new System.Drawing.Point(0, 0);
            this.txtSearch.ImageOffset = new System.Drawing.Point(0, 0);
            this.txtSearch.Location = new System.Drawing.Point(8, 93);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Multiline = false;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.NormalImageTint = System.Drawing.Color.White;
            this.txtSearch.Padding = new System.Windows.Forms.Padding(15, 15, 15, 0);
            this.txtSearch.PasswordChar = false;
            this.txtSearch.PlaceholderColor = System.Drawing.Color.Gray;
            this.txtSearch.PlaceholderText = "Search by name or tel";
            this.txtSearch.Rounding = new System.Windows.Forms.Padding(8);
            this.txtSearch.Size = new System.Drawing.Size(266, 45);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextOffset = new System.Drawing.Size(0, 0);
            this.txtSearch.UnderlinedStyle = true;
            this.txtSearch.ContentChanged += new System.EventHandler(this.txtSearch_ContentChanged);
            // 
            // cuiLabel1
            // 
            this.cuiLabel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.cuiLabel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.cuiLabel1.Content = "QUICK\\ SUMMARY";
            this.cuiLabel1.ForeColor = System.Drawing.Color.White;
            this.cuiLabel1.HorizontalAlignment = System.Drawing.StringAlignment.Center;
            this.cuiLabel1.Location = new System.Drawing.Point(12, 12);
            this.cuiLabel1.Name = "cuiLabel1";
            this.cuiLabel1.Size = new System.Drawing.Size(276, 47);
            this.cuiLabel1.TabIndex = 1;
            this.cuiLabel1.VerticalAlignment = System.Drawing.StringAlignment.Near;
            // 
            // cuiSeparator1
            // 
            this.cuiSeparator1.BackColor = System.Drawing.Color.Transparent;
            this.cuiSeparator1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.cuiSeparator1.Location = new System.Drawing.Point(12, 66);
            this.cuiSeparator1.Margin = new System.Windows.Forms.Padding(8, 9, 8, 9);
            this.cuiSeparator1.Name = "cuiSeparator1";
            this.cuiSeparator1.SeparatorMargin = 8;
            this.cuiSeparator1.Size = new System.Drawing.Size(1346, 16);
            this.cuiSeparator1.TabIndex = 2;
            this.cuiSeparator1.Thickness = 1F;
            this.cuiSeparator1.Vertical = false;
            // 
            // lvEmployees
            // 
            this.lvEmployees.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lvEmployees.FullRowSelect = true;
            this.lvEmployees.GridLines = true;
            this.lvEmployees.HideSelection = false;
            this.lvEmployees.Location = new System.Drawing.Point(8, 145);
            this.lvEmployees.Name = "lvEmployees";
            this.lvEmployees.Size = new System.Drawing.Size(424, 297);
            this.lvEmployees.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lvEmployees.TabIndex = 3;
            this.lvEmployees.UseCompatibleStateImageBehavior = false;
            this.lvEmployees.View = System.Windows.Forms.View.Details;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 37F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1370, 749);
            this.Controls.Add(this.cuiSeparator1);
            this.Controls.Add(this.cuiLabel1);
            this.Controls.Add(this.cuiGroupBox3);
            this.Controls.Add(this.cuiGroupBox2);
            this.Controls.Add(this.cuiGroupBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(8, 9, 8, 9);
            this.Name = "Dashboard";
            this.Text = "Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.cuiGroupBox1.ResumeLayout(false);
            this.cuiGroupBox2.ResumeLayout(false);
            this.cuiGroupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private CuoreUI.Controls.cuiGroupBox cuiGroupBox1;
        private CuoreUI.Controls.cuiGroupBox cuiGroupBox2;
        private CuoreUI.Controls.cuiGroupBox cuiGroupBox3;
        private CuoreUI.Controls.cuiTextBox txtSearch;
        private CuoreUI.Controls.cuiButton btnAdd;
        private System.Windows.Forms.ListView lvTodaySales;
        private System.Windows.Forms.ListView lvActivityLogs;
        private CuoreUI.Controls.cuiLabel cuiLabel1;
        private CuoreUI.Controls.cuiSeparator cuiSeparator1;
        private System.Windows.Forms.ListView lvEmployees;
    }
}