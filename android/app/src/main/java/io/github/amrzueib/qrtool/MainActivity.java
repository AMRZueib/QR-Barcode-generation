package io.github.amrzueib.qrtool;

import android.Manifest;
import android.app.AlertDialog;
import android.content.*;
import android.content.pm.PackageManager;
import android.graphics.*;
import android.graphics.drawable.GradientDrawable;
import android.net.Uri;
import android.os.Bundle;
import android.provider.Settings;
import android.text.Editable;
import android.text.InputType;
import android.text.TextWatcher;
import android.view.*;
import android.view.inputmethod.InputMethodManager;
import android.widget.*;
import androidx.activity.result.ActivityResultLauncher;
import androidx.activity.result.contract.ActivityResultContracts.*;
import androidx.core.content.FileProvider;

import java.io.*;
import java.util.*;
import java.util.concurrent.*;

public final class MainActivity extends Screen {
    private final ExecutorService worker = Executors.newSingleThreadExecutor();
    private final List<EditText> fields = new ArrayList<>();
    private List<String> results = new ArrayList<>();
    private int kind, ink = INK, paper = WHITE, percent = 18, revision;
    private QrEngine.Logo logo;
    private byte[] png, pending;
    private ScrollView scroll;
    private LinearLayout column, editor, options, output, readings;
    private Button type, generate, customize;
    private TextView error;
    private boolean expanded;

    private final ActivityResultLauncher<Intent> network = registerForActivityResult(
            new StartActivityForResult(), result -> {
        if (android.os.Build.VERSION.SDK_INT >= 30)
            networkResult(result.getResultCode(), result.getData());
    });

    private final ActivityResultLauncher<String> permission = registerForActivityResult(new RequestPermission(),
            ok -> { if (ok) scan(); else notice(t("Allow camera access or choose an image.", "اسمح بالكاميرا أو اختر صورة.")); });
    private final ActivityResultLauncher<Intent> camera = registerForActivityResult(new StartActivityForResult(), r -> {
        if (r.getResultCode() == RESULT_OK && r.getData() != null)
            display(Collections.singletonList(r.getData().getStringExtra("text")));
        else if (r.getResultCode() != RESULT_CANCELED)
            notice(t("Camera unavailable. Choose an image.", "الكاميرا غير متاحة. اختر صورة."));
    });
    private final ActivityResultLauncher<String[]> photo = registerForActivityResult(new OpenDocument(), uri -> load(uri, false));
    private final ActivityResultLauncher<String[]> artwork = registerForActivityResult(new OpenDocument(), uri -> load(uri, true));
    private final ActivityResultLauncher<String> save = registerForActivityResult(new CreateDocument("image/png"), uri -> {
        byte[] bytes = pending;
        pending = null;
        if (uri == null) return;
        if (bytes == null) { failure(); return; }
        background(() -> {
            try (OutputStream stream = getContentResolver().openOutputStream(uri, "wt")) {
                if (stream == null) throw new IOException();
                stream.write(bytes);
            }
            return () -> notice(t("PNG saved", "تم حفظ الصورة"));
        });
    });

    @Override protected void onCreate(Bundle state) {
        super.onCreate(state);
        ar = getPreferences(0).getBoolean("ar", Locale.getDefault().getLanguage().equals("ar"));
        render();
    }

    private void notice(String text) { Toast.makeText(this, text, Toast.LENGTH_LONG).show(); }
    private void failure() { notice(t("Could not process this file. Try another.", "تعذرت معالجة الملف. جرّب ملفاً آخر.")); }

    private void background(Callable<Runnable> op) {
        worker.execute(() -> {
            try {
                Runnable done = op.call();
                runOnUiThread(() -> { if (!isDestroyed()) done.run(); });
            } catch (Exception ex) {
                runOnUiThread(() -> { if (!isDestroyed()) failure(); });
            }
        });
    }

    private void scan() {
        if (checkSelfPermission(Manifest.permission.CAMERA) != PackageManager.PERMISSION_GRANTED) {
            permission.launch(Manifest.permission.CAMERA);
            return;
        }
        camera.launch(new Intent(this, ScanActivity.class).putExtra("ar", ar));
    }

    private LinearLayout card() {
        LinearLayout card = box(false);
        card.setPadding(dp(16), dp(15), dp(16), dp(16));
        card.setBackground(surface(WHITE, 20));
        return card;
    }

