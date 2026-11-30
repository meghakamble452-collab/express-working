using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QRCoder;

namespace APP_FRAMEWORK
{
    public class frmNotice : Form
    {
        private const int W = 980, H = 610;
        private readonly Rectangle _header = new Rectangle(0, 0, W, 52);
        private readonly Rectangle _body = new Rectangle(18, 66, W - 36, 404);
        private readonly Rectangle _foot = new Rectangle(18, 490, W - 36, 102);
        private readonly Rectangle _close = new Rectangle(W - 46, 14, 24, 24);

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
            Color.FromArgb(90, 200, 245),
            Color.FromArgb(245, 200, 60),
            Color.FromArgb(120, 220, 120),
            Color.FromArgb(245, 120, 190),
            Color.FromArgb(165, 120, 240),
            Color.FromArgb(250, 165, 60),
            Color.FromArgb(90, 150, 245)
        };

        private readonly PictureBox _qr1 = new PictureBox();
        private readonly PictureBox _qr2 = new PictureBox();

        public frmNotice()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(W, H);
            ShowInTaskbar = false;
            TopMost = true;
            BackColor = Color.FromArgb(6, 18, 32);
            KeyPreview = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

            BuildQr(_qr1, 296, 500, "https://expressts.co.in");
            BuildQr(_qr2, 656, 500, "https://wa.me/919999999999");

            Click += (s, e) => Close();
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };
        }

        private void BuildQr(PictureBox pic, int x, int y, string text)
        {
            pic.SetBounds(x, y, 84, 84);
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BackColor = Color.White;
            pic.Click += (s, e) => Close();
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

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var bg = new SolidBrush(Color.FromArgb(6, 18, 32)))
                g.FillRectangle(bg, ClientRectangle);

            using (var hb = new LinearGradientBrush(_header, Color.FromArgb(18, 92, 168), Color.FromArgb(40, 32, 96), LinearGradientMode.Horizontal))
                g.FillRectangle(hb, _header);

            using (var fTitle = new Font("Segoe UI", 13.5F, FontStyle.Bold))
            using (var fSub = new Font("Segoe UI", 11.5F, FontStyle.Regular))
            using (var wb = new SolidBrush(Color.White))
            {
                g.DrawString("Express", fTitle, wb, 18, 11);
                float tw = g.MeasureString("Express", fTitle).Width;
                g.DrawString("  •  IMPORTANT MESSAGE", fSub, wb, 18 + tw, 17);
            }

            using (var penX = new Pen(Color.FromArgb(60, 200, 245), 3.2f))
            {
                g.DrawLine(penX, _close.Left, _close.Top, _close.Right, _close.Bottom);
                g.DrawLine(penX, _close.Right, _close.Top, _close.Left, _close.Bottom);
            }

            using (var fill = new SolidBrush(Color.FromArgb(7, 26, 43)))
            using (var pen = new Pen(Color.FromArgb(60, 200, 245), 1.2f))
            {
                g.FillRectangle(fill, _body);
                g.DrawRectangle(pen, _body);
                g.FillRectangle(fill, _foot);
                g.DrawRectangle(pen, _foot);
            }

            int y = 96;
            for (int i = 0; i < _lines.Length; i++)
            {
                using (var bb = new SolidBrush(_colors[i]))
                {
                    g.FillRectangle(bb, 52, y + 6, 4, 4);
                    g.FillRectangle(bb, 58, y + 6, 4, 4);
                    g.FillRectangle(bb, 52, y + 12, 10, 4);
                }
                using (var f = new Font("Segoe UI", 11.5F, FontStyle.Bold))
                using (var tb = new SolidBrush(_colors[i]))
                {
                    g.DrawString(_lines[i], f, tb, 80, y);
                }
                y += 48;
            }

            using (var lf = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            using (var lb = new SolidBrush(Color.FromArgb(127, 211, 242)))
            using (var sf = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                g.DrawString("JOIN OFFICIAL\r\nWHATSAPP CHANNEL", lf, lb, new RectangleF(40, 510, 240, 70), sf);
                g.DrawString("JOIN OFFICIAL\r\nTELEGRAM CHANNEL", lf, lb, new RectangleF(400, 510, 240, 70), sf);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (_close.Contains(e.Location)) { Close(); return; }
            if (e.Button == MouseButtons.Left)
            {
                Native.ReleaseCapture();
                Native.SendMessage(Handle, 0xA1, (IntPtr)0x2, IntPtr.Zero);
            }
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