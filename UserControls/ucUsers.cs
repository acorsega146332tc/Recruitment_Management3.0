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
        int hoveredRow = -1;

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

            Add("Username", user, 62);
            Add("Full Name", name, 102);
            Add("Password", pass, 142);
            pass.UseSystemPasswordChar = true;

            Controls.Add(new Label
            {
                Text = "Role",
                Left = 560,
                Top = 67,
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            });

            role.Items.AddRange(new object[] { "Admin", "Recruitment Manager", "Interviewer" });
            role.DropDownStyle = ComboBoxStyle.DropDownList;
            role.SelectedIndex = 2;
            role.Font = new Font("Segoe UI", 10.5f);
            role.SetBounds(610, 62, 195, 30);
            Controls.Add(role);

            Button create = new Button
            {
                Text = "Create User",
                Left = 825,
                Top = 56,
                Width = 155,
                Height = 42,
                Cursor = Cursors.Hand
            };
            ThemeManager.Button(create, true);
            create.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            create.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            create.Click += Create;
            Controls.Add(create);

            Button toggle = new Button
            {
                Text = "Toggle Active",
                Left = 825,
                Top = 106,
                Width = 155,
                Height = 42,
                Cursor = Cursors.Hand
            };
            ThemeManager.Button(toggle, false);
            toggle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            toggle.BackColor = ThemeManager.Primary;
            toggle.FlatAppearance.MouseOverBackColor = Color.FromArgb(44, 62, 80);
            toggle.FlatAppearance.MouseDownBackColor = Color.FromArgb(52, 73, 94);
            toggle.Click += Toggle;
            Controls.Add(toggle);

            g.SetBounds(20, 195, ClientSize.Width - 40, ClientSize.Height - 215);
            g.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ThemeManager.Grid(g);
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            g.RowTemplate.Height = 32;
            g.ColumnHeadersHeight = 36;

            g.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex != hoveredRow)
                {
                    int prev = hoveredRow;
                    hoveredRow = e.RowIndex;
                    if (prev >= 0 && prev < g.Rows.Count) g.InvalidateRow(prev);
                    g.InvalidateRow(hoveredRow);
                }
            };
            g.MouseLeave += (s, e) =>
            {
                if (hoveredRow >= 0 && hoveredRow < g.Rows.Count)
                {
                    int prev = hoveredRow;
                    hoveredRow = -1;
                    g.InvalidateRow(prev);
                }
            };
            g.RowPrePaint += (s, e) =>
            {
                if (e.RowIndex == hoveredRow && e.RowIndex >= 0)
                {
                    g.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(219, 234, 254);
                    g.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = Color.FromArgb(29, 78, 216);
                }
                else if (e.RowIndex >= 0)
                {
                    g.Rows[e.RowIndex].DefaultCellStyle.BackColor = (e.RowIndex % 2 == 1)
                        ? Color.FromArgb(248, 250, 252)
                        : Color.White;
                    g.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = g.DefaultCellStyle.SelectionBackColor;
                }
            };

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
            Controls.Add(new Label
            {
                Text = t,
                Left = 20,
                Top = y + 5,
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            });
            b.Font = new Font("Segoe UI", 10.5f);
            b.SetBounds(140, y, 390, 30);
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
