using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CallCenterATS.Helpers
{
    public static class ThemeManager
    {
        // ---- Palette ----
        public static readonly Color Primary    = Color.FromArgb(25, 55, 95);
        public static readonly Color Secondary  = Color.FromArgb(34, 139, 125);
        public static readonly Color Surface    = Color.WhiteSmoke;
        public static readonly Color Page       = Color.FromArgb(241, 245, 249);
        public static readonly Color CardBorder = Color.FromArgb(226, 232, 240);
        public static readonly Color TextDark   = Color.FromArgb(30, 41, 59);
        public static readonly Color TextMuted  = Color.FromArgb(100, 116, 139);

        static readonly Font BoldFont   = new Font("Segoe UI", 10F, FontStyle.Bold);
        static readonly Font BodyFont   = new Font("Segoe UI", 10F);
        static readonly Font HeaderFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        static readonly Font ButtonFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        // ---- Original API (kept for compatibility) ----
        public static void Panel(Panel p) { p.BackColor = Primary; }
        public static void Button(Button b, bool accent = false) { StyleButton(b, accent ? Secondary : Primary); }
        public static void Grid(DataGridView g) { StyleGrid(g); }

        public static Color StatusColor(string status)
        {
            switch (status)
            {
                case "Passed":
                case "Hired": return Color.SeaGreen;
                case "Failed": return Color.Firebrick;
                default: return Color.DarkGoldenrod;
            }
        }

        public static void StatusLabel(Label label, string status)
        {
            label.Text = status;
            label.BackColor = StatusColor(status);
            label.ForeColor = Color.White;
            label.Font = ButtonFont;
        }

        // ---- One call to modernize a whole form / user control ----
        public static void ApplyModern(Control root)
        {
            if (root is Form || root is UserControl) root.BackColor = Page;
            Walk(root);
        }

        static void Walk(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c.GetType().Namespace != null && c.GetType().Namespace.StartsWith("CrystalDecisions")) continue;

                if (c is Button b) StyleButton(b, null);
                else if (c is DataGridView g) { StyleGrid(g); continue; }
                else if (c is TextBox t) { t.BorderStyle = BorderStyle.FixedSingle; }
                else if (c is ComboBox cb) { cb.FlatStyle = FlatStyle.Flat; }
                else if (c is Label l && l.Name == "lblTitle") { l.ForeColor = Primary; }

                if (c.HasChildren) Walk(c);
            }
        }

        // ---- Buttons: flat, rounded, hover/pressed states ----
        static void StyleButton(Button b, Color? forced)
        {
            if ((b.Tag as string) == "themed") return;
            b.Tag = "themed";

            // Designer-colored buttons have UseVisualStyleBackColor=false; plain ones keep true.
            bool custom = forced.HasValue || !b.UseVisualStyleBackColor;

            b.FlatStyle = FlatStyle.Flat;
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
            if (forced.HasValue)
            {
                b.BackColor = forced.Value;
                b.ForeColor = Color.White;
            }

            if (custom)
            {
                b.FlatAppearance.BorderSize = 0;
                if (b.FlatAppearance.MouseOverBackColor.IsEmpty) b.FlatAppearance.MouseOverBackColor = Darken(b.BackColor, 0.12f);
                if (b.FlatAppearance.MouseDownBackColor.IsEmpty) b.FlatAppearance.MouseDownBackColor = Darken(b.BackColor, 0.22f);
            }
            else
            {
                // neutral secondary button (Close, Cancel, Browse...)
                b.BackColor = Color.White;
                b.ForeColor = TextDark;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = CardBorder;
                b.FlatAppearance.MouseOverBackColor = Page;
                b.FlatAppearance.MouseDownBackColor = CardBorder;
            }

            b.Font = ButtonFont;
            b.SizeChanged += (s, e) => Round(b, 8);
            Round(b, 8);
        }

        static Color Darken(Color c, float f)
        {
            return Color.FromArgb(c.A, (int)(c.R * (1 - f)), (int)(c.G * (1 - f)), (int)(c.B * (1 - f)));
        }

        static void Round(Control c, int radius)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            int d = radius * 2;
            using (var p = new GraphicsPath())
            {
                p.AddArc(0, 0, d, d, 180, 90);
                p.AddArc(c.Width - d, 0, d, d, 270, 90);
                p.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
                p.AddArc(0, c.Height - d, d, d, 90, 90);
                p.CloseFigure();
                Region old = c.Region;
                c.Region = new Region(p);
                if (old != null) old.Dispose();
            }
        }

        // ---- Grids: clean rows, soft selection, readable headers, colored status ----
        static void StyleGrid(DataGridView g)
        {
            if ((g.Tag as string) == "themed") return;
            g.Tag = "themed";

            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = CardBorder;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 42;
            g.RowHeadersVisible = false;
            g.RowTemplate.Height = 38;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;

            var h = g.ColumnHeadersDefaultCellStyle;
            h.BackColor = Primary; h.ForeColor = Color.White; h.Font = HeaderFont;
            h.SelectionBackColor = Primary; h.SelectionForeColor = Color.White;
            h.Padding = new Padding(10, 0, 0, 0);
            h.Alignment = DataGridViewContentAlignment.MiddleLeft;

            var d = g.DefaultCellStyle;
            d.Font = BodyFont; d.ForeColor = TextDark; d.BackColor = Color.White;
            d.SelectionBackColor = Color.FromArgb(219, 234, 254); d.SelectionForeColor = TextDark;
            d.Padding = new Padding(10, 0, 10, 0);

            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            // "ApplicantNumber" -> "Applicant Number", "CleanStatus" -> "Status"
            g.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewColumn col in g.Columns)
                {
                    string n = string.IsNullOrEmpty(col.DataPropertyName) ? col.Name : col.DataPropertyName;
                    col.HeaderText = n == "CleanStatus" ? "Status" : Regex.Replace(n, "(?<=[a-z])(?=[A-Z])", " ");
                }
            };

            // Status text coloring (Pending / Passed / Failed / Hired)
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.Value == null || e.ColumnIndex < 0) return;
                string n = g.Columns[e.ColumnIndex].Name;
                if (n == "CleanStatus" || n == "OverallStatus")
                {
                    Color c = StatusColor(e.Value.ToString());
                    e.CellStyle.ForeColor = c;
                    e.CellStyle.SelectionForeColor = c;
                    e.CellStyle.Font = BoldFont;
                }
            };
        }
    }
}
