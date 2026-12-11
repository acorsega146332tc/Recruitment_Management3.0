using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Helpers;

namespace CallCenterATS.Forms
{
    public class frmLogin : Form
    {
        TextBox txtUser = new TextBox();
        TextBox txtPass = new TextBox();

        public frmLogin()
        {
            Text = "Call Center ATS Login";
            Width = 520;
            Height = 385;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(241, 245, 249);

            // Top Dark Navy Banner with Logo (matches frmMain navbar)
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                BackColor = ThemeManager.Primary
            };
            Controls.Add(header);

            PictureBox logo = new PictureBox
            {
                Image = Properties.Resources.AppLogo,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Left = 35,
                Top = 15,
                Width = 52,
                Height = 52
            };
            header.Controls.Add(logo);

            header.Controls.Add(new Label
            {
                Text = "CALL CENTER RECRUITMENT ATS",
                Left = 100,
                Top = 27,
                AutoSize = true,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White
            });

            // Username
            Controls.Add(new Label
            {
                Text = "Username",
                Left = 65,
                Top = 122,
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            });
            txtUser.Font = new Font("Segoe UI", 10.5f);
            txtUser.SetBounds(175, 118, 260, 30);
            Controls.Add(txtUser);

            // Password + Show/Hide Toggle
            Controls.Add(new Label
            {
                Text = "Password",
                Left = 65,
                Top = 177,
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            });
            txtPass.Font = new Font("Segoe UI", 10.5f);
            txtPass.UseSystemPasswordChar = true;
            txtPass.SetBounds(175, 173, 190, 30);
            Controls.Add(txtPass);

            Button btnTogglePass = new Button
            {
                Text = "Show",
                Left = 371,
                Top = 172,
                Width = 64,
                Height = 31,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTogglePass.FlatAppearance.BorderSize = 1;
            btnTogglePass.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnTogglePass.Click += (s, e) =>
            {
                txtPass.UseSystemPasswordChar = !txtPass.UseSystemPasswordChar;
                btnTogglePass.Text = txtPass.UseSystemPasswordChar ? "Show" : "Hide";
                txtPass.Focus();
            };
            Controls.Add(btnTogglePass);

            // Login Button
            Button btnLogin = new Button
            {
                Text = "Login",
                Left = 175,
                Top = 235,
                Width = 260,
                Height = 44,
                Cursor = Cursors.Hand
            };
            ThemeManager.Button(btnLogin, true);
            btnLogin.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnLogin.Click += Login;
            Controls.Add(btnLogin);

            AcceptButton = btnLogin;
        }

        void Login(object s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("Enter username and password.");
                return;
            }

            DataTable dt = DbHelper.GetTable(
                "SELECT UserID, FullName, Role FROM Users WHERE Username=@u AND PasswordHash=@p AND IsActive=1",
                DbHelper.P("@u", txtUser.Text.Trim()),
                DbHelper.P("@p", PasswordHasher.Hash(txtPass.Text))
            );

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Invalid username or password, or account is inactive.");
                return;
            }

            UserSession.UserID = Convert.ToInt32(dt.Rows[0]["UserID"]);
            UserSession.FullName = dt.Rows[0]["FullName"].ToString();
            UserSession.Role = dt.Rows[0]["Role"].ToString();

            Hide();
            using (frmMain main = new frmMain())
                main.ShowDialog();
            txtPass.Clear();
            txtPass.UseSystemPasswordChar = true;
            Show();
        }
    }
}
