using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Helpers;

namespace CallCenterATS.UserControls
{
    public class ucAccounts : UserControl
    {
        DataGridView g = new DataGridView();
        TextBox name = new TextBox(), lob = new TextBox();
        ComboBox cls = new ComboBox();
        CheckBox active = new CheckBox();
        int id = 0;

        public ucAccounts()
        {
            Dock = DockStyle.Fill;

            Controls.Add(new Label
            {
                Text = "Call Center Accounts",
                Left = 20,
                Top = 15,
                AutoSize = true,
                Font = new Font("Segoe UI", 18, FontStyle.Bold)
            });

            Add("Account Name", name, 60);
            Add("Line of Business", lob, 100);

            cls.Items.AddRange(new object[] { "Voice", "Non-Voice" });
            cls.DropDownStyle = ComboBoxStyle.DropDownList;
            cls.SetBounds(560, 60, 140, 27);
            Controls.Add(cls);

            active.Text = "Active";
            active.Checked = true;
            active.SetBounds(560, 100, 90, 27);
            Controls.Add(active);

            Button save = new Button
            {
                Text = "Save",
                Left = 720,
                Top = 55,
                Width = 95,
                Height = 38
            };
            ThemeManager.Button(save, true);
            save.Click += Save;
            Controls.Add(save);

            Button clear = new Button
            {
                Text = "New",
                Left = 825,
                Top = 55,
                Width = 90,
                Height = 38
            };
            ThemeManager.Button(clear, false);
            clear.Click += (s, e) => Clear();
            Controls.Add(clear);

            g.SetBounds(20, 150, ClientSize.Width - 40, ClientSize.Height - 170);
            g.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ThemeManager.Grid(g);
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.SelectionChanged += Pick;
            Controls.Add(g);

            LoadRows();
        }

        void Add(string t, TextBox b, int y)
        {
            Controls.Add(new Label { Text = t, Left = 20, Top = y + 5, AutoSize = true });
            b.SetBounds(145, y, 390, 27);
            Controls.Add(b);
        }

        void LoadRows()
        {
            g.DataSource = DbHelper.GetTable("SELECT AccountID,AccountName,Classification,LineOfBusiness,IsActive FROM CallCenterAccounts");
        }

        void Pick(object s, EventArgs e)
        {
            if (g.CurrentRow == null || g.CurrentRow.Cells["AccountID"].Value == null) return;
            id = Convert.ToInt32(g.CurrentRow.Cells["AccountID"].Value);
            name.Text = g.CurrentRow.Cells["AccountName"].Value.ToString();
            cls.Text = g.CurrentRow.Cells["Classification"].Value.ToString();
            lob.Text = g.CurrentRow.Cells["LineOfBusiness"].Value.ToString();
            active.Checked = Convert.ToBoolean(g.CurrentRow.Cells["IsActive"].Value);
        }

        void Clear()
        {
            id = 0;
            name.Clear();
            lob.Clear();
            cls.SelectedIndex = -1;
            active.Checked = true;
        }

        void Save(object s, EventArgs e)
        {
            if (name.Text.Trim() == "" || lob.Text.Trim() == "" || cls.Text == "")
            {
                MessageBox.Show("Complete fields.");
                return;
            }

            if (id == 0)
                DbHelper.Execute(
                    "INSERT CallCenterAccounts(AccountName,Classification,LineOfBusiness,IsActive) VALUES(@n,@c,@l,@a)",
                    DbHelper.P("@n", name.Text.Trim()),
                    DbHelper.P("@c", cls.Text),
                    DbHelper.P("@l", lob.Text.Trim()),
                    DbHelper.P("@a", active.Checked)
                );
            else
                DbHelper.Execute(
                    "UPDATE CallCenterAccounts SET AccountName=@n,Classification=@c,LineOfBusiness=@l,IsActive=@a WHERE AccountID=@id",
                    DbHelper.P("@n", name.Text.Trim()),
                    DbHelper.P("@c", cls.Text),
                    DbHelper.P("@l", lob.Text.Trim()),
                    DbHelper.P("@a", active.Checked),
                    DbHelper.P("@id", id)
                );

            LoadRows();
            Clear();
            MessageBox.Show("Account saved.");
        }
    }
}
