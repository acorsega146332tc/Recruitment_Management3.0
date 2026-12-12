using System.Drawing;
using System.Windows.Forms;

namespace CallCenterATS.Helpers
{
    public static class GridHelper
    {
        // Row hover highlight shared by every DataGridView (replaces the copy/pasted handlers).
        public static void EnableRowHover(DataGridView g)
        {
            int hoveredRow = -1;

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
                if (e.RowIndex < 0) return;
                DataGridViewRow row = g.Rows[e.RowIndex];
                if (e.RowIndex == hoveredRow)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(219, 234, 254);
                    row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(29, 78, 216);
                }
                else
                {
                    row.DefaultCellStyle.BackColor = (e.RowIndex % 2 == 1) ? Color.FromArgb(248, 250, 252) : Color.White;
                    row.DefaultCellStyle.SelectionBackColor = g.DefaultCellStyle.SelectionBackColor;
                }
            };
        }
    }
}
