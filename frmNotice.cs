using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using QRCoder;

namespace APP_FRAMEWORK
{
    public class frmNotice : Form
    {
        // ---- layout (logical px at 100%, scaled by S()) ----
        private const int W = 940;
        private const int HEAD_H = 64;
        private const int QR = 156;

        // News comes from the admin panel (Panel -> News). Same text format the panel API serves.
        private const string NEWS_URL = "https://expressts.co.in/api/news.php?fmt=txt";

        // channel links: the QR codes are generated from these, so changing a link here changes its QR
        private const string WHATSAPP_URL = "https://whatsapp.com/channel/0029VbDZqA3L2ATuemyjgX2H";
        private const string TELEGRAM_URL = "https://t.me/PROFESSORCHAINAL";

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
        private static readonly Color ImpRed = Color.FromArgb(220, 38, 38);

        // fallback lines (used only if the panel cannot be reached)
        private static readonly string[] FallbackLines =
        {
            "Welcome to Express — Next-Gen Tatkal Engine",
            "Express Is Live & Ready for Fast Ticket Booking",
            "Zindagi mein 'tatkal' faisle aksar badi kamyabi laate hain",
            "Manzil wahi paate hain, jo waqt se pehle chalna jaante hain",
            "Active QR Gateways — IPAY QR, PhonePe QR, Paytm QR",
            "Active UPI Gateways — BHIM UPI, Razorpay UPI",
            "Offer"
        };

        private static readonly Color[] Palette =
        {
            Color.FromArgb(249, 140, 22),   // saffron
            Color.FromArgb(22, 163, 74),    // green
            Color.FromArgb(37, 99, 235),    // blue
            Color.FromArgb(234, 108, 10),   // deep saffron
            Color.FromArgb(124, 58, 237),   // violet
            Color.FromArgb(13, 148, 136),   // teal
            Color.FromArgb(219, 39, 119)    // pink
        };

        // ---- news model ----
        private class Tok
        {
            public string Text;      // text piece (null for icon / tag)
            public Image Img;        // inline icon
            public bool Imp;         // "IMPORTANT" pill
            public bool Bold;
            public Color Col;
            public int W, X, Line;
        }

        private class NItem
        {
            public string Text = "";
            public Color? TextColor, Bg;
            public Color IconColor;
            public bool Bold, Blink, Marquee, Important;
            public string Lead = "";
            public Image LeadImg;
            public List<Tok> Toks = new List<Tok>();
            public int Lines = 1, Height, TextW;
        }

        private class NewsData
        {
            public string List = "check";
            public int Gap = 0, LineH = 22, Size = 14;
            public Color TextColor = Ink;
            public string Chip = "IMPORTANT MESSAGE";
            public bool Divider = true;
            public string IconBase = "";
            public List<NItem> Items = new List<NItem>();
            public Dictionary<string, Image> Images = new Dictionary<string, Image>();
        }

        private NewsData _news;
        private bool _loading = true;

        private readonly PictureBox _qr1 = new PictureBox();
        private readonly PictureBox _qr2 = new PictureBox();

        private readonly float _k = 1f;
        private Rectangle _close;
        private Rectangle _body;
        private Rectangle _card1, _card2;
        private bool _closeHot, _closeDown;

        private readonly System.Windows.Forms.Timer _anim = new System.Windows.Forms.Timer();
        private float _t;             // animation clock (seconds)
        private const float CYCLE = 2.6f;

        public frmNotice()
        {
            try { using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) _k = Math.Max(1f, g.DpiX / 96f); } catch { _k = 1f; }

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = false;
            TopMost = true;
            BackColor = Page;
            KeyPreview = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

            BuildQr(_qr1, WHATSAPP_URL);
            BuildQr(_qr2, TELEGRAM_URL);
            _qr1.Tag = true;    // centre logo: WhatsApp
            _qr2.Tag = false;   // centre logo: Telegram

            Relayout();         // loading size first; real size after news arrives

            _anim.Interval = 30;
            _anim.Tick += (s, e) =>
            {
                _t += _anim.Interval / 1000f;
                if (_t > 3600f) _t = 0f;
                _qr1.Invalidate();
                _qr2.Invalidate();
                // the scanner brackets around each QR breathe, so their frame repaints too
                Invalidate(Rectangle.Inflate(_qr1.Bounds, S(18), S(18)), false);
                Invalidate(Rectangle.Inflate(_qr2.Bounds, S(18), S(18)), false);
                // loading spinner / blinking / moving lines
                if (_loading || NeedsAnim()) Invalidate(_body, false);
            };
            Shown += (s, e) => { _anim.Start(); LoadNews(); };
            FormClosed += (s, e) => _anim.Stop();

