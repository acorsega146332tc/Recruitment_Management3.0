using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CrystalDecisions.CrystalReports.Engine;

namespace CallCenterATS.UserControls
{
    public partial class ucReports : UserControl
    {
        ReportDocument currentReport = null;

        public ucReports()
        {
            InitializeComponent();

            cmbReportType.SelectedIndex = 0;
            dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpTo.Value = DateTime.Now;
            LoadAccounts();

            Disposed += (s, e) => ReleaseReport();
        }

        void ucReports_Load(object sender, EventArgs e) => BeginInvoke(new Action(GenerateReport));

        void btnGenerate_Click(object sender, EventArgs e) => GenerateReport();

        void LoadAccounts()
        {
            DataTable dt = DbHelper.GetTable("SELECT 0 AS AccountID, 'All Accounts' AS AccountName UNION ALL SELECT AccountID, AccountName FROM CallCenterAccounts ORDER BY AccountName");
            cmbAccount.DisplayMember = "AccountName";
            cmbAccount.ValueMember = "AccountID";
            cmbAccount.DataSource = dt;
        }

        void ReleaseReport()
        {
            if (currentReport != null)
            {
                currentReport.Close();
                currentReport.Dispose();
                currentReport = null;
            }
        }

        void GenerateReport()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                string statusFilter = "";
                if (cmbReportType.Text == "Hired Candidates Report")
                    statusFilter = " AND a.OverallStatus = 'Hired'";
                else if (cmbReportType.Text == "Pending / Ongoing Applicants")
                    statusFilter = " AND a.OverallStatus = 'Pending'";
                else if (cmbReportType.Text == "Failed Applicants Report")
                    statusFilter = " AND a.OverallStatus = 'Failed'";

                int accountId = cmbAccount.SelectedValue != null ? Convert.ToInt32(cmbAccount.SelectedValue) : 0;

                DataTable dt = DbHelper.GetTable(
                    $@"SELECT a.ApplicantNumber,
                              CONCAT(a.FirstName,' ',ISNULL(a.MiddleInitial+' ',''),a.LastName) AS FullName,
                              c.AccountName,
                              c.Classification,
                              c.LineOfBusiness,
                              ISNULL(u.FullName, 'Unassigned') AS AssignedInterviewer,
                              a.CurrentStage,
                              a.OverallStatus,
                              CONVERT(VARCHAR(10), a.DateApplied, 101) AS DateApplied
                       FROM Applicants a
                       LEFT JOIN CallCenterAccounts c ON c.AccountID = a.AccountID
                       LEFT JOIN Users u ON u.UserID = a.AssignedInterviewerID
                       WHERE CAST(a.DateApplied AS DATE) BETWEEN @from AND @to
                         AND (@acc = 0 OR a.AccountID = @acc)
                         {statusFilter}
                       ORDER BY a.DateApplied DESC",
                    DbHelper.P("@from", dtpFrom.Value.Date),
                    DbHelper.P("@to", dtpTo.Value.Date),
                    DbHelper.P("@acc", accountId));

                dt.TableName = "ApplicantReportTable";

                string rptPath = Path.Combine(Application.StartupPath, "Reports", "rptApplicants.rpt");
                if (!File.Exists(rptPath))
                    rptPath = Path.Combine(Application.StartupPath, "rptApplicants.rpt");

                if (!File.Exists(rptPath))
                {
                    MessageBox.Show("Report file not found at: " + rptPath, "Missing Report", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ReleaseReport();

                currentReport = new ReportDocument();
                currentReport.Load(rptPath);
                currentReport.SetDataSource(dt);
                currentReport.SetParameterValue("pReportTitle", cmbReportType.Text);
                currentReport.SetParameterValue("pDateRange", $"{dtpFrom.Value:MMM dd, yyyy} - {dtpTo.Value:MMM dd, yyyy}");

                viewer.ReportSource = currentReport;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void viewer_Load(object sender, EventArgs e)
        {

        }
    }
}
