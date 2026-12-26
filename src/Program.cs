using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AuroraRgb
{
    internal sealed class ZoneState
    {
        public int briLv = 6;
        public int devIdx = 0;
        public int ledColor0 = 16711680;
        public int ledColor1 = 0;
        public int ledColor2 = 0;
        public int ledMode = 0;
        public int ledType = 1;
        public int spLv = 6;
    }

    internal sealed class ModeItem
    {
        public string Name;
        public int Value;
        public ModeItem(string n, int v) { Name = n; Value = v; }
        public override string ToString() { return Name; }
    }

    internal enum ButtonKind { Primary, Secondary, Ghost, Danger }

    internal static class Theme
    {
        public static readonly Color Ink = Color.FromArgb(5, 7, 12);
        public static readonly Color Card = Color.FromArgb(17, 22, 31);
        public static readonly Color CardHi = Color.FromArgb(23, 30, 42);
        public static readonly Color Field = Color.FromArgb(10, 14, 21);
        public static readonly Color Hair = Color.FromArgb(38, 48, 64);
        public static readonly Color Text = Color.FromArgb(234, 241, 251);
        public static readonly Color Muted = Color.FromArgb(159, 176, 198);
        public static readonly Color Dim = Color.FromArgb(106, 122, 143);
        public static readonly Color Lime = Color.FromArgb(139, 241, 58);
        public static readonly Color Lime2 = Color.FromArgb(70, 192, 0);
        public static readonly Color Cyan = Color.FromArgb(57, 213, 255);
        public static readonly Color Violet = Color.FromArgb(155, 107, 255);
        public static readonly Color Error = Color.FromArgb(240, 120, 130);
        public static readonly Color InkOnAccent = Color.FromArgb(6, 20, 10);
        public static readonly Font BaseFont = new Font("Microsoft YaHei UI", 9F);
        public static readonly Font SmallFont = new Font("Microsoft YaHei UI", 8.25F);
        public static readonly Font TinyFont = new Font("Microsoft YaHei UI", 7.75F);
        public static readonly Font LabelBold = new Font("Microsoft YaHei UI", 8.5F, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold);

        public static GraphicsPath Round(RectangleF r, float rad)
        {
            GraphicsPath p = new GraphicsPath();
            if (rad <= 0.5f)
            {
                p.AddRectangle(r);
                p.CloseFigure();
                return p;
            }
            float d = Math.Min(rad * 2f, Math.Min(r.Width, r.Height));
            p.AddArc(r.X, r.Y, d, d, 180f, 90f);
            p.AddArc(r.Right - d, r.Y, d, d, 270f, 90f);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0f, 90f);
            p.AddArc(r.X, r.Bottom - d, d, d, 90f, 90f);
            p.CloseFigure();
            return p;
        }
    }

    internal enum CardIcon { Computer, Memory, Chip, Motherboard, LightStrip }

    internal static class Icons
    {
        public static void DrawLogo(Graphics g, RectangleF r, float s)
        {
            float cx = r.X + r.Width * 0.5f;
            float cy = r.Y + r.Height * 0.5f;
            float rad = r.Width * 0.33f;
            float pw = Math.Max(2.0f, r.Width * 0.125f);
            RectangleF ring = new RectangleF(cx - rad, cy - rad, rad * 2f, rad * 2f);
            Color[] cols = new Color[] { Theme.Lime, Theme.Cyan, Theme.Violet };
            float[] starts = new float[] { 200f, 320f, 80f };
            for (int i = 0; i < 3; i++)
            {
                using (Pen glow = new Pen(Color.FromArgb(46, cols[i]), pw * 2.4f))
                {
                    glow.StartCap = LineCap.Round; glow.EndCap = LineCap.Round;
                    g.DrawArc(glow, ring, starts[i], 92f);
                }
                using (Pen p = new Pen(cols[i], pw))
                {
                    p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                    g.DrawArc(p, ring, starts[i], 92f);
                }
            }
            using (SolidBrush b = new SolidBrush(Color.FromArgb(235, 240, 250)))
                g.FillEllipse(b, cx - rad * 0.24f, cy - rad * 0.24f, rad * 0.48f, rad * 0.48f);
        }

        public static void DrawCardIcon(Graphics g, CardIcon kind, RectangleF r, Color c, float s)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float penW = Math.Max(1.2f, 1.6f * s);
            using (Pen p = new Pen(c, penW))
            {
                p.LineJoin = LineJoin.Round;
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                if (kind == CardIcon.Computer)
                {
                    RectangleF scr = new RectangleF(r.X + r.Width * 0.08f, r.Y + r.Height * 0.14f, r.Width * 0.84f, r.Height * 0.54f);
                    g.DrawRectangle(p, scr.X, scr.Y, scr.Width, scr.Height);
                    g.DrawLine(p, r.X + r.Width * 0.5f, r.Y + r.Height * 0.68f, r.X + r.Width * 0.5f, r.Y + r.Height * 0.86f);
                    g.DrawLine(p, r.X + r.Width * 0.3f, r.Y + r.Height * 0.88f, r.X + r.Width * 0.7f, r.Y + r.Height * 0.88f);
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(170, c)))
                        g.FillRectangle(b, scr.X + scr.Width * 0.12f, scr.Y + scr.Height * 0.36f, scr.Width * 0.76f, scr.Height * 0.28f);
                }
                else if (kind == CardIcon.Memory)
                {
                    GraphicsState st = g.Save();
                    g.TranslateTransform(r.X + r.Width * 0.5f, r.Y + r.Height * 0.5f);
                    g.RotateTransform(-22f);
                    float w = r.Width * 0.92f, h = r.Height * 0.46f;
                    RectangleF body = new RectangleF(-w / 2f, -h / 2f, w, h);
                    g.DrawRectangle(p, body.X, body.Y, body.Width, body.Height);
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(190, c)))
                    {
                        for (int i = 0; i < 3; i++)
                            g.FillRectangle(b, -w * 0.36f + i * w * 0.26f, -h * 0.22f, w * 0.16f, h * 0.44f);
                    }
                    for (int i = 0; i < 6; i++)
                    {
                        float px = -w * 0.4f + i * w * 0.16f;
                        g.DrawLine(p, px, h / 2f, px, h / 2f + h * 0.30f);
                    }
                    g.Restore(st);
                }
                else if (kind == CardIcon.Chip)
                {
                    RectangleF chip = new RectangleF(r.X + r.Width * 0.22f, r.Y + r.Height * 0.22f, r.Width * 0.56f, r.Height * 0.56f);
                    g.DrawRectangle(p, chip.X, chip.Y, chip.Width, chip.Height);
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(190, c)))
                        g.FillRectangle(b, r.X + r.Width * 0.38f, r.Y + r.Height * 0.38f, r.Width * 0.24f, r.Height * 0.24f);
                    float[] u = { 0.36f, 0.5f, 0.64f };
                    for (int i = 0; i < u.Length; i++)
                    {
                        g.DrawLine(p, r.X + r.Width * u[i], r.Y + r.Height * 0.06f, r.X + r.Width * u[i], r.Y + r.Height * 0.22f);
                        g.DrawLine(p, r.X + r.Width * u[i], r.Y + r.Height * 0.78f, r.X + r.Width * u[i], r.Y + r.Height * 0.94f);
                        g.DrawLine(p, r.X + r.Width * 0.06f, r.Y + r.Height * u[i], r.X + r.Width * 0.22f, r.Y + r.Height * u[i]);
                        g.DrawLine(p, r.X + r.Width * 0.78f, r.Y + r.Height * u[i], r.X + r.Width * 0.94f, r.Y + r.Height * u[i]);
                    }
                }
                else if (kind == CardIcon.Motherboard)
                {
                    RectangleF board = new RectangleF(r.X + r.Width * 0.1f, r.Y + r.Height * 0.08f, r.Width * 0.8f, r.Height * 0.84f);
                    g.DrawRectangle(p, board.X, board.Y, board.Width, board.Height);
                    g.DrawRectangle(p, r.X + r.Width * 0.26f, r.Y + r.Height * 0.22f, r.Width * 0.3f, r.Height * 0.3f);
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(190, c)))
                    {
                        g.FillRectangle(b, r.X + r.Width * 0.66f, r.Y + r.Height * 0.24f, r.Width * 0.14f, r.Height * 0.3f);
                        g.FillRectangle(b, r.X + r.Width * 0.66f, r.Y + r.Height * 0.62f, r.Width * 0.14f, r.Height * 0.2f);
                    }
                }
                else
                {
                    GraphicsState st = g.Save();
                    g.TranslateTransform(r.X + r.Width * 0.5f, r.Y + r.Height * 0.5f);
                    g.RotateTransform(-28f);
                    float w = r.Width * 0.9f, h = r.Height * 0.34f;
                    RectangleF strip = new RectangleF(-w / 2f, -h / 2f, w, h);
                    g.DrawRectangle(p, strip.X, strip.Y, strip.Width, strip.Height);
                    using (SolidBrush b = new SolidBrush(c))
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            float cx = strip.X + strip.Width * (0.2f + i * 0.3f);
                            float rr = r.Height * 0.095f;
                            g.FillEllipse(b, cx - rr, -rr, rr * 2f, rr * 2f);
                        }
                    }
                    g.Restore(st);
                }
            }
        }
    }

    internal sealed class HeaderBackdrop : Panel
    {
        public float UiScale = 1f;
        public float DpiComp = 1f;
        public float ContentPad = 20f;

        public HeaderBackdrop()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Theme.Ink;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = ClientRectangle;
            if (r.Width <= 0 || r.Height <= 0) return;
            float s = UiScale;
            using (LinearGradientBrush lb = new LinearGradientBrush(new Rectangle(0, 0, r.Width, r.Height + 1), Color.FromArgb(14, 20, 32), Theme.Ink, 90f))
                g.FillRectangle(lb, r);
            DrawGlow(g, new PointF(ContentPad - 90f * s, Height + 90f * s), 430f * s, Color.FromArgb(44, 139, 241, 58));
            DrawGlow(g, new PointF(Width - ContentPad + 60f * s, -90f * s), 400f * s, Color.FromArgb(36, 57, 213, 255));
            DrawGlow(g, new PointF(ContentPad + 560f * s, Height + 110f * s), 320f * s, Color.FromArgb(24, 155, 107, 255));
            using (Pen p = new Pen(Theme.Hair, 1f)) g.DrawLine(p, ContentPad, Height - 1, Width - ContentPad, Height - 1);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = UiScale;
            RectangleF logo = new RectangleF(ContentPad + 2f * s, 18f * s, 42f * s, 42f * s);
            Icons.DrawLogo(g, logo, s);
            float tx = ContentPad + 54f * s;
            SizeF ts;
            using (Font bf = new Font("Segoe UI", 17F * s * DpiComp, FontStyle.Bold))
            {
            using (SolidBrush b = new SolidBrush(Theme.Text)) g.DrawString("Aurora RGB", bf, b, tx, 10f * s);
            ts = g.MeasureString("Aurora RGB", bf);
            }
            using (Font tf = new Font("Microsoft YaHei UI", 8.5F * s * DpiComp, FontStyle.Bold))
            using (SolidBrush tb = new SolidBrush(Theme.Dim))
                g.DrawString("独立版", tf, tb, tx + ts.Width + 6f * s, 18f * s);
        }

        private static void DrawGlow(Graphics g, PointF center, float radius, Color color)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(center.X - radius, center.Y - radius, radius * 2f, radius * 2f);
                using (PathGradientBrush b = new PathGradientBrush(path))
                {
                    b.CenterColor = color;
                    b.SurroundColors = new Color[] { Color.FromArgb(0, color.R, color.G, color.B) };
                    g.FillPath(b, path);
                }
            }
        }
    }

    internal sealed class CardPanel : Panel
    {
        public string Title = "";
        public string Badge = "";
        public Color Accent = Theme.Lime;
        public Color BadgeColor = Theme.Cyan;
        public CardIcon Icon = CardIcon.Computer;
        public float UiScale = 1f;
        public float DpiComp = 1f;

        public CardPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Theme.Card;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color parentBg = Parent != null ? Parent.BackColor : Theme.Ink;
            g.Clear(parentBg);
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (GraphicsPath p = Theme.Round(r, 16f * UiScale)) using (SolidBrush b = new SolidBrush(Theme.Card)) g.FillPath(b, p);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Width <= 2 || Height <= 2) return;
            float s = UiScale;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (GraphicsPath p = Theme.Round(r, 16f * s)) using (Pen pen = new Pen(Theme.Hair, 1f)) g.DrawPath(pen, p);
            Icons.DrawCardIcon(g, Icon, new RectangleF(18f * s, 12f * s, 20f * s, 18f * s), Accent, s);
            using (Font tf = new Font(Theme.TitleFont.FontFamily, Theme.TitleFont.SizeInPoints * s * DpiComp, FontStyle.Bold))
            using (SolidBrush tb = new SolidBrush(Theme.Text)) g.DrawString(Title, tf, tb, 46f * s, 10f * s);
            if (!string.IsNullOrEmpty(Badge))
            {
                using (Font bf = new Font(Theme.TinyFont.FontFamily, Theme.TinyFont.SizeInPoints * s * DpiComp, FontStyle.Regular))
                {
                    float tw = g.MeasureString(Badge, bf).Width;
                    RectangleF br = new RectangleF(Width - tw - 34f * s, 12f * s, tw + 18f * s, 20f * s);
                    using (GraphicsPath bp = Theme.Round(br, 10f * s))
                    {
                        using (SolidBrush bb = new SolidBrush(Color.FromArgb(26, BadgeColor))) g.FillPath(bb, bp);
                        using (Pen bpn = new Pen(Color.FromArgb(85, BadgeColor), 1f)) g.DrawPath(bpn, bp);
                    }
                    using (SolidBrush bb = new SolidBrush(BadgeColor)) g.DrawString(Badge, bf, bb, br.X + 9f * s, br.Y + 3f * s);
                }
            }
        }
    }

    internal sealed class PillButton : Button
    {
        public ButtonKind Kind;
        public float UiScale = 1f;
        private bool hovered;
        private bool pressed;

        public PillButton(string text, ButtonKind kind)
        {
            Kind = kind;
            Text = text;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            BackColor = Theme.Card;
            ForeColor = Theme.Text;
            Font = Theme.LabelBold;
            Cursor = Cursors.Hand;
            TabStop = false;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hovered = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs mevent) { pressed = true; Invalidate(); base.OnMouseDown(mevent); }
        protected override void OnMouseUp(MouseEventArgs mevent) { pressed = false; Invalidate(); base.OnMouseUp(mevent); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.Card);
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            Color textColor;
            using (GraphicsPath p = Theme.Round(r, 9f * Math.Max(0.8f, Height / 32f)))
            {
                if (Kind == ButtonKind.Primary)
                {
                    Color c1 = hovered ? Color.FromArgb(166, 250, 100) : Theme.Lime;
                    Color c2 = hovered ? Color.FromArgb(96, 215, 10) : Theme.Lime2;
                    if (pressed) { c1 = Color.FromArgb(120, 210, 50); c2 = Color.FromArgb(70, 160, 0); }
                    using (LinearGradientBrush lb = new LinearGradientBrush(r, c1, c2, 20f)) g.FillPath(lb, p);
                    using (Pen pn = new Pen(Color.FromArgb(120, Theme.Lime), 1f)) g.DrawPath(pn, p);
                    textColor = Theme.InkOnAccent;
                }
                else if (Kind == ButtonKind.Secondary)
                {
                    Color fill = hovered ? Color.FromArgb(33, 44, 60) : Color.FromArgb(22, 29, 41);
                    using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
                    using (Pen pn = new Pen(hovered ? Color.FromArgb(110, Theme.Lime) : Theme.Hair, 1f)) g.DrawPath(pn, p);
                    textColor = Theme.Text;
                }
                else if (Kind == ButtonKind.Danger)
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(58, 24, 30))) g.FillPath(b, p);
                    using (Pen pn = new Pen(Color.FromArgb(150, 70, 80), 1f)) g.DrawPath(pn, p);
                    textColor = Color.FromArgb(246, 188, 188);
                }
                else
                {
                    using (SolidBrush b = new SolidBrush(hovered ? Color.FromArgb(26, 33, 45) : Color.FromArgb(13, 18, 26))) g.FillPath(b, p);
                    using (Pen pn = new Pen(Theme.Hair, 1f)) g.DrawPath(pn, p);
                    textColor = hovered ? Theme.Text : Theme.Muted;
                }
            }
            if (!Enabled) textColor = Theme.Dim;
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                using (SolidBrush tb = new SolidBrush(textColor)) g.DrawString(Text, Font, tb, r, sf);
            }
        }
    }

    internal sealed class ColorPillButton : Button
    {
        public float Radius = 9f;
        public float UiScale = 1f;
        private bool hovered;

        public ColorPillButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Font = Theme.LabelBold;
            Cursor = Cursors.Hand;
            TabStop = false;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hovered = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnBackColorChanged(EventArgs e) { Invalidate(); base.OnBackColorChanged(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.Card);
            RectangleF r = new RectangleF(1f, 1f, Width - 2f, Height - 2f);
            using (GraphicsPath p = Theme.Round(r, Radius * UiScale))
            {
                using (SolidBrush b = new SolidBrush(this.BackColor)) g.FillPath(b, p);
                Color bc = hovered ? Color.White : Color.FromArgb(110, 255, 255, 255);
                using (Pen pen = new Pen(bc, 1f)) g.DrawPath(pen, p);
            }
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                using (SolidBrush tb = new SolidBrush(this.ForeColor)) g.DrawString(Text, Font, tb, r, sf);
            }
        }
    }

    internal sealed class ZoneControls
    {
        public CardPanel Box;
        public ComboBox Mode;
        public Button BtnColor;
        public Button BtnColor2;
        public Button BtnColor3;
        public NumericUpDown Bri;
        public NumericUpDown Spd;
        public Button BtnApply;
        public Label Info;
    }

    internal sealed class Device
    {
        public object Mb;
        public Assembly MbAsm;
        public Type MbType;
        public string DeviceName = "";
        public string MbId = "";
        public int DevId;
        public string LedCtrlBy = "";
        public string InitCode = "";
        public string DriverState = "";
        public List<string> ZoneNames = new List<string>();
        public string LastError = "";
        public Assembly MemAsm;
        public object MemPdm;
        public bool MemSupported;
        public int MemDimmCount;
        public int MemLedCount;
        public string MemVendor = "";
        public string MemLastError = "";

        public static Exception Unwrap(Exception ex)
        {
            while (ex is TargetInvocationException && ex.InnerException != null) ex = ex.InnerException;
            return ex;
        }

        public bool Initialize()
        {
            LastError = "";
            try
            {
                string dir = AppDomain.CurrentDomain.BaseDirectory;
                string path = Path.Combine(dir, "RgbMotherboard.dll");
                if (!File.Exists(path)) { LastError = "找不到 RgbMotherboard.dll（请保持程序目录完整）"; return false; }
                // gdrv3 is a demand-start kernel service. After a cold reboot it is stopped,
                // but the managed RGB_Motherboard ctor still reports DevId/LedCtrlBy fine while
                // SMBus writes silently do nothing. Ensure the service is RUNNING before the first Create().
                EnsureDriver();
                MbAsm = Assembly.Load(File.ReadAllBytes(path));
                MbType = MbAsm.GetType("RgbMotherboard.RGB_Motherboard", true);
                Create();
                if (DevId == 0 || LedCtrlBy == "Unknown" || (InitCode != "" && InitCode != "0"))
                {
                    EnsureDriver();
                    Create();
                }
                if (DevId == 0)
                {
                    LastError = "未能初始化主板 RGB 控制器（DevId=0，驱动/权限异常）";
                    return false;
                }
                InitMemory();
                return true;
            }
            catch (Exception ex) { LastError = Unwrap(ex).Message; return false; }
        }

        private void Create()
        {
            Mb = Activator.CreateInstance(MbType);
            DevId = ToInt(GetField(Mb, "<DevId>k__BackingField"));
            DeviceName = ToStr(GetField(Mb, "<DeviceName>k__BackingField"));
            MbId = ToStr(GetField(Mb, "<MB_Id>k__BackingField"));
            LedCtrlBy = ToStr(GetField(Mb, "LedCtrlBy"));
            InitCode = ToStr(GetField(Mb, "uSMBCtrlInitSucc"));
            ReadZoneNames();
        }

        private void ReadZoneNames()
        {
            ZoneNames.Clear();
            try
            {
                object listObj = GetField(Mb, "lstRgbZoneInfos");
                System.Collections.IEnumerable en = listObj as System.Collections.IEnumerable;
                if (en == null) return;
                foreach (object item in en)
                {
                    string desc = "";
                    if (item != null)
                    {
                        PropertyInfo pi = item.GetType().GetProperty("znDesc", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (pi != null) desc = ToStr(pi.GetValue(item, null));
                        if (string.IsNullOrEmpty(desc))
                        {
                            FieldInfo fi = item.GetType().GetField("<znDesc>k__BackingField", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                            if (fi != null) desc = ToStr(fi.GetValue(item));
                        }
                    }
                    ZoneNames.Add(desc);
                }
            }
            catch { }
        }

        private static string QueryDriverState()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("sc.exe", "query gdrv3");
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                using (Process p = Process.Start(psi))
                {
                    if (p == null) return "";
                    string o = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(3000);
                    return (o ?? "").ToUpperInvariant();
                }
            }
            catch { return ""; }
        }

        private void EnsureDriver()
        {
            try
            {
                if (QueryDriverState().Contains("RUNNING"))
                {
                    DriverState = "RUNNING";
                    return;
                }
                ProcessStartInfo psi = new ProcessStartInfo("sc.exe", "start gdrv3");
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                using (Process p = Process.Start(psi))
                {
                    if (p != null) p.WaitForExit(4000);
                }
                for (int i = 0; i < 12; i++)
                {
                    System.Threading.Thread.Sleep(250);
                    if (QueryDriverState().Contains("RUNNING")) { DriverState = "RUNNING"; return; }
                }
                DriverState = "START_FAILED";
            }
            catch (Exception ex) { DriverState = "ERR:" + Unwrap(ex).Message; }
        }

        private void InitMemory()
        {
            MemLastError = "";
            try
            {
                string dir = AppDomain.CurrentDomain.BaseDirectory;
                string path = Path.Combine(dir, "Gigabyte.ULightingEffects.dll");
                if (!File.Exists(path)) { MemLastError = "找不到 Gigabyte.ULightingEffects.dll"; return; }
                MemAsm = Assembly.Load(File.ReadAllBytes(path));
                Type ihT = MemAsm.GetType("Gigabyte.ULightingEffects.LED_V4.InvkSMBCtrlHelper", true);
                object ih = ihT.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static).GetValue(null, null);
                ihT.GetMethod("LibInitial").Invoke(ih, null);
                Type pdmT = MemAsm.GetType("Gigabyte.ULightingEffects.Devices.PeripheralDeviceManagement", true);
                Type enumT = MemAsm.GetType("Gigabyte.ULightingEffects.Devices.UleMemDeviceVendor", true);
                MethodInfo create = null;
                foreach (MethodInfo mi in pdmT.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
                {
                    if (mi.Name == "CreateInstance" && mi.GetParameters().Length == 2) { create = mi; break; }
                }
                if (create == null) { MemLastError = "未找到 CreateInstance"; return; }
                object ev = Enum.Parse(enumT, "ENE");
                MemPdm = create.Invoke(null, new object[] { ev, "" });
                MemSupported = Convert.ToBoolean(pdmT.GetProperty("IsSupported", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).GetValue(MemPdm, null));
                MemVendor = Convert.ToString(pdmT.GetProperty("szManufacturer", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).GetValue(MemPdm, null));
                if (!MemSupported) { MemLastError = "内存灯控未通过检测"; return; }
                try
                {
                    MethodInfo cap = pdmT.GetMethod("MemENEGetLedCapability", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (cap != null)
                    {
                        object[] ps = new object[] { 0, 0 };
                        cap.Invoke(MemPdm, ps);
                        MemDimmCount = Convert.ToInt32(ps[0]);
                        MemLedCount = Convert.ToInt32(ps[1]);
                    }
                }
                catch (Exception ex) { MemLastError = Unwrap(ex).Message; }
            }
            catch (Exception ex) { MemLastError = Unwrap(ex).Message; MemSupported = false; }
        }

        public uint ApplyMemory(int pattern, int color, int speed, int brightness)
        {
            if (!MemSupported || MemPdm == null) return 0xFFFFFFFF;
            try
            {
                Type pdmT = MemPdm.GetType();
                MethodInfo mi = pdmT.GetMethod("SetLEDEffect2", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                object r = mi.Invoke(MemPdm, new object[] { pattern, color, speed, brightness, false, true });
                return Convert.ToUInt32(r);
            }
            catch (Exception ex) { MemLastError = Unwrap(ex).Message; return 0xFFFFFFFF; }
        }

        public string GetLedSetting()
        {
            return ToStr(Call(Mb, "GetLedSetting"));
        }

        public uint ApplyJson(string json)
        {
            PropertyInfo pi = MbType.GetProperty("sInfo", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (pi != null && pi.CanWrite) pi.SetValue(Mb, json, null);
            else
            {
                FieldInfo fi = MbType.GetField("<sInfo>k__BackingField", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (fi != null) fi.SetValue(Mb, json);
            }
            return Convert.ToUInt32(Call(Mb, "Apply", 3));
        }

        public void Save()
        {
            Call(Mb, "SaveSetting", 1);
        }

        public object Call(object o, string m, params object[] args)
        {
            MethodInfo mi = o.GetType().GetMethod(m, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (mi == null) throw new MissingMethodException(o.GetType().Name, m);
            try { return mi.Invoke(o, args); }
            catch (TargetInvocationException ex) { throw Unwrap(ex); }
        }

        private static object GetField(object o, string name)
        {
            FieldInfo f = o.GetType().GetField(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            return f != null ? f.GetValue(o) : null;
        }

        private static int ToInt(object o)
        {
            try { return o == null ? 0 : Convert.ToInt32(o); } catch { return 0; }
        }

        private static string ToStr(object o)
        {
            return o == null ? "" : Convert.ToString(o);
        }
    }

    internal sealed class MainForm : Form
    {
        private Device dev = new Device();
        private List<ZoneState> states = new List<ZoneState>();
        private List<ZoneControls> controls = new List<ZoneControls>();
        private List<ModeItem> modes = new List<ModeItem>();
        private List<ModeItem> memModes = new List<ModeItem>();
        private readonly bool selftest;
        private readonly bool autostart;

        private Label lblDevice;
        private Label lblAdmin;
        private ComboBox cmbAllMode;
        private Button btnAllColor;
        private NumericUpDown numAllBri;
        private NumericUpDown numAllSpd;
        private Button btnApplyAll;
        private Button btnSave;
        private Button btnReload;
        private Button btnReset;
        private Label lblStatus;
        private FlowLayoutPanel zonesPanel;
        private CardPanel memBox;
        private ComboBox memMode;
        private Button memColor;
        private NumericUpDown memBri;
        private NumericUpDown memSpd;
        private Label memInfo;
        private ZoneState memState = new ZoneState();

        private TableLayoutPanel rootPanel;
        private HeaderBackdrop headerPanel;
        private Panel globalHostPanel;
        private CardPanel globalBoxPanel;
        private Panel statusHost;
        private Label statusDot;
        private readonly Dictionary<Control, RectangleF> designBounds = new Dictionary<Control, RectangleF>();
        private readonly Dictionary<Control, Font> designFonts = new Dictionary<Control, Font>();
        private float uiScale = 1f;
        private float contentPad = 20f;
        private float fontDpiFactor = 1f;
        private bool applyingScale;
        private const float DesignW = 1080f;
        private const float DesignH = 870f;
        private const float DesignContentW = 1040f;

        private static readonly Color Bg = Theme.Ink;
        private static readonly Color PanelBg = Theme.Card;
        private static readonly Color PanelBg2 = Theme.CardHi;
        private static readonly Color Fg = Theme.Text;
        private static readonly Color Dim = Theme.Muted;

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        public MainForm() : this(false) { }

        public MainForm(bool selftestMode, bool autostartMode = false)
        {
            selftest = selftestMode;
            autostart = autostartMode;
            Text = "Aurora RGB";
            ClientSize = new Size(1080, 870);
            MinimumSize = new Size(1040, 760);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Ink;
            ForeColor = Theme.Text;
            Font = Theme.BaseFont;
            AutoScaleMode = AutoScaleMode.None;
            DoubleBuffered = true;
            try { Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            if (!selftest) Opacity = 0;
            if (autostart) ShowInTaskbar = false;

            AddModes();
            AddMemModes();
            memState.ledMode = 1;

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 4;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 168));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            root.BackColor = Theme.Ink;
            root.Margin = new Padding(0);
            root.Padding = new Padding(0);

            HeaderBackdrop header = new HeaderBackdrop();
            header.Dock = DockStyle.Fill;
            lblDevice = new Label();
            lblDevice.Text = "正在初始化设备…";
            lblDevice.AutoSize = true;
            lblDevice.BackColor = Color.Transparent;
            lblDevice.ForeColor = Theme.Muted;
            lblDevice.Font = new Font("Microsoft YaHei UI", 8.25F);
            lblDevice.Location = new Point(78, 56);
            header.Controls.Add(lblDevice);
            lblAdmin = new Label();
            lblAdmin.Text = "● 检测权限…";
            lblAdmin.AutoSize = true;
            lblAdmin.BackColor = Color.Transparent;
            lblAdmin.ForeColor = Theme.Lime;
            lblAdmin.Font = Theme.LabelBold;
            lblAdmin.Location = new Point(880, 22);
            header.Controls.Add(lblAdmin);

            Panel globalHost = new Panel();
            globalHost.Dock = DockStyle.Fill;
            globalHost.BackColor = Theme.Ink;
            globalHost.Padding = new Padding(20, 6, 20, 4);
            CardPanel globalBox = new CardPanel();
            globalBox.Dock = DockStyle.Fill;
            globalBox.Title = "全局控制";
            globalBox.Badge = "";
            globalBox.Accent = Theme.Lime;
            globalBox.BadgeColor = Theme.Lime;
            globalBox.Icon = CardIcon.Computer;
            globalHost.Controls.Add(globalBox);

            Label lMode = MakeLabel("效果", Theme.Muted); lMode.Location = new Point(20, 44); globalBox.Controls.Add(lMode);
            cmbAllMode = CreateCombo();
            cmbAllMode.Location = new Point(60, 39);
            cmbAllMode.Width = 140;
            cmbAllMode.Items.AddRange(modes.ToArray());
            cmbAllMode.SelectedIndex = 0;
            globalBox.Controls.Add(cmbAllMode);

            btnAllColor = new ColorPillButton();
            btnAllColor.Location = new Point(210, 39);
            btnAllColor.Size = new Size(100, 30);
            btnAllColor.Click += delegate { PickColor(btnAllColor, btnAllColor.BackColor); };
            globalBox.Controls.Add(btnAllColor);
            SetColorButton(btnAllColor, Color.FromArgb(255, 0, 0), "色 0");

            Label lBri = MakeLabel("亮度", Theme.Muted); lBri.Location = new Point(322, 44); globalBox.Controls.Add(lBri);
            numAllBri = CreateNumber(6);
            numAllBri.Location = new Point(364, 39); numAllBri.Width = 52;
            globalBox.Controls.Add(numAllBri);

            Label lSpd = MakeLabel("速度", Theme.Muted); lSpd.Location = new Point(426, 44); globalBox.Controls.Add(lSpd);
            numAllSpd = CreateNumber(6);
            numAllSpd.Location = new Point(468, 39); numAllSpd.Width = 52;
            globalBox.Controls.Add(numAllSpd);

            btnApplyAll = new PillButton("应用到全部", ButtonKind.Primary);
            btnApplyAll.Location = new Point(532, 38);
            btnApplyAll.Size = new Size(120, 32);
            btnApplyAll.Click += delegate { ApplyAllFromGlobal(); };
            globalBox.Controls.Add(btnApplyAll);

            btnSave = new PillButton("保存", ButtonKind.Secondary);
            btnSave.Location = new Point(662, 38);
            btnSave.Size = new Size(92, 32);
            btnSave.Click += delegate { SaveCurrent(); };
            globalBox.Controls.Add(btnSave);

            btnReload = new PillButton("读取", ButtonKind.Secondary);
            btnReload.Location = new Point(762, 38);
            btnReload.Size = new Size(92, 32);
            btnReload.Click += delegate { ReloadFromDevice(); };
            globalBox.Controls.Add(btnReload);

            btnReset = new PillButton("重置红色", ButtonKind.Ghost);
            btnReset.Location = new Point(862, 38);
            btnReset.Size = new Size(100, 32);
            btnReset.Click += delegate { ResetRed(); };
            globalBox.Controls.Add(btnReset);

            Label lQuick = MakeLabel("快捷色", Theme.Muted); lQuick.Location = new Point(20, 88); globalBox.Controls.Add(lQuick);
            Color[] quick = { Color.Red, Color.Lime, Color.Blue, Color.White, Color.Yellow, Color.Cyan, Color.Magenta, Color.Orange };
            string[] names = { "红", "绿", "蓝", "白", "黄", "青", "紫", "橙" };
            for (int k = 0; k < quick.Length; k++)
            {
                Color qc = quick[k];
                ColorPillButton b = new ColorPillButton();
                b.Text = names[k];
                b.Font = Theme.SmallFont;
                b.Location = new Point(82 + k * 44, 85);
                b.Size = new Size(38, 26);
                b.BackColor = qc;
                b.ForeColor = Contrast(qc);
                b.Radius = 7f;
                globalBox.Controls.Add(b);
                b.Click += delegate { ApplyPalette(qc); };
            }
            PillButton btnOff = new PillButton("关闭灯光", ButtonKind.Secondary);
            btnOff.Location = new Point(444, 85);
            btnOff.Size = new Size(90, 26);
            btnOff.Font = Theme.SmallFont;
            btnOff.Click += delegate { ApplyPaletteOff(); };
            globalBox.Controls.Add(btnOff);

            Label lHint = new Label();
            lHint.Text = "应用立即生效 · 保存后下次启动自动恢复";
            lHint.AutoSize = true;
            lHint.ForeColor = Theme.Dim;
            lHint.BackColor = Color.Transparent;
            lHint.Font = Theme.TinyFont;
            lHint.Location = new Point(20, 126);
            globalBox.Controls.Add(lHint);

            zonesPanel = new FlowLayoutPanel();
            zonesPanel.Dock = DockStyle.Fill;
            zonesPanel.AutoScroll = true;
            zonesPanel.FlowDirection = FlowDirection.TopDown;
            zonesPanel.WrapContents = false;
            zonesPanel.BackColor = Theme.Ink;
            zonesPanel.Padding = new Padding(20, 6, 20, 10);
            zonesPanel.Resize += delegate { AdjustZoneWidths(); };

            Panel statusPanel = new Panel();
            statusPanel.Dock = DockStyle.Fill;
            statusPanel.BackColor = Theme.Ink;
            Label dot = new Label(); dot.Text = "●"; dot.AutoSize = true; dot.ForeColor = Theme.Lime; dot.BackColor = Theme.Ink; dot.Font = new Font("Segoe UI", 7F); dot.Location = new Point(20, 9); statusPanel.Controls.Add(dot);
            lblStatus = new Label();
            lblStatus.Text = "准备就绪";
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Theme.Muted;
            lblStatus.BackColor = Theme.Ink;
            lblStatus.Font = Theme.SmallFont;
            lblStatus.Location = new Point(38, 7);
            statusPanel.Controls.Add(lblStatus);

            root.Controls.Add(header, 0, 0);
            root.Controls.Add(globalHost, 0, 1);
            root.Controls.Add(zonesPanel, 0, 2);
            root.Controls.Add(statusPanel, 0, 3);
            Controls.Add(root);

            rootPanel = root;
            headerPanel = header;
            globalHostPanel = globalHost;
            globalBoxPanel = globalBox;
            statusHost = statusPanel;
            statusDot = dot;
            CaptureDesign(root);
            ApplyUiScale(true);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!selftest && !autostart)
            {
                WindowState = FormWindowState.Normal;
                ShowWindow(Handle, 1);
                Activate();
                BringToFront();
                SetForegroundWindow(Handle);
            }
            if (selftest)
            {
                lblAdmin.Text = "● SELFTEST（模拟数据）";
                lblAdmin.ForeColor = Color.FromArgb(235, 200, 90);
                PositionAdminLabel();
                LoadSelftestState();
                return;
            }
            bool admin = false;
            try
            {
                WindowsIdentity wi = WindowsIdentity.GetCurrent();
                admin = new WindowsPrincipal(wi).IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch { }
            string integrity = CurrentIntegrityLevel();
            bool highIntegrity = integrity == "S-1-16-12288" || integrity == "S-1-16-16384";
            if (admin && highIntegrity)
            {
                lblAdmin.Text = "● 管理员模式";
                lblAdmin.ForeColor = Theme.Lime;
                PositionAdminLabel();
            }
            else
            {
                lblAdmin.Text = "● 未提权（需要管理员权限）";
                lblAdmin.ForeColor = Theme.Error;
                PositionAdminLabel();
            }
            try
            {
                StringBuilder tdbg = new StringBuilder();
                tdbg.AppendLine("IsAdmin=" + admin);
                tdbg.AppendLine("Integrity=" + integrity);
                WindowsIdentity wi2 = WindowsIdentity.GetCurrent();
                tdbg.AppendLine("User=" + wi2.Name);
                foreach (IdentityReference grp in wi2.Groups)
                {
                    try
                    {
                        System.Security.Principal.SecurityIdentifier sid = (System.Security.Principal.SecurityIdentifier)grp;
                        tdbg.AppendLine("Group=" + sid.Value);
                    }
                    catch { }
                }
                File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "token_debug.txt"), tdbg.ToString(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                try { File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "token_debug.txt"), "ERR: " + ex.Message); } catch { }
            }
            if (!autostart)
            {
                lblStatus.Text = "正在连接设备…";
                Refresh();
                Opacity = 1;
            }
            System.Windows.Forms.Timer initTimer = new System.Windows.Forms.Timer();
            initTimer.Interval = 120;
            initTimer.Tick += delegate
            {
                initTimer.Stop();
                initTimer.Dispose();
                RunDeviceInit();
            };
            initTimer.Start();
        }

        private void RunDeviceInit()
        {
            InitializeDevice();
            try
            {
                string mdbg = "MemSupported=" + dev.MemSupported + "\r\nMemLastError=" + dev.MemLastError
                    + "\r\nDimm=" + dev.MemDimmCount + "\r\nLed=" + dev.MemLedCount + "\r\n";
                File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "memdebug.txt"), mdbg, Encoding.UTF8);
            }
            catch { }
            if (autostart)
            {
                try
                {
                    File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "autostart_done.txt"),
                        "time=" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n"
                        + "mbOk=" + (!string.IsNullOrEmpty(lblStatus.Text) && lblStatus.Text.StartsWith("启动已恢复")) + "\r\n"
                        + "status=" + lblStatus.Text + "\r\n", Encoding.UTF8);
                }
                catch { }
                BeginInvoke(new Action(delegate { Close(); }));
            }
        }

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool OpenProcessToken(IntPtr ProcessHandle, uint DesiredAccess, out IntPtr TokenHandle);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetCurrentProcess();

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool GetTokenInformation(IntPtr TokenHandle, int TokenInformationClass, IntPtr TokenInformation, int TokenInformationLength, out int ReturnLength);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool ConvertSidToStringSid(IntPtr Sid, out IntPtr StringSid);

        [DllImport("kernel32.dll")]
        private static extern IntPtr LocalFree(IntPtr hMem);

        private static string CurrentIntegrityLevel()
        {
            try
            {
                IntPtr tok;
                if (!OpenProcessToken(GetCurrentProcess(), 8, out tok)) return "OpenProcessToken failed " + Marshal.GetLastWin32Error();
                int len = 0;
                GetTokenInformation(tok, 25, IntPtr.Zero, 0, out len);
                IntPtr buf = Marshal.AllocHGlobal(len);
                try
                {
                    if (!GetTokenInformation(tok, 25, buf, len, out len)) return "GetTokenInformation failed " + Marshal.GetLastWin32Error();
                    IntPtr sid = Marshal.ReadIntPtr(buf);
                    IntPtr str;
                    if (ConvertSidToStringSid(sid, out str))
                    {
                        string s = Marshal.PtrToStringUni(str);
                        LocalFree(str);
                        return s;
                    }
                    return "ConvertSid failed " + Marshal.GetLastWin32Error();
                }
                finally { Marshal.FreeHGlobal(buf); }
            }
            catch (Exception ex) { return "ERR " + ex.Message; }
        }

        private void PositionAdminLabel()
        {
            if (lblAdmin == null) return;
            int x = ClientSize.Width - (int)Math.Round(contentPad) - lblAdmin.Width - (int)Math.Round(4f * uiScale);
            lblAdmin.Location = new Point(x, (int)Math.Round(20f * uiScale));
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (rootPanel != null && WindowState != FormWindowState.Minimized) ApplyUiScale(false);
        }

        private void CaptureDesign(Control root)
        {
            if (root == null) return;
            foreach (Control c in root.Controls)
            {
                bool container = c is Panel || c is FlowLayoutPanel || c is TableLayoutPanel;
                bool special = (c == lblDevice || c == lblAdmin || c == statusDot || c == lblStatus);
                if (!container && !special && c.Dock == DockStyle.None && !(c.Parent is FlowLayoutPanel))
                {
                    if (!designBounds.ContainsKey(c)) designBounds[c] = c.Bounds;
                }
                if (!container && !designFonts.ContainsKey(c)) designFonts[c] = c.Font;
                CaptureDesign(c);
            }
        }

        private void ForgetDesignTree(Control root)
        {
            if (root == null) return;
            designBounds.Remove(root);
            designFonts.Remove(root);
            foreach (Control c in root.Controls) ForgetDesignTree(c);
        }

        private void ApplyUiScale(bool force)
        {
            if (applyingScale || rootPanel == null) return;
            if (ClientSize.Width < 200 || ClientSize.Height < 200) return;
            float s = Math.Min(ClientSize.Width / DesignW, ClientSize.Height / DesignH);
            s = Math.Max(0.75f, Math.Min(3.0f, s));
            float dpiComp = 1f;
            try
            {
                if (IsHandleCreated)
                {
                    using (Graphics dg = CreateGraphics())
                        if (dg.DpiX > 0) dpiComp = 96f / dg.DpiX;
                }
            }
            catch { }
            float newPad = Math.Max(20f * s, (ClientSize.Width - DesignContentW * s) / 2f);
            if (!force && Math.Abs(s - uiScale) < 0.001f && Math.Abs(newPad - contentPad) < 0.5f && Math.Abs(dpiComp - fontDpiFactor) < 0.001f) return;
            applyingScale = true;
            try
            {
                uiScale = s;
                contentPad = newPad;
                fontDpiFactor = dpiComp;
                rootPanel.SuspendLayout();
                rootPanel.RowStyles[0].Height = 88f * s;
                rootPanel.RowStyles[1].Height = 168f * s;
                rootPanel.RowStyles[3].Height = 36f * s;
                if (globalHostPanel != null)
                    globalHostPanel.Padding = new Padding((int)Math.Round(contentPad), (int)Math.Round(6f * s), (int)Math.Round(contentPad), (int)Math.Round(4f * s));
                if (zonesPanel != null)
                    zonesPanel.Padding = new Padding((int)Math.Round(contentPad), (int)Math.Round(6f * s), (int)Math.Round(contentPad), (int)Math.Round(10f * s));

                foreach (KeyValuePair<Control, Font> kv in designFonts)
                {
                    Control c = kv.Key;
                    if (c.IsDisposed) continue;
                    Font df = kv.Value;
                    float fs = df.SizeInPoints * s * dpiComp;
                    if (Math.Abs(c.Font.SizeInPoints - fs) > 0.01f || c.Font.Style != df.Style || c.Font.FontFamily.Name != df.FontFamily.Name)
                        c.Font = new Font(df.FontFamily, fs, df.Style, GraphicsUnit.Point);
                    PillButton pb = c as PillButton;
                    if (pb != null) pb.UiScale = s;
                    ColorPillButton cpb = c as ColorPillButton;
                    if (cpb != null) cpb.UiScale = s;
                    ComboBox cb = c as ComboBox;
                    if (cb != null)
                    {
                        cb.ItemHeight = Math.Max(16, (int)Math.Round(30f * s));
                        cb.DropDownHeight = (int)Math.Round(360f * s);
                    }
                }

                foreach (KeyValuePair<Control, RectangleF> kv in designBounds)
                {
                    Control c = kv.Key;
                    if (c.IsDisposed) continue;
                    RectangleF r = kv.Value;
                    c.Location = new Point((int)Math.Round(r.X * s), (int)Math.Round(r.Y * s));
                    Label lb = c as Label;
                    if (lb == null || !lb.AutoSize)
                        c.Size = new Size(Math.Max(1, (int)Math.Round(r.Width * s)), Math.Max(1, (int)Math.Round(r.Height * s)));
                    if (r.Y >= 30f && r.Y <= 60f)
                        c.Top = (int)Math.Round(54f * s) - c.Height / 2;
                    else if (r.Y >= 80f && r.Y <= 120f)
                        c.Top = (int)Math.Round(98f * s) - c.Height / 2;
                }

                if (headerPanel != null)
                {
                    headerPanel.UiScale = s;
                    headerPanel.DpiComp = dpiComp;
                    headerPanel.ContentPad = contentPad;
                    headerPanel.Invalidate();
                }
                if (lblDevice != null) lblDevice.Location = new Point((int)Math.Round(contentPad + 58f * s), (int)Math.Round(56f * s));
                if (statusDot != null) statusDot.Location = new Point((int)Math.Round(contentPad), (int)Math.Round(9f * s));
                if (lblStatus != null) lblStatus.Location = new Point((int)Math.Round(contentPad + 18f * s), (int)Math.Round(7f * s));
                PositionAdminLabel();
                if (globalBoxPanel != null) { globalBoxPanel.UiScale = s; globalBoxPanel.DpiComp = dpiComp; globalBoxPanel.Invalidate(); }
                if (memBox != null) { memBox.UiScale = s; memBox.DpiComp = dpiComp; memBox.Invalidate(); }
                foreach (ZoneControls zc in controls) { zc.Box.UiScale = s; zc.Box.DpiComp = dpiComp; zc.Box.Invalidate(); }
                AdjustZoneWidths();
            }
            finally
            {
                rootPanel.ResumeLayout(true);
                applyingScale = false;
            }
        }

        private static Label MakeLabel(string text, Color color)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            l.Font = Theme.BaseFont;
            return l;
        }

        private static ComboBox CreateCombo()
        {
            ComboBox cmb = new ComboBox();
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.DrawMode = DrawMode.OwnerDrawFixed;
            cmb.ItemHeight = 24;
            cmb.BackColor = Theme.Field;
            cmb.ForeColor = Theme.Text;
            cmb.Font = Theme.BaseFont;
            cmb.IntegralHeight = false;
            cmb.DropDownHeight = 360;
            cmb.DrawItem += ComboDrawItem;
            return cmb;
        }

        private static void ComboDrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            ComboBox cmb = sender as ComboBox;
            if (cmb == null) return;
            bool sel = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color bg = sel ? Color.FromArgb(28, 44, 34) : Theme.Field;
            using (SolidBrush b = new SolidBrush(bg)) e.Graphics.FillRectangle(b, e.Bounds);
            string text = cmb.GetItemText(cmb.Items[e.Index]);
            float ty = e.Bounds.Y + Math.Max(0f, (e.Bounds.Height - cmb.Font.Height) / 2f);
            using (SolidBrush tb = new SolidBrush(sel ? Theme.Lime : Theme.Text)) e.Graphics.DrawString(text, cmb.Font, tb, e.Bounds.X + 8, ty);
        }

        private static NumericUpDown CreateNumber(int value)
        {
            NumericUpDown n = new NumericUpDown();
            n.Minimum = 1;
            n.Maximum = 10;
            n.Value = Clamp(value, 1, 10);
            n.Width = 52;
            n.AutoSize = false;
            n.Height = 30;
            n.BackColor = Theme.Field;
            n.ForeColor = Theme.Text;
            n.BorderStyle = BorderStyle.FixedSingle;
            n.Font = Theme.BaseFont;
            n.TextAlign = HorizontalAlignment.Center;
            return n;
        }

        private void LoadSelftestState()
        {
            lblDevice.Text = "B650E AORUS ELITE X AX ICE  ·  IT5701";
            lblDevice.ForeColor = Theme.Muted;
            dev.ZoneNames = new List<string>(new string[] { "PCH LED", "LED_C", "D_LED1", "D_LED2" });
            states = new List<ZoneState>();
            int[] ledTypes = { 1, 3, 4, 4 };
            int[] colors = { 0x00FF00, 0x0000FF, 0xFF0000, 0xFFFFFF };
            memState = new ZoneState();
            memState.ledMode = 1;
            memState.ledColor0 = 0x00FF00;
            for (int i = 0; i < 4; i++)
            {
                ZoneState z = new ZoneState();
                z.ledType = ledTypes[i];
                z.ledColor0 = colors[i];
                z.ledMode = 0;
                z.briLv = 6;
                z.spLv = 6;
                states.Add(z);
            }
            RebuildZoneControls();
            SetColorButton(btnAllColor, ColorFromInt(states[0].ledColor0), "色 0");
            numAllBri.Value = 6;
            numAllSpd.Value = 6;
            SelectMode(cmbAllMode, 0);
            lblStatus.Text = "自检模式 · 未连接设备";
        }

        private void AddModes()
        {
            modes.Add(new ModeItem("静态", 0));
            modes.Add(new ModeItem("呼吸", 1));
            modes.Add(new ModeItem("闪烁", 4));
            modes.Add(new ModeItem("关闭", 8));
            modes.Add(new ModeItem("自动", 9));
            modes.Add(new ModeItem("动态闪烁", 11));
            modes.Add(new ModeItem("星滑", 12));
            modes.Add(new ModeItem("流星", 13));
            modes.Add(new ModeItem("震动", 14));
            modes.Add(new ModeItem("爆炸", 15));
            modes.Add(new ModeItem("恢复", 16));
            modes.Add(new ModeItem("双流星", 17));
            modes.Add(new ModeItem("颜色栈", 18));
            modes.Add(new ModeItem("颜色雨", 19));
            modes.Add(new ModeItem("单色栈", 20));
            modes.Add(new ModeItem("单色雨", 21));
            modes.Add(new ModeItem("游戏", 32));
            modes.Add(new ModeItem("动态波浪", 33));
            modes.Add(new ModeItem("三色", 50));
            modes.Add(new ModeItem("自定义1", 70));
            modes.Add(new ModeItem("ARGB20", 71));
            modes.Add(new ModeItem("MCU波浪", 72));
        }

        private void AddMemModes()
        {
            memModes.Add(new ModeItem("静态", 1));
            memModes.Add(new ModeItem("呼吸", 2));
            memModes.Add(new ModeItem("闪烁", 3));
            memModes.Add(new ModeItem("动态闪烁", 4));
            memModes.Add(new ModeItem("循环", 5));
            memModes.Add(new ModeItem("彩虹波浪", 6));
            memModes.Add(new ModeItem("AORUS 彩虹", 13));
            memModes.Add(new ModeItem("AORUS 冷彩虹", 14));
            memModes.Add(new ModeItem("关闭", 0));
        }

        private static int MapToMemMode(int mbMode)
        {
            switch (mbMode)
            {
                case 0: return 1;
                case 1: return 2;
                case 4: return 3;
                case 11: return 4;
                case 9: return 5;
                case 6:
                case 33:
                case 72: return 6;
                case 8: return 0;
                default: return 1;
            }
        }

        private void InitializeDevice()
            {
                if (dev.Initialize())
                {
                lblDevice.Text = dev.DeviceName.ToUpperInvariant() + "  ·  " + dev.LedCtrlBy;
                lblDevice.ForeColor = Theme.Muted;
                lblStatus.Text = "设备已连接，读取当前灯效…";
                LoadSettingsFromDevice();
            }
            else
            {
                lblDevice.Text = "设备初始化失败";
                lblDevice.ForeColor = Theme.Error;
                lblStatus.Text = dev.LastError;
            if (!autostart)
                MessageBox.Show(this, "设备初始化失败：\r\n" + dev.LastError + "\r\n\r\n请右键以管理员身份运行，并确认已安装主板 RGB 驱动。", "Aurora RGB", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadSettingsFromDevice()
        {
            try
            {
                string json = dev.GetLedSetting();
                List<ZoneState> list = ParseLedSetting(json);
                if (list.Count == 0) throw new Exception("设备未返回灯效数据");
                states = list;
                RebuildZoneControls();
                if (states.Count > 0)
                {
                    SetColorButton(btnAllColor, ColorFromInt(states[0].ledColor0), "色 0");
                    numAllBri.Value = Clamp(states[0].briLv, 1, 10);
                    numAllSpd.Value = Clamp(states[0].spLv, 1, 10);
                    SelectMode(cmbAllMode, states[0].ledMode);
                }
                LoadMemoryCfg();
                uint mbApplyRc = 0;
                bool mbApplied = false;
                if (!selftest && states.Count > 0)
                {
                    // GetLedSetting only reads usdata2.xml into lstParam on a fresh boot;
                    // push the loaded motherboard settings to the controller explicitly.
                    mbApplied = true;
                    mbApplyRc = dev.ApplyJson(ToJson(states));
                }
                uint memApplyRc = 0;
                bool memApplied = false;
                if (!selftest && dev.MemSupported && File.Exists(MemoryCfgPath))
                {
                    memApplied = true;
                    memApplyRc = dev.ApplyMemory(memState.ledMode, memState.ledColor0, memState.spLv, memState.briLv);
                }
                RefreshControlsFromStates();
                if (mbApplyRc != 0)
                {
                    lblStatus.Text = "主板配置已读取，但上电恢复失败，返回代码 " + mbApplyRc;
                    return;
                }
                if (memApplied && memApplyRc != 0)
                {
                    lblStatus.Text = "主板配置已恢复，内存配置加载失败，返回代码 " + memApplyRc;
                    return;
                }
                lblStatus.Text = (mbApplied ? "启动已恢复 " + states.Count + " 个主板区域" : "已读取 " + states.Count + " 个区域")
                    + (memApplied ? " · 内存已恢复" : "") + "（" + DateTime.Now.ToString("HH:mm:ss") + "）";
                try
                {
                    File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "startup_apply.txt"),
                        "time=" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\nmbApplied=" + mbApplied + " mbRc=" + mbApplyRc
                        + "\r\nmemApplied=" + memApplied + " memRc=" + memApplyRc
                        + "\r\ndriver=" + dev.DriverState
                        + "\r\nmode=" + (autostart ? "autostart" : "interactive") + "\r\n");
                }
                catch { }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "读取失败：" + ex.Message;
            }
        }

        private void RebuildZoneControls()
            {
                while (zonesPanel.Controls.Count > 0)
                {
                    Control c = zonesPanel.Controls[0];
                    zonesPanel.Controls.RemoveAt(0);
                    ForgetDesignTree(c);
                    c.Dispose();
                }
                controls.Clear();
                memBox = CreateMemoryBox();
                zonesPanel.Controls.Add(memBox);
                Color[] accents = { Theme.Lime, Theme.Cyan, Theme.Violet, Theme.Lime };
                for (int i = 0; i < states.Count; i++)
                {
                    ZoneState z = states[i];
                    int idx = i;
                    CardPanel gb = new CardPanel();
                    string zoneName = (i < dev.ZoneNames.Count && !string.IsNullOrEmpty(dev.ZoneNames[i])) ? dev.ZoneNames[i] : ("灯区 " + (i + 1));
                    gb.Title = zoneName;
                    gb.Badge = "";
                    gb.Icon = IconForZone(zoneName, z.ledType);
                    gb.Accent = accents[i % accents.Length];
                    gb.BadgeColor = gb.Accent;
                    gb.Size = new Size(980, 102);
                    gb.Margin = new Padding(0, 0, 0, 8);

                ZoneControls zc = new ZoneControls();
                zc.Box = gb;

                Label lm = MakeLabel("效果", Theme.Muted); lm.Location = new Point(20, 44); gb.Controls.Add(lm);
                ComboBox cmb = CreateCombo();
                cmb.Location = new Point(56, 39);
                cmb.Width = 140;
                cmb.Items.AddRange(modes.ToArray());
                gb.Controls.Add(cmb);
                zc.Mode = cmb;

                ColorPillButton b1 = new ColorPillButton();
                b1.Location = new Point(206, 39); b1.Size = new Size(100, 30);
                b1.Click += delegate { ZoneColorClicked(idx, 1); };
                gb.Controls.Add(b1); zc.BtnColor = b1;
                SetColorButton(b1, ColorFromInt(z.ledColor0), "色 0");

                ColorPillButton b2 = new ColorPillButton();
                b2.Location = new Point(312, 39); b2.Size = new Size(56, 30);
                b2.Click += delegate { ZoneColorClicked(idx, 2); };
                gb.Controls.Add(b2); zc.BtnColor2 = b2;
                SetSmallColorButton(b2, ColorFromInt(z.ledColor1), "色 2");

                ColorPillButton b3 = new ColorPillButton();
                b3.Location = new Point(374, 39); b3.Size = new Size(56, 30);
                b3.Click += delegate { ZoneColorClicked(idx, 3); };
                gb.Controls.Add(b3); zc.BtnColor3 = b3;
                SetSmallColorButton(b3, ColorFromInt(z.ledColor2), "色 3");

                Label lb = MakeLabel("亮度", Theme.Muted); lb.Location = new Point(444, 44); gb.Controls.Add(lb);
                NumericUpDown nb = CreateNumber(z.briLv);
                nb.Location = new Point(478, 39); nb.Width = 52;
                gb.Controls.Add(nb); zc.Bri = nb;

                Label ls = MakeLabel("速度", Theme.Muted); ls.Location = new Point(544, 44); gb.Controls.Add(ls);
                NumericUpDown ns = CreateNumber(z.spLv);
                ns.Location = new Point(578, 39); ns.Width = 52;
                gb.Controls.Add(ns); zc.Spd = ns;

                PillButton ba = new PillButton("应用", ButtonKind.Primary);
                ba.Location = new Point(656, 38); ba.Size = new Size(106, 32);
                ba.Click += delegate { ApplyFromControls(); };
                gb.Controls.Add(ba); zc.BtnApply = ba;

                Label info = new Label();
                info.AutoSize = true;
                info.ForeColor = Theme.Dim;
                info.BackColor = Color.Transparent;
                info.Font = Theme.TinyFont;
                info.Location = new Point(20, 78);
                gb.Controls.Add(info); zc.Info = info;

                SelectMode(cmb, z.ledMode);
                cmb.SelectedIndexChanged += delegate { UpdateZoneInfo(idx); };
                nb.ValueChanged += delegate { UpdateZoneInfo(idx); };
                ns.ValueChanged += delegate { UpdateZoneInfo(idx); };

                controls.Add(zc);
                zonesPanel.Controls.Add(gb);
                UpdateZoneInfo(idx);
            }
            CaptureDesign(zonesPanel);
            ApplyUiScale(true);
        }

        private CardPanel CreateMemoryBox()
        {
            CardPanel gb = new CardPanel();
            gb.Title = "内存条 · G.SKILL DDR5";
            gb.Badge = "";
            gb.Accent = Theme.Cyan;
            gb.BadgeColor = Theme.Cyan;
            gb.Icon = CardIcon.Memory;
            gb.Size = new Size(980, 102);
            gb.Margin = new Padding(0, 0, 0, 8);

            Label lm = MakeLabel("效果", Theme.Muted); lm.Location = new Point(20, 44); gb.Controls.Add(lm);
            memMode = CreateCombo();
            memMode.Location = new Point(56, 39);
            memMode.Width = 140;
            memMode.Items.AddRange(memModes.ToArray());
            gb.Controls.Add(memMode);

            memColor = new ColorPillButton();
            memColor.Location = new Point(206, 39);
            memColor.Size = new Size(100, 30);
            memColor.Click += delegate { if (PickColor(memColor, memColor.BackColor)) UpdateMemInfo(); };
            gb.Controls.Add(memColor);
            SetColorButton(memColor, ColorFromInt(memState.ledColor0), "色 0");

            Label lb = MakeLabel("亮度", Theme.Muted); lb.Location = new Point(322, 44); gb.Controls.Add(lb);
            memBri = CreateNumber(memState.briLv);
            memBri.Location = new Point(356, 39); memBri.Width = 52;
            gb.Controls.Add(memBri);

            Label ls = MakeLabel("速度", Theme.Muted); ls.Location = new Point(422, 44); gb.Controls.Add(ls);
            memSpd = CreateNumber(memState.spLv);
            memSpd.Location = new Point(456, 39); memSpd.Width = 52;
            gb.Controls.Add(memSpd);

            PillButton ba = new PillButton("应用内存", ButtonKind.Primary);
            ba.Location = new Point(528, 38);
            ba.Size = new Size(106, 32);
            ba.Click += delegate { ApplyMemoryOnly(); };
            gb.Controls.Add(ba);

            memInfo = new Label();
            memInfo.AutoSize = true;
            memInfo.ForeColor = Theme.Dim;
            memInfo.BackColor = Color.Transparent;
            memInfo.Font = Theme.TinyFont;
            memInfo.Location = new Point(20, 78);
            gb.Controls.Add(memInfo);

            SelectMode(memMode, memState.ledMode);
            memMode.SelectedIndexChanged += delegate { UpdateMemInfo(); };
            memBri.ValueChanged += delegate { UpdateMemInfo(); };
            memSpd.ValueChanged += delegate { UpdateMemInfo(); };
            UpdateMemInfo();
            return gb;
        }

        private void UpdateMemInfo()
        {
            if (memInfo == null) return;
            ModeItem m = memMode.SelectedItem as ModeItem;
            string txt = (m == null ? "?" : m.Name) + "  ·  " + ColorHex(memColor.BackColor) + "  ·  亮度 " + (int)memBri.Value + "  ·  速度 " + (int)memSpd.Value;
            if (selftest) txt += "  ·  模拟";
            else if (!dev.MemSupported) txt += "  ·  未就绪" + (string.IsNullOrEmpty(dev.MemLastError) ? "" : "：" + dev.MemLastError);
            else txt += "  ·  ENE" + (dev.MemDimmCount > 0 ? "  ·  DIMM " + dev.MemDimmCount + "  ·  LED " + dev.MemLedCount : "");
            memInfo.Text = txt;
        }

        private void CollectMemFromControls()
        {
            if (memMode == null) return;
            ModeItem m = memMode.SelectedItem as ModeItem;
            memState.ledMode = m == null ? 1 : m.Value;
            memState.ledColor0 = ColorToInt(memColor.BackColor);
            memState.briLv = (int)memBri.Value;
            memState.spLv = (int)memSpd.Value;
        }

        private void AdjustZoneWidths()
        {
            if (zonesPanel == null) return;
            int padX = zonesPanel.Padding.Left + zonesPanel.Padding.Right;
            int w = Math.Max((int)Math.Round(760f * uiScale), zonesPanel.ClientSize.Width - padX - (int)Math.Round(4f * uiScale));
            int h = (int)Math.Round(102f * uiScale);
            Padding m = new Padding(0, 0, 0, (int)Math.Round(8f * uiScale));
            if (memBox != null) { memBox.Width = w; memBox.Height = h; memBox.Margin = m; }
            foreach (ZoneControls zc in controls) { zc.Box.Width = w; zc.Box.Height = h; zc.Box.Margin = m; }
        }

        private void UpdateZoneInfo(int i)
        {
            if (i < 0 || i >= controls.Count || i >= states.Count) return;
            ZoneControls zc = controls[i];
            ModeItem m = zc.Mode.SelectedItem as ModeItem;
            Color c0 = zc.BtnColor.BackColor;
            string modeName = m != null ? m.Name : "?";
            int mode = m != null ? m.Value : 0;
            zc.Info.Text = modeName + "  ·  " + ColorHex(c0) + "  ·  亮度 " + (int)zc.Bri.Value + "  ·  速度 " + (int)zc.Spd.Value;
        }

        private static CardIcon IconForZone(string zoneName, int ledType)
        {
            string n = (zoneName ?? "").ToUpperInvariant();
            if (n.Contains("PCH") || n.Contains("CHIPSET") || ledType == 1) return CardIcon.Chip;
            if (n.Contains("LED") || n.Contains("RGB") || n.Contains("STRIP") || ledType >= 2) return CardIcon.LightStrip;
            return CardIcon.Motherboard;
        }

        private void ZoneColorClicked(int i, int which)
        {
            if (i < 0 || i >= controls.Count) return;
            ZoneControls zc = controls[i];
            Button b = which == 1 ? zc.BtnColor : (which == 2 ? zc.BtnColor2 : zc.BtnColor3);
            if (PickColor(b, b.BackColor))
            {
                if (which == 1) SetColorButton(zc.BtnColor, b.BackColor, "色 0");
                else SetSmallColorButton(b, b.BackColor, which == 2 ? "色 2" : "色 3");
                UpdateZoneInfo(i);
            }
        }

        private bool PickColor(Button target, Color initial)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                cd.FullOpen = true;
                cd.Color = initial;
                if (cd.ShowDialog(this) == DialogResult.OK)
                {
                    SetColorButton(target, cd.Color, "色 0");
                    return true;
                }
            }
            return false;
        }

        private void CollectFromControls()
        {
            for (int i = 0; i < states.Count && i < controls.Count; i++)
            {
                ZoneState z = states[i];
                ZoneControls zc = controls[i];
                ModeItem m = zc.Mode.SelectedItem as ModeItem;
                z.ledMode = m == null ? 0 : m.Value;
                z.ledColor0 = ColorToInt(zc.BtnColor.BackColor);
                z.ledColor1 = ColorToInt(zc.BtnColor2.BackColor);
                z.ledColor2 = ColorToInt(zc.BtnColor3.BackColor);
                z.briLv = (int)zc.Bri.Value;
                z.spLv = (int)zc.Spd.Value;
                zc.Info.Text = (m == null ? "?" : m.Name) + "  ·  " + ColorHex(zc.BtnColor.BackColor) + "  ·  亮度 " + z.briLv + "  ·  速度 " + z.spLv;
            }
        }

        private void ApplyFromControls()
        {
            try
            {
                CollectFromControls();
                uint rc = dev.ApplyJson(ToJson(states));
                if (rc == 0) lblStatus.Text = "已应用（" + DateTime.Now.ToString("HH:mm:ss") + "）";
                else lblStatus.Text = "应用返回代码 主板=" + rc;
            }
            catch (Exception ex) { lblStatus.Text = "应用失败：" + Device.Unwrap(ex).Message; }
        }

        private void ApplyMemoryOnly()
        {
            try
            {
                CollectMemFromControls();
                if (selftest) { lblStatus.Text = "内存已应用（SELFTEST，模拟）"; return; }
                if (!dev.MemSupported)
                {
                    lblStatus.Text = "内存控制器未就绪：" + (string.IsNullOrEmpty(dev.MemLastError) ? "未通过检测" : dev.MemLastError);
                    return;
                }
                uint rcMem = dev.ApplyMemory(memState.ledMode, memState.ledColor0, memState.spLv, memState.briLv);
                if (rcMem == 0) lblStatus.Text = "内存已应用（" + DateTime.Now.ToString("HH:mm:ss") + "）";
                else lblStatus.Text = "应用返回代码 内存=" + rcMem;
            }
            catch (Exception ex) { lblStatus.Text = "应用失败：" + Device.Unwrap(ex).Message; }
        }

        private void ApplyAllFromGlobal()
        {
            if (states.Count == 0) return;
            ModeItem m = cmbAllMode.SelectedItem as ModeItem;
            Color c = btnAllColor.BackColor;
            foreach (ZoneState z in states)
            {
                z.ledMode = m == null ? 0 : m.Value;
                z.ledColor0 = ColorToInt(c);
                z.briLv = (int)numAllBri.Value;
                z.spLv = (int)numAllSpd.Value;
            }
            memState.ledMode = MapToMemMode(m == null ? 0 : m.Value);
            memState.ledColor0 = ColorToInt(c);
            memState.briLv = (int)numAllBri.Value;
            memState.spLv = (int)numAllSpd.Value;
            RefreshControlsFromStates();
            ApplyFromControls();
            string mbStatus = lblStatus.Text;
            ApplyMemoryOnly();
            if (!selftest) lblStatus.Text = mbStatus + "  ·  " + lblStatus.Text;
        }

        private void ApplyPalette(Color c)
        {
            if (states.Count == 0) return;
            foreach (ZoneState z in states)
            {
                z.ledMode = 0;
                z.ledColor0 = ColorToInt(c);
            }
            memState.ledMode = 1;
            memState.ledColor0 = ColorToInt(c);
            RefreshControlsFromStates();
            ApplyFromControls();
        }

        private void ApplyPaletteOff()
        {
            if (states.Count == 0) return;
            foreach (ZoneState z in states) z.ledMode = 8;
            memState.ledMode = 0;
            RefreshControlsFromStates();
            ApplyFromControls();
        }

        private void ResetRed()
        {
            if (states.Count == 0) return;
            foreach (ZoneState z in states)
            {
                z.ledMode = 0; z.ledColor0 = 0xFF0000; z.ledColor1 = 0; z.ledColor2 = 0;
                z.briLv = 6; z.spLv = 6;
            }
            memState.ledMode = 1; memState.ledColor0 = 0xFF0000; memState.ledColor1 = 0; memState.ledColor2 = 0;
            memState.briLv = 6; memState.spLv = 6;
            RefreshControlsFromStates();
            ApplyFromControls();
            SaveCurrent();
        }

        private void SaveCurrent()
        {
            string saveErr = null;
            try
            {
                dev.Save();
            }
            catch (Exception ex) { saveErr = Device.Unwrap(ex).Message; }
            SaveMemoryCfg();
            if (saveErr == null)
            {
                lblStatus.Text = "配置已保存到 usdata2.xml 与 memcfg.txt（" + DateTime.Now.ToString("HH:mm:ss") + "）";
            }
            else lblStatus.Text = "保存失败：" + saveErr;
        }

        private static string MemoryCfgPath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "memcfg.txt"); }
        }

        private void SaveMemoryCfg()
        {
            try
            {
                CollectMemFromControls();
                string[] lines = new string[] {
                    "mode=" + memState.ledMode,
                    "color=" + memState.ledColor0,
                    "bri=" + memState.briLv,
                    "spd=" + memState.spLv
                };
                File.WriteAllLines(MemoryCfgPath, lines, Encoding.UTF8);
            }
            catch { }
        }

        private void LoadMemoryCfg()
        {
            try
            {
                if (!File.Exists(MemoryCfgPath)) return;
                foreach (string line in File.ReadAllLines(MemoryCfgPath, Encoding.UTF8))
                {
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = line.Substring(0, eq).Trim();
                    int v;
                    if (!int.TryParse(line.Substring(eq + 1).Trim(), out v)) continue;
                    if (k == "mode") memState.ledMode = v;
                    else if (k == "color") memState.ledColor0 = v;
                    else if (k == "bri") memState.briLv = Clamp(v, 1, 10);
                    else if (k == "spd") memState.spLv = Clamp(v, 1, 10);
                }
            }
            catch { }
        }

        private void ReloadFromDevice()
        {
            LoadSettingsFromDevice();
        }

        private void RefreshControlsFromStates()
        {
            for (int i = 0; i < states.Count && i < controls.Count; i++)
            {
                ZoneState z = states[i];
                ZoneControls zc = controls[i];
                SelectMode(zc.Mode, z.ledMode);
                SetColorButton(zc.BtnColor, ColorFromInt(z.ledColor0), "色 0");
                SetSmallColorButton(zc.BtnColor2, ColorFromInt(z.ledColor1), "色 2");
                SetSmallColorButton(zc.BtnColor3, ColorFromInt(z.ledColor2), "色 3");
                zc.Bri.Value = Clamp(z.briLv, 1, 10);
                zc.Spd.Value = Clamp(z.spLv, 1, 10);
                UpdateZoneInfo(i);
            }
            if (states.Count > 0)
            {
                ZoneState z0 = states[0];
                SelectMode(cmbAllMode, z0.ledMode);
                SetColorButton(btnAllColor, ColorFromInt(z0.ledColor0), "色 0");
                numAllBri.Value = Clamp(z0.briLv, 1, 10);
                numAllSpd.Value = Clamp(z0.spLv, 1, 10);
            }
            if (memMode != null)
            {
                SelectMode(memMode, memState.ledMode);
                SetColorButton(memColor, ColorFromInt(memState.ledColor0), "色 0");
                memBri.Value = Clamp(memState.briLv, 1, 10);
                memSpd.Value = Clamp(memState.spLv, 1, 10);
                UpdateMemInfo();
            }
        }

        private static void SelectMode(ComboBox cmb, int value)
        {
            for (int i = 0; i < cmb.Items.Count; i++)
            {
                ModeItem m = cmb.Items[i] as ModeItem;
                if (m != null && m.Value == value) { cmb.SelectedIndex = i; return; }
            }
            if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
        }

        private static void SetColorButton(Button b, Color c, string prefix)
        {
            b.BackColor = c;
            b.ForeColor = Contrast(c);
            b.Text = "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2");
        }

        private static void SetSmallColorButton(Button b, Color c, string label)
        {
            b.BackColor = c;
            b.ForeColor = Contrast(c);
            b.Text = label;
        }

        private static Color Contrast(Color c)
        {
            int y = (int)(0.299 * c.R + 0.587 * c.G + 0.114 * c.B);
            return y >= 140 ? Color.FromArgb(20, 22, 28) : Color.White;
        }

        private static int ColorToInt(Color c)
        {
            return (c.R << 16) | (c.G << 8) | c.B;
        }

        private static Color ColorFromInt(int v)
        {
            int r = (v >> 16) & 0xFF;
            int g = (v >> 8) & 0xFF;
            int b = v & 0xFF;
            return Color.FromArgb(r, g, b);
        }

        private static int Clamp(int v, int lo, int hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }

        private static string ColorHex(Color c)
        {
            return "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2");
        }

        private static List<ZoneState> ParseLedSetting(string json)
        {
            List<ZoneState> list = new List<ZoneState>();
            if (string.IsNullOrEmpty(json)) return list;
            MatchCollection mc = Regex.Matches(json, @"\{[^{}]*\}");
            foreach (Match m in mc)
            {
                ZoneState z = new ZoneState();
                z.briLv = GetInt(m.Value, "briLv", 6);
                z.devIdx = GetInt(m.Value, "devIdx", 0);
                z.ledColor0 = GetInt(m.Value, "ledColor0", 0);
                z.ledColor1 = GetInt(m.Value, "ledColor1", 0);
                z.ledColor2 = GetInt(m.Value, "ledColor2", 0);
                z.ledMode = GetInt(m.Value, "ledMode", 0);
                z.ledType = GetInt(m.Value, "ledType", 1);
                z.spLv = GetInt(m.Value, "spLv", 6);
                list.Add(z);
            }
            return list;
        }

        private static int GetInt(string obj, string key, int def)
        {
            Match m = Regex.Match(obj, "\"" + key + "\"\\s*:\\s*(-?\\d+)");
            if (!m.Success) return def;
            int v;
            if (int.TryParse(m.Groups[1].Value, out v)) return v;
            return def;
        }

        private static string ToJson(List<ZoneState> list)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            for (int i = 0; i < list.Count; i++)
            {
                if (i > 0) sb.Append(",");
                ZoneState z = list[i];
                sb.Append("{\"briLv\":" + z.briLv
                    + ",\"devIdx\":" + z.devIdx
                    + ",\"ledColor0\":" + z.ledColor0
                    + ",\"ledColor1\":" + z.ledColor1
                    + ",\"ledColor2\":" + z.ledColor2
                    + ",\"ledMode\":" + z.ledMode
                    + ",\"ledType\":" + z.ledType
                    + ",\"spLv\":" + z.spLv + "}");
            }
            sb.Append("]");
            return sb.ToString();
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            bool selftest = false;
            bool autostart = false;
            string selftestPng = null;
            int selftestW = 0, selftestH = 0;
            if (args != null && args.Length > 0 && args[0] == "--selftest")
            {
                selftest = true;
                if (args.Length > 1) selftestPng = args[1];
                if (args.Length > 3) { int.TryParse(args[2], out selftestW); int.TryParse(args[3], out selftestH); }
            }
            else if (args != null && args.Length > 0 && args[0] == "--autostart")
            {
                autostart = true;
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate(object sender, System.Threading.ThreadExceptionEventArgs e)
            {
                MessageBox.Show(e.Exception.ToString(), "发生错误");
            };
            AppDomain.CurrentDomain.UnhandledException += delegate(object sender, System.UnhandledExceptionEventArgs e)
            {
                try { File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error.log"), DateTime.Now + " " + e.ExceptionObject + Environment.NewLine); } catch { }
            };
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Environment.CurrentDirectory = baseDir;
            AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs resolveArgs)
            {
                try
                {
                    string name = new AssemblyName(resolveArgs.Name).Name;
                    string p = Path.Combine(baseDir, name + ".dll");
                    if (File.Exists(p)) return Assembly.Load(File.ReadAllBytes(p));
                }
                catch { }
                return null;
            };
            MainForm form = new MainForm(selftest, autostart);
            if (selftest)
            {
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(-3200, -3200);
                form.ShowInTaskbar = false;
                if (selftestW > 0 && selftestH > 0) form.ClientSize = new Size(selftestW, selftestH);
                form.Show();
                Application.DoEvents();
                if (!string.IsNullOrEmpty(selftestPng))
                {
                    using (Bitmap bmp = new Bitmap(form.Width, form.Height))
                    {
                        form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
                        bmp.Save(selftestPng, System.Drawing.Imaging.ImageFormat.Png);
                    }
                }
                form.Close();
                return;
            }
            Application.Run(form);
        }
    }
}