    private void openAuthor() {
        try {
            startActivity(new Intent(Intent.ACTION_VIEW, Uri.parse("https://github.com/AMRZueib"))
                    .addCategory(Intent.CATEGORY_BROWSABLE));
        } catch (ActivityNotFoundException | SecurityException unavailable) {
            notice(t("Open github.com/AMRZueib in your browser", "افتح github.com/AMRZueib في المتصفح"));
        }
    }

    private void showAbout() {
        LinearLayout panel = box(false);
        panel.setLayoutDirection(ar ? View.LAYOUT_DIRECTION_RTL : View.LAYOUT_DIRECTION_LTR);
        panel.setGravity(Gravity.CENTER_HORIZONTAL);
        panel.setPadding(dp(20), dp(20), dp(20), dp(8));
        String version = getString(R.string.app_name);
        try {
            version += "  " + getPackageManager().getPackageInfo(getPackageName(), 0).versionName;
        } catch (PackageManager.NameNotFoundException ignored) { }
        TextView title = label(version, 19, INK, true);
        title.setGravity(Gravity.CENTER);
        add(panel, title, 0);
        TextView description = label(t("Offline QR generator and reader", "توليد وقراءة رموز QR دون إنترنت"), 15, SUB, false);
        description.setGravity(Gravity.CENTER);
        add(panel, description, 6);
        ImageButton author = new ImageButton(this);
        author.setImageResource(R.drawable.amr_logo);
        author.setPadding(0, 0, 0, 0);
        author.setBackground(new android.graphics.drawable.RippleDrawable(
                android.content.res.ColorStateList.valueOf(0x44ffffff), surface(0xff103536, 18), null));
        author.setContentDescription(t("Open AMRZueib on GitHub", "فتح حساب AMRZueib على GitHub"));
        author.setOnClickListener(v -> openAuthor());
        LinearLayout.LayoutParams size = new LinearLayout.LayoutParams(dp(104), dp(104));
        size.topMargin = dp(18);
        panel.addView(author, size);
        Button link = button("AMRZueib  ·  GitHub", false, v -> openAuthor());
        link.setLayoutDirection(View.LAYOUT_DIRECTION_LTR);
        add(panel, link, 10);
        TextView note = label(t("Use this program in a way that pleases Allah.", "استعمل البرنامج فيما يرضي الله."), 15, INK, false);
        note.setGravity(Gravity.CENTER);
        add(panel, note, 14);
        ScrollView body = new ScrollView(this);
        body.addView(panel);
        new AlertDialog.Builder(this).setView(body)
                .setPositiveButton(t("Close", "إغلاق"), null).show();
    }

    private void render() {
        String[] old = values();
        boolean regenerate = png != null;
        scroll = new ScrollView(this);
        scroll.setBackgroundColor(PAPER);
        scroll.setFillViewport(true);
        column = box(false);
        column.setPadding(dp(16), dp(14), dp(16), dp(26));
        scroll.addView(column);
        mount(scroll);

        LinearLayout top = box(true);
        ImageView icon = new ImageView(this);
        icon.setImageResource(R.drawable.qr_icon);
        icon.setBackground(surface(TEAL, 11));
        icon.setClipToOutline(true);
        top.addView(icon, dp(40), dp(40));
        flex(top, label(t("QR Tool", "أدوات QR"), 24, INK, true), 10);
        ImageButton about = new ImageButton(this);
        about.setImageResource(R.drawable.ic_about);
        about.setBackgroundResource(android.R.drawable.list_selector_background);
        about.setContentDescription(t("About QR Tool", "حول البرنامج"));
        about.setTooltipText(about.getContentDescription());
        about.setOnClickListener(v -> showAbout());
        top.addView(about, dp(48), dp(48));
        top.addView(button(t("العربية", "English"), false, v -> {
            ar = !ar;
            getPreferences(0).edit().putBoolean("ar", ar).apply();
            render();
        }));
        add(column, top, 0);

        LinearLayout actions = box(true);
        flex(actions, action(R.drawable.ic_scan, t("Scan QR", "مسح بالكاميرا"), true, v -> scan()), 0);
        flex(actions, action(R.drawable.ic_photo, t("Open image", "قراءة صورة"), false, v -> photo.launch(new String[]{"image/*"})), 10);
        add(column, actions, 18);
        readings = box(false);
        add(column, readings, 0);
        display(results);

        LinearLayout form = card();
        add(column, form, 16);
        add(form, label(t("Create a code", "إنشاء رمز"), 20, INK, true), 0);
        type = button("", false, v -> new AlertDialog.Builder(this)
                .setTitle(t("Content type", "نوع المحتوى")).setSingleChoiceItems(kinds(), kind, (d, index) -> {
                    if (kind != index) select(index);
                    d.dismiss();
                }).show());
        add(form, type, 12);
        editor = box(false);
        add(form, editor, 0);
        customize = button("", false, v -> {
            expanded = !expanded;
            styleOptions();
        });
        add(form, customize, 14);
        options = box(false);
        add(form, options, 0);
        styleOptions();
        error = label("", 14, 0xffa83118, false);
        error.setAccessibilityLiveRegion(View.ACCESSIBILITY_LIVE_REGION_POLITE);
        add(form, error, 10);
        generate = button(t("Generate QR code", "توليد رمز QR"), true, v -> create());
        add(form, generate, 12);
        output = box(false);
        add(column, output, 0);
        select(kind);
        for (int i = 0; i < old.length; i++) fields.get(i).setText(old[i]);
        if (regenerate) create();
    }

