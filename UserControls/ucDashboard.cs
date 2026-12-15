using System;
using System.Drawing;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Forms;
using CallCenterATS.Helpers;

namespace CallCenterATS.UserControls
{
    public partial class ucDashboard : UserControl
    {
        static readonly Color cardNormal = Color.White;
        static readonly Color cardHover = Color.FromArgb(241, 245, 249);

        readonly Panel[] cards;
        readonly Panel[] bars;
        readonly Label[] k;

        public ucDashboard()
        {
            InitializeComponent();
            GridHelper.EnableRowHover(dgvSummary);

            // NEW: modern styling + responsive layout
            ThemeManager.ApplyModern(this);
            ResponsiveLayout.Cards(this, dgvSummary, pnlCard1, pnlCard2, pnlCard3, pnlCard4);

            cards = new[] { pnlCard1, pnlCard2, pnlCard3, pnlCard4 };
            bars = new[] { pnlBar1, pnlBar2, pnlBar3, pnlBar4 };
            k = new[] { lblValue1, lblValue2, lblValue3, lblValue4 };
            Label[] titles = { lblCardTitle1, lblCardTitle2, lblCardTitle3, lblCardTitle4 };

            for (int i = 0; i < 4; i++)
            {
                int index = i;
                foreach (Control ctl in new Control[] { cards[i], bars[i], titles[i], k[i] })
                {
                    ctl.MouseEnter += (s, e) => SetHover(index, true);
                    ctl.MouseLeave += (s, e) =>
                    {
                        if (!cards[index].ClientRectangle.Contains(cards[index].PointToClient(Cursor.Position)))
                            SetHover(index, false);
                    };
                    ctl.Click += (s, e) => CardClick(index);
                }
            }

            LoadData();
        }

        void SetHover(int index, bool on)
        {
            cards[index].BackColor = on ? cardHover : cardNormal;
            bars[index].Height = on ? 7 : 5;
        }

        void CardClick(int index)
        {
            if (FindForm() is frmMain main)
                main.NavigateTo(index == 3 ? "Hired" : "Applicants");
        }

        void LoadData()
        {
            k[0].Text = DbHelper.Scalar("SELECT COUNT(*) FROM Applicants").ToString();
            k[1].Text = DbHelper.Scalar("SELECT COUNT(*) FROM Applicants WHERE CurrentStage='Initial Screening' AND OverallStatus='Pending'").ToString();
            k[2].Text = DbHelper.Scalar("SELECT COUNT(DISTINCT a.ApplicantID) FROM Applicants a JOIN PipelineEvaluations e ON e.ApplicantID=a.ApplicantID WHERE e.StageNumber IN(2,3,4) AND e.Status='Pending'").ToString();
            k[3].Text = DbHelper.Scalar("SELECT COUNT(*) FROM Applicants WHERE OverallStatus='Hired'").ToString();

            dgvSummary.DataSource = DbHelper.GetTable(@"
                SELECT c.AccountName, c.Classification,
                       COUNT(a.ApplicantID) TotalApplicants,
                       SUM(CASE WHEN a.OverallStatus='Hired' THEN 1 ELSE 0 END) TotalHired
                FROM CallCenterAccounts c
                LEFT JOIN Applicants a ON a.AccountID = c.AccountID
                GROUP BY c.AccountName, c.Classification");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}