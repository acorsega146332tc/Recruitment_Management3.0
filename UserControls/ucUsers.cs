using System;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Helpers;

namespace CallCenterATS.UserControls
{
    public partial class ucUsers : UserControl
    {
        int id = 0;

        public ucUsers()
        {
            InitializeComponent();
            GridHelper.EnableRowHover(dgvUsers);
            LoadRows();
        }

        void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null && dgvUsers.CurrentRow.Cells["UserID"].Value != null)
                id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
        }

        void LoadRows()
        {
            dgvUsers.DataSource = DbHelper.GetTable("SELECT UserID,Username,FullName,Role,IsActive,CreatedDate FROM Users ORDER BY FullName");
        }

        void btnShowPass_Click(object sender, EventArgs e)
        {
            bool hide = !txtPassword.UseSystemPasswordChar;   // currently visible -> hide
            txtPassword.UseSystemPasswordChar = hide;
            txtConfirm.UseSystemPasswordChar = hide;
            btnShowPass.Text = hide ? "Show" : "Hide";
        }

        void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" || txtFullName.Text.Trim() == "")
            {
                MessageBox.Show("Enter username and full name.");
                return;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters.");
                txtPassword.Focus();
                return;
            }

            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("Passwords do not match.", "Confirm Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirm.Clear();
                txtConfirm.Focus();
                return;
            }

            try
            {
                DbHelper.Execute(
                    "INSERT Users(Username,PasswordHash,FullName,Role,IsActive) VALUES(@u,@p,@n,@r,1)",
                    DbHelper.P("@u", txtUsername.Text.Trim()),
                    DbHelper.P("@p", PasswordHasher.Hash(txtPassword.Text)),
                    DbHelper.P("@n", txtFullName.Text.Trim()),
                    DbHelper.P("@r", cmbRole.Text));

                LoadRows();
                txtUsername.Clear();
                txtFullName.Clear();
                txtPassword.Clear();
                txtConfirm.Clear();

                // reset the show/hide state
                txtPassword.UseSystemPasswordChar = true;
                txtConfirm.UseSystemPasswordChar = true;
                btnShowPass.Text = "Show";

                MessageBox.Show("User created.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void btnToggle_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                MessageBox.Show("Select a user.");
                return;
            }

            DbHelper.Execute("UPDATE Users SET IsActive=1-IsActive WHERE UserID=@id", DbHelper.P("@id", id));
            LoadRows();
        }

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
