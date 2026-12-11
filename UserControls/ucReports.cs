using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Helpers;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;

namespace CallCenterATS.UserControls
{
    public class ucReports : UserControl
    {
        ComboBox cmbReportType = new ComboBox();
        ComboBox cmbAccount = new ComboBox();
        DateTimePicker dtpFrom = new DateTimePicker();
        DateTimePicker dtpTo = new DateTimePicker();
        CrystalReportViewer viewer = new CrystalReportViewer();
        ReportDocument currentReport = null;

        public ucReports()
        {
            Dock = DockStyle.Fill;

            Controls.Add(new Label
            {
                Text = "Recruitment Reports",
                Left = 20,
                Top = 15,
                AutoSize = true,
                Font = new Font("Segoe UI", 18, FontStyle.Bold)
            });

            Controls.Add(new Label { Text = "Report Type:", Left = 20, Top = 58, AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportType.Font = new Font("Segoe UI", 10.5f);
            cmbReportType.Items.AddRange(new object[]
            {
                "All Applicants Summary",
                "Hired Candidates Report",
                "Pending / Ongoing Applicants",
                "Failed Applicants Report"
            });
            cmbReportType.SelectedIndex = 0;
            cmbReportType.SetBounds(115, 54, 210, 30);
            Controls.Add(cmbReportType);

            Controls.Add(new Label { Text = "Account:", Left = 340, Top = 58, AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            cmbAccount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAccount.Font = new Font("Segoe UI", 10.5f);
            cmbAccount.DropDownWidth = 340;
            cmbAccount.SetBounds(410, 54, 270, 30);
            Controls.Add(cmbAccount);

            Controls.Add(new Label { Text = "From:", Left = 695, Top = 58, AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Font = new Font("Segoe UI", 10.5f);
            dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpFrom.SetBounds(742, 54, 115, 30);
            Controls.Add(dtpFrom);

            Controls.Add(new Label { Text = "To:", Left = 870, Top = 58, AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Font = new Font("Segoe UI", 10.5f);
            dtpTo.Value = DateTime.Now;
            dtpTo.SetBounds(900, 54, 115, 30);
            Controls.Add(dtpTo);

            Button btnGenerate = new Button
            {
                Text = "Generate Report",
                Left = 1030,
                Top = 49,
                Width = 165,
                Height = 40,
                Cursor = Cursors.Hand
            };
            ThemeManager.Button(btnGenerate, true);
            btnGenerate.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnGenerate.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnGenerate.Click += (s, e) => GenerateReport();
            Controls.Add(btnGenerate);

            viewer.SetBounds(20, 105, ClientSize.Width - 40, ClientSize.Height - 125);
            viewer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            viewer.ToolPanelView = ToolPanelViewType.None;
            viewer.ShowLogo = false;
            Controls.Add(viewer);

            LoadAccounts();

            Load += (s, e) => BeginInvoke(new Action(GenerateReport));
        }

        void LoadAccounts()
        {
            DataTable dt = DbHelper.GetTable("SELECT 0 AS AccountID, 'All Accounts' AS AccountName UNION ALL SELECT AccountID, AccountName FROM CallCenterAccounts ORDER BY AccountName");
            cmbAccount.DisplayMember = "AccountName";
            cmbAccount.ValueMember = "AccountID";
            cmbAccount.DataSource = dt;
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
                    DbHelper.P("@acc", accountId)
                );

                dt.TableName = "ApplicantReportTable";

                string rptPath = Path.Combine(Application.StartupPath, "Reports", "rptApplicants.rpt");
                if (!File.Exists(rptPath))
                    rptPath = Path.Combine(Application.StartupPath, "rptApplicants.rpt");

                if (!File.Exists(rptPath))
                {
                    MessageBox.Show("Report file not found at: " + rptPath, "Missing Report", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (currentReport != null)
                {
                    currentReport.Close();
                    currentReport.Dispose();
                }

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

        protected override void Dispose(bool disposing)
        {
            if (disposing && currentReport != null)
            {
                currentReport.Close();
                currentReport.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
