using System;
using System.Data;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CallCenterATS.DataAccess;
using CallCenterATS.Helpers;

namespace CallCenterATS.UserControls
{
    public class ucReports : UserControl
    {
        private DateTimePicker dtFrom = new DateTimePicker(), dtTo = new DateTimePicker();
        private ComboBox cboReport = new ComboBox(), cboAccount = new ComboBox(), cboClass = new ComboBox(), cboStatus = new ComboBox();
        private Button btnLoad = new Button();
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
        private ReportDocument report;

        public ucReports()
        {
            Dock = DockStyle.Fill;
            Height = 700;

            AddLabel("Report", 15, 18);
            cboReport.Items.AddRange(new object[] { "Applicant Summary", "Interviewer Performance" });
            cboReport.SelectedIndex = 0;
            cboReport.SetBounds(85, 15, 195, 28);
            Controls.Add(cboReport);

            AddLabel("From", 300, 18);
            dtFrom.Format = DateTimePickerFormat.Short;
            dtFrom.SetBounds(348, 15, 130, 28);
            dtFrom.Value = DateTime.Today.AddMonths(-1);
            Controls.Add(dtFrom);

            AddLabel("To", 495, 18);
            dtTo.Format = DateTimePickerFormat.Short;
            dtTo.SetBounds(525, 15, 130, 28);
            dtTo.Value = DateTime.Today;
            Controls.Add(dtTo);

            cboAccount.SetBounds(15, 55, 180, 28);
            Controls.Add(cboAccount);

            cboClass.Items.AddRange(new object[] { "All", "Voice", "Non-Voice" });
            cboClass.SelectedIndex = 0;
            cboClass.SetBounds(205, 55, 130, 28);
            Controls.Add(cboClass);

            cboStatus.Items.AddRange(new object[] { "All", "Pending", "Passed", "Failed", "Hired" });
            cboStatus.SelectedIndex = 0;
            cboStatus.SetBounds(345, 55, 130, 28);
            Controls.Add(cboStatus);

            btnLoad.Text = "Generate Report";
            btnLoad.SetBounds(490, 50, 165, 38);
            btnLoad.Click += (s, e) => Generate();
            ThemeManager.Button(btnLoad, true);
            Controls.Add(btnLoad);

            crystalReportViewer1.Name = "crystalReportViewer1";
            crystalReportViewer1.SetBounds(15, 100, Width - 30, Height - 115);
            crystalReportViewer1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            Controls.Add(crystalReportViewer1);

            LoadAccounts();
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label { Text = text, Left = x, Top = y + 3, AutoSize = true });
        }

        private void LoadAccounts()
        {
            DataTable dt = DbHelper.GetTable("SELECT AccountID,AccountName FROM CallCenterAccounts WHERE IsActive=1 ORDER BY AccountName");
            var all = dt.NewRow();
            all["AccountID"] = 0;
            all["AccountName"] = "All";
            dt.Rows.InsertAt(all, 0);
            cboAccount.DataSource = dt;
            cboAccount.DisplayMember = "AccountName";
            cboAccount.ValueMember = "AccountID";
        }

        private void Generate()
        {
            if (dtFrom.Value.Date > dtTo.Value.Date)
            {
                MessageBox.Show("From date must not be after To date.");
                return;
            }

            string file = cboReport.SelectedIndex == 0 ? "rptApplicantSummary.rpt" : "rptInterviewerPerformance.rpt";
            string path = System.IO.Path.Combine(Application.StartupPath, "Reports", file);
            if (!System.IO.File.Exists(path))
            {
                MessageBox.Show("Create " + file + " in the Crystal Reports designer, then place it in the Reports folder.");
                return;
            }

            DataTable dt;
            if (cboReport.SelectedIndex == 0)
            {
                dt = DbHelper.GetTable(
                    @"SELECT a.ApplicantNumber,CONCAT(a.FirstName,' ',ISNULL(a.MiddleInitial+' ',''),a.LastName) FullName,
                             c.AccountName,c.Classification,c.LineOfBusiness,a.CurrentStage,a.OverallStatus,u.FullName InterviewerName,a.DateApplied
                      FROM Applicants a JOIN CallCenterAccounts c ON c.AccountID=a.AccountID JOIN Users u ON u.UserID=a.AssignedInterviewerID
                      WHERE a.DateApplied>=@from AND a.DateApplied<DATEADD(day,1,@to)
                        AND (@account=0 OR c.AccountID=@account) AND (@class='All' OR c.Classification=@class)
                        AND (@status='All' OR a.OverallStatus=@status)
                        AND (@interviewer=0 OR a.AssignedInterviewerID=@interviewer) ORDER BY a.DateApplied DESC",
                    DbHelper.P("@from", dtFrom.Value.Date),
                    DbHelper.P("@to", dtTo.Value.Date),
                    DbHelper.P("@account", cboAccount.SelectedValue),
                    DbHelper.P("@class", cboClass.Text),
                    DbHelper.P("@status", cboStatus.Text),
                    DbHelper.P("@interviewer", UserSession.Role == "Interviewer" ? UserSession.UserID : 0)
                );
            }
            else
            {
                dt = DbHelper.GetTable(
                    @"SELECT u.FullName InterviewerName,COUNT(DISTINCT a.ApplicantID) TotalScreened,
                             SUM(CASE WHEN p.Status='Passed' THEN 1 ELSE 0 END) TotalPassed,
                             SUM(CASE WHEN p.Status='Failed' THEN 1 ELSE 0 END) TotalFailed,
                             CAST(100.0*SUM(CASE WHEN p.Status='Passed' THEN 1 ELSE 0 END)/NULLIF(COUNT(p.EvalID),0) AS DECIMAL(8,2)) PassRatePercentage
                      FROM Users u LEFT JOIN Applicants a ON a.AssignedInterviewerID=u.UserID AND a.DateApplied>=@from AND a.DateApplied<DATEADD(day,1,@to)
                      LEFT JOIN PipelineEvaluations p ON p.ApplicantID=a.ApplicantID AND p.EvaluatedBy=u.UserID
                      WHERE u.Role='Interviewer' GROUP BY u.FullName ORDER BY u.FullName",
                    DbHelper.P("@from", dtFrom.Value.Date),
                    DbHelper.P("@to", dtTo.Value.Date)
                );
            }

            report?.Close();
            report?.Dispose();
            report = new ReportDocument();
            report.Load(path);
            report.SetDataSource(dt);
            crystalReportViewer1.ReportSource = report;
            crystalReportViewer1.Refresh();
            crystalReportViewer1.Zoom(1);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                report?.Close();
                report?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
