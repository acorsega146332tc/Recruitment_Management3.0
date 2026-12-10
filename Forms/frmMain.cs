using System;
using System.Drawing;
using System.Windows.Forms;
using CallCenterATS.Helpers;
using CallCenterATS.UserControls;

namespace CallCenterATS.Forms
{
    public class frmMain : Form
    {
        Panel top = new Panel(), content = new Panel();

        public frmMain()
        {
            Text = "Call Center Recruitment & Applicant Tracking System";
            WindowState = FormWindowState.Maximized;

            content.Dock = DockStyle.Fill;
            Controls.Add(content);

            top.Dock = DockStyle.Top;
            top.Height = 72;
            top.BackColor = ThemeManager.Primary;
            Controls.Add(top);

            top.Controls.Add(new Label
            {
                Text = "CALL CENTER ATS",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Left = 15,
                Top = 20,
                AutoSize = true
            });

            Nav("Dashboard", 220, () => Show(new ucDashboard()));
            Nav("Applicants", 330, () => Show(new ucApplicants()));
            Nav("Hired", 440, () => Show(new ucHired()));

            if (UserSession.Role != "Interviewer")
                Nav("Reports", 550, () => Show(new ucReports()));

            if (UserSession.IsAdmin)
            {
                Nav("Accounts", 660, () => Show(new ucAccounts()));
                Nav("User Management", 770, () => Show(new ucUsers()));
            }

            Button logout = new Button
            {
                Text = "Logout",
                Left = top.ClientSize.Width - 110,
                Top = 18,
                Width = 90,
                Height = 35
            };
            ThemeManager.Button(logout, false);
            logout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            logout.Click += (s, e) => Close();
            top.Controls.Add(logout);

            Show(new ucDashboard());
        }

        void Nav(string t, int x, Action a)
        {
            Button b = new Button
            {
                Text = t,
                Left = x,
                Top = 18,
                Width = Math.Max(105, t.Length * 10),
                Height = 35
            };
            ThemeManager.Button(b, false);
            b.Click += (s, e) => a();
            top.Controls.Add(b);
        }

        void Show(UserControl u)
        {
            content.Controls.Clear();
            u.Dock = DockStyle.Fill;
            content.Controls.Add(u);
        }
    }
}
