using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using PWFAuthCSharp;

internal static class Smoke
{
    const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    static Form1 form;
    static string folder;
    static int checks;

    static T Get<T>(string name) where T : Control =>
        (T)(typeof(Form1).GetProperty(name, Flags)?.GetValue(form) ?? typeof(Form1).GetField(name, Flags).GetValue(form));

    static object Call(string name, params object[] args) =>
        typeof(Form1).GetMethod(name, Flags).Invoke(form, args);

    static void Check(bool success, string label)
    {
        if (!success) throw new InvalidOperationException(label);
        checks++;
    }

    static void Capture(string name)
    {
        if (folder == null) return;
        Application.DoEvents();
        using (var image = new Bitmap(form.Width, form.Height))
        {
            form.DrawToBitmap(image, new Rectangle(Point.Empty, form.Size));
            image.Save(Path.Combine(folder, name + ".png"), ImageFormat.Png);
        }
    }

    [STAThread]
    static void Main(string[] args)
    {
        folder = args.Length == 1 ? args[0] : null;
        Environment.SetEnvironmentVariable("PWFAUTH_SECRET", null);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        using (form = new Form1 { ShowInTaskbar = false, Opacity = 0 })
        {
            form.Show();
            Application.DoEvents();
            Check((string)Call("Support","01234567") == "01234567", "Leading zero");
            Check((string)Call("Support","12345678x") != "12345678x", "Malformed support ID");
            Check(Get<TextBox>("secret").UseSystemPasswordChar, "Masked app secret");
            Check(Get<TextBox>("identifier").UseSystemPasswordChar, "Masked key");
            Check(!Get<Button>("move").Visible, "No move on startup");
            Capture("login");
            Get<TextBox>("secret").Text = new string('a',65);
            Get<Button>("submit").PerformClick();
            Check(Get<Label>("feedback").Text.Contains("64"), "Reject malformed secret");
            Get<TextBox>("secret").Clear();
            Call("ChangeMode", true);
            Check(Get<TextBox>("password").UseSystemPasswordChar, "Masked password");
            Check(!Get<TextBox>("identifier").UseSystemPasswordChar, "Readable username");
            Call("ChangeMode", false);
            Check(((string)Call("Reason", "CLIENT_TOO_OLD")).Contains("latest"), "Old client");
            Check(((string)Call("Reason", "NETWORK_LOST")).Contains("connection"), "Lost connection");
            Check(!(bool)Call("ValidSecret", new string('z',64)), "Hex only");
            Check((string)Call("TimeLeft",DateTimeOffset.UtcNow.AddSeconds(-1)) == "Expired", "Past expiry");
            Check((string)Call("TimeLeft",DateTimeOffset.UtcNow.AddSeconds(35)) == "Under 1 min", "Short expiry");
            Check((string)Call("TimeLeft",new object[]{null}) == "Lifetime", "Lifetime");
            // Exercise the real renderer with a display fixture. No session or network access.
            var example = PWFAuth.PwfResponse.Parse(@"{""app"":{""name"":""Pixel Forge"",""version"":""2.4""},
                ""user"":{""key_type"":""Studio"",""expires_at"":null,""license_key"":""never-display""}}");
            Call("ReadOverview",example);
            typeof(Form1).GetField("opens", Flags).SetValue(form, "17");
            Call("RenderDashboard","Overview","48271935",30);
            Check(Get<Label>("remaining").Text == "Lifetime", "Dashboard expiry");
            Check(!ContainsText(form,"never-display"), "Key not displayed");
            Capture("dashboard");
            Call("RenderDashboard","Add-ons","48271935",30);
            Check(Get<TextBox>("addonKey").UseSystemPasswordChar, "Masked add-on key");
            Call("RenderDashboard","Protected files","48271935",30);
            Call("RenderDashboard","Diagnostics","48271935",30);
            Check(!ContainsText(form,"48271935"), "Summary excludes support ID");
            var owner = new PWFAuth.PwfClient(new string('a',64));
            typeof(Form1).GetField("client", Flags).SetValue(form,owner);
            var ended = new PWFAuth.SessionEndedEventArgs("NETWORK_LOST", "private-reply");
            Call("SessionEnded", new object(), ended);
            Check(ContainsText(form,"Copy summary"), "Ignore a previous session");
            Call("SessionEnded", owner, ended);
            Check(!ContainsText(form,"private-reply"), "Private reply excluded");
            Check(Get<Label>("feedback").Text.Contains("connection"), "Session ended message");
            Check(!ContainsText(form,"Copy summary"), "Dashboard closed on session loss");
            Check(Get<TextBox>("identifier").Text == "", "Empty key after sign-out");
            form.Close();
        }
        Console.WriteLine(checks + " desktop checks passed.");
    }

    static bool ContainsText(Control control, string value)
    {
        if (control.Text.Contains(value)) return true;
        foreach (Control child in control.Controls)
            if (ContainsText(child, value)) return true;
        return false;
    }
}
