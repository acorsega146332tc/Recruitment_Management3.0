using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CallCenterATS.Helpers;
using CallCenterATS.UserControls;

namespace CallCenterATS.Forms
{
    public partial class frmMain : Form
    {
        readonly List<Button> navButtons = new List<Button>();
        readonly Color navNormal = ThemeManager.Primary;
        readonly Color navActive = Color.FromArgb(52, 73, 94);
        Button activeButton;

        public frmMain()
        {
            InitializeComponent();

            btnReports.Visible = UserSession.Role != "Interviewer";
            btnAccounts.Visible = UserSession.IsAdmin;
            btnUsers.Visible = UserSession.IsAdmin;

            navButtons.AddRange(new[] { btnDashboard, btnApplicants, btnHired, btnReports, btnAccounts, btnUsers });

            SetActive(btnDashboard);
            ShowView(new ucDashboard());
        }

        void navButton_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            SetActive(b);

            switch (b.Text)
            {
                case "Dashboard": ShowView(new ucDashboard()); break;
                case "Applicants": ShowView(new ucApplicants()); break;
                case "Hired": ShowView(new ucHired()); break;
                case "Reports": ShowView(new ucReports()); break;
                case "Accounts": ShowView(new ucAccounts()); break;
                case "User Management": ShowView(new ucUsers()); break;
            }
        }

        void picLogo_Click(object sender, EventArgs e) => NavigateTo("Dashboard");

        void btnLogout_Click(object sender, EventArgs e) => Close();

        void SetActive(Button selected)
        {
            activeButton = selected;
            foreach (Button btn in navButtons)
                btn.BackColor = (btn == activeButton) ? navActive : navNormal;
        }

        public void NavigateTo(string tabName)
        {
            foreach (Button btn in navButtons)
            {
                if (btn.Visible && btn.Text == tabName)
                {
                    btn.PerformClick();
                    return;
                }
            }
        }

        void ShowView(UserControl u)
        {
            foreach (Control old in pnlContent.Controls) old.Dispose();
            pnlContent.Controls.Clear();
            u.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(u);
        }
    }
}
