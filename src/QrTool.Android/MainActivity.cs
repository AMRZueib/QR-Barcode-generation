using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Text;
using Android.Views;
using Android.Views.InputMethods;
using Android.Widget;
using QrTool.Core;
using QrTool.Core.Payloads;
using System.Globalization;
using Uri = Android.Net.Uri;

namespace QrTool.Mobile;

[Activity(MainLauncher = true, Exported = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.KeyboardHidden)]
public sealed class MainActivity : Activity
{
    private const int SaveImage = 1, OpenImage = 2;
    private readonly List<EditText> fields = [];
    private bool arabic;
    private int kind = -1;
    private int revision;
    private byte[]? png;
    private byte[]? pending;
    private Bitmap? bitmap;
    private LinearLayout inputs = null!, results = null!;
    private ImageView preview = null!;
    private Button save = null!, generate = null!;
    private TextView status = null!;
    private ScrollView scroll = null!;

    private string T(string en, string ar) => arabic ? ar : en;
    private int Dp(int value) => (int)(value * Resources!.DisplayMetrics!.Density + .5f);
    private static Color Ink => Color.Rgb(20, 48, 57);
    private static Color Teal => Color.Rgb(0, 105, 92);
    private static Color Mint => Color.Rgb(220, 243, 237);

    protected override void OnCreate(Bundle? state)
    {
        base.OnCreate(state);
        arabic = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
        var shell = new FrameLayout(this);
        shell.SetFitsSystemWindows(true);
        shell.SetBackgroundColor(Color.Rgb(242, 246, 247));
        scroll = new ScrollView(this) { FillViewport = true };
        shell.AddView(scroll);
        SetContentView(shell);
        Render();
    }

    private LinearLayout Column(bool card = false)
    {
        var view = new LinearLayout(this) { Orientation = Orientation.Vertical };
        if (card)
        {
            view.Background = Surface(Color.White, 18);
            view.SetPadding(Dp(16), Dp(12), Dp(16), Dp(16));
        }
        return view;
    }

    private GradientDrawable Surface(Color color, int radius)
    {
        var shape = new GradientDrawable();
        shape.SetColor(color);
        shape.SetCornerRadius(Dp(radius));
        return shape;
    }

    private void Add(LinearLayout parent, View child, int top = 10, int height = -2)
    {
        parent.AddView(child, new LinearLayout.LayoutParams(-1, height) { TopMargin = Dp(top) });
    }

    private TextView Label(string text, int size = 15, bool bold = false)
    {
        var label = new TextView(this) { Text = text, TextSize = size };
        label.SetTextColor(Ink);
        if (bold) label.SetTypeface(Typeface.Default, TypefaceStyle.Bold);
        return label;
    }

    private Button ActionButton(string text, EventHandler click, bool primary = false)
    {
        var button = new Button(this) { Text = text, TextSize = 16 };
        button.SetAllCaps(false);
        button.SetTextColor(primary ? Color.White : Teal);
        button.Background = Surface(primary ? Teal : Mint, 12);
        button.SetMinHeight(Dp(48));
        button.Click += click;
        return button;
    }

    private void Render()
    {
        var previous = fields.Select(f => f.Text).ToArray();
        var hadPreview = png is not null;
        var selected = Math.Max(0, kind);
        scroll.RemoveAllViews();
        scroll.LayoutDirection = arabic ? LayoutDirection.Rtl : LayoutDirection.Ltr;
        var page = Column();
        page.SetPadding(Dp(16), Dp(12), Dp(16), Dp(22));
        scroll.AddView(page);
        var header = new LinearLayout(this);
        header.SetGravity(GravityFlags.CenterVertical);
        header.AddView(Label(T("QR Tool", "أدوات QR"), 27, true), new LinearLayout.LayoutParams(0, -2, 1));
        header.AddView(ActionButton(T("العربية", "English"), (_, _) =>
        {
            arabic = !arabic;
            Render();
        }));
        Add(page, header, 0);
        Add(page, ActionButton(T("Read QR from image", "قراءة رمز من صورة"), (_, _) =>
            Pick(Intent.ActionOpenDocument, "image/*", OpenImage)));
        results = Column();
        Add(page, results, 0);
        var editor = Column(true);
        Add(page, editor, 16);
        Add(editor, Label(T("Create a QR code", "إنشاء رمز QR"), 20, true), 0);
        var selector = new Spinner(this);
        string[] types = arabic
            ? ["نص", "رابط", "شبكة Wi-Fi", "بريد إلكتروني", "هاتف", "رسالة SMS", "موقع جغرافي", "بطاقة اتصال"]
            : ["Text", "URL", "Wi-Fi", "Email", "Phone", "SMS", "Location", "Contact"];
        var adapter = new ArrayAdapter<string>(this, global::Android.Resource.Layout.SimpleSpinnerItem, types);
        adapter.SetDropDownViewResource(global::Android.Resource.Layout.SimpleSpinnerDropDownItem);
        selector.Adapter = adapter;
        selector.SetSelection(selected);
        selector.ContentDescription = T("Content type", "نوع المحتوى");
        Add(editor, selector, 6, Dp(52));
        inputs = Column();
        Add(editor, inputs, 0);
        generate = ActionButton(T("Generate QR", "إنشاء الرمز"), Generate, true);
        Add(editor, generate, 16);
        status = Label("");
        status.AccessibilityLiveRegion = AccessibilityLiveRegion.Polite;
        Add(editor, status);
        preview = new ImageView(this) { ContentDescription = T("QR preview", "معاينة الرمز") };
        preview.SetScaleType(ImageView.ScaleType.FitCenter);
        Add(editor, preview, 0, Dp(260));
        save = ActionButton(T("Save PNG · 1024 px", "حفظ PNG بدقة 1024 بكسل"), (_, _) =>
        {
            pending = png;
            Pick(Intent.ActionCreateDocument, "image/png", SaveImage);
        });
        Add(editor, save);
        SelectKind(selected);
        for (int i = 0; i < previous.Length; i++) fields[i].Text = previous[i];
        selector.ItemSelected += (_, e) => { if (kind != e.Position) SelectKind(e.Position); };
        if (hadPreview) Generate(this, EventArgs.Empty);
    }

