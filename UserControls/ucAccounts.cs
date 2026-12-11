using System;
using System.Drawing;
using System.Windows.Forms;
using CallCenterATS.DataAccess;
using CallCenterATS.Helpers;

namespace CallCenterATS.UserControls
{
    public class ucAccounts : UserControl
    {
        TextBox txtAccount = new TextBox();
        TextBox txtLob = new TextBox();
        ComboBox cmbClass = new ComboBox();
        CheckBox chkActive = new CheckBox();
        DataGridView g = new DataGridView();
        int id = 0;
        int hoveredRow = -1;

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

            // Row 1: Account Name + Classification + Save / New buttons
            Controls.Add(new Label
            {
                Text = "Account Name",
                Left = 20,
                Top = 67,
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            });
            txtAccount.Font = new Font("Segoe UI", 10.5f);
            txtAccount.SetBounds(160, 62, 360, 30);
            Controls.Add(txtAccount);

            cmbClass.Items.AddRange(new object[] { "Voice", "Non-Voice", "Blended" });
            cmbClass.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClass.SelectedIndex = 0;
            cmbClass.Font = new Font("Segoe UI", 10.5f);
            cmbClass.SetBounds(540, 62, 180, 30);
            Controls.Add(cmbClass);

            Button btnSave = new Button
            {
                Text = "Save",
                Left = 740,
                Top = 56,
                Width = 115,
                Height = 42,
                Cursor = Cursors.Hand
            };
            ThemeManager.Button(btnSave, true);
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnSave.Click += Save;
            Controls.Add(btnSave);

            Button btnNew = new Button
            {
                Text = "New",
                Left = 870,
                Top = 56,
                Width = 115,
                Height = 42,
                Cursor = Cursors.Hand
            };
            ThemeManager.Button(btnNew, false);
            btnNew.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnNew.BackColor = ThemeManager.Primary;
            btnNew.FlatAppearance.MouseOverBackColor = Color.FromArgb(44, 62, 80);
            btnNew.FlatAppearance.MouseDownBackColor = Color.FromArgb(52, 73, 94);
            btnNew.Click += (s, e) => ClearForm();
            Controls.Add(btnNew);

            // Row 2: Line of Business + Active CheckBox
            Controls.Add(new Label
            {
                Text = "Line of Business",
                Left = 20,
                Top = 112,
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            });
            txtLob.Font = new Font("Segoe UI", 10.5f);
            txtLob.SetBounds(160, 107, 360, 30);
            Controls.Add(txtLob);

            chkActive.Text = "Active";
            chkActive.Checked = true;
            chkActive.AutoSize = true;
            chkActive.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            chkActive.Cursor = Cursors.Hand;
            chkActive.SetBounds(540, 111, 100, 28);
            Controls.Add(chkActive);

            // Full-width DataGridView with consistent hover & font styling
            g.SetBounds(20, 160, ClientSize.Width - 40, ClientSize.Height - 180);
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
                if (g.CurrentRow != null && g.CurrentRow.Cells["AccountID"].Value != null)
                {
                    id = Convert.ToInt32(g.CurrentRow.Cells["AccountID"].Value);
                    txtAccount.Text = g.CurrentRow.Cells["AccountName"].Value?.ToString() ?? "";
                    cmbClass.SelectedItem = g.CurrentRow.Cells["Classification"].Value?.ToString();
                    txtLob.Text = g.CurrentRow.Cells["LineOfBusiness"].Value?.ToString() ?? "";
                    chkActive.Checked = g.CurrentRow.Cells["IsActive"].Value != DBNull.Value &&
                                        Convert.ToBoolean(g.CurrentRow.Cells["IsActive"].Value);
                }
            };

            Controls.Add(g);

            LoadRows();
        }

        void LoadRows()
        {
            g.DataSource = DbHelper.GetTable(
                "SELECT AccountID, AccountName, Classification, LineOfBusiness, IsActive FROM CallCenterAccounts ORDER BY AccountID");

            if (g.Columns.Contains("AccountID"))
                g.Columns["AccountID"].Visible = false;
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

        void Save(object s, EventArgs e)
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
                        DbHelper.P("@a", chkActive.Checked ? 1 : 0)
                    );
                }
                else
                {
                    DbHelper.Execute(
                        "UPDATE CallCenterAccounts SET AccountName=@n, Classification=@c, LineOfBusiness=@l, IsActive=@a WHERE AccountID=@id",
                        DbHelper.P("@n", txtAccount.Text.Trim()),
                        DbHelper.P("@c", cmbClass.Text),
                        DbHelper.P("@l", txtLob.Text.Trim()),
                        DbHelper.P("@a", chkActive.Checked ? 1 : 0),
                        DbHelper.P("@id", id)
                    );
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
    }
}
