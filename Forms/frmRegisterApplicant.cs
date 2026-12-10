using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Helpers;

namespace CallCenterATS.Forms
{
    public class frmRegisterApplicant : Form
    {
        TextBox first = new TextBox(), mi = new TextBox(), last = new TextBox(), email = new TextBox(), phone = new TextBox(), lob = new TextBox(), resume = new TextBox();
        ComboBox cl = new ComboBox(), account = new ComboBox(), interviewer = new ComboBox();
        string file = "";

        public frmRegisterApplicant()
        {
            Text = "Register Applicant";
            Size = new Size(650, 650);
            StartPosition = FormStartPosition.CenterParent;

            int y = 20;
            Field("First Name", first, y); y += 42;
            Field("Middle Initial", mi, y); y += 42;
            Field("Last Name", last, y); y += 42;
            Field("Email", email, y); y += 42;
            Field("Contact Number", phone, y); y += 42;

            // 1. Classification Dropdown
            LabelAt("Classification", y);
            cl.SetBounds(190, y, 380, 27);
            cl.DropDownStyle = ComboBoxStyle.DropDownList;
            cl.Items.AddRange(new string[] { "Voice", "Non-Voice" });
            cl.SelectedIndexChanged += ClassificationChanged;
            Controls.Add(cl);
            y += 42;

            // 2. Account / Campaign Dropdown (Filtered by Classification)
            LabelAt("Account / Campaign", y);
            account.SetBounds(190, y, 380, 27);
            account.DropDownStyle = ComboBoxStyle.DropDownList;
            account.SelectedIndexChanged += AccountChanged;
            Controls.Add(account);
            y += 42;

            // 3. Line of Business (Auto-filled from selected Account)
            Field("Line of Business", lob, y);
            lob.ReadOnly = true;
            y += 42;

            LabelAt("Assigned Interviewer", y);
            interviewer.SetBounds(190, y, 380, 27);
            interviewer.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(interviewer);
            y += 42;

            LabelAt("Resume", y);
            resume.SetBounds(190, y, 290, 27);
            resume.ReadOnly = true;
            Controls.Add(resume);

            Button browse = new Button
            {
                Text = "Browse...",
                Left = 490,
                Top = y - 1,
                Width = 80,
                Height = 29
            };
            browse.Click += Browse;
            Controls.Add(browse);

            Button save = new Button
            {
                Text = "Save Applicant",
                Left = 340,
                Top = 545,
                Width = 140,
                Height = 38
            };
            ThemeManager.Button(save, true);
            save.Click += Save;
            Controls.Add(save);

            Button cancel = new Button
            {
                Text = "Cancel",
                Left = 490,
                Top = 545,
                Width = 80,
                Height = 38
            };
            cancel.Click += (s, e) => Close();
            Controls.Add(cancel);

            LoadLookups();
        }

        void LabelAt(string s, int y)
        {
            Controls.Add(new Label { Text = s, Left = 25, Top = y + 5, Width = 155 });
        }

        void Field(string s, TextBox t, int y)
        {
            LabelAt(s, y);
            t.SetBounds(190, y, 380, 27);
            Controls.Add(t);
        }

        void LoadLookups()
        {
            DataTable i = DbHelper.GetTable("SELECT UserID,FullName FROM Users WHERE IsActive=1 AND Role='Interviewer'");
            interviewer.DataSource = i;
            interviewer.DisplayMember = "FullName";
            interviewer.ValueMember = "UserID";

            if (cl.Items.Count > 0)
                cl.SelectedIndex = 0;
        }

        void ClassificationChanged(object s, EventArgs e)
        {
            if (cl.SelectedItem == null) return;

            string selectedClass = cl.SelectedItem.ToString();
            DataTable a = DbHelper.GetTable(
                "SELECT AccountID, AccountName, LineOfBusiness FROM CallCenterAccounts WHERE IsActive=1 AND Classification=@cl",
                DbHelper.P("@cl", selectedClass)
            );

            account.DataSource = null;
            lob.Text = "";

            if (a.Rows.Count > 0)
            {
                account.DataSource = a;
                account.DisplayMember = "AccountName";
                account.ValueMember = "AccountID";
                account.SelectedIndex = 0;
                AccountChanged(null, EventArgs.Empty);
            }
        }

