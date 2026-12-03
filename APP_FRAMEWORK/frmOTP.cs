using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

namespace APP_FRAMEWORK;

internal class frmOTP : Form
{
	private bool bool_0;

	internal string string_0;

	internal bool bool_1;

	internal int int_0;

	internal int int_1;

	internal int int_2;

	private string string_1;

	private IContainer icontainer_0;

	private IDisposable BAAAA;

	private TextBox CAAA0;

	private Label lblTime;

	internal Button btnOk;

	private ComboBox cboSeconds;

	private Label lblDot;

	private ComboBox cboPartSeconds;

	private Label label1;

	private Label lblOTP;

	private Label lblPTMsg;

	internal Button btnOkkk;

	internal Button btnOkk;

	private Label label2;

	private TextBox txtOTP;

	private Panel B0AAA;

	private BunifuImageButton C0AA0;

	private Label label3;

	public frmOTP(bool bool_2, string string_2)
	{
		string_0 = "";
		bool_1 = true;
		string_1 = "";
		InitializeComponent();
		ExStyleOtp();
		B0AAA.MouseDown += StatClass.Header_MouseDown;
		B0AAA.MouseMove += StatClass.Header_MouseMove;
		B0AAA.MouseUp += StatClass.Header_MouseUp;
		bool_0 = bool_2;
		string_1 = string_2;
	}

