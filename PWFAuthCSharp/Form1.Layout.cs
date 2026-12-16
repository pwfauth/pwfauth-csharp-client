using System;
using System.Drawing;
using System.Windows.Forms;

namespace PWFAuthCSharp
{
    public partial class Form1
    {
        static readonly Color Canvas = Color.FromArgb(10,10,10);
        static readonly Color Card = Color.FromArgb(20,20,20);
        static readonly Color Field = Color.FromArgb(37,37,37);
        static readonly Color Ink = Color.FromArgb(237,237,237);
        static readonly Color Muted = Color.FromArgb(177,177,177);
        static readonly Color Mint = Color.FromArgb(60,207,145);
        static readonly Color Alert = Color.FromArgb(255,154,154);
        readonly Panel body = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        Label feedback, indicator, remaining;
        TextBox secret, identifier, password, addonKey, fileName;
        Button move, submit;
        ListBox extras;
        Panel loginPanel;
        bool account;
        string currentPage;
        const string Portal = "https://pwfauth.com/customer";

        static Panel Box(Control host, int x, int y, int width, int height, Color color)
        {
            var p = new Panel { BackColor = color, Bounds = new Rectangle(x, y, width, height) };
            host.Controls.Add(p);
            return p;
        }

        static Label Caption(Control host, string value, int x, int y, int width, float size = 10,
                             bool bold = false, Color? color = null, int height = 28)
        {
            var l = new Label { Text = value, AutoEllipsis = true, UseMnemonic = false,
                ForeColor = color ?? Ink, TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                Bounds = new Rectangle(x, y, width, height) };
            host.Controls.Add(l);
            return l;
        }

        static Button ActionButton(Control host, string text, int x, int y, int width, EventHandler click,
                                   bool primary = false)
        {
            var b = new Button { Text = text, Cursor = Cursors.Hand, FlatStyle = FlatStyle.Flat,
                BackColor = primary ? Ink : Field, ForeColor = primary ? Canvas : Ink,
                Bounds = new Rectangle(x, y, width, 38), UseVisualStyleBackColor = false };
            b.FlatAppearance.BorderSize = 0;
            b.Click += click;
            host.Controls.Add(b);
            return b;
        }

        static TextBox Entry(Control host, int x, int y, int width, bool hidden)
        {
            var frame = Box(host, x, y, width, 39, Field);
            var t = new TextBox { BorderStyle = BorderStyle.None, BackColor = Field,
                ForeColor = Ink, UseSystemPasswordChar = hidden, Font = new Font("Segoe UI", 11),
                Bounds = new Rectangle(11, 9, width - 22, 23) };
            frame.Controls.Add(t);
            return t;
        }

        void Shell()
        {
            Controls.Add(body);
            var top = new Panel { Dock = DockStyle.Top, Height = 74, BackColor = Canvas };
            Controls.Add(top);
            top.Paint += (sender, e) => {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.FillEllipse(Brushes.White, 25, 20, 32, 32);
                g.FillEllipse(Brushes.Black, 36, 27, 10, 10);
                g.FillPolygon(Brushes.Black, new[] {new Point(39,34),new Point(43,34),new Point(45,45),new Point(37,45)});
                g.DrawLine(Pens.DimGray, 0, top.Height - 1, top.Width, top.Height - 1);
            };
            Caption(top, "PWF Auth", 64, 18, 123, 16, true, Ink, 36);
            Caption(top, "/    C# desktop", 184, 22, 175, 11, false, Muted);
            ActionButton(top, "Customer portal  ↗", 758, 17, 172, OpenPortal).Anchor = AnchorStyles.Top | AnchorStyles.Right;
            var footer = new Panel { Dock = DockStyle.Bottom, Height = 46 };
            Controls.Add(footer);
            Caption(footer, "Sample 1.3.0     /     PWFAuth 1.11.1", 25, 9, 300, 9, false, Muted);
            indicator = Caption(footer, "Signed out", 550, 9, 380, 9, false, Muted);
            indicator.TextAlign = ContentAlignment.MiddleRight;
            indicator.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            body.Resize += (s,e) => CenterLogin();
        }

        void CenterLogin()
        {
            if (loginPanel != null)
                loginPanel.Location = new Point(Math.Max(10,(body.ClientSize.Width - loginPanel.Width)/2),
                                                Math.Max(0,(body.ClientSize.Height - loginPanel.Height)/2));
        }

        void ClearPage()
        {
            AcceptButton = null;
            loginPanel = null;
            remaining = null;
            extras = null;
            while (body.Controls.Count > 0) body.Controls[0].Dispose();
        }

        void ShowLogin(string reason = "")
        {
            ClearPage();
            currentPage = "Sign in";
            indicator.Text = "Signed out";
            indicator.ForeColor = Muted;
            loginPanel = Box(body, 0, 0, 438, 490, Canvas);
            var p = loginPanel;
            CenterLogin();
            Caption(p, "Sign in", 0, 0, 400, 23, true, Ink, 48);
            Caption(p, "Use a license or an account for this app.", 0, 50, 438, 11, false, Muted);
            var keyTab = ActionButton(p, "License key", 0, 94, 217, (s,e) => ChangeMode(false));
            var userTab = ActionButton(p, "Account", 221, 94, 217, (s,e) => ChangeMode(true));
            (account ? userTab : keyTab).ForeColor = Mint;
            Caption(p, "App secret", 0, 141, 438);
            secret = Entry(p, 0, 172, 438, true);
            secret.Text = appSecret;
            Caption(p, account ? "Username" : "License key", 0, 217, 438);
            identifier = Entry(p, 0, 248, 438, !account);
            if (account)
            {
                Caption(p, "Password", 0, 291, 438);
                password = Entry(p, 0, 322, 438, true);
            }
            submit = ActionButton(p, "Sign in", 0, account ? 379 : 307, 438, SignInClick, true);
            move = ActionButton(p, "Move this license to this PC", 0, 356, 438, MoveClick);
            move.Visible = false;
            identifier.TextChanged += (s,e) => move.Visible = false;
            secret.TextChanged += (s,e) => move.Visible = false;
            feedback = Caption(p, reason, 0, 419, 438, 10, false, Alert, 66);
            AcceptButton = submit;
            ActiveControl = secret.Text.Length == 0 ? secret : identifier;
        }