    private String[] kinds() {
        return ar ? new String[]{"نص", "رابط", "شبكة Wi-Fi", "بريد إلكتروني", "هاتف", "رسالة SMS", "موقع جغرافي", "بطاقة اتصال"}
                : new String[]{"Text", "URL", "Wi-Fi", "Email", "Phone", "SMS", "Location", "Contact"};
    }

    private void select(int index) {
        kind = index;
        type.setText(kinds()[index] + "  ▾");
        editor.removeAllViews();
        fields.clear();
        String phone = t("Phone number", "رقم الهاتف"), email = t("Email address", "البريد الإلكتروني");
        String message = t("Message", "الرسالة");
        String[] hints = switch (kind) {
            case 1 -> new String[]{"https://example.org"};
            case 2 -> new String[]{t("Network name", "اسم الشبكة"), t("WPA password", "كلمة مرور WPA")};
            case 3 -> new String[]{email, t("Subject", "الموضوع"), message};
            case 4 -> new String[]{phone};
            case 5 -> new String[]{phone, message};
            case 6 -> new String[]{t("Latitude", "خط العرض"), t("Longitude", "خط الطول")};
            case 7 -> new String[]{t("Full name", "الاسم الكامل"), phone, email};
            default -> new String[]{t("Type or paste text", "اكتب النص أو الصقه هنا")};
        };
        for (String hint : hints) {
            EditText input = input(hint);
            if (hint.equals(phone)) input.setInputType(InputType.TYPE_CLASS_PHONE);
            if (hint.equals(email)) input.setInputType(InputType.TYPE_CLASS_TEXT | InputType.TYPE_TEXT_VARIATION_EMAIL_ADDRESS);
            if (kind == 1) input.setInputType(InputType.TYPE_CLASS_TEXT | InputType.TYPE_TEXT_VARIATION_URI);
            if (kind == 2 && !fields.isEmpty()) input.setInputType(InputType.TYPE_CLASS_TEXT | InputType.TYPE_TEXT_VARIATION_PASSWORD);
            if (kind == 0 || hint.equals(message)) {
                input.setInputType(InputType.TYPE_CLASS_TEXT | InputType.TYPE_TEXT_FLAG_MULTI_LINE);
                input.setMinLines(3);
                input.setMaxLines(6);
                input.setGravity(Gravity.START | Gravity.TOP);
            }
            input.addTextChangedListener(new TextWatcher() {
                public void beforeTextChanged(CharSequence s, int a, int b, int c) {}
                public void onTextChanged(CharSequence s, int a, int b, int c) { invalidateCode(); }
                public void afterTextChanged(Editable s) {}
            });
            fields.add(input);
            add(editor, input, 10);
        }
        if (kind == 2) add(editor, label(t("Leave blank for an open network. Anyone scanning the code can see its password.",
                "اترك كلمة المرور فارغة للشبكة المفتوحة. يستطيع كل من يمسح الرمز قراءة كلمة المرور."), 14, SUB, false), 8);
        invalidateCode();
    }

