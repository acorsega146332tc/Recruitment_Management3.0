using System.Drawing;
using System.Windows.Forms;

namespace CallCenterATS.Helpers
{
    public static class ThemeManager
    {
        public static readonly Color Primary = Color.FromArgb(25, 55, 95);
        public static readonly Color Secondary = Color.FromArgb(34, 139, 125);
        public static readonly Color Surface = Color.WhiteSmoke;
        public static void Panel(Panel p) { p.BackColor = Primary; }
        public static void Button(Button b, bool accent = false)
        {
            b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0;
            b.BackColor = accent ? Secondary : Primary; b.ForeColor = Color.White;
            b.Padding = new Padding(8); b.Cursor = Cursors.Hand;
        }
        public static void Grid(DataGridView g)
        {
            g.BackgroundColor = Color.White; g.BorderStyle = BorderStyle.None;
            g.EnableHeadersVisualStyles = false; g.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240,245,248);
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect; g.ReadOnly = true;
            g.AllowUserToAddRows = false;
        }
        public static Color StatusColor(string status)
        {
            switch (status) { case "Passed": case "Hired": return Color.SeaGreen;
                case "Failed": return Color.Firebrick; default: return Color.DarkGoldenrod; }
        }
        public static void StatusLabel(Label label, string status)
        { label.Text = status; label.BackColor = StatusColor(status); label.ForeColor = Color.White; }
    }
}
