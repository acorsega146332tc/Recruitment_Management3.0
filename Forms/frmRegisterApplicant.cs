using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using CallCenterATS.DataAccess;

namespace CallCenterATS.Forms
{
    public partial class frmRegisterApplicant : Form
    {
        string file = "";

        public frmRegisterApplicant()
        {
            InitializeComponent();
            LoadLookups();
        }

        void LoadLookups()
        {
            DataTable i = DbHelper.GetTable("SELECT UserID,FullName FROM Users WHERE IsActive=1 AND Role='Interviewer'");
            cmbInterviewer.DataSource = i;
            cmbInterviewer.DisplayMember = "FullName";
            cmbInterviewer.ValueMember = "UserID";

            if (cmbClassification.Items.Count > 0)
                cmbClassification.SelectedIndex = 0;   // fires cmbClassification_SelectedIndexChanged
        }

        void cmbClassification_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbClassification.SelectedItem == null) return;

            DataTable a = DbHelper.GetTable(
                "SELECT AccountID, AccountName, LineOfBusiness FROM CallCenterAccounts WHERE IsActive=1 AND Classification=@cl",
                DbHelper.P("@cl", cmbClassification.SelectedItem.ToString()));

            cmbAccount.DataSource = null;
            txtLob.Text = "";

            if (a.Rows.Count > 0)
            {
                cmbAccount.DataSource = a;
                cmbAccount.DisplayMember = "AccountName";
                cmbAccount.ValueMember = "AccountID";
                cmbAccount.SelectedIndex = 0;
                cmbAccount_SelectedIndexChanged(null, EventArgs.Empty);
            }
        }

        void cmbAccount_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAccount.SelectedItem is DataRowView row)
                txtLob.Text = row["LineOfBusiness"].ToString();
        }

        void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog d = new OpenFileDialog { Filter = "Resume (*.pdf;*.docx)|*.pdf;*.docx" })
            {
                if (d.ShowDialog() == DialogResult.OK)
                {
                    file = d.FileName;
                    txtResume.Text = Path.GetFileName(file);
                }
            }
        }

        void btnCancel_Click(object sender, EventArgs e) => Close();

        void btnSave_Click(object sender, EventArgs e)
        {
            if (txtFirst.Text.Trim() == "" || txtLast.Text.Trim() == "" || txtEmail.Text.Trim() == "" || txtPhone.Text.Trim() == ""
                || cmbAccount.SelectedValue == null || cmbInterviewer.SelectedValue == null)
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
                                q.Parameters.AddWithValue("@f", txtFirst.Text.Trim());
                                q.Parameters.AddWithValue("@m", txtMI.Text.Trim());
                                q.Parameters.AddWithValue("@l", txtLast.Text.Trim());
                                q.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
                                q.Parameters.AddWithValue("@p", txtPhone.Text.Trim());
                                q.Parameters.AddWithValue("@a", cmbAccount.SelectedValue);
                                q.Parameters.AddWithValue("@i", cmbInterviewer.SelectedValue);
                                q.Parameters.AddWithValue("@r", rel == "" ? (object)DBNull.Value : rel);
                                id = Convert.ToInt32(q.ExecuteScalar());
                            }

                            string[] names = { "Initial Screening", "Assessment / Exam", "Initial Interview", "Final Interview", "Job Offer" };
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

        private void frmRegisterApplicant_Load(object sender, EventArgs e)
        {

        }
    }
}
