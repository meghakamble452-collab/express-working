using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using APP_FRAMEWORK;
using Bunifu.Framework.UI;
using NEXUS.Properties;
using SeleniumUndetectedChromeDriver;

namespace NEXUS.IRCommDLL;

public class frmAdharOTP : Form
{
    private static readonly IntPtr intptr_0 = new IntPtr(-1);

    internal string string_0;

    internal UndetectedChromeDriver driver;

    internal clsMain clsMain1;

    private string otp_;

    private int counter = 90;

    internal string Aadharnumber;

    private IContainer components;

    private BunifuElipse bunifuElipse_0;

    private Panel PanelHelder;

    private BunifuImageButton btnClose;

    internal Label tktname;

    private Button Submit;

    private TextBox textotp;

    private Label label1;

    private System.Windows.Forms.Timer timer1;

    private Button btnResend;

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool SetWindowPos(IntPtr intptr_1, IntPtr intptr_2, int int_0, int int_1, int int_2, int int_3, uint uint_0);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    internal static extern IntPtr GetFocus();

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern bool SetForegroundWindow(IntPtr intptr_1);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetParent(IntPtr intptr_1, IntPtr intptr_2);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern int GetClassName(IntPtr intptr_1, StringBuilder stringBuilder_0, int int_0);

    public frmAdharOTP()
    {
        InitializeComponent();
        ApplyByteNovaTheme();
    }


    // ===================== design only (Express theme) - no logic in this block =====================

    private bool exCloseHot, exCloseDown;
    private Button exHotBtn, exDownBtn;
    private System.Windows.Forms.Timer exSpin;
    private float exSpinAngle;

    private static readonly Color ExNavy = Color.FromArgb(41, 37, 36);      // warm dark text (no blue)
    private static readonly Color ExHeadL = Color.FromArgb(214, 96, 4);     // ticket card header colours
    private static readonly Color ExHeadR = Color.FromArgb(248, 158, 44);
    private static readonly Color ExNavy2 = Color.FromArgb(68, 64, 60);
    private static readonly Color ExSaffron = Color.FromArgb(249, 115, 22);
    private static readonly Color ExSaffronDark = Color.FromArgb(234, 88, 12);
    private static readonly Color ExLine = Color.FromArgb(231, 222, 214);

    private static readonly Rectangle ExOtpBox = new Rectangle(176, 50, 142, 40);

    private void ApplyByteNovaTheme()
    {
        SuspendLayout();

        ClientSize = new Size(330, 176);
        BackColor = Color.White;
        ForeColor = ExNavy;
        FormBorderStyle = FormBorderStyle.None;
        bunifuElipse_0.ElipseRadius = 10;
        DoubleBuffered = true;

        // ---- header ----
        PanelHelder.Dock = DockStyle.None;
        PanelHelder.SetBounds(0, 0, 330, 40);
        PanelHelder.BackColor = ExHeadL;
        typeof(Panel).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(PanelHelder, true, null);
        PanelHelder.Paint -= ByteNovaHeaderPaint;
        PanelHelder.Paint += ByteNovaHeaderPaint;

        tktname.Dock = DockStyle.None;
        tktname.AutoSize = false;
        tktname.SetBounds(22, 0, 250, 37);
        tktname.ForeColor = Color.White;
        tktname.BackColor = Color.Transparent;
        tktname.Font = new Font("Segoe UI Semibold", 10.5F);
        tktname.TextAlign = ContentAlignment.MiddleLeft;

        btnClose.SetBounds(330 - 8 - 30, 6, 30, 25);
        btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnClose.BackColor = Color.Transparent;
        btnClose.Image = null;
        btnClose.ImageActive = null;
        btnClose.Zoom = 0;
        btnClose.Paint -= ByteNovaClosePaint;
        btnClose.Paint += ByteNovaClosePaint;
        btnClose.MouseEnter += delegate { exCloseHot = true; btnClose.Invalidate(); };
        btnClose.MouseLeave += delegate { exCloseHot = false; exCloseDown = false; btnClose.Invalidate(); };
        btnClose.MouseDown += delegate { exCloseDown = true; btnClose.Invalidate(); };
        btnClose.MouseUp += delegate { exCloseDown = false; btnClose.Invalidate(); };
        btnClose.BringToFront();

        // ---- status (left) ----
        label1.AutoSize = false;
        label1.SetBounds(36, 50, 136, 22);
        label1.TextAlign = ContentAlignment.MiddleLeft;
        label1.ForeColor = ExNavy2;
        label1.BackColor = Color.Transparent;
        label1.Font = new Font("Segoe UI Semibold", 10F);

        // ---- OTP box (right) ----
        textotp.BorderStyle = BorderStyle.None;
        textotp.BackColor = Color.White;
        textotp.ForeColor = ExNavy;
        textotp.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        textotp.TextAlign = HorizontalAlignment.Center;
        textotp.SetBounds(ExOtpBox.X + 8, ExOtpBox.Y + (ExOtpBox.Height - textotp.PreferredHeight) / 2, ExOtpBox.Width - 16, textotp.PreferredHeight);
        textotp.Enter += delegate { Invalidate(); };
        textotp.Leave += delegate { Invalidate(); };

        // ---- buttons ----
        Submit.SetBounds(176, 96, 142, 34);
        StyleByteNovaButton(Submit, ExSaffron);
        Submit.Text = "SUBMIT OTP";

        btnResend.SetBounds(12, 136, 306, 32);
        StyleByteNovaButton(btnResend, ExSaffron);

        Paint -= ByteNovaFormPaint;
        Paint += ByteNovaFormPaint;

        // small spinner next to the status text (animation only)
        exSpin = new System.Windows.Forms.Timer();
        exSpin.Interval = 50;
        exSpin.Tick += delegate
        {
            if (IsDisposed) return;
            exSpinAngle = (exSpinAngle + 24f) % 360f;
            Invalidate(new Rectangle(10, 50, 24, 24));
        };
        exSpin.Start();
        FormClosed += delegate { exSpin.Stop(); exSpin.Dispose(); };

        ResumeLayout(false);
        Invalidate();
    }