    private EditText input(String hint) {
        EditText input = new EditText(this);
        input.setHint(hint);
        input.setContentDescription(hint);
        input.setTextColor(INK);
        input.setTextSize(16);
        input.setHintTextColor(SUB);
        input.setMinHeight(dp(50));
        input.setSingleLine();
        input.setPadding(dp(12), dp(11), dp(12), dp(11));
        GradientDrawable bg = surface(0xfff8fafb, 12);
        bg.setStroke(dp(1), 0xffd5e2df);
        input.setBackground(bg);
        return input;
    }

    private String[] values() {
        String[] values = new String[fields.size()];
        for (int i = 0; i < fields.size(); i++) values[i] = fields.get(i).getText().toString();
        return values;
    }

    private void styleOptions() {
        options.removeAllViews();
        customize.setText(t("Colors & logo", "الألوان والشعار") + (expanded ? "   −" : "   +"));
        GradientDrawable dot = surface(ink, 20);
        dot.setStroke(dp(4), paper);
        dot.setBounds(0, 0, dp(25), dp(25));
        customize.setCompoundDrawablesRelative(dot, null, null, null);
        if (!expanded) return;
        LinearLayout row = box(true);
        flex(row, colorButton(true), 0);
        flex(row, colorButton(false), 8);
        add(options, row, 10);
        if (logo == null) {
            add(options, button(t("Add center logo", "إضافة شعار في الوسط"), false,
                    v -> artwork.launch(new String[]{"image/*"})), 10);
        } else {
            LinearLayout buttons = box(true);
            ImageView thumb = new ImageView(this);
            thumb.setImageBitmap(Bitmap.createBitmap(logo.pixels(), logo.width(), logo.height(), Bitmap.Config.ARGB_8888));
            buttons.addView(thumb, dp(46), dp(46));
            flex(buttons, button(t("Change", "تغيير"), false, v -> artwork.launch(new String[]{"image/*"})), 8);
            flex(buttons, button(t("Remove", "إزالة"), false, v -> {
                logo = null;
                invalidateCode();
                styleOptions();
            }), 8);
            add(options, buttons, 12);
            String title = t("Logo size  ", "حجم الشعار  ");
            TextView size = label(title + percent + "%", 14, INK, true);
            add(options, size, 10);
            SeekBar slider = new SeekBar(this);
            slider.setMax(7);
            slider.setProgress((percent - 10) / 2);
            slider.setMinimumHeight(dp(48));
            slider.setContentDescription(title);
            slider.setOnSeekBarChangeListener(new SeekBar.OnSeekBarChangeListener() {
                public void onStartTrackingTouch(SeekBar s) {}
                public void onStopTrackingTouch(SeekBar s) {}
                public void onProgressChanged(SeekBar s, int value, boolean user) {
                    percent = 10 + value * 2;
                    size.setText(title + percent + "%");
                    invalidateCode();
                }
            });
            add(options, slider, 0);
        }
    }

    private Button colorButton(boolean foreground) {
        String name = foreground ? t("Code", "الرمز") : t("Background", "الخلفية");
        int color = foreground ? ink : paper;
        Button b = button(name, false, v -> chooseColor(foreground, name, color));
        GradientDrawable swatch = surface(color, 6);
        swatch.setStroke(dp(1), 0x44000000);
        swatch.setBounds(0, 0, dp(20), dp(20));
        b.setCompoundDrawablesRelative(swatch, null, null, null);
        return b;
    }

    private void chooseColor(boolean foreground, String name, int current) {
        LinearLayout dialog = box(false);
        dialog.setPadding(dp(20), dp(12), dp(20), dp(4));
        dialog.setLayoutDirection(ar ? View.LAYOUT_DIRECTION_RTL : View.LAYOUT_DIRECTION_LTR);
        EditText hex = input("#RRGGBB");
        hex.setTextDirection(View.TEXT_DIRECTION_LTR);
        hex.setText(String.format(Locale.ROOT, "#%06X", current & 0xffffff));
        hex.setSelectAllOnFocus(true);
        for (String[] colors : new String[][]{
                {"#000000", "#132E36", "#00685D", "#263EB0", "#682687"},
                {"#FFFFFF", "#FFEBD1", "#CDF5DE", "#DDF2FF", "#FCE2F1"}}) {
            LinearLayout row = box(true);
            for (String value : colors) {
                Button preset = button("", false, v -> hex.setText(value));
                GradientDrawable tile = surface(Color.parseColor(value), 12);
                tile.setStroke(dp(1), 0x22000000);
                preset.setBackground(tile);
                preset.setContentDescription(value);
                flex(row, preset, 4);
            }
            add(dialog, row, 6);
        }
        add(dialog, hex, 12);
        AlertDialog picker = new AlertDialog.Builder(this).setTitle(name).setView(dialog)
                .setNegativeButton(t("Cancel", "إلغاء"), null).setPositiveButton(t("Apply", "تطبيق"), null).show();
        picker.getButton(AlertDialog.BUTTON_POSITIVE).setOnClickListener(v -> {
            String value = hex.getText().toString().trim();
            if (!value.matches("#?[0-9a-fA-F]{6}")) { hex.setError("#RRGGBB"); return; }
            int color = Color.parseColor(value.startsWith("#") ? value : "#" + value);
            if (foreground) ink = color; else paper = color;
            invalidateCode();
            styleOptions();
            picker.dismiss();
        });
    }