    private void SelectKind(int index)
    {
        kind = index;
        inputs.RemoveAllViews();
        fields.Clear();
        string[] names = index switch
        {
            1 => [T("Website address", "عنوان الموقع")],
            2 => [T("Network name", "اسم الشبكة"), T("WPA password", "كلمة مرور WPA")],
            3 => [T("Email address", "البريد الإلكتروني"), T("Subject", "الموضوع"), T("Message", "الرسالة")],
            4 => [T("Phone number", "رقم الهاتف")],
            5 => [T("Phone number", "رقم الهاتف"), T("Message", "الرسالة")],
            6 => [T("Latitude", "خط العرض"), T("Longitude", "خط الطول")],
            7 => [T("Full name", "الاسم الكامل"), T("Phone", "الهاتف"), T("Email", "البريد الإلكتروني")],
            _ => [T("Enter text", "اكتب النص هنا")]
        };
        foreach (var name in names)
        {
            var field = new EditText(this) { Hint = name, TextSize = 16, ContentDescription = name };
            field.SetTextColor(Ink);
            field.SetHintTextColor(Color.Rgb(82, 104, 112));
            field.InputType = (index, fields.Count) switch
            {
                (2, 1) => InputTypes.ClassText | InputTypes.TextVariationPassword,
                (4 or 5, 0) or (7, 1) => InputTypes.ClassPhone,
                (1, _) => InputTypes.ClassText | InputTypes.TextVariationUri,
                (3, 0) or (7, 2) => InputTypes.ClassText | InputTypes.TextVariationEmailAddress,
                (0, _) => InputTypes.ClassText | InputTypes.TextFlagMultiLine,
                _ => InputTypes.ClassText
            };
            if (index == 0) field.SetMinLines(3);
            field.TextChanged += (_, _) => ResetPreview();
            fields.Add(field);
            Add(inputs, field, 4);
        }
        if (index == 2)
            Add(inputs, Label(T("Leave the password blank for an open network. Anyone scanning the code can read the password.",
                "اترك كلمة المرور فارغة للشبكة المفتوحة. يمكن لكل من يمسح الرمز قراءة كلمة المرور."), 14));
        ResetPreview();
    }

    private string Payload()
    {
        string F(int n) => fields[n].Text ?? "";
        IQrPayload value = kind switch
        {
            1 => new UrlPayload(F(0)),
            2 => new WifiPayload(F(0), F(1), F(1).Length == 0 ? WifiSecurity.NoPass : WifiSecurity.Wpa),
            3 => new EmailPayload(F(0), F(1), F(2)),
            4 => new PhonePayload(F(0)),
            5 => new SmsPayload(F(0), F(1)),
            6 => new GeoPayload(double.Parse(F(0), NumberStyles.Float, CultureInfo.InvariantCulture),
                                double.Parse(F(1), NumberStyles.Float, CultureInfo.InvariantCulture)),
            7 => new VCardPayload(F(0), Phone: F(1), Email: F(2)),
            _ => new TextPayload(F(0))
        };
        return value.ToContent();
    }

    private void ResetPreview()
    {
        revision++;
        png = null;
        preview.SetImageBitmap(null);
        bitmap?.Dispose();
        bitmap = null;
        preview.Visibility = save.Visibility = status.Visibility = ViewStates.Gone;
        generate.Enabled = true;
    }

