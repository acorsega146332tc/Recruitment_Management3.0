using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CallCenterATS.Helpers;
using CallCenterATS.UserControls;

namespace CallCenterATS.Forms
{
    public class frmMain : Form
    {
        Panel top = new Panel(), content = new Panel();
        List<Button> navButtons = new List<Button>();
        Button activeButton = null;

        Color navNormal = ThemeManager.Primary;
        Color navHover = Color.FromArgb(44, 62, 80);
        Color navActive = Color.FromArgb(52, 73, 94);
        Color logoutHover = Color.FromArgb(185, 28, 28);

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

            PictureBox logo = new PictureBox
            {
                Image = Properties.Resources.AppLogo,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Left = 15,
                Top = 14,
                Width = 44,
                Height = 44,
                Cursor = Cursors.Hand
            };
            logo.Click += (s, e) => NavigateTo("Dashboard");
            top.Controls.Add(logo);

            top.Controls.Add(new Label
            {
                Text = "CALL CENTER ATS",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Left = 68,
                Top = 22,
                AutoSize = true
            });

            Nav("Dashboard", 275, () => Show(new ucDashboard()), true);
            Nav("Applicants", 395, () => Show(new ucApplicants()));
            Nav("Hired", 515, () => Show(new ucHired()));

            if (UserSession.Role != "Interviewer")
                Nav("Reports", 625, () => Show(new ucReports()));

            if (UserSession.IsAdmin)
            {
                Nav("Accounts", 735, () => Show(new ucAccounts()));
                Nav("User Management", 855, () => Show(new ucUsers()));
            }

            Button logout = new Button
            {
                Text = "Logout",
                Left = top.ClientSize.Width - 115,
                Top = 15,
                Width = 95,
                Height = 42,
                Cursor = Cursors.Hand
            };
            ThemeManager.Button(logout, false);
            logout.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            logout.BackColor = navNormal;
            logout.FlatAppearance.MouseOverBackColor = logoutHover;
            logout.FlatAppearance.MouseDownBackColor = Color.FromArgb(153, 27, 27);
            logout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            logout.Click += (s, e) => Close();
            top.Controls.Add(logout);

            Show(new ucDashboard());
        }

        void Nav(string t, int x, Action a, bool isDefault = false)
        {
            Button b = new Button
            {
                Text = t,
                Left = x,
                Top = 15,
                Width = Math.Max(110, t.Length * 11 + 20),
                Height = 42,
                Cursor = Cursors.Hand
            };
            ThemeManager.Button(b, false);
            b.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            b.BackColor = navNormal;
            b.FlatAppearance.MouseOverBackColor = navHover;
            b.FlatAppearance.MouseDownBackColor = navActive;

            b.Click += (s, e) =>
            {
                SetActive(b);
                a();
            };

            navButtons.Add(b);
            if (isDefault) SetActive(b);
            top.Controls.Add(b);
        }

        void SetActive(Button selected)
        {
            activeButton = selected;
            foreach (Button btn in navButtons)
            {
                btn.BackColor = (btn == activeButton) ? navActive : navNormal;
            }
        }

        public void NavigateTo(string tabName)
        {
            foreach (Button btn in navButtons)
            {
                if (btn.Text == tabName)
                {
                    btn.PerformClick();
                    return;
                }
            }
        }

        void Show(UserControl u)
        {
            content.Controls.Clear();
            u.Dock = DockStyle.Fill;
            content.Controls.Add(u);
        }
    }
}
