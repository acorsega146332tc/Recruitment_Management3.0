using System;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Forms;
using CallCenterATS.Helpers;

namespace CallCenterATS.UserControls
{
    public partial class ucHired : UserControl
    {
        public ucHired()
        {
            InitializeComponent();
            GridHelper.EnableRowHover(dgvHired);
            LoadRows();
        }

        void txtSearch_TextChanged(object sender, EventArgs e) => LoadRows();

        void LoadRows()
        {
            dgvHired.DataSource = DbHelper.GetTable(
                @"SELECT a.ApplicantID, a.ApplicantNumber, CONCAT(a.FirstName,' ',ISNULL(a.MiddleInitial+' ',''),a.LastName) FullName,
                         c.AccountName, c.Classification, c.LineOfBusiness, ISNULL(u.FullName, 'Unassigned') AssignedInterviewer,
                         a.CurrentStage, a.OverallStatus CleanStatus
                  FROM Applicants a
                  JOIN CallCenterAccounts c ON c.AccountID=a.AccountID
                  LEFT JOIN Users u ON u.UserID=a.AssignedInterviewerID
                  WHERE a.OverallStatus = 'Hired'
                    AND (@s='' OR a.ApplicantNumber LIKE @q OR a.FirstName LIKE @q OR a.LastName LIKE @q)
                  ORDER BY a.DateApplied DESC",
                DbHelper.P("@s", txtSearch.Text.Trim()),
                DbHelper.P("@q", "%" + txtSearch.Text.Trim() + "%"));

            if (dgvHired.Columns.Contains("ApplicantID"))
                dgvHired.Columns["ApplicantID"].Visible = false;
        }

        void btnView_Click(object sender, EventArgs e)
        {
            if (dgvHired.CurrentRow == null)
            {
                MessageBox.Show("Select a hired applicant.");
                return;
            }

            using (frmPipelineEvaluation f = new frmPipelineEvaluation(Convert.ToInt32(dgvHired.CurrentRow.Cells["ApplicantID"].Value)))
                f.ShowDialog();
        }
    }
}
