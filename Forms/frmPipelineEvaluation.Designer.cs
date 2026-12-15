namespace CallCenterATS.Forms
{
    partial class frmPipelineEvaluation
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnResume = new System.Windows.Forms.Button();
            this.lblStage1 = new System.Windows.Forms.Label();
            this.cmbStatus1 = new System.Windows.Forms.ComboBox();
            this.txtRemarks1 = new System.Windows.Forms.TextBox();
            this.btnSave1 = new System.Windows.Forms.Button();
            this.lblStage2 = new System.Windows.Forms.Label();
            this.cmbStatus2 = new System.Windows.Forms.ComboBox();
            this.txtRemarks2 = new System.Windows.Forms.TextBox();
            this.btnSave2 = new System.Windows.Forms.Button();
            this.lblStage3 = new System.Windows.Forms.Label();
            this.cmbStatus3 = new System.Windows.Forms.ComboBox();
            this.txtRemarks3 = new System.Windows.Forms.TextBox();
            this.btnSave3 = new System.Windows.Forms.Button();
            this.lblStage4 = new System.Windows.Forms.Label();
            this.cmbStatus4 = new System.Windows.Forms.ComboBox();
            this.txtRemarks4 = new System.Windows.Forms.TextBox();
            this.btnSave4 = new System.Windows.Forms.Button();
            this.lblStage5 = new System.Windows.Forms.Label();
            this.cmbStatus5 = new System.Windows.Forms.ComboBox();
            this.txtRemarks5 = new System.Windows.Forms.TextBox();
            this.btnSave5 = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(20, 15);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(730, 42);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Applicant Recruitment Pipeline";
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Location = new System.Drawing.Point(20, 60);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(180, 28);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnResume
            // 
            this.btnResume.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btnResume.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnResume.ForeColor = System.Drawing.Color.White;
            this.btnResume.Location = new System.Drawing.Point(745, 55);
            this.btnResume.Name = "btnResume";
            this.btnResume.Size = new System.Drawing.Size(175, 36);
            this.btnResume.TabIndex = 2;
            this.btnResume.Text = "View / Open Resume";
            this.btnResume.UseVisualStyleBackColor = false;
            this.btnResume.Click += new System.EventHandler(this.btnResume_Click);
            // 
            // lblStage1
            // 
            this.lblStage1.AutoSize = true;
            this.lblStage1.BackColor = System.Drawing.Color.Transparent;
            this.lblStage1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStage1.ForeColor = System.Drawing.Color.White;
            this.lblStage1.Location = new System.Drawing.Point(20, 108);
            this.lblStage1.Name = "lblStage1";
            this.lblStage1.Size = new System.Drawing.Size(177, 25);
            this.lblStage1.TabIndex = 3;
            this.lblStage1.Text = "1. Initial Screening";
            // 
            // cmbStatus1
            // 
            this.cmbStatus1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus1.FormattingEnabled = true;
            this.cmbStatus1.Items.AddRange(new object[] {
            "Pending",
            "Passed",
            "Failed"});
            this.cmbStatus1.Location = new System.Drawing.Point(280, 108);
            this.cmbStatus1.Name = "cmbStatus1";
            this.cmbStatus1.Size = new System.Drawing.Size(130, 21);
            this.cmbStatus1.TabIndex = 4;
            // 
            // txtRemarks1
            // 
            this.txtRemarks1.Location = new System.Drawing.Point(425, 108);
            this.txtRemarks1.Multiline = true;
            this.txtRemarks1.Name = "txtRemarks1";
            this.txtRemarks1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks1.Size = new System.Drawing.Size(350, 52);
            this.txtRemarks1.TabIndex = 5;
            // 
            // btnSave1
            // 
            this.btnSave1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(125)))));
            this.btnSave1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave1.FlatAppearance.BorderSize = 0;
            this.btnSave1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnSave1.ForeColor = System.Drawing.Color.White;
            this.btnSave1.Location = new System.Drawing.Point(790, 108);
            this.btnSave1.Name = "btnSave1";
            this.btnSave1.Padding = new System.Windows.Forms.Padding(8);
            this.btnSave1.Size = new System.Drawing.Size(130, 38);
            this.btnSave1.TabIndex = 6;
            this.btnSave1.Text = "Save Stage";
            this.btnSave1.UseVisualStyleBackColor = false;
            this.btnSave1.Click += new System.EventHandler(this.btnSaveStage_Click);
            // 
            // lblStage2
            // 
            this.lblStage2.AutoSize = true;
            this.lblStage2.BackColor = System.Drawing.Color.Transparent;
            this.lblStage2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStage2.ForeColor = System.Drawing.Color.White;
            this.lblStage2.Location = new System.Drawing.Point(20, 202);
            this.lblStage2.Name = "lblStage2";
            this.lblStage2.Size = new System.Drawing.Size(200, 25);
            this.lblStage2.TabIndex = 7;
            this.lblStage2.Text = "2. Assessment / Exam";
            // 
            // cmbStatus2
            // 
            this.cmbStatus2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus2.FormattingEnabled = true;
            this.cmbStatus2.Items.AddRange(new object[] {
            "Pending",
            "Passed",
            "Failed"});
            this.cmbStatus2.Location = new System.Drawing.Point(280, 202);
            this.cmbStatus2.Name = "cmbStatus2";
            this.cmbStatus2.Size = new System.Drawing.Size(130, 21);
            this.cmbStatus2.TabIndex = 8;
            // 
            // txtRemarks2
            // 
            this.txtRemarks2.Location = new System.Drawing.Point(425, 202);
            this.txtRemarks2.Multiline = true;
            this.txtRemarks2.Name = "txtRemarks2";
            this.txtRemarks2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks2.Size = new System.Drawing.Size(350, 52);
            this.txtRemarks2.TabIndex = 9;
            // 
            // btnSave2
            // 
            this.btnSave2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(125)))));
            this.btnSave2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave2.FlatAppearance.BorderSize = 0;
            this.btnSave2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnSave2.ForeColor = System.Drawing.Color.White;
            this.btnSave2.Location = new System.Drawing.Point(790, 202);
            this.btnSave2.Name = "btnSave2";
            this.btnSave2.Padding = new System.Windows.Forms.Padding(8);
            this.btnSave2.Size = new System.Drawing.Size(130, 38);
            this.btnSave2.TabIndex = 10;
            this.btnSave2.Text = "Save Stage";
            this.btnSave2.UseVisualStyleBackColor = false;
            this.btnSave2.Click += new System.EventHandler(this.btnSaveStage_Click);
            // 
            // lblStage3
            // 
            this.lblStage3.AutoSize = true;
            this.lblStage3.BackColor = System.Drawing.Color.Transparent;
            this.lblStage3.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStage3.ForeColor = System.Drawing.Color.White;
            this.lblStage3.Location = new System.Drawing.Point(20, 296);
            this.lblStage3.Name = "lblStage3";
            this.lblStage3.Size = new System.Drawing.Size(172, 25);
            this.lblStage3.TabIndex = 11;
            this.lblStage3.Text = "3. Initial Interview";
            // 
            // cmbStatus3
            // 
            this.cmbStatus3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus3.FormattingEnabled = true;
            this.cmbStatus3.Items.AddRange(new object[] {
            "Pending",
            "Passed",
            "Failed"});
            this.cmbStatus3.Location = new System.Drawing.Point(280, 296);
            this.cmbStatus3.Name = "cmbStatus3";
            this.cmbStatus3.Size = new System.Drawing.Size(130, 21);
            this.cmbStatus3.TabIndex = 12;
            // 
            // txtRemarks3
            // 
            this.txtRemarks3.Location = new System.Drawing.Point(425, 296);
            this.txtRemarks3.Multiline = true;
            this.txtRemarks3.Name = "txtRemarks3";
            this.txtRemarks3.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks3.Size = new System.Drawing.Size(350, 52);
            this.txtRemarks3.TabIndex = 13;
            // 
            // btnSave3
            // 
            this.btnSave3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(125)))));
            this.btnSave3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave3.FlatAppearance.BorderSize = 0;
            this.btnSave3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnSave3.ForeColor = System.Drawing.Color.White;
            this.btnSave3.Location = new System.Drawing.Point(790, 296);
            this.btnSave3.Name = "btnSave3";
            this.btnSave3.Padding = new System.Windows.Forms.Padding(8);
            this.btnSave3.Size = new System.Drawing.Size(130, 38);
            this.btnSave3.TabIndex = 14;
            this.btnSave3.Text = "Save Stage";
            this.btnSave3.UseVisualStyleBackColor = false;
            this.btnSave3.Click += new System.EventHandler(this.btnSaveStage_Click);
            // 
            // lblStage4
            // 
            this.lblStage4.AutoSize = true;
            this.lblStage4.BackColor = System.Drawing.Color.Transparent;
            this.lblStage4.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblStage4.ForeColor = System.Drawing.Color.White;
            this.lblStage4.Location = new System.Drawing.Point(20, 390);
            this.lblStage4.Name = "lblStage4";
            this.lblStage4.Size = new System.Drawing.Size(164, 25);
            this.lblStage4.TabIndex = 15;
            this.lblStage4.Text = "4. Final Interview";
            // 
            // cmbStatus4
            // 
            this.cmbStatus4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus4.FormattingEnabled = true;
            this.cmbStatus4.Items.AddRange(new object[] {
            "Pending",
            "Passed",
            "Failed"});
            this.cmbStatus4.Location = new System.Drawing.Point(280, 390);
            this.cmbStatus4.Name = "cmbStatus4";
            this.cmbStatus4.Size = new System.Drawing.Size(130, 21);
            this.cmbStatus4.TabIndex = 16;
            // 
            // txtRemarks4
            // 
            this.txtRemarks4.Location = new System.Drawing.Point(425, 390);
            this.txtRemarks4.Multiline = true;
            this.txtRemarks4.Name = "txtRemarks4";
            this.txtRemarks4.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks4.Size = new System.Drawing.Size(350, 52);
            this.txtRemarks4.TabIndex = 17;
            // 
            // btnSave4
            // 
            this.btnSave4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(125)))));
            this.btnSave4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave4.FlatAppearance.BorderSize = 0;
            this.btnSave4.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnSave4.ForeColor = System.Drawing.Color.White;
            this.btnSave4.Location = new System.Drawing.Point(790, 390);
            this.btnSave4.Name = "btnSave4";
            this.btnSave4.Padding = new System.Windows.Forms.Padding(8);
            this.btnSave4.Size = new System.Drawing.Size(130, 38);
            this.btnSave4.TabIndex = 18;
            this.btnSave4.Text = "Save Stage";
            this.btnSave4.UseVisualStyleBackColor = false;
            this.btnSave4.Click += new System.EventHandler(this.btnSaveStage_Click);
            // 
            // lblStage5
            // 
            this.lblStage5.AutoSize = true;
            this.lblStage5.BackColor = System.Drawing.Color.Transparent;
            this.lblStage5.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStage5.ForeColor = System.Drawing.Color.White;
            this.lblStage5.Location = new System.Drawing.Point(20, 484);
            this.lblStage5.Name = "lblStage5";
            this.lblStage5.Size = new System.Drawing.Size(116, 25);
            this.lblStage5.TabIndex = 19;
            this.lblStage5.Text = "5. Job Offer";
            // 
            // cmbStatus5
            // 
            this.cmbStatus5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus5.FormattingEnabled = true;
            this.cmbStatus5.Items.AddRange(new object[] {
            "Pending",
            "Passed",
            "Failed"});
            this.cmbStatus5.Location = new System.Drawing.Point(280, 484);
            this.cmbStatus5.Name = "cmbStatus5";
            this.cmbStatus5.Size = new System.Drawing.Size(130, 21);
            this.cmbStatus5.TabIndex = 20;
            // 
            // txtRemarks5
            // 
            this.txtRemarks5.Location = new System.Drawing.Point(425, 484);
            this.txtRemarks5.Multiline = true;
            this.txtRemarks5.Name = "txtRemarks5";
            this.txtRemarks5.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks5.Size = new System.Drawing.Size(350, 52);
            this.txtRemarks5.TabIndex = 21;
            // 
            // btnSave5
            // 
            this.btnSave5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(125)))));
            this.btnSave5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave5.FlatAppearance.BorderSize = 0;
            this.btnSave5.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnSave5.ForeColor = System.Drawing.Color.White;
            this.btnSave5.Location = new System.Drawing.Point(790, 484);
            this.btnSave5.Name = "btnSave5";
            this.btnSave5.Padding = new System.Windows.Forms.Padding(8);
            this.btnSave5.Size = new System.Drawing.Size(130, 38);
            this.btnSave5.TabIndex = 22;
            this.btnSave5.Text = "Save Stage";
            this.btnSave5.UseVisualStyleBackColor = false;
            this.btnSave5.Click += new System.EventHandler(this.btnSaveStage_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(810, 582);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 36);
            this.btnClose.TabIndex = 23;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmPipelineEvaluation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightCyan;
            this.BackgroundImage = global::CallCenterATS.Properties.Resources.nav;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(964, 636);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnResume);
            this.Controls.Add(this.lblStage1);
            this.Controls.Add(this.cmbStatus1);
            this.Controls.Add(this.txtRemarks1);
            this.Controls.Add(this.btnSave1);
            this.Controls.Add(this.lblStage2);
            this.Controls.Add(this.cmbStatus2);
            this.Controls.Add(this.txtRemarks2);
            this.Controls.Add(this.btnSave2);
            this.Controls.Add(this.lblStage3);
            this.Controls.Add(this.cmbStatus3);
            this.Controls.Add(this.txtRemarks3);
            this.Controls.Add(this.btnSave3);
            this.Controls.Add(this.lblStage4);
            this.Controls.Add(this.cmbStatus4);
            this.Controls.Add(this.txtRemarks4);
            this.Controls.Add(this.btnSave4);
            this.Controls.Add(this.lblStage5);
            this.Controls.Add(this.cmbStatus5);
            this.Controls.Add(this.txtRemarks5);
            this.Controls.Add(this.btnSave5);
            this.Controls.Add(this.btnClose);
            this.Name = "frmPipelineEvaluation";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Applicant Recruitment Pipeline";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnResume;
        private System.Windows.Forms.Label lblStage1;
        private System.Windows.Forms.ComboBox cmbStatus1;
        private System.Windows.Forms.TextBox txtRemarks1;
        private System.Windows.Forms.Button btnSave1;
        private System.Windows.Forms.Label lblStage2;
        private System.Windows.Forms.ComboBox cmbStatus2;
        private System.Windows.Forms.TextBox txtRemarks2;
        private System.Windows.Forms.Button btnSave2;
        private System.Windows.Forms.Label lblStage3;
        private System.Windows.Forms.ComboBox cmbStatus3;
        private System.Windows.Forms.TextBox txtRemarks3;
        private System.Windows.Forms.Button btnSave3;
        private System.Windows.Forms.Label lblStage4;
        private System.Windows.Forms.ComboBox cmbStatus4;
        private System.Windows.Forms.TextBox txtRemarks4;
        private System.Windows.Forms.Button btnSave4;
        private System.Windows.Forms.Label lblStage5;
        private System.Windows.Forms.ComboBox cmbStatus5;
        private System.Windows.Forms.TextBox txtRemarks5;
        private System.Windows.Forms.Button btnSave5;
        private System.Windows.Forms.Button btnClose;
    }
}
