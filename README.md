**English** · [العربية](README.ar.md) · [Türkçe](README.tr.md) · [简体中文](README.zh-CN.md)

# PWF Auth · C# desktop client

Sign in to a Windows Forms app with a license key or a customer account. The dashboard shows how much time is left and gives the customer a number they can share with support.

[v1.3.0](https://github.com/pwfauth/pwfauth-csharp-client/releases/tag/v1.3.0) · [PWFAuth 1.11.1](https://www.nuget.org/packages/PWFAuth/1.11.1) · [Upgrade guide](MIGRATION.md) · [Customer portal](https://pwfauth.com/customer) · [Video guide](https://youtu.be/9el-Mx-jdGo)

![Windows UI with sample data](docs/login.png)

## Run on Windows

Windows · .NET 8 SDK · .NET Framework 4.8.1

Use a test app. Enter its 64-character hexadecimal app secret in the masked field or set `PWFAUTH_SECRET` for the process. Use a test key or customer account from the same app. Signing in can link this PC to a license.

[PWFAuthCSharp](PWFAuthCSharp/) · .NET Framework 4.8.1

```powershell
dotnet run --project PWFAuthCSharp/PWFAuthCSharp.csproj -c Release
```

## What to try

1. Choose **License key** or **Account**. For key sign-ins, the sample increments the server variable `sample_opens`.
2. Open **Add-ons** to refresh access or redeem an add-on key. In **Protected files**, enter the resource name configured for this app.
3. Use **Diagnostics** to copy the sample version, SDK version, sign-in method, heartbeat interval and verification mode. The dashboard below uses fictional data.

![Windows UI with sample data](docs/dashboard.png)

The SDK verifies signed V2 replies and starts sending heartbeats after the sample signs in. The app closes the session view if the server ends access. For support, share the eight-digit Support ID when available. Keep passwords, keys and app secrets private.

A device move disconnects **every device** on that license. Check the cooldown and confirm only if you intend to move it. Downloaded files are verified and saved on request. The sample never runs them.

## Offline checks

```powershell
.\tests\test.ps1
```

[SDK](https://github.com/pwfauth/pwfauth-dotnet) · [PWF Auth](https://pwfauth.com/) · [YouTube](https://www.youtube.com/@pwfauth) · [MIT](LICENSE)
