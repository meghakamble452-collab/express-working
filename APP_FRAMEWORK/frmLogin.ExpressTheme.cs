using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace APP_FRAMEWORK
{
    // Express KEY LOGIN - visual layer only.
    // No login / validation / settings logic lives here; it only restyles the existing
    // controls and mirrors their values (toggles write the same Bunifu switches as before).
    public partial class frmLogin
    {
        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int l, int t, int r, int b, int w, int h);

        [DllImport("user32.dll")]
        private static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool redraw);

        private Panel exHeader;
        private Panel exClose;
        private Panel exCard;
        private Panel exBrand;
        private Panel exRemember;
        private Panel exAuto;
        private Panel exFloat;          // animated floating label of the licence key field
        private Label exTitle;
        private Label exSub;
        private Label exRememberCap;
        private Label exAutoCap;

        private Timer exAnim;
        private float exHoverSubmit, exHoverExit, exHoverClose, exHoverStop;
        private bool exPressSubmit, exPressExit, exPressClose;
        private float exRemPos = 1f, exAutoPos = 1f;
        private float exFloatT, exFocusT, exFieldHover;
        private Bitmap exLoaderBg;

        private float exK = 1f;
        private bool exDrag;
        private int exDragX, exDragY;

        // ---- layout (96 dpi units; everything is multiplied by exK on high-dpi) ----
        private const int BASE_W = 390;
        private const int BASE_H = 250;   // fixed: header 39 + 7 + card 197 + 7 (the updater uses the same size)
        private const int HEAD_H = 39;    // 36px band (30px badge + 3px margins) + 3px underline
        private const int CORNER = 14;
        private const int BTN_RADIUS = 9;
        private const int CARD_X = 7, CARD_Y = 46, CARD_W = 376, CARD_H = 197;
        // two columns: dark navy brand panel on the left, the form on the right
        private const int LEFT_W = 164;
        // brand row in the left panel: logo mark, gap, then the "EXPRESS" wordmark (em size in px)
        private const int BRAND_LOGO = 56, BRAND_GAP = 3, BRAND_Y = 66;
        private const float BRAND_EM = 22f;
        // content edges inside the card: x 16 .. 356 (buttons and the field border share them)
        private const int EDGE_L = 176, EDGE_R = 366;
        // panel2 carries a 3px glow margin on the sides and a 9px notch band on top for the floated label
        private const int FIELD_PAD = 3, FIELD_NOTCH = 16;
        private const int FIELD_X = EDGE_L - FIELD_PAD, FIELD_Y = 50, FIELD_W = EDGE_R - EDGE_L + FIELD_PAD * 2, FIELD_H = 59;
        private const int FIELD_TEXT_X = 30;
        private static readonly Color ExKeyText = Color.FromArgb(214, 96, 4);

        private static readonly Color ExBlue = Color.FromArgb(29, 98, 216);
        private static readonly Color ExBlueDeep = Color.FromArgb(16, 64, 160);
        private static readonly Color ExBlueSoft = Color.FromArgb(37, 99, 235);
        private static readonly Color ExSaffron = Color.FromArgb(245, 146, 28);
        private static readonly Color ExSaffronL = Color.FromArgb(248, 158, 44);
        private static readonly Color ExSaffronD = Color.FromArgb(214, 96, 4);
        private static readonly Color ExRed = Color.FromArgb(220, 38, 38);
        private static readonly Color ExRedDeep = Color.FromArgb(153, 27, 27);
        private static readonly Color ExPageBg = Color.FromArgb(236, 242, 251);
        private static readonly Color ExInk = Color.FromArgb(30, 41, 59);
        private static readonly Color ExSlate = Color.FromArgb(100, 116, 139);
        private static readonly Color ExLine = Color.FromArgb(214, 224, 240);
        private static readonly Color ExFieldBg = Color.White;

        private readonly Dictionary<Control, Rectangle> exBaseRect = new Dictionary<Control, Rectangle>();

        private void ApplyExpressTheme()
        {
            SuspendLayout();

            exK = ExFitK();
            ExS_DPI = 1f;   // controls are laid out at 96 dpi first, then the whole tree is scaled once

            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(BASE_W, BASE_H);
            BackColor = ExPageBg;
            ForeColor = ExInk;
            Font = UiTheme.FBase;
            DoubleBuffered = true;

            // Bunifu would square our rounded corners with its own region
            try { bunifuElipse1.TargetControl = null; } catch { }
            bunifuElipse1.ElipseRadius = (int)(CORNER * exK);

            Paint -= ExFormPaint;
            Paint += ExFormPaint;

            // legacy surfaces stay in the form (logic uses them) but are not shown
            panel1.Visible = false;
            pnlFooter.Visible = false;
            checkBox1.Visible = false;
            B1AAA.Visible = false;
            B2AAA.Visible = false;
            C1AA0.Visible = false;
            C2AA0.Visible = false;
            btnLogin.Visible = false;
            txtUserName.Visible = false;
            txtPassword.Visible = false;
            encP.Visible = false;
            label7.Visible = false;
            label8.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label5.Visible = false;
            label6.Visible = false;
            chkRemember.Visible = false;
            chkLoginScreenShow.Visible = false;
            bunifuButton1.Visible = false;
            bunifuToggleAppModeSwitch.Visible = false;
            bunifuToggleRememberSwitch.Visible = false;
            bunifuToggleAutoLoginSwitch.Visible = false;
            bunifuProgressBar1.Visible = false;
            bunifuProgressBar2.Visible = false;
            bunifuSeparator1.Visible = false;
            bunifuSeparator2.Visible = false;
            InfoList2.Visible = false;

            // ---------------- header ----------------
            exHeader = new Panel();
            exHeader.Location = new Point(0, 0);
            exHeader.Size = new Size(BASE_W, HEAD_H);
            exHeader.BackColor = ExBlue;
            ExBuffer(exHeader);
            exHeader.Paint += ExHeaderPaint;
            exHeader.MouseDown += ExHeaderDown;
            exHeader.MouseMove += ExHeaderMove;
            exHeader.MouseUp += (s, e) => exDrag = false;
            exHeader.Click += (s, e) => ActiveControl = null;
            Controls.Add(exHeader);
            exHeader.BringToFront();

            exClose = new Panel();
            // round red badge in the top-right corner: 30px disc, 3px from the top and right edges,
            // vertically centred in the 36px band above the underline (box 36 = disc + shadow room)
            exClose.Size = new Size(36, 36);
            exClose.Location = new Point(BASE_W - 36, (HEAD_H - 3 - 36) / 2);
            exClose.BackColor = Color.Transparent;
            exClose.Cursor = Cursors.Hand;
            ExBuffer(exClose);
            exClose.Paint += ExClosePaint;
            exClose.Click += (s, e) => Close();
            exHeader.Controls.Add(exClose);
            exClose.BringToFront();
            // close shown as the corner sticker; it runs the same path as exClose (Close())
            exClose.Visible = false;
            StInitSticker(delegate { Close(); });

            // ---------------- card ----------------
            exCard = new Panel();
            exCard.Location = new Point(CARD_X, CARD_Y);
            exCard.Size = new Size(CARD_W, CARD_H);
            exCard.BackColor = ExPageBg;          // the white rounded card is painted (smooth corners)
            ExBuffer(exCard);
            exCard.Paint += ExCardPaint;
            exCard.Click += (s, e) => ActiveControl = null;
            Controls.Add(exCard);
            exCard.BringToFront();

            exBrand = new Panel();
            // logo mark + "EXPRESS" side by side, centred as one group in the left panel (96-dpi units here;
            // ExScaleTree scales the logo box later, the wordmark is painted from the logo's right edge)
            float wordW;
            using (GraphicsPath wp = ExWordPath(1f)) wordW = wp.GetBounds().Width;
            int groupW = BRAND_LOGO + BRAND_GAP + (int)Math.Ceiling(wordW);
            exBrand.Location = new Point(Math.Max(8, (LEFT_W - groupW) / 2), BRAND_Y);
            exBrand.Size = new Size(BRAND_LOGO, BRAND_LOGO);
            exBrand.BackColor = Color.Transparent;
            // the logo is now painted directly on the black panel (sized/anchored from the image itself)
            exBrand.Visible = false;
            ExBuffer(exBrand);
            exBrand.Paint += ExBrandPaint;
            exBrand.Click += (s, e) => ActiveControl = null;
            exCard.Controls.Add(exBrand);

            // the only "EXPRESS" on the popup - next to the logo
            exTitle = ExLabel("EXPRESS", 68, 17, new Font("Segoe UI", 14F, FontStyle.Bold | FontStyle.Italic), ExBlue);
            exTitle.AutoSize = false;
            exTitle.Size = new Size(150, 26);
            exTitle.TextAlign = ContentAlignment.MiddleLeft;
            exSub = ExLabel("PREMIUM TATKAL SOFTWARE", 70, 42, new Font("Segoe UI Semibold", 6.75F), ExSlate);
            // wordmark + tagline are painted on the card (path text, measured - never clipped at any DPI)
            exTitle.Visible = false;
            exSub.Visible = false;

            // MAC DETAIL - kept (object + MouseHover handler) but hidden, as before the redesign
            label4.Parent = exCard;
            label4.Text = "MAC DETAIL";
            label4.AutoSize = false;
            label4.Location = new Point(332, 34);
            label4.Size = new Size(150, 14);
            label4.TextAlign = ContentAlignment.TopRight;
            label4.Font = new Font("Segoe UI", 7.5F);
            label4.ForeColor = Color.FromArgb(140, 158, 182);
            label4.BackColor = Color.Transparent;
            label4.Cursor = Cursors.Help;
            label4.BringToFront();
            label4.Visible = false;

            // ---------------- licence key field (floating label) ----------------
            panel2.Parent = exCard;
            panel2.Location = new Point(FIELD_X, FIELD_Y);
            panel2.Size = new Size(FIELD_W, FIELD_H);
            panel2.BackColor = Color.White;       // card colour; the field itself is painted rounded
            panel2.Region = null;
            ExBuffer(panel2);
            panel2.Paint -= ExFieldPaint;
            panel2.Paint += ExFieldPaint;
            panel2.Cursor = Cursors.IBeam;

            // The designer's old "Key" caption (label1) lives inside panel2 at (13,63). In the new field it
            // sat across the box's bottom-left border as a white strip - hide it (purely decorative, no logic).
            label1.Visible = false;
            panel2.MouseDown += ExFieldMouseDown;   // anywhere inside the field box -> caret in the key box
            panel2.MouseEnter += (s, e) => exFieldHover = 1f;
            panel2.MouseLeave += (s, e) => exFieldHover = 0f;

            txtLogin.Parent = panel2;
            txtLogin.BorderStyle = BorderStyle.None;
            txtLogin.BackColor = ExFieldBg;
            txtLogin.ForeColor = ExKeyText;                  // typed key in bhagwa
            txtLogin.Font = ExF0("Segoe UI Semibold", 10F);
            // vertically centred inside the painted box (box = FIELD_NOTCH .. FIELD_H - FIELD_PAD)
            int boxMid = (FIELD_NOTCH + (FIELD_H - FIELD_PAD)) / 2;
            txtLogin.Location = new Point(FIELD_TEXT_X, boxMid - txtLogin.PreferredHeight / 2);
            txtLogin.Size = new Size(FIELD_W - FIELD_TEXT_X - 6, txtLogin.PreferredHeight);
            txtLogin.TextAlign = HorizontalAlignment.Left;
            txtLogin.HideSelection = false;
            txtLogin.Enter += (s, e) => ExInvalidateField();
            txtLogin.Leave += (s, e) => ExInvalidateField();
            // empty + unfocused: a faint placeholder inside the box (native cue banner - it is the
            // textbox's own hint text, so it can never overlap typed text)
            txtLogin.HandleCreated += (s, e) => ExSetCue();
            if (txtLogin.IsHandleCreated) ExSetCue();
            txtLogin.MouseEnter += (s, e) => exFieldHover = 1f;
            txtLogin.MouseLeave += (s, e) => exFieldHover = 0f;
            txtLogin.BackColorChanged += (s, e) => { if (txtLogin.BackColor != ExFieldBg) txtLogin.BackColor = ExFieldBg; };

            exFloat = new Panel();
            exFloat.BackColor = ExFieldBg;
            exFloat.Cursor = Cursors.IBeam;
            ExBuffer(exFloat);
            exFloat.Paint += ExFloatPaint;
            exFloat.MouseDown += ExFieldMouseDown;
            exFloat.MouseEnter += (s, e) => exFieldHover = 1f;
            exFloat.MouseLeave += (s, e) => exFieldHover = 0f;
            panel2.Controls.Add(exFloat);
            exFloat.BringToFront();

            // ---------------- toggles (mirror the Bunifu switches the logic reads) ----------------
            exRemember = ExToggle(new Point(EDGE_L, 128), true, ExRememberToggle);
            exRememberCap = ExLabel("Remember My Key", EDGE_L + 38, 129, ExF0("Segoe UI", 8F), ExInk);
            exRememberCap.Cursor = Cursors.Hand;
            exRememberCap.Click += ExRememberToggle;

            exAuto = ExToggle(new Point(EDGE_L + 142, 128), true, ExAutoToggle);
            exAutoCap = ExLabel("Auto Login", EDGE_L + 142 + 38, 129, ExF0("Segoe UI", 8F), ExInk);
            exAutoCap.Cursor = Cursors.Hand;
            exAutoCap.Click += ExAutoToggle;

            // Remember / Auto Login are not shown in this layout. Only the painted toggles + captions are
            // hidden; the real Bunifu switches keep whatever value the settings gave them.
            exRemember.Visible = false;
            exRememberCap.Visible = false;
            exAuto.Visible = false;
            exAutoCap.Visible = false;

            // "Stop IP Block" - kept (object + CheckedChanged logic) but hidden, as before the redesign
            byteNovaRestartOption.Parent = exCard;
            byteNovaRestartOption.Location = new Point(18, 252);
            byteNovaRestartOption.ForeColor = Color.FromArgb(74, 96, 124);
            byteNovaRestartOption.Font = new Font("Segoe UI", 9F);
            byteNovaRestartOption.BackColor = Color.Transparent;
            byteNovaRestartOption.BringToFront();
            byteNovaRestartOption.Visible = false;

            // ---------------- buttons (same left/right edges as the field) ----------------
            ExStyleButton(bunifuFlatButton2, new Point(EDGE_L, 116), new Size(62, 30), Color.White, ExExitPaint);
            ExStyleButton(bunifuFlatButton1, new Point(EDGE_L + 62 + 6, 116), new Size(EDGE_R - (EDGE_L + 62 + 6), 30), ExBlue, ExSubmitPaint);

            // ---------------- validating overlay ----------------
            if (byteNovaServerLoader != null)
            {
                byteNovaServerLoader.Paint -= ByteNovaServerLoaderPaint;
                byteNovaServerLoader.Paint -= ExLoaderPaint;
                byteNovaServerLoader.Paint += ExLoaderPaint;
                byteNovaServerLoader.BackColor = ExPageBg;
                byteNovaServerLoader.Size = new Size(BASE_W, BASE_H - HEAD_H);
                byteNovaServerLoader.Cursor = Cursors.WaitCursor;
                byteNovaServerLoader.VisibleChanged -= ExLoaderVisibleChanged;
                byteNovaServerLoader.VisibleChanged += ExLoaderVisibleChanged;
                byteNovaServerLoader.Click -= ExLoaderClick;
                byteNovaServerLoader.Click += ExLoaderClick;
            }

            if (Math.Abs(exK - 1f) > 0.001f)
            {
                ExScaleTree(this, exK);
                ClientSize = new Size((int)(BASE_W * exK), (int)(BASE_H * exK));
                // the key textbox's height follows its (scaled) font: re-centre it in the scaled box
                int boxMidK = (int)Math.Round((FIELD_NOTCH + (FIELD_H - FIELD_PAD)) / 2 * exK);
                txtLogin.Top = boxMidK - txtLogin.Height / 2;
            }
            ExS_DPI = exK;
            MinimumSize = ClientSize;
            MaximumSize = ClientSize;
            exHeader.Width = ClientSize.Width;

            ExApplyRegion();

            exAnim = new Timer();
            exAnim.Interval = 16;
            exAnim.Tick += ExAnimTick;
            exAnim.Start();

            ExSyncToggles();
            exFloatT = ExFloatTarget();
            ExLayoutFloat();

            ResumeLayout(true);
            PerformLayout();
            Invalidate(true);
        }

        // ------------------------------------------------------------------
        // helpers
        // ------------------------------------------------------------------
        private static void ExBuffer(Control c)
        {
            try
            {
                typeof(Control).GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    .SetValue(c, true, null);
            }
            catch { }
        }

        private void ExStyleButton(Bunifu.Framework.UI.BunifuFlatButton b, Point at, Size size, Color baseCol, PaintEventHandler paint)
        {
            b.Parent = exCard;
            b.Location = at;
            b.Size = size;
            b.BorderRadius = BTN_RADIUS;
            b.BackColor = Color.White;
            b.Normalcolor = baseCol;
            b.Activecolor = baseCol;
            b.OnHovercolor = baseCol;
            b.Textcolor = Color.White;
            b.OnHoverTextColor = Color.White;
            b.Cursor = Cursors.Hand;
            b.Text = "";
            b.Region = null;
            b.Paint -= paint;
            b.Paint += paint;
            b.BringToFront();
        }

        private void ExSyncToggles()
        {
            if (exRemember == null || exAuto == null) return;
            exRemember.Tag = bunifuToggleRememberSwitch.Value;
            exAuto.Tag = bunifuToggleAutoLoginSwitch.Value;
            exRemPos = bunifuToggleRememberSwitch.Value ? 1f : 0f;
            exAutoPos = bunifuToggleAutoLoginSwitch.Value ? 1f : 0f;
            exRemember.Invalidate();
            exAuto.Invalidate();
        }

        // 1 = raised (focused), 0 = sitting on the top border (unfocused, with or without text)
        private float ExFloatTarget()
        {
            return txtLogin.Focused ? 1f : 0f;
        }

        // Pixel-unit fonts: exK is applied exactly once, so Windows DPI can't double-size and clip them.
        private Font ExF(string family, float pt, FontStyle style = FontStyle.Regular)
        {
            return new Font(family, pt * 96f / 72f * exK, style, GraphicsUnit.Pixel);
        }

        // 96-dpi pixel font for controls (ExScaleTree scales pixel fonts by exK afterwards)
        private static Font ExF0(string family, float pt, FontStyle style = FontStyle.Regular)
        {
            return new Font(family, pt * 96f / 72f, style, GraphicsUnit.Pixel);
        }

        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private void ExSetCue()
        {
            try { SendMessage(txtLogin.Handle, 0x1501 /* EM_SETCUEBANNER */, IntPtr.Zero, "Enter your licence key"); } catch { }
        }

        // Floating label:
        //   unfocused -> a notch ON the top border line (never inside the box)
        //   focused   -> rises fully ABOVE the box as a small caption
        private void ExLayoutFloat()
        {
            if (exFloat == null) return;
            float t = ExEase(exFloatT);
            float lineY = FIELD_NOTCH;                                   // top border of the box
            float onH = 12f, onY = lineY - onH / 2f, onX = FIELD_PAD + 9f;
            float upH = 13f, upY = lineY - upH - 3f, upX = FIELD_PAD + 1f;
            float w;
            // measured with the real (k-scaled) paint font, so GDI hinting at high dpi can never clip the caption
            using (Font uf = ExF("Segoe UI", 7.5F, FontStyle.Bold))
                w = TextRenderer.MeasureText("LICENCE KEY", uf, Size.Empty, TextFormatFlags.NoPadding).Width + ExS(12);
            float x = onX + (upX - onX) * t;
            float y = onY + (upY - onY) * t;
            float h = onH + (upH - onH) * t;
            Rectangle want = new Rectangle(ExS(x), ExS(y), (int)w, ExS(h));
            if (exFloat.Bounds != want) exFloat.Bounds = want;
            exFloat.Invalidate();
        }

        private static float ExEase(float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            return 1f - (1f - t) * (1f - t) * (1f - t);   // ease-out cubic
        }

        private static GraphicsPath ExRound(Rectangle r, int radius)
        {
            return ExRoundF(new RectangleF(r.X, r.Y, r.Width, r.Height), radius);
        }

        private static GraphicsPath ExRoundF(RectangleF r, float radius)
        {
            GraphicsPath p = new GraphicsPath();
            float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            if (d <= 1) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private void ExRoundControl(Control c, int radius)
        {
            if (c.Width < 2 || c.Height < 2) return;
            using (GraphicsPath p = ExRound(new Rectangle(0, 0, c.Width, c.Height), (int)(radius * exK)))
            {
                Region old = c.Region;
                c.Region = new Region(p);
                if (old != null) old.Dispose();
            }
        }

        private void ExApplyRegion()
        {
            if (!IsHandleCreated) return;
            if (Width < 4 || Height < 4) return;

            // Only (re)apply when the size really changed. SetWindowRgn(redraw) repaints the whole window,
            // incl. the TextBox, and was re-asserted every 16 ms for 1.5 s after Show - that kills the caret blink.
            if (exRegionSize == Size && exRegionHandle == Handle) return;
            exRegionSize = Size;
            exRegionHandle = Handle;

            // Windows 11: let DWM round the window - real anti-aliased corners, no Region at all.
            if (ExTryDwmRound())
            {
                SetWindowRgn(Handle, IntPtr.Zero, true);
                return;
            }

            // Older Windows: a Region can't anti-alias, so the frame painter fills the pixels outside the
            // rounded path with the border colour and strokes the AA border exactly on the edge.
            int d = (int)Math.Round(ExCornerR() * 2);
            IntPtr h = CreateRoundRectRgn(0, 0, Width + 1, Height + 1, d, d);
            SetWindowRgn(Handle, h, true);
        }

        private Size exRegionSize;
        private IntPtr exRegionHandle;

        // Click anywhere inside the painted licence-key box (left gutter, right end, above/below the text,
        // the floating caption) puts the caret into txtLogin - left of the text -> start, otherwise -> end.
        private void ExFieldMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || txtLogin == null || !txtLogin.Enabled || !txtLogin.Visible) return;
            Control src = sender as Control;
            Point p = src == null ? e.Location : panel2.PointToClient(src.PointToScreen(e.Location));
            txtLogin.Focus();
            txtLogin.Select(p.X < txtLogin.Left ? 0 : txtLogin.TextLength, 0);
        }

        // Repaint the field chrome but never the TextBox area (repainting it hides / restarts the caret).
        private void ExInvalidateField()
        {
            if (panel2 == null || panel2.IsDisposed) return;
            using (Region rg = new Region(panel2.ClientRectangle))
            {
                if (txtLogin != null && txtLogin.Parent == panel2) rg.Exclude(txtLogin.Bounds);
                panel2.Invalidate(rg, false);
            }
        }

        // ONE scale factor for the whole popup: the Windows display scale (DPI / 96), shrunk uniformly only
        // when the 390x250 design (plus room for the corner sticker) would not fit the screen's WorkingArea.
        private float ExFitK()
        {
            float k = 1f;
            try { using (Graphics g = CreateGraphics()) k = g.DpiX / 96f; } catch { k = 1f; }
            if (k < 1f) k = 1f;
            try
            {
                Rectangle wa = Screen.FromPoint(Control.MousePosition).WorkingArea;
                float room = 40f;   // margin around the popup; the close sticker sits half outside the top-right corner
                float fit = Math.Min((wa.Width - room) / BASE_W, (wa.Height - room) / BASE_H);
                if (fit > 0.3f && fit < k) k = fit;
            }
            catch { }
            return k;
        }

        private void ExScaleTree(Control parent, float k)
        {
            parent.SuspendLayout();
            foreach (Control c in parent.Controls)
            {
                // a control without its own font shows the parent's (already scaled) font object: never scale it twice
                bool ownFont = !ReferenceEquals(c.Font, parent.Font);
                c.Location = new Point((int)Math.Round(c.Left * k), (int)Math.Round(c.Top * k));
                if (!c.AutoSize)
                    c.Size = new Size((int)Math.Round(c.Width * k), (int)Math.Round(c.Height * k));
                else if (c is TextBoxBase)
                    c.Width = (int)Math.Round(c.Width * k);   // single-line TextBox: AutoSize owns the height only
                // only pixel-unit fonts are scaled; point fonts already follow Windows DPI (scaling them again double-sizes and clips)
                if (ownFont && c.Font.Unit == GraphicsUnit.Pixel)
                    try { c.Font = new Font(c.Font.FontFamily, Math.Max(6f, c.Font.Size * k), c.Font.Style, GraphicsUnit.Pixel); } catch { }
                ExScaleTree(c, k);
            }
            parent.ResumeLayout(false);
        }

        private void ExCaptureBase(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                exBaseRect[c] = c.Bounds;
                ExCaptureBase(c);
            }
        }

        // only bounds scale, fonts do not - no vibration
        private void ExApplyScale(Control parent, float s, Point parentCenter)
        {
            foreach (Control c in parent.Controls)
            {
                if (!exBaseRect.ContainsKey(c)) continue;

                Rectangle b = exBaseRect[c];
                int cx = b.X + b.Width / 2;
                int cy = b.Y + b.Height / 2;

                int nx = parentCenter.X + (int)((cx - parentCenter.X) * s);
                int ny = parentCenter.Y + (int)((cy - parentCenter.Y) * s);
                int nw = Math.Max(1, (int)(b.Width * s));
                int nh = Math.Max(1, (int)(b.Height * s));

                c.Bounds = new Rectangle(nx - nw / 2, ny - nh / 2, nw, nh);
                ExApplyScale(c, s, new Point(nx, ny));
            }
        }

        private Label ExLabel(string text, int x, int y, Font font, Color color)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.Location = new Point(x, y);
            l.Font = font;
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            l.UseCompatibleTextRendering = false;
            l.Click += (s, e) => ActiveControl = null;
            exCard.Controls.Add(l);
            l.BringToFront();
            return l;
        }

        private Panel ExToggle(Point p, bool state, EventHandler onClick)
        {
            Panel t = new Panel();
            t.Location = p;
            t.Size = new Size(32, 18);
            t.BackColor = Color.White;
            t.Cursor = Cursors.Hand;
            t.Tag = state;
            ExBuffer(t);
            t.Paint += ExTogglePaint;
            t.Click += onClick;
            exCard.Controls.Add(t);
            t.BringToFront();
            return t;
        }

        private void ExRememberToggle(object sender, EventArgs e)
        {
            bool on = !(bool)exRemember.Tag;
            exRemember.Tag = on;
            bunifuToggleRememberSwitch.Value = on;
            exRemember.Invalidate();
        }

        private void ExAutoToggle(object sender, EventArgs e)
        {
            bool on = !(bool)exAuto.Tag;
            exAuto.Tag = on;
            bunifuToggleAutoLoginSwitch.Value = on;
            exAuto.Invalidate();
        }

        private void ExHeaderDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            exDrag = true;
            exDragX = Cursor.Position.X - Left;
            exDragY = Cursor.Position.Y - Top;
        }

        private void ExHeaderMove(object sender, MouseEventArgs e)
        {
            if (!exDrag) return;
            Left = Cursor.Position.X - exDragX;
            Top = Cursor.Position.Y - exDragY;
        }

        private static float ExApproach(float value, float target)
        {
            float diff = target - value;
            if (Math.Abs(diff) < 0.02f) return target;
            return value + diff * 0.22f;
        }

        private void ExAnimTick(object sender, EventArgs e)
        {
            if (!Visible || IsDisposed) return;

            Point pc = Cursor.Position;
            Point inCard = exCard.PointToClient(pc);
            Point inHead = exHeader.PointToClient(pc);
            bool down = Control.MouseButtons == MouseButtons.Left;
            bool loaderUp = byteNovaServerLoader != null && byteNovaServerLoader.Visible;

            bool overSubmit = !loaderUp && bunifuFlatButton1.Enabled && bunifuFlatButton1.Bounds.Contains(inCard);
            bool overExit = !loaderUp && bunifuFlatButton2.Bounds.Contains(inCard);
            bool overClose = exClose.Bounds.Contains(inHead);

            float ns = ExApproach(exHoverSubmit, overSubmit ? 1f : 0f);
            bool ps = overSubmit && down;
            if (ns != exHoverSubmit || ps != exPressSubmit)
            {
                exHoverSubmit = ns;
                exPressSubmit = ps;
                bunifuFlatButton1.Invalidate();
            }

            float ne = ExApproach(exHoverExit, overExit ? 1f : 0f);
            bool pe = overExit && down;
            if (ne != exHoverExit || pe != exPressExit)
            {
                exHoverExit = ne;
                exPressExit = pe;
                bunifuFlatButton2.Invalidate();
            }

            float nc = ExApproach(exHoverClose, overClose ? 1f : 0f);
            bool pcl = overClose && down;
            if (nc != exHoverClose || pcl != exPressClose)
            {
                exHoverClose = nc;
                exPressClose = pcl;
                exClose.Invalidate();
            }

            // keep the painted toggles in step with the real switches (method_4 sets them on Load)
            if ((bool)exRemember.Tag != bunifuToggleRememberSwitch.Value) exRemember.Tag = bunifuToggleRememberSwitch.Value;
            if ((bool)exAuto.Tag != bunifuToggleAutoLoginSwitch.Value) exAuto.Tag = bunifuToggleAutoLoginSwitch.Value;

            float nr = ExApproach(exRemPos, (bool)exRemember.Tag ? 1f : 0f);
            if (nr != exRemPos) { exRemPos = nr; exRemember.Invalidate(); }

            float na = ExApproach(exAutoPos, (bool)exAuto.Tag ? 1f : 0f);
            if (na != exAutoPos) { exAutoPos = na; exAuto.Invalidate(); }

            // floating label + focus ring
            float ft = ExApproach(exFloatT, ExFloatTarget());
            float fo = ExApproach(exFocusT, txtLogin.Focused ? 1f : 0f);
            if (ft != exFloatT) { exFloatT = ft; ExLayoutFloat(); }
            // only while the focus animation is running; once settled nothing near the textbox is repainted
            if (fo != exFocusT) { exFocusT = fo; ExInvalidateField(); exFloat.Invalidate(); }

            if (loaderUp) byteNovaServerLoader.Invalidate(ExLoaderCardRect(byteNovaServerLoader));
        }

        private static Color ExMix(Color a, Color b, float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * t),
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        private static float ExS_DPI = 1f;

        private static int ExS(float v)
        {
            return (int)Math.Round(v * ExS_DPI);
        }

        private static void ExText(Graphics g, string text, Font f, Rectangle r, Color c, TextFormatFlags flags)
        {
            TextRenderer.DrawText(g, text, f, r, c, flags | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }

        // Lucide-style icons on a 24x24 grid (2px stroke, round caps / joins).
        private static void ExIcon(Graphics g, string kind, RectangleF r, Color c, float stroke)
        {
            GraphicsState st = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(r.X, r.Y);
            g.ScaleTransform(r.Width / 24f, r.Height / 24f);
            float w = stroke * 24f / r.Width;
            using (Pen p = new Pen(c, w))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round;
                switch (kind)
                {
                    case "key":
                        g.DrawEllipse(p, 2.5f, 11.5f, 9f, 9f);
                        g.DrawLine(p, 10.4f, 13.6f, 21f, 3f);
                        g.DrawLine(p, 15.5f, 8.5f, 18.5f, 11.5f);
                        g.DrawLine(p, 18.5f, 5.5f, 21f, 8f);
                        break;
                    case "shield":
                        using (GraphicsPath sp = new GraphicsPath())
                        {
                            sp.AddLine(12f, 2.5f, 20f, 5.5f);
                            sp.AddLine(20f, 5.5f, 20f, 12f);
                            sp.AddBezier(20f, 12f, 20f, 17f, 16f, 20f, 12f, 22f);
                            sp.AddBezier(12f, 22f, 8f, 20f, 4f, 17f, 4f, 12f);
                            sp.AddLine(4f, 12f, 4f, 5.5f);
                            sp.CloseFigure();
                            g.DrawPath(p, sp);
                        }
                        g.DrawLines(p, new[] { new PointF(9f, 12f), new PointF(11f, 14f), new PointF(15f, 10f) });
                        break;
                    case "login":
                        g.DrawLines(p, new[] { new PointF(15f, 3f), new PointF(19f, 3f), new PointF(21f, 5f), new PointF(21f, 19f), new PointF(19f, 21f), new PointF(15f, 21f) });
                        g.DrawLines(p, new[] { new PointF(10f, 7f), new PointF(15f, 12f), new PointF(10f, 17f) });
                        g.DrawLine(p, 15f, 12f, 3f, 12f);
                        break;
                    case "power":
                        g.DrawArc(p, 3f, 4f, 18f, 18f, -50f, 280f);
                        g.DrawLine(p, 12f, 2f, 12f, 12f);
                        break;
                    case "x":
                        g.DrawLine(p, 6f, 6f, 18f, 18f);
                        g.DrawLine(p, 18f, 6f, 6f, 18f);
                        break;
                    case "check":
                        g.DrawLines(p, new[] { new PointF(5f, 12.5f), new PointF(10f, 17.5f), new PointF(19f, 7f) });
                        break;
                    case "info":
                        g.DrawEllipse(p, 2f, 2f, 20f, 20f);
                        g.DrawLine(p, 12f, 16f, 12f, 11.5f);
                        g.DrawLine(p, 12f, 8f, 12.01f, 8f);
                        break;
                    case "wifi":
                        g.DrawArc(p, 2f, 7f, 20f, 20f, 225f, 90f);
                        g.DrawArc(p, 6f, 11f, 12f, 12f, 225f, 90f);
                        g.DrawLine(p, 12f, 20f, 12.01f, 20f);
                        break;
                }
            }
            g.Restore(st);
        }

        // ------------------------------------------------------------------
        // painting
        // ------------------------------------------------------------------
        private void ExFormPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush bg = new SolidBrush(ExPageBg))
                g.FillRectangle(bg, new Rectangle(0, 0, ClientSize.Width, ClientSize.Height));

            ExPaintFrame(g, Point.Empty);
        }

        // ------------------------------------------------------------------
        // window frame: smooth rounded corners + 3px bhagwa gradient border
        // ------------------------------------------------------------------
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        [StructLayout(LayoutKind.Sequential)]
        private struct ExOsVersion
        {
            public int Size, Major, Minor, Build, Platform;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Csd;
        }

        [DllImport("ntdll.dll")]
        private static extern int RtlGetVersion(ref ExOsVersion v);

        private bool exDwmTried, exDwmRound;

        private bool ExTryDwmRound()
        {
            if (exDwmTried) return exDwmRound;
            exDwmTried = true;
            try
            {
                ExOsVersion v = new ExOsVersion();
                v.Size = Marshal.SizeOf(typeof(ExOsVersion));
                if (RtlGetVersion(ref v) != 0 || v.Major < 10 || v.Build < 22000) return exDwmRound = false;
                int pref = 2;   // DWMWCP_ROUND
                exDwmRound = DwmSetWindowAttribute(Handle, 33 /* DWMWA_WINDOW_CORNER_PREFERENCE */, ref pref, sizeof(int)) == 0;
            }
            catch { exDwmRound = false; }
            if (exDwmRound) Invalidate(true);   // repaint the frame with the DWM radius
            return exDwmRound;
        }

        // DWM uses an 8px (logical) radius on Windows 11; our own Region uses CORNER.
        private float ExCornerR()
        {
            return (exDwmRound ? 8f : CORNER) * exK;
        }

        private const float FRAME_W = 3f;

        // Paints the outer frame in form coordinates; `offset` is the top-left of the surface being painted
        // (form = 0,0; header / overlay pass their Location so the frame is continuous over them).
        private void ExPaintFrame(Graphics g, Point offset)
        {
            int W = ClientSize.Width, H = ClientSize.Height;
            if (W < 4 || H < 4) return;
            GraphicsState st = g.Save();
            g.TranslateTransform(-offset.X, -offset.Y);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float R = ExCornerR();
            float bw = FRAME_W * exK;
            Rectangle all = new Rectangle(0, 0, W, H);
            using (LinearGradientBrush br = new LinearGradientBrush(all, ExSaffronD, ExSaffronL, 35f))
            {
                // 1) every pixel outside the rounded edge gets the border colour -> no white specks / stair steps
                using (GraphicsPath edge = ExRoundF(new RectangleF(0, 0, W, H), R))
                using (Region outside = new Region(all))
                {
                    outside.Exclude(edge);
                    g.FillRegion(br, outside);
                }
                // 2) anti-aliased border exactly on the window edge, following the corners
                using (GraphicsPath ring = ExRoundF(new RectangleF(bw / 2f, bw / 2f, W - bw, H - bw), Math.Max(1f, R - bw / 2f)))
                using (Pen pen = new Pen(br, bw))
                {
                    pen.LineJoin = LineJoin.Round;
                    g.DrawPath(pen, ring);
                }
            }
            g.Restore(st);
        }

        private void ExHeaderPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, exHeader.Width, exHeader.Height);

            using (LinearGradientBrush bg = new LinearGradientBrush(r, ExBlueDeep, ExBlueSoft, 0f))
            {
                bg.InterpolationColors = new ColorBlend
                {
                    Positions = new[] { 0f, 0.6f, 1f },
                    Colors = new[] { ExBlueDeep, ExBlue, Color.FromArgb(59, 130, 246) }
                };
                g.FillRectangle(bg, r);
            }
            using (SolidBrush gloss = new SolidBrush(Color.FromArgb(22, 255, 255, 255)))
                g.FillRectangle(gloss, 0, 0, r.Width, (r.Height - ExS(3)) / 2);

            // bhagwa underline
            Rectangle ul = new Rectangle(0, r.Height - ExS(3), r.Width, ExS(3));
            using (LinearGradientBrush ob = new LinearGradientBrush(new Rectangle(ul.X, ul.Y, Math.Max(1, ul.Width), Math.Max(1, ul.Height)), ExSaffronD, ExSaffronL, 0f))
                g.FillRectangle(ob, ul);

            // key badge + "Key Login" (the brand name appears only once, beside the logo in the card)
            int h = r.Height - ExS(3);
            Rectangle badge = new Rectangle(ExS(10), (h - ExS(22)) / 2, ExS(22), ExS(22));
            using (SolidBrush sh = new SolidBrush(Color.FromArgb(45, 0, 0, 0)))
                g.FillEllipse(sh, badge.X, badge.Y + ExS(1), badge.Width, badge.Height);
            using (SolidBrush wb = new SolidBrush(Color.White))
                g.FillEllipse(wb, badge);
            ExIcon(g, "key", new RectangleF(badge.X + ExS(5), badge.Y + ExS(5), ExS(12), ExS(12)), ExSaffronD, 1.8f * exK);

            using (Font tf = ExF("Segoe UI Semibold", 9F))
            {
                Size ts = TextRenderer.MeasureText(g, "Key Login", tf, Size.Empty, TextFormatFlags.NoPadding);
                ExText(g, "Key Login", tf, new Rectangle(badge.Right + ExS(8), (h - ts.Height) / 2, ts.Width + ExS(4), ts.Height),
                    Color.White, TextFormatFlags.Left);
            }

            // the header is a full-width child: repaint the window frame over it so its top corners stay smooth
            ExPaintFrame(g, exHeader.Location);
        }

    // ===== Close "sticker" (same as the ticket popup): a round red X badge whose centre sits on the
    // window's top-right corner, about half outside it. WinForms can't paint outside a form, so it is a
    // tiny owned layered window (WS_EX_LAYERED | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE) with per-pixel alpha.
    // Its click runs exactly the existing close path; the in-header close control is only hidden.
    private StickerWindow stSticker;

    private void StInitSticker(MethodInvoker click)
    {
        if (stSticker != null) return;
        stSticker = new StickerWindow(this, click);
        EventHandler sync = delegate { StSyncSticker(); };
        Move += sync;
        Resize += sync;
        LocationChanged += sync;
        SizeChanged += sync;
        VisibleChanged += sync;
        Activated += sync;
        Shown += sync;
        HandleDestroyed += delegate { if (stSticker != null) stSticker.DropHandle(); };   // recreated on next sync
        FormClosed += delegate { StKillSticker(); };
        Disposed += delegate { StKillSticker(); };
    }

    private void StSyncSticker()
    {
        if (stSticker == null || IsDisposed || Disposing || !IsHandleCreated) return;
        stSticker.Sync(Visible && WindowState != FormWindowState.Minimized);
    }

    private void StKillSticker()
    {
        if (stSticker == null) return;
        stSticker.Dispose();
        stSticker = null;
    }

    private sealed class StickerWindow : NativeWindow, IDisposable
    {
        private const int WS_POPUP = unchecked((int)0x80000000);
        private const int WS_EX_LAYERED = 0x80000, WS_EX_TOOLWINDOW = 0x80, WS_EX_NOACTIVATE = 0x8000000;
        private const int SW_HIDE = 0, SW_SHOWNOACTIVATE = 4;

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        private struct XPoint { public int X, Y; }
        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        private struct XSize { public int CX, CY; }
        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential, Pack = 1)]
        private struct XBlend { public byte Op, Flags, Alpha, Format; }
        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        private struct XTrack { public int cbSize, dwFlags; public IntPtr hwnd; public int dwHoverTime; }

        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr h);
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr h, IntPtr dc);
        [System.Runtime.InteropServices.DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr dc);
        [System.Runtime.InteropServices.DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr dc);
        [System.Runtime.InteropServices.DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr dc, IntPtr o);
        [System.Runtime.InteropServices.DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr o);
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dst, ref XPoint pt, ref XSize sz, IntPtr src, ref XPoint srcPt, int key, ref XBlend blend, int flags);
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr h, int cmd);
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr h);
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern IntPtr SetCapture(IntPtr h);
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern IntPtr SetCursor(IntPtr c);
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern bool TrackMouseEvent(ref XTrack t);

        private readonly Form owner;
        private readonly MethodInvoker click;
        private bool hot, down, tracking, dead;
        private float k = 1f;
        private int size;

        public StickerWindow(Form owner, MethodInvoker click)
        {
            this.owner = owner;
            this.click = click;
        }

        public bool Hot { get { return hot; } set { hot = value; Render(); } }
        public IntPtr Hwnd { get { return Handle; } }

        public void Sync(bool show)
        {
            if (dead) return;
            if (!show)
            {
                if (Handle != IntPtr.Zero) ShowWindow(Handle, SW_HIDE);
                hot = down = false;
                return;
            }
            if (Handle == IntPtr.Zero)
            {
                try { using (Graphics g = Graphics.FromHwnd(owner.Handle)) k = Math.Max(1f, g.DpiX / 96f); }
                catch { k = 1f; }
                // same factor as the popup itself (it can be shrunk to fit a small WorkingArea)
                frmLogin fl = owner as frmLogin;
                if (fl != null && fl.exK > 0.3f) k = fl.exK;
                size = (int)Math.Ceiling(46f * k);          // 32px disc + hover growth + shadow
                CreateParams cp = new CreateParams();
                cp.Caption = "";
                cp.X = 0; cp.Y = 0; cp.Width = size; cp.Height = size;
                cp.Style = WS_POPUP;
                cp.ExStyle = WS_EX_LAYERED | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
                cp.Parent = owner.Handle;                     // = owner for a popup: stays above it, hides/minimises with it
                CreateHandle(cp);
            }
            Render();
            if (!IsWindowVisible(Handle)) ShowWindow(Handle, SW_SHOWNOACTIVATE);
        }

        public void DropHandle()
        {
            if (Handle != IntPtr.Zero) DestroyHandle();
        }

        public void Dispose()
        {
            dead = true;
            DropHandle();
        }

        // Badge centre sits on the owner's top-right corner, (Right - 8, Top + 8) in screen pixels.
        private Point Origin()
        {
            Rectangle ob = owner.Bounds;
            int cx = ob.Right - (int)Math.Round(8f * k), cy = ob.Top + (int)Math.Round(8f * k);
            return new Point(cx - size / 2, cy - size / 2);
        }

        private void Render()
        {
            if (dead || Handle == IntPtr.Zero || size <= 0) return;
            using (Bitmap bmp = new Bitmap(size, size, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.Clear(Color.Transparent);
                    Draw(g);
                }
                IntPtr screen = GetDC(IntPtr.Zero);
                IntPtr mem = CreateCompatibleDC(screen);
                IntPtr hbmp = bmp.GetHbitmap(Color.FromArgb(0));   // 32bpp, premultiplied for UpdateLayeredWindow
                IntPtr old = SelectObject(mem, hbmp);
                try
                {
                    Point o = Origin();
                    XPoint dst = new XPoint { X = o.X, Y = o.Y };
                    XPoint src = new XPoint();
                    XSize sz = new XSize { CX = size, CY = size };
                    XBlend bl = new XBlend { Op = 0, Flags = 0, Alpha = 255, Format = 1 };   // AC_SRC_OVER, AC_SRC_ALPHA
                    UpdateLayeredWindow(Handle, screen, ref dst, ref sz, mem, ref src, 0, ref bl, 2);  // ULW_ALPHA
                }
                finally
                {
                    SelectObject(mem, old);
                    DeleteObject(hbmp);
                    DeleteDC(mem);
                    ReleaseDC(IntPtr.Zero, screen);
                }
            }
        }

        private float Radius() { return (16f + (hot && !down ? 1f : 0f)) * k; }

        private bool InDisc(int x, int y)
        {
            float c = size / 2f, r = Radius() + 1f * k;
            float dx = x - c, dy = y - c;
            return dx * dx + dy * dy <= r * r;
        }

        private void Draw(Graphics g)
        {
            bool h = hot && !down;
            float r = Radius();
            float cx = size / 2f, cy = size / 2f + (down ? k : 0f);
            RectangleF disc = new RectangleF(cx - r, cy - r, r * 2, r * 2);
            if (!down)
            {
                using (SolidBrush s1 = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
                    g.FillEllipse(s1, disc.X - 0.8f * k, disc.Y + 2.6f * k, disc.Width + 1.6f * k, disc.Height + 0.6f * k);
                using (SolidBrush s2 = new SolidBrush(Color.FromArgb(55, 0, 0, 0)))
                    g.FillEllipse(s2, disc.X + 0.4f * k, disc.Y + 1.5f * k, disc.Width - 0.8f * k, disc.Height - 0.4f * k);
            }
            Color red = Color.FromArgb(220, 38, 38);
            using (SolidBrush rb = new SolidBrush(h ? red : Color.White)) g.FillEllipse(rb, disc);
            RectangleF inner = RectangleF.Inflate(disc, -2f * k, -2f * k);
            using (SolidBrush fb = new SolidBrush(down ? Color.FromArgb(153, 27, 27) : h ? Color.White : red)) g.FillEllipse(fb, inner);
            if (!h && !down)
                using (SolidBrush gl = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
                    g.FillEllipse(gl, inner.X + inner.Width * 0.18f, inner.Y + 1.5f * k, inner.Width * 0.64f, inner.Height * 0.42f);
            float a = r * 0.34f;
            using (Pen x = new Pen(h ? red : Color.White, 2.8f * k))
            {
                x.StartCap = LineCap.Round;
                x.EndCap = LineCap.Round;
                g.DrawLine(x, cx - a, cy - a, cx + a, cy + a);
                g.DrawLine(x, cx + a, cy - a, cx - a, cy + a);
            }
        }

        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case 0x0021:   // WM_MOUSEACTIVATE -> never take focus from the popup
                    m.Result = (IntPtr)3;   // MA_NOACTIVATE
                    return;
                case 0x0020:   // WM_SETCURSOR
                    SetCursor(Cursors.Hand.Handle);
                    m.Result = (IntPtr)1;
                    return;
                case 0x0084:   // WM_NCHITTEST: only the disc is clickable, the rest is see-through
                {
                    long lp = m.LParam.ToInt64();
                    int sx = (short)(lp & 0xFFFF), sy = (short)((lp >> 16) & 0xFFFF);
                    Point o = Origin();
                    m.Result = InDisc(sx - o.X, sy - o.Y) ? (IntPtr)1 : (IntPtr)(-1);   // HTCLIENT / HTTRANSPARENT
                    return;
                }
                case 0x0200:   // WM_MOUSEMOVE
                    if (!tracking)
                    {
                        XTrack t = new XTrack { cbSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(XTrack)), dwFlags = 2, hwnd = Handle };
                        tracking = TrackMouseEvent(ref t);
                    }
                    if (!hot) { hot = true; Render(); }
                    m.Result = IntPtr.Zero;
                    return;
                case 0x02A3:   // WM_MOUSELEAVE
                    tracking = false;
                    if (hot || down) { hot = false; down = false; Render(); }
                    return;
                case 0x0201:   // WM_LBUTTONDOWN
                    down = true;
                    SetCapture(Handle);
                    Render();
                    m.Result = IntPtr.Zero;
                    return;
                case 0x0202:   // WM_LBUTTONUP
                {
                    bool was = down;
                    down = false;
                    ReleaseCapture();
                    long lp = m.LParam.ToInt64();
                    int x = (short)(lp & 0xFFFF), y = (short)((lp >> 16) & 0xFFFF);
                    bool inside = InDisc(x, y);
                    hot = inside;
                    Render();
                    if (was && inside && !dead && owner != null && !owner.IsDisposed && owner.IsHandleCreated)
                        owner.BeginInvoke(click);   // exactly the existing btnClose click path
                    m.Result = IntPtr.Zero;
                    return;
                }
            }
            base.WndProc(ref m);
        }
    }

        private void ExClosePaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // repaint the header gradient under the button (transparent panel)
            Rectangle pr = new Rectangle(-exClose.Left, -exClose.Top, Math.Max(1, exHeader.Width), Math.Max(1, exHeader.Height));
            using (LinearGradientBrush bg = new LinearGradientBrush(pr, ExBlueDeep, Color.FromArgb(59, 130, 246), 0f))
            {
                bg.InterpolationColors = new ColorBlend
                {
                    Positions = new[] { 0f, 0.6f, 1f },
                    Colors = new[] { ExBlueDeep, ExBlue, Color.FromArgb(59, 130, 246) }
                };
                g.FillRectangle(bg, 0, 0, exClose.Width, exClose.Height);
            }
            using (SolidBrush gloss = new SolidBrush(Color.FromArgb(22, 255, 255, 255)))
                g.FillRectangle(gloss, 0, 0, exClose.Width, Math.Max(0, (exHeader.Height - ExS(3)) / 2 - exClose.Top));
            int uy = exHeader.Height - ExS(3) - exClose.Top;
            if (uy < exClose.Height)
                using (LinearGradientBrush ob = new LinearGradientBrush(new Rectangle(-exClose.Left, uy, Math.Max(1, exHeader.Width), ExS(3)), ExSaffronD, ExSaffronL, 0f))
                    g.FillRectangle(ob, 0, uy, exClose.Width, ExS(3));
            // keep the bhagwa window frame continuous under the corner badge
            ExPaintFrame(g, new Point(exHeader.Left + exClose.Left, exHeader.Top + exClose.Top));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Round red badge patched on the corner: shadow, white ring, red disc, bold white X.
            // Hover: grows 2px, white disc + red X + red ring. Pressed: dark red, 1px down.
            float k = exK, hv = exPressClose ? 0f : exHoverClose;
            float d = (30f + 2f * hv) * k;
            float cx = Math.Min(exClose.Width, exClose.Height) / 2f, cy = cx + (exPressClose ? k : 0f);
            RectangleF disc = new RectangleF(cx - d / 2f, cy - d / 2f, d, d);
            if (!exPressClose)
            {
                using (SolidBrush s1 = new SolidBrush(Color.FromArgb(34, 0, 0, 0)))
                    g.FillEllipse(s1, disc.X - 0.5f * k, disc.Y + 2.4f * k, disc.Width + k, disc.Height + 0.4f * k);
                using (SolidBrush s2 = new SolidBrush(Color.FromArgb(46, 0, 0, 0)))
                    g.FillEllipse(s2, disc.X + 0.5f * k, disc.Y + 1.4f * k, disc.Width - k, disc.Height - 0.4f * k);
            }
            Color ring = exPressClose ? Color.White : ExMix(Color.White, ExRed, hv);
            Color fill = exPressClose ? ExRedDeep : ExMix(ExRed, Color.White, hv);
            Color glyph = exPressClose ? Color.White : ExMix(Color.White, ExRed, hv);
            using (SolidBrush rb = new SolidBrush(ring)) g.FillEllipse(rb, disc);
            RectangleF inner = RectangleF.Inflate(disc, -2f * k, -2f * k);
            using (SolidBrush fb = new SolidBrush(fill)) g.FillEllipse(fb, inner);
            if (hv < 0.5f && !exPressClose)
                using (SolidBrush gl = new SolidBrush(Color.FromArgb(38, 255, 255, 255)))
                    g.FillEllipse(gl, inner.X + inner.Width * 0.18f, inner.Y + 1.5f * k, inner.Width * 0.64f, inner.Height * 0.42f);
            float a = d * 0.17f;
            using (Pen x = new Pen(glyph, 2.6f * k))
            {
                x.StartCap = LineCap.Round;
                x.EndCap = LineCap.Round;
                g.DrawLine(x, cx - a, cy - a, cx + a, cy + a);
                g.DrawLine(x, cx + a, cy - a, cx - a, cy + a);
            }
        }

        // Left panel colour = the logo PNG's own background (sampled corner pixel, pure black for the
        // current logo), so the logo's square background disappears completely.
        private Color exLogoBg = Color.Empty;

        private Color ExLogoBg()
        {
            if (exLogoBg != Color.Empty) return exLogoBg;
            Color c = Color.Black;
            try
            {
                Bitmap bmp = byteNovaLogoImage as Bitmap;
                if (bmp != null && bmp.Width > 4 && bmp.Height > 4)
                {
                    Color p = bmp.GetPixel(1, 1);
                    if (p.A == 255) c = Color.FromArgb(p.R, p.G, p.B);
                }
            }
            catch { }
            exLogoBg = c;
            return c;
        }

        // "EXPRESS" as a path at em = BRAND_EM * k, bounds at the origin.
        private static GraphicsPath ExWordPath(float k)
        {
            GraphicsPath word = new GraphicsPath();
            using (FontFamily ff = new FontFamily("Segoe UI"))
            {
                FontStyle st = ff.IsStyleAvailable(FontStyle.Bold | FontStyle.Italic) ? FontStyle.Bold | FontStyle.Italic : FontStyle.Bold;
                word.AddString("EXPRESS", ff, (int)st, BRAND_EM * k, PointF.Empty, StringFormat.GenericTypographic);
            }
            RectangleF b = word.GetBounds();
            using (Matrix m = new Matrix())
            {
                m.Translate(-b.X, -b.Y);
                word.Transform(m);
            }
            return word;
        }

        // ------------------------------------------------------------------
        // Logo analysis (once): bounds of the visible mark, the bhagwa swoosh's right end point and
        // the right-most visible pixel per row - all in image pixels, read from the bitmap itself.
        // ------------------------------------------------------------------
        private bool exAnaDone;
        private Rectangle exMark;            // visible mark (E + swoosh)
        private Point exSwooshEnd;           // right-most saturated orange pixel in the lower half
        private int[] exRowRight;            // right-most visible pixel x for each image row (-1 = none)

        private void ExAnalyzeLogo()
        {
            if (exAnaDone) return;
            exAnaDone = true;
            Bitmap bmp = byteNovaLogoImage as Bitmap;
            if (bmp == null) return;
            try
            {
                int W = bmp.Width, H = bmp.Height;
                Rectangle all = new Rectangle(0, 0, W, H);
                System.Drawing.Imaging.BitmapData bd = bmp.LockBits(all, System.Drawing.Imaging.ImageLockMode.ReadOnly,
                    System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                int[] px = new int[bd.Stride / 4 * H];
                Marshal.Copy(bd.Scan0, px, 0, px.Length);
                int stride = bd.Stride / 4;
                bmp.UnlockBits(bd);

                int l = W, t = H, r = -1, b = -1, ex = -1, ey = 0;
                exRowRight = new int[H];
                for (int y = 0; y < H; y++)
                {
                    exRowRight[y] = -1;
                    int row = y * stride;
                    for (int x = 0; x < W; x++)
                    {
                        int c = px[row + x];
                        int R = (c >> 16) & 255, G = (c >> 8) & 255, B = c & 255;
                        int mx = Math.Max(R, Math.Max(G, B));
                        if (mx <= 40) continue;
                        if (x < l) l = x; if (x > r) r = x; if (y < t) t = y; if (y > b) b = y;
                        if (x > exRowRight[y]) exRowRight[y] = x;
                        if (y > H / 2 && x > ex)
                        {
                            int mn = Math.Min(R, Math.Min(G, B));
                            float s = (mx - mn) / (float)mx, v = mx / 255f, h;
                            float d = mx - mn;
                            if (d <= 0) continue;
                            if (mx == R) h = 60f * (((G - B) / d) % 6f);
                            else if (mx == G) h = 60f * ((B - R) / d + 2f);
                            else h = 60f * ((R - G) / d + 4f);
                            if (h < 0) h += 360f;
                            if (h >= 15f && h <= 45f && s > 0.6f && v > 0.6f) { ex = x; ey = y; }
                        }
                    }
                }
                if (r < 0) return;
                exMark = new Rectangle(l, t, r - l + 1, b - t + 1);
                exSwooshEnd = ex >= 0 ? new Point(ex, ey) : new Point(r, t + (b - t) * 2 / 3);
            }
            catch { exRowRight = null; }
        }

        private const float BRAND_CAP = 0.37f;     // text cap height = 37 % of the icon's visible mark height
        private const float BRAND_MAXH = 0.70f;    // icon may use up to 70 % of the panel height

        // Lays the brand out inside the panel: returns the logo image rect and the text origin/em.
        private bool ExBrandLayout(RectangleF lp, float bottomReserve, out RectangleF img, out PointF textAt, out float em)
        {
            img = RectangleF.Empty; textAt = PointF.Empty; em = 0f;
            ExAnalyzeLogo();
            if (byteNovaLogoImage == null || exMark.Width <= 0 || exRowRight == null) return false;

            // Stacked: icon (visible mark) on top, "EXPRESS" centred directly under it.
            float markW = exMark.Width, markH = exMark.Height;
            float ratio;                                             // "EXPRESS" width / height
            using (GraphicsPath wp = ExWordPath(1f)) { RectangleF wb = wp.GetBounds(); ratio = wb.Width / Math.Max(1f, wb.Height); }

            float pad = ExS(10), gapIT = ExS(7);
            float availW = lp.Width - pad * 2;
            float areaTop = lp.Y + pad, areaBottom = lp.Bottom - bottomReserve;      // above the tagline / badge band
            // wordmark: ~88 % of the inner width, capped so it never dominates the icon
            float capPx = (float)Math.Floor(Math.Min(availW * 0.88f / ratio, ExS(30)));
            float textW = ratio * capPx;
            // icon: as large as the width, the 70 % target and the remaining height allow
            float s = Math.Min(availW / markW,
                      Math.Min(BRAND_MAXH * lp.Height, (areaBottom - areaTop) - gapIT - capPx) / markH);
            float mW = markW * s, mH = markH * s;
            float groupH = mH + gapIT + capPx;
            float top = areaTop + Math.Max(0f, ((areaBottom - areaTop) - groupH) / 2f);
            float markLeft = lp.X + (lp.Width - mW) / 2f;
            float ix = (float)Math.Round(markLeft - exMark.Left * s), iy = (float)Math.Round(top - exMark.Top * s);
            img = new RectangleF(ix, iy, (float)Math.Round(byteNovaLogoImage.Width * s), (float)Math.Round(byteNovaLogoImage.Height * s));
            textAt = new PointF((float)Math.Round(lp.X + (lp.Width - textW) / 2f), (float)Math.Round(top + mH + gapIT));
            em = capPx;
            return true;
        }

        private void ExCardPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            RectangleF r = new RectangleF(0.5f, 0.5f, exCard.Width - 2f, exCard.Height - 2f - ExS(2));
            RectangleF lp = new RectangleF(r.X, r.Y, ExS(LEFT_W), r.Height);
            bool brand = e.ClipRectangle.IntersectsWith(Rectangle.Ceiling(lp));     // the greeting tick repaints only the right side

            using (GraphicsPath sh = ExRoundF(new RectangleF(r.X, r.Y + ExS(2), r.Width, r.Height), ExS(12)))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(214, 225, 243)))
                g.FillPath(sb, sh);
            using (GraphicsPath path = ExRoundF(r, ExS(12)))
            {
                using (SolidBrush b = new SolidBrush(Color.White)) g.FillPath(b, path);
                using (Pen pen = new Pen(ExLine, 1f)) g.DrawPath(pen, path);

                if (brand)
                {
                    Region oldClip = g.Clip;
                    g.SetClip(path, CombineMode.Intersect);
                    g.SetClip(lp, CombineMode.Intersect);
                    using (SolidBrush nb = new SolidBrush(ExLogoBg())) g.FillRectangle(nb, lp);   // = logo black

                    RectangleF haze = new RectangleF(lp.X - ExS(30), lp.Bottom - ExS(44), lp.Width + ExS(60), ExS(88));
                    using (GraphicsPath hp = new GraphicsPath())
                    {
                        hp.AddEllipse(haze);
                        using (PathGradientBrush pg = new PathGradientBrush(hp))
                        {
                            pg.CenterColor = Color.FromArgb(54, 30, 64, 175);
                            pg.SurroundColors = new[] { Color.FromArgb(0, 30, 64, 175) };
                            g.FillPath(pg, hp);
                        }
                    }
                    RectangleF edge = new RectangleF(lp.X + 0.5f, lp.Y + 0.5f, lp.Width - 1.5f, lp.Height - 1f);
                    using (GraphicsPath ep = ExRoundF(edge, ExS(11)))
                    {
                        using (Pen g1 = new Pen(Color.FromArgb(26, 59, 130, 246), ExS(7))) g.DrawPath(g1, ep);
                        using (Pen g2 = new Pen(Color.FromArgb(52, 59, 130, 246), ExS(4))) g.DrawPath(g2, ep);
                        using (Pen core = new Pen(Color.FromArgb(96, 165, 250), 1.2f * exK)) g.DrawPath(core, ep);
                    }
                    ExPaintWordmark(g, lp);
                    g.Clip = oldClip;
                }
            }

            ExPaintGreeting(g);

            using (Font sf = ExF("Segoe UI", 7.5F))
                ExText(g, "Sign in with your licence key.", sf,
                    new Rectangle(ExS(EDGE_L), ExS(32), ExS(EDGE_R - EDGE_L), ExS(15)), ExSlate,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            // hint: info icon + two short lines, so it fits the narrow column without clipping
            using (Font hf = ExF("Segoe UI", 7F))
            {
                int iw = ExS(11);
                Rectangle hr = new Rectangle(ExS(EDGE_L) + iw + ExS(6), ExS(155), ExS(EDGE_R - EDGE_L) - iw - ExS(6), ExS(30));
                ExIcon(g, "info", new RectangleF(ExS(EDGE_L), hr.Y + ExS(1), iw, iw), ExSaffron, 1.5f * exK);
                TextRenderer.DrawText(g, "Server se validate hone ke baad software khulega.", hf, hr, ExSlate,
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            }
        }

        // Brand on the black panel: the logo (aspect kept, HighQualityBicubic) and "EXPRESS" resting on
        // the swoosh end, then the tagline and the SECURE / version row.
        private void ExPaintWordmark(Graphics g, RectangleF lp)
        {
            float bottomReserve = ExS(54);
            RectangleF img; PointF at; float capPx;
            bool ok = ExBrandLayout(lp, bottomReserve, out img, out at, out capPx);
            float markBottom = lp.Y + lp.Height / 2f;

            if (ok)
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;
                using (System.Drawing.Imaging.ImageAttributes ia = new System.Drawing.Imaging.ImageAttributes())
                {
                    ia.SetWrapMode(WrapMode.TileFlipXY);
                    g.DrawImage(byteNovaLogoImage, Rectangle.Round(img), 0, 0, byteNovaLogoImage.Width, byteNovaLogoImage.Height, GraphicsUnit.Pixel, ia);
                }
                float s = img.Width / byteNovaLogoImage.Width;
                markBottom = img.Y + exMark.Bottom * s;

                // ---- "EXPRESS": cap height = capPx, starting on the swoosh end ----
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.None;
                using (GraphicsPath word = ExWordPath(1f))
                {
                    RectangleF b0 = word.GetBounds();
                    float sc = capPx / Math.Max(1f, b0.Height);
                    using (Matrix m = new Matrix())
                    {
                        m.Translate(at.X, at.Y);
                        m.Scale(sc, sc);
                        word.Transform(m);
                    }
                    RectangleF wb = word.GetBounds();

                    // glow strictly behind
                    using (Pen g1 = new Pen(Color.FromArgb(28, 96, 165, 250), ExS(5))) { g1.LineJoin = LineJoin.Round; g.DrawPath(g1, word); }
                    using (Pen g2 = new Pen(Color.FromArgb(50, 96, 165, 250), ExS(2.5f))) { g2.LineJoin = LineJoin.Round; g.DrawPath(g2, word); }

                    // subtle 3D depth: darker copies 2px / 1px down-right, behind the face
                    using (Matrix d2 = new Matrix()) using (GraphicsPath deep = (GraphicsPath)word.Clone())
                    {
                        d2.Translate(ExS(2), ExS(2));
                        deep.Transform(d2);
                        using (SolidBrush db = new SolidBrush(Color.FromArgb(15, 23, 42))) g.FillPath(db, deep);
                    }
                    using (Matrix d1 = new Matrix()) using (GraphicsPath mid = (GraphicsPath)word.Clone())
                    {
                        d1.Translate(ExS(1), ExS(1));
                        mid.Transform(d1);
                        using (SolidBrush mb = new SolidBrush(Color.FromArgb(71, 85, 105))) g.FillPath(mb, mid);
                    }

                    // logo-matching metallic silver face (opaque)
                    using (LinearGradientBrush chrome = new LinearGradientBrush(
                        new RectangleF(wb.X, wb.Y - 1, Math.Max(1, wb.Width), wb.Height + 2), Color.White, Color.Silver, 90f))
                    {
                        chrome.InterpolationColors = new ColorBlend
                        {
                            Positions = new[] { 0f, 0.35f, 0.55f, 0.75f, 1f },
                            Colors = new[]
                            {
                                Color.FromArgb(255, 255, 255), Color.FromArgb(226, 232, 240),
                                Color.FromArgb(148, 158, 172), Color.FromArgb(203, 211, 222), Color.FromArgb(236, 240, 245)
                            }
                        };
                        g.FillPath(chrome, word);
                    }
                    using (Pen outline = new Pen(Color.FromArgb(30, 41, 59), 0.85f * exK)) { outline.LineJoin = LineJoin.Round; g.DrawPath(outline, word); }
                    markBottom = Math.Max(markBottom, wb.Bottom + ExS(2));
                }
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            }

            // ---- tagline (spaced caps) if it fits, then SECURE / version ----
            int colX = (int)lp.X, colW = (int)lp.Width;
            using (Font tf = ExF("Segoe UI Semibold", 6F))
            {
                string tag = "PREMIUM TATKAL SOFTWARE";
                int track = Math.Max(1, ExS(1.5f));
                int[] cw = new int[tag.Length];
                int total = 0;
                for (int i = 0; i < tag.Length; i++)
                {
                    cw[i] = TextRenderer.MeasureText(g, tag[i] == ' ' ? "n" : tag[i].ToString(), tf, Size.Empty, TextFormatFlags.NoPadding).Width;
                    total += cw[i] + (i < tag.Length - 1 ? track : 0);
                }
                int th = TextRenderer.MeasureText(g, "P", tf, Size.Empty, TextFormatFlags.NoPadding).Height;
                int badgeY = (int)(lp.Bottom - ExS(28));
                int ty = (int)Math.Round(markBottom + ExS(10));
                if (total <= colW - ExS(16) && ty + th + ExS(6) < badgeY)
                {
                    Rectangle ul = new Rectangle(colX + (colW - ExS(30)) / 2, ty - ExS(6), ExS(30), ExS(2));
                    using (GraphicsPath up = ExRoundF(ul, 1f))
                    using (LinearGradientBrush ub = new LinearGradientBrush(new Rectangle(ul.X - 1, ul.Y, ul.Width + 2, Math.Max(1, ul.Height)), ExSaffronD, ExSaffronL, 0f))
                        g.FillPath(ub, up);
                    int x = colX + (colW - total) / 2;
                    for (int i = 0; i < tag.Length; i++)
                    {
                        if (tag[i] != ' ')
                            ExText(g, tag[i].ToString(), tf, new Rectangle(x, ty, cw[i] + ExS(3), th + 2), Color.FromArgb(253, 186, 116), TextFormatFlags.Left);
                        x += cw[i] + track;
                    }
                }

                using (Font bf = ExF("Segoe UI", 6.5F, FontStyle.Bold))
                using (Font vf = ExF("Segoe UI", 6.5F))
                {
                    string ver = "v" + Program.appversion;
                    Size bs = TextRenderer.MeasureText(g, "SECURE", bf, Size.Empty, TextFormatFlags.NoPadding);
                    Size vs = TextRenderer.MeasureText(g, ver, vf, Size.Empty, TextFormatFlags.NoPadding);
                    int bw = bs.Width + ExS(24), gapv = ExS(8);
                    int bx = colX + (colW - (bw + gapv + vs.Width)) / 2;
                    Rectangle badge = new Rectangle(bx, badgeY, bw, ExS(18));
                    using (GraphicsPath bp = ExRound(badge, badge.Height / 2))
                    {
                        using (SolidBrush b = new SolidBrush(Color.FromArgb(20, 83, 45))) g.FillPath(b, bp);
                        using (Pen p = new Pen(Color.FromArgb(74, 222, 128), 1f)) g.DrawPath(p, bp);
                    }
                    ExIcon(g, "shield", new RectangleF(badge.X + ExS(6), badge.Y + ExS(4), ExS(10), ExS(10)), Color.FromArgb(134, 239, 172), 1.4f * exK);
                    ExText(g, "SECURE", bf, new Rectangle(badge.X + ExS(19), badge.Y, bs.Width + ExS(4), badge.Height),
                        Color.FromArgb(134, 239, 172), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                    ExText(g, ver, vf, new Rectangle(badge.Right + gapv, badge.Y, vs.Width + ExS(4), badge.Height),
                        Color.FromArgb(148, 163, 184), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                }
            }
        }

        // exBrand is hidden in this layout (the logo is painted on the panel); kept for its handlers.
        private void ExBrandPaint(object sender, PaintEventArgs e) { }

        // ------------------------------------------------------------------
        // Animated greeting: type -> caret blink -> waving hand -> hold -> backspace -> pause -> repeat
        // Only the greeting rectangle is invalidated (never the textbox), so the caret fix stays intact.
        // ------------------------------------------------------------------
        private Timer exGreetTimer;
        private readonly System.Diagnostics.Stopwatch exGreetClock = new System.Diagnostics.Stopwatch();
        private string exGreetText = "";
        private int exGreetShown, exGreetPhase;
        private long exGreetPhaseAt;
        private bool exGreetCaret, exGreetHand;
        private float exGreetAngle;
        private const int GREET_Y = 9;

        private static string ExGreetingNow()
        {
            // 05-11 morning, 12-16 afternoon, 17-20 evening, 21-04 night (re-read every loop)
            int h = DateTime.Now.Hour;
            if (h >= 5 && h < 12) return "Good Morning!";
            if (h >= 12 && h < 17) return "Good Afternoon!";
            if (h >= 17 && h < 21) return "Good Evening!";
            return "Good Night!";
        }

        // Crescent moon + two small stars (used instead of the hand for "Good Night!"); rocks gently.
        private void ExPaintMoon(Graphics g, RectangleF r, float angle)
        {
            GraphicsState st = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            PointF c = new PointF(r.X + r.Width / 2f, r.Y + r.Height / 2f);
            g.TranslateTransform(c.X, c.Y);
            g.RotateTransform(angle * 0.5f);
            g.TranslateTransform(-c.X, -c.Y);
            float d = Math.Min(r.Width, r.Height) * 0.86f;
            RectangleF disc = new RectangleF(r.X + (r.Width - d) / 2f - ExS(1), r.Y + (r.Height - d) / 2f, d, d);
            using (GraphicsPath moon = new GraphicsPath())
            using (GraphicsPath cut = new GraphicsPath())
            {
                moon.AddEllipse(disc);
                cut.AddEllipse(new RectangleF(disc.X + d * 0.36f, disc.Y - d * 0.12f, d * 0.92f, d * 0.92f));
                using (Region rg = new Region(moon))
                {
                    rg.Exclude(cut);
                    using (LinearGradientBrush mb = new LinearGradientBrush(disc, Color.FromArgb(253, 224, 71), ExSaffron, 90f))
                        g.FillRegion(mb, rg);
                }
            }
            using (SolidBrush sb = new SolidBrush(ExSaffronD))
            {
                g.FillEllipse(sb, r.Right - ExS(5), r.Y + ExS(2), ExS(3), ExS(3));
                g.FillEllipse(sb, r.Right - ExS(9), r.Y + ExS(9), ExS(2), ExS(2));
            }
            g.Restore(st);
        }

        private Rectangle ExGreetRect()
        {
            using (Font f = ExF("Segoe UI Semibold", 12F))
            {
                int w = TextRenderer.MeasureText("Good Afternoon!", f, Size.Empty, TextFormatFlags.NoPadding).Width;   // longest
                int h = TextRenderer.MeasureText("Gg", f, Size.Empty, TextFormatFlags.NoPadding).Height;
                return new Rectangle(ExS(EDGE_L) - ExS(2), ExS(GREET_Y) - ExS(3), w + ExS(36), Math.Max(h, ExS(22)) + ExS(6));
            }
        }

        private void ExStartGreeting()
        {
            if (exGreetTimer != null) return;
            exGreetText = ExGreetingNow();
            exGreetShown = 0;
            exGreetPhase = 5;   // begin with the short pause
            exGreetClock.Restart();
            exGreetPhaseAt = 0;
            exGreetTimer = new Timer();
            exGreetTimer.Interval = 30;
            exGreetTimer.Tick += ExGreetTick;
            exGreetTimer.Start();
            Disposed += delegate { ExStopGreeting(); };
        }

        private void ExStopGreeting()
        {
            if (exGreetTimer == null) return;
            exGreetTimer.Stop();
            exGreetTimer.Tick -= ExGreetTick;
            exGreetTimer.Dispose();
            exGreetTimer = null;
            exGreetClock.Stop();
        }

        private void ExGreetTick(object sender, EventArgs e)
        {
            if (IsDisposed || exCard == null || exCard.IsDisposed) { ExStopGreeting(); return; }
            long now = exGreetClock.ElapsedMilliseconds, t = now - exGreetPhaseAt;
            int shown = exGreetShown;
            bool hand = false;
            float angle = 0f;

            switch (exGreetPhase)
            {
                case 0:   // typing ~80 ms per char
                    shown = Math.Min(exGreetText.Length, (int)(t / 80) + 1);
                    if (shown >= exGreetText.Length) { exGreetPhase = 1; exGreetPhaseAt = now; }
                    break;
                case 1:   // pause, then the hand appears
                    if (t >= 300) { exGreetPhase = 2; exGreetPhaseAt = now; }
                    break;
                case 2:   // wave: 2.5 waves of +-20 deg around the wrist
                    hand = true;
                    angle = (float)(20.0 * Math.Sin(t / 1100.0 * 2.5 * 2 * Math.PI));
                    if (t >= 1100) { exGreetPhase = 3; exGreetPhaseAt = now; }
                    break;
                case 3:   // hold
                    hand = true;
                    if (t >= 1200) { exGreetPhase = 4; exGreetPhaseAt = now; }
                    break;
                case 4:   // backspace ~45 ms per char
                    shown = Math.Max(0, exGreetText.Length - (int)(t / 45) - 1);
                    if (shown <= 0) { shown = 0; exGreetPhase = 5; exGreetPhaseAt = now; }
                    break;
                case 5:   // pause, then start again (greeting re-read from the clock)
                    if (t >= 400) { exGreetText = ExGreetingNow(); exGreetPhase = 0; exGreetPhaseAt = now; shown = 0; }
                    break;
            }
            bool caret = (now / 530) % 2 == 0;

            if (shown != exGreetShown || caret != exGreetCaret || hand != exGreetHand || Math.Abs(angle - exGreetAngle) > 0.01f)
            {
                exGreetShown = shown;
                exGreetCaret = caret;
                exGreetHand = hand;
                exGreetAngle = angle;
                exCard.Invalidate(ExGreetRect(), false);   // greeting only - never the textbox
            }
        }

        private void ExPaintGreeting(Graphics g)
        {
            Rectangle gr = ExGreetRect();
            using (Font f = ExF("Segoe UI Semibold", 12F))
            {
                string full = exGreetText.Length > 0 ? exGreetText : ExGreetingNow();
                string part = full.Substring(0, Math.Min(full.Length, Math.Max(0, exGreetShown)));
                int x = ExS(EDGE_L), y = ExS(GREET_Y);
                int h = TextRenderer.MeasureText(g, "Gg", f, Size.Empty, TextFormatFlags.NoPadding).Height;
                int w = part.Length == 0 ? 0 : TextRenderer.MeasureText(g, part, f, Size.Empty, TextFormatFlags.NoPadding).Width;
                if (part.Length > 0)
                    ExText(g, part, f, new Rectangle(x, y, w + ExS(4), h + 2), Color.FromArgb(15, 42, 92), TextFormatFlags.Left);

                if (exGreetCaret && !exGreetHand)
                    using (SolidBrush cb = new SolidBrush(ExSaffronD))
                        g.FillRectangle(cb, x + w + ExS(2), y + ExS(2), Math.Max(2, ExS(2)), h - ExS(3));

                if (exGreetHand)
                {
                    RectangleF ir = new RectangleF(x + w + ExS(6), y - ExS(1), ExS(20), ExS(22));
                    if (full == "Good Night!") ExPaintMoon(g, ir, exGreetAngle);
                    else ExPaintHand(g, ir, exGreetAngle);
                }
            }
        }

        // Vector waving hand (GDI+ can't draw colour emoji). Rotates around the wrist.
        private void ExPaintHand(Graphics g, RectangleF r, float angle)
        {
            GraphicsState st = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            PointF wrist = new PointF(r.X + r.Width * 0.45f, r.Bottom);
            g.TranslateTransform(wrist.X, wrist.Y);
            g.RotateTransform(angle);
            g.TranslateTransform(-wrist.X, -wrist.Y);
            float u = r.Width / 20f;
            Color skin = Color.FromArgb(255, 206, 150), line = ExSaffronD;
            // each part filled then outlined, back to front: palm, four fingers, thumb -> fingers read clearly
            using (SolidBrush sb = new SolidBrush(skin))
            using (Pen p = new Pen(line, 1.1f * exK))
            {
                p.LineJoin = LineJoin.Round;
                using (GraphicsPath palm = ExRoundF(new RectangleF(r.X + 4.4f * u, r.Y + 9f * u, 14f * u, 11.5f * u), 4.6f * u))
                { g.FillPath(sb, palm); g.DrawPath(p, palm); }
                float[] fx = { 4.6f, 8.0f, 11.4f, 14.8f };
                float[] fy = { 2.2f, 0.4f, 1.0f, 3.4f };
                float[] fh = { 10f, 11.4f, 11f, 9.4f };
                for (int i = 0; i < 4; i++)
                    using (GraphicsPath fp = ExRoundF(new RectangleF(r.X + fx[i] * u, r.Y + fy[i] * u, 3.3f * u, fh[i] * u), 1.65f * u))
                    {
                        g.FillPath(sb, fp);
                        g.DrawPath(p, fp);
                    }
                // cover the finger bases so the palm reads as one surface
                using (GraphicsPath cover = ExRoundF(new RectangleF(r.X + 5.2f * u, r.Y + 10.4f * u, 12.4f * u, 9.2f * u), 4f * u))
                    g.FillPath(sb, cover);
                using (Matrix tm = new Matrix())
                using (GraphicsPath thumb = ExRoundF(new RectangleF(r.X + 0.6f * u, r.Y + 11f * u, 8.6f * u, 3.4f * u), 1.7f * u))
                {
                    tm.RotateAt(-38f, new PointF(r.X + 5.4f * u, r.Y + 12.8f * u));
                    thumb.Transform(tm);
                    g.FillPath(sb, thumb);
                    g.DrawPath(p, thumb);
                }
            }
            // motion ticks
            using (Pen mt = new Pen(Color.FromArgb(180, ExSaffron), 1.2f * exK))
            {
                mt.StartCap = LineCap.Round; mt.EndCap = LineCap.Round;
                g.DrawArc(mt, r.X + 13f * u, r.Y - 3f * u, 9f * u, 9f * u, -60f, 60f);
            }
            g.Restore(st);
        }

        private void ExFieldPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            float f = exFocusT;
            // outlined box: exactly EDGE_L..EDGE_R in card space, top border leaves room for the notch label
            RectangleF r = new RectangleF(ExS(FIELD_PAD) + 0.5f, ExS(FIELD_NOTCH) + 0.5f,
                panel2.Width - ExS(FIELD_PAD * 2) - 1f, panel2.Height - ExS(FIELD_NOTCH) - ExS(FIELD_PAD) - 1f);

            // focus glow ring
            if (f > 0.01f)
                using (GraphicsPath gp = ExRoundF(RectangleF.Inflate(r, ExS(2.5f), ExS(2.5f)), ExS(11)))
                using (SolidBrush gb = new SolidBrush(Color.FromArgb((int)(52 * f), ExBlueSoft)))
                    g.FillPath(gb, gp);

            using (GraphicsPath path = ExRoundF(r, ExS(9)))
            {
                using (SolidBrush bg = new SolidBrush(ExFieldBg)) g.FillPath(bg, path);
                Color idle = exFieldHover > 0f ? Color.FromArgb(148, 163, 184) : Color.FromArgb(203, 213, 225);
                using (Pen pen = new Pen(ExMix(idle, ExBlueSoft, f), (1.2f + 0.6f * f) * exK))
                    g.DrawPath(pen, path);
            }

            // bhagwa accent that grows along the bottom while focused
            if (f > 0.01f)
            {
                // kept strictly inside the rounded border: clipped to the box path, inset from the corners
                float lw = (r.Width - ExS(28)) * ExEase(f);
                float lx = r.X + (r.Width - lw) / 2f;
                using (GraphicsPath box = ExRoundF(RectangleF.Inflate(r, -ExS(1), -ExS(1)), ExS(8)))
                using (GraphicsPath lp = ExRoundF(new RectangleF(lx, r.Bottom - ExS(1) - ExS(2.5f), lw, ExS(2.5f)), ExS(1.2f)))
                using (LinearGradientBrush lb = new LinearGradientBrush(new RectangleF(lx - 1, r.Bottom - ExS(4), lw + 2, ExS(4)), ExSaffronD, ExSaffronL, 0f))
                {
                    Region old = g.Clip;
                    g.SetClip(box, CombineMode.Intersect);
                    g.FillPath(lb, lp);
                    g.Clip = old;
                }
            }

            // icon centred vertically in the box, centred in the column left of the text
            Color ic = ExMix(Color.FromArgb(120, 136, 160), ExSaffronD, f);
            float isz = ExS(14);
            float colL = r.X, colR = ExS(FIELD_TEXT_X) - ExS(4);
            ExIcon(g, "key", new RectangleF(colL + (colR - colL - isz) / 2f, r.Y + (r.Height - isz) / 2f, isz, isz), ic, 1.9f * exK);
        }

        private void ExFloatPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(ExFieldBg);   // white: on the border it is the notch, raised it sits on the white card
            float t = ExEase(exFloatT);
            float pt = 7F + (7.5F - 7F) * t;
            Color col = ExMix(ExSlate, ExBlueSoft, t);                 // slate on the border, blue when raised
            float pad = 4f * (1f - t);                                  // notch padding fades out when raised
            using (Font f = ExF("Segoe UI", pt, FontStyle.Bold))
                ExText(g, "LICENCE KEY", f, new Rectangle(ExS(pad), 0, exFloat.Width - ExS(pad), exFloat.Height), col,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void ExTogglePaint(object sender, PaintEventArgs e)
        {
            Panel t = (Panel)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            float pos = (t == exRemember) ? exRemPos : exAutoPos;
            RectangleF r = new RectangleF(0.5f, 0.5f, t.Width - 2f, t.Height - 2f);

            using (GraphicsPath path = ExRoundF(r, r.Height / 2f))
            {
                using (LinearGradientBrush on = new LinearGradientBrush(r, ExSaffronD, ExSaffronL, 0f))
                using (SolidBrush off = new SolidBrush(Color.FromArgb(226, 232, 240)))
                {
                    g.FillPath(off, path);
                    if (pos > 0.01f)
                    {
                        Region old = g.Clip;
                        g.SetClip(new RectangleF(r.X, r.Y, r.Width * pos + 1, r.Height + 1), CombineMode.Intersect);
                        g.FillPath(on, path);
                        g.Clip = old;
                    }
                }
                using (Pen border = new Pen(ExMix(Color.FromArgb(203, 213, 225), ExSaffronD, pos), 1f))
                    g.DrawPath(border, path);
            }

            float knob = r.Height - ExS(5);
            float x = r.X + ExS(2.5f) + (r.Width - knob - ExS(5)) * pos;
            float y = r.Y + ExS(2.5f);
            using (SolidBrush sh = new SolidBrush(Color.FromArgb(55, 15, 23, 42)))
                g.FillEllipse(sh, x, y + ExS(1), knob, knob);
            using (SolidBrush kn = new SolidBrush(ExMix(Color.FromArgb(148, 163, 184), Color.White, pos)))
                g.FillEllipse(kn, x, y, knob, knob);
        }

        private void ExStopPaint(object sender, PaintEventArgs e)
        {
            CheckBox c = (CheckBox)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            float bs = ExS(16);
            RectangleF box = new RectangleF(ExS(1), (c.Height - bs) / 2f, bs, bs);
            using (GraphicsPath bp = ExRoundF(box, ExS(4)))
            {
                if (c.Checked)
                {
                    using (LinearGradientBrush b = new LinearGradientBrush(box, ExSaffronL, ExSaffronD, 90f)) g.FillPath(b, bp);
                }
                else
                {
                    using (SolidBrush b = new SolidBrush(exHoverStop > 0f ? Color.FromArgb(255, 247, 237) : Color.White)) g.FillPath(b, bp);
                    using (Pen p = new Pen(exHoverStop > 0f ? ExSaffron : Color.FromArgb(148, 163, 184), 1.3f * exK)) g.DrawPath(p, bp);
                }
            }
            if (c.Checked)
                ExIcon(g, "check", new RectangleF(box.X + ExS(2), box.Y + ExS(2), bs - ExS(4), bs - ExS(4)), Color.White, 2.2f * exK);

            ExText(g, c.Text, c.Font, new Rectangle((int)box.Right + ExS(8), 0, c.Width - (int)box.Right - ExS(8), c.Height),
                c.Checked ? ExSaffronD : ExInk, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void ExSubmitPaint(object sender, PaintEventArgs e)
        {
            Control c = (Control)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            bool on = c.Enabled;
            float h = exHoverSubmit;
            int dy = exPressSubmit ? ExS(1) : 0;
            RectangleF r = new RectangleF(0.5f, 0.5f + dy, c.Width - 2f, c.Height - 2f - ExS(2));

            Color a = ExMix(ExBlueDeep, Color.FromArgb(37, 99, 235), h * 0.6f);
            Color b = ExMix(ExBlueSoft, Color.FromArgb(96, 165, 250), h * 0.5f);
            if (exPressSubmit) { a = ExMix(ExBlueDeep, Color.Black, 0.15f); b = ExBlueDeep; }
            if (!on) { a = Color.FromArgb(148, 175, 222); b = Color.FromArgb(170, 194, 232); }

            if (on && !exPressSubmit)
                using (GraphicsPath sp = ExRoundF(new RectangleF(r.X, r.Y + ExS(2), r.Width, r.Height), ExS(BTN_RADIUS)))
                using (SolidBrush sb = new SolidBrush(Color.FromArgb((int)(45 + 50 * h), 29, 78, 216)))
                    g.FillPath(sb, sp);

            using (GraphicsPath path = ExRoundF(r, ExS(BTN_RADIUS)))
            {
                using (LinearGradientBrush bg = new LinearGradientBrush(r, a, b, 0f)) g.FillPath(bg, path);
                Region old = g.Clip;
                g.SetClip(path, CombineMode.Intersect);
                using (SolidBrush gl = new SolidBrush(Color.FromArgb(28, 255, 255, 255)))
                    g.FillRectangle(gl, r.X, r.Y, r.Width, r.Height / 2f);
                // bhagwa base line on hover
                if (on && h > 0.02f)
                    using (LinearGradientBrush ob = new LinearGradientBrush(new RectangleF(r.X, r.Bottom - ExS(3), r.Width, ExS(3) + 1), ExSaffronD, ExSaffronL, 0f))
                        g.FillRectangle(ob, r.X, r.Bottom - ExS(3) * h, r.Width, ExS(3) * h);
                g.Clip = old;
            }

            using (Font f = ExF("Segoe UI Semibold", 9F))
            {
                string text = "SUBMIT";
                Size ts = TextRenderer.MeasureText(g, text, f, Size.Empty, TextFormatFlags.NoPadding);
                float isz = ExS(15);
                float gw = ts.Width + ExS(10) + isz;
                float x = r.X + (r.Width - gw) / 2f + ExS(3) * h;   // content nudges right on hover
                float cy = r.Y + r.Height / 2f;
                ExText(g, text, f, new Rectangle((int)x, (int)(cy - ts.Height / 2f) - 1, ts.Width + ExS(4), ts.Height + 2), Color.White, TextFormatFlags.Left);
                ExIcon(g, "login", new RectangleF(x + ts.Width + ExS(10), cy - isz / 2f, isz, isz), Color.White, 2.1f * exK);
            }
        }

        private void ExExitPaint(object sender, PaintEventArgs e)
        {
            Control c = (Control)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            float h = exHoverExit;
            int dy = exPressExit ? ExS(1) : 0;
            RectangleF r = new RectangleF(0.5f, 0.5f + dy, c.Width - 2f, c.Height - 2f - ExS(2));

            Color fill = exPressExit ? ExRed : ExMix(Color.White, Color.FromArgb(254, 226, 226), h);
            Color line = exPressExit ? ExRedDeep : ExMix(Color.FromArgb(252, 165, 165), ExRed, h);
            Color fg = exPressExit ? Color.White : ExMix(Color.FromArgb(220, 38, 38), Color.FromArgb(185, 28, 28), h);

            using (GraphicsPath path = ExRoundF(r, ExS(BTN_RADIUS)))
            {
                using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, path);
                using (Pen p = new Pen(line, 1.3f * exK)) g.DrawPath(p, path);
            }

            using (Font f = ExF("Segoe UI Semibold", 9F))
            {
                string text = "EXIT";
                Size ts = TextRenderer.MeasureText(g, text, f, Size.Empty, TextFormatFlags.NoPadding);
                float isz = ExS(14);
                float gw = isz + ExS(8) + ts.Width;
                float x = r.X + (r.Width - gw) / 2f;
                float cy = r.Y + r.Height / 2f;
                ExIcon(g, "power", new RectangleF(x, cy - isz / 2f, isz, isz), fg, 2.1f * exK);
                ExText(g, text, f, new Rectangle((int)(x + isz + ExS(8)), (int)(cy - ts.Height / 2f) - 1, ts.Width + ExS(4), ts.Height + 2), fg, TextFormatFlags.Left);
            }
        }

        // ------------------------------------------------------------------
        // validating overlay (frosted card over the blurred, dimmed form body)
        // ------------------------------------------------------------------
        private void ExLoaderVisibleChanged(object sender, EventArgs e)
        {
            PictureBox box = byteNovaServerLoader;
            if (box == null) return;
            if (box.Visible)
            {
                // the logic centres it; the overlay covers the whole body under the header
                int top = exHeader != null ? exHeader.Height : 0;
                box.Bounds = new Rectangle(0, top, ClientSize.Width, ClientSize.Height - top);
                ExCaptureLoaderBg(box);
                box.BringToFront();
            }
            else if (exLoaderBg != null)
            {
                exLoaderBg.Dispose();
                exLoaderBg = null;
            }
        }

        // Validation really starts once SUBMIT gets disabled; before that (e.g. empty key) the overlay can be dismissed.
        private void ExLoaderClick(object sender, EventArgs e)
        {
            PictureBox box = byteNovaServerLoader;
            if (box == null || !bunifuFlatButton1.Enabled) return;
            Point p = box.PointToClient(Cursor.Position);
            if (!ExLoaderCardRect(box).Contains(p)) box.Visible = false;
        }

        private void ExCaptureLoaderBg(PictureBox box)
        {
            try
            {
                if (exLoaderBg != null) { exLoaderBg.Dispose(); exLoaderBg = null; }
                int w = Math.Max(1, box.Width), h = Math.Max(1, box.Height);
                using (Bitmap full = new Bitmap(w, h))
                {
                    using (Graphics g = Graphics.FromImage(full)) g.Clear(ExPageBg);
                    Rectangle cr = new Rectangle(exCard.Left - box.Left, exCard.Top - box.Top, exCard.Width, exCard.Height);
                    exCard.DrawToBitmap(full, cr);

                    // cheap blur: downscale then upscale
                    int sw = Math.Max(1, w / 6), shh = Math.Max(1, h / 6);
                    using (Bitmap small = new Bitmap(sw, shh))
                    {
                        using (Graphics g = Graphics.FromImage(small))
                        {
                            g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                            g.DrawImage(full, new Rectangle(0, 0, sw, shh));
                        }
                        exLoaderBg = new Bitmap(w, h);
                        using (Graphics g = Graphics.FromImage(exLoaderBg))
                        {
                            g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                            g.PixelOffsetMode = PixelOffsetMode.Half;
                            g.DrawImage(small, new Rectangle(0, 0, w, h));
                        }
                    }
                }
            }
            catch
            {
                exLoaderBg = null;
            }
        }

        private Rectangle ExLoaderCardRect(Control box)
        {
            int cw = Math.Min(box.Width - ExS(28), ExS(312));
            int ch = ExS(176);
            return new Rectangle((box.Width - cw) / 2, (box.Height - ch) / 2, cw, ch);
        }

        private string ExLoaderStatusLine()
        {
            try
            {
                string all = InfoList2 != null ? InfoList2.Text : "";
                if (string.IsNullOrWhiteSpace(all)) return "";
                string[] lines = all.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                return lines.Length > 0 ? lines[lines.Length - 1].Trim().TrimEnd('.') : "";
            }
            catch { return ""; }
        }

        private void ExLoaderPaint(object sender, PaintEventArgs e)
        {
            PictureBox box = (PictureBox)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            if (exLoaderBg != null) g.DrawImageUnscaled(exLoaderBg, 0, 0);
            else g.Clear(ExPageBg);
            using (SolidBrush dim = new SolidBrush(Color.FromArgb(120, 15, 30, 62)))
                g.FillRectangle(dim, 0, 0, box.Width, box.Height);

            float time = Environment.TickCount / 1000f;
            Rectangle card = ExLoaderCardRect(box);
            RectangleF cr = new RectangleF(card.X + 0.5f, card.Y + 0.5f, card.Width - 1f, card.Height - 1f);

            // frosted card with soft shadow
            using (GraphicsPath sp = ExRoundF(new RectangleF(cr.X, cr.Y + ExS(4), cr.Width, cr.Height), ExS(18)))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(70, 2, 6, 23)))
                g.FillPath(sb, sp);
            using (GraphicsPath path = ExRoundF(cr, ExS(18)))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(248, 255, 255, 255))) g.FillPath(b, path);
                using (Pen p = new Pen(Color.FromArgb(220, 228, 240), 1f)) g.DrawPath(p, path);

                // top gradient strip blue -> bhagwa
                Region old = g.Clip;
                g.SetClip(path, CombineMode.Intersect);
                using (LinearGradientBrush tb = new LinearGradientBrush(new RectangleF(cr.X, cr.Y, cr.Width, ExS(4)), ExBlue, ExSaffron, 0f))
                    g.FillRectangle(tb, cr.X, cr.Y, cr.Width, ExS(4));
                g.Clip = old;
            }

            // badge with expanding "radar" pulse rings (no spinner)
            float bcx = cr.X + cr.Width / 2f, bcy = cr.Y + ExS(40);
            float br = ExS(20);
            for (int i = 0; i < 2; i++)
            {
                float ph = ((time * 0.9f) + i * 0.5f) % 1f;
                float rr = br + ExS(14) * ph;
                int alpha = (int)(110 * (1f - ph));
                using (Pen ring = new Pen(Color.FromArgb(alpha, ExSaffron), 2f * exK))
                    g.DrawEllipse(ring, bcx - rr, bcy - rr, rr * 2, rr * 2);
            }
            RectangleF bb = new RectangleF(bcx - br, bcy - br, br * 2, br * 2);
            using (LinearGradientBrush bg = new LinearGradientBrush(bb, ExBlue, ExBlueSoft, 90f))
                g.FillEllipse(bg, bb);
            ExIcon(g, "shield", new RectangleF(bcx - ExS(11), bcy - ExS(11), ExS(22), ExS(22)), Color.White, 2f * exK);

            // title + bouncing dots
            using (Font tf = ExF("Segoe UI Semibold", 12F))
            {
                string title = "Validating key";
                Size ts = TextRenderer.MeasureText(g, title, tf, Size.Empty, TextFormatFlags.NoPadding);
                float dotsW = ExS(24);
                float tx = bcx - (ts.Width + ExS(6) + dotsW) / 2f;
                float ty = cr.Y + ExS(70);
                ExText(g, title, tf, new Rectangle((int)tx, (int)ty, ts.Width + ExS(4), ts.Height + 2), Color.FromArgb(15, 42, 92), TextFormatFlags.Left);
                float dx = tx + ts.Width + ExS(6);
                float baseY = ty + ts.Height * 0.72f;
                for (int i = 0; i < 3; i++)
                {
                    float ph = (float)Math.Sin((time * 7.0) - i * 0.8);
                    float lift = Math.Max(0f, ph) * ExS(4);
                    Color dc = i == 1 ? ExSaffron : ExBlueSoft;
                    float d = ExS(5);
                    using (SolidBrush db = new SolidBrush(Color.FromArgb(150 + (int)(105 * Math.Max(0f, ph)), dc)))
                        g.FillEllipse(db, dx + i * ExS(8), baseY - lift - d / 2f, d, d);
                }
            }

            using (Font mf = ExF("Segoe UI", 8.75F))
                ExText(g, "Please wait, server se response aa raha hai", mf,
                    new Rectangle(card.X + ExS(14), card.Y + ExS(98), card.Width - ExS(28), ExS(18)),
                    ExSlate, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            string status = ExLoaderStatusLine();
            if (status.Length > 0)
                using (Font sf = ExF("Segoe UI", 7.75F))
                    ExText(g, status, sf,
                        new Rectangle(card.X + ExS(14), card.Y + ExS(118), card.Width - ExS(28), ExS(16)),
                        ExBlueSoft, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            // indeterminate progress: two gradient segments sliding at different speeds
            int tw = card.Width - ExS(64);
            RectangleF track = new RectangleF(card.X + (card.Width - tw) / 2f, card.Bottom - ExS(26), tw, ExS(6));
            using (GraphicsPath tp = ExRoundF(track, track.Height / 2f))
            {
                using (SolidBrush tb = new SolidBrush(Color.FromArgb(226, 232, 240))) g.FillPath(tb, tp);
                Region old = g.Clip;
                g.SetClip(tp, CombineMode.Intersect);
                float p1 = (time * 0.55f) % 1f;
                float p2 = (time * 0.55f + 0.55f) % 1f;
                ExSeg(g, track, ExEase(p1) * 1.4f - 0.35f, 0.38f);
                ExSeg(g, track, (p2 * p2) * 1.5f - 0.25f, 0.18f);
                g.Clip = old;
            }

            // overlay spans the full width: keep the window frame continuous over it
            ExPaintFrame(g, box.Location);
        }

        private static void ExSeg(Graphics g, RectangleF track, float startFrac, float lenFrac)
        {
            float x = track.X + track.Width * startFrac;
            float w = track.Width * lenFrac;
            if (x > track.Right || x + w < track.X) return;
            RectangleF s = new RectangleF(x, track.Y, w, track.Height);
            using (GraphicsPath sp = ExRoundF(s, track.Height / 2f))
            using (LinearGradientBrush sb = new LinearGradientBrush(new RectangleF(s.X - 1, s.Y, s.Width + 2, s.Height), ExBlueSoft, ExSaffron, 0f))
                g.FillPath(sb, sp);
        }

        // ------------------------------------------------------------------
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AutoScaleMode = AutoScaleMode.None;

            Size s = new Size((int)(BASE_W * exK), (int)(BASE_H * exK));
            MinimumSize = s;
            MaximumSize = s;
            ClientSize = s;
            CenterToScreen();
            ExApplyRegion();

            // frmLogin_Load (method_4) has set the real switch values by now
            ExSyncToggles();
            exFloatT = ExFloatTarget();
            ExLayoutFloat();

            exBaseRect.Clear();
            ExCaptureBase(this);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ExApplyRegion();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ExStartGreeting();   // starts with its 400 ms pause, i.e. after the fade-in

            ExApplyRegion();
            // re-assert the rounded region for a moment so nothing can override it
            int reassert = 0;
            Timer fix = new Timer();
            fix.Interval = 16;
            fix.Tick += (s, ev) =>
            {
                reassert++;
                ExApplyRegion();
                if (reassert >= 90)
                {
                    fix.Stop();
                    fix.Dispose();
                }
            };
            fix.Start();

            // fade in only (size never changes => no vibration)
            Opacity = 0;
            int step = 0;
            const int total = 8;
            Timer fade = new Timer();
            fade.Interval = 16;
            fade.Tick += (s, ev) =>
            {
                step++;
                Opacity = Math.Min(1.0, step / (double)total);
                if (step >= total)
                {
                    fade.Stop();
                    fade.Dispose();
                    Opacity = 1;
                    ExApplyRegion();
                }
            };
            fade.Start();

            BeginInvoke((Action)(() =>
            {
                txtLogin.Focus();
                txtLogin.Select(txtLogin.Text.Length, 0);
            }));
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (exAnim != null) { exAnim.Stop(); exAnim.Dispose(); exAnim = null; }
            ExStopGreeting();
            if (exLoaderBg != null) { exLoaderBg.Dispose(); exLoaderBg = null; }
            base.OnFormClosed(e);
        }
    }
}
