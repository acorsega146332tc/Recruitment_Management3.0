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

        void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" || txtFullName.Text.Trim() == "" || txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Enter username, full name, and password (minimum 6 characters).");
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
    }
}
