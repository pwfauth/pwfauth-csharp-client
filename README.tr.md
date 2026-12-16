[English](README.md) · [العربية](README.ar.md) · **Türkçe** · [简体中文](README.zh-CN.md)

# PWF Auth · C# masaüstü istemcisi

Windows Forms uygulamasına lisans anahtarı veya müşteri hesabıyla giriş yapın. Panel, kalan süreyi ve destek ekibiyle paylaşabileceğiniz numarayı gösterir.

[v1.3.0](https://github.com/pwfauth/pwfauth-csharp-client/releases/tag/v1.3.0) · [PWFAuth 1.11.1](https://www.nuget.org/packages/PWFAuth/1.11.1) · [Geçiş rehberi](MIGRATION.md) · [Müşteri portalı](https://pwfauth.com/customer) · [Video](https://youtu.be/9el-Mx-jdGo)

![Örnek verilerle Windows arayüzü](docs/login.png)

## Windows üzerinde çalıştırma

Windows · .NET 8 SDK · .NET Framework 4.8.1

Bir test uygulaması kullanın. Uygulamanın 64 haneli onaltılık App Secret değerini gizli alana girin veya işlem için `PWFAUTH_SECRET` değişkenini ayarlayın. Aynı uygulamaya ait bir test anahtarı ya da müşteri hesabı seçin. Oturum açmak bilgisayarı lisansa bağlayabilir.

[PWFAuthCSharp](PWFAuthCSharp/) · .NET Framework 4.8.1

```powershell
dotnet run --project PWFAuthCSharp/PWFAuthCSharp.csproj -c Release
```

## Deneyebileceğiniz işlemler

1. **License key** veya **Account** seçin. Anahtarla girişte sunucudaki `sample_opens` sayacı bir artar.
2. **Add-ons** bölümünde erişimi yenileyin veya eklenti anahtarı kullanın. **Protected files** bölümüne uygulamada tanımlı kaynak adını girin.
3. Sürümleri, giriş yöntemini, denetim aralığını ve doğrulama modunu **Diagnostics** bölümünden kopyalayın. Aşağıdaki panel örnek veriler gösterir.

![Örnek verilerle Windows arayüzü](docs/dashboard.png)

SDK, V2 yanıtlarının imzasını doğrular. Oturum açılınca düzenli denetimler başlar. Sunucu erişimi sonlandırdığında uygulama oturum ekranını kapatır. Destek için varsa sekiz haneli Support ID değerini paylaşın. Anahtarları, parolaları ve uygulama sırrını gizli tutun.

Lisans taşıma işlemi **tüm bağlı cihazların** bağlantısını keser. Onaylamadan önce bekleme süresini kontrol edin. Doğrulanan dosyalar seçtiğiniz konuma kaydedilir ve çalıştırılmaz.

## Çevrimdışı testler

```powershell
.\tests\test.ps1
```

[SDK](https://github.com/pwfauth/pwfauth-dotnet) · [PWF Auth](https://pwfauth.com/) · [YouTube](https://www.youtube.com/@pwfauth) · [MIT](LICENSE)
