using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Helpers;

namespace CallCenterATS.Forms
{
    public partial class frmPipelineEvaluation : Form
    {
        private readonly int applicantId;
        private readonly string[] stages = { "Initial Screening", "Assessment / Exam", "Initial Interview", "Final Interview", "Job Offer" };
        private readonly TextBox[] remarks;
        private readonly ComboBox[] statuses;
        private readonly Button[] save;
        private string resumePath;
        private bool isHired = false;

        public frmPipelineEvaluation(int id)
        {
            applicantId = id;
            InitializeComponent();

            // Designer-placed controls, grouped by stage for index-based access.
            statuses = new[] { cmbStatus1, cmbStatus2, cmbStatus3, cmbStatus4, cmbStatus5 };
            remarks = new[] { txtRemarks1, txtRemarks2, txtRemarks3, txtRemarks4, txtRemarks5 };
            save = new[] { btnSave1, btnSave2, btnSave3, btnSave4, btnSave5 };

            LoadApplicant();
            LoadPipeline();
        }

        private void LoadApplicant()
        {
            DataTable dt = DbHelper.GetTable(
                @"SELECT a.ApplicantNumber, CONCAT(a.FirstName,' ',ISNULL(a.MiddleInitial+' ',''),a.LastName) FullName,
                         c.AccountName, c.Classification, a.CurrentStage, a.OverallStatus,
                         a.ResumePath, a.AssignedInterviewerID
                  FROM Applicants a
                  LEFT JOIN CallCenterAccounts c ON a.AccountID=c.AccountID
                  WHERE a.ApplicantID=@id",
                DbHelper.P("@id", applicantId));

            if (dt.Rows.Count == 0) throw new InvalidOperationException("Applicant not found.");

            DataRow r = dt.Rows[0];
            isHired = r["OverallStatus"].ToString() == "Hired";
            lblHeader.Text = r["ApplicantNumber"] + " | " + r["FullName"] + " | " + r["AccountName"] + " (" + r["Classification"] + ") | " + r["CurrentStage"];
            ThemeManager.StatusLabel(lblStatus, r["OverallStatus"].ToString());
            resumePath = r["ResumePath"].ToString();
        }

        private void LoadPipeline()
        {
            DataTable dt = DbHelper.GetTable(
                "SELECT StageNumber,Status,Remarks FROM PipelineEvaluations WHERE ApplicantID=@id ORDER BY StageNumber",
                DbHelper.P("@id", applicantId));

            bool unlocked = true;
            bool canEvaluate = !isHired && (UserSession.CanManage || UserSession.Role == "Interviewer");

            foreach (DataRow r in dt.Rows)
            {
                int i = Convert.ToInt32(r["StageNumber"]) - 1;
                statuses[i].SelectedItem = r["Status"].ToString();
                remarks[i].Text = r["Remarks"].ToString();

                bool stageEditable = unlocked && canEvaluate;
                statuses[i].Enabled = stageEditable;

                // Remarks stay enabled so feedback can be read/scrolled even after Hired.
                remarks[i].Enabled = true;
                remarks[i].ReadOnly = !stageEditable;

                save[i].Enabled = stageEditable;
                save[i].Visible = !isHired;

                if (r["Status"].ToString() != "Passed") unlocked = false;
            }
        }

        private void btnSaveStage_Click(object sender, EventArgs e)
        {
            int index = Array.IndexOf(save, (Button)sender);
            if (index >= 0) SaveStage(index);
        }

        private void SaveStage(int index)
        {
            if (isHired)
            {
                MessageBox.Show("This applicant is already Hired. Stages can no longer be modified.");
                return;
            }

            if (!UserSession.CanManage && UserSession.Role != "Interviewer")
            {
                MessageBox.Show("You do not have permission to evaluate stages.");
                return;
            }

            string status = statuses[index].SelectedItem.ToString();
            if (status == "Pending")
            {
                MessageBox.Show("Select Passed or Failed.");
                return;
            }

            try
            {
                using (var cn = DbHelper.GetConnection())
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction())
                    {
                        try
                        {
                            using (var cmd = new SqlCommand(
                                @"UPDATE PipelineEvaluations SET Status=@status,Remarks=@remarks,EvaluatedBy=@by,EvaluatedDate=GETDATE()
                                  WHERE ApplicantID=@id AND StageNumber=@stage AND (@stage=1 OR EXISTS
                                      (SELECT 1 FROM PipelineEvaluations p WHERE p.ApplicantID=@id AND p.StageNumber=@previous AND p.Status='Passed'))", cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@status", status);
                                cmd.Parameters.AddWithValue("@remarks", remarks[index].Text);
                                cmd.Parameters.AddWithValue("@by", UserSession.UserID);
                                cmd.Parameters.AddWithValue("@id", applicantId);
                                cmd.Parameters.AddWithValue("@stage", index + 1);
                                cmd.Parameters.AddWithValue("@previous", index);
                                if (cmd.ExecuteNonQuery() != 1)
                                    throw new InvalidOperationException("The previous stage must be Passed before this stage can be saved.");
                            }

                            string overall = status == "Failed" ? "Failed" : (index == 4 && status == "Passed" ? "Hired" : "Pending");
                            string current = status == "Failed" ? "Stage " + (index + 1) + " - " + stages[index] : (index == 4 ? "Hired" : stages[Math.Min(index + 1, 4)]);
                            using (var cmd = new SqlCommand(@"UPDATE Applicants SET OverallStatus=@overall,CurrentStage=@current WHERE ApplicantID=@id", cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@overall", overall);
                                cmd.Parameters.AddWithValue("@current", current);
                                cmd.Parameters.AddWithValue("@id", applicantId);   // duplicate @id removed
                                cmd.ExecuteNonQuery();
                            }

                            if (status == "Failed")
                            {
                                using (var cmd = new SqlCommand("UPDATE PipelineEvaluations SET Status='Pending' WHERE ApplicantID=@id AND StageNumber>@stage", cn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@id", applicantId);
                                    cmd.Parameters.AddWithValue("@stage", index + 1);
                                    cmd.ExecuteNonQuery();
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
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Unable to save stage", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Stage evaluation saved.");
            LoadApplicant();
            LoadPipeline();
        }

        private void btnResume_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(resumePath))
            {
                MessageBox.Show("No resume is attached.");
                return;
            }
            string full = Path.Combine(Application.StartupPath, resumePath);
            if (!File.Exists(full))
            {
                MessageBox.Show("Resume file was not found: " + full);
                return;
            }
            Process.Start(new ProcessStartInfo(full) { UseShellExecute = true });
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}
