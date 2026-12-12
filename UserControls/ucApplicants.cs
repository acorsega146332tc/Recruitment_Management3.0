using System;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Forms;
using CallCenterATS.Helpers;

namespace CallCenterATS.UserControls
{
    public partial class ucApplicants : UserControl
    {
        public ucApplicants()
        {
            InitializeComponent();
            GridHelper.EnableRowHover(dgvApplicants);

            // Role-based layout
            btnAdd.Visible = UserSession.CanManage;
            btnView.Left = UserSession.CanManage ? 670 : 440;

            cmbStatus.SelectedIndex = 0;   // fires cmbStatus_SelectedIndexChanged -> LoadRows
        }

        void txtSearch_TextChanged(object sender, EventArgs e) => LoadRows();

        void cmbStatus_SelectedIndexChanged(object sender, EventArgs e) => LoadRows();

        void LoadRows()
        {
            dgvApplicants.DataSource = DbHelper.GetTable(
                @"SELECT a.ApplicantID, a.ApplicantNumber, CONCAT(a.FirstName,' ',ISNULL(a.MiddleInitial+' ',''),a.LastName) FullName,
                         c.AccountName, c.Classification, c.LineOfBusiness, ISNULL(u.FullName, 'Unassigned') AssignedInterviewer,
                         a.CurrentStage, a.OverallStatus CleanStatus
                  FROM Applicants a
                  JOIN CallCenterAccounts c ON c.AccountID=a.AccountID
                  LEFT JOIN Users u ON u.UserID=a.AssignedInterviewerID
                  WHERE a.OverallStatus <> 'Hired'
                    AND (@s='' OR a.ApplicantNumber LIKE @q OR a.FirstName LIKE @q OR a.LastName LIKE @q)
                    AND (@st='All' OR a.OverallStatus=@st)
                  ORDER BY a.DateApplied DESC",
                DbHelper.P("@s", txtSearch.Text.Trim()),
                DbHelper.P("@q", "%" + txtSearch.Text.Trim() + "%"),
                DbHelper.P("@st", cmbStatus.Text));

            if (dgvApplicants.Columns.Contains("ApplicantID"))
                dgvApplicants.Columns["ApplicantID"].Visible = false;
        }

        void btnAdd_Click(object sender, EventArgs e)
        {
            using (frmRegisterApplicant f = new frmRegisterApplicant())
                if (f.ShowDialog() == DialogResult.OK)
                    LoadRows();
        }

        void btnView_Click(object sender, EventArgs e)
        {
            if (dgvApplicants.CurrentRow == null)
            {
                MessageBox.Show("Select an applicant.");
                return;
            }

            using (frmPipelineEvaluation f = new frmPipelineEvaluation(Convert.ToInt32(dgvApplicants.CurrentRow.Cells["ApplicantID"].Value)))
                f.ShowDialog();

            LoadRows();
        }
    }
}
