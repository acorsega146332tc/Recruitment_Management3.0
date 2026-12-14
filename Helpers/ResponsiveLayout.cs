using System;
using System.Linq;
using System.Windows.Forms;

namespace CallCenterATS.Helpers
{
    public static class ResponsiveLayout
    {
        const int Margin = 20, GapX = 16, GapY = 10, GapIn = 8;

        /// <summary>
        /// Toolbar that wraps. Each group (label + input, or a button) stays together.
        /// Invisible controls are skipped. 'fill' is stretched to use the remaining space.
        /// </summary>
        public static void Attach(Control host, Control fill, params Control[][] groups)
        {
            int startY = Math.Max(56, groups.SelectMany(g => g).Where(c => c.Visible).Min(c => c.Top));
            fill.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            EventHandler layout = (s, e) =>
            {
                int x = Margin, y = startY, rowH = 0;
                int maxX = host.ClientSize.Width - Margin;

                foreach (Control[] g in groups)
                {
                    Control[] vis = g.Where(c => c.Visible).ToArray();
                    if (vis.Length == 0) continue;

                    int w = vis.Sum(c => c.Width) + GapIn * (vis.Length - 1);
                    int h = vis.Max(c => c.Height);

                    if (x > Margin && x + w > maxX) { y += rowH + GapY; x = Margin; rowH = 0; }

                    int cx = x;
                    foreach (Control c in vis)
                    {
                        c.Left = cx;
                        c.Top = y + (h - c.Height) / 2;
                        cx += c.Width + GapIn;
                    }
                    x += w + GapX;
                    rowH = Math.Max(rowH, h);
                }

                int top = y + rowH + GapY + 4;
                fill.SetBounds(Margin, top,
                    Math.Max(200, host.ClientSize.Width - 2 * Margin),
                    Math.Max(120, host.ClientSize.Height - top - Margin));
            };

            host.Resize += layout;
            layout(null, EventArgs.Empty);
        }

        /// <summary>Dashboard KPI cards: 4 across on wide screens, 2x2 on medium, stacked on narrow.</summary>
        public static void Cards(Control host, Control fill, params Control[] cards)
        {
            int top = cards[0].Top, cardH = cards[0].Height;
            fill.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            EventHandler layout = (s, e) =>
            {
                int avail = host.ClientSize.Width - 2 * Margin;
                int perRow = avail >= 4 * 200 + 3 * 20 ? 4 : (avail >= 2 * 200 + 20 ? 2 : 1);
                perRow = Math.Min(perRow, cards.Length);
                int w = (avail - (perRow - 1) * 20) / perRow;

                for (int i = 0; i < cards.Length; i++)
                    cards[i].SetBounds(Margin + (i % perRow) * (w + 20), top + (i / perRow) * (cardH + 20), w, cardH);

                int rows = (int)Math.Ceiling(cards.Length / (double)perRow);
                int bottom = top + rows * cardH + (rows - 1) * 20;
                int gridTop = bottom + 24;
                fill.SetBounds(Margin, gridTop,
                    Math.Max(200, host.ClientSize.Width - 2 * Margin),
                    Math.Max(120, host.ClientSize.Height - gridTop - Margin));
            };

            host.Resize += layout;
            layout(null, EventArgs.Empty);
        }

        /// <summary>Makes a fixed-layout dialog resize sensibly (inputs stretch, action buttons stick to the edge).</summary>
        public static void AnchorForm(Form f)
        {
            f.MinimumSize = f.Size;
            foreach (Control c in f.Controls)
            {
                AnchorStyles a = AnchorStyles.Top | AnchorStyles.Left;
                bool rightHalf = c.Left + c.Width / 2 > f.ClientSize.Width / 2;
                bool bottomArea = c.Top > f.ClientSize.Height * 0.75;

                if (c is Button)
                {
                    if (rightHalf) a = (bottomArea ? AnchorStyles.Bottom : AnchorStyles.Top) | AnchorStyles.Right;
                    else if (bottomArea) a = AnchorStyles.Bottom | AnchorStyles.Left;
                }
                else if (c is TextBox tb && (tb.Multiline || tb.Width >= 280))
                    a = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                else if (c is ComboBox && c.Width >= 280)
                    a = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                else if (c is Label && c.Width >= 500)
                    a = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                c.Anchor = a;
            }
        }
    }
}