    private void StyleByteNovaButton(Button b, Color back)
    {
        if (b == null) return;
        b.BackColor = Color.White;
        b.ForeColor = Color.White;
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Color.White;
        b.FlatAppearance.MouseDownBackColor = Color.White;
        b.Font = new Font("Segoe UI Semibold", 9.5F);
        b.UseVisualStyleBackColor = false;
        b.Cursor = Cursors.Hand;
        b.Paint -= ExButtonPaint;
        b.Paint += ExButtonPaint;
        Button bb = b;
        b.MouseEnter += delegate { exHotBtn = bb; bb.Invalidate(); };
        b.MouseLeave += delegate { if (exHotBtn == bb) exHotBtn = null; if (exDownBtn == bb) exDownBtn = null; bb.Invalidate(); };
        b.MouseDown += delegate { exDownBtn = bb; bb.Invalidate(); };
        b.MouseUp += delegate { exDownBtn = null; bb.Invalidate(); };
        b.EnabledChanged += delegate { bb.Invalidate(); };
    }

    private void ByteNovaHeaderPaint(object sender, PaintEventArgs e)
    {
        Rectangle r = PanelHelder.ClientRectangle;
        if (r.Width <= 0 || r.Height <= 0) return;
        Graphics g = e.Graphics;
        const int strip = 3;
        // same orange ribbon as the ticket card header
        using (LinearGradientBrush br = new LinearGradientBrush(new Rectangle(0, 0, r.Width + 1, r.Height), ExHeadL, ExHeadR, LinearGradientMode.Horizontal))
            g.FillRectangle(br, 0, 0, r.Width, r.Height - strip);
        using (SolidBrush shine = new SolidBrush(Color.FromArgb(22, 255, 255, 255)))
            g.FillRectangle(shine, 0, 0, r.Width, (r.Height - strip) / 2);
        using (SolidBrush sb = new SolidBrush(Color.FromArgb(154, 52, 18)))
            g.FillRectangle(sb, 0, r.Height - strip, r.Width, strip);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (SolidBrush deco = new SolidBrush(Color.FromArgb(16, 255, 255, 255)))
            g.FillEllipse(deco, r.Width - 120, -45, 130, 130);
        using (SolidBrush ab = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
        using (GraphicsPath ap = ExRoundF(new RectangleF(11, (r.Height - strip - 16) / 2f, 4, 16), 2))
            g.FillPath(ab, ap);
    }

    private void ByteNovaClosePaint(object sender, PaintEventArgs e)
    {
        Rectangle cr = btnClose.ClientRectangle;
        if (cr.Width <= 0 || cr.Height <= 0) return;
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        RectangleF r = new RectangleF(0.5f, 0.5f, cr.Width - 1.5f, cr.Height - 1.5f);
        if (exCloseDown) r.Offset(0, 1);
        // red close, same as the ticket card header
        Color fill = exCloseDown ? Color.FromArgb(185, 28, 28) : exCloseHot ? Color.FromArgb(239, 68, 68) : Color.FromArgb(220, 38, 38);
        using (GraphicsPath p = ExRoundF(r, 6))
        {
            using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
            using (Pen bp = new Pen(Color.FromArgb(70, 255, 255, 255), 1f)) g.DrawPath(bp, p);
        }
        float cx = r.X + r.Width / 2f, cy = r.Y + r.Height / 2f, k = 4.5f;
        using (Pen xp = new Pen(Color.White, 1.8f))
        {
            xp.StartCap = xp.EndCap = LineCap.Round;
            g.DrawLine(xp, cx - k, cy - k, cx + k, cy + k);
            g.DrawLine(xp, cx + k, cy - k, cx - k, cy + k);
        }
    }

    private void ExButtonPaint(object sender, PaintEventArgs e)
    {
        Button b = (Button)sender;
        Graphics g = e.Graphics;
        g.Clear(Color.White);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        bool on = b.Enabled;
        bool hot = on && exHotBtn == b, down = on && exDownBtn == b;
        RectangleF r = new RectangleF(1f, 1f, b.Width - 2.5f, b.Height - 3f);
        if (down) r.Offset(0, 1);
        Color text;
        bool primary = b == Submit;
        using (GraphicsPath p = ExRoundF(r, 8))
        {
            if (!on)
            {
                // waiting state (e.g. resend countdown): soft card + progress bar
                using (SolidBrush fb = new SolidBrush(Color.FromArgb(250, 247, 244))) g.FillPath(fb, p);
                using (Pen bp = new Pen(ExLine, 1f)) g.DrawPath(bp, p);
                if (b == btnResend)
                {
                    float frac = Math.Max(0f, Math.Min(1f, counter / 90f));
                    RectangleF bar = new RectangleF(r.X + 10, r.Bottom - 5, (r.Width - 20) * frac, 2.5f);
                    if (bar.Width > 1)
                        using (SolidBrush pb = new SolidBrush(ExSaffron)) g.FillRectangle(pb, bar);
                }
                text = Color.FromArgb(120, 113, 108);
            }
            else if (primary)
            {
                if (!down)
                    using (GraphicsPath sp = ExRoundF(new RectangleF(r.X, r.Y + 2, r.Width, r.Height), 8))
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(hot ? 60 : 35, ExSaffronDark)))
                        g.FillPath(sb, sp);
                Color c1 = down ? ExSaffronDark : hot ? Color.FromArgb(251, 146, 60) : ExSaffron;
                Color c2 = down ? Color.FromArgb(194, 65, 12) : hot ? ExSaffron : ExSaffronDark;
                using (LinearGradientBrush lb = new LinearGradientBrush(new RectangleF(r.X, r.Y - 1, r.Width, r.Height + 2), c1, c2, 90f))
                    g.FillPath(lb, p);
                using (Pen hp = new Pen(Color.FromArgb(60, 255, 255, 255), 1f))
                    g.DrawLine(hp, r.X + 9, r.Y + 1.2f, r.Right - 9, r.Y + 1.2f);
                text = Color.White;
            }
            else
            {
                // secondary (ReSend OTP when active): soft saffron card with saffron outline
                using (SolidBrush fb = new SolidBrush(down ? Color.FromArgb(254, 215, 170) : hot ? Color.FromArgb(255, 237, 213) : Color.FromArgb(255, 247, 237)))
                    g.FillPath(fb, p);
                using (Pen bp = new Pen(hot ? ExSaffronDark : ExSaffron, 1.4f))
                    g.DrawPath(bp, p);
                text = Color.FromArgb(194, 65, 12);
            }
        }

