using System;
using System.Drawing;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Helpers;
using CallCenterATS.Forms;

namespace CallCenterATS.UserControls
{
    public partial class ucHired : UserControl
    {
        TextBox search = new TextBox();
        DataGridView g = new DataGridView();
        int hoveredRow = -1;

        public ucHired()
        {
            Dock = DockStyle.Fill;

            Controls.Add(new Label
            {
                Text = "Hired Applicants",
                Left = 20,
                Top = 15,
                AutoSize = true,
                Font = new Font("Segoe UI", 18, FontStyle.Bold)
            });

            search.SetBounds(20, 58, 250, 30);
            search.Font = new Font("Segoe UI", 10.5f);
            search.TextChanged += (s, e) => LoadRows();
            Controls.Add(search);

            Button view = new Button
            {
                Text = "View Pipeline / Feedback",
                Left = 285,
                Top = 51,
                Width = 230,
                Height = 42,
                Cursor = Cursors.Hand
            };
            ThemeManager.Button(view, false);
            view.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            view.BackColor = ThemeManager.Primary;
            view.FlatAppearance.MouseOverBackColor = Color.FromArgb(44, 62, 80);
            view.FlatAppearance.MouseDownBackColor = Color.FromArgb(52, 73, 94);
            view.Click += View;
            Controls.Add(view);

            g.SetBounds(20, 108, ClientSize.Width - 40, ClientSize.Height - 128);
            g.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ThemeManager.Grid(g);
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            g.RowTemplate.Height = 32;
            g.ColumnHeadersHeight = 36;

            // Reliable row hover highlight (works over alternating rows AND selected rows)
            g.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex != hoveredRow)
                {
                    int prev = hoveredRow;
                    hoveredRow = e.RowIndex;
                    if (prev >= 0 && prev < g.Rows.Count) g.InvalidateRow(prev);
                    g.InvalidateRow(hoveredRow);
                }
            };
            g.MouseLeave += (s, e) =>
            {
                if (hoveredRow >= 0 && hoveredRow < g.Rows.Count)
                {
                    int prev = hoveredRow;
                    hoveredRow = -1;
                    g.InvalidateRow(prev);
                }
            };
            g.RowPrePaint += (s, e) =>
            {
                if (e.RowIndex == hoveredRow && e.RowIndex >= 0)
                {
                    g.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(219, 234, 254); // Soft sky-blue hover
                    g.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = Color.FromArgb(29, 78, 216); // Deeper blue when hovered & selected
                }
                else if (e.RowIndex >= 0)
                {
                    g.Rows[e.RowIndex].DefaultCellStyle.BackColor = (e.RowIndex % 2 == 1)
                        ? Color.FromArgb(248, 250, 252)
                        : Color.White;
                    g.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = g.DefaultCellStyle.SelectionBackColor;
                }
            };

            Controls.Add(g);

            LoadRows();
        }

        void LoadRows()
        {
            g.DataSource = DbHelper.GetTable(
                @"SELECT a.ApplicantID, a.ApplicantNumber, CONCAT(a.FirstName,' ',ISNULL(a.MiddleInitial+' ',''),a.LastName) FullName,
                         c.AccountName, c.Classification, c.LineOfBusiness, ISNULL(u.FullName, 'Unassigned') AssignedInterviewer,
                         a.CurrentStage, a.OverallStatus CleanStatus
                  FROM Applicants a
                  JOIN CallCenterAccounts c ON c.AccountID=a.AccountID
                  LEFT JOIN Users u ON u.UserID=a.AssignedInterviewerID
                  WHERE a.OverallStatus = 'Hired'
                    AND (@s='' OR a.ApplicantNumber LIKE @q OR a.FirstName LIKE @q OR a.LastName LIKE @q)
                  ORDER BY a.DateApplied DESC",
                DbHelper.P("@s", search.Text.Trim()),
                DbHelper.P("@q", "%" + search.Text.Trim() + "%")
            );

            if (g.Columns.Contains("ApplicantID"))
                g.Columns["ApplicantID"].Visible = false;
        }

        void View(object s, EventArgs e)
        {
            if (g.CurrentRow == null)
            {
                MessageBox.Show("Select a hired applicant.");
                return;
            }

            using (frmPipelineEvaluation f = new frmPipelineEvaluation(Convert.ToInt32(g.CurrentRow.Cells["ApplicantID"].Value)))
                f.ShowDialog();
        }

        private void ucHired_Load(object sender, EventArgs e)
        {

        }
    }
}
