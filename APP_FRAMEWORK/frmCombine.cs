using Bunifu.Framework.UI;
using BunifuAnimatorNS;
using NEXUS.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace APP_FRAMEWORK;

public class frmCombine : Form
{
    private IContainer components;

    private BunifuTransition bunifuTransition_0;

    private BunifuTransition bunifuTransition_1;

    private BunifuElipse bunifuElipse1;

    private Panel pnlHeader;

    private BunifuImageButton bunifuImageButton1;

    private BunifuImageButton btnClose;

    private Label label5;

    private BunifuThinButton2 bunifuThinButton23;

    private BunifuThinButton2 bunifuThinButton22;

    private BunifuThinButton2 bunifuThinButton21;

    private Panel BAAAA;

    private tabNetBanking CAAA0;

    private tabDebitCard tabDebitCard;

    private tabCreditCard tabCreditCard;

    public frmCombine()
    {
        InitializeComponent();
        this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(System.Windows.Forms.Application.ExecutablePath);
        ApplyByteNovaLatestDesign();
        pnlHeader.MouseDown += StatClass.Header_MouseDown;
        pnlHeader.MouseMove += StatClass.Header_MouseMove;
        pnlHeader.MouseUp += StatClass.Header_MouseUp;
    }

    private void method_0()
    {
        CAAA0.Visible = false;
        tabDebitCard.Visible = false;
        tabCreditCard.Visible = false;
        BAAAA.Visible = false;
    }

    private void BunifuThinButton21_Click(object sender, EventArgs e)
    {
        method_0();
        CAAA0.Visible = true;
        CAAA0.BringToFront();
        bunifuTransition_1.ShowSync(BAAAA);
    }

    private void BunifuThinButton22_Click(object sender, EventArgs e)
    {
        method_0();
        tabDebitCard.Visible = true;
        tabDebitCard.BringToFront();
        bunifuTransition_1.ShowSync(BAAAA);
    }

    private void BunifuThinButton23_Click(object sender, EventArgs e)
    {
        method_0();
        tabCreditCard.Visible = true;
        tabCreditCard.BringToFront();
        bunifuTransition_1.ShowSync(BAAAA);
    }

    private void FrmCombine_FormClosing(object sender, FormClosingEventArgs e)
    {
        StatClass.method_35();
    }

    private void BtnClose_Click(object sender, EventArgs e)
    {
        Close();
    }


    // =====================================================================
    //  ByteNova design â€” FORCED.
    //  tabNetBanking / tabDebitCard / tabCreditCard run their own styling when
    //  they load (and when they are shown), which used to undo this layout.
    //  So the layout of every tab is captured ONCE as a "plan" and re-applied
    //  after each tab loads, becomes visible or resizes â€” this design always wins.
    // =====================================================================

    // Base sizes at 100%; every use goes through S() so they follow the DPI factor _k.
    private const int PAD = 18;          // inner margin of a tab
    private const int FIELD_H = 34;      // height of every input box
    private const int ROW_GAP = 10;      // vertical gap between two rows
    private const int INLINE_GAP = 10;   // gap between items in the same row
    private const int SAVE_H = 40;

    // ---- DPI: the manifest is system-DPI aware, so this popup scales itself ----
    // ONE factor (_k) for the whole popup: system DPI / 96, reduced only when the
    // scaled popup would not fit the working area (never below 1, so 100% is untouched).
    // Fonts are given in pixels (pt * 96/72 * _k) - the same size Windows would use for
    // that point size at this DPI - so text and boxes always scale together.
    private const int DESIGN_W = 880;    // client size of the popup at 100%
    private const int DESIGN_H = 726;    // (credit-card tab is the tallest)
    private float _k = 1f;

