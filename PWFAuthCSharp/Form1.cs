using System;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using PWFAuth;

namespace PWFAuthCSharp
{
    public partial class Form1 : Form
    {
        private PwfClient client;
        private string appSecret, appName, description, opens;
        private DateTimeOffset? expires;
        private bool busy, closing, readyToClose;
        private readonly Timer timer = new Timer { Interval = 15000 };

        public Form1()
        {
            InitializeComponent();
            appSecret = Environment.GetEnvironmentVariable("PWFAUTH_SECRET") ??
                        ConfigurationManager.AppSettings["PWFAuthAppSecret"] ?? "";
            Environment.SetEnvironmentVariable("PWFAUTH_SECRET", null);
            if (!ValidSecret(appSecret)) appSecret = "";
            Shell();
            ShowLogin();
            timer.Tick += (s,e) => { if (remaining != null) remaining.Text = TimeLeft(expires); };
            timer.Start();
            FormClosed += (s,e) => timer.Dispose();
        }

        static bool ValidSecret(string value) => Regex.IsMatch(value, @"\A[0-9a-fA-F]{64}\z");
        static string Support(string id) => Regex.IsMatch(id ?? "", @"\A[0-9]{8}\z") ? id : "Unavailable";
        static string SafeSummary(bool isAccount, int interval) =>
            "Sample   1.3.0\r\nSDK   1.11.1\r\nSign-in   " + (isAccount ? "Account" : "License key") +
            "\r\nHeartbeat   " + interval + "s\r\nReply verification   V2";
        static string TimeLeft(DateTimeOffset? end)
        {
            if (end == null) return "Lifetime";
            var span = end.Value - DateTimeOffset.UtcNow;
            if (span.TotalSeconds <= 0) return "Expired";
            if (span.Days > 0) return $"{span.Days}d {span.Hours}h";
            return span.TotalMinutes < 1 ? "Under 1 min" : $"{span.Hours}h {span.Minutes}m";
        }

        static string Reason(string code)
        {
            switch (code)
            {
                case "CLIENT_TOO_OLD": return "Install the latest build before signing in.";
                case "NETWORK_LOST": return "Session lost. Check your connection and sign in again.";
                case "CLOCK_SKEW": return "Check your system clock and try again.";
                case "INVALID_KEY": return "Check the license key and try again.";
                case "INVALID_CREDENTIALS": return "Check the username and password.";
                case "DEVICE_LIMIT": case "HWID_MISMATCH": return "Device limit reached. Review your devices in the portal.";
                case "SELF_RESET_DISABLED": return "Self-service moves are off. Request a transfer in the portal.";
                case "RATE_LIMITED": return "Please wait before retrying. A device move may have a cooldown.";
                case "KEY_REDEEMED": return "This key was redeemed. Try signing in with your account.";
                case "NOT_FOUND": return "Check the file name and your access to it.";
                case "ADDON_KEY_USED": return "This add-on key was already used.";
                case "ADDON_KEY_NOT_FOUND": return "Check the add-on key.";
                case "PAUSED": return "Your license is paused.";
                case "BANNED": return "Access has been blocked.";
                case "EXPIRED": return "Your access has expired.";
                case "MAINTENANCE": return "The app is under maintenance.";
                default: return "Access declined. Check your license or contact support.";
            }
        }

        static string Explain(Exception e)
        {
            if (e is PwfSecurityException || e is PwfCryptoException)
                return "The reply or file could not be verified. The operation stopped.";
            if (e is PwfHardwareIdException) return "This computer has no stable device ID.";
            if (e is PwfRefusedException refused) return Reason(refused.ErrorCode);
            if (e is PwfHttpException http && http.StatusCode == 401) return "Check the app secret.";
            if (e is UnauthorizedAccessException || e is IOException) return "Could not save the file. Check permissions and disk space.";
            return "Could not complete the request. Check your connection and configuration.";
        }

        void Notice(string text, bool error = true)
        {
            feedback.ForeColor = error ? Alert : Mint;
            feedback.Text = text;
        }

