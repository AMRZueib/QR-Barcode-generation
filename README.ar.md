# مولّد وقارئ رموز QR

[English](README.md) · [الإصدارات](https://github.com/AMRZueib/QR-Barcode-generation/releases) · [سجل التغييرات](CHANGELOG.md) · [رخصة MIT](LICENSE)

أنشئ رموز QR واقرأها دون اتصال بالإنترنت على أندرويد وويندوز ولينكس وmacOS. اختر العربية أو الإنكليزية، وخصّص الألوان والشعار، ثم احفظ النتيجة أو شاركها.

| النظام | الحصول على التطبيق |
| --- | --- |
| ويندوز x64 | [مثبّت 1.0.1](https://github.com/AMRZueib/QR-Barcode-generation/releases/download/v1.0.1/QrTool-1.0.1-win-x64-Setup.exe) |
| لينكس x64 | [ديبيان وأوبونتو](https://github.com/AMRZueib/QR-Barcode-generation/releases/download/v1.0.1/qrtool_1.0.1_amd64.deb) · [فيدورا](https://github.com/AMRZueib/QR-Barcode-generation/releases/download/v1.0.1/qrtool-1.0.1-1.x86_64.rpm) |
| macOS والنسخ المحمولة للكمبيوتر | [ملفات ZIP وبصمات التحقق](https://github.com/AMRZueib/QR-Barcode-generation/releases/tag/v1.0.1) |
| أندرويد 8 فأحدث | [المصدر والصور وخطوات البناء](android/README.md) · لم يُقدّم بعد إلى F-Droid |

![واجهة التوليد بالعربية مع المعاينة وخيارات التصدير](docs/images/avalonia-main-ar.png)

## تنزيل البرنامج

[سياسة التوقيع الرقمي · Code signing policy](CODE_SIGNING.md) · [سياسة الخصوصية](PRIVACY.md)

نزّل المثبّت المناسب من [أحدث إصدار](https://github.com/AMRZueib/QR-Barcode-generation/releases/latest). تتضمّن الحزم بيئة تشغيل ‎.NET وتستهدف معمارية x64.

| النظام | التثبيت من مجلد التنزيلات | إزالة البرنامج |
| --- | --- | --- |
| Windows | شغّل `QrTool-1.0.1-win-x64-Setup.exe` واختر العربية أو الإنكليزية | الإعدادات ← التطبيقات ← التطبيقات المثبّتة |
| Ubuntu وDebian | `sudo apt install ./qrtool_1.0.1_amd64.deb` | `sudo apt remove qrtool` |
| Fedora | `sudo dnf install ./qrtool-1.0.1-1.x86_64.rpm` | `sudo dnf remove qrtool` |

على Windows يُثبَّت البرنامج لحسابك ويظهر في قائمة ابدأ، ويمكنك اختيار إضافة اختصار لسطح المكتب. على Linux افتحه من قائمة التطبيقات أو بالأمر `qrtool`. أغلق البرنامج قبل تحديثه. تبقى إعدادات اللغة محفوظة بعد إزالة البرنامج.

الحزم غير موقّعة رقمياً، وقد يعرض Windows تنبيهاً بأن الناشر غير معروف. للتحقق من سلامة التنزيل، قارن بصمة الملف مع القيمة الموجودة في `SHA256SUMS.txt` المرفق بالإصدار.

### النسخ المحمولة

إذا أردت تشغيل البرنامج دون تثبيت، فكّ ضغط ملف ZIP المناسب لنظامك.

| النظام | نهاية اسم الملف |
| --- | --- |
| Windows بمعمارية x64 | `-win-x64.zip` |
| Linux بمعمارية x64 | `-linux-x64.zip` |
| macOS بمعالجات Apple silicon | `-osx-arm64.zip` |
| macOS بمعالجات Intel | `-osx-x64.zip` |

على Windows افتح `QrTool.Avalonia.exe`. على Linux وmacOS افتح الطرفية في مجلد البرنامج ونفّذ الأمرين التاليين.

```sh
chmod +x QrTool.Avalonia
./QrTool.Avalonia
```

يحتاج Linux إلى جلسة رسومية ومكتبات X11 وfontconfig وFreeType. قد يمنع macOS التشغيل لأن الحزم غير موقّعة ولم تعتمدها Apple.

نسخة Avalonia هي الأساسية. تبقى نسخة Windows الكلاسيكية `-winforms-win-x64.zip` متاحة للتوافق وإصلاح المشاكل الحرجة. يتركّز تطوير الواجهة الجديدة على Avalonia، ولم نحدّد موعدًا لإزالة النسخة الكلاسيكية.

## إنشاء رمز

1. اختر نصًا أو رابطًا أو شبكة Wi-Fi أو بريدًا إلكترونيًا أو رقم هاتف أو رسالة SMS أو موقعًا جغرافيًا أو بطاقة اتصال vCard. استبدل المثال ببياناتك.
2. اختر الألوان ومستوى تصحيح الأخطاء. يُفضّل إبقاء الهامش حول الرمز لتسهيل قراءته. عند إضافة شعار يستخدم البرنامج المستوى H ويفحص قابلية القراءة، وقد يصغّر الشعار أو يزيله.
3. صدّر صورة PNG بمقاس 256 أو 512 أو 1024 أو 2048 بكسل، أو ملف SVG قابل للتكبير، أو انسخ المعاينة. جرّب مسح النتيجة قبل الطباعة.

كل من يمسح رمز Wi-Fi يستطيع قراءة بيانات الدخول، فانتبه عند مشاركة الصورة.

## قراءة صورة

اضغط **فتح القارئ**، ثم افتح صورة أو اسحبها إلى النافذة أو الصقها من الحافظة. إذا كانت الصورة تحوي عدة رموز، يمكنك نسخ كل نتيجة على حدة. يدعم هذا الإصدار رموز QR من الصور، ولا يدعم الكاميرا أو الباركود الخطي.

![قارئ الرموز يعرض الرابط المستخرج من الصورة](docs/images/avalonia-reader-ar.png)

| الاختصار | الوظيفة |
| --- | --- |
| Ctrl+Enter | إنشاء الرمز |
| Ctrl+S | تصدير PNG |
| Ctrl+O | فتح صورة في القارئ |
| Ctrl+V | لصق صورة في القارئ |
| Esc | إغلاق القارئ |

## تطبيق أندرويد

امسح الرمز بالكاميرا أو افتح صورة، ثم راجع النتيجة واختر فتح الرابط أو الاتصال أو كتابة رسالة أو حفظ جهة اتصال أو إضافة موعد أو فتح الخرائط. عند إضافة شبكة واي فاي يعرض التطبيق ردّ أندرويد على الطلب. يمكنك أيضاً إنشاء ثمانية أنواع من الرموز ومشاركة النتيجة بصورة PNG.

<img src="fastlane/metadata/android/ar/images/phoneScreenshots/1.png" width="230" alt="تصميم الرمز على أندرويد"> <img src="fastlane/metadata/android/ar/images/phoneScreenshots/2.png" width="230" alt="قراءة الرمز على أندرويد">

## التشغيل من الشيفرة

ثبّت ‎.NET 10 SDK ثم نفّذ الأوامر التالية من مجلد المشروع.

```sh
dotnet run --project src/QrTool.Avalonia -c Release
dotnet test tests/QrTool.Core.Tests -c Release
dotnet test tests/QrTool.Avalonia.Tests -c Release
```

على Windows يمكنك اختبار الحل كاملًا بالأمر `dotnet test QrTool.sln -c Release`. راجع [دليل المساهمة](CONTRIBUTING.md) و[بنية المشروع](docs/ARCHITECTURE.md).

## رسالة من صاحب المشروع

> استعمل البرنامج فيما يرضي الله.

طوّر البرنامج AMRZueib ونشره بموجب [رخصة MIT](LICENSE).
