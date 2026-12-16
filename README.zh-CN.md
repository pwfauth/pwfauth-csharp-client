[English](README.md) · [العربية](README.ar.md) · [Türkçe](README.tr.md) · **简体中文**

# PWF Auth · C# 桌面客户端

使用许可证或客户账号登录 Windows Forms 应用。仪表板会显示剩余时间，以及可以提供给客服的支持编号。

[v1.3.0](https://github.com/pwfauth/pwfauth-csharp-client/releases/tag/v1.3.0) · [PWFAuth 1.11.1](https://www.nuget.org/packages/PWFAuth/1.11.1) · [升级指南](MIGRATION.md) · [客户门户](https://pwfauth.com/customer) · [视频教程](https://youtu.be/9el-Mx-jdGo)

![使用示例数据的 Windows 界面](docs/login.png)

## 在 Windows 上运行

Windows · .NET 8 SDK · .NET Framework 4.8.1

请使用测试应用。在隐藏输入框中输入 64 位十六进制应用密钥，或为当前进程设置 `PWFAUTH_SECRET`。使用同一应用下的测试许可证或客户账号。登录可能会将此电脑绑定到许可证。

[PWFAuthCSharp](PWFAuthCSharp/) · .NET Framework 4.8.1

```powershell
dotnet run --project PWFAuthCSharp/PWFAuthCSharp.csproj -c Release
```

## 操作步骤

1. 选择 **License key** 或 **Account**。使用许可证登录时，示例会将服务端变量 `sample_opens` 加一。
2. 在 **Add-ons** 中刷新权限或兑换附加功能。在 **Protected files** 中输入应用里配置的资源名称。
3. 通过 **Diagnostics** 复制应用和 SDK 版本、登录方式、心跳间隔及验证模式。下图使用虚构数据。

![使用示例数据的 Windows 界面](docs/dashboard.png)

SDK 会验证 V2 响应签名。登录后，示例程序会定期发送心跳。服务器终止访问时，程序会关闭会话视图。寻求帮助时可以提供八位 Support ID。请妥善保管密码、许可证和应用密钥。

迁移许可证会解除**所有已关联设备**的绑定。确认前请查看冷却时间。程序会验证下载内容，并按你的选择保存文件，不会执行文件。

## 离线测试

```powershell
.\tests\test.ps1
```

[SDK](https://github.com/pwfauth/pwfauth-dotnet) · [PWF Auth](https://pwfauth.com/) · [YouTube](https://www.youtube.com/@pwfauth) · [MIT](LICENSE)