    private void Message(string text)
    {
        status.Text = text;
        status.Visibility = ViewStates.Visible;
    }

    private async void Generate(object? sender, EventArgs e)
    {
        if (GetSystemService(InputMethodService) is InputMethodManager keyboard)
            keyboard.HideSoftInputFromWindow(generate.WindowToken, HideSoftInputFlags.None);
        ResetPreview();
        int request = revision;
        generate.Enabled = false;
        try
        {
            var content = Payload();
            if (string.IsNullOrWhiteSpace(content)) throw new ArgumentException();
            var bytes = await Task.Run(() => new QrPngExporter().Export(new QrOptions(content), 1024).Png);
            if (request != revision || IsDestroyed) return;
            bitmap = BitmapFactory.DecodeByteArray(bytes, 0, bytes.Length) ?? throw new InvalidDataException();
            png = bytes;
            preview.SetImageBitmap(bitmap);
            preview.Visibility = save.Visibility = ViewStates.Visible;
            scroll.Post(() => scroll.FullScroll(FocusSearchDirection.Down));
        }
        catch (Exception)
        {
            if (request == revision && !IsDestroyed)
                Message(T("Check the fields or shorten the content.", "راجع الحقول أو اختصر المحتوى."));
        }
        finally { if (request == revision && !IsDestroyed) generate.Enabled = true; }
    }

    private void Pick(string action, string mime, int code)
    {
        var intent = new Intent(action);
        intent.AddCategory(Intent.CategoryOpenable);
        intent.SetType(mime);
        if (code == SaveImage) intent.PutExtra(Intent.ExtraTitle, "qr-code.png");
        try { StartActivityForResult(intent, code); }
        catch (ActivityNotFoundException) { Message(T("File picker unavailable.", "منتقي الملفات غير متاح.")); }
    }

    protected override async void OnActivityResult(int requestCode, Result resultCode, Intent? data)
    {
        base.OnActivityResult(requestCode, resultCode, data);
        var bytes = pending;
        pending = null;
        if (resultCode != Result.Ok || data?.Data is not Uri uri) return;
        try
        {
            if (requestCode == SaveImage)
            {
                if (bytes == null) throw new InvalidDataException();
                await using var file = ContentResolver!.OpenOutputStream(uri, "wt") ?? throw new IOException();
                await file.WriteAsync(bytes);
                if (!IsDestroyed) Message(T("Saved PNG", "تم حفظ الصورة"));
            }
            else if (requestCode == OpenImage)
            {
                results.RemoveAllViews();
                var codes = await Task.Run(() => ReadImage(uri));
                if (IsDestroyed) return;
                if (codes.Count == 0) Add(results, Label(T("No QR code found.", "لم يتم العثور على رمز.")));
                foreach (var code in codes)
                {
                    var card = Column(true);
                    var text = Label(code.Text);
                    text.SetTextIsSelectable(true);
                    Add(card, text, 0);
                    Add(card, ActionButton(T("Copy", "نسخ"), (_, _) =>
                    {
                        var clipboard = (global::Android.Content.ClipboardManager)GetSystemService(ClipboardService)!;
                        clipboard.PrimaryClip = ClipData.NewPlainText("QR", code.Text);
                        Toast.MakeText(this, T("Copied", "تم النسخ"), ToastLength.Short)?.Show();
                    }));
                    Add(results, card);
                }
                scroll.ScrollTo(0, 0);
            }
        }
        catch (Exception)
        {
            if (!IsDestroyed) Message(T("Could not process this file. Try again.", "تعذرت معالجة الملف. حاول مجدداً."));
        }
    }

    private IReadOnlyList<QrReadResult> ReadImage(Uri uri)
    {
        Stream Open() => ContentResolver!.OpenInputStream(uri) ?? throw new IOException();
        var options = new BitmapFactory.Options { InJustDecodeBounds = true };
        using (var bounds = Open()) BitmapFactory.DecodeStream(bounds, null, options);
        int side = Math.Max(options.OutWidth, options.OutHeight);
        if (side <= 0) throw new InvalidDataException();
        options.InJustDecodeBounds = false;
        options.InSampleSize = 1;
        while (side / options.InSampleSize > 2048) options.InSampleSize *= 2;
        using var file = Open();
        using var image = BitmapFactory.DecodeStream(file, null, options) ?? throw new InvalidDataException();
        using var buffer = new MemoryStream();
        image.Compress(Bitmap.CompressFormat.Png!, 100, buffer);
        return new QrReader().Read(buffer.ToArray());
    }

    protected override void OnDestroy()
    {
        revision++;
        bitmap?.Dispose();
        base.OnDestroy();
    }
}