        void AccountChanged(object s, EventArgs e)
        {
            if (account.SelectedItem is DataRowView row)
            {
                lob.Text = row["LineOfBusiness"].ToString();
            }
        }

        void Browse(object s, EventArgs e)
        {
            using (OpenFileDialog d = new OpenFileDialog { Filter = "Resume (*.pdf;*.docx)|*.pdf;*.docx" })
            {
                if (d.ShowDialog() == DialogResult.OK)
                {
                    file = d.FileName;
                    resume.Text = Path.GetFileName(file);
                }
            }
        }

        void Save(object s, EventArgs e)
        {
            if (first.Text.Trim() == "" || last.Text.Trim() == "" || email.Text.Trim() == "" || phone.Text.Trim() == "" || account.SelectedValue == null || interviewer.SelectedValue == null)
            {
                MessageBox.Show("Complete required fields.");
                return;
            }

            string no = "", rel = "";
            try
            {
                using (SqlConnection c = DbHelper.GetConnection())
                {
                    c.Open();
                    using (SqlTransaction tx = c.BeginTransaction())
                    {
                        try
                        {
                            int yr = DateTime.Now.Year;
                            using (SqlCommand q = new SqlCommand("SELECT ISNULL(MAX(TRY_CONVERT(INT,RIGHT(ApplicantNumber,4))),0)+1 FROM Applicants WITH(UPDLOCK,HOLDLOCK) WHERE ApplicantNumber LIKE @p", c, tx))
                            {
                                q.Parameters.AddWithValue("@p", "APP-" + yr + "-%");
                                no = "APP-" + yr + "-" + Convert.ToInt32(q.ExecuteScalar()).ToString("D4");
                            }

                            if (file != "")
                            {
                                string ext = Path.GetExtension(file).ToLowerInvariant();
                                if (ext != ".pdf" && ext != ".docx")
                                    throw new Exception("Only PDF and DOCX are allowed.");
                                string folder = Path.Combine(Application.StartupPath, "Uploads", "Resumes");
                                Directory.CreateDirectory(folder);
                                string dest = no + "_Resume" + ext;
                                File.Copy(file, Path.Combine(folder, dest), true);
                                rel = Path.Combine("Uploads", "Resumes", dest);
                            }

                            int id;
                            using (SqlCommand q = new SqlCommand(@"INSERT Applicants(ApplicantNumber,FirstName,MiddleInitial,LastName,Email,ContactNumber,AccountID,AssignedInterviewerID,ResumePath,CurrentStage,OverallStatus) VALUES(@no,@f,@m,@l,@e,@p,@a,@i,@r,'Initial Screening','Pending');SELECT SCOPE_IDENTITY();", c, tx))
                            {
                                q.Parameters.AddWithValue("@no", no);
                                q.Parameters.AddWithValue("@f", first.Text.Trim());
                                q.Parameters.AddWithValue("@m", mi.Text.Trim());
                                q.Parameters.AddWithValue("@l", last.Text.Trim());
                                q.Parameters.AddWithValue("@e", email.Text.Trim());
                                q.Parameters.AddWithValue("@p", phone.Text.Trim());
                                q.Parameters.AddWithValue("@a", account.SelectedValue);
                                q.Parameters.AddWithValue("@i", interviewer.SelectedValue);
                                q.Parameters.AddWithValue("@r", rel == "" ? (object)DBNull.Value : rel);
                                id = Convert.ToInt32(q.ExecuteScalar());
                            }

                            string[] names = {
                                "Initial Screening",
                                "Assessment / Exam",
                                "Initial Interview",
                                "Final Interview",
                                "Job Offer"
                            };
                            for (int n = 0; n < 5; n++)
                            {
                                using (SqlCommand q = new SqlCommand("INSERT INTO PipelineEvaluations(ApplicantID,StageNumber,StageName,Status) VALUES(@id,@o,@n,'Pending')", c, tx))
                                {
                                    q.Parameters.AddWithValue("@id", id);
                                    q.Parameters.AddWithValue("@o", n + 1);
                                    q.Parameters.AddWithValue("@n", names[n]);
                                    q.ExecuteNonQuery();
                                }
                            }


                            tx.Commit();
                            MessageBox.Show("Applicant registered: " + no);
                            DialogResult = DialogResult.OK;
                            Close();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error saving applicant: " + ex.Message);
            }
        }
    }
}
