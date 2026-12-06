using System;
using System.Drawing;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Helpers;

namespace CallCenterATS.UserControls
{
    public class ucUsers : UserControl
    {
        DataGridView g = new DataGridView();
        TextBox user = new TextBox(), name = new TextBox(), pass = new TextBox();
        ComboBox role = new ComboBox();
        int id = 0;

        public ucUsers()
        {
            Dock = DockStyle.Fill;

            Controls.Add(new Label
            {
                Text = "User Management",
                Left = 20,
                Top = 15,
                AutoSize = true,
                Font = new Font("Segoe UI", 18, FontStyle.Bold)
            });

            Add("Username", user, 60);
            Add("Full Name", name, 100);
            Add("Password", pass, 140);
            pass.UseSystemPasswordChar = true;

            role.Items.AddRange(new object[] { "Admin", "Recruitment Manager", "Interviewer" });
            role.DropDownStyle = ComboBoxStyle.DropDownList;
            role.SelectedIndex = 2;
            role.SetBounds(560, 60, 190, 27);
            Controls.Add(role);

            Button create = new Button
            {
                Text = "Create User",
                Left = 770,
                Top = 55,
                Width = 135,
                Height = 38
            };
            ThemeManager.Button(create, true);
            create.Click += Create;
            Controls.Add(create);

            Button toggle = new Button
            {
                Text = "Toggle Active",
                Left = 770,
                Top = 102,
                Width = 135,
                Height = 38
            };
            ThemeManager.Button(toggle, false);
            toggle.Click += Toggle;
            Controls.Add(toggle);

            g.SetBounds(20, 190, ClientSize.Width - 40, ClientSize.Height - 210);
            g.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ThemeManager.Grid(g);
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.SelectionChanged += (s, e) =>
            {
                if (g.CurrentRow != null && g.CurrentRow.Cells["UserID"].Value != null)
                    id = Convert.ToInt32(g.CurrentRow.Cells["UserID"].Value);
            };
            Controls.Add(g);

            LoadRows();
        }

        void Add(string t, TextBox b, int y)
        {
            Controls.Add(new Label { Text = t, Left = 20, Top = y + 5, AutoSize = true });
            b.SetBounds(140, y, 390, 27);
            Controls.Add(b);
        }

        void LoadRows()
        {
            g.DataSource = DbHelper.GetTable("SELECT UserID,Username,FullName,Role,IsActive,CreatedDate FROM Users ORDER BY FullName");
        }

        void Create(object s, EventArgs e)
        {
            if (user.Text.Trim() == "" || name.Text.Trim() == "" || pass.Text.Length < 6)
            {
                MessageBox.Show("Enter username, full name, and password (minimum 6 characters).");
                return;
            }

            try
            {
                DbHelper.Execute(
                    "INSERT Users(Username,PasswordHash,FullName,Role,IsActive) VALUES(@u,@p,@n,@r,1)",
                    DbHelper.P("@u", user.Text.Trim()),
                    DbHelper.P("@p", PasswordHasher.Hash(pass.Text)),
                    DbHelper.P("@n", name.Text.Trim()),
                    DbHelper.P("@r", role.Text)
                );
                LoadRows();
                user.Clear();
                name.Clear();
                pass.Clear();
                MessageBox.Show("User created.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void Toggle(object s, EventArgs e)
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