    private void invalidateCode() {
        revision++;
        png = null;
        generate.setEnabled(true);
        error.setVisibility(View.GONE);
        output.removeAllViews();
    }

    private void problem(String message) {
        error.setText(message);
        error.setVisibility(View.VISIBLE);
        generate.setEnabled(true);
    }

    private void create() {
        invalidateCode();
        ((InputMethodManager)getSystemService(INPUT_METHOD_SERVICE)).hideSoftInputFromWindow(generate.getWindowToken(), 0);
        if (QrEngine.contrast(ink, paper) < 4.5) {
            problem(t("Choose a darker code or lighter background.", "اختر رمزاً أغمق أو خلفية أفتح."));
            return;
        }
        String content;
        try { content = Payloads.encode(kind, values()); }
        catch (IllegalArgumentException invalid) {
            problem(t("Check your input and required fields.", "تأكد من صحة المدخلات والحقول المطلوبة."));
            return;
        }
        int id = revision, fg = ink, bg = paper, requested = percent;
        QrEngine.Logo mark = logo;
        generate.setEnabled(false);
        worker.execute(() -> {
            try {
                QrEngine.Code code = QrEngine.create(content, fg, bg, mark, requested);
                Bitmap bitmap = Bitmap.createBitmap(code.pixels(), QrEngine.SIZE, QrEngine.SIZE, Bitmap.Config.ARGB_8888);
                byte[] encoded = Images.png(bitmap);
                runOnUiThread(() -> {
                    if (revision != id || isDestroyed()) return;
                    png = encoded;
                    generate.setEnabled(true);
                    showCode(bitmap, code.logoPercent());
                });
            } catch (Exception ex) {
                runOnUiThread(() -> {
                    if (revision == id && !isDestroyed())
                        problem(t("Cannot verify this code. Shorten the text or change the style.",
                                "تعذّرت قراءة الرمز. اختصر النص أو غيّر التصميم."));
                });
            }
        });
    }

    private void showCode(Bitmap bitmap, int applied) {
        LinearLayout card = card();
        add(output, card, 14);
        add(card, label(t("Verified  ·  PNG 1024 px", "تم التحقق من القراءة  ·  PNG 1024"), 15, TEAL, true), 0);
        ImageView image = new ImageView(this);
        image.setImageBitmap(bitmap);
        image.setContentDescription(t("Generated QR", "الرمز الناتج"));
        card.addView(image, -1, dp(260));
        if (logo != null && applied != percent) {
            String message = applied == 0 ? t("Logo omitted for readability.", "تم استبعاد الشعار لضمان القراءة.")
                    : t("Logo reduced to ", "تم تصغير الشعار إلى ") + applied + "%";
            add(card, label(message, 14, SUB, false), 4);
        }
        LinearLayout row = box(true);
        flex(row, action(R.drawable.ic_save, t("Save PNG", "حفظ PNG"), false, v -> {
            pending = png;
            save.launch("qr-code.png");
        }), 0);
        flex(row, action(R.drawable.ic_share, t("Share", "مشاركة"), true, v -> share(png)), 10);
        add(card, row, 10);
        scroll.post(() -> scroll.fullScroll(View.FOCUS_DOWN));
    }

    private void share(byte[] bytes) {
        background(() -> {
            File file = Images.shareFile(this, bytes);
            Uri uri = FileProvider.getUriForFile(this, getPackageName() + ".files", file);
            return () -> {
                Intent intent = new Intent(Intent.ACTION_SEND).setType("image/png")
                        .putExtra(Intent.EXTRA_STREAM, uri).addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
                intent.setClipData(ClipData.newRawUri("QR", uri));
                startActivity(Intent.createChooser(intent, t("Share QR", "مشاركة الرمز")));
            };
        });
    }