            Click += (s, e) => Close();
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };
        }

        private int S(float v) { return (int)Math.Round(v * _k); }

        // ───────────────────────── News loading ─────────────────────────

        private class TimedWebClient : WebClient
        {
            protected override WebRequest GetWebRequest(Uri address)
            {
                WebRequest r = base.GetWebRequest(address);
                if (r != null) r.Timeout = 8000;
                return r;
            }
        }

        private void LoadNews()
        {
            ThreadPool.QueueUserWorkItem(_ =>
            {
                NewsData d = null;
                try
                {
                    ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; // TLS 1.2
                    using (var wc = new TimedWebClient())
                    {
                        wc.Encoding = Encoding.UTF8;
                        string txt = wc.DownloadString(NEWS_URL + "&t=" + DateTime.Now.Ticks);
                        d = Parse(txt);
                        if (d != null && d.IconBase.Length > 0)
                        {
                            foreach (string name in IconNames(d))
                            {
                                try
                                {
                                    byte[] b = wc.DownloadData(d.IconBase + name + ".png");
                                    using (var ms = new MemoryStream(b))
                                    using (Image raw = Image.FromStream(ms))
                                        d.Images[name] = new Bitmap(raw);
                                }
                                catch { }
                            }
                        }
                    }
                }
                catch { d = null; }

                try
                {
                    if (IsDisposed || !IsHandleCreated) return;
                    BeginInvoke((Action)(() => ApplyNews(d)));
                }
                catch { }
            });
        }

        private static IEnumerable<string> IconNames(NewsData d)
        {
            var set = new HashSet<string>();
            foreach (NItem it in d.Items)
            {
                if (it.Lead.Length > 0) set.Add(it.Lead);
                foreach (Match m in Regex.Matches(it.Text, ":([a-z0-9_-]{1,30}):")) set.Add(m.Groups[1].Value);
            }
            return set;
        }

        private static Color? Hex(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length != 7 || s[0] != '#') return null;
            int v;
            if (!int.TryParse(s.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out v)) return null;
            return Color.FromArgb(255, (v >> 16) & 255, (v >> 8) & 255, v & 255);
        }

        private static int Int(string s, int def)
        {
            int v; return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? v : def;
        }

        private static string B64(string s)
        {
            try { return Encoding.UTF8.GetString(Convert.FromBase64String(s)); } catch { return ""; }
        }

        // Format (one record per line, TAB separated):
        //  S  list gap line size color chipB64 divider
        //  U  iconBaseUrl
        //  I  textB64 color icon bg flags lead     (flags: b=bold k=blink m=marquee i=important)
        private static NewsData Parse(string txt)
        {
            if (string.IsNullOrEmpty(txt)) return null;
            var d = new NewsData();
            int n = 0;
            foreach (string raw in txt.Replace("\r", "").Split('\n'))
            {
                if (raw.Length == 0) continue;
                string[] f = raw.Split('\t');
                if (f[0] == "S" && f.Length >= 8)
                {
                    d.List = f[1];
                    d.Gap = Math.Max(0, Math.Min(40, Int(f[2], 0)));
                    d.LineH = Math.Max(16, Math.Min(44, Int(f[3], 22)));
                    d.Size = Math.Max(11, Math.Min(22, Int(f[4], 14)));
                    d.TextColor = Hex(f[5]) ?? Ink;
                    string chip = B64(f[6]);
                    if (chip.Length > 0) d.Chip = chip;
                    d.Divider = f[7] == "1";
                }
                else if (f[0] == "U" && f.Length >= 2)
                {
                    d.IconBase = f[1].Trim();
                }
                else if (f[0] == "I" && f.Length >= 6)
                {
                    var it = new NItem();
                    it.Text = B64(f[1]);
                    if (it.Text.Trim().Length == 0) continue;
                    it.TextColor = Hex(f[2]);
                    it.IconColor = Hex(f[3]) ?? Palette[n % Palette.Length];
                    it.Bg = Hex(f[4]);
                    string fl = f[5];
                    it.Bold = fl.IndexOf('b') >= 0;
                    it.Blink = fl.IndexOf('k') >= 0;
                    it.Marquee = fl.IndexOf('m') >= 0;
                    it.Important = fl.IndexOf('i') >= 0;
                    if (f.Length >= 7) it.Lead = f[6].Trim();
                    d.Items.Add(it);
                    n++;
                }
            }
            return d.Items.Count > 0 ? d : null;
        }

        private static NewsData Fallback()
        {
            var d = new NewsData();
            for (int i = 0; i < FallbackLines.Length; i++)
            {
                var it = new NItem { Text = FallbackLines[i], IconColor = Palette[i % Palette.Length] };
                if (i == 0) { it.Bold = true; it.TextColor = SaffronD; }
                d.Items.Add(it);
            }
            return d;
        }

        private void ApplyNews(NewsData d)
        {
            if (IsDisposed) return;
            _news = d ?? Fallback();
            foreach (NItem it in _news.Items)
            {
                Image li;
                if (it.Lead.Length > 0 && _news.Images.TryGetValue(it.Lead, out li)) it.LeadImg = li;
            }
            _loading = false;
            Relayout();
            Invalidate();
        }

        private bool NeedsAnim()
        {
            if (_news == null) return false;
            foreach (NItem it in _news.Items) if (it.Blink || it.Marquee) return true;
            return false;
        }

        // ───────────────────────── Layout ─────────────────────────

        private Font _fReg, _fBold, _fTag;

        // GDI+ typographic format (no extra padding, trailing spaces counted) so word spacing is normal
        private static readonly StringFormat TypoFmt = MakeTypo();
        private static StringFormat MakeTypo()
        {
            var f = (StringFormat)StringFormat.GenericTypographic.Clone();
            f.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap;
            f.Trimming = StringTrimming.None;
            return f;
        }

        private void MakeFonts()
        {
            float px = (_news != null ? _news.Size : 14) * _k;
            if (_fReg != null) { _fReg.Dispose(); _fBold.Dispose(); _fTag.Dispose(); }
            _fReg = new Font("Segoe UI Semibold", px, FontStyle.Regular, GraphicsUnit.Pixel);
            _fBold = new Font("Segoe UI", px, FontStyle.Bold, GraphicsUnit.Pixel);
            _fTag = new Font("Segoe UI", Math.Max(8f, px * 0.62f), FontStyle.Bold, GraphicsUnit.Pixel);
        }

        private int MarkerW(NItem it)
        {
            if (it.LeadImg != null) return S(28);
            if (_news.List == "none") return 0;
            if (_news.List == "bullet") return S(10);
            return S(28);
        }

        private Rectangle RowRect(int y, int h) { return new Rectangle(_body.X + S(5), y, _body.Width - S(5), h); }

        private int TextLeft(NItem it, Rectangle row)
        {
            int mw = MarkerW(it);
            return row.X + S(20) + mw + (mw > 0 ? S(14) : 0);
        }

        private static readonly Regex Marks = new Regex(@"\*\*(.+?)\*\*|\[#([0-9A-Fa-f]{6})\](.+?)\[/\]|:([a-z0-9_-]{1,30}):");

        // split one line into styled tokens (words keep their trailing space)
        private List<Tok> Tokenize(NItem it, Color baseCol)
        {
            var toks = new List<Tok>();
            if (it.Important) toks.Add(new Tok { Imp = true });
            int last = 0;
            Action<string, bool, Color> addText = (s, b, c) =>
            {
                foreach (Match w in Regex.Matches(s, @"\S+\s*|\s+"))
                    toks.Add(new Tok { Text = w.Value, Bold = b, Col = c });
            };
            foreach (Match m in Marks.Matches(it.Text))
            {
                if (m.Groups[4].Success)
                {
                    Image img;
                    if (!_news.Images.TryGetValue(m.Groups[4].Value, out img)) continue; // unknown icon: keep as text
                    if (m.Index > last) addText(it.Text.Substring(last, m.Index - last), it.Bold, baseCol);
                    toks.Add(new Tok { Img = img });
                }
                else
                {
                    if (m.Index > last) addText(it.Text.Substring(last, m.Index - last), it.Bold, baseCol);
                    if (m.Groups[1].Success) addText(m.Groups[1].Value, true, baseCol);
                    else addText(m.Groups[3].Value, it.Bold, Hex("#" + m.Groups[2].Value) ?? baseCol);
                }
                last = m.Index + m.Length;
            }
            if (last < it.Text.Length) addText(it.Text.Substring(last), it.Bold, baseCol);
            return toks;
        }

        private int TokWidth(Graphics mg, Tok t)
        {
            if (t.Imp) return TextRenderer.MeasureText("IMPORTANT", _fTag, Size.Empty, TextFormatFlags.NoPadding).Width + S(14) + S(6);
            if (t.Img != null) return S(_news.Size + 4) + S(4);
            return (int)Math.Ceiling(mg.MeasureString(t.Text, t.Bold ? _fBold : _fReg, PointF.Empty, TypoFmt).Width);
        }

        private int MeasureBody()
        {
            MakeFonts();
            int lineH = S(_news.LineH);
            int total = S(12);
            using (var bmp = new Bitmap(1, 1))
            using (Graphics mg = Graphics.FromImage(bmp))
            {
            mg.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            for (int i = 0; i < _news.Items.Count; i++)
            {
                NItem it = _news.Items[i];
                Rectangle row = RowRect(0, 10);
                int left = TextLeft(it, row);
                int avail = row.Right - S(22) - left;
                it.Toks = Tokenize(it, it.TextColor ?? _news.TextColor);

                int x = 0, line = 0;
                foreach (Tok t in it.Toks)
                {
                    t.W = TokWidth(mg, t);
                    if (!it.Marquee && x > 0 && x + t.W > avail && (t.Text == null || t.Text.Trim().Length > 0))
                    {
                        line++; x = 0;
                    }
                    if (t.Text != null && x == 0 && t.Text.Trim().Length == 0 && line > 0) { t.W = 0; } // no leading space on wrapped line
                    t.X = x; t.Line = line; x += t.W;
                }
                it.TextW = x;
                it.Lines = line + 1;
                it.Height = Math.Max(it.Lines * lineH, S(28)) + S(12);
                total += it.Height + (i > 0 ? S(_news.Gap) : 0);
            }
            }
            return total + S(12);
        }

        private void Relayout()
        {
            int bodyH = (_loading || _news == null) ? S(170) : 0;
            _close = new Rectangle(S(W - 20 - 38), S(13), S(38), S(38));
            _body = new Rectangle(S(20), S(HEAD_H + 18), S(W - 40), bodyH);
            if (!_loading && _news != null) _body.Height = MeasureBody();

            int footY = _body.Bottom + S(16);
            int cardW = (S(W - 40) - S(16)) / 2;
            int cardH = S(QR + 34);
            _card1 = new Rectangle(S(20), footY, cardW, cardH);
            _card2 = new Rectangle(_card1.Right + S(16), footY, cardW, cardH);
            _qr1.SetBounds(_card1.Right - S(24) - S(QR), _card1.Y + S(17), S(QR), S(QR));
            _qr2.SetBounds(_card2.Right - S(24) - S(QR), _card2.Y + S(17), S(QR), S(QR));

            int h = _card1.Bottom + S(20);
            Rectangle wa = Screen.FromControl(this).WorkingArea;
            ClientSize = new Size(S(W), Math.Min(h, wa.Height - S(10)));
            try
            {
                using (GraphicsPath rp = Round(new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), S(16)))
                    Region = new Region(rp);
            }
            catch { }
            if (Visible) Location = new Point(wa.X + (wa.Width - Width) / 2, wa.Y + Math.Max(0, (wa.Height - Height) / 2));
        }

        // ───────────────────────── QR ─────────────────────────

        private void BuildQr(PictureBox pic, string text)
        {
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

        private static Color A(float alpha, Color c)
        {
            return Color.FromArgb(Math.Max(0, Math.Min(255, (int)alpha)), c.R, c.G, c.B);
        }

        // Modern scan animation, one cycle every CYCLE seconds:
        //  1) a brand-coloured beam (white-hot core + fading trail) sweeps top -> bottom,
        //  2) then two "scan done" ripples ring out from the centre logo.
        // The WhatsApp / Telegram logo always sits in the middle of its QR.
        private void QrScanPaint(object sender, PaintEventArgs e)
        {
            Control c = (Control)sender;
            bool wa = c.Tag is bool && (bool)c.Tag;
            Color brand = wa ? WaGreen : TgBlue;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = c.Width, h = c.Height;
            float p = (_t % CYCLE) / CYCLE;
            const float SWEEP = 0.62f;

            if (p < SWEEP)
            {
                float q = p / SWEEP;
                float ly = Ease(q) * h;
                float fade = Math.Max(0f, Math.Min(1f, Math.Min(q / 0.12f, (1f - q) / 0.2f)));

                float trail = h * 0.40f;
                RectangleF band = new RectangleF(0, ly - trail, w, trail);
                using (var lg = new LinearGradientBrush(new RectangleF(0, band.Y - 1, w, band.Height + 2),
                    A(0, brand), A(80 * fade, brand), 90f))
                    g.FillRectangle(lg, band);

                using (var gl = new SolidBrush(A(45 * fade, brand)))
                    g.FillRectangle(gl, 0, ly - S(5), w, S(10));

                using (var lp = new LinearGradientBrush(new RectangleF(0, ly - 2, w, 4), brand, brand, 0f))
                {
                    lp.InterpolationColors = new ColorBlend
                    {
                        Colors = new[] { A(0, brand), A(255 * fade, brand), A(255 * fade, Color.White), A(255 * fade, brand), A(0, brand) },
                        Positions = new[] { 0f, 0.18f, 0.5f, 0.82f, 1f }
                    };
                    g.FillRectangle(lp, 0, ly - S(1.5f), w, Math.Max(2, S(3)));
                }
            }

            int ls = (int)(Math.Min(w, h) * 0.24f);
            Rectangle lr = new Rectangle((w - ls) / 2, (h - ls) / 2, ls, ls);
            Rectangle plate = Rectangle.Inflate(lr, S(4), S(4));

            if (p >= SWEEP)
            {
                float q = (p - SWEEP) / (1f - SWEEP);
                for (int i = 0; i < 2; i++)
                {
                    float rq = (q - i * 0.3f) / 0.7f;
                    if (rq <= 0f || rq >= 1f) continue;
                    float rad = plate.Width / 2f + rq * ls * 0.95f;
                    using (var rp = new Pen(A(170 * (1f - rq), brand), Math.Max(1.5f, S(2.2f) * (1f - rq * 0.5f))))
                        g.DrawEllipse(rp, w / 2f - rad, h / 2f - rad, rad * 2, rad * 2);
                }
            }

            using (GraphicsPath pp = Round(plate, S(9)))
            {
                g.FillPath(Brushes.White, pp);
                using (var pe = new Pen(A(60, brand), 1f)) g.DrawPath(pe, pp);
            }
            using (var lb = new LinearGradientBrush(lr,
                Color.FromArgb(Math.Min(255, brand.R + 40), Math.Min(255, brand.G + 40), Math.Min(255, brand.B + 40)), brand, 90f))
                g.FillEllipse(lb, lr);
            if (wa) DrawChatGlyph(g, lr); else DrawPlaneGlyph(g, lr);
        }

        private static float Ease(float t) { return t * t * (3f - 2f * t); }

        // ───────────────────────── Paint ─────────────────────────

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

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

                string chip = _news != null ? _news.Chip : "IMPORTANT MESSAGE";
                Size cs = TextRenderer.MeasureText(chip, fChip, Size.Empty, TextFormatFlags.NoPadding);
                Rectangle cr = new Rectangle(tx + ts.Width + S(12), (hr.Height - S(4) - S(24)) / 2, cs.Width + S(22), S(24));
                using (GraphicsPath cp = Round(cr, cr.Height / 2))
                {
                    using (var cb = new SolidBrush(Color.FromArgb(46, Saffron))) g.FillPath(cb, cp);
                    using (var cpn = new Pen(Color.FromArgb(170, SaffronL), 1f)) g.DrawPath(cpn, cp);
                }
                TextRenderer.DrawText(g, chip, fChip, cr, SaffronL,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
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

            if (_loading || _news == null) { PaintLoading(g); return; }

            Region keep = g.Clip;
            g.SetClip(_body, CombineMode.Intersect);
            var oldHint = g.TextRenderingHint;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            int lineH = S(_news.LineH);
            int y = _body.Y + S(12);
            bool blinkOff = ((int)(_t * 2f)) % 2 == 1;

            for (int i = 0; i < _news.Items.Count; i++)
            {
                NItem it = _news.Items[i];
                if (i > 0) y += S(_news.Gap);
                Rectangle row = RowRect(y, it.Height);
                Color ac = it.IconColor;

                if (_news.Divider && i > 0)
                    using (var dp = new Pen(Color.FromArgb(236, 241, 250), 1f))
                        g.DrawLine(dp, row.X + S(20), row.Y - (_news.Gap > 0 ? S(_news.Gap) / 2 : 0), row.Right - S(22), row.Y - (_news.Gap > 0 ? S(_news.Gap) / 2 : 0));

                // highlight background
                if (it.Bg.HasValue)
                {
                    Rectangle hl = new Rectangle(row.X + S(10), row.Y + S(2), row.Width - S(24), row.Height - S(4));
                    using (GraphicsPath hp = Round(hl, S(8)))
                    using (var hb = new SolidBrush(it.Bg.Value))
                        g.FillPath(hb, hp);
                }

                // marker: line icon / tick / number / bullet
                int firstLineMid = row.Y + S(6) + lineH / 2;
                if (it.Lines == 1) firstLineMid = row.Y + row.Height / 2;
                Rectangle tile = new Rectangle(row.X + S(20), firstLineMid - S(14), S(28), S(28));
                if (it.LeadImg != null)
                {
                    g.DrawImage(it.LeadImg, Rectangle.Inflate(tile, -S(2), -S(2)));
                }
                else if (_news.List == "check" || _news.List == "number")
                {
                    using (GraphicsPath tp = Round(tile, S(8)))
                    using (var tb = new SolidBrush(Color.FromArgb(32, ac)))
                        g.FillPath(tb, tp);
                    if (_news.List == "check")
                    {
                        using (var cp = new Pen(ac, Math.Max(1.8f, S(2.2f))) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                            g.DrawLines(cp, new[]
                            {
                                new PointF(tile.X + tile.Width * 0.28f, tile.Y + tile.Height * 0.52f),
                                new PointF(tile.X + tile.Width * 0.44f, tile.Y + tile.Height * 0.68f),
                                new PointF(tile.X + tile.Width * 0.73f, tile.Y + tile.Height * 0.34f)
                            });
                    }
                    else
                    {
                        using (var nf = new Font("Segoe UI", 12f * _k, FontStyle.Bold, GraphicsUnit.Pixel))
                            TextRenderer.DrawText(g, (i + 1).ToString(), nf, tile, ac,
                                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    }
                }
                else if (_news.List == "bullet")
                {
                    using (var db = new SolidBrush(ac))
                        g.FillEllipse(db, row.X + S(21), firstLineMid - S(4), S(8), S(8));
                }

                // text
                int left = TextLeft(it, row);
                int right = row.Right - S(22);
                int textTop = it.Lines == 1 ? row.Y + (row.Height - lineH) / 2 : row.Y + S(6);
                if (!(it.Blink && blinkOff))
                {
                    if (it.Marquee)
                    {
                        Region before = g.Clip;
                        g.SetClip(new Rectangle(left, row.Y, right - left, row.Height), CombineMode.Intersect);
                        int span = it.TextW + (right - left);
                        int off = (right - left) - (int)((_t * S(70)) % Math.Max(1, span));
                        DrawToks(g, it, left + off, textTop, lineH);
                        g.Clip = before;
                    }
                    else
                    {
                        DrawToks(g, it, left, textTop, lineH);
                    }
                }
                y += it.Height;
            }
            g.TextRenderingHint = oldHint;
            g.Clip = keep;
        }

        private void DrawToks(Graphics g, NItem it, int left, int top, int lineH)
        {
            foreach (Tok t in it.Toks)
            {
                if (t.W <= 0) continue;
                int x = left + t.X, ly = top + t.Line * lineH;
                if (t.Imp)
                {
                    int th = Math.Max(S(16), (int)(lineH * 0.72f));
                    Rectangle pr = new Rectangle(x, ly + (lineH - th) / 2, t.W - S(6), th);
                    using (GraphicsPath pp = Round(pr, S(4)))
                    using (var pb = new SolidBrush(ImpRed))
                        g.FillPath(pb, pp);
                    TextRenderer.DrawText(g, "IMPORTANT", _fTag, pr, Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                }
                else if (t.Img != null)
                {
                    int sz = S(_news.Size + 4);
                    g.DrawImage(t.Img, new Rectangle(x + S(1), ly + (lineH - sz) / 2, sz, sz));
                }
                else
                {
                    Font f = t.Bold ? _fBold : _fReg;
                    float fy = ly + (lineH - f.GetHeight()) / 2f;
                    using (var tb = new SolidBrush(t.Col))
                        g.DrawString(t.Text, f, tb, x, fy, TypoFmt);
                }
            }
        }

        // 12 dots in a circle + "Loading latest updates..."
        private void PaintLoading(Graphics g)
        {
            int cx = _body.X + _body.Width / 2, cy = _body.Y + _body.Height / 2 - S(14);
            float r = S(20);
            for (int i = 0; i < 12; i++)
            {
                double ang = i * Math.PI / 6 - Math.PI / 2;
                float phase = (float)((_t * 1.2 - i / 12.0) % 1.0);
                if (phase < 0) phase += 1f;
                int alpha = (int)(60 + 195 * (1f - phase));
                float dot = S(3.2f) + (1f - phase) * S(1.6f);
                using (var b = new SolidBrush(Color.FromArgb(alpha, i % 2 == 0 ? Saffron : NavyB)))
                    g.FillEllipse(b, cx + (float)Math.Cos(ang) * r - dot, cy + (float)Math.Sin(ang) * r - dot, dot * 2, dot * 2);
            }
            using (var f = new Font("Segoe UI Semibold", 13f * _k, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                int dots = ((int)(_t * 3f)) % 4;
                TextRenderer.DrawText(g, "Loading latest updates" + new string('.', dots), f,
                    new Rectangle(_body.X, cy + S(30), _body.Width, S(24)), Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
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
            Rectangle ic = new Rectangle(card.X + S(22), card.Y + (card.Height - S(44)) / 2, S(44), S(44));
            using (var ib = new LinearGradientBrush(ic, Color.FromArgb(Math.Min(255, accent.R + 40), Math.Min(255, accent.G + 40), Math.Min(255, accent.B + 40)), accent, 90f))
                g.FillEllipse(ib, ic);
            if (whatsapp) DrawChatGlyph(g, ic); else DrawPlaneGlyph(g, ic);

            int tx = ic.Right + S(12);
            int tw = qr.Left - S(22) - tx;
            // channel title: 14px, shrunk a step at a time if it would not fit whole
            float titlePx = 14f;
            while (titlePx > 10f)
            {
                using (var probe = new Font("Segoe UI", titlePx * _k, FontStyle.Bold, GraphicsUnit.Pixel))
                    if (TextRenderer.MeasureText(title, probe, Size.Empty, TextFormatFlags.NoPadding).Width <= tw) break;
                titlePx -= 0.5f;
            }
            using (var f1 = new Font("Segoe UI Semibold", 10f * _k, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var f2 = new Font("Segoe UI", titlePx * _k, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var f3 = new Font("Segoe UI", 11f * _k, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                int h1 = TextRenderer.MeasureText("A", f1).Height, h2 = TextRenderer.MeasureText("A", f2).Height, h3 = TextRenderer.MeasureText("A", f3).Height;
                int ty = card.Y + (card.Height - (h1 + h2 + h3 + S(6))) / 2;
                TextFormatFlags tf = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
                TextRenderer.DrawText(g, "JOIN OFFICIAL", f1, new Rectangle(tx, ty, tw, h1), Muted, tf);
                TextRenderer.DrawText(g, title, f2, new Rectangle(tx, ty + h1, tw, h2), accent, tf);
                TextRenderer.DrawText(g, "Phone se QR scan karo", f3, new Rectangle(tx, ty + h1 + h2 + S(6), tw, h3), Muted, tf);
            }

            // saffron scanner brackets around the QR
            float breathe = (float)(Math.Sin(_t * Math.PI * 2 / 1.4) * 0.5 + 0.5);
            int off = S(6) + (int)Math.Round(breathe * S(4));
            Rectangle fr = Rectangle.Inflate(qr.Bounds, off, off);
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
            if (disposing)
            {
                try { _anim.Stop(); _anim.Dispose(); } catch { }
                try { if (_fReg != null) { _fReg.Dispose(); _fBold.Dispose(); _fTag.Dispose(); } } catch { }
                try { if (_news != null) foreach (Image im in _news.Images.Values) im.Dispose(); } catch { }
            }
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
