# Upgrading to 1.3.0

Keep your own app settings and custom code. Merge the changes into a test branch first. The sample pins the official PWFAuth NuGet package to 1.11.1. Copy the new project references, NuGet.Config and vendor directory together, or restore that exact package from nuget.org in your own project.

The client still targets .NET Framework 4.8.1. The project now uses the SDK format and PackageReference. Restore the project instead of copying the previous packages directory. Open the .csproj directly if your Visual Studio cannot read .slnx files.

The app reads `PWFAUTH_SECRET` before the optional local `PWFAuthAppSecret` setting in App.config. Leave the placeholder in source control. The app prompts when neither is configured. A license sign-in still increments `sample_opens`. An account sign-in skips that counter. The dashboard no longer prints the full response. Use Diagnostics for a limited summary.

## Before distributing

1. Use a test app and enter its 64-character hexadecimal secret in the masked field or provide `PWFAUTH_SECRET` to the process. Keep credentials out of Git and command arguments. A desktop binary cannot keep an embedded secret private. Keep privileged operations on your server.
2. Run `tests/test.ps1` on Windows with the .NET 8 SDK and the .NET Framework 4.8.1 runtime. Restore may need internet access. The tests use local fixtures and never sign in to a customer account.
3. In a separate test app, sign in with a disposable key and an account in turn. Pause the test license and check that the heartbeat ends access. Verify add-on access with a test key, then try saving a protected file. A device move unlinks every device and may start a cooldown.
4. If the SDK reports `CLIENT_TOO_OLD`, update the client. If a reply fails verification, stop and check the package and configuration. Keep the official endpoint and signed V2 verification enabled.

[Run the samples](README.md) · [SDK checksum](vendor/SHA256SUMS.txt)