	private void frmOTP_Load(object sender, EventArgs e)
	{
		if (bool_0)
		{
			string text = "OTP for Bank";
			Text = text;
			lblTime.Visible = false;
			cboPartSeconds.Visible = false;
			cboSeconds.Visible = false;
			lblDot.Visible = false;
			label1.Visible = false;
			lblOTP.Visible = true;
			CAAA0.Visible = true;
			string text2 = string_1;
			string value = "IDBI";
			if (text2.Contains(value))
			{
				Label label = lblOTP;
				string text3 = "OSP for IDBI";
				label.Text = text3;
				lblOTP.Left = CAAA0.Left - lblOTP.Width - 5;
			}
			return;
		}
		cboSeconds.Items.Clear();
		for (int i = 1; i <= 28; i++)
		{
			cboSeconds.Items.Add(i.ToString());
		}
		if (int_0 <= 0)
		{
			int_0 = Program.int_4;
		}
		int num = int_0 / 1000;
		int selectedIndex = int_0 % 1000 / 100;
		cboSeconds.SelectedItem = num.ToString();
		cboPartSeconds.SelectedIndex = selectedIndex;
		if (!bool_1)
		{
			CAAA0.Visible = true;
			CAAA0.Text = int_1.ToString();
			CAAA0.Left = cboSeconds.Left;
			lblPTMsg.Visible = true;
		}
		TextBox textBox = txtOTP;
		string variable = "OTP";
		textBox.Text = Environment.GetEnvironmentVariable(variable, EnvironmentVariableTarget.Process);
		CAAA0.Text = int_2.ToString();
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		try
		{
			if (!bool_0)
			{
				if (!bool_1)
				{
					int_0 = int.Parse(cboSeconds.SelectedItem.ToString()) * 1000 + int.Parse(cboPartSeconds.SelectedItem.ToString()) * 100;
					int.TryParse(CAAA0.Text.Trim(), out int_1);
					if (int_1 <= 0)
					{
						int_1 = 0;
					}
				}
				else
				{
					string[] array = new string[5];
					string text = "Now Booking captcha will be submitted in ";
					array[0] = text;
					array[1] = cboSeconds.SelectedItem.ToString();
					string text2 = ".";
					array[2] = text2;
					array[3] = cboPartSeconds.SelectedItem.ToString();
					string text3 = " Seconds!";
					array[4] = text3;
					string text4 = string.Concat(array);
					string caption = "Auto Submit Captcha";
					MessageBox.Show(text4, caption, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					Program.int_4 = int.Parse(cboSeconds.SelectedItem.ToString()) * 1000 + int.Parse(cboPartSeconds.SelectedItem.ToString()) * 100;
				}
			}
			else
			{
				TextBox cAAA = CAAA0;
				if (string.IsNullOrEmpty(cAAA.Text) || cAAA.Text.Length < 4 || !Class34.smethod_5(cAAA.Text.Trim()))
				{
					string text5 = "Enter Valid OTP / OSP No.!";
					string caption2 = "OTP";
					MessageBox.Show(text5, caption2, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					cAAA.Focus();
					return;
				}
				string_0 = CAAA0.Text;
			}
		}
		catch
		{
		}
		base.DialogResult = DialogResult.OK;
		Close();
	}

	private void btnOkkk_Click(object sender, EventArgs e)
	{
		int_2 = int.Parse(CAAA0.Text);
		base.DialogResult = DialogResult.OK;
		Close();
	}

	private void btnOkk_Click(object sender, EventArgs e)
	{
		string variable = "OTP";
		Environment.SetEnvironmentVariable(variable, txtOTP.Text, EnvironmentVariableTarget.Process);
		base.DialogResult = DialogResult.OK;
		Close();
	}

	private void method_0(object sender, FormClosingEventArgs e)
	{
	}

	private void C0AA0_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		Close();
	}

	// ===================== design only (Express theme) — no logic below =====================

	private float exS = 1f;
	private bool exCloseHot, exCloseDown;
	private Button exHotBtn, exDownBtn;

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams cp = base.CreateParams;
			cp.ClassStyle |= 0x20000; // CS_DROPSHADOW
			return cp;
		}
	}

	private int ExS(float v)
	{
		return (int)Math.Round(v * exS);
	}

	private void ExStyleOtp()
	{
		using (Graphics dg = CreateGraphics()) exS = dg.DpiX / 96f;
		if (exS < 1f) exS = 1f;

		DoubleBuffered = true;
		BackColor = Color.White;
		ClientSize = new Size(ExS(300), ExS(174));

		// ---- header ----
		B0AAA.Height = ExS(38);
		B0AAA.BackColor = Color.FromArgb(15, 23, 42);
		typeof(Panel).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(B0AAA, true, null);
		B0AAA.Paint += ExHeaderPaint;
		label3.BackColor = Color.Transparent;
		label3.ForeColor = Color.White;
		label3.Font = new Font("Segoe UI Semibold", 11f);
		label3.Location = new Point(ExS(22), (B0AAA.Height - ExS(3) - label3.PreferredHeight) / 2);

		C0AA0.BackColor = Color.Transparent;
		C0AA0.Image = null;
		C0AA0.ImageActive = null;
		C0AA0.Zoom = 0;
		C0AA0.Bounds = new Rectangle(ClientSize.Width - ExS(8 + 30), (B0AAA.Height - ExS(3) - ExS(24)) / 2, ExS(30), ExS(24));
		C0AA0.Paint += ExClosePaint;
		C0AA0.MouseEnter += delegate { exCloseHot = true; C0AA0.Invalidate(); };
		C0AA0.MouseLeave += delegate { exCloseHot = false; exCloseDown = false; C0AA0.Invalidate(); };
		C0AA0.MouseDown += delegate { exCloseDown = true; C0AA0.Invalidate(); };
		C0AA0.MouseUp += delegate { exCloseDown = false; C0AA0.Invalidate(); };

		// ---- labels ----
		Color lblC = Color.FromArgb(51, 65, 85);
		foreach (Label l in new[] { lblTime, label2, lblOTP })
		{
			l.Font = new Font("Segoe UI Semibold", 9.5f);
			l.ForeColor = lblC;
			l.BackColor = Color.Transparent;
		}
		label1.Font = new Font("Segoe UI", 8f);
		label1.ForeColor = Color.FromArgb(148, 163, 184);
		label1.BackColor = Color.Transparent;
		lblDot.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
		lblDot.ForeColor = Color.FromArgb(100, 116, 139);
		lblDot.BackColor = Color.Transparent;

		// ---- inputs ----
		foreach (ComboBox c in new[] { cboSeconds, cboPartSeconds })
		{
			c.FlatStyle = FlatStyle.Flat;
			c.BackColor = Color.White;
			c.ForeColor = Color.FromArgb(15, 23, 42);
			c.Font = new Font("Segoe UI", 9.75f);
			c.Cursor = Cursors.Hand;
		}
		foreach (TextBox t in new[] { txtOTP, CAAA0 })
		{
			t.BorderStyle = BorderStyle.None;
			t.BackColor = Color.White;
			t.ForeColor = Color.FromArgb(15, 23, 42);
			t.Font = new Font("Segoe UI Semibold", 10f);
			t.Enter += delegate { Invalidate(); };
			t.Leave += delegate { Invalidate(); };
		}

		// ---- layout (rows of 28px boxes) ----
		int fx = ExS(118), bh = ExS(28);
		int r1 = ExS(50), r2 = ExS(86), r3 = ExS(120);

		lblTime.Location = new Point(ExS(14), r1 - ExS(3));
		label1.Location = new Point(ExS(15), r1 + ExS(14));
		cboSeconds.Bounds = new Rectangle(fx, r1 + (bh - cboSeconds.Height) / 2, ExS(42), cboSeconds.Height);
		lblDot.Location = new Point(cboSeconds.Right + ExS(1), r1 - ExS(2));
		cboPartSeconds.Bounds = new Rectangle(cboSeconds.Right + ExS(14), cboSeconds.Top, ExS(42), cboPartSeconds.Height);

		label2.Location = new Point(ExS(14), r2 + (bh - label2.PreferredHeight) / 2);
		txtOTP.Bounds = new Rectangle(fx, r2 + (bh - txtOTP.Height) / 2, ExS(92), txtOTP.Height);

		lblOTP.Location = new Point(ExS(14), r3 + (bh - lblOTP.PreferredHeight) / 2);
		CAAA0.Bounds = new Rectangle(fx, r3 + (bh - CAAA0.Height) / 2, ExS(92), CAAA0.Height);

		int bx = ExS(228), bw = ExS(60);
		btnOk.Bounds = new Rectangle(bx, r1, bw, bh);
		btnOkk.Bounds = new Rectangle(bx, r2, bw, bh);
		btnOkkk.Bounds = new Rectangle(bx, r3, bw, bh);
		foreach (Button b in new[] { btnOk, btnOkk, btnOkkk })
		{
			b.FlatStyle = FlatStyle.Flat;
			b.FlatAppearance.BorderSize = 0;
			b.FlatAppearance.MouseOverBackColor = Color.White;
			b.FlatAppearance.MouseDownBackColor = Color.White;
			b.BackColor = Color.White;
			b.Font = new Font("Segoe UI Semibold", 9f);
			b.Cursor = Cursors.Hand;
			b.Paint += ExBtnPaint;
			Button bb = b;
			b.MouseEnter += delegate { exHotBtn = bb; bb.Invalidate(); };
			b.MouseLeave += delegate { if (exHotBtn == bb) exHotBtn = null; if (exDownBtn == bb) exDownBtn = null; bb.Invalidate(); };
			b.MouseDown += delegate { exDownBtn = bb; bb.Invalidate(); };
			b.MouseUp += delegate { exDownBtn = null; bb.Invalidate(); };
		}

		lblPTMsg.AutoSize = false;
		lblPTMsg.BackColor = Color.FromArgb(255, 247, 237);
		lblPTMsg.ForeColor = Color.FromArgb(194, 65, 12);
		lblPTMsg.Font = new Font("Segoe UI Semibold", 8.5f);
		lblPTMsg.TextAlign = ContentAlignment.MiddleCenter;
		lblPTMsg.Bounds = new Rectangle(1, ClientSize.Height - ExS(24), ClientSize.Width - 2, ExS(23));

		Paint += ExFormPaint;
	}

	private static System.Drawing.Drawing2D.GraphicsPath ExRound(RectangleF r, float rad)
	{
		System.Drawing.Drawing2D.GraphicsPath p = new System.Drawing.Drawing2D.GraphicsPath();
		float d = Math.Min(rad * 2f, Math.Min(r.Width, r.Height));
		p.AddArc(r.X, r.Y, d, d, 180f, 90f);
		p.AddArc(r.Right - d, r.Y, d, d, 270f, 90f);
		p.AddArc(r.Right - d, r.Bottom - d, d, d, 0f, 90f);
		p.AddArc(r.X, r.Bottom - d, d, d, 90f, 90f);
		p.CloseFigure();
		return p;
	}

	private void ExHeaderPaint(object sender, PaintEventArgs e)
	{
		Graphics g = e.Graphics;
		Rectangle r = B0AAA.ClientRectangle;
		if (r.Width <= 0 || r.Height <= 0) return;
		int strip = ExS(3);
		Rectangle body = new Rectangle(0, 0, r.Width, r.Height - strip);
		using (var hb = new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0, 0, r.Width + 1, r.Height), Color.FromArgb(15, 23, 42), Color.FromArgb(30, 41, 82), 0f))
			g.FillRectangle(hb, body);
		using (var sb = new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0, 0, r.Width + 1, strip + 1), Color.FromArgb(249, 115, 22), Color.FromArgb(245, 158, 11), 0f))
			g.FillRectangle(sb, 0, r.Height - strip, r.Width, strip);
		g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
		using (var deco = new SolidBrush(Color.FromArgb(12, 255, 255, 255)))
			g.FillEllipse(deco, r.Width - ExS(110), -ExS(40), ExS(120), ExS(120));
		// saffron accent pill before the title
		using (var ab = new SolidBrush(Color.FromArgb(249, 115, 22)))
		using (var ap = ExRound(new RectangleF(ExS(11), (body.Height - ExS(16)) / 2f, ExS(4), ExS(16)), ExS(2)))
			g.FillPath(ab, ap);
	}

	private void ExClosePaint(object sender, PaintEventArgs e)
	{
		Graphics g = e.Graphics;
		g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
		RectangleF r = new RectangleF(0.5f, 0.5f, C0AA0.Width - 1.5f, C0AA0.Height - 1.5f);
		if (exCloseDown) r.Offset(0, 1);
		Color fill = exCloseDown ? Color.FromArgb(185, 28, 28) : exCloseHot ? Color.FromArgb(239, 68, 68) : Color.FromArgb(28, 255, 255, 255);
		using (var p = ExRound(r, ExS(6)))
		{
			using (var b = new SolidBrush(fill)) g.FillPath(b, p);
			if (!exCloseHot)
				using (var bp = new Pen(Color.FromArgb(50, 255, 255, 255), 1f)) g.DrawPath(bp, p);
		}
		float cx = r.X + r.Width / 2f, cy = r.Y + r.Height / 2f, k = ExS(4.5f);
		using (var xp = new Pen(Color.White, Math.Max(1.6f, 1.8f * exS)))
		{
			xp.StartCap = xp.EndCap = System.Drawing.Drawing2D.LineCap.Round;
			g.DrawLine(xp, cx - k, cy - k, cx + k, cy + k);
			g.DrawLine(xp, cx + k, cy - k, cx - k, cy + k);
		}
	}

	private void ExBtnPaint(object sender, PaintEventArgs e)
	{
		Button b = (Button)sender;
		Graphics g = e.Graphics;
		g.Clear(Color.White);
		g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
		bool hot = exHotBtn == b, down = exDownBtn == b;
		RectangleF r = new RectangleF(1f, 1f, b.Width - 2.5f, b.Height - 3f);
		if (down) r.Offset(0, 1);
		Color text;
		using (var p = ExRound(r, ExS(7)))
		{
			if (b == btnOk)
			{
				Color c1 = down ? Color.FromArgb(234, 88, 12) : hot ? Color.FromArgb(251, 146, 60) : Color.FromArgb(249, 115, 22);
				Color c2 = down ? Color.FromArgb(194, 65, 12) : hot ? Color.FromArgb(249, 115, 22) : Color.FromArgb(234, 88, 12);
				using (var lb = new System.Drawing.Drawing2D.LinearGradientBrush(new RectangleF(r.X, r.Y - 1, r.Width, r.Height + 2), c1, c2, 90f))
					g.FillPath(lb, p);
				text = Color.White;
			}
			else
			{
				using (var fb = new SolidBrush(down ? Color.FromArgb(224, 231, 255) : hot ? Color.FromArgb(238, 242, 255) : Color.FromArgb(248, 250, 252)))
					g.FillPath(fb, p);
				using (var bp = new Pen(hot ? Color.FromArgb(30, 64, 175) : Color.FromArgb(148, 163, 184), 1f))
					g.DrawPath(bp, p);
				text = Color.FromArgb(30, 41, 82);
			}
		}
		TextRenderer.DrawText(g, b.Text, b.Font, Rectangle.Round(r), text,
			TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
	}

	private void ExFormPaint(object sender, PaintEventArgs e)
	{
		Graphics g = e.Graphics;
		g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
		int pad = ExS(7), bh = ExS(28);
		foreach (TextBox t in new[] { txtOTP, CAAA0 })
		{
			if (!t.Visible) continue;
			RectangleF box = new RectangleF(t.Left - pad + 0.5f, t.Top + t.Height / 2f - bh / 2f + 0.5f, t.Width + pad * 2 - 1, bh - 1);
			using (var p = ExRound(box, ExS(6)))
			{
				using (var fb = new SolidBrush(Color.White)) g.FillPath(fb, p);
				bool focus = t.Focused;
				using (var bp = new Pen(focus ? Color.FromArgb(249, 115, 22) : Color.FromArgb(203, 213, 225), focus ? 1.6f : 1f))
					g.DrawPath(bp, p);
			}
		}
		foreach (ComboBox c in new[] { cboSeconds, cboPartSeconds })
		{
			if (!c.Visible) continue;
			RectangleF box = new RectangleF(c.Left - 2.5f, c.Top - 2.5f, c.Width + 4f, c.Height + 4f);
			using (var p = ExRound(box, ExS(5)))
			using (var bp = new Pen(Color.FromArgb(203, 213, 225), 1f))
				g.DrawPath(bp, p);
		}
		g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
		using (var ob = new Pen(Color.FromArgb(203, 213, 225), 1f))
			g.DrawRectangle(ob, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && BAAAA != null)
		{
			BAAAA.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		new System.ComponentModel.ComponentResourceManager(typeof(APP_FRAMEWORK.frmOTP));
		this.CAAA0 = new System.Windows.Forms.TextBox();
		this.lblTime = new System.Windows.Forms.Label();
		this.btnOk = new System.Windows.Forms.Button();
		this.cboSeconds = new System.Windows.Forms.ComboBox();
		this.lblDot = new System.Windows.Forms.Label();
		this.cboPartSeconds = new System.Windows.Forms.ComboBox();
		this.label1 = new System.Windows.Forms.Label();
		this.lblOTP = new System.Windows.Forms.Label();
		this.lblPTMsg = new System.Windows.Forms.Label();
		this.btnOkkk = new System.Windows.Forms.Button();
		this.btnOkk = new System.Windows.Forms.Button();
		this.label2 = new System.Windows.Forms.Label();
		this.txtOTP = new System.Windows.Forms.TextBox();
		this.B0AAA = new System.Windows.Forms.Panel();
		this.C0AA0 = new Bunifu.Framework.UI.BunifuImageButton();
		this.label3 = new System.Windows.Forms.Label();
		this.B0AAA.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.C0AA0).BeginInit();
		base.SuspendLayout();
		this.CAAA0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.CAAA0.Location = new System.Drawing.Point(79, 93);
		this.CAAA0.MaxLength = 20;
		this.CAAA0.Name = "txtFare";
		this.CAAA0.Size = new System.Drawing.Size(80, 20);
		this.CAAA0.TabIndex = 5;
		this.lblTime.AutoSize = true;
		this.lblTime.Font = new System.Drawing.Font("Corbel", 10.25f);
		this.lblTime.Location = new System.Drawing.Point(6, 37);
		this.lblTime.Name = "lblTime";
		this.lblTime.Size = new System.Drawing.Size(83, 17);
		this.lblTime.TabIndex = 4;
		this.lblTime.Text = "Submit Time";
		this.btnOk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnOk.BackColor = System.Drawing.Color.Transparent;
		this.btnOk.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.btnOk.Location = new System.Drawing.Point(176, 34);
		this.btnOk.Name = "btnOk";
		this.btnOk.Size = new System.Drawing.Size(60, 24);
		this.btnOk.TabIndex = 17;
		this.btnOk.Text = "Save";
		this.btnOk.UseVisualStyleBackColor = false;
		this.btnOk.Click += new System.EventHandler(btnOk_Click);
		this.cboSeconds.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboSeconds.FormattingEnabled = true;
		this.cboSeconds.Location = new System.Drawing.Point(79, 34);
		this.cboSeconds.Name = "cboSeconds";
		this.cboSeconds.Size = new System.Drawing.Size(36, 21);
		this.cboSeconds.TabIndex = 19;
		this.lblDot.AutoSize = true;
		this.lblDot.Font = new System.Drawing.Font("Arial Black", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblDot.Location = new System.Drawing.Point(113, 30);
		this.lblDot.Name = "lblDot";
		this.lblDot.Size = new System.Drawing.Size(15, 23);
		this.lblDot.TabIndex = 20;
		this.lblDot.Text = ".";
		this.cboPartSeconds.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboPartSeconds.FormattingEnabled = true;
		System.Windows.Forms.ComboBox.ObjectCollection items = this.cboPartSeconds.Items;
//		items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		this.cboPartSeconds.Location = new System.Drawing.Point(123, 34);
		this.cboPartSeconds.Name = "cboPartSeconds";
		this.cboPartSeconds.Size = new System.Drawing.Size(36, 21);
		this.cboPartSeconds.TabIndex = 21;
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Corbel", 10.25f);
		this.label1.Location = new System.Drawing.Point(6, 53);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(71, 17);
		this.label1.TabIndex = 22;
		this.label1.Text = "( Seconds )";
		this.lblOTP.AutoSize = true;
		this.lblOTP.Font = new System.Drawing.Font("Corbel", 10.25f);
		this.lblOTP.Location = new System.Drawing.Point(6, 96);
		this.lblOTP.Name = "lblOTP";
		this.lblOTP.Size = new System.Drawing.Size(67, 17);
		this.lblOTP.TabIndex = 23;
		this.lblOTP.Text = "Fare Limit";
		this.lblPTMsg.AutoSize = true;
		this.lblPTMsg.BackColor = System.Drawing.Color.FromArgb(0, 127, 166);
		this.lblPTMsg.Font = new System.Drawing.Font("Book Antiqua", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPTMsg.ForeColor = System.Drawing.Color.White;
		this.lblPTMsg.Location = new System.Drawing.Point(-1, 116);
		this.lblPTMsg.Name = "lblPTMsg";
		this.lblPTMsg.Size = new System.Drawing.Size(244, 17);
		this.lblPTMsg.TabIndex = 24;
		this.lblPTMsg.Text = "Set Fare limit PT Quota me hi Apply Hoga.";
		this.lblPTMsg.Visible = false;
		this.btnOkkk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnOkkk.BackColor = System.Drawing.Color.Transparent;
		this.btnOkkk.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.btnOkkk.Location = new System.Drawing.Point(176, 92);
		this.btnOkkk.Name = "btnOkkk";
		this.btnOkkk.Size = new System.Drawing.Size(60, 22);
		this.btnOkkk.TabIndex = 1093;
		this.btnOkkk.Text = "Set fare";
		this.btnOkkk.UseVisualStyleBackColor = false;
		this.btnOkkk.Click += new System.EventHandler(btnOkkk_Click);
		this.btnOkk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnOkk.BackColor = System.Drawing.Color.Transparent;
		this.btnOkk.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.btnOkk.Location = new System.Drawing.Point(176, 64);
		this.btnOkk.Name = "btnOkk";
		this.btnOkk.Size = new System.Drawing.Size(60, 22);
		this.btnOkk.TabIndex = 1096;
		this.btnOkk.Text = "Set otp";
		this.btnOkk.UseVisualStyleBackColor = false;
		this.btnOkk.Click += new System.EventHandler(btnOkk_Click);
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Corbel", 10.25f);
		this.label2.Location = new System.Drawing.Point(6, 70);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(71, 17);
		this.label2.TabIndex = 1095;
		this.label2.Text = "OTP Setup";
		this.txtOTP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtOTP.Location = new System.Drawing.Point(79, 67);
		this.txtOTP.MaxLength = 20;
		this.txtOTP.Name = "txtOTP";
		this.txtOTP.Size = new System.Drawing.Size(80, 20);
		this.txtOTP.TabIndex = 1094;
		this.B0AAA.BackColor = System.Drawing.Color.FromArgb(0, 127, 166);
		this.B0AAA.Controls.Add(this.C0AA0);
		this.B0AAA.Controls.Add(this.label3);
		this.B0AAA.Dock = System.Windows.Forms.DockStyle.Top;
		this.B0AAA.ForeColor = System.Drawing.Color.FromArgb(17, 17, 18);
		this.B0AAA.Location = new System.Drawing.Point(0, 0);
		this.B0AAA.Name = "pnlHeader";
		this.B0AAA.Size = new System.Drawing.Size(238, 28);
		this.B0AAA.TabIndex = 1209;
		this.C0AA0.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.C0AA0.BackColor = System.Drawing.Color.FromArgb(155, 93, 229);
		this.C0AA0.Cursor = System.Windows.Forms.Cursors.Hand;
		this.C0AA0.ImageActive = null;
		this.C0AA0.Location = new System.Drawing.Point(208, 4);
		this.C0AA0.Name = "btnClose";
		this.C0AA0.Size = new System.Drawing.Size(26, 20);
		this.C0AA0.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.C0AA0.TabIndex = 1;
		this.C0AA0.TabStop = false;
		this.C0AA0.Zoom = 10;
		this.C0AA0.Click += new System.EventHandler(C0AA0_Click);
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Corbel", 14.25f);
		this.label3.ForeColor = System.Drawing.Color.White;
		this.label3.Location = new System.Drawing.Point(5, 4);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(79, 23);
		this.label3.TabIndex = 0;
		this.label3.Text = "Set Time";
		base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = System.Drawing.Color.FromArgb(0, 127, 166);
		base.ClientSize = new System.Drawing.Size(238, 133);
		base.Controls.Add(this.B0AAA);
		base.Controls.Add(this.btnOkk);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.txtOTP);
		base.Controls.Add(this.btnOkkk);
		base.Controls.Add(this.lblPTMsg);
		base.Controls.Add(this.lblOTP);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.cboPartSeconds);
		base.Controls.Add(this.cboSeconds);
		base.Controls.Add(this.btnOk);
		base.Controls.Add(this.CAAA0);
		base.Controls.Add(this.lblTime);
		base.Controls.Add(this.lblDot);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "frmOTP";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		base.Load += new System.EventHandler(frmOTP_Load);
		this.B0AAA.ResumeLayout(false);
		this.B0AAA.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.C0AA0).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