        bool Active(PwfClient owner) => owner != null && owner == client && owner.IsSignedIn && !closing;

        void Busy(bool value)
        {
            busy = value;
            body.Enabled = !value;
            UseWaitCursor = value;
            if (!busy && closing) Close();
        }

        void OpenPortal(object sender, EventArgs e)
        {
            try { Process.Start(new ProcessStartInfo(Portal) { UseShellExecute = true }); }
            catch (Exception) { Notice("Open " + Portal + " in your browser."); }
        }

        void Copy(string value)
        {
            try { Clipboard.SetText(value); Notice("Copied to clipboard.", false); }
            catch (System.Runtime.InteropServices.ExternalException) { Notice("Clipboard busy. Try again."); }
        }

        async void SignInClick(object sender, EventArgs e) => await SignIn(false);
        async void MoveClick(object sender, EventArgs e)
        {
            if (!account && move.Visible && MessageBox.Show(this,
                "This unlinks every device on the license. The developer’s cooldown applies. Move it here?",
                "Move license", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
                == DialogResult.Yes) await SignIn(true);
        }

        async Task SignIn(bool transfer)
        {
            if (busy || closing) return;
            appSecret = secret.Text.Trim();
            var id = identifier.Text.Trim();
            if (!ValidSecret(appSecret)) { Notice("Enter the 64 hexadecimal characters from App settings."); return; }
            if (id.Length == 0 || (account && password.Text.Length == 0))
            { Notice(account ? "Enter your username and password." : "Enter a license key."); return; }
            Busy(true);
            move.Visible = false;
            Notice("Signing in…", false);
            var pass = account ? password.Text : "";
            if (account) password.Clear();
            try
            {
                var owner = client = new PwfClient(appSecret);
                owner.SessionEnded += SessionEnded;
                owner.AddonsChanged += AddonsChanged;
                if (transfer)
                {
                    var moved = await owner.ResetHardwareIdAsync(id, "C# desktop sample");
                    if (!moved.Success) { Notice(Reason(moved.ErrorCode)); return; }
                }
                var result = account ? await owner.AccountLoginAsync(id, pass) : await owner.LoginAsync(id);
                if (!result.Success)
                {
                    move.Visible = !account && (result.ErrorCode == "HWID_MISMATCH" || result.ErrorCode == "DEVICE_LIMIT");
                    Notice(Reason(result.ErrorCode));
                    return;
                }
                if (!owner.IsSignedIn) throw new PwfSecurityException("Incomplete session");
                ReadOverview(result);
                if (closing) return;
                owner.StartHeartbeat();
                opens = "—";
                if (!account)
                {
                    try
                    {
                        long.TryParse(await owner.GetVariableAsync("sample_opens"), out long value);
                        opens = (value >= 0 && value < long.MaxValue ? value + 1 : 1).ToString();
                        if (Active(owner)) await owner.SetVariableAsync("sample_opens", opens);
                    }
                    catch (PwfRefusedException ex) when (PwfErrorCodes.EndsSession(ex.ErrorCode) || ex.ErrorCode == "CLIENT_TOO_OLD")
                    { throw; }
                    catch (PwfException) { opens = "Unavailable"; }
                }
                if (Active(owner)) Dashboard("Overview");
            }
            catch (Exception ex) { Notice(Explain(ex)); }
            finally
            {
                if (currentPage == "Sign in") await Disconnect();
                Busy(false);
            }
        }

        static string FieldText(JsonElement parent, string name, string fallback = "")
        {
            return parent.ValueKind == JsonValueKind.Object && parent.TryGetProperty(name, out var item) &&
                   item.ValueKind == JsonValueKind.String ? item.GetString() : fallback;
        }

        void ReadOverview(PwfResponse reply)
        {
            reply.TryGetProperty("app", out var app);
            reply.TryGetProperty("seller", out var seller);
            appName = FieldText(app, "name", "Application");
            if (!reply.TryGetProperty("user", out var user) || !user.TryGetProperty("expires_at", out var expiration))
                throw new PwfSecurityException("Missing expiry");
            expires = null;
            if (expiration.ValueKind != JsonValueKind.Null)
                expires = DateTimeOffset.Parse(expiration.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal);
            var version = FieldText(app, "version");
            var by = FieldText(seller, "name");
            description = (version.Length > 0 ? "Version " + version + "   ·   " : "") +
                          FieldText(user, "key_type", "Standard") + (by.Length > 0 ? "   ·   Sold by " + by : "");
        }

        void AddonsChanged(object sender, EventArgs e)
        {
            if (sender == client && Active(client)) FillAddons();
        }

        void FillAddons()
        {
            if (extras == null || !Active(client)) return;
            extras.Items.Clear();
            foreach (var a in client.Addons)
                extras.Items.Add(a.Name + "    /    " + a.Code + "    ·    " +
                    (a.IsLifetime ? "Lifetime" : a.ExpiresAt?.ToLocalTime().ToString("dd MMM yyyy")));
            if (extras.Items.Count == 0) extras.Items.Add("No active add-ons");
        }

        async void ContentAction(string action)
        {
            var owner = client;
            if (busy || !Active(owner)) return;
            Busy(true);
            Notice("Checking access…", false);
            try
            {
                if (action == "file")
                {
                    var name = fileName.Text.Trim();
                    if (name.Length == 0) { Notice("Enter a file name."); return; }
                    var bytes = await owner.GetResourceAsync(name);
                    if (!Active(owner)) return;
                    using (var dialog = new SaveFileDialog { FileName = "resource.bin", OverwritePrompt = true })
                    {
                        if (dialog.ShowDialog(this) != DialogResult.OK)
                        { if (Active(owner)) Notice("Save cancelled.", false); return; }
                        if (!Active(owner)) return;
                        File.WriteAllBytes(dialog.FileName, bytes);
                        Notice($"Saved {bytes.Length:N0} verified bytes.", false);
                    }
                    return;
                }
                if (action == "redeem")
                {
                    var key = addonKey.Text.Trim();
                    if (key.Length == 0) { Notice("Enter an add-on key."); return; }
                    addonKey.Clear();
                    await owner.RedeemAddonAsync(key);
                }
                else await owner.GetAddonsAsync();
                if (!Active(owner)) return;
                FillAddons();
                Notice(action == "redeem" ? "Add-on redeemed." : "Add-ons updated.", false);
            }
            catch (Exception ex)
            {
                if (client != owner) return;
                if (ex is PwfRefusedException r && (PwfErrorCodes.EndsSession(r.ErrorCode) || r.ErrorCode == "CLIENT_TOO_OLD"))
                {
                    ShowLogin(Explain(ex));
                    await Disconnect();
                }
                else Notice(Explain(ex));
            }
            finally { Busy(false); }
        }

        void SessionEnded(object sender, SessionEndedEventArgs e)
        {
            if (sender != client || closing) return;
            var ended = client;
            client = null;
            ended.Dispose();
            ShowLogin(Reason(e.ErrorCode));
        }

        async Task<bool> Disconnect()
        {
            var owner = client;
            client = null;
            if (owner == null) return true;
            owner.SessionEnded -= SessionEnded;
            owner.AddonsChanged -= AddonsChanged;
            try { return !owner.IsSignedIn || (await owner.LogoutAsync())?.Success == true; }
            catch (Exception) { return false; }
            finally { owner.Dispose(); }
        }

        async void SignOut(object sender, EventArgs e)
        {
            if (busy) return;
            Busy(true);
            var ok = await Disconnect();
            ShowLogin(ok ? "" : "Signed out locally. The server session will time out.");
            Busy(false);
        }

        protected override async void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (readyToClose) return;
            if (busy) { closing = true; e.Cancel = true; return; }
            if (client == null) return;
            e.Cancel = true;
            if (closing && !body.Enabled) return;
            closing = true;
            body.Enabled = false;
            await Disconnect();
            readyToClose = true;
            BeginInvoke(new Action(Close));
        }
    }
}
