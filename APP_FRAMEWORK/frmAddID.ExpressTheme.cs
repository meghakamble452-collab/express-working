using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace APP_FRAMEWORK;

public partial class frmAddID
{
    private bool exShell;
    private Label exHistTitle;
    private bool exCloseHot;
    private bool exCloseDown;
    private ExpressCloseSticker closeSticker;

    // ---- DPI: the manifest is system-DPI aware, so this popup scales itself.
    // ONE factor for the whole window (k = system DPI / 96, never below 1); every
    // hard-coded pixel value of the shell goes through ExPx(). At 100% ExPx(v) == v.
    // (Control.DeviceDpi stays 96 on .NET Framework without per-monitor settings in
    // app.config, so the system DPI is read from the screen DC - the same source the
    // IRCTC-ID tab uses for its own scale.)
    private float exK = 1f;

    private float ExDpiK()
    {
        float dpi = 96f;
        try { using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) dpi = g.DpiX; }
        catch { dpi = 96f; }
        return Math.Max(1f, dpi / 96f);
    }

    private int ExPx(float v)
    {
        return (int)Math.Round(v * exK);
    }

    private Font ExPxFont(string face, float px, FontStyle st)
    {
        return new Font(face, px * exK, st, GraphicsUnit.Pixel);
    }

    private static GraphicsPath ExPath(Rectangle r, int rad)
    {
        GraphicsPath p = new GraphicsPath();
        int d = rad * 2;
        if (d > r.Width) d = r.Width;
        if (d > r.Height) d = r.Height;
        if (d <= 2) { p.AddRectangle(r); return p; }
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    private static void ExRound(Control c, int rad)
    {
        if (c == null || c.Width < 2 || c.Height < 2) return;
        using (GraphicsPath p = ExPath(new Rectangle(0, 0, c.Width, c.Height), rad))
            c.Region = new Region(p);
    }

    internal void ApplyExpressTheme()
    {
        if (exShell) return;
        exShell = true;
        exK = ExDpiK();

        AutoScaleMode = AutoScaleMode.None;
        AutoSize = false;
        BackColor = Color.FromArgb(150, 186, 245);
        ForeColor = Color.FromArgb(18, 42, 74);
        MinimumSize = new Size(ExPx(900), ExPx(560));

        pnlHeader.AutoSize = false;
        pnlHeader.BorderStyle = BorderStyle.None;
        pnlHeader.BackColor = Color.Transparent;
        pnlHeader.Paint -= pnlHeader_Paint;
        pnlHeader.Paint += ExHeaderPaint;

        formName.AutoSize = false;
        formName.BackColor = Color.Transparent;
        formName.ForeColor = Color.White;
        formName.Font = ExPxFont("Segoe UI Semibold", 14f, FontStyle.Bold);
        formName.TextAlign = ContentAlignment.MiddleLeft;
        formName.Text = "EXPRESS   •   ADD IRCTC ID";

        btnClose.Image = null;
        btnClose.BackgroundImage = null;
        btnClose.BackColor = Color.Transparent;
        btnClose.Region = null;
        btnClose.Cursor = Cursors.Hand;
        btnClose.Paint -= ByteNovaClosePaint;
        btnClose.Paint -= ExClosePaint;
        btnClose.Paint += ExClosePaint;
        btnClose.MouseEnter += delegate { exCloseHot = true; btnClose.Invalidate(); };
        btnClose.MouseLeave += delegate { exCloseHot = false; exCloseDown = false; btnClose.Invalidate(); };
        btnClose.MouseDown += delegate { exCloseDown = true; btnClose.Invalidate(); };
        btnClose.MouseUp += delegate { exCloseDown = false; btnClose.Invalidate(); };

        // keep the button INSIDE the header bar so it sits on the header colour
        if (btnClose.Parent != pnlHeader) pnlHeader.Controls.Add(btnClose);

        // Close is shown as a "sticker" badge on the window's top-right corner (half outside the popup);
        // the ticket-history view uses this same window, so it gets the same sticker.
        // The in-header button is only hidden; the sticker raises its own Click (same handlers, same sender).
        btnClose.Visible = false;
        if (closeSticker == null)
            closeSticker = ExpressCloseSticker.Attach(this, delegate { if (!btnClose.IsDisposed) InvokeOnClick(btnClose, EventArgs.Empty); });

        PnlBase.AutoSize = false;
        PnlBase.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        PnlBase.Padding = new Padding(ExPx(6));
        PnlBase.BackColor = Color.FromArgb(233, 241, 252);
        PnlBase.Paint -= ByteNovaBasePaint;
        PnlBase.Paint += ExBasePaint;

        tabIrctcId.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabHistory.Dock = DockStyle.Fill;
        tabHistory.BackColor = Color.FromArgb(233, 241, 252);

        Resize += delegate { ExLayoutShell(); };
        ExStyleHistory();
        tabHistory.Resize += delegate { ExStyleHistory(); };
        ExLayoutShell();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        ApplyExpressTheme();
        ExFit();
    }

    // Runs in OnLoad, i.e. BEFORE the window is first shown: the final size and the
    // centred position are set here, so the popup appears directly in place (no jump).
    // The size comes from the same formula the IRCTC-ID tab uses for its host form,
    // so the tab's own sizing (done in its Load, just before this) changes nothing.
    private void ExFit()
    {
        Rectangle wa = Screen.FromControl(this).WorkingArea;
        Size cs = APP_FRAMEWORK.tabIrctcId.ExHostClientSize(wa, exK);

        StartPosition = FormStartPosition.Manual;
        if (ClientSize != cs)
        {
            MinimumSize = new Size(0, 0);
            ClientSize = cs;
            MinimumSize = Size;
        }
        int x = wa.Left + (wa.Width - Width) / 2;
        int y = wa.Top + (wa.Height - Height) / 2;
        if (x < wa.Left) x = wa.Left;
        if (y < wa.Top) y = wa.Top;
        if (Location != new Point(x, y)) Location = new Point(x, y);
        ExLayoutShell();
    }

    private void ExLayoutShell()
    {
        if (!exShell || IsDisposed) return;

        int w = ClientSize.Width;
        int h = ClientSize.Height;
        if (w < 300 || h < 200) return;

        SuspendLayout();
        try
        {
            int m = ExPx(6), headH = ExPx(40);
            pnlHeader.Location = new Point(m, m);
            pnlHeader.Size = new Size(w - m * 2, headH);

            formName.Location = new Point(ExPx(16), ExPx(10));
            formName.Size = new Size(w - ExPx(60), ExPx(20));   // close is a corner sticker now, only its overlap is kept clear

            // round red close badge patched on the header's top-right corner (fully inside the header)
            btnClose.Size = new Size(CB_BOX, CB_BOX);
            btnClose.Location = new Point(Math.Max(0, pnlHeader.Width - CB_BOX), Math.Max(0, Math.Min(CB_TOP, pnlHeader.Height - CB_BOX)));
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // body starts right under the header and uses every remaining pixel
            int top = m + headH + ExPx(4);
            PnlBase.Location = new Point(m, top);
            PnlBase.Size = new Size(w - m * 2, h - top - m);

            ExRound(PnlBase, ExPx(11));

            pnlHeader.BringToFront();
            btnClose.BringToFront();
        }
        finally
        {
            ResumeLayout(false);
            PerformLayout();
            Invalidate();
        }
    }

    private void ExStyleHistory()
    {
        if (tabHistory == null) return;

        tabHistory.BackColor = Color.FromArgb(233, 241, 252);
        tabHistory.Padding = new Padding(ExPx(8), ExPx(42), ExPx(8), ExPx(8));

        foreach (Control c in tabHistory.Controls)
        {
            Label lbl = c as Label;
            if (lbl != null)
            {
                if (lbl.Name == "label16") { lbl.Visible = false; continue; }

                if (lbl.Name == "label1")
                {
                    exHistTitle = lbl;
                    lbl.Dock = DockStyle.None;
                    lbl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                    lbl.AutoSize = false;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.ForeColor = Color.White;
                    lbl.BackColor = Color.Transparent;
                    lbl.Font = ExPxFont("Segoe UI Semibold", 12f, FontStyle.Bold);
                    lbl.Paint -= ExHistTitlePaint;
                    lbl.Paint += ExHistTitlePaint;
                    continue;
                }

                if (lbl.Name == "lblMsg")
                {
                    lbl.ForeColor = Color.FromArgb(17, 40, 72);
                    lbl.Font = ExPxFont("Segoe UI Semibold", 12f, FontStyle.Bold);
                }
                continue;
            }

            Panel pnl = c as Panel;
            if (pnl != null && pnl.Name == "pnlloader")
            {
                pnl.BackColor = Color.White;
                pnl.BorderStyle = BorderStyle.None;
                continue;
            }

            DataGridView g = c as DataGridView;
            if (g != null)
            {
                g.Dock = DockStyle.Fill;
                g.EnableHeadersVisualStyles = false;
                g.BorderStyle = BorderStyle.None;
                g.BackgroundColor = Color.White;
                g.GridColor = Color.FromArgb(226, 236, 248);
                g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                g.RowHeadersVisible = false;
                g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                g.ColumnHeadersHeight = ExPx(34);
                g.RowTemplate.Height = ExPx(30);
                g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(226, 238, 252);
                g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(17, 40, 72);
                g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(226, 238, 252);
                g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(17, 40, 72);
                g.ColumnHeadersDefaultCellStyle.Font = ExPxFont("Segoe UI Semibold", 12f, FontStyle.Bold);
                g.ColumnHeadersDefaultCellStyle.Padding = new Padding(ExPx(8), 0, ExPx(4), 0);

                g.DefaultCellStyle.BackColor = Color.White;
                g.DefaultCellStyle.ForeColor = Color.FromArgb(24, 46, 74);
                g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 234, 255);
                g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(12, 34, 60);
                g.DefaultCellStyle.Font = ExPxFont("Segoe UI", 12f, FontStyle.Regular);
                g.DefaultCellStyle.Padding = new Padding(ExPx(8), 0, ExPx(4), 0);
                g.RowsDefaultCellStyle.BackColor = Color.White;
                g.RowsDefaultCellStyle.ForeColor = Color.FromArgb(24, 46, 74);
                g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 251, 255);
                g.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(24, 46, 74);

                // table look: one-line headers, roomy rows, no cell grid lines (rows get a soft divider)
                g.CellBorderStyle = DataGridViewCellBorderStyle.None;
                g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
                g.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                g.ColumnHeadersHeight = ExPx(42);
                g.RowTemplate.Height = ExPx(44);

                if (!exHistHooked)
                {
                    exHistHooked = true;
                    // the rows are bound later (and the binding sets its own column sizing),
                    // so the display layout is re-applied whenever the grid gets its data
                    g.DataBindingComplete += delegate { ExHistColumns(g); };
                    tabHistory.VisibleChanged += delegate { if (tabHistory.Visible) ExHistColumns(g); };
                    g.CellPainting += ExHistCellPaint;
                    g.Paint += ExHistEmptyPaint;
                    g.CellMouseEnter += ExHistCellEnter;
                    g.CellMouseLeave += ExHistCellLeave;
                    g.CurrentCellChanged += delegate { g.Invalidate(); };
                }
                ExHistColumns(g);
                g.Invalidate();
            }
        }

        if (exHistTitle != null)
        {
            exHistTitle.SetBounds(ExPx(8), ExPx(6), Math.Max(ExPx(60), tabHistory.ClientSize.Width - ExPx(16)), ExPx(30));
            exHistTitle.BringToFront();
        }
    }

    // ---------------- ticket-history table (display only) ----------------
    private bool exHistHooked;
    private Point exHistHot = new Point(-1, -1);

    private static bool ExHistIsAction(int col) { return col == 7 || col == 8; }

    // Every column fills the width, but never gets narrower than its header or its longest value.
    private void ExHistColumns(DataGridView g)
    {
        if (g == null || g.IsDisposed || g.Columns.Count == 0) return;
        try
        {
            Font hf = g.ColumnHeadersDefaultCellStyle.Font ?? g.Font;
            Font cf = g.DefaultCellStyle.Font ?? g.Font;
            float[] weights = { 48, 100, 72, 72, 84, 128, 128, 86, 92 };

            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = ExPx(42);
            foreach (DataGridViewRow row in g.Rows) if (row.Height != ExPx(44)) row.Height = ExPx(44);

            foreach (DataGridViewColumn col in g.Columns)
            {
                int i = col.Index;
                int need = TextRenderer.MeasureText(col.HeaderText ?? "", hf).Width;
                foreach (DataGridViewRow row in g.Rows)
                {
                    object v = row.Cells[i].FormattedValue;
                    int w = TextRenderer.MeasureText(Convert.ToString(v), cf).Width + (ExHistIsAction(i) ? ExPx(22) : 0);
                    if (w > need) need = w;
                }
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                col.MinimumWidth = Math.Max(ExPx(48), need + ExPx(26));
                col.FillWeight = i < weights.Length ? weights[i] : 90;
                col.HeaderCell.Style.WrapMode = DataGridViewTriState.False;

                bool centre = i == 0 || ExHistIsAction(i);
                col.DefaultCellStyle.Alignment = centre ? DataGridViewContentAlignment.MiddleCenter : DataGridViewContentAlignment.MiddleLeft;
                col.DefaultCellStyle.Padding = centre ? Padding.Empty : new Padding(ExPx(12), 0, ExPx(6), 0);
            }
            g.Invalidate();
        }
        catch { }
    }

    private void ExHistCellPaint(object sender, DataGridViewCellPaintingEventArgs e)
    {
        DataGridView g = sender as DataGridView;
        if (g == null || e.ColumnIndex < 0) return;
        try
        {
            Graphics gr = e.Graphics;
            Rectangle b = e.CellBounds;
            bool centre = e.ColumnIndex == 0 || ExHistIsAction(e.ColumnIndex);
            TextFormatFlags tf = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                                 TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix |
                                 (centre ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Left);

            gr.SmoothingMode = SmoothingMode.None;

            if (e.RowIndex == -1)
            {
                using (SolidBrush hb = new SolidBrush(Color.FromArgb(232, 241, 253)))
                    gr.FillRectangle(hb, b);
                using (Pen hp = new Pen(Color.FromArgb(196, 216, 243)))
                    gr.DrawLine(hp, b.Left, b.Bottom - 1, b.Right, b.Bottom - 1);

                Rectangle tr = centre ? b : new Rectangle(b.X + ExPx(12), b.Y, Math.Max(1, b.Width - ExPx(18)), b.Height);
                TextRenderer.DrawText(gr, Convert.ToString(e.FormattedValue), g.ColumnHeadersDefaultCellStyle.Font ?? g.Font,
                    tr, Color.FromArgb(30, 58, 110), tf);
                e.Handled = true;
                return;
            }
            if (e.RowIndex < 0) return;

            bool cur = g.CurrentCell != null && g.CurrentCell.RowIndex == e.RowIndex;
            Color bg = cur ? Color.FromArgb(226, 238, 255)
                     : (e.RowIndex % 2 == 1 ? Color.FromArgb(248, 251, 255) : Color.White);
            using (SolidBrush rb = new SolidBrush(bg))
                gr.FillRectangle(rb, b);
            using (Pen dp = new Pen(Color.FromArgb(232, 239, 249)))
                gr.DrawLine(dp, b.Left, b.Bottom - 1, b.Right, b.Bottom - 1);

            string txt = Convert.ToString(e.FormattedValue);
            Font cf = g.DefaultCellStyle.Font ?? g.Font;

            if (ExHistIsAction(e.ColumnIndex))
            {
                // Print / Get SMS shown as a small pill button (clicking its text works exactly as before)
                bool hot = exHistHot.X == e.ColumnIndex && exHistHot.Y == e.RowIndex;
                Color accent = e.ColumnIndex == 7 ? Color.FromArgb(37, 99, 235) : Color.FromArgb(13, 148, 136);
                Size ts = TextRenderer.MeasureText(txt, cf);
                int pw = Math.Min(b.Width - ExPx(8), ts.Width + ExPx(22));
                int ph = Math.Min(b.Height - ExPx(10), ExPx(28));
                Rectangle pr = new Rectangle(b.X + (b.Width - pw) / 2, b.Y + (b.Height - ph) / 2, pw, ph);

                gr.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath pp = ExHistRound(pr, ph / 2))
                {
                    Color fill = hot ? accent : Color.FromArgb(
                        accent.R + (255 - accent.R) * 88 / 100,
                        accent.G + (255 - accent.G) * 88 / 100,
                        accent.B + (255 - accent.B) * 88 / 100);
                    using (SolidBrush pb = new SolidBrush(fill)) gr.FillPath(pb, pp);
                    using (Pen pe = new Pen(Color.FromArgb(hot ? 255 : 90, accent))) gr.DrawPath(pe, pp);
                }
                gr.SmoothingMode = SmoothingMode.None;
                TextRenderer.DrawText(gr, txt, cf, pr, hot ? Color.White : accent,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }
            else
            {
                Rectangle tr = centre ? b : new Rectangle(b.X + ExPx(12), b.Y, Math.Max(1, b.Width - ExPx(18)), b.Height);
                Color fc = e.ColumnIndex == 0 ? Color.FromArgb(110, 128, 156) : Color.FromArgb(24, 46, 74);
                TextRenderer.DrawText(gr, txt, cf, tr, fc, tf);
            }
            e.Handled = true;
        }
        catch { }
    }

    private static GraphicsPath ExHistRound(Rectangle r, int rad)
    {
        GraphicsPath p = new GraphicsPath();
        int d = Math.Max(2, Math.Min(rad * 2, Math.Min(r.Width, r.Height)));
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    private void ExHistCellEnter(object sender, DataGridViewCellEventArgs e)
    {
        DataGridView g = sender as DataGridView;
        if (g == null) return;
        bool act = e.RowIndex >= 0 && ExHistIsAction(e.ColumnIndex);
        g.Cursor = act ? Cursors.Hand : Cursors.Default;
        exHistHot = act ? new Point(e.ColumnIndex, e.RowIndex) : new Point(-1, -1);
        if (act) g.InvalidateCell(e.ColumnIndex, e.RowIndex);
    }

    private void ExHistCellLeave(object sender, DataGridViewCellEventArgs e)
    {
        DataGridView g = sender as DataGridView;
        if (g == null) return;
        if (exHistHot.X == e.ColumnIndex && exHistHot.Y == e.RowIndex)
        {
            exHistHot = new Point(-1, -1);
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0) g.InvalidateCell(e.ColumnIndex, e.RowIndex);
        }
        g.Cursor = Cursors.Default;
    }

    // empty table: a friendly message instead of a blank white box
    private void ExHistEmptyPaint(object sender, PaintEventArgs e)
    {
        DataGridView g = sender as DataGridView;
        if (g == null || g.Rows.Count > 0 || g.Columns.Count == 0) return;
        Rectangle r = new Rectangle(0, g.ColumnHeadersHeight, g.ClientSize.Width, Math.Max(ExPx(60), g.ClientSize.Height - g.ColumnHeadersHeight));
        using (Font f1 = ExPxFont("Segoe UI Semibold", 15f, FontStyle.Bold))
        using (Font f2 = ExPxFont("Segoe UI", 12f, FontStyle.Regular))
        {
            int h1 = TextRenderer.MeasureText("A", f1).Height, h2 = TextRenderer.MeasureText("A", f2).Height;
            int y = r.Y + (r.Height - h1 - h2 - ExPx(6)) / 2;
            TextRenderer.DrawText(e.Graphics, "No ticket history yet", f1,
                new Rectangle(r.X, y, r.Width, h1), Color.FromArgb(60, 86, 126), TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(e.Graphics, "Is IRCTC ID se book hue tickets yahan dikhenge", f2,
                new Rectangle(r.X, y + h1 + ExPx(6), r.Width, h2), Color.FromArgb(130, 146, 170), TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
        }
    }

    private void ExHistTitlePaint(object sender, PaintEventArgs e)
    {
        Control c = sender as Control;
        if (c == null || c.Width < 4) return;

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle r = new Rectangle(0, 0, c.Width, c.Height);

        using (LinearGradientBrush bg = new LinearGradientBrush(
            r, Color.FromArgb(74, 124, 216), Color.FromArgb(122, 166, 240),
            LinearGradientMode.Horizontal))
            e.Graphics.FillRectangle(bg, r);

        TextRenderer.DrawText(e.Graphics, c.Text, c.Font, r, Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }

    private void ExHeaderPaint(object sender, PaintEventArgs e)
    {
        Control c = sender as Control;
        if (c == null) return;

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle r = new Rectangle(0, 0, c.Width - 1, c.Height - 1);

        using (GraphicsPath p = ExPath(r, ExPx(11)))
        {
            using (LinearGradientBrush bg = new LinearGradientBrush(
                r, Color.FromArgb(74, 124, 216), Color.FromArgb(122, 166, 240),
                LinearGradientMode.Horizontal))
                e.Graphics.FillPath(bg, p);

            using (Pen pen = new Pen(Color.FromArgb(198, 244, 50), 1.6f * exK))
                e.Graphics.DrawPath(pen, p);
        }

        using (SolidBrush lime = new SolidBrush(Color.FromArgb(198, 244, 50)))
            e.Graphics.FillRectangle(lime, ExPx(16), c.Height - ExPx(4), ExPx(52), ExPx(3));
    }

    private void ExBasePaint(object sender, PaintEventArgs e)
    {
        Control c = sender as Control;
        if (c == null) return;

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle r = new Rectangle(0, 0, c.Width - 1, c.Height - 1);

        using (GraphicsPath p = ExPath(r, ExPx(11)))
        {
            using (SolidBrush bg = new SolidBrush(Color.FromArgb(238, 245, 253)))
                e.Graphics.FillPath(bg, p);
            using (Pen pen = new Pen(Color.FromArgb(150, 186, 245), 1.2f * exK))
                e.Graphics.DrawPath(pen, p);
        }
    }

    private void ExClosePaint(object sender, PaintEventArgs e)
    {
        Control c = sender as Control;
        if (c == null) return;

        CbDrawCloseBadge(e.Graphics, exCloseHot, exCloseDown);
    }

    // ---- round red close badge, patched on the popup's top-right corner ----
    // Control is CB_BOX square; circle (30px, 32px on hover) centred at (CB_C, CB_C) leaves room for the shadow.
    private const int CB_BOX = 36, CB_TOP = 2;
    private const float CB_C = 17f;

    private static void CbDrawCloseBadge(Graphics g, bool hot, bool down)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        float R = hot && !down ? 16f : 15f;
        float cx = CB_C, cy = CB_C + (down ? 1f : 0f);

        if (!down)
        {
            using (SolidBrush s1 = new SolidBrush(Color.FromArgb(28, 0, 0, 0)))
                g.FillEllipse(s1, cx - R - 1.5f, cy - R + 0.5f, (R + 1.5f) * 2, (R + 1.5f) * 2);
            using (SolidBrush s2 = new SolidBrush(Color.FromArgb(55, 60, 0, 0)))
                g.FillEllipse(s2, cx - R, cy - R + 1.6f, R * 2, R * 2);
        }

        RectangleF disc = new RectangleF(cx - R, cy - R, R * 2, R * 2);
        Color ring = hot && !down ? Color.FromArgb(220, 38, 38) : Color.White;
        Color glyph = hot && !down ? Color.FromArgb(220, 38, 38) : Color.White;
        if (down)
            using (SolidBrush b = new SolidBrush(Color.FromArgb(153, 27, 27))) g.FillEllipse(b, disc);
        else if (hot)
            using (SolidBrush b = new SolidBrush(Color.White)) g.FillEllipse(b, disc);
        else
            using (LinearGradientBrush b = new LinearGradientBrush(disc, Color.FromArgb(239, 68, 68), Color.FromArgb(220, 38, 38), LinearGradientMode.Vertical))
                g.FillEllipse(b, disc);

        using (Pen p = new Pen(ring, 2f))
            g.DrawEllipse(p, cx - R + 1f, cy - R + 1f, R * 2 - 2f, R * 2 - 2f);

        float a = R * 0.34f;
        using (Pen x = new Pen(glyph, 2.6f))
        {
            x.StartCap = LineCap.Round;
            x.EndCap = LineCap.Round;
            g.DrawLine(x, cx - a, cy - a, cx + a, cy + a);
            g.DrawLine(x, cx + a, cy - a, cx - a, cy + a);
        }
    }
}