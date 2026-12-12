using System;
using System.Data;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Helpers;

namespace CallCenterATS.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnTogglePass_Click(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !txtPass.UseSystemPasswordChar;
            btnTogglePass.Text = txtPass.UseSystemPasswordChar ? "Show" : "Hide";
            txtPass.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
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
            btnTogglePass.Text = "Show";
            Show();
        }
    }
}