    private void load(Uri uri, boolean isLogo) {
        if (uri == null) return;
        if (!isLogo) display(Collections.emptyList());
        background(() -> {
            QrEngine.Logo image = Images.load(getContentResolver(), uri, isLogo ? 512 : 2048);
            if (isLogo) return () -> {
                logo = image;
                expanded = true;
                invalidateCode();
                styleOptions();
            };
            List<String> decoded = QrEngine.read(image.pixels(), image.width(), image.height());
            return () -> {
                if (decoded.isEmpty()) notice(t("No QR code found", "لم يُعثر على رمز QR"));
                display(decoded);
            };
        });
    }

    private void display(List<String> codes) {
        readings.removeAllViews();
        results = codes;
        if (codes.isEmpty()) return;
        LinearLayout card = card();
        LinearLayout header = box(true);
        flex(header, label(t("Results", "النتائج") + " (" + codes.size() + ")", 18, INK, true), 0);
        header.addView(button(t("Clear", "مسح"), false, v -> display(Collections.emptyList())));
        add(card, header, 0);
        for (String text : codes) {
            WifiCode wifi = WifiCode.parse(text);
            if (wifi != null) {
                showWifi(card, wifi);
                continue;
            }
            ScanResult result = ScanResult.parse(text);
            TextView value = label(result.display(), 16, INK, false);
            value.setTextIsSelectable(true);
            add(card, value, 10);
            String action = switch (result.kind()) {
                case WEB -> t("Open link", "فتح الرابط");
                case PHONE -> t("Dial number", "الاتصال بالرقم");
                case CONTACT -> t("Save contact", "حفظ جهة الاتصال");
                case MAP -> t("Open in maps", "فتح في الخرائط");
                case EMAIL -> t("Compose email", "كتابة بريد إلكتروني");
                case SMS -> t("Compose SMS", "كتابة رسالة نصية");
                case EVENT -> t("Add to calendar", "إضافة إلى التقويم");
                case TEXT -> null;
            };
            if (action != null) add(card, button(action, true, v -> {
                try {
                    startActivity(ScanActions.intent(result));
                } catch (ActivityNotFoundException | SecurityException | IllegalArgumentException unavailable) {
                    notice(t("No compatible app available. You can copy the text.",
                            "لا يوجد تطبيق مناسب. يمكنك نسخ النص."));
                }
            }), 10);
            LinearLayout row = box(true);
            flex(row, button(t("Copy", "نسخ"), false, v -> {
                ClipboardManager manager = (ClipboardManager)getSystemService(CLIPBOARD_SERVICE);
                manager.setPrimaryClip(ClipData.newPlainText("QR", text));
                notice(t("Copied", "تم النسخ"));
            }), 0);
            flex(row, button(t("Share text", "مشاركة النص"), false, v -> {
                Intent intent = new Intent(Intent.ACTION_SEND).setType("text/plain").putExtra(Intent.EXTRA_TEXT, text);
                startActivity(Intent.createChooser(intent, t("Share", "مشاركة")));
            }), 8);
            add(card, row, 10);
        }
        add(readings, card, 14);
        scroll.post(() -> scroll.scrollTo(0, 0));
    }

    private void showWifi(LinearLayout card, WifiCode wifi) {
        add(card, label(t("Wi-Fi network", "شبكة واي فاي"), 16, INK, true), 14);
        if (wifi.ssid().isEmpty()) {
            add(card, label(t("Missing network name", "اسم الشبكة مفقود"), 16, INK, false), 6);
            return;
        }
        TextView name = label(wifi.ssid(), 20, INK, true);
        name.setTextIsSelectable(true);
        add(card, name, 6);
        String security = wifi.security().equals("NOPASS") ? t("Open", "مفتوحة") : wifi.security();
        add(card, label(t("Security · ", "الحماية · ") + security +
                (wifi.hidden() ? t("  ·  Hidden", "  ·  مخفية") : ""), 16, INK, false), 6);
        if (!wifi.password().isEmpty()) {
            add(card, button(t("Show password", "إظهار كلمة المرور"), false, v -> {
                AlertDialog dialog = new AlertDialog.Builder(this)
                        .setTitle(t("Password", "كلمة المرور")).setMessage(wifi.password())
                        .setPositiveButton(android.R.string.ok, null).create();
                dialog.getWindow().addFlags(WindowManager.LayoutParams.FLAG_SECURE);
                dialog.show();
            }), 10);
        }
        boolean canAdd = android.os.Build.VERSION.SDK_INT >= 30 && wifi.supported();
        add(card, button(canAdd ? t("Add network in Android", "إضافة الشبكة عبر أندرويد")
                : t("Wi-Fi settings", "إعدادات الواي فاي"), true, v -> {
            if (android.os.Build.VERSION.SDK_INT >= 30 && canAdd) addNetwork(wifi);
            else wifiSettings();
        }), 10);
    }

