using System;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Helpers;

namespace CallCenterATS.UserControls
{
    public partial class ucAccounts : UserControl
    {
        int id = 0;

        public ucAccounts()
        {
            InitializeComponent();
            GridHelper.EnableRowHover(dgvAccounts);
            cmbClass.SelectedIndex = 0;
            LoadRows();
        }

        void dgvAccounts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAccounts.CurrentRow != null && dgvAccounts.CurrentRow.Cells["AccountID"].Value != null)
            {
                DataGridViewRow r = dgvAccounts.CurrentRow;
                id = Convert.ToInt32(r.Cells["AccountID"].Value);
                txtAccount.Text = r.Cells["AccountName"].Value?.ToString() ?? "";
                cmbClass.SelectedItem = r.Cells["Classification"].Value?.ToString();
                txtLob.Text = r.Cells["LineOfBusiness"].Value?.ToString() ?? "";
                chkActive.Checked = r.Cells["IsActive"].Value != DBNull.Value && Convert.ToBoolean(r.Cells["IsActive"].Value);
            }
        }

        void LoadRows()
        {
            dgvAccounts.DataSource = DbHelper.GetTable(
                "SELECT AccountID, AccountName, Classification, LineOfBusiness, IsActive FROM CallCenterAccounts ORDER BY AccountID");

            if (dgvAccounts.Columns.Contains("AccountID"))
                dgvAccounts.Columns["AccountID"].Visible = false;
        }

        void ClearForm()
        {
            id = 0;
            txtAccount.Clear();
            txtLob.Clear();
            cmbClass.SelectedIndex = 0;
            chkActive.Checked = true;
            txtAccount.Focus();
        }

        void btnNew_Click(object sender, EventArgs e) => ClearForm();

        void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAccount.Text) || string.IsNullOrWhiteSpace(txtLob.Text))
            {
                MessageBox.Show("Enter Account Name and Line of Business.");
                return;
            }

            try
            {
                if (id == 0)
                {
                    DbHelper.Execute(
                        "INSERT INTO CallCenterAccounts (AccountName, Classification, LineOfBusiness, IsActive) VALUES (@n, @c, @l, @a)",
                        DbHelper.P("@n", txtAccount.Text.Trim()),
                        DbHelper.P("@c", cmbClass.Text),
                        DbHelper.P("@l", txtLob.Text.Trim()),
                        DbHelper.P("@a", chkActive.Checked ? 1 : 0));
                }
                else
                {
                    DbHelper.Execute(
                        "UPDATE CallCenterAccounts SET AccountName=@n, Classification=@c, LineOfBusiness=@l, IsActive=@a WHERE AccountID=@id",
                        DbHelper.P("@n", txtAccount.Text.Trim()),
                        DbHelper.P("@c", cmbClass.Text),
                        DbHelper.P("@l", txtLob.Text.Trim()),
                        DbHelper.P("@a", chkActive.Checked ? 1 : 0),
                        DbHelper.P("@id", id));
                }

                LoadRows();
                ClearForm();
                MessageBox.Show("Account saved.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ucAccounts_Load(object sender, EventArgs e)
        {

        }
    }
}
