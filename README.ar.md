[English](README.md) · **العربية** · [Türkçe](README.tr.md) · [简体中文](README.zh-CN.md)

# PWF Auth · تطبيق سطح المكتب بلغة C#

سجّل الدخول إلى تطبيق Windows Forms بمفتاح ترخيص أو حساب عميل. تظهر المدة المتبقية في لوحة العميل مع رقم يمكن مشاركته مع الدعم.

[v1.3.0](https://github.com/pwfauth/pwfauth-csharp-client/releases/tag/v1.3.0) · [PWFAuth 1.11.1](https://www.nuget.org/packages/PWFAuth/1.11.1) · [دليل الترقية](MIGRATION.md) · [بوابة العملاء](https://pwfauth.com/customer) · [شرح بالفيديو](https://youtu.be/9el-Mx-jdGo)

![واجهة ويندوز ببيانات تجريبية](docs/login.png)

## التشغيل على ويندوز

Windows · .NET 8 SDK · .NET Framework 4.8.1

استخدم تطبيقًا تجريبيًا. أدخل سرّ التطبيق المكوّن من 64 خانة سداسية عشرية في الحقل المخفي، أو عيّن متغيّر البيئة `PWFAUTH_SECRET` للعملية. اختر مفتاحًا أو حسابًا تجريبيًا من التطبيق نفسه. قد يربط تسجيل الدخول الترخيص بهذا الكمبيوتر.

[PWFAuthCSharp](PWFAuthCSharp/) · .NET Framework 4.8.1

```powershell
dotnet run --project PWFAuthCSharp/PWFAuthCSharp.csproj -c Release
```

## جرّب هذه الخطوات

1. اختر **License key** أو **Account**. عند الدخول بمفتاح يزيد المثال عدّاد `sample_opens` على الخادم بمقدار واحد.
2. افتح **Add-ons** لتحديث الصلاحيات أو تفعيل إضافة بمفتاحها. من **Protected files** أدخل اسم الملف كما عرّفه المطوّر.
3. انسخ ملخّص الإصدارات وطريقة الدخول وفترة النبضات ونمط التحقق من **Diagnostics**. تعرض الصورة أدناه بيانات تجريبية.

![واجهة ويندوز ببيانات تجريبية](docs/dashboard.png)

تتحقّق المكتبة من توقيع الردود بإصدار V2. بعد تسجيل الدخول يبدأ التطبيق بإرسال نبضات دورية، ويغلق عرض الجلسة عند انتهاء صلاحية الوصول. عند التواصل مع الدعم، شارك رقم الدعم المكوّن من ثمانية أرقام إذا ظهر لك. احتفظ بالمفاتيح وكلمات المرور وسرّ التطبيق لنفسك.

نقل الترخيص يفصل **جميع الأجهزة** المرتبطة به. راجع فترة الانتظار قبل تأكيد النقل. يتحقق التطبيق من الملفات قبل حفظها في المكان الذي تختاره، ولا يشغّلها.

## اختبارات محلية دون اتصال بالخدمة

```powershell
.\tests\test.ps1
```

[SDK](https://github.com/pwfauth/pwfauth-dotnet) · [PWF Auth](https://pwfauth.com/) · [YouTube](https://www.youtube.com/@pwfauth) · [MIT](LICENSE)
