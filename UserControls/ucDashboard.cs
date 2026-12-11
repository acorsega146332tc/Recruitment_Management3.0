using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Forms;
using CallCenterATS.Helpers;

namespace CallCenterATS.UserControls
{
    public class ucDashboard : UserControl
    {
        Label[] k = new Label[4];
        DataGridView g = new DataGridView();
        int hoveredRow = -1;

        public ucDashboard()
        {
            Dock = DockStyle.Fill;

            Controls.Add(new Label
            {
                Text = "Dashboard",
                Left = 20,
                Top = 15,
                AutoSize = true,
                Font = new Font("Segoe UI", 18, FontStyle.Bold)
            });

            string[] n = { "Total Applicants", "Pending Initial Screening", "Ongoing Interviews", "Hired Candidates" };
            Color[] accent = {
                ThemeManager.Primary,           // Dark Navy
                Color.FromArgb(245, 158, 11),   // Amber
                Color.FromArgb(37, 99, 235),    // Royal Blue
                Color.FromArgb(22, 163, 74)     // Emerald Green
            };

            Color cardNormal = Color.White;
            Color cardHover = Color.FromArgb(241, 245, 249);

            for (int i = 0; i < 4; i++)
            {
                int index = i;
                Panel c = new Panel
                {
                    Left = 20 + i * 245,
                    Top = 62,
                    Width = 225,
                    Height = 110,
                    BackColor = cardNormal,
                    BorderStyle = BorderStyle.FixedSingle,
                    Cursor = Cursors.Hand
                };
                Controls.Add(c);

                Panel topBar = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 5,
                    BackColor = accent[i],
                    Cursor = Cursors.Hand
                };
                c.Controls.Add(topBar);

                Label lblTitle = new Label
                {
                    Text = n[i],
                    Left = 14,
                    Top = 15,
                    AutoSize = true,
                    ForeColor = Color.FromArgb(71, 85, 105),
                    Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                c.Controls.Add(lblTitle);

                k[i] = new Label
                {
                    Text = "0",
                    Left = 14,
                    Top = 44,
                    AutoSize = true,
                    ForeColor = accent[i],
                    Font = new Font("Segoe UI", 26, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                c.Controls.Add(k[i]);

                EventHandler onEnter = (s, e) =>
                {
                    c.BackColor = cardHover;
                    topBar.Height = 7;
                };
                EventHandler onLeave = (s, e) =>
                {
                    if (!c.ClientRectangle.Contains(c.PointToClient(Cursor.Position)))
                    {
                        c.BackColor = cardNormal;
                        topBar.Height = 5;
                    }
                };
                EventHandler onCardClick = (s, e) =>
                {
                    if (FindForm() is frmMain main)
                    {
                        if (index == 3)
                            main.NavigateTo("Hired");
                        else
                            main.NavigateTo("Applicants");
                    }
                };

                c.MouseEnter += onEnter;
                c.MouseLeave += onLeave;
                c.Click += onCardClick;

                topBar.MouseEnter += onEnter;
                topBar.MouseLeave += onLeave;
                topBar.Click += onCardClick;

                lblTitle.MouseEnter += onEnter;
                lblTitle.MouseLeave += onLeave;
                lblTitle.Click += onCardClick;

                k[i].MouseEnter += onEnter;
                k[i].MouseLeave += onLeave;
                k[i].Click += onCardClick;
            }

            g.SetBounds(20, 192, ClientSize.Width - 40, ClientSize.Height - 212);
            g.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ThemeManager.Grid(g);
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            g.RowTemplate.Height = 32;
            g.ColumnHeadersHeight = 36;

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
                    g.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(219, 234, 254);
                    g.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = Color.FromArgb(29, 78, 216);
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

            LoadData();
        }

        void LoadData()
        {
            k[0].Text = DbHelper.Scalar("SELECT COUNT(*) FROM Applicants").ToString();
            k[1].Text = DbHelper.Scalar("SELECT COUNT(*) FROM Applicants WHERE CurrentStage='Initial Screening' AND OverallStatus='Pending'").ToString();
            k[2].Text = DbHelper.Scalar("SELECT COUNT(DISTINCT a.ApplicantID) FROM Applicants a JOIN PipelineEvaluations e ON e.ApplicantID=a.ApplicantID WHERE e.StageNumber IN(2,3,4) AND e.Status='Pending'").ToString();
            k[3].Text = DbHelper.Scalar("SELECT COUNT(*) FROM Applicants WHERE OverallStatus='Hired'").ToString();

            g.DataSource = DbHelper.GetTable(@"
                SELECT c.AccountName, c.Classification,
                       COUNT(a.ApplicantID) TotalApplicants,
                       SUM(CASE WHEN a.OverallStatus='Hired' THEN 1 ELSE 0 END) TotalHired
                FROM CallCenterAccounts c
                LEFT JOIN Applicants a ON a.AccountID = c.AccountID
                GROUP BY c.AccountName, c.Classification");
        }
    }
}
