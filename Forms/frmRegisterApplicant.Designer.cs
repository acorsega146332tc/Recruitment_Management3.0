namespace CallCenterATS.Forms
{
    partial class frmRegisterApplicant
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
            this.lblFirst = new System.Windows.Forms.Label();
            this.txtFirst = new System.Windows.Forms.TextBox();
            this.lblMI = new System.Windows.Forms.Label();
            this.txtMI = new System.Windows.Forms.TextBox();
            this.lblLast = new System.Windows.Forms.Label();
            this.txtLast = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblClassification = new System.Windows.Forms.Label();
            this.cmbClassification = new System.Windows.Forms.ComboBox();
            this.lblAccount = new System.Windows.Forms.Label();
            this.cmbAccount = new System.Windows.Forms.ComboBox();
            this.lblLob = new System.Windows.Forms.Label();
            this.txtLob = new System.Windows.Forms.TextBox();
            this.lblInterviewer = new System.Windows.Forms.Label();
            this.cmbInterviewer = new System.Windows.Forms.ComboBox();
            this.lblResume = new System.Windows.Forms.Label();
            this.txtResume = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblFirst
            // 
            this.lblFirst.AutoSize = true;
            this.lblFirst.Location = new System.Drawing.Point(25, 25);
            this.lblFirst.Name = "lblFirst";
            this.lblFirst.Size = new System.Drawing.Size(57, 13);
            this.lblFirst.TabIndex = 0;
            this.lblFirst.Text = "First Name";
            // 
            // txtFirst
            // 
            this.txtFirst.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtFirst.Location = new System.Drawing.Point(190, 20);
            this.txtFirst.Name = "txtFirst";
            this.txtFirst.Size = new System.Drawing.Size(380, 20);
            this.txtFirst.TabIndex = 1;
            // 
            // lblMI
            // 
            this.lblMI.AutoSize = true;
            this.lblMI.Location = new System.Drawing.Point(25, 67);
            this.lblMI.Name = "lblMI";
            this.lblMI.Size = new System.Drawing.Size(65, 13);
            this.lblMI.TabIndex = 2;
            this.lblMI.Text = "Middle Initial";
            // 
            // txtMI
            // 
            this.txtMI.Location = new System.Drawing.Point(190, 62);
            this.txtMI.Name = "txtMI";
            this.txtMI.Size = new System.Drawing.Size(380, 20);
            this.txtMI.TabIndex = 3;
            // 
            // lblLast
            // 
            this.lblLast.AutoSize = true;
            this.lblLast.Location = new System.Drawing.Point(25, 109);
            this.lblLast.Name = "lblLast";
            this.lblLast.Size = new System.Drawing.Size(58, 13);
            this.lblLast.TabIndex = 4;
            this.lblLast.Text = "Last Name";
            // 
            // txtLast
            // 
            this.txtLast.Location = new System.Drawing.Point(190, 104);
            this.txtLast.Name = "txtLast";
            this.txtLast.Size = new System.Drawing.Size(380, 20);
            this.txtLast.TabIndex = 5;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(25, 151);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(32, 13);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(190, 146);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(380, 20);
            this.txtEmail.TabIndex = 7;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(25, 193);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(84, 13);
            this.lblPhone.TabIndex = 8;
            this.lblPhone.Text = "Contact Number";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(190, 188);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(380, 20);
            this.txtPhone.TabIndex = 9;
            // 
            // lblClassification
            // 
            this.lblClassification.AutoSize = true;
            this.lblClassification.Location = new System.Drawing.Point(25, 235);
            this.lblClassification.Name = "lblClassification";
            this.lblClassification.Size = new System.Drawing.Size(68, 13);
            this.lblClassification.TabIndex = 10;
            this.lblClassification.Text = "Classification";
            // 
            // cmbClassification
            // 
            this.cmbClassification.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClassification.FormattingEnabled = true;
            this.cmbClassification.Items.AddRange(new object[] {
            "Voice",
            "Non-Voice"});
            this.cmbClassification.Location = new System.Drawing.Point(190, 230);
            this.cmbClassification.Name = "cmbClassification";
            this.cmbClassification.Size = new System.Drawing.Size(380, 21);
            this.cmbClassification.TabIndex = 11;
            this.cmbClassification.SelectedIndexChanged += new System.EventHandler(this.cmbClassification_SelectedIndexChanged);
            // 
            // lblAccount
            // 
            this.lblAccount.AutoSize = true;
            this.lblAccount.Location = new System.Drawing.Point(25, 277);
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.Size = new System.Drawing.Size(105, 13);
            this.lblAccount.TabIndex = 12;
            this.lblAccount.Text = "Account / Campaign";
            // 
            // cmbAccount
            // 
            this.cmbAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAccount.FormattingEnabled = true;
            this.cmbAccount.Location = new System.Drawing.Point(190, 272);
            this.cmbAccount.Name = "cmbAccount";
            this.cmbAccount.Size = new System.Drawing.Size(380, 21);
            this.cmbAccount.TabIndex = 13;
            this.cmbAccount.SelectedIndexChanged += new System.EventHandler(this.cmbAccount_SelectedIndexChanged);
            // 
            // lblLob
            // 
            this.lblLob.AutoSize = true;
            this.lblLob.Location = new System.Drawing.Point(25, 319);
            this.lblLob.Name = "lblLob";
            this.lblLob.Size = new System.Drawing.Size(84, 13);
            this.lblLob.TabIndex = 14;
            this.lblLob.Text = "Line of Business";
            // 
            // txtLob
            // 
            this.txtLob.Location = new System.Drawing.Point(190, 314);
            this.txtLob.Name = "txtLob";
            this.txtLob.ReadOnly = true;
            this.txtLob.Size = new System.Drawing.Size(380, 20);
            this.txtLob.TabIndex = 15;
            // 
            // lblInterviewer
            // 
            this.lblInterviewer.AutoSize = true;
            this.lblInterviewer.Location = new System.Drawing.Point(25, 361);
            this.lblInterviewer.Name = "lblInterviewer";
            this.lblInterviewer.Size = new System.Drawing.Size(105, 13);
            this.lblInterviewer.TabIndex = 16;
            this.lblInterviewer.Text = "Assigned Interviewer";
            // 
            // cmbInterviewer
            // 
            this.cmbInterviewer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInterviewer.FormattingEnabled = true;
            this.cmbInterviewer.Location = new System.Drawing.Point(190, 356);
            this.cmbInterviewer.Name = "cmbInterviewer";
            this.cmbInterviewer.Size = new System.Drawing.Size(380, 21);
            this.cmbInterviewer.TabIndex = 17;
            // 
            // lblResume
            // 
            this.lblResume.AutoSize = true;
            this.lblResume.Location = new System.Drawing.Point(25, 403);
            this.lblResume.Name = "lblResume";
            this.lblResume.Size = new System.Drawing.Size(46, 13);
            this.lblResume.TabIndex = 18;
            this.lblResume.Text = "Resume";
            // 
            // txtResume
            // 
            this.txtResume.Location = new System.Drawing.Point(190, 398);
            this.txtResume.Name = "txtResume";
            this.txtResume.ReadOnly = true;
            this.txtResume.Size = new System.Drawing.Size(290, 20);
            this.txtResume.TabIndex = 19;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(490, 397);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(80, 29);
            this.btnBrowse.TabIndex = 20;
            this.btnBrowse.Text = "Browse...";
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(125)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(340, 545);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(8);
            this.btnSave.Size = new System.Drawing.Size(140, 38);
            this.btnSave.TabIndex = 21;
            this.btnSave.Text = "Save Applicant";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(490, 545);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 38);
            this.btnCancel.TabIndex = 22;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // frmRegisterApplicant
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightCyan;
            this.ClientSize = new System.Drawing.Size(634, 611);
            this.Controls.Add(this.lblFirst);
            this.Controls.Add(this.txtFirst);
            this.Controls.Add(this.lblMI);
            this.Controls.Add(this.txtMI);
            this.Controls.Add(this.lblLast);
            this.Controls.Add(this.txtLast);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblClassification);
            this.Controls.Add(this.cmbClassification);
            this.Controls.Add(this.lblAccount);
            this.Controls.Add(this.cmbAccount);
            this.Controls.Add(this.lblLob);
            this.Controls.Add(this.txtLob);
            this.Controls.Add(this.lblInterviewer);
            this.Controls.Add(this.cmbInterviewer);
            this.Controls.Add(this.lblResume);
            this.Controls.Add(this.txtResume);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Name = "frmRegisterApplicant";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "S";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFirst;
        private System.Windows.Forms.TextBox txtFirst;
        private System.Windows.Forms.Label lblMI;
        private System.Windows.Forms.TextBox txtMI;
        private System.Windows.Forms.Label lblLast;
        private System.Windows.Forms.TextBox txtLast;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblClassification;
        private System.Windows.Forms.ComboBox cmbClassification;
        private System.Windows.Forms.Label lblAccount;
        private System.Windows.Forms.ComboBox cmbAccount;
        private System.Windows.Forms.Label lblLob;
        private System.Windows.Forms.TextBox txtLob;
        private System.Windows.Forms.Label lblInterviewer;
        private System.Windows.Forms.ComboBox cmbInterviewer;
        private System.Windows.Forms.Label lblResume;
        private System.Windows.Forms.TextBox txtResume;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
