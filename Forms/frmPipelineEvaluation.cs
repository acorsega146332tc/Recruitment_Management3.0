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
    public class frmPipelineEvaluation : Form
    {
        private readonly int applicantId;
        private Label lblHeader = new Label(), lblStatus = new Label();
        private Button btnResume = new Button(), btnClose = new Button();
        private readonly string[] stages = { "Initial Screening", "Assessment / Exam", "Initial Interview", "Final Interview", "Job Offer" };
        private readonly TextBox[] remarks = new TextBox[5];
        private readonly ComboBox[] statuses = new ComboBox[5];
        private readonly Button[] save = new Button[5];
        private readonly Label[] stageLabels = new Label[5];
        private string resumePath;
        private bool isHired = false;

        public frmPipelineEvaluation(int id)
        {
            applicantId = id;
            Text = "Applicant Recruitment Pipeline";
            Width = 980;
            Height = 675;
            StartPosition = FormStartPosition.CenterParent;
            Build();
            LoadApplicant();
            LoadPipeline();
        }

        private void Build()
        {
            lblHeader.SetBounds(20, 15, 730, 42);
            lblHeader.Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold);
            Controls.Add(lblHeader);

            lblStatus.SetBounds(20, 60, 180, 28);
            Controls.Add(lblStatus);

            btnResume.Text = "View / Open Resume";
            btnResume.SetBounds(745, 55, 175, 36);
            btnResume.Click += (s, e) => OpenResume();
            Controls.Add(btnResume);

            for (int i = 0; i < 5; i++)
            {
                int y = 108 + i * 94;
                stageLabels[i] = new Label
                {
                    Text = (i + 1) + ". " + stages[i],
                    Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
                };
                stageLabels[i].SetBounds(20, y, 250, 25);
                Controls.Add(stageLabels[i]);

                statuses[i] = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
                statuses[i].Items.AddRange(new object[] { "Pending", "Passed", "Failed" });
                statuses[i].SelectedIndex = 0;
                statuses[i].SetBounds(280, y, 130, 28);
                Controls.Add(statuses[i]);

                remarks[i] = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical };
                remarks[i].SetBounds(425, y, 350, 52);
                Controls.Add(remarks[i]);

                save[i] = new Button { Text = "Save Stage" };
                save[i].SetBounds(790, y, 130, 38);
                int index = i;
                save[i].Click += (s, e) => SaveStage(index);
                ThemeManager.Button(save[i], true);
                Controls.Add(save[i]);
            }

            btnClose.Text = "Close";
            btnClose.SetBounds(810, 582, 110, 36);
            btnClose.Click += (s, e) => Close();
            Controls.Add(btnClose);
        }

        private void LoadApplicant()
        {
            DataTable dt = DbHelper.GetTable(
                @"SELECT a.ApplicantNumber, CONCAT(a.FirstName,' ',ISNULL(a.MiddleInitial+' ',''),a.LastName) FullName,
                         c.AccountName, c.Classification, a.CurrentStage, a.OverallStatus, a.ResumePath, a.AssignedInterviewerID
                  FROM Applicants a JOIN CallCenterAccounts c ON a.AccountID=c.AccountID WHERE a.ApplicantID=@id",
                DbHelper.P("@id", applicantId));
            if (dt.Rows.Count == 0) throw new InvalidOperationException("Applicant not found.");

            DataRow r = dt.Rows[0];
            if (UserSession.Role == "Interviewer" && Convert.ToInt32(r["AssignedInterviewerID"]) != UserSession.UserID)
                throw new UnauthorizedAccessException("You can only view applicants assigned to you.");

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

                // Keep remarks box enabled so users can scroll/read interviewer feedback even after Hired
                remarks[i].Enabled = true;
                remarks[i].ReadOnly = !stageEditable;

                save[i].Enabled = stageEditable;
                save[i].Visible = !isHired;

                if (r["Status"].ToString() != "Passed") unlocked = false;
            }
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
                            cmd.Parameters.AddWithValue("@id", applicantId);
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

            MessageBox.Show("Stage evaluation saved.");
            LoadApplicant();
            LoadPipeline();
        }

        private void OpenResume()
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
    }
}
