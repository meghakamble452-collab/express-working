using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QRCoder;

namespace APP_FRAMEWORK
{
    public class frmNotice : Form
    {
        // ---- layout (logical px at 100%, scaled by S()) ----
        private const int W = 940, H = 612;
        private const int HEAD_H = 64;
        private const int ROW_H = 44;
        private const int QR = 120;

        // ---- Express palette: navy + bhagwa (saffron) ----
        private static readonly Color NavyA = Color.FromArgb(10, 22, 52);
        private static readonly Color NavyB = Color.FromArgb(24, 50, 112);
        private static readonly Color Saffron = Color.FromArgb(249, 140, 22);
        private static readonly Color SaffronL = Color.FromArgb(253, 186, 92);
        private static readonly Color SaffronD = Color.FromArgb(214, 96, 4);
        private static readonly Color Ink = Color.FromArgb(15, 34, 78);
        private static readonly Color Muted = Color.FromArgb(100, 116, 139);
        private static readonly Color Page = Color.FromArgb(241, 245, 252);
        private static readonly Color Edge = Color.FromArgb(214, 225, 242);
        private static readonly Color WaGreen = Color.FromArgb(22, 163, 74);
        private static readonly Color TgBlue = Color.FromArgb(29, 140, 214);

        private readonly string[] _lines =
        {
            "Welcome in Express Premium Tatkal Software",
            "Slot Proxy Update Done",
            "Now you Can Book Tickets with Slot Proxy with chrome , edge and Brave browsers",
            "Express is Now ready for Ticket Booking",
            "Working QR Getway- IPAY QR , PHONEPE QR , PAYTM QR",
            "Working UPI Getway- BHIM UPI , RAZORPAY UPI,",
            "Working UPI Byapss- Freecharge UPI Byapss"
        };

        private readonly Color[] _colors =
        {
            Color.FromArgb(249, 140, 22),   // saffron
            Color.FromArgb(22, 163, 74),    // green
            Color.FromArgb(37, 99, 235),    // blue
            Color.FromArgb(234, 108, 10),   // deep saffron
            Color.FromArgb(124, 58, 237),   // violet
            Color.FromArgb(13, 148, 136),   // teal
            Color.FromArgb(219, 39, 119)    // pink
        };

        private readonly PictureBox _qr1 = new PictureBox();
        private readonly PictureBox _qr2 = new PictureBox();

        private readonly float _k = 1f;
        private Rectangle _close;
        private Rectangle _body;
        private Rectangle _card1, _card2;
        private bool _closeHot, _closeDown;

        private readonly Timer _anim = new Timer();
        private float _scan;          // 0..1 position of the scan line
        private int _scanDir = 1;

        public frmNotice()
        {
            try { using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) _k = Math.Max(1f, g.DpiX / 96f); } catch { _k = 1f; }

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(S(W), S(H));
            ShowInTaskbar = false;
            TopMost = true;
            BackColor = Page;
            KeyPreview = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

            _close = new Rectangle(S(W - 20 - 38), S(13), S(38), S(38));
            _body = new Rectangle(S(20), S(HEAD_H + 18), S(W - 40), S(_lines.Length * ROW_H + 24));
            int footY = _body.Bottom + S(16);
            int cardW = (S(W - 40) - S(16)) / 2;
            int cardH = S(QR + 36);
            _card1 = new Rectangle(S(20), footY, cardW, cardH);
            _card2 = new Rectangle(_card1.Right + S(16), footY, cardW, cardH);

            BuildQr(_qr1, _card1.Right - S(18) - S(QR), _card1.Y + S(18), "https://expressts.co.in");
            BuildQr(_qr2, _card2.Right - S(18) - S(QR), _card2.Y + S(18), "https://wa.me/919999999999");

            try
            {
                using (GraphicsPath rp = Round(new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), S(16)))
                    Region = new Region(rp);
            }
            catch { }

            _anim.Interval = 30;
            _anim.Tick += (s, e) =>
            {
                _scan += 0.018f * _scanDir;
                if (_scan >= 1f) { _scan = 1f; _scanDir = -1; }
                else if (_scan <= 0f) { _scan = 0f; _scanDir = 1; }
                _qr1.Invalidate();
                _qr2.Invalidate();
            };
            Shown += (s, e) => _anim.Start();
            FormClosed += (s, e) => _anim.Stop();

