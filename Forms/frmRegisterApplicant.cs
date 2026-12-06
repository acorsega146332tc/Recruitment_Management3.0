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
        TextBox first = new TextBox(), mi = new TextBox(), last = new TextBox(), email = new TextBox(), phone = new TextBox(), cl = new TextBox(), lob = new TextBox(), resume = new TextBox();
        ComboBox account = new ComboBox(), interviewer = new ComboBox();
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

            LabelAt("Account / Campaign", y);
            account.SetBounds(190, y, 380, 27);
            account.DropDownStyle = ComboBoxStyle.DropDownList;
            account.SelectedIndexChanged += AccountChanged;
            Controls.Add(account);
            y += 42;

            Field("Classification", cl, y); cl.ReadOnly = true; y += 42;
            Field("Line of Business", lob, y); y += 42;

            LabelAt("Assigned Interviewer", y);
            interviewer.SetBounds(190, y, 380, 27);
            interviewer.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(interviewer);
            y += 42;

            // Shorten resume textbox to 290px so the Browse button sits cleanly beside it!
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
            DataTable a = DbHelper.GetTable("SELECT AccountID,AccountName FROM CallCenterAccounts WHERE IsActive=1");
            account.DataSource = a;
            account.DisplayMember = "AccountName";
            account.ValueMember = "AccountID";

            DataTable i = DbHelper.GetTable("SELECT UserID,FullName FROM Users WHERE IsActive=1 AND Role='Interviewer'");
            interviewer.DataSource = i;
            interviewer.DisplayMember = "FullName";
            interviewer.ValueMember = "UserID";
        }

        void AccountChanged(object s, EventArgs e)
        {
            int id;
            if (account.SelectedValue != null && int.TryParse(account.SelectedValue.ToString(), out id))
            {
                DataTable d = DbHelper.GetTable("SELECT Classification,LineOfBusiness FROM CallCenterAccounts WHERE AccountID=@id", DbHelper.P("@id", id));
                if (d.Rows.Count > 0)
                {
                    cl.Text = d.Rows[0]["Classification"].ToString();
                    lob.Text = d.Rows[0]["LineOfBusiness"].ToString();
                }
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

                            string[] names = { "Initial Screening", "Assessment / Exam", "Initial Interview", "Final Interview", "Job Offer" };
                            for (int n = 0; n < 5; n++)
                            {
                                using (SqlCommand q = new SqlCommand("INSERT PipelineEvaluations(ApplicantID,StageNumber,StageName,Status) VALUES(@id,@n,@name,'Pending')", c, tx))
                                {
                                    q.Parameters.AddWithValue("@id", id);
                                    q.Parameters.AddWithValue("@n", n + 1);
                                    q.Parameters.AddWithValue("@name", names[n]);
                                    q.ExecuteNonQuery();
                                }
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Applicant saved: " + no);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Save error");
            }
        }
    }
}