    private static float DpiK()
    {
        float dpi = 96f;
        try { using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) dpi = g.DpiX; }
        catch { dpi = 96f; }
        return Math.Max(1f, dpi / 96f);
    }

    private static float FitK(float k, Rectangle wa)
    {
        float fit = Math.Min((wa.Height - 20f) / DESIGN_H, (wa.Width - 20f) / DESIGN_W);
        return Math.Max(1f, Math.Min(k, fit));
    }

    private int S(float v)
    {
        return (int)Math.Round(v * _k);
    }

    private Font PtFont(string name, float pt, FontStyle style)
    {
        return new Font(name, pt * 96f / 72f * _k, style, GraphicsUnit.Pixel);
    }

    private static readonly Color CInk = Color.FromArgb(17, 40, 72);
    private static readonly Color CLabel = Color.FromArgb(28, 52, 88);
    private static readonly Color CCue = Color.FromArgb(150, 162, 180);
    private static readonly Color COrange = Color.FromArgb(245, 146, 28);
    private static readonly Color CLine = Color.FromArgb(198, 216, 242);

    private Panel _strip;
    private bool _shapeHooked;
    private BunifuThinButton2[] _pills;
    private bool _closeHot;
    private bool _closeDown;
    private bool _applying;
    private int _passes;
    private System.Windows.Forms.Timer _reapplyTimer;
    private readonly Dictionary<Control, TabPlan> _plans = new Dictionary<Control, TabPlan>();
    private readonly Dictionary<ComboBox, string> _comboCues = new Dictionary<ComboBox, string>();

    private class TabPlan
    {
        public Control Tab;
        public Control ListHost;
        public ListBox ListCtl;
        public Button Save;
        public List<List<Control>> Rows = new List<List<Control>>();
        public List<FieldBox> Boxes = new List<FieldBox>();
        public List<Control> OldPanels = new List<Control>();
        public int Needed;
        // 100% bounds of the saved-list card and of everything inside it (set by the tab)
        public Size HostBase;
        public Dictionary<Control, Rectangle> HostKids = new Dictionary<Control, Rectangle>();
    }

    private class Entry
    {
        public Control C;
        public int Cy;
        public int X;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

    private const int CB_SETCUEBANNER = 0x1703;

    private static Color Lighten(Color c, float f)
    {
        return Color.FromArgb(
            (int)Math.Min(255, c.R + (255 - c.R) * f),
            (int)Math.Min(255, c.G + (255 - c.G) * f),
            (int)Math.Min(255, c.B + (255 - c.B) * f));
    }

    private static Color Darken(Color c, float f)
    {
        return Color.FromArgb((int)(c.R * (1 - f)), (int)(c.G * (1 - f)), (int)(c.B * (1 - f)));
    }

    private void ApplyByteNovaLatestDesign()
    {
        SuspendLayout();
        try
        {
            _k = FitK(DpiK(), Screen.FromPoint(Control.MousePosition).WorkingArea);

            BackColor = Color.FromArgb(233, 241, 252);
            ClientSize = new Size(S(880), S(660));
            _pills = new BunifuThinButton2[3] { bunifuThinButton21, bunifuThinButton22, bunifuThinButton23 };

            pnlHeader.Dock = DockStyle.None;
            pnlHeader.SetBounds(0, 0, ClientSize.Width, S(48));
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.BackColor = Color.FromArgb(18, 76, 196);
            pnlHeader.Paint -= ByteNovaHeaderPaint;
            pnlHeader.Paint += ByteNovaHeaderPaint;

            label5.AutoSize = false;
            label5.SetBounds(S(20), S(11), S(540), S(26));
            label5.Text = "PAYMENT DETAILS   •   BUILD " + Program.appversion;
            label5.Font = PtFont("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            label5.ForeColor = Color.White;
            label5.TextAlign = ContentAlignment.MiddleLeft;
            label5.BackColor = Color.Transparent;

            bunifuImageButton1.Visible = false;

            btnClose.SetBounds(ClientSize.Width - S(46), S(10), S(30), S(26));
            btnClose.BackColor = Color.Transparent;
            btnClose.Region = null;
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackgroundImage = null;
            btnClose.Image = null;
            btnClose.SizeMode = PictureBoxSizeMode.Zoom;
            btnClose.Zoom = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Paint -= ClosePaint;
            btnClose.Paint += ClosePaint;
            btnClose.MouseEnter -= CloseEnter;
            btnClose.MouseEnter += CloseEnter;
            btnClose.MouseLeave -= CloseLeave;
            btnClose.MouseLeave += CloseLeave;
            btnClose.MouseDown -= CloseDown;
            btnClose.MouseDown += CloseDown;
            btnClose.MouseUp -= CloseUp;
            btnClose.MouseUp += CloseUp;
            

            if (_strip == null)
            {
                _strip = new Panel();
                _strip.Name = "strip";
                _strip.Paint += StripPaint;
                Controls.Add(_strip);
            }
            _strip.SetBounds(0, S(48), ClientSize.Width, S(56));
            _strip.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _strip.BackColor = Color.FromArgb(214, 232, 252);

            for (int i = 0; i < 3; i++)
            {
                StylePill(_pills[i], i == 0 ? "NET BANKING" : (i == 1 ? "DEBIT CARD" : "CREDIT CARD"));
                _pills[i].Click -= PillClick;
                _pills[i].Click += PillClick;
                _pills[i].Tag = i;
            }

            int gap = S(10);
            int left = S(18);
            int pw = (ClientSize.Width - (left * 2) - (gap * 2)) / 3;
            bunifuThinButton21.SetBounds(left, S(9), pw, S(36));
            bunifuThinButton22.SetBounds(left + pw + gap, S(9), pw, S(36));
            bunifuThinButton23.SetBounds(left + ((pw + gap) * 2), S(9), pw, S(36));

            bunifuThinButton21.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            bunifuThinButton22.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            bunifuThinButton23.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            _strip.Controls.Add(bunifuThinButton21);
            _strip.Controls.Add(bunifuThinButton22);
            _strip.Controls.Add(bunifuThinButton23);

            LayoutBody();
            BAAAA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            BAAAA.BackColor = Color.White;
            BAAAA.Padding = new Padding(S(16));
            BAAAA.Paint -= ByteNovaBodyPanelPaint;
            BAAAA.Paint += ByteNovaBodyPanelPaint;

            Control[] tabs = new Control[] { CAAA0, tabDebitCard, tabCreditCard };
            foreach (Control t in tabs)
            {
                t.Dock = DockStyle.Fill;
                t.BackColor = Color.White;
                BuildPlan(t);

                // Re-apply after the tab's own theme code has run.
                UserControl uc = t as UserControl;
                if (uc != null)
                {
                    uc.Load -= TabLoad;
                    uc.Load += TabLoad;
                }
                t.VisibleChanged -= TabVisibleChanged;
                t.VisibleChanged += TabVisibleChanged;
                t.Resize -= TabResize;
                t.Resize += TabResize;
            }

            bunifuElipse1.ElipseRadius = S(14);
            ShapeForm();

            if (!_shapeHooked)
            {
                _shapeHooked = true;
                Resize += delegate { ShapeForm(); };
                Resize += delegate { LayoutBody(); };
            }
            Shown -= FormShown;
            Shown += FormShown;
            Load -= FormLoadFit;
            Load += FormLoadFit;

            method_0();
            CAAA0.Visible = true;
            CAAA0.BringToFront();
            BAAAA.Visible = true;
            _strip.BringToFront();
            pnlHeader.BringToFront();
            MarkPills(0);

            ApplyAll();
        }
        finally
        {
            ResumeLayout(false);
            PerformLayout();
            Invalidate(true);
        }

        // once more now that the tabs have their real size
        ApplyAll();
    }

    private void LayoutBody()
    {
        if (BAAAA == null) return;
        BAAAA.SetBounds(S(18), S(118), Math.Max(S(220), ClientSize.Width - S(36)), Math.Max(S(140), ClientSize.Height - S(138)));
    }

    // Load runs before the window is first shown (the tabs' own Load handlers have
    // already run): settle the final height now and centre it in the working area,
    // so it opens in place instead of growing / moving after it is visible.
    private void FormLoadFit(object sender, EventArgs e)
    {
        LayoutBody();
        ApplyAll();
        Rectangle wa = Screen.FromControl(this).WorkingArea;
        if (Width > wa.Width) Width = wa.Width;
        if (Height > wa.Height) Height = wa.Height;
        Location = new Point(wa.Left + (wa.Width - Width) / 2, wa.Top + (wa.Height - Height) / 2);
    }

    // ---------- re-apply triggers ----------

    private void TabLoad(object sender, EventArgs e) { ScheduleReapply(); }

    private void TabVisibleChanged(object sender, EventArgs e)
    {
        Control t = sender as Control;
        if (t != null && t.Visible) ScheduleReapply();
    }

    private void TabResize(object sender, EventArgs e)
    {
        Control t = sender as Control;
        TabPlan p;
        if (t != null && _plans.TryGetValue(t, out p)) ApplyPlan(p);
    }

    private void FormShown(object sender, EventArgs e)
    {
        LayoutBody();
        ApplyAll();
        ScheduleReapply();
    }

    private void ScheduleReapply()
    {
        if (IsDisposed || Disposing) return;
        if (_reapplyTimer == null)
        {
            _reapplyTimer = components != null ? new System.Windows.Forms.Timer(components) : new System.Windows.Forms.Timer();
            _reapplyTimer.Tick += ReapplyTick;
        }
        _passes = 3;
        _reapplyTimer.Stop();
        _reapplyTimer.Interval = 40;
        _reapplyTimer.Start();
    }

    private void ReapplyTick(object sender, EventArgs e)
    {
        ApplyAll();
        _passes--;
        if (_passes <= 0) _reapplyTimer.Stop();
        else _reapplyTimer.Interval = 250;
    }

    private void ApplyAll()
    {
        foreach (TabPlan p in _plans.Values) ApplyPlan(p);
        FitFormHeight();
    }

    private void FitFormHeight()
    {
        // height of the tab that is open right now (Net Banking is short, Credit Card is long);
        // falls back to the tallest tab only while no tab is marked visible yet
        int need = 0;
        foreach (TabPlan p in _plans.Values)
            if (p.Tab != null && WantsVisible(p.Tab)) need = Math.Max(need, p.Needed);
        if (need <= 0)
            foreach (TabPlan p in _plans.Values) need = Math.Max(need, p.Needed);
        if (need <= 0) return;

        // header 48 + strip 56 + gap = 118, body padding 16*2, bottom margin 20
        int want = S(118) + S(32) + need + S(20);
        Rectangle wa = Screen.FromControl(this).WorkingArea;
        want = Math.Min(want, wa.Height - S(20));
        if (want == ClientSize.Height) return;

        // exactly as tall as the content (grows AND shrinks), keeping the popup's centre in place
        int oldH = Height;
        ClientSize = new Size(ClientSize.Width, want);
        if (Visible) Top += (oldH - Height) / 2;
        if (Visible && Bottom > wa.Bottom) Top = Math.Max(wa.Top, wa.Bottom - Height);
        if (Visible && Top < wa.Top) Top = wa.Top;
    }

    // ---------- close button ----------

    private void CloseEnter(object sender, EventArgs e) { _closeHot = true; btnClose.Invalidate(); }
    private void CloseLeave(object sender, EventArgs e) { _closeHot = false; _closeDown = false; btnClose.Invalidate(); }
    private void CloseDown(object sender, MouseEventArgs e) { _closeDown = true; btnClose.Invalidate(); }
    private void CloseUp(object sender, MouseEventArgs e) { _closeDown = false; btnClose.Invalidate(); }

    private void ClosePaint(object sender, PaintEventArgs e)
    {
        Control c = sender as Control;
        if (c == null) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

        Color top = Color.FromArgb(239, 68, 68), bot = Color.FromArgb(205, 32, 38);
        if (_closeDown) { top = Color.FromArgb(185, 28, 28); bot = Color.FromArgb(160, 20, 24); }
        else if (_closeHot) { top = Color.FromArgb(248, 100, 100); bot = Color.FromArgb(226, 48, 52); }

        Rectangle r = new Rectangle(1, 1, c.Width - 3, c.Height - 3);
        if (_closeDown) r.Offset(0, 1);
        if (r.Width < 4 || r.Height < 4) return;

        using (GraphicsPath p = RoundPath(r, S(7)))
        {
            using (LinearGradientBrush b = new LinearGradientBrush(r, top, bot, LinearGradientMode.Vertical))
                g.FillPath(b, p);
            using (Pen edge = new Pen(Color.FromArgb(90, 255, 255, 255), 1f * _k))
                g.DrawPath(edge, p);
        }

        float cx = r.X + r.Width / 2f, cy = r.Y + r.Height / 2f, a = 4.5f * _k;
        using (Pen x = new Pen(Color.White, 2f * _k))
        {
            x.StartCap = LineCap.Round;
            x.EndCap = LineCap.Round;
            g.DrawLine(x, cx - a, cy - a, cx + a, cy + a);
            g.DrawLine(x, cx + a, cy - a, cx - a, cy + a);
        }
    }

    // ---------- input box (orange rounded border around a TextBox / ComboBox) ----------

    private class FieldBox : Panel
    {
        public bool Active;
        public bool Hover;
        public Control Field;
        public Label CueLabel;
        public string Cue;
        public string BaseLabel;
        public int ShareIndex;
        public int ShareCount = 1;
        public float K = 1f;             // the popup's DPI factor (border radius / width)

        public FieldBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(1, 1, Width - 3, Height - 3);

            Color penCol = Color.FromArgb(232, 170, 96);
            float penW = 1.3f;
            if (Hover) { penCol = Color.FromArgb(245, 146, 28); penW = 1.6f; }
            if (Active) { penCol = Color.FromArgb(222, 118, 10); penW = 2f; }

            using (GraphicsPath p = RoundPath(r, (int)Math.Round(7 * K)))
            {
                using (SolidBrush b = new SolidBrush(Color.White)) e.Graphics.FillPath(b, p);
                using (Pen pen = new Pen(penCol, penW * K)) e.Graphics.DrawPath(pen, p);
            }
        }
    }

    private FieldBox WrapField(Control f, Control tab, Point tabPos)
    {
        FieldBox box = new FieldBox();
        box.K = _k;
        box.Field = f;
        box.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        box.Location = new Point(tabPos.X - S(5), tabPos.Y - S(5));
        box.Size = new Size(f.Width + S(10), S(FIELD_H));
        box.Visible = WantsVisible(f);

        if (f.Parent != null) f.Parent.Controls.Remove(f);
        f.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        f.Location = new Point(S(8), S(6));
        box.Controls.Add(f);
        tab.Controls.Add(box);
        box.BringToFront();

        f.Enter += delegate { box.Active = true; UpdateCue(box); box.Invalidate(); };
        f.Leave += delegate { box.Active = false; UpdateCue(box); box.Invalidate(); };
        f.MouseEnter += delegate { box.Hover = true; box.Invalidate(); };
        f.MouseLeave += delegate { box.Hover = false; box.Invalidate(); };
        box.MouseEnter += delegate { box.Hover = true; box.Invalidate(); };
        box.MouseLeave += delegate { box.Hover = false; box.Invalidate(); };
        box.MouseDown += delegate { if (f.CanFocus) f.Focus(); };
        f.VisibleChanged += delegate { ScheduleReapply(); };

        TextBoxBase tb = f as TextBoxBase;
        if (tb != null)
        {
            // Our own placeholder: works even if visual styles are off and
            // survives the textbox handle being recreated by another theme.
            Label cue = new Label();
            cue.Tag = "exCue";
            cue.AutoSize = false;
            cue.UseMnemonic = false;
            cue.BackColor = Color.White;
            cue.ForeColor = CCue;
            cue.TextAlign = ContentAlignment.MiddleLeft;
            cue.Cursor = Cursors.IBeam;
            cue.Visible = false;
            cue.MouseDown += delegate { if (tb.CanFocus) tb.Focus(); };
            box.Controls.Add(cue);
            cue.BringToFront();
            box.CueLabel = cue;

            tb.TextChanged += delegate { UpdateCue(box); };
            tb.EnabledChanged += delegate { UpdateCue(box); };
        }

        ComboBox cb = f as ComboBox;
        if (cb != null)
        {
            cb.SelectedIndexChanged += delegate { ScheduleReapply(); };
            cb.HandleCreated += delegate { SetComboCue(cb); };
        }

        return box;
    }

    private void UpdateCue(FieldBox box)
    {
        if (box == null || box.CueLabel == null) return;
        TextBoxBase tb = box.Field as TextBoxBase;
        if (tb == null) return;
        box.CueLabel.Text = box.Cue ?? "";
        box.CueLabel.Visible = !string.IsNullOrEmpty(box.Cue) && tb.TextLength == 0 && !box.Active;
        if (box.CueLabel.Visible) box.CueLabel.BringToFront();
    }

    private void SetComboCue(ComboBox cb)
    {
        string cue;
        if (cb == null || !_comboCues.TryGetValue(cb, out cue) || string.IsNullOrEmpty(cue)) return;
        if (cb.DropDownStyle == ComboBoxStyle.DropDownList) { cb.Invalidate(); return; }
        if (!cb.IsHandleCreated) return;
        try { SendMessage(cb.Handle, CB_SETCUEBANNER, IntPtr.Zero, cue); } catch { }
    }

    private void LayoutBox(FieldBox box)
    {
        Control f = box.Field;
        if (f == null) return;
        int w = box.Width;
        int fh = box.Height;   // = S(FIELD_H)

        if (f is ComboBox)
        {
            int h = f.Height;
            f.SetBounds(S(5), Math.Max(S(2), (fh - h) / 2), Math.Max(S(30), w - S(10)), h);
        }
        else
        {
            TextBoxBase tb = f as TextBoxBase;
            int h = f.Height;
            if (tb != null && tb.Multiline) h = fh - S(10);
            h = Math.Min(h, fh - S(6));
            f.SetBounds(S(11), Math.Max(S(3), (fh - h) / 2), Math.Max(S(30), w - S(22)), h);
        }

        if (box.CueLabel != null)
        {
            if (box.CueLabel.Font != f.Font) box.CueLabel.Font = f.Font;
            box.CueLabel.SetBounds(f.Left, S(4), f.Width, fh - S(8));
            UpdateCue(box);
        }
    }

    // ---------- plan: built once per tab ----------

    private void BuildPlan(Control tab)
    {
        if (tab == null || _plans.ContainsKey(tab)) return;

        TabPlan plan = new TabPlan();
        plan.Tab = tab;

        List<Control> all = new List<Control>();
        CollectAll(tab, all);

        foreach (Control c in all)
        {
            ListBox x = c as ListBox;
            if (x != null) { plan.ListCtl = x; break; }
        }
        if (plan.ListCtl != null && plan.ListCtl.Parent != null && plan.ListCtl.Parent != tab)
            plan.ListHost = plan.ListCtl.Parent;

        // Original label text (before shortening) is used for the placeholders.
        Dictionary<Control, string> original = new Dictionary<Control, string>();
        foreach (Control c in all) if (c is Label) original[c] = c.Text ?? "";

        ShortenLabels(tab);

        bool pwdSeen = false;
        foreach (Control c in all)
        {
            if (plan.ListHost != null && InsideOf(c, plan.ListHost)) continue;

            CheckBox chk = c as CheckBox;
            if (chk != null && WantsVisible(chk) && (chk.Text ?? "").ToUpperInvariant().Contains("SHOW"))
            {
                if (pwdSeen) chk.Visible = false;
                pwdSeen = true;
            }

            Button b = c as Button;
            if (b != null && plan.Save == null && (b.Text ?? "").ToUpperInvariant().Contains("SAVE"))
                plan.Save = b;
        }

        // Positions relative to the tab, taken BEFORE anything is moved.
        List<Control> items = new List<Control>();
        CollectMovables(tab, plan.ListHost, items);
        Dictionary<Control, Point> pos = new Dictionary<Control, Point>();
        foreach (Control c in items) pos[c] = TabPoint(c, tab);

        if (plan.ListHost != null && plan.ListHost.Parent != tab)
        {
            Point hp = TabPoint(plan.ListHost, tab);
            plan.ListHost.Parent.Controls.Remove(plan.ListHost);
            tab.Controls.Add(plan.ListHost);
            plan.ListHost.Location = hp;
        }

        if (plan.Save != null && plan.Save.Parent != tab)
        {
            Point sp = TabPoint(plan.Save, tab);
            plan.Save.Parent.Controls.Remove(plan.Save);
            tab.Controls.Add(plan.Save);
            plan.Save.Location = sp;
        }
        if (plan.Save != null) plan.Save.Tag = "exSave";

        foreach (Control c in tab.Controls)
        {
            if (c == plan.ListHost) continue;
            if (c is Panel || c is GroupBox) plan.OldPanels.Add(c);
        }

        List<Entry> entries = new List<Entry>();
        foreach (Control c in items)
        {
            Point p = pos[c];
            Entry en = new Entry();
            en.Cy = p.Y + c.Height / 2;
            en.X = p.X;

            if (c is TextBoxBase || c is ComboBox)
            {
                FieldBox box = WrapField(c, tab, p);
                plan.Boxes.Add(box);
                en.C = box;
            }
            else
            {
                if (c.Parent != tab)
                {
                    c.Parent.Controls.Remove(c);
                    tab.Controls.Add(c);
                }
                c.Location = p;
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                en.C = c;
            }
            entries.Add(en);
        }

        entries.Sort(delegate (Entry a, Entry b)
        {
            int r = a.Cy.CompareTo(b.Cy);
            return r != 0 ? r : a.X.CompareTo(b.X);
        });

        int i = 0;
        while (i < entries.Count)
        {
            int band = entries[i].Cy;
            List<Entry> row = new List<Entry>();
            while (i < entries.Count && entries[i].Cy - band <= 12) { row.Add(entries[i]); i++; }
            row.Sort(delegate (Entry a, Entry b) { return a.X.CompareTo(b.X); });

            List<Control> rc = new List<Control>();
            foreach (Entry en in row) rc.Add(en.C);
            plan.Rows.Add(rc);

            // Which label does each field belong to (nearest label to its left)?
            string current = null;
            List<FieldBox> group = new List<FieldBox>();
            foreach (Control c in rc)
            {
                Label l = c as Label;
                if (l != null)
                {
                    FinishGroup(group, current);
                    group = new List<FieldBox>();
                    string t;
                    if (!original.TryGetValue(l, out t)) t = l.Text;
                    current = CleanLabel(t);
                    continue;
                }
                FieldBox fb = c as FieldBox;
                if (fb != null) group.Add(fb);
            }
            FinishGroup(group, current);
        }

        _plans[tab] = plan;
        StyleDeep(tab);
    }

    private static void FinishGroup(List<FieldBox> group, string label)
    {
        for (int k = 0; k < group.Count; k++)
        {
            group[k].BaseLabel = string.IsNullOrEmpty(label) ? null : label;
            group[k].ShareIndex = k;
            group[k].ShareCount = group.Count;
        }
    }

    private static string CleanLabel(string t)
    {
        if (t == null) return null;
        t = t.Replace(":", "").Replace("*", "").Replace("&", "").Trim();
        while (t.Contains("  ")) t = t.Replace("  ", " ");
        return t.Length == 0 ? null : t;
    }

    // Placeholder text for a field.
    private string ResolveCue(FieldBox box)
    {
        Control f = box.Field;
        if (f == null) return "";
        bool combo = f is ComboBox;

        string guess = combo ? GuessFromItems((ComboBox)f) : null;
        string nm = PrettyName(f.Name);
        if (nm == null && !string.IsNullOrEmpty(f.AccessibleName)) nm = f.AccessibleName.Trim();

        string text;
        if (box.ShareCount > 1)
            text = guess ?? nm ?? (box.BaseLabel != null ? box.BaseLabel + " " + (box.ShareIndex + 1) : null);
        else
            text = box.BaseLabel ?? guess ?? nm;

        if (string.IsNullOrEmpty(text)) return combo ? "Select" : "Enter details";
        return (combo ? "Select " : "Enter ") + text;
    }

    private static string GuessFromItems(ComboBox cb)
    {
        if (cb == null || cb.Items.Count == 0) return null;
        int n = Math.Min(3, cb.Items.Count);
        bool years = true, months = true;
        for (int k = 0; k < n; k++)
        {
            string s = (Convert.ToString(cb.Items[k]) ?? "").Trim();
            int v;
            bool num = int.TryParse(s, out v);
            if (!(num && v >= 1900 && v <= 2200) && !(num && s.Length == 2 && cb.Items.Count < 40 && v > 12)) years = false;
            bool mon = (num && v >= 1 && v <= 12)
                || s.StartsWith("Jan", StringComparison.OrdinalIgnoreCase)
                || s.StartsWith("Feb", StringComparison.OrdinalIgnoreCase)
                || s.StartsWith("Mar", StringComparison.OrdinalIgnoreCase);
            if (!mon) months = false;
        }
        if (months && cb.Items.Count <= 13) return "Month";
        if (years) return "Year";
        return null;
    }

    // "txtLoginPwd" -> "Login Pwd". Returns null for meaningless names (textBox1, AAAB0 ...).
    private static string PrettyName(string n)
    {
        if (string.IsNullOrEmpty(n)) return null;
        int i = 0;
        while (i < n.Length && char.IsLower(n[i])) i++;
        if (i == 0 || i > 6 || i >= n.Length) return null;

        string s = n.Substring(i).TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '_');
        if (s.Length < 2 || s == "Box" || s == "TextBox" || s == "ComboBox") return null;

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int k = 0; k < s.Length; k++)
        {
            char ch = s[k];
            if (ch == '_') { sb.Append(' '); continue; }
            if (k > 0 && char.IsUpper(ch) && char.IsLower(s[k - 1])) sb.Append(' ');
            sb.Append(ch);
        }
        string r = sb.ToString().Trim();
        int lower = 0;
        foreach (char ch in r) if (char.IsLower(ch)) lower++;
        return lower == 0 ? null : r;   // all-caps fragments are obfuscated names
    }

    // ---------- plan: applied every time (this is what makes the design "forced") ----------

    private void ApplyPlan(TabPlan plan)
    {
        if (_applying || plan == null) return;
        Control tab = plan.Tab;
        if (tab == null || tab.IsDisposed || tab.ClientSize.Width < 200) return;

        _applying = true;
        tab.SuspendLayout();
        try
        {
            tab.BackColor = Color.White;
            StyleDeep(tab);

            // fields whose code-behind hid/showed them
            foreach (FieldBox box in plan.Boxes)
            {
                bool want = WantsVisible(box.Field);
                if (box.Visible != want) box.Visible = want;
                if (box.Field.Parent != box)
                {
                    if (box.Field.Parent != null) box.Field.Parent.Controls.Remove(box.Field);
                    box.Controls.Add(box.Field);
                }

                box.Cue = ResolveCue(box);
                ComboBox cb = box.Field as ComboBox;
                if (cb != null) { _comboCues[cb] = box.Cue; SetComboCue(cb); }
            }

            // old (now empty) container panels: no border, hide when empty
            foreach (Control c in plan.OldPanels)
            {
                if (c is FieldBox) continue;
                Panel p = c as Panel;
                if (p != null) p.BorderStyle = BorderStyle.None;
                bool keep = false;
                foreach (Control k in c.Controls) if (WantsVisible(k)) { keep = true; break; }
                if (c.Visible != keep) c.Visible = keep;
                c.SendToBack();
            }

            // saved-list card on the right
            int pad = S(PAD);
            int right = tab.ClientSize.Width - pad;
            int leftLimit = right;
            if (plan.ListHost != null)
            {
                Control h = plan.ListHost;
                Panel hp = h as Panel;
                if (hp != null)
                {
                    hp.BorderStyle = BorderStyle.None;
                    hp.BackColor = Color.White;
                    hp.Paint -= CardPaint;
                    hp.Paint += CardPaint;
                }
                // The tab lays this card out in 100% pixels. Remember that layout once so it
                // can be scaled by _k (absolute values: re-applying never double-scales).
                // Until its handle exists the card's client area is still the bordered one,
                // so first add what the anchors would move once the border is gone, then pin
                // the children to Top|Left so only this layout positions them.
                if (plan.HostBase.IsEmpty)
                {
                    plan.HostBase = h.Size;
                    int dw = h.Width - h.ClientSize.Width, dh = h.Height - h.ClientSize.Height;
                    foreach (Control c in h.Controls)
                    {
                        if (c.Dock != DockStyle.None) continue;
                        Rectangle b = c.Bounds;
                        AnchorStyles a = c.Anchor;
                        if ((a & AnchorStyles.Right) != 0) { if ((a & AnchorStyles.Left) != 0) b.Width += dw; else b.X += dw; }
                        if ((a & AnchorStyles.Bottom) != 0) { if ((a & AnchorStyles.Top) != 0) b.Height += dh; else b.Y += dh; }
                        plan.HostKids[c] = b;
                        c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    }
                }
                h.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                int hw = plan.HostBase.Width > 0 ? S(plan.HostBase.Width) : h.Width;
                int hh = plan.HostBase.Height > 0 ? S(plan.HostBase.Height) : h.Height;
                h.SetBounds(right - hw, pad, hw, hh);
                foreach (KeyValuePair<Control, Rectangle> kv in plan.HostKids)
                {
                    if (kv.Key.IsDisposed || kv.Key.Parent != h) continue;
                    Rectangle b = kv.Value;
                    Rectangle nb = new Rectangle(S(b.X), S(b.Y), S(b.Width), S(b.Height));
                    if (kv.Key.Bounds != nb) kv.Key.SetBounds(nb.X, nb.Y, nb.Width, nb.Height);
                }
                if (!LayoutListCard(plan, h)) LayoutHostButtons(h);
                h.BringToFront();
                h.Invalidate();
                leftLimit = h.Left - S(22);
            }
            else if (plan.ListCtl != null && plan.ListCtl.Parent == tab)
            {
                leftLimit = plan.ListCtl.Left - S(22);
            }
            if (leftLimit < pad + S(260)) leftLimit = Math.Min(right, pad + S(260));

            // label column width
            int labelW = 0;
            foreach (List<Control> row in plan.Rows)
            {
                foreach (Control c in row)
                {
                    if (!WantsVisible(c)) continue;
                    Label l = c as Label;
                    if (l != null) labelW = Math.Max(labelW, TextW(l));
                    break;
                }
            }
            int fieldX = labelW > 0 ? pad + Math.Max(S(96), labelW + S(14)) : pad;
            int fieldH = S(FIELD_H), gapIn = S(INLINE_GAP);

            int y = pad;
            foreach (List<Control> row in plan.Rows)
            {
                List<Control> vis = new List<Control>();
                foreach (Control c in row) if (WantsVisible(c)) vis.Add(c);
                if (vis.Count == 0) continue;

                bool hasField = false;
                foreach (Control c in vis) if (c is FieldBox) { hasField = true; break; }

                int rowH = fieldH;
                if (!hasField)
                {
                    rowH = S(22);
                    foreach (Control c in vis)
                        rowH = Math.Max(rowH, c is Label ? S(22) : c.PreferredSize.Height);
                }

                int start = 0;
                Label lead = vis[0] as Label;
                if (lead != null)
                {
                    PlaceLabel(lead, pad, y, fieldX - pad - S(6), rowH);
                    start = 1;
                }

                int fields = 0, fixedW = 0, n = vis.Count - start;
                for (int k = start; k < vis.Count; k++)
                {
                    if (vis[k] is FieldBox) fields++;
                    else fixedW += ItemW(vis[k]);
                }
                int avail = leftLimit - fieldX - fixedW - gapIn * Math.Max(0, n - 1);
                int w = fields > 0 ? Math.Max(S(60), avail / fields) : 0;

                int x = fieldX;
                for (int k = start; k < vis.Count; k++)
                {
                    Control c = vis[k];
                    FieldBox box = c as FieldBox;
                    if (box != null)
                    {
                        // last field takes the rounding remainder so the right edges line up
                        int bw = (k == vis.Count - 1 || IsLastField(vis, k)) ? Math.Max(S(60), leftLimit - x) : w;
                        box.K = _k;
                        box.SetBounds(x, y, bw, fieldH);
                        LayoutBox(box);
                        box.Invalidate();
                        x += bw + gapIn;
                    }
                    else if (c is Label)
                    {
                        int lw = ItemW(c);
                        PlaceLabel((Label)c, x, y, lw, rowH);
                        x += lw + gapIn;
                    }
                    else
                    {
                        int cw = ItemW(c);
                        int ch = Math.Max(S(18), c.PreferredSize.Height);
                        c.SetBounds(x, y + (rowH - ch) / 2, cw, ch);
                        x += cw + gapIn;
                    }
                    c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    c.BringToFront();
                }

                y += rowH + S(ROW_GAP);
            }

            if (plan.Save != null)
            {
                Button s = plan.Save;
                if (s.Parent != tab) { s.Parent.Controls.Remove(s); tab.Controls.Add(s); }
                int saveH = S(SAVE_H);
                int sy = y + S(6);                       // right under the last row (Show Password), no empty gap
                s.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                s.SetBounds(pad, sy, Math.Max(S(200), leftLimit - pad), saveH);
                SetFont(s, "Segoe UI Semibold", 10.5f, FontStyle.Bold);
                s.BringToFront();
                y += S(8) + saveH;
            }

            int need = y + pad;
            if (plan.ListHost != null)
            {
                // the saved-list card ends level with the Save button (no taller than the form part)
                Control h = plan.ListHost;
                int hb = Math.Max(h.Top + S(200), y);
                if (h.Height != hb - h.Top)
                {
                    h.Height = hb - h.Top;
                    LayoutListCard(plan, h);
                    h.Invalidate();
                }
                need = Math.Max(need, h.Bottom + pad);
            }
            plan.Needed = need;
        }
        finally
        {
            tab.ResumeLayout(false);
            _applying = false;
            tab.Invalidate(true);
        }
    }

    // ================= saved-list card =================
    // Header: title + one "Delete All" button (trash icon). Each list row is a rounded card with
    // the saved name and its own Edit / Delete icon buttons. A row icon selects that row and raises
    // the tab's EXISTING Edit / Delete button click (same handlers, same SelectedIndex checks);
    // those two buttons are only parked out of sight, never removed or changed.
    private sealed class ListCard
    {
        public ListBox List;
        public Control Host;
        public Button Edit, Del, DelAll;
        public string Title;
        public int Hot = -1, HotPart;          // HotPart: 0 row, 1 edit icon, 2 delete icon
        public bool DelAllHot, DelAllDown;
    }

    private readonly Dictionary<ListBox, ListCard> _cards = new Dictionary<ListBox, ListCard>();
    private readonly Dictionary<Control, ListCard> _cardByHost = new Dictionary<Control, ListCard>();

    private bool LayoutListCard(TabPlan plan, Control h)
    {
        ListBox lb = plan.ListCtl;
        if (lb == null || lb.IsDisposed || lb.Parent != h) return false;

        Button edit = null, del = null, delAll = null;
        foreach (Control c in h.Controls)
        {
            Button b = c as Button;
            if (b == null || !WantsVisible(b)) continue;
            string t = (b.Text ?? "").Replace("&", "").ToUpperInvariant();
            if (t.Contains("DEL") && t.Contains("ALL")) delAll = b;
            else if (t.Contains("DEL")) del = b;
            else if (t.Contains("EDIT")) edit = b;
        }
        if (edit == null && del == null && delAll == null) return false;

        ListCard st;
        if (!_cards.TryGetValue(lb, out st))
        {
            st = new ListCard { List = lb, Host = h };
            st.Title = plan.Tab == tabDebitCard ? "SAVED DEBIT CARDS"
                     : plan.Tab == tabCreditCard ? "SAVED CREDIT CARDS" : "SAVED NET BANKING";
            _cards[lb] = st;
            _cardByHost[h] = st;
            lb.BorderStyle = BorderStyle.None;
            lb.IntegralHeight = false;
            lb.DrawMode = DrawMode.OwnerDrawFixed;
            lb.DrawItem += CardDrawItem;
            lb.MouseMove += CardMouseMove;
            lb.MouseLeave += CardMouseLeave;
            lb.MouseClick += CardMouseClick;
            lb.Resize += delegate { lb.Invalidate(); };
            h.Paint += CardHeaderPaint;
        }
        st.Edit = edit; st.Del = del;
        if (st.DelAll != delAll)
        {
            st.DelAll = delAll;
            if (delAll != null)
            {
                delAll.Paint += DelAllPaint;
                delAll.MouseEnter += delegate { st.DelAllHot = true; delAll.Invalidate(); };
                delAll.MouseLeave += delegate { st.DelAllHot = false; st.DelAllDown = false; delAll.Invalidate(); };
                delAll.MouseDown += delegate (object s, MouseEventArgs me) { if (me.Button == MouseButtons.Left) { st.DelAllDown = true; delAll.Invalidate(); } };
                delAll.MouseUp += delegate { st.DelAllDown = false; if (!delAll.IsDisposed) delAll.Invalidate(); };
            }
        }

        int pad = S(12), headH = S(40);
        // the per-row icons replace the old Edit / Delete buttons: park them outside the card
        if (edit != null) edit.SetBounds(-S(4000), 0, edit.Width, edit.Height);
        if (del != null) del.SetBounds(-S(4000), 0, del.Width, del.Height);
        if (delAll != null)
        {
            Font f = PtFont("Segoe UI Semibold", 9f, FontStyle.Regular);
            int w = TextRenderer.MeasureText("Delete All", f).Width + S(14) + S(8) + S(20);
            f.Dispose();
            int bh = S(30);
            delAll.SetBounds(h.ClientSize.Width - pad - w, pad + (headH - bh) / 2, w, bh);
            delAll.BringToFront();
        }

        if (lb.BackColor != Color.White) lb.BackColor = Color.White;
        if (lb.BorderStyle != BorderStyle.None) lb.BorderStyle = BorderStyle.None;
        int ih = S(46);
        if (lb.ItemHeight != ih) lb.ItemHeight = ih;
        lb.SetBounds(pad - S(2), pad + headH + S(6), h.ClientSize.Width - (pad - S(2)) * 2,
            Math.Max(S(60), h.ClientSize.Height - (pad + headH + S(6)) - pad));
        lb.Invalidate();
        return true;
    }

    private void CardHeaderPaint(object sender, PaintEventArgs e)
    {
        Control h = sender as Control;
        ListCard st;
        if (h == null || !_cardByHost.TryGetValue(h, out st)) return;
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int pad = S(12), headH = S(40);
        // small bhagwa accent + title
        using (GraphicsPath ap = RoundPath(new Rectangle(pad, pad + (headH - S(16)) / 2, S(4), S(16)), S(2)))
        using (SolidBrush ab = new SolidBrush(COrange)) g.FillPath(ab, ap);
        using (Font tf = PtFont("Segoe UI", 9.5f, FontStyle.Bold))
            TextRenderer.DrawText(g, st.Title, tf, new Rectangle(pad + S(12), pad, h.ClientSize.Width - pad * 2 - S(140), headH), CInk,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        using (Pen lp = new Pen(Color.FromArgb(230, 236, 245), 1f))
            g.DrawLine(lp, pad, pad + headH + S(2), h.ClientSize.Width - pad, pad + headH + S(2));
    }

    private void DelAllPaint(object sender, PaintEventArgs e)
    {
        Button b = sender as Button;
        if (b == null) return;
        ListCard st = null;
        foreach (ListCard c in _cards.Values) if (c.DelAll == b) { st = c; break; }
        bool hot = st != null && st.DelAllHot, down = st != null && st.DelAllDown;
        Graphics g = e.Graphics;
        g.Clear(b.Parent != null ? b.Parent.BackColor : Color.White);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color red = Color.FromArgb(220, 38, 38);
        Color fill = down ? Color.FromArgb(254, 202, 202) : hot ? Color.FromArgb(254, 226, 226) : Color.FromArgb(254, 242, 242);
        Rectangle r = new Rectangle(0, down ? 1 : 0, b.Width - 1, b.Height - 2);
        using (GraphicsPath p = RoundPath(r, S(8)))
        {
            using (SolidBrush fb = new SolidBrush(fill)) g.FillPath(fb, p);
            using (Pen pp = new Pen(hot ? Color.FromArgb(248, 113, 113) : Color.FromArgb(252, 165, 165), 1f)) g.DrawPath(pp, p);
        }
        using (Font f = PtFont("Segoe UI Semibold", 9f, FontStyle.Regular))
        {
            Size ts = TextRenderer.MeasureText("Delete All", f, Size.Empty, TextFormatFlags.NoPadding);
            int isz = S(14), gap = S(7);
            int x = (b.Width - (isz + gap + ts.Width)) / 2, cy = r.Y + r.Height / 2;
            CardTrash(g, new RectangleF(x, cy - isz / 2f, isz, isz), red);
            TextRenderer.DrawText(g, "Delete All", f, new Rectangle(x + isz + gap, r.Y, ts.Width + S(4), r.Height), red,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }

    private void CardIconRects(Rectangle item, out Rectangle editR, out Rectangle delR)
    {
        int d = S(30), gap = S(6);
        int cy = item.Y + item.Height / 2;
        delR = new Rectangle(item.Right - S(10) - d, cy - d / 2, d, d);
        editR = new Rectangle(delR.X - gap - d, cy - d / 2, d, d);
    }

    private void CardDrawItem(object sender, DrawItemEventArgs e)
    {
        ListBox lb = sender as ListBox;
        ListCard st;
        if (lb == null || !_cards.TryGetValue(lb, out st)) return;
        Graphics g = e.Graphics;
        g.FillRectangle(Brushes.White, e.Bounds);
        if (e.Index < 0 || e.Index >= lb.Items.Count) return;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        string text = Convert.ToString(lb.Items[e.Index]) ?? "";
        bool sel = (e.State & DrawItemState.Selected) != 0;
        bool hot = st.Hot == e.Index;
        Rectangle card = new Rectangle(e.Bounds.X + S(2), e.Bounds.Y + S(3), e.Bounds.Width - S(4) - 1, e.Bounds.Height - S(6) - 1);
        Color fill = sel ? Color.FromArgb(255, 247, 237) : hot ? Color.FromArgb(240, 246, 255) : Color.FromArgb(248, 250, 253);
        Color edge = sel ? Color.FromArgb(253, 186, 116) : hot ? Color.FromArgb(191, 219, 254) : Color.FromArgb(226, 232, 240);
        using (GraphicsPath p = RoundPath(card, S(9)))
        {
            using (SolidBrush fb = new SolidBrush(fill)) g.FillPath(fb, p);
            using (Pen ep = new Pen(edge, 1f)) g.DrawPath(ep, p);
        }

        // avatar: first letter in a bhagwa-tinted circle
        int av = S(28);
        Rectangle ar = new Rectangle(card.X + S(9), card.Y + (card.Height - av) / 2, av, av);
        using (SolidBrush abr = new SolidBrush(sel ? COrange : Color.FromArgb(255, 237, 213))) g.FillEllipse(abr, ar);
        string ini = text.Trim().Length > 0 ? text.Trim().Substring(0, 1).ToUpperInvariant() : "?";
        using (Font af = PtFont("Segoe UI", 9.5f, FontStyle.Bold))
            TextRenderer.DrawText(g, ini, af, ar, sel ? Color.White : Color.FromArgb(194, 65, 12),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        Rectangle editR, delR;
        CardIconRects(e.Bounds, out editR, out delR);

        // name (before the first "_") on top, the rest below in muted text
        string main = text, sub = "";
        int us = text.IndexOf('_');
        if (us > 0 && us < text.Length - 1) { main = text.Substring(0, us); sub = text.Substring(us + 1); }
        int tx = ar.Right + S(10);
        int tw = Math.Max(S(20), editR.X - S(8) - tx);
        const TextFormatFlags TF = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                                   TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
        using (Font mf = PtFont("Segoe UI Semibold", 9.5f, FontStyle.Regular))
        using (Font sf = PtFont("Segoe UI", 8f, FontStyle.Regular))
        {
            if (sub.Length == 0)
                TextRenderer.DrawText(g, main, mf, new Rectangle(tx, card.Y, tw, card.Height), CInk, TF);
            else
            {
                int mh = mf.Height, sh = sf.Height, top = card.Y + (card.Height - (mh + sh)) / 2;
                TextRenderer.DrawText(g, main, mf, new Rectangle(tx, top, tw, mh), CInk, TF);
                TextRenderer.DrawText(g, sub, sf, new Rectangle(tx, top + mh, tw, sh), Color.FromArgb(100, 116, 139), TF);
            }
        }

        // edit / delete icon buttons
        bool eh = hot && st.HotPart == 1, dh = hot && st.HotPart == 2;
        Color blue = Color.FromArgb(37, 99, 235), red = Color.FromArgb(220, 38, 38);
        if (st.Edit != null)
        {
            using (SolidBrush b = new SolidBrush(eh ? blue : Color.FromArgb(219, 234, 254))) g.FillEllipse(b, editR);
            CardPencil(g, RectangleF.Inflate(editR, -S(8.5f), -S(8.5f)), eh ? Color.White : blue);
        }
        if (st.Del != null)
        {
            using (SolidBrush b = new SolidBrush(dh ? red : Color.FromArgb(254, 226, 226))) g.FillEllipse(b, delR);
            CardTrash(g, RectangleF.Inflate(delR, -S(8.5f), -S(8.5f)), dh ? Color.White : red);
        }
    }

    private void CardPencil(Graphics g, RectangleF r, Color c)
    {
        float x = r.X, y = r.Y, w = r.Width, h = r.Height;
        using (Pen p = new Pen(c, Math.Max(1.4f, 1.7f * _k)))
        {
            p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round;
            g.DrawPolygon(p, new[] { new PointF(x + w * 0.70f, y + h * 0.06f), new PointF(x + w * 0.94f, y + h * 0.30f),
                new PointF(x + w * 0.34f, y + h * 0.90f), new PointF(x + w * 0.06f, y + h * 0.94f), new PointF(x + w * 0.10f, y + h * 0.66f) });
            g.DrawLine(p, x + w * 0.58f, y + h * 0.18f, x + w * 0.82f, y + h * 0.42f);
        }
    }

    private void CardTrash(Graphics g, RectangleF r, Color c)
    {
        float x = r.X, y = r.Y, w = r.Width, h = r.Height;
        using (Pen p = new Pen(c, Math.Max(1.4f, 1.6f * _k)))
        {
            p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round;
            g.DrawLine(p, x, y + h * 0.2f, x + w, y + h * 0.2f);
            g.DrawLine(p, x + w * 0.36f, y + h * 0.02f, x + w * 0.64f, y + h * 0.02f);
            g.DrawPolygon(p, new[] { new PointF(x + w * 0.14f, y + h * 0.3f), new PointF(x + w * 0.86f, y + h * 0.3f),
                new PointF(x + w * 0.76f, y + h), new PointF(x + w * 0.24f, y + h) });
            g.DrawLine(p, x + w * 0.42f, y + h * 0.46f, x + w * 0.42f, y + h * 0.82f);
            g.DrawLine(p, x + w * 0.58f, y + h * 0.46f, x + w * 0.58f, y + h * 0.82f);
        }
    }

    private void CardMouseMove(object sender, MouseEventArgs e)
    {
        ListBox lb = sender as ListBox;
        ListCard st;
        if (lb == null || !_cards.TryGetValue(lb, out st)) return;
        int idx = lb.IndexFromPoint(e.Location);
        int part = 0;
        if (idx >= 0 && idx < lb.Items.Count)
        {
            Rectangle ir = lb.GetItemRectangle(idx);
            if (!ir.Contains(e.Location)) idx = -1;
            else
            {
                Rectangle er, dr;
                CardIconRects(ir, out er, out dr);
                if (st.Edit != null && er.Contains(e.Location)) part = 1;
                else if (st.Del != null && dr.Contains(e.Location)) part = 2;
            }
        }
        else idx = -1;
        lb.Cursor = part != 0 ? Cursors.Hand : Cursors.Default;
        if (idx == st.Hot && part == st.HotPart) return;
        int old = st.Hot;
        st.Hot = idx; st.HotPart = part;
        if (old >= 0 && old < lb.Items.Count) lb.Invalidate(lb.GetItemRectangle(old));
        if (idx >= 0) lb.Invalidate(lb.GetItemRectangle(idx));
    }

    private void CardMouseLeave(object sender, EventArgs e)
    {
        ListBox lb = sender as ListBox;
        ListCard st;
        if (lb == null || !_cards.TryGetValue(lb, out st)) return;
        int old = st.Hot;
        st.Hot = -1; st.HotPart = 0;
        lb.Cursor = Cursors.Default;
        if (old >= 0 && old < lb.Items.Count) lb.Invalidate(lb.GetItemRectangle(old));
    }

    private void CardMouseClick(object sender, MouseEventArgs e)
    {
        ListBox lb = sender as ListBox;
        ListCard st;
        if (e.Button != MouseButtons.Left || lb == null || !_cards.TryGetValue(lb, out st)) return;
        int idx = lb.IndexFromPoint(e.Location);
        if (idx < 0 || idx >= lb.Items.Count) return;
        Rectangle ir = lb.GetItemRectangle(idx);
        if (!ir.Contains(e.Location)) return;
        Rectangle er, dr;
        CardIconRects(ir, out er, out dr);
        Button target = null;
        if (st.Edit != null && er.Contains(e.Location)) target = st.Edit;
        else if (st.Del != null && dr.Contains(e.Location)) target = st.Del;
        if (target == null) return;
        if (lb.SelectedIndex != idx) lb.SelectedIndex = idx;   // the row whose icon was clicked
        InvokeOnClick(target, EventArgs.Empty);                // the tab's own Edit / Delete handler
    }

    // The saved-list card's buttons (Edit | Delete | Delete All): one clean row - same top, same
    // height, widths shared across the card so every caption fits on one line (no wrapped "DELETE").
    private void LayoutHostButtons(Control h)
    {
        List<Button> bs = new List<Button>();
        foreach (Control c in h.Controls)
        {
            Button b = c as Button;
            if (b != null && WantsVisible(b)) bs.Add(b);
        }
        if (bs.Count < 2) return;
        bs.Sort((a, b) => a.Left.CompareTo(b.Left));
        int top = int.MaxValue, bh = 0;
        foreach (Button b in bs) { top = Math.Min(top, b.Top); bh = Math.Max(bh, b.Height); }
        foreach (Button b in bs) if (Math.Abs(b.Top - top) > S(14)) return;   // not one row - leave as is

        int side = S(10), gap = S(8);
        int avail = h.ClientSize.Width - side * 2 - gap * (bs.Count - 1);
        int[] want = new int[bs.Count];
        int sum = 0;
        for (int i = 0; i < bs.Count; i++)
        {
            want[i] = TextRenderer.MeasureText(bs[i].Text ?? "", bs[i].Font).Width + S(18);
            sum += want[i];
        }
        int extra = avail - sum;
        int x = side;
        for (int i = 0; i < bs.Count; i++)
        {
            int w = extra >= 0 ? want[i] + extra / bs.Count : Math.Max(S(40), want[i] * avail / Math.Max(1, sum));
            if (i == bs.Count - 1) w = Math.Max(S(40), h.ClientSize.Width - side - x);
            Rectangle nb = new Rectangle(x, top, w, Math.Max(bh, S(34)));
            if (bs[i].Bounds != nb) bs[i].SetBounds(nb.X, nb.Y, nb.Width, nb.Height);
            bs[i].TextAlign = ContentAlignment.MiddleCenter;
            x += w + gap;
        }
    }

    private static bool IsLastField(List<Control> vis, int k)
    {
        for (int j = k + 1; j < vis.Count; j++) if (vis[j] is FieldBox) return false;
        // only stretch if nothing but labels/checkboxes follow (they're none in practice)
        return k == vis.Count - 1;
    }

    private static void PlaceLabel(Label l, int x, int y, int w, int h)
    {
        l.AutoSize = false;
        l.TextAlign = ContentAlignment.MiddleLeft;
        l.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        l.SetBounds(x, y, w, h);
    }

    private static int TextW(Label l)
    {
        return TextRenderer.MeasureText(l.Text ?? "", l.Font).Width + 4;
    }

    private static int ItemW(Control c)
    {
        Label l = c as Label;
        if (l != null) return TextW(l);
        if (c is CheckBox || c is RadioButton) return c.PreferredSize.Width + 4;
        return c.Width;
    }

    private void CardPaint(object sender, PaintEventArgs e)
    {
        Control c = sender as Control;
        if (c == null || c.Width < 20 || c.Height < 20) return;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using (GraphicsPath p = RoundPath(new Rectangle(0, 0, c.Width - 1, c.Height - 1), S(10)))
        using (Pen pen = new Pen(CLine, 1f * _k))
            e.Graphics.DrawPath(pen, p);
    }

    // ---------- helpers ----------

    private static MethodInfo _getState;
    private static bool _getStateLooked;

    // The control's OWN Visible flag (Control.Visible is false while the form or
    // the tab is still hidden â€” that is why the old reflow did nothing).
    private static bool WantsVisible(Control c)
    {
        if (c == null) return false;
        if (!_getStateLooked)
        {
            _getStateLooked = true;
            foreach (MethodInfo m in typeof(Control).GetMethods(BindingFlags.Instance | BindingFlags.NonPublic))
            {
                if (m.Name == "GetState" && m.GetParameters().Length == 1 && m.ReturnType == typeof(bool))
                {
                    _getState = m;
                    break;
                }
            }
        }
        if (_getState != null)
        {
            try
            {
                Type pt = _getState.GetParameters()[0].ParameterType;
                object arg = pt.IsEnum ? Enum.ToObject(pt, 2) : (object)2;   // STATE_VISIBLE
                return (bool)_getState.Invoke(c, new object[] { arg });
            }
            catch { }
        }
        return c.Visible;
    }

    private static Point TabPoint(Control c, Control tab)
    {
        Point p = c.Location;
        Control par = c.Parent;
        while (par != null && par != tab)
        {
            p.Offset(par.Left, par.Top);
            par = par.Parent;
        }
        return p;
    }

    private bool InsideOf(Control c, Control box)
    {
        Control p = c.Parent;
        while (p != null) { if (p == box) return true; p = p.Parent; }
        return false;
    }

    private void CollectAll(Control p, List<Control> all)
    {
        foreach (Control c in p.Controls)
        {
            all.Add(c);
            CollectAll(c, all);
        }
    }

    private void CollectMovables(Control p, Control skip, List<Control> list)
    {
        foreach (Control c in p.Controls)
        {
            if (skip != null && (c == skip || InsideOf(c, skip))) continue;
            if (c is FieldBox) continue;
            if (c is TextBoxBase || c is ComboBox || c is Label || c is CheckBox || c is RadioButton) { list.Add(c); continue; }
            if (c is Button || c is ListBox || c is DataGridView) continue;
            if (c is Panel || c is GroupBox) CollectMovables(c, skip, list);
        }
    }

    private void ShortenLabels(Control par)
    {
        List<Control> all = new List<Control>();
        CollectAll(par, all);

        foreach (Control c in all)
        {
            Label l = c as Label;
            if (l == null || "exCue".Equals(l.Tag)) continue;

            string t = l.Text ?? "";
            if (t.Contains("Login Password")) l.Text = "Login Pwd :";
            else if (t.Contains("Valid Thru")) l.Text = "Expiry :";
            else if (t.Contains("Card 3D Password")) l.Text = "3D Password :";
            else if (t.Contains("Visa / Master Pin")) l.Text = "Visa Pin :";
            else if (t.Contains("Card ATM Pin")) l.Text = "ATM Pin :";
        }
    }

    // size is in points; the font is created in pixels for this popup's DPI factor
    private void SetFont(Control c, string name, float size, FontStyle style)
    {
        float px = size * 96f / 72f * _k;
        Font f = c.Font;
        if (f != null && f.Name == name && f.Unit == GraphicsUnit.Pixel && Math.Abs(f.Size - px) < 0.01f && f.Style == style) return;
        c.Font = new Font(name, px, style, GraphicsUnit.Pixel);
    }

    private void PillClick(object sender, EventArgs e)
    {
        BunifuThinButton2 b = sender as BunifuThinButton2;
        if (b == null || !(b.Tag is int)) return;
        MarkPills((int)b.Tag);
    }

    private void MarkPills(int active)
    {
        for (int i = 0; i < _pills.Length; i++)
        {
            BunifuThinButton2 p = _pills[i];
            if (p == null) continue;

            if (i == active)
            {
                p.IdleFillColor = COrange;
                p.IdleForecolor = Color.White;
                p.IdleLineColor = Color.FromArgb(222, 126, 16);
                p.ActiveFillColor = Color.FromArgb(232, 132, 14);
                p.ActiveForecolor = Color.White;
            }
            else
            {
                p.IdleFillColor = Color.White;
                p.IdleForecolor = CInk;
                p.IdleLineColor = Color.FromArgb(150, 184, 226);
                p.ActiveFillColor = Color.FromArgb(240, 246, 255);
                p.ActiveForecolor = CInk;
            }
            p.Invalidate();
        }
    }

    private void ShapeForm()
    {
        if (Width < 40 || Height < 40) return;
        using (GraphicsPath p = RoundPath(new Rectangle(0, 0, Width, Height), S(16)))
            Region = new Region(p);
    }

    private static GraphicsPath RoundPath(Rectangle r, int rad)
    {
        GraphicsPath p = new GraphicsPath();
        int d = Math.Min(rad * 2, Math.Min(r.Width, r.Height));
        if (d <= 1) { p.AddRectangle(r); return p; }
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    private void RoundControl(Control c, int rad)
    {
        if (c == null || c.Width < 2 || c.Height < 2) return;
        using (GraphicsPath p = RoundPath(new Rectangle(0, 0, c.Width, c.Height), rad))
            c.Region = new Region(p);
    }

    private void StylePill(BunifuThinButton2 b, string text)
    {
        if (b == null) return;
        b.ButtonText = text;
        b.Font = PtFont("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        b.IdleCornerRadius = S(8);
        b.ActiveCornerRadius = S(8);
        b.IdleBorderThickness = 1;
        b.ActiveBorderThickness = 1;
        b.BackColor = Color.FromArgb(214, 232, 252);
        b.ForeColor = CInk;
        b.Cursor = Cursors.Hand;
    }

    private void StripPaint(object sender, PaintEventArgs e)
    {
        Panel p = sender as Panel;
        if (p == null) return;
        using (Pen line = new Pen(CLine, 1f * _k))
            e.Graphics.DrawLine(line, 0, p.Height - 1, p.Width, p.Height - 1);
    }

    // Re-run on every apply: puts back anything another theme changed.
    private void StyleDeep(Control parent)
    {
        foreach (Control c in parent.Controls)
        {
            TextBoxBase tb = c as TextBoxBase;
            if (tb != null)
            {
                if (tb.BorderStyle != BorderStyle.None) tb.BorderStyle = BorderStyle.None;
                tb.BackColor = Color.White;
                tb.ForeColor = CInk;
                SetFont(tb, "Segoe UI", 10f, FontStyle.Regular);
            }

            ComboBox cb = c as ComboBox;
            if (cb != null) StyleCombo(cb);

            ListBox lb = c as ListBox;
            if (lb != null && !_cards.ContainsKey(lb))      // the saved-list cards style their own list
            {
                lb.BorderStyle = BorderStyle.FixedSingle;
                lb.BackColor = Color.FromArgb(250, 252, 255);
                lb.ForeColor = CInk;
                SetFont(lb, "Segoe UI", 10f, FontStyle.Regular);
            }

            Label l = c as Label;
            if (l != null && !"exCue".Equals(l.Tag))
            {
                l.ForeColor = CLabel;
                l.BackColor = Color.White;
                SetFont(l, "Segoe UI", 9.5f, FontStyle.Regular);
            }

            CheckBox chk = c as CheckBox;
            if (chk != null)
            {
                chk.ForeColor = CInk;
                chk.BackColor = Color.White;
                SetFont(chk, "Segoe UI", 9.5f, FontStyle.Regular);
            }

            RadioButton rb = c as RadioButton;
            if (rb != null)
            {
                rb.ForeColor = CInk;
                rb.BackColor = Color.White;
            }

            Button b = c as Button;
            if (b != null) StyleFlatButton(b);

            DataGridView d = c as DataGridView;
            if (d != null) StyleGrid(d);

            Panel p = c as Panel;
            if (p != null) p.BackColor = Color.White;

            GroupBox g = c as GroupBox;
            if (g != null)
            {
                g.ForeColor = CInk;
                g.BackColor = Color.White;
            }

            if (!(c is ComboBox) && !(c is TextBoxBase)) StyleDeep(c);
        }
    }

    private void StyleCombo(ComboBox cb)
    {
        ClearDrawItem(cb);
        cb.FlatStyle = FlatStyle.Flat;
        cb.BackColor = Color.White;
        cb.ForeColor = CInk;
        SetFont(cb, "Segoe UI", 10f, FontStyle.Regular);
        if (cb.DrawMode != DrawMode.OwnerDrawFixed) cb.DrawMode = DrawMode.OwnerDrawFixed;
        // item height follows the (scaled) font so the text is never cut at high DPI
        int ih = Math.Max(S(22), cb.Font.Height + S(4));
        if (cb.ItemHeight != ih) cb.ItemHeight = ih;
        cb.MaxDropDownItems = 20;
        cb.IntegralHeight = false;
        cb.DropDownHeight = S(340);
        cb.DrawItem += ComboDraw;
    }

    // Removes every DrawItem handler (ours + any other theme's) so only ours paints.
    private void ClearDrawItem(ComboBox cb)
    {
        cb.DrawItem -= ComboDraw;
        try
        {
            FieldInfo key = null;
            string[] names = new string[] { "EVENT_DRAWITEM", "s_drawItemEvent" };
            foreach (string n in names)
            {
                key = typeof(ComboBox).GetField(n, BindingFlags.Static | BindingFlags.NonPublic);
                if (key != null) break;
            }
            PropertyInfo evp = typeof(Component).GetProperty("Events", BindingFlags.Instance | BindingFlags.NonPublic);
            if (key == null || evp == null) return;

            EventHandlerList list = evp.GetValue(cb, null) as EventHandlerList;
            object k = key.GetValue(null);
            if (list == null || k == null) return;
            Delegate d = list[k];
            if (d != null) list.RemoveHandler(k, d);
        }
        catch { }
    }

    private void ComboDraw(object sender, DrawItemEventArgs e)
    {
        ComboBox cb = sender as ComboBox;
        if (cb == null) return;
        Rectangle r = e.Bounds;

        if (e.Index < 0)
        {
            // nothing selected -> placeholder
            using (SolidBrush bg = new SolidBrush(Color.White)) e.Graphics.FillRectangle(bg, r);
            string cue;
            if (_comboCues.TryGetValue(cb, out cue) && !string.IsNullOrEmpty(cue))
                TextRenderer.DrawText(e.Graphics, cue, cb.Font,
                    new Rectangle(r.X + S(6), r.Y, r.Width - S(10), r.Height), CCue,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            return;
        }

        bool closed = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
        bool sel = !closed && (e.State & DrawItemState.Selected) == DrawItemState.Selected;

        using (SolidBrush bg = new SolidBrush(sel ? Color.FromArgb(255, 236, 214) : Color.White))
            e.Graphics.FillRectangle(bg, r);

        if (sel)
            using (SolidBrush bar = new SolidBrush(COrange))
                e.Graphics.FillRectangle(bar, r.X, r.Y, S(3), r.Height);

        TextRenderer.DrawText(e.Graphics, cb.GetItemText(cb.Items[e.Index]), cb.Font,
            new Rectangle(r.X + (closed ? S(6) : S(10)), r.Y, r.Width - S(14), r.Height), CInk,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
    }

    private void StyleFlatButton(Button b)
    {
        string t = (b.Text ?? "").ToUpperInvariant();

        Color bg = COrange;
        if (t.Contains("DEL") || t.Contains("CLEAR") || t.Contains("REMOVE"))
            bg = Color.FromArgb(220, 38, 38);
        else if (t.Contains("EDIT") || t.Contains("UPDATE"))
            bg = Color.FromArgb(59, 132, 247);

        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.BackColor = bg;
        b.ForeColor = Color.White;
        if (!"exSave".Equals(b.Tag)) SetFont(b, "Segoe UI Semibold", 9.5f, FontStyle.Regular);
        b.UseVisualStyleBackColor = false;
        b.Cursor = Cursors.Hand;
        b.FlatAppearance.MouseOverBackColor = Lighten(bg, 0.16f);
        b.FlatAppearance.MouseDownBackColor = Darken(bg, 0.16f);
        RoundControl(b, S(7));
        b.Resize -= ButtonRound;
        b.Resize += ButtonRound;
    }

    private void ButtonRound(object sender, EventArgs e)
    {
        RoundControl(sender as Control, S(7));
    }

    private void StyleGrid(DataGridView d)
    {
        d.EnableHeadersVisualStyles = false;
        d.BackgroundColor = Color.White;
        d.BorderStyle = BorderStyle.None;
        d.GridColor = CLine;
        d.RowHeadersVisible = false;
        d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 76, 196);
        d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        d.DefaultCellStyle.BackColor = Color.White;
        d.DefaultCellStyle.ForeColor = CInk;
        d.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 236, 214);
        d.DefaultCellStyle.SelectionForeColor = CInk;
    }

    private void ByteNovaHeaderPaint(object sender, PaintEventArgs e)
    {
        Rectangle r = pnlHeader.ClientRectangle;
        if (r.Width <= 0 || r.Height <= 0) return;

        using (LinearGradientBrush bg = new LinearGradientBrush(
            r, Color.FromArgb(18, 76, 196), Color.FromArgb(48, 140, 244),
            LinearGradientMode.Horizontal))
            e.Graphics.FillRectangle(bg, r);

        using (SolidBrush orange = new SolidBrush(COrange))
            e.Graphics.FillRectangle(orange, 0, r.Height - S(3), r.Width, S(3));
    }

    private void ByteNovaBodyPanelPaint(object sender, PaintEventArgs e)
    {
        Control c = sender as Control;
        if (c == null || c.ClientSize.Width < 4 || c.ClientSize.Height < 4) return;

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle r = new Rectangle(0, 0, c.ClientSize.Width - 1, c.ClientSize.Height - 1);

        using (GraphicsPath path = RoundPath(r, S(12)))
        {
            using (SolidBrush bg = new SolidBrush(Color.White)) e.Graphics.FillPath(bg, path);
            using (Pen p = new Pen(CLine, 1f * _k)) e.Graphics.DrawPath(p, path);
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
            BunifuAnimatorNS.Animation animation1 = new BunifuAnimatorNS.Animation();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCombine));
            BunifuAnimatorNS.Animation animation2 = new BunifuAnimatorNS.Animation();
            this.bunifuTransition_0 = new BunifuAnimatorNS.BunifuTransition(this.components);
            this.BAAAA = new System.Windows.Forms.Panel();
            this.CAAA0 = new APP_FRAMEWORK.tabNetBanking();
            this.tabDebitCard = new APP_FRAMEWORK.tabDebitCard();
            this.tabCreditCard = new APP_FRAMEWORK.tabCreditCard();
            this.bunifuThinButton23 = new Bunifu.Framework.UI.BunifuThinButton2();
            this.bunifuThinButton22 = new Bunifu.Framework.UI.BunifuThinButton2();
            this.bunifuThinButton21 = new Bunifu.Framework.UI.BunifuThinButton2();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.bunifuImageButton1 = new Bunifu.Framework.UI.BunifuImageButton();
            this.btnClose = new Bunifu.Framework.UI.BunifuImageButton();
            this.label5 = new System.Windows.Forms.Label();
            this.bunifuTransition_1 = new BunifuAnimatorNS.BunifuTransition(this.components);
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.BAAAA.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.SuspendLayout();
            // 
            // bunifuTransition_0
            // 
            this.bunifuTransition_0.AnimationType = BunifuAnimatorNS.AnimationType.Leaf;
            this.bunifuTransition_0.Cursor = null;
            animation1.AnimateOnlyDifferences = true;
            animation1.BlindCoeff = ((System.Drawing.PointF)(resources.GetObject("animation1.BlindCoeff")));
            animation1.LeafCoeff = 1F;
            animation1.MaxTime = 1F;
            animation1.MinTime = 0F;
            animation1.MosaicCoeff = ((System.Drawing.PointF)(resources.GetObject("animation1.MosaicCoeff")));
            animation1.MosaicShift = ((System.Drawing.PointF)(resources.GetObject("animation1.MosaicShift")));
            animation1.MosaicSize = 0;
            animation1.Padding = new System.Windows.Forms.Padding(0);
            animation1.RotateCoeff = 0F;
            animation1.RotateLimit = 0F;
            animation1.ScaleCoeff = ((System.Drawing.PointF)(resources.GetObject("animation1.ScaleCoeff")));
            animation1.SlideCoeff = ((System.Drawing.PointF)(resources.GetObject("animation1.SlideCoeff")));
            animation1.TimeCoeff = 0F;
            animation1.TransparencyCoeff = 0F;
            this.bunifuTransition_0.DefaultAnimation = animation1;
            // 
            // BAAAA
            // 
            this.BAAAA.BackColor = System.Drawing.Color.Transparent;
            this.BAAAA.Controls.Add(this.CAAA0);
            this.BAAAA.Controls.Add(this.tabDebitCard);
            this.BAAAA.Controls.Add(this.tabCreditCard);
            this.bunifuTransition_0.SetDecoration(this.BAAAA, BunifuAnimatorNS.DecorationType.None);
            this.BAAAA.Location = new System.Drawing.Point(9, 88);
            this.BAAAA.Name = "BAAAA";
            this.BAAAA.Size = new System.Drawing.Size(752, 324);
            this.BAAAA.TabIndex = 1217;
            // 
            // CAAA0
            // 
            this.CAAA0.BackColor = System.Drawing.Color.Transparent;
            this.bunifuTransition_0.SetDecoration(this.CAAA0, BunifuAnimatorNS.DecorationType.None);
            this.CAAA0.Location = new System.Drawing.Point(0, 0);
            this.CAAA0.Margin = new System.Windows.Forms.Padding(0);
            this.CAAA0.Name = "CAAA0";
            this.CAAA0.Size = new System.Drawing.Size(742, 310);
            this.CAAA0.TabIndex = 1;
            // 
            // tabDebitCard
            // 
            this.tabDebitCard.BackColor = System.Drawing.Color.Transparent;
            this.bunifuTransition_0.SetDecoration(this.tabDebitCard, BunifuAnimatorNS.DecorationType.None);
            this.tabDebitCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDebitCard.Location = new System.Drawing.Point(0, 0);
            this.tabDebitCard.Margin = new System.Windows.Forms.Padding(0);
            this.tabDebitCard.Name = "tabDebitCard";
            this.tabDebitCard.Size = new System.Drawing.Size(752, 324);
            this.tabDebitCard.TabIndex = 2;
            // 
            // tabCreditCard
            // 
            this.tabCreditCard.BackColor = System.Drawing.Color.Transparent;
            this.bunifuTransition_0.SetDecoration(this.tabCreditCard, BunifuAnimatorNS.DecorationType.None);
            this.tabCreditCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCreditCard.Location = new System.Drawing.Point(0, 0);
            this.tabCreditCard.Margin = new System.Windows.Forms.Padding(0);
            this.tabCreditCard.Name = "tabCreditCard";
            this.tabCreditCard.Size = new System.Drawing.Size(752, 324);
            this.tabCreditCard.TabIndex = 3;
            // 
            // bunifuThinButton23
            // 
            this.bunifuThinButton23.ActiveBorderThickness = 1;
            this.bunifuThinButton23.ActiveCornerRadius = 20;
            this.bunifuThinButton23.ActiveFillColor = System.Drawing.Color.FromArgb(155, 93, 229);
            this.bunifuThinButton23.ActiveForecolor = System.Drawing.Color.White;
            this.bunifuThinButton23.ActiveLineColor = System.Drawing.Color.FromArgb(155, 93, 229);
            this.bunifuThinButton23.BackColor = System.Drawing.Color.GhostWhite;
            this.bunifuThinButton23.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuThinButton23.BackgroundImage")));
            this.bunifuThinButton23.ButtonText = "Credit Card";
            this.bunifuThinButton23.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuTransition_0.SetDecoration(this.bunifuThinButton23, BunifuAnimatorNS.DecorationType.None);
            this.bunifuThinButton23.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuThinButton23.ForeColor = System.Drawing.Color.DimGray;
            this.bunifuThinButton23.IdleBorderThickness = 2;
            this.bunifuThinButton23.IdleCornerRadius = 10;
            this.bunifuThinButton23.IdleFillColor = System.Drawing.Color.White;
            this.bunifuThinButton23.IdleForecolor = System.Drawing.Color.DimGray;
            this.bunifuThinButton23.IdleLineColor = System.Drawing.Color.FromArgb(155, 93, 229);
            this.bunifuThinButton23.Location = new System.Drawing.Point(508, 39);
            this.bunifuThinButton23.Margin = new System.Windows.Forms.Padding(5);
            this.bunifuThinButton23.Name = "bunifuThinButton23";
            this.bunifuThinButton23.Size = new System.Drawing.Size(231, 41);
            this.bunifuThinButton23.TabIndex = 1216;
            this.bunifuThinButton23.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.bunifuThinButton23.Click += new System.EventHandler(this.BunifuThinButton23_Click);
            // 
            // bunifuThinButton22
            // 
            this.bunifuThinButton22.ActiveBorderThickness = 1;
            this.bunifuThinButton22.ActiveCornerRadius = 20;
            this.bunifuThinButton22.ActiveFillColor = System.Drawing.Color.FromArgb(155, 93, 229);
            this.bunifuThinButton22.ActiveForecolor = System.Drawing.Color.White;
            this.bunifuThinButton22.ActiveLineColor = System.Drawing.Color.FromArgb(155, 93, 229);
            this.bunifuThinButton22.BackColor = System.Drawing.Color.GhostWhite;
            this.bunifuThinButton22.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuThinButton22.BackgroundImage")));
            this.bunifuThinButton22.ButtonText = "Debit Card";
            this.bunifuThinButton22.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuTransition_0.SetDecoration(this.bunifuThinButton22, BunifuAnimatorNS.DecorationType.None);
            this.bunifuThinButton22.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuThinButton22.ForeColor = System.Drawing.Color.DimGray;
            this.bunifuThinButton22.IdleBorderThickness = 2;
            this.bunifuThinButton22.IdleCornerRadius = 10;
            this.bunifuThinButton22.IdleFillColor = System.Drawing.Color.White;
            this.bunifuThinButton22.IdleForecolor = System.Drawing.Color.DimGray;
            this.bunifuThinButton22.IdleLineColor = System.Drawing.Color.FromArgb(155, 93, 229);
            this.bunifuThinButton22.Location = new System.Drawing.Point(263, 39);
            this.bunifuThinButton22.Margin = new System.Windows.Forms.Padding(5);
            this.bunifuThinButton22.Name = "bunifuThinButton22";
            this.bunifuThinButton22.Size = new System.Drawing.Size(231, 41);
            this.bunifuThinButton22.TabIndex = 1215;
            this.bunifuThinButton22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.bunifuThinButton22.Click += new System.EventHandler(this.BunifuThinButton22_Click);
            // 
            // bunifuThinButton21
            // 
            this.bunifuThinButton21.ActiveBorderThickness = 1;
            this.bunifuThinButton21.ActiveCornerRadius = 20;
            this.bunifuThinButton21.ActiveFillColor = System.Drawing.Color.FromArgb(155, 93, 229);
            this.bunifuThinButton21.ActiveForecolor = System.Drawing.Color.White;
            this.bunifuThinButton21.ActiveLineColor = System.Drawing.Color.FromArgb(155, 93, 229);
            this.bunifuThinButton21.BackColor = System.Drawing.Color.GhostWhite;
            this.bunifuThinButton21.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuThinButton21.BackgroundImage")));
            this.bunifuThinButton21.ButtonText = "Bank";
            this.bunifuThinButton21.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuTransition_0.SetDecoration(this.bunifuThinButton21, BunifuAnimatorNS.DecorationType.None);
            this.bunifuThinButton21.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuThinButton21.ForeColor = System.Drawing.Color.DimGray;
            this.bunifuThinButton21.IdleBorderThickness = 2;
            this.bunifuThinButton21.IdleCornerRadius = 10;
            this.bunifuThinButton21.IdleFillColor = System.Drawing.Color.White;
            this.bunifuThinButton21.IdleForecolor = System.Drawing.Color.DimGray;
            this.bunifuThinButton21.IdleLineColor = System.Drawing.Color.FromArgb(155, 93, 229);
            this.bunifuThinButton21.Location = new System.Drawing.Point(14, 39);
            this.bunifuThinButton21.Margin = new System.Windows.Forms.Padding(5);
            this.bunifuThinButton21.Name = "bunifuThinButton21";
            this.bunifuThinButton21.Size = new System.Drawing.Size(231, 41);
            this.bunifuThinButton21.TabIndex = 1214;
            this.bunifuThinButton21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.bunifuThinButton21.Click += new System.EventHandler(this.BunifuThinButton21_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(22, 14, 28);
            this.pnlHeader.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlHeader.Controls.Add(this.bunifuImageButton1);
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Controls.Add(this.label5);
            this.bunifuTransition_0.SetDecoration(this.pnlHeader, BunifuAnimatorNS.DecorationType.None);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(18)))));
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(753, 31);
            this.pnlHeader.TabIndex = 1210;
            // 
            // bunifuImageButton1
            // 
            this.bunifuImageButton1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bunifuImageButton1.BackColor = System.Drawing.Color.FromArgb(155, 93, 229);
            this.bunifuImageButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuTransition_0.SetDecoration(this.bunifuImageButton1, BunifuAnimatorNS.DecorationType.None);
            this.bunifuImageButton1.Image = ((System.Drawing.Image)(resources.GetObject("bunifuImageButton1.Image")));
            this.bunifuImageButton1.ImageActive = null;
            this.bunifuImageButton1.Location = new System.Drawing.Point(-35, 44);
            this.bunifuImageButton1.Name = "bunifuImageButton1";
            this.bunifuImageButton1.Size = new System.Drawing.Size(26, 20);
            this.bunifuImageButton1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bunifuImageButton1.TabIndex = 208;
            this.bunifuImageButton1.TabStop = false;
            this.bunifuImageButton1.Zoom = 10;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuTransition_0.SetDecoration(this.btnClose, BunifuAnimatorNS.DecorationType.None);
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageActive = null;
            this.btnClose.Location = new System.Drawing.Point(719, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(31, 26);
            this.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnClose.TabIndex = 1;
            this.btnClose.TabStop = false;
            this.btnClose.Zoom = 10;
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.bunifuTransition_0.SetDecoration(this.label5, BunifuAnimatorNS.DecorationType.None);
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(3, 4);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(43, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "Bank";
            // 
            // bunifuTransition_1
            // 
            this.bunifuTransition_1.AnimationType = BunifuAnimatorNS.AnimationType.VertSlide;
            this.bunifuTransition_1.Cursor = null;
            animation2.AnimateOnlyDifferences = true;
            animation2.BlindCoeff = ((System.Drawing.PointF)(resources.GetObject("animation2.BlindCoeff")));
            animation2.LeafCoeff = 0F;
            animation2.MaxTime = 1F;
            animation2.MinTime = 0F;
            animation2.MosaicCoeff = ((System.Drawing.PointF)(resources.GetObject("animation2.MosaicCoeff")));
            animation2.MosaicShift = ((System.Drawing.PointF)(resources.GetObject("animation2.MosaicShift")));
            animation2.MosaicSize = 0;
            animation2.Padding = new System.Windows.Forms.Padding(0);
            animation2.RotateCoeff = 0F;
            animation2.RotateLimit = 0F;
            animation2.ScaleCoeff = ((System.Drawing.PointF)(resources.GetObject("animation2.ScaleCoeff")));
            animation2.SlideCoeff = ((System.Drawing.PointF)(resources.GetObject("animation2.SlideCoeff")));
            animation2.TimeCoeff = 0F;
            animation2.TransparencyCoeff = 0F;
            this.bunifuTransition_1.DefaultAnimation = animation2;
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 5;
            this.bunifuElipse1.TargetControl = this;
            // 
            // frmCombine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.GhostWhite;
            this.ClientSize = new System.Drawing.Size(753, 406);
            this.Controls.Add(this.BAAAA);
            this.Controls.Add(this.bunifuThinButton23);
            this.Controls.Add(this.bunifuThinButton22);
            this.Controls.Add(this.bunifuThinButton21);
            this.Controls.Add(this.pnlHeader);
            this.bunifuTransition_1.SetDecoration(this, BunifuAnimatorNS.DecorationType.None);
            this.bunifuTransition_0.SetDecoration(this, BunifuAnimatorNS.DecorationType.None);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmCombine";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmCombine";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmCombine_FormClosing);
            this.BAAAA.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.ResumeLayout(false);

    }
}

