namespace CallCenterATS.Forms
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnApplicants = new System.Windows.Forms.Button();
            this.btnHired = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnAccounts = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlContent
            //
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 72);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1264, 609);
            this.pnlContent.TabIndex = 0;
            //
            // pnlTop
            //
            this.pnlTop.Controls.Add(this.picLogo);
            this.pnlTop.Controls.Add(this.lblBrand);
            this.pnlTop.Controls.Add(this.btnDashboard);
            this.pnlTop.Controls.Add(this.btnApplicants);
            this.pnlTop.Controls.Add(this.btnHired);
            this.pnlTop.Controls.Add(this.btnReports);
            this.pnlTop.Controls.Add(this.btnAccounts);
            this.pnlTop.Controls.Add(this.btnUsers);
            this.pnlTop.Controls.Add(this.btnLogout);
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(25, 55, 95);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1264, 72);
            this.pnlTop.TabIndex = 1;
            //
            // picLogo
            //
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picLogo.Image = global::CallCenterATS.Properties.Resources.AppLogo;
            this.picLogo.Location = new System.Drawing.Point(15, 14);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(44, 44);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;
            this.picLogo.Click += new System.EventHandler(this.picLogo_Click);
            //
            // lblBrand
            //
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(68, 22);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(195, 28);
            this.lblBrand.Text = "CALL CENTER ATS";
            this.lblBrand.TabIndex = 1;
            //
            // btnDashboard
            //
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(25, 55, 95);
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(275, 15);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(8);
            this.btnDashboard.Size = new System.Drawing.Size(119, 42);
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.TabIndex = 2;
            this.btnDashboard.Click += new System.EventHandler(this.navButton_Click);
            //
            // btnApplicants
            //
            this.btnApplicants.BackColor = System.Drawing.Color.FromArgb(25, 55, 95);
            this.btnApplicants.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApplicants.FlatAppearance.BorderSize = 0;
            this.btnApplicants.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnApplicants.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnApplicants.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplicants.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnApplicants.ForeColor = System.Drawing.Color.White;
            this.btnApplicants.Location = new System.Drawing.Point(400, 15);
            this.btnApplicants.Name = "btnApplicants";
            this.btnApplicants.Padding = new System.Windows.Forms.Padding(8);
            this.btnApplicants.Size = new System.Drawing.Size(130, 42);
            this.btnApplicants.Text = "Applicants";
            this.btnApplicants.UseVisualStyleBackColor = false;
            this.btnApplicants.TabIndex = 3;
            this.btnApplicants.Click += new System.EventHandler(this.navButton_Click);
            //
            // btnHired
            //
            this.btnHired.BackColor = System.Drawing.Color.FromArgb(25, 55, 95);
            this.btnHired.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHired.FlatAppearance.BorderSize = 0;
            this.btnHired.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnHired.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnHired.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHired.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHired.ForeColor = System.Drawing.Color.White;
            this.btnHired.Location = new System.Drawing.Point(536, 15);
            this.btnHired.Name = "btnHired";
            this.btnHired.Padding = new System.Windows.Forms.Padding(8);
            this.btnHired.Size = new System.Drawing.Size(110, 42);
            this.btnHired.Text = "Hired";
            this.btnHired.UseVisualStyleBackColor = false;
            this.btnHired.TabIndex = 4;
            this.btnHired.Click += new System.EventHandler(this.navButton_Click);
            //
            // btnReports
            //
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(25, 55, 95);
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(652, 15);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(8);
            this.btnReports.Size = new System.Drawing.Size(110, 42);
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.TabIndex = 5;
            this.btnReports.Click += new System.EventHandler(this.navButton_Click);
            //
            // btnAccounts
            //
            this.btnAccounts.BackColor = System.Drawing.Color.FromArgb(25, 55, 95);
            this.btnAccounts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccounts.FlatAppearance.BorderSize = 0;
            this.btnAccounts.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnAccounts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnAccounts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccounts.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnAccounts.ForeColor = System.Drawing.Color.White;
            this.btnAccounts.Location = new System.Drawing.Point(768, 15);
            this.btnAccounts.Name = "btnAccounts";
            this.btnAccounts.Padding = new System.Windows.Forms.Padding(8);
            this.btnAccounts.Size = new System.Drawing.Size(110, 42);
            this.btnAccounts.Text = "Accounts";
            this.btnAccounts.UseVisualStyleBackColor = false;
            this.btnAccounts.TabIndex = 6;
            this.btnAccounts.Click += new System.EventHandler(this.navButton_Click);
            //
            // btnUsers
            //
            this.btnUsers.BackColor = System.Drawing.Color.FromArgb(25, 55, 95);
            this.btnUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsers.FlatAppearance.BorderSize = 0;
            this.btnUsers.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnUsers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnUsers.ForeColor = System.Drawing.Color.White;
            this.btnUsers.Location = new System.Drawing.Point(884, 15);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Padding = new System.Windows.Forms.Padding(8);
            this.btnUsers.Size = new System.Drawing.Size(185, 42);
            this.btnUsers.Text = "User Management";
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.TabIndex = 7;
            this.btnUsers.Click += new System.EventHandler(this.navButton_Click);
            //
            // btnLogout
            //
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(25, 55, 95);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(153, 27, 27);
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(1149, 15);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(8);
            this.btnLogout.Size = new System.Drawing.Size(95, 42);
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.TabIndex = 8;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            //
            // frmMain
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmMain";
            this.Text = "Call Center Recruitment & Applicant Tracking System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnApplicants;
        private System.Windows.Forms.Button btnHired;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnAccounts;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnLogout;
    }
}
