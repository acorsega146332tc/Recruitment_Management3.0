using System;
using System.Drawing;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Helpers;
using CallCenterATS.Forms;

namespace CallCenterATS.UserControls
{
    public class ucApplicants : UserControl
    {
        TextBox search = new TextBox();
        ComboBox status = new ComboBox();
        DataGridView g = new DataGridView();

        public ucApplicants()
        {
            Dock = DockStyle.Fill;

            Controls.Add(new Label
            {
                Text = "Applicants",
                Left = 20,
                Top = 15,
                AutoSize = true,
                Font = new Font("Segoe UI", 18, FontStyle.Bold)
            });

            search.SetBounds(20, 55, 230, 27);
            search.TextChanged += (s, e) => LoadRows();
            Controls.Add(search);

            status.Items.AddRange(new object[] { "All", "Pending", "Passed", "Failed" });
            status.SelectedIndex = 0;
            status.SetBounds(265, 55, 130, 27);
            status.SelectedIndexChanged += (s, e) => LoadRows();
            Controls.Add(status);

            Button add = new Button
            {
                Text = "Register New Applicant",
                Left = 410,
                Top = 50,
                Width = 185,
                Height = 38,
                Visible = UserSession.CanManage
            };
            ThemeManager.Button(add, true);
            add.Click += (s, e) =>
            {
                using (frmRegisterApplicant f = new frmRegisterApplicant())
                    if (f.ShowDialog() == DialogResult.OK)
                        LoadRows();
            };
            Controls.Add(add);

            Button view = new Button
            {
                Text = "Evaluate / View Pipeline",
                Left = UserSession.CanManage ? 605 : 410,
                Top = 50,
                Width = 195,
                Height = 38
            };
            ThemeManager.Button(view, false);
            view.Click += View;
            Controls.Add(view);

            g.SetBounds(20, 100, 1050, 520);
            g.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ThemeManager.Grid(g);
            Controls.Add(g);

            LoadRows();
        }

        void LoadRows()
        {
            g.DataSource = DbHelper.GetTable(
                @"SELECT a.ApplicantID, a.ApplicantNumber, CONCAT(a.FirstName,' ',ISNULL(a.MiddleInitial+' ',''),a.LastName) FullName,
                         c.AccountName, c.Classification, c.LineOfBusiness, u.FullName AssignedInterviewer,
                         a.CurrentStage, a.OverallStatus CleanStatus
                  FROM Applicants a
                  JOIN CallCenterAccounts c ON c.AccountID=a.AccountID
                  JOIN Users u ON u.UserID=a.AssignedInterviewerID
                  WHERE a.OverallStatus <> 'Hired'
                    AND (@s='' OR a.ApplicantNumber LIKE @q OR a.FirstName LIKE @q OR a.LastName LIKE @q)
                    AND (@st='All' OR a.OverallStatus=@st)
                    AND (@id=0 OR a.AssignedInterviewerID=@id)
                  ORDER BY a.DateApplied DESC",
                DbHelper.P("@s", search.Text.Trim()),
                DbHelper.P("@q", "%" + search.Text.Trim() + "%"),
                DbHelper.P("@st", status.Text),
                DbHelper.P("@id", UserSession.Role == "Interviewer" ? UserSession.UserID : 0)
            );

            if (g.Columns.Contains("ApplicantID"))
                g.Columns["ApplicantID"].Visible = false;
        }

        void View(object s, EventArgs e)
        {
            if (g.CurrentRow == null)
            {
                MessageBox.Show("Select an applicant.");
                return;
            }

            using (frmPipelineEvaluation f = new frmPipelineEvaluation(Convert.ToInt32(g.CurrentRow.Cells["ApplicantID"].Value)))
                f.ShowDialog();

            LoadRows();
        }
    }
}