        void ChangeMode(bool useAccount)
        {
            if (account == useAccount) return;
            appSecret = secret.Text;
            account = useAccount;
            ShowLogin();
        }

        void Dashboard(string page)
        {
            if (!Active(client)) return;
            RenderDashboard(page, client.SupportId, client.HeartbeatIntervalSeconds);
        }

        void RenderDashboard(string page, string supportId, int interval)
        {
            ClearPage();
            currentPage = page;
            var nav = Box(body, 0, 0, 207, body.Height, Card);
            nav.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Bottom;
            Caption(nav, "WORKSPACE", 22, 18, 165, 9, true, Muted);
            int y = 62;
            foreach (var name in new[] {"Overview", "Add-ons", "Protected files", "Diagnostics"})
            {
                var button = ActionButton(nav, name, 12, y, 182, (s,e) => Dashboard(name));
                button.TextAlign = ContentAlignment.MiddleLeft;
                button.Padding = new Padding(9,0,0,0);
                if (name != page) button.BackColor = Card;
                else button.ForeColor = Mint;
                y += 46;
            }
            ActionButton(nav, "Sign out", 12, nav.Height - 58, 182, SignOut).Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            var content = Box(body, 234, 15, 642, 475, Canvas);
            Caption(content, page, 0, 0, 450, 21, true, Ink, 52);
            Caption(content, account ? "Account" : "License key", 540, 15, 100, 10, false, Muted);
            indicator.Text = "●   Signed in    ·    Heartbeat every " + interval + "s";
            indicator.ForeColor = Mint;
            feedback = Caption(content, "", 0, 401, 638, 10, false, Muted, 58);
            var card = Box(content, 0, 69, 638, page == "Overview" ? 166 : 313, Card);
            if (page == "Overview")
            {
                Caption(card, appName, 18, 14, 470, 16, true, Ink, 39);
                Caption(card, "●   Active", 530, 19, 105, 11, true, Mint);
                Caption(card, description, 18, 54, 600, 10, false, Muted);
                Caption(card, "Time left", 18, 98, 160, 10, false, Muted);
                remaining = Caption(card, TimeLeft(expires), 18, 125, 172, 11, true);
                Caption(card, "Expires (local time)", 207, 98, 246, 10, false, Muted);
                Caption(card, expires?.ToLocalTime().ToString("dd MMM yyyy, HH:mm") ?? "Never expires", 207,125,240,11,true);
                Caption(card, "Key opens", 483, 98, 135, 10, false, Muted);
                Caption(card, opens, 483, 125, 136, 11, true);
                var help = Box(content, 0, 250, 638, 136, Card);
                Caption(help, "Support ID", 18, 12, 340, 10, false, Muted);
                Caption(help, Support(supportId), 18, 41, 384, 17, true, Ink, 36);
                Caption(help, "Share this number with support. Keep your key and password private.", 18,83,590,10,false,Muted);
                ActionButton(help, "Copy ID", 495, 32, 118, (s,e) => Copy(Support(supportId))).Enabled = Support(supportId) != "Unavailable";
            }
            else if (page == "Add-ons")
            {
                Caption(card, "Access updates on each heartbeat.", 18, 10, 433, 11, false, Muted, 42);
                ActionButton(card, "Refresh", 492, 13, 118, (s,e) => ContentAction("refresh"));
                extras = new ListBox { Bounds = new Rectangle(20,65,590,123), BackColor = Card,
                    ForeColor = Ink, BorderStyle = BorderStyle.None, HorizontalScrollbar = true, IntegralHeight = false };
                card.Controls.Add(extras);
                FillAddons();
                Caption(card, "Add-on key", 18, 206, 300);
                addonKey = Entry(card, 20, 242, 451, true);
                AcceptButton = ActionButton(card, "Redeem", 492, 242, 118, (s,e) => ContentAction("redeem"));
            }
            else if (page == "Protected files")
            {
                Caption(card, "Download a protected file", 18, 20, 590, 14, true, Ink, 40);
                Caption(card, "Enter the name from App settings → Files. Choose a destination after the SDK verifies the download.",
                        18, 70, 574, 11, false, Muted, 64);
                fileName = Entry(card, 20, 155, 588, false);
                AcceptButton = ActionButton(card, "Download…", 20, 216, 152, (s,e) => ContentAction("file"));
            }
            else
            {
                Caption(card, "Session summary", 18, 17, 560, 14, true, Ink, 40);
                var summary = SafeSummary(account, interval);
                Caption(card, summary, 18, 63, 580, 11, false, Ink, 138);
                ActionButton(card, "Copy summary", 18, 231, 160, (s,e) => Copy(summary));
            }
        }
    }
}
