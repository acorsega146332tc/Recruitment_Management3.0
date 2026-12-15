namespace CallCenterATS.UserControls
{
    partial class ucDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucDashboard));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.pnlBar1 = new System.Windows.Forms.Panel();
            this.lblCardTitle1 = new System.Windows.Forms.Label();
            this.lblValue1 = new System.Windows.Forms.Label();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.pnlBar2 = new System.Windows.Forms.Panel();
            this.lblCardTitle2 = new System.Windows.Forms.Label();
            this.lblValue2 = new System.Windows.Forms.Label();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.pnlBar3 = new System.Windows.Forms.Panel();
            this.lblCardTitle3 = new System.Windows.Forms.Label();
            this.lblValue3 = new System.Windows.Forms.Label();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.pnlBar4 = new System.Windows.Forms.Panel();
            this.lblCardTitle4 = new System.Windows.Forms.Label();
            this.lblValue4 = new System.Windows.Forms.Label();
            this.dgvSummary = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlCard1.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(159, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Dashboard";
            // 
            // pnlCard1
            // 
            this.pnlCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.pnlCard1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlCard1.BackgroundImage")));
            this.pnlCard1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlCard1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard1.Controls.Add(this.pnlBar1);
            this.pnlCard1.Controls.Add(this.lblCardTitle1);
            this.pnlCard1.Controls.Add(this.lblValue1);
            this.pnlCard1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard1.Location = new System.Drawing.Point(20, 62);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(225, 110);
            this.pnlCard1.TabIndex = 1;
            // 
            // pnlBar1
            // 
            this.pnlBar1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            this.pnlBar1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlBar1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBar1.Location = new System.Drawing.Point(0, 0);
            this.pnlBar1.Name = "pnlBar1";
            this.pnlBar1.Size = new System.Drawing.Size(223, 5);
            this.pnlBar1.TabIndex = 0;
            // 
            // lblCardTitle1
            // 
            this.lblCardTitle1.AutoSize = true;
            this.lblCardTitle1.BackColor = System.Drawing.Color.Transparent;
            this.lblCardTitle1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCardTitle1.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblCardTitle1.Location = new System.Drawing.Point(14, 15);
            this.lblCardTitle1.Name = "lblCardTitle1";
            this.lblCardTitle1.Size = new System.Drawing.Size(116, 19);
            this.lblCardTitle1.TabIndex = 1;
            this.lblCardTitle1.Text = "Total Applicants";
            // 
            // lblValue1
            // 
            this.lblValue1.AutoSize = true;
            this.lblValue1.BackColor = System.Drawing.Color.Transparent;
            this.lblValue1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblValue1.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblValue1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblValue1.Location = new System.Drawing.Point(14, 44);
            this.lblValue1.Name = "lblValue1";
            this.lblValue1.Size = new System.Drawing.Size(40, 47);
            this.lblValue1.TabIndex = 2;
            this.lblValue1.Text = "0";
            // 
            // pnlCard2
            // 
            this.pnlCard2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.pnlCard2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlCard2.BackgroundImage")));
            this.pnlCard2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlCard2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard2.Controls.Add(this.pnlBar2);
            this.pnlCard2.Controls.Add(this.lblCardTitle2);
            this.pnlCard2.Controls.Add(this.lblValue2);
            this.pnlCard2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard2.Location = new System.Drawing.Point(265, 62);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(225, 110);
            this.pnlCard2.TabIndex = 2;
            // 
            // pnlBar2
            // 
            this.pnlBar2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.pnlBar2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlBar2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBar2.Location = new System.Drawing.Point(0, 0);
            this.pnlBar2.Name = "pnlBar2";
            this.pnlBar2.Size = new System.Drawing.Size(223, 5);
            this.pnlBar2.TabIndex = 0;
            // 
            // lblCardTitle2
            // 
            this.lblCardTitle2.AutoSize = true;
            this.lblCardTitle2.BackColor = System.Drawing.Color.Transparent;
            this.lblCardTitle2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCardTitle2.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblCardTitle2.Location = new System.Drawing.Point(14, 15);
            this.lblCardTitle2.Name = "lblCardTitle2";
            this.lblCardTitle2.Size = new System.Drawing.Size(175, 19);
            this.lblCardTitle2.TabIndex = 1;
            this.lblCardTitle2.Text = "Pending Initial Screening";
            // 
            // lblValue2
            // 
            this.lblValue2.AutoSize = true;
            this.lblValue2.BackColor = System.Drawing.Color.Transparent;
            this.lblValue2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblValue2.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblValue2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.lblValue2.Location = new System.Drawing.Point(14, 44);
            this.lblValue2.Name = "lblValue2";
            this.lblValue2.Size = new System.Drawing.Size(40, 47);
            this.lblValue2.TabIndex = 2;
            this.lblValue2.Text = "0";
            // 
            // pnlCard3
            // 
            this.pnlCard3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(70)))));
            this.pnlCard3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlCard3.BackgroundImage")));
            this.pnlCard3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlCard3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard3.Controls.Add(this.pnlBar3);
            this.pnlCard3.Controls.Add(this.lblCardTitle3);
            this.pnlCard3.Controls.Add(this.lblValue3);
            this.pnlCard3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard3.Location = new System.Drawing.Point(510, 62);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(225, 110);
            this.pnlCard3.TabIndex = 3;
            // 
            // pnlBar3
            // 
            this.pnlBar3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.pnlBar3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlBar3.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBar3.Location = new System.Drawing.Point(0, 0);
            this.pnlBar3.Name = "pnlBar3";
            this.pnlBar3.Size = new System.Drawing.Size(223, 5);
            this.pnlBar3.TabIndex = 0;
            // 
            // lblCardTitle3
            // 
            this.lblCardTitle3.AutoSize = true;
            this.lblCardTitle3.BackColor = System.Drawing.Color.Transparent;
            this.lblCardTitle3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCardTitle3.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblCardTitle3.Location = new System.Drawing.Point(14, 15);
            this.lblCardTitle3.Name = "lblCardTitle3";
            this.lblCardTitle3.Size = new System.Drawing.Size(140, 19);
            this.lblCardTitle3.TabIndex = 1;
            this.lblCardTitle3.Text = "Ongoing Interviews";
            // 
            // lblValue3
            // 
            this.lblValue3.AutoSize = true;
            this.lblValue3.BackColor = System.Drawing.Color.Transparent;
            this.lblValue3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblValue3.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblValue3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblValue3.Location = new System.Drawing.Point(14, 44);
            this.lblValue3.Name = "lblValue3";
            this.lblValue3.Size = new System.Drawing.Size(40, 47);
            this.lblValue3.TabIndex = 2;
            this.lblValue3.Text = "0";
            // 
            // pnlCard4
            // 
            this.pnlCard4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.pnlCard4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlCard4.BackgroundImage")));
            this.pnlCard4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlCard4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard4.Controls.Add(this.pnlBar4);
            this.pnlCard4.Controls.Add(this.lblCardTitle4);
            this.pnlCard4.Controls.Add(this.lblValue4);
            this.pnlCard4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard4.Location = new System.Drawing.Point(755, 62);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Size = new System.Drawing.Size(225, 110);
            this.pnlCard4.TabIndex = 4;
            // 
            // pnlBar4
            // 
            this.pnlBar4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.pnlBar4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlBar4.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBar4.Location = new System.Drawing.Point(0, 0);
            this.pnlBar4.Name = "pnlBar4";
            this.pnlBar4.Size = new System.Drawing.Size(223, 5);
            this.pnlBar4.TabIndex = 0;
            // 
            // lblCardTitle4
            // 
            this.lblCardTitle4.AutoSize = true;
            this.lblCardTitle4.BackColor = System.Drawing.Color.Transparent;
            this.lblCardTitle4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCardTitle4.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblCardTitle4.Location = new System.Drawing.Point(14, 15);
            this.lblCardTitle4.Name = "lblCardTitle4";
            this.lblCardTitle4.Size = new System.Drawing.Size(125, 19);
            this.lblCardTitle4.TabIndex = 1;
            this.lblCardTitle4.Text = "Hired Candidates";
            // 
            // lblValue4
            // 
            this.lblValue4.AutoSize = true;
            this.lblValue4.BackColor = System.Drawing.Color.Transparent;
            this.lblValue4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblValue4.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblValue4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblValue4.Location = new System.Drawing.Point(14, 44);
            this.lblValue4.Name = "lblValue4";
            this.lblValue4.Size = new System.Drawing.Size(40, 47);
            this.lblValue4.TabIndex = 2;
            this.lblValue4.Text = "0";
            // 
            // dgvSummary
            // 
            this.dgvSummary.AllowUserToAddRows = false;
            this.dgvSummary.AllowUserToDeleteRows = false;
            this.dgvSummary.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvSummary.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSummary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSummary.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.dgvSummary.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(55)))), ((int)(((byte)(95)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSummary.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSummary.ColumnHeadersHeight = 36;
            this.dgvSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSummary.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvSummary.EnableHeadersVisualStyles = false;
            this.dgvSummary.Location = new System.Drawing.Point(20, 192);
            this.dgvSummary.Name = "dgvSummary";
            this.dgvSummary.ReadOnly = true;
            this.dgvSummary.RowTemplate.Height = 32;
            this.dgvSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSummary.Size = new System.Drawing.Size(996, 271);
            this.dgvSummary.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(20, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 38);
            this.label1.TabIndex = 6;
            this.label1.Text = "Dashboard";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // ucDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightCyan;
            this.BackgroundImage = global::CallCenterATS.Properties.Resources.Dashboard;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlCard1);
            this.Controls.Add(this.pnlCard2);
            this.Controls.Add(this.pnlCard3);
            this.Controls.Add(this.pnlCard4);
            this.Controls.Add(this.dgvSummary);
            this.Name = "ucDashboard";
            this.Size = new System.Drawing.Size(1036, 483);
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Panel pnlBar1;
        private System.Windows.Forms.Label lblCardTitle1;
        private System.Windows.Forms.Label lblValue1;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Panel pnlBar2;
        private System.Windows.Forms.Label lblCardTitle2;
        private System.Windows.Forms.Label lblValue2;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Panel pnlBar3;
        private System.Windows.Forms.Label lblCardTitle3;
        private System.Windows.Forms.Label lblValue3;
        private System.Windows.Forms.Panel pnlCard4;
        private System.Windows.Forms.Panel pnlBar4;
        private System.Windows.Forms.Label lblCardTitle4;
        private System.Windows.Forms.Label lblValue4;
        private System.Windows.Forms.DataGridView dgvSummary;
        private System.Windows.Forms.Label label1;
    }
}