    private void wifiSettings() {
        try {
            startActivity(new Intent(android.provider.Settings.ACTION_WIFI_SETTINGS));
        } catch (ActivityNotFoundException | SecurityException ex) {
            notice(t("Open Wi-Fi settings manually", "افتح إعدادات الواي فاي يدوياً"));
        }
    }

    @androidx.annotation.RequiresApi(30)
    private void addNetwork(WifiCode wifi) {
        try {
            var builder = new android.net.wifi.WifiNetworkSuggestion.Builder()
                    .setSsid(wifi.ssid()).setIsHiddenSsid(wifi.hidden());
            switch (wifi.security()) {
                case "SAE", "WPA3" -> builder.setWpa3Passphrase(wifi.password());
                case "NOPASS" -> { }
                default -> builder.setWpa2Passphrase(wifi.password());
            }
            Intent intent = new Intent(android.provider.Settings.ACTION_WIFI_ADD_NETWORKS);
            intent.putParcelableArrayListExtra(android.provider.Settings.EXTRA_WIFI_NETWORK_LIST,
                    new ArrayList<>(Collections.singletonList(builder.build())));
            network.launch(intent);
        } catch (IllegalArgumentException | IllegalStateException | ActivityNotFoundException | SecurityException ex) {
            notice(t("Add this network manually", "أضف الشبكة يدوياً"));
            wifiSettings();
        }
    }

    @androidx.annotation.RequiresApi(30)
    private void networkResult(int code, Intent data) {
        ArrayList<Integer> values = data == null ? null :
                data.getIntegerArrayListExtra(Settings.EXTRA_WIFI_NETWORK_RESULT_LIST);
        String message;
        if (code == RESULT_CANCELED) {
            message = t("Request closed without saving. If the network is already saved, select it in Wi-Fi settings.",
                    "أُغلق الطلب من دون حفظ. إذا كانت الشبكة محفوظة مسبقاً، اخترها من إعدادات الواي فاي.");
        } else if (code != RESULT_OK || values == null || values.isEmpty() || values.get(0) == null) {
            message = t("Android did not confirm the result. Check Wi-Fi settings.",
                    "لم يؤكد أندرويد نتيجة الطلب. تحقق من إعدادات الواي فاي.");
        } else {
            message = switch (values.get(0)) {
                case Settings.ADD_WIFI_RESULT_SUCCESS -> t("Network saved. Check Wi-Fi settings to confirm the connection.",
                        "تم حفظ الشبكة. تحقق من الاتصال في إعدادات الواي فاي.");
                case Settings.ADD_WIFI_RESULT_ALREADY_EXISTS -> t("Network already saved. Select it in Wi-Fi settings.",
                        "الشبكة محفوظة مسبقاً. اخترها من إعدادات الواي فاي.");
                case Settings.ADD_WIFI_RESULT_ADD_OR_UPDATE_FAILED -> t("Could not save the network. Check its name and password.",
                        "تعذّر حفظ الشبكة. تحقق من اسم الشبكة وكلمة المرور.");
                default -> t("Check the network in Wi-Fi settings.", "تحقق من الشبكة في إعدادات الواي فاي.");
            };
        }
        new AlertDialog.Builder(this).setTitle(t("Wi-Fi", "واي فاي")).setMessage(message)
                .setPositiveButton(t("Wi-Fi settings", "إعدادات الواي فاي"), (d, which) -> wifiSettings())
                .setNegativeButton(t("Close", "إغلاق"), null).show();
    }

    @Override protected void onDestroy() {
        worker.shutdownNow();
        super.onDestroy();
    }
}