        // icon + text, centred together
        Size ts = TextRenderer.MeasureText(g, b.Text, b.Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        const int icon = 14, gap = 7;
        int tw = icon + gap + ts.Width;
        float x0 = r.X + (r.Width - tw) / 2f, cy = r.Y + r.Height / 2f;
        using (Pen ip = new Pen(text, 1.8f))
        {
            ip.StartCap = ip.EndCap = LineCap.Round;
            ip.LineJoin = LineJoin.Round;
            if (primary)
            {
                g.DrawLines(ip, new[] { new PointF(x0 + 1, cy), new PointF(x0 + 5.5f, cy + 4.5f), new PointF(x0 + 13, cy - 4.5f) });
            }
            else if (!on)
            {
                g.DrawEllipse(ip, x0, cy - 7, 14, 14);
                g.DrawLines(ip, new[] { new PointF(x0 + 7, cy - 3.5f), new PointF(x0 + 7, cy), new PointF(x0 + 10, cy + 2) });
            }
            else
            {
                g.DrawArc(ip, x0 + 1, cy - 6, 12, 12, -60, 300);
                g.DrawLines(ip, new[] { new PointF(x0 + 13.5f, cy - 7), new PointF(x0 + 13.5f, cy - 2.5f), new PointF(x0 + 9, cy - 2.5f) });
            }
        }
        TextRenderer.DrawText(g, b.Text, b.Font, new Point((int)Math.Round(x0 + icon + gap), (int)Math.Round(cy - ts.Height / 2f)), text,
            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
    }

    private void ByteNovaFormPaint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // spinner (status)
        RectangleF sr = new RectangleF(14, 54, 15, 15);
        using (Pen track = new Pen(Color.FromArgb(254, 215, 170), 2.4f))
            g.DrawEllipse(track, sr);
        using (Pen arc = new Pen(ExSaffron, 2.4f))
        {
            arc.StartCap = arc.EndCap = LineCap.Round;
            g.DrawArc(arc, sr, exSpinAngle, 100);
        }

        // hint under the status
        using (Font hf = new Font("Segoe UI", 8F))
            TextRenderer.DrawText(g, "Auto-fills when received", hf, new Rectangle(36, 72, 140, 16), Color.FromArgb(120, 113, 108),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

        // Aadhaar chip
        if (!string.IsNullOrEmpty(Aadharnumber))
        {
            RectangleF chip = new RectangleF(14, 100, 150, 26);
            using (GraphicsPath cp = ExRoundF(chip, 13))
            {
                using (SolidBrush cb = new SolidBrush(Color.FromArgb(255, 247, 237))) g.FillPath(cb, cp);
                using (Pen cpn = new Pen(Color.FromArgb(253, 186, 116), 1f)) g.DrawPath(cpn, cp);
            }
            using (Font cf = new Font("Segoe UI Semibold", 8.5F))
                TextRenderer.DrawText(g, "Aadhaar  " + new string((char)0x2022, 4) + " " + (Aadharnumber.Length > 4 ? Aadharnumber.Substring(Aadharnumber.Length - 4) : Aadharnumber), cf, Rectangle.Round(chip), ExSaffronDark,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }

        // OTP input box
        DrawByteNovaCard(g, ExOtpBox, textotp.Focused ? ExSaffron : ExLine);

        // outer border (follows the rounded window corners)
        using (GraphicsPath op = ExRoundF(new RectangleF(0.5f, 0.5f, ClientSize.Width - 1.5f, ClientSize.Height - 1.5f), 5))
        using (Pen outer = new Pen(ExLine, 1f))
            g.DrawPath(outer, op);
    }

    private void DrawByteNovaCard(Graphics g, Rectangle r, Color borderColor)
    {
        using (GraphicsPath path = ByteNovaRoundedRect(r, 8))
        using (SolidBrush fill = new SolidBrush(Color.White))
        using (Pen border = new Pen(borderColor, borderColor == ExLine ? 1F : 1.8F))
        {
            g.FillPath(fill, path);
            g.DrawPath(border, path);
        }
    }

    private GraphicsPath ByteNovaRoundedRect(Rectangle r, int radius)
    {
        GraphicsPath p = new GraphicsPath();
        int d = radius * 2;
        p.AddArc(r.Left, r.Top, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Top, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    private static GraphicsPath ExRoundF(RectangleF r, float rad)
    {
        GraphicsPath p = new GraphicsPath();
        float d = Math.Min(rad * 2f, Math.Min(r.Width, r.Height));
        p.AddArc(r.X, r.Y, d, d, 180f, 90f);
        p.AddArc(r.Right - d, r.Y, d, d, 270f, 90f);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0f, 90f);
        p.AddArc(r.X, r.Bottom - d, d, d, 90f, 90f);
        p.CloseFigure();
        return p;
    }

    internal void method_0(Control control_0, Rectangle rectangle_0)
    {
        _ = control_0.Controls[0];
        base.Size = new Size(330, 176);
        Control control = control_0.Parent;
        base.StartPosition = FormStartPosition.Manual;
        base.Location = control.Location;
        base.TopMost = true;
    }

    private void ReadOTP(object j)
    {
        int i = 0;
        //string text = "https://novabyte.in/Api/getuserotp";
        string text = "https://expressts.co.in/api/getuserotp.php";
        string requestUriString = text;
        string[] array = new string[5];
        string text2 = "{\"Edata\":\"";
        array[0] = text2;
        array[1] = Staticm.edata;
        string text3 = "\", \"LastChar\":\"";
        array[2] = text3;
        array[3] = Aadharnumber;
        string text4 = "\"}";
        array[4] = text4;
        string text5 = string.Concat(array);
        while (true)
        {
            try
            {
                i++;
                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                string contentType = "application/json";
                httpWebRequest.ContentType = contentType;
                string method = "POST";
                httpWebRequest.Method = method;
                httpWebRequest.Timeout = 60000;
                httpWebRequest.ReadWriteTimeout = 60000;
                using (StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string value = text5;
                    streamWriter.Write(value);
                }
                using StreamReader streamReader = new StreamReader(((HttpWebResponse)httpWebRequest.GetResponse()).GetResponseStream());
                string input = streamReader.ReadToEnd();
                string pattern = "\\b\\d{6}\\b";
                MatchCollection matchCollection = Regex.Matches(input, pattern);
                if (matchCollection.Count > 0)
                {
                    string_0 = matchCollection[0].Value;
                    break;
                }
                if (i > 20)
                {
                    string_0 = "";
                    break;
                }
                Application.DoEvents();
                Thread.Sleep(500);
            }
            catch (WebException)
            {
                Application.DoEvents();
                Thread.Sleep(500);
            }
        }
        if (string_0.Length == 6)
        {
            BeginInvoke((Action)delegate
            {
                VerifyOTP();
            });
        }
    }

    private void VerifyOTP()
    {
        textotp.Text = string_0;
        if (string_0.Length == 6)
        {
            base.DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            string text = "Enter Correct OTP";
            MessageBox.Show(text);
        }
    }

    internal void method_2(Control control_0, Rectangle rectangle_0, string string_2)
    {
        try
        {
            Label label = label1;
            string text = "Fetching OTP...";
            label.Text = text;
            ThreadPool.QueueUserWorkItem(ReadOTP);
            tktname.Text = string_2;
            method_0(control_0, rectangle_0);
            SetWindowPos(base.Handle, intptr_0, 0, 0, 0, 0, 3u);
            StartCountdown();
            base.TopMost = true;
            ShowDialog();
        }
        catch (ThreadAbortException)
        {
            Thread.ResetAbort();
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        base.DialogResult = DialogResult.Cancel;
        Close();
    }

    private void StartCountdown()
    {
        counter = 90;
        btnResend.Enabled = false;
        Button button = btnResend;
        string text = "Resend OTP in ";
        string text2 = counter.ToString();
        string text3 = " Second";
        button.Text = text + text2 + text3;
        timer1.Interval = 1000;
        timer1.Start();
    }

    private void Submit_Click(object sender, EventArgs e)
    {
        string_0 = textotp.Text.Trim();
        if (string_0.Length == 6)
        {
            base.DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            string text = "Enter Correct OTP";
            MessageBox.Show(text);
        }
    }

    private void textotp_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    private void btnResend_Click(object sender, EventArgs e)
    {
        if (!clsMain1.ResendOTP())
        {
            string text = "ReSend Faield Retry";
            MessageBox.Show(text);
        }
        else
        {
            StartCountdown();
        }
    }

    private void timer1_Tick_1(object sender, EventArgs e)
    {
        counter--;
        if (counter > 0)
        {
            Button button = btnResend;
            string text = "Resend OTP in ";
            string text2 = counter.ToString();
            string text3 = " Second";
            button.Text = text + text2 + text3;
        }
        else
        {
            timer1.Stop();
            btnResend.Enabled = true;
            Button button2 = btnResend;
            string text4 = "ReSend OTP";
            button2.Text = text4;
        }
    }

    private void textotp_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Return)
        {
            string_0 = textotp.Text.Trim();
            if (string_0.Length != 6)
            {
                string text = "Enter Correct OTP";
                MessageBox.Show(text);
            }
            else
            {
                base.DialogResult = DialogResult.OK;
                Close();
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAdharOTP));
        this.bunifuElipse_0 = new Bunifu.Framework.UI.BunifuElipse(this.components);
        this.PanelHelder = new System.Windows.Forms.Panel();
        this.btnClose = new Bunifu.Framework.UI.BunifuImageButton();
        this.tktname = new System.Windows.Forms.Label();
        this.label1 = new System.Windows.Forms.Label();
        this.textotp = new System.Windows.Forms.TextBox();
        this.Submit = new System.Windows.Forms.Button();
        this.timer1 = new System.Windows.Forms.Timer(this.components);
        this.btnResend = new System.Windows.Forms.Button();
        this.PanelHelder.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
        this.SuspendLayout();
        // 
        // bunifuElipse_0
        // 
        this.bunifuElipse_0.ElipseRadius = 5;
        this.bunifuElipse_0.TargetControl = this;
        // 
        // PanelHelder
        // 
        this.PanelHelder.BackColor = System.Drawing.Color.DarkGray;
        this.PanelHelder.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        this.PanelHelder.Controls.Add(this.btnClose);
        this.PanelHelder.Controls.Add(this.tktname);
        this.PanelHelder.Dock = System.Windows.Forms.DockStyle.Top;
        this.PanelHelder.ForeColor = System.Drawing.Color.Yellow;
        this.PanelHelder.Location = new System.Drawing.Point(0, 0);
        this.PanelHelder.Margin = new System.Windows.Forms.Padding(2);
        this.PanelHelder.Name = "PanelHelder";
        this.PanelHelder.Size = new System.Drawing.Size(225, 15);
        this.PanelHelder.TabIndex = 129;
        // 
        // btnClose
        // 
        this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnClose.BackColor = System.Drawing.Color.Transparent;
        this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
        this.btnClose.ImageActive = null;
        this.btnClose.Location = new System.Drawing.Point(208, 0);
        this.btnClose.Margin = new System.Windows.Forms.Padding(2);
        this.btnClose.Name = "btnClose";
        this.btnClose.Size = new System.Drawing.Size(15, 15);
        this.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        this.btnClose.TabIndex = 25;
        this.btnClose.TabStop = false;
        this.btnClose.Zoom = 10;
        this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
        // 
        // tktname
        // 
        this.tktname.AutoSize = true;
        this.tktname.BackColor = System.Drawing.Color.Transparent;
        this.tktname.Dock = System.Windows.Forms.DockStyle.Left;
        this.tktname.ForeColor = System.Drawing.Color.Black;
        this.tktname.Location = new System.Drawing.Point(0, 0);
        this.tktname.Name = "tktname";
        this.tktname.Size = new System.Drawing.Size(56, 13);
        this.tktname.TabIndex = 23;
        this.tktname.Text = "Tikt Name";
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point(8, 28);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(105, 13);
        this.label1.TabIndex = 130;
        this.label1.Text = "Enter AADHAR OTP";
        // 
        // textotp
        // 
        this.textotp.Location = new System.Drawing.Point(128, 24);
        this.textotp.Name = "textotp";
        this.textotp.Size = new System.Drawing.Size(85, 20);
        this.textotp.TabIndex = 131;
        this.textotp.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textotp_KeyDown);
        this.textotp.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textotp_KeyPress);
        // 
        // Submit
        // 
        this.Submit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.Submit.Location = new System.Drawing.Point(128, 51);
        this.Submit.Name = "Submit";
        this.Submit.Size = new System.Drawing.Size(85, 23);
        this.Submit.TabIndex = 132;
        this.Submit.Text = "Submit OTP";
        this.Submit.UseVisualStyleBackColor = true;
        this.Submit.Click += new System.EventHandler(this.Submit_Click);
        // 
        // timer1
        // 
        this.timer1.Tick += new System.EventHandler(this.timer1_Tick_1);
        // 
        // btnResend
        // 
        this.btnResend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
        this.btnResend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnResend.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.btnResend.ForeColor = System.Drawing.Color.White;
        this.btnResend.Location = new System.Drawing.Point(11, 90);
        this.btnResend.Name = "btnResend";
        this.btnResend.Size = new System.Drawing.Size(201, 26);
        this.btnResend.TabIndex = 133;
        this.btnResend.Text = "ReSend OTP";
        this.btnResend.UseVisualStyleBackColor = false;
        this.btnResend.Click += new System.EventHandler(this.btnResend_Click);
        // 
        // frmAdharOTP
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(225, 156);
        this.Controls.Add(this.btnResend);
        this.Controls.Add(this.Submit);
        this.Controls.Add(this.textotp);
        this.Controls.Add(this.label1);
        this.Controls.Add(this.PanelHelder);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        this.Name = "frmAdharOTP";
        this.ShowIcon = false;
        this.ShowInTaskbar = false;
        this.Text = "frmAdharOTP";
        this.TopMost = true;
        this.PanelHelder.ResumeLayout(false);
        this.PanelHelder.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();

    }
}