            Click += (s, e) => Close();
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };
        }

        private int S(float v) { return (int)Math.Round(v * _k); }

        private void BuildQr(PictureBox pic, int x, int y, string text)
        {
            pic.SetBounds(x, y, S(QR), S(QR));
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BackColor = Color.White;
            pic.Cursor = Cursors.Hand;
            pic.Click += (s, e) => Close();
            pic.Paint += QrScanPaint;
            Controls.Add(pic);
            try
            {
                using (var gen = new QRCodeGenerator())
                using (var data = gen.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q))
                using (var qr = new QRCode(data))
                {
                    pic.Image = qr.GetGraphic(4);
                }
            }
            catch
            {
                var bmp = new Bitmap(84, 84);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    g.DrawRectangle(Pens.Black, 2, 2, 80, 80);
                }
                pic.Image = bmp;
            }
        }

        // saffron laser line sweeping over the QR, with a soft glow trailing behind it
        private void QrScanPaint(object sender, PaintEventArgs e)
        {
            Control c = (Control)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int pad = S(6);
            int h = c.Height - pad * 2;
            int ly = pad + (int)(h * Ease(_scan));
            int glow = S(26);

            Rectangle tr = _scanDir > 0
                ? new Rectangle(0, ly - glow, c.Width, glow)
                : new Rectangle(0, ly, c.Width, glow);
            if (tr.Height > 1)
            {
                using (var lg = new LinearGradientBrush(new Rectangle(tr.X, tr.Y - 1, tr.Width, tr.Height + 2),
                    _scanDir > 0 ? Color.FromArgb(0, Saffron) : Color.FromArgb(70, Saffron),
                    _scanDir > 0 ? Color.FromArgb(70, Saffron) : Color.FromArgb(0, Saffron), 90f))
                    g.FillRectangle(lg, tr);
            }

            using (var lp = new LinearGradientBrush(new Rectangle(0, ly - 1, c.Width, 3),
                Color.FromArgb(40, SaffronD), Color.FromArgb(40, SaffronD), 0f))
            {
                ColorBlend cb = new ColorBlend
                {
                    Colors = new[] { Color.FromArgb(0, SaffronD), SaffronD, Saffron, SaffronD, Color.FromArgb(0, SaffronD) },
                    Positions = new[] { 0f, 0.15f, 0.5f, 0.85f, 1f }
                };
                lp.InterpolationColors = cb;
                g.FillRectangle(lp, 0, ly - S(1), c.Width, Math.Max(2, S(3)));
            }
        }

        private static float Ease(float t) { return t * t * (3f - 2f * t); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (var bg = new SolidBrush(Page))
                g.FillRectangle(bg, ClientRectangle);

            PaintHeader(g);
            PaintBody(g);
            PaintCard(g, _card1, _qr1, WaGreen, "WHATSAPP CHANNEL", true);
            PaintCard(g, _card2, _qr2, TgBlue, "TELEGRAM CHANNEL", false);

            // window outline
            using (GraphicsPath op = Round(new Rectangle(0, 0, ClientSize.Width - 1, ClientSize.Height - 1), S(16)))
            using (var pen = new Pen(Color.FromArgb(150, 172, 210), 1.2f))
                g.DrawPath(pen, op);
        }

        private void PaintHeader(Graphics g)
        {
            Rectangle hr = new Rectangle(0, 0, ClientSize.Width, S(HEAD_H));
            using (var hb = new LinearGradientBrush(hr, NavyA, NavyB, LinearGradientMode.Horizontal))
                g.FillRectangle(hb, hr);

            // bhagwa accent strip under the header
            Rectangle strip = new Rectangle(0, hr.Bottom - S(4), hr.Width, S(4));
            using (var sb = new LinearGradientBrush(new Rectangle(strip.X - 1, strip.Y, strip.Width + 2, strip.Height), SaffronD, SaffronL, LinearGradientMode.Horizontal))
                g.FillRectangle(sb, strip);

            // badge with "!" (notice)
            Rectangle badge = new Rectangle(S(20), S(14), S(36), S(36));
            using (GraphicsPath bp = Round(badge, S(10)))
            using (var bb = new LinearGradientBrush(badge, SaffronL, SaffronD, 90f))
                g.FillPath(bb, bp);
            using (var wp = new Pen(Color.White, Math.Max(2f, S(2.6f))) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawLine(wp, badge.X + badge.Width / 2f, badge.Y + S(9), badge.X + badge.Width / 2f, badge.Y + S(21));
                g.FillEllipse(Brushes.White, badge.X + badge.Width / 2f - S(1.8f), badge.Y + S(25), S(3.6f), S(3.6f));
            }

            using (var fTitle = new Font("Segoe UI", 16f * _k, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var fChip = new Font("Segoe UI Semibold", 11f * _k, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                int tx = badge.Right + S(12);
                Size ts = TextRenderer.MeasureText("Express", fTitle);
                TextRenderer.DrawText(g, "Express", fTitle, new Rectangle(tx, 0, ts.Width + S(4), hr.Height - S(4)), Color.White,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

                string chip = "IMPORTANT MESSAGE";
                Size cs = TextRenderer.MeasureText(chip, fChip, Size.Empty, TextFormatFlags.NoPadding);
                Rectangle cr = new Rectangle(tx + ts.Width + S(12), (hr.Height - S(4) - S(24)) / 2, cs.Width + S(22), S(24));
                using (GraphicsPath cp = Round(cr, cr.Height / 2))
                {
                    using (var cb = new SolidBrush(Color.FromArgb(46, Saffron))) g.FillPath(cb, cp);
                    using (var cpn = new Pen(Color.FromArgb(170, SaffronL), 1f)) g.DrawPath(cpn, cp);
                }
                TextRenderer.DrawText(g, chip, fChip, cr, SaffronL,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            }

            PaintClose(g);
        }

        private void PaintClose(Graphics g)
        {
            Rectangle r = _close;
            if (_closeDown) r.Offset(0, 1);

            Color fill = _closeDown ? Color.FromArgb(185, 28, 28)
                       : _closeHot ? Color.FromArgb(220, 38, 38)
                       : Color.FromArgb(34, 255, 255, 255);
            using (GraphicsPath p = Round(r, S(10)))
            {
                if (_closeHot && !_closeDown)
                    using (GraphicsPath sp = Round(new Rectangle(r.X, r.Y + S(2), r.Width, r.Height), S(10)))
                    using (var sb = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                        g.FillPath(sb, sp);
                using (var b = new SolidBrush(fill)) g.FillPath(b, p);
                using (var pen = new Pen(_closeHot ? Color.FromArgb(120, 255, 255, 255) : Color.FromArgb(60, 255, 255, 255), 1f))
                    g.DrawPath(pen, p);
            }

            float m = r.Width * 0.33f;
            using (var xp = new Pen(Color.White, Math.Max(2f, S(2.4f))) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawLine(xp, r.X + m, r.Y + m, r.Right - m, r.Bottom - m);
                g.DrawLine(xp, r.Right - m, r.Y + m, r.X + m, r.Bottom - m);
            }
        }

        private void PaintBody(Graphics g)
        {
            using (GraphicsPath sp = Round(new Rectangle(_body.X, _body.Y + S(3), _body.Width, _body.Height), S(14)))
            using (var sb = new SolidBrush(Color.FromArgb(18, 20, 50, 110)))
                g.FillPath(sb, sp);
            using (GraphicsPath p = Round(_body, S(14)))
            {
                g.FillPath(Brushes.White, p);
                using (var pen = new Pen(Edge, 1f)) g.DrawPath(pen, p);

                // saffron spine on the left of the card
                Region old = g.Clip;
                g.SetClip(p, CombineMode.Intersect);
                using (var lb = new LinearGradientBrush(new Rectangle(_body.X, _body.Y - 1, S(5), _body.Height + 2), SaffronL, SaffronD, 90f))
                    g.FillRectangle(lb, _body.X, _body.Y, S(5), _body.Height);
                g.Clip = old;
            }

            using (var f0 = new Font("Segoe UI Semibold", 15f * _k, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var f = new Font("Segoe UI Semibold", 14f * _k, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                int y = _body.Y + S(12);
                for (int i = 0; i < _lines.Length; i++)
                {
                    Rectangle row = new Rectangle(_body.X + S(5), y, _body.Width - S(5), S(ROW_H));
                    Color ac = _colors[i % _colors.Length];

                    if (i > 0)
                        using (var dp = new Pen(Color.FromArgb(236, 241, 250), 1f))
                            g.DrawLine(dp, row.X + S(64), row.Y, row.Right - S(22), row.Y);

                    // icon tile with a check mark
                    Rectangle tile = new Rectangle(row.X + S(20), row.Y + (row.Height - S(28)) / 2, S(28), S(28));
                    using (GraphicsPath tp = Round(tile, S(8)))
                    using (var tb = new SolidBrush(Color.FromArgb(32, ac)))
                        g.FillPath(tb, tp);
                    using (var cp = new Pen(ac, Math.Max(1.8f, S(2.2f))) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                        g.DrawLines(cp, new[]
                        {
                            new PointF(tile.X + tile.Width * 0.28f, tile.Y + tile.Height * 0.52f),
                            new PointF(tile.X + tile.Width * 0.44f, tile.Y + tile.Height * 0.68f),
                            new PointF(tile.X + tile.Width * 0.73f, tile.Y + tile.Height * 0.34f)
                        });

                    Rectangle tr = new Rectangle(tile.Right + S(16), row.Y, row.Right - tile.Right - S(36), row.Height);
                    TextRenderer.DrawText(g, _lines[i], i == 0 ? f0 : f, tr, i == 0 ? SaffronD : Ink,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                    y += S(ROW_H);
                }
            }
        }

        private void PaintCard(Graphics g, Rectangle card, PictureBox qr, Color accent, string title, bool whatsapp)
        {
            using (GraphicsPath sp = Round(new Rectangle(card.X, card.Y + S(3), card.Width, card.Height), S(14)))
            using (var sb = new SolidBrush(Color.FromArgb(18, 20, 50, 110)))
                g.FillPath(sb, sp);
            using (GraphicsPath p = Round(card, S(14)))
            {
                g.FillPath(Brushes.White, p);
                Region old = g.Clip;
                g.SetClip(p, CombineMode.Intersect);
                Rectangle wash = new Rectangle(card.X, card.Y, card.Width / 2, card.Height);
                using (var wb = new LinearGradientBrush(new Rectangle(wash.X - 1, wash.Y, wash.Width + 2, wash.Height),
                    Color.FromArgb(22, accent), Color.FromArgb(0, accent), LinearGradientMode.Horizontal))
                    g.FillRectangle(wb, wash);
                using (var lb = new SolidBrush(accent))
                    g.FillRectangle(lb, card.X, card.Y, S(5), card.Height);
                g.Clip = old;
                using (var pen = new Pen(Edge, 1f)) g.DrawPath(pen, p);
            }

            // channel icon
            Rectangle ic = new Rectangle(card.X + S(26), card.Y + (card.Height - S(52)) / 2, S(52), S(52));
            using (var ib = new LinearGradientBrush(ic, Color.FromArgb(Math.Min(255, accent.R + 40), Math.Min(255, accent.G + 40), Math.Min(255, accent.B + 40)), accent, 90f))
                g.FillEllipse(ib, ic);
            if (whatsapp) DrawChatGlyph(g, ic); else DrawPlaneGlyph(g, ic);

            using (var f1 = new Font("Segoe UI Semibold", 11f * _k, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var f2 = new Font("Segoe UI", 17f * _k, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var f3 = new Font("Segoe UI", 12f * _k, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                int tx = ic.Right + S(16);
                int tw = qr.Left - S(20) - tx;
                int h1 = TextRenderer.MeasureText("A", f1).Height, h2 = TextRenderer.MeasureText("A", f2).Height, h3 = TextRenderer.MeasureText("A", f3).Height;
                int ty = card.Y + (card.Height - (h1 + h2 + h3 + S(6))) / 2;
                TextFormatFlags tf = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
                TextRenderer.DrawText(g, "JOIN OFFICIAL", f1, new Rectangle(tx, ty, tw, h1), Muted, tf);
                TextRenderer.DrawText(g, title, f2, new Rectangle(tx, ty + h1, tw, h2), accent, tf);
                TextRenderer.DrawText(g, "Phone se QR scan karo", f3, new Rectangle(tx, ty + h1 + h2 + S(6), tw, h3), Muted, tf);
            }

            // saffron scanner brackets around the QR
            Rectangle fr = Rectangle.Inflate(qr.Bounds, S(7), S(7));
            int L = S(16);
            using (var bp = new Pen(Saffron, Math.Max(2f, S(3f))) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawLines(bp, new[] { new Point(fr.X, fr.Y + L), new Point(fr.X, fr.Y), new Point(fr.X + L, fr.Y) });
                g.DrawLines(bp, new[] { new Point(fr.Right - L, fr.Y), new Point(fr.Right, fr.Y), new Point(fr.Right, fr.Y + L) });
                g.DrawLines(bp, new[] { new Point(fr.X, fr.Bottom - L), new Point(fr.X, fr.Bottom), new Point(fr.X + L, fr.Bottom) });
                g.DrawLines(bp, new[] { new Point(fr.Right - L, fr.Bottom), new Point(fr.Right, fr.Bottom), new Point(fr.Right, fr.Bottom - L) });
            }
        }

        private void DrawChatGlyph(Graphics g, Rectangle ic)
        {
            float cx = ic.X + ic.Width / 2f, cy = ic.Y + ic.Height / 2f, r = ic.Width * 0.26f;
            using (var wp = new Pen(Color.White, Math.Max(2f, S(2.4f))) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawArc(wp, cx - r, cy - r, r * 2, r * 2, 130, 310);
                g.DrawLines(wp, new[]
                {
                    new PointF(cx + r * (float)Math.Cos(130 * Math.PI / 180), cy + r * (float)Math.Sin(130 * Math.PI / 180)),
                    new PointF(cx - r * 1.05f, cy + r * 1.05f),
                    new PointF(cx + r * (float)Math.Cos(80 * Math.PI / 180) - r * 0.55f, cy + r * (float)Math.Sin(80 * Math.PI / 180))
                });
            }
            using (var dot = new SolidBrush(Color.White))
                for (int i = -1; i <= 1; i++)
                    g.FillEllipse(dot, cx + i * r * 0.5f - S(1.6f), cy - S(1.6f), S(3.2f), S(3.2f));
        }

        private void DrawPlaneGlyph(Graphics g, Rectangle ic)
        {
            float x = ic.X, y = ic.Y, w = ic.Width;
            PointF a = new PointF(x + w * 0.24f, y + w * 0.50f);
            PointF b = new PointF(x + w * 0.76f, y + w * 0.28f);
            PointF c = new PointF(x + w * 0.62f, y + w * 0.74f);
            PointF m = new PointF(x + w * 0.47f, y + w * 0.57f);
            using (var wb = new SolidBrush(Color.White))
                g.FillPolygon(wb, new[] { a, b, c, m });
            using (var sb = new SolidBrush(Color.FromArgb(70, 0, 40, 90)))
                g.FillPolygon(sb, new[] { m, b, new PointF(x + w * 0.47f, y + w * 0.70f) });
        }

        private static GraphicsPath Round(Rectangle r, int rad)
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

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool hot = _close.Contains(e.Location);
            if (hot != _closeHot)
            {
                _closeHot = hot;
                Cursor = hot ? Cursors.Hand : Cursors.Default;
                Invalidate(Rectangle.Inflate(_close, S(4), S(6)));
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_closeHot)
            {
                _closeHot = false;
                Cursor = Cursors.Default;
                Invalidate(Rectangle.Inflate(_close, S(4), S(6)));
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (_close.Contains(e.Location))
            {
                // click effect: show the pressed button for a moment, then close as before
                _closeDown = true;
                Invalidate(Rectangle.Inflate(_close, S(4), S(6)));
                Update();
                System.Threading.Thread.Sleep(110);
                Close();
                return;
            }
            if (e.Button == MouseButtons.Left)
            {
                Native.ReleaseCapture();
                Native.SendMessage(Handle, 0xA1, (IntPtr)0x2, IntPtr.Zero);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { try { _anim.Stop(); _anim.Dispose(); } catch { } }
            base.Dispose(disposing);
        }

        private static class Native
        {
            [System.Runtime.InteropServices.DllImport("user32.dll")]
            public static extern bool ReleaseCapture();
            [System.Runtime.InteropServices.DllImport("user32.dll")]
            public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        }
    }
}
