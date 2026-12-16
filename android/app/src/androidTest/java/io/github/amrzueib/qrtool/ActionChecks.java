package io.github.amrzueib.qrtool;

import android.app.*;
import android.content.Intent;
import android.os.Bundle;
import android.provider.ContactsContract.Intents.Insert;
import android.view.*;
import android.widget.Button;
import java.util.List;

/** Standalone device smoke test. Intercept all outgoing activities before dispatch. */
public final class ActionChecks extends Instrumentation {
    private Intent sent;
    private MainActivity activity;
    private String passed = "";
    private static final String PHONE = "+12025550123";
    private static final String MAIL = "qr@example.org";

    @Override public void onCreate(Bundle args) { start(); }

    @Override public void onStart() {
        Bundle report = new Bundle();
        try {
            activity = (MainActivity) startActivitySync(new Intent(getTargetContext(), MainActivity.class)
                    .addFlags(Intent.FLAG_ACTIVITY_NEW_TASK));
            addMonitor(new ActivityMonitor() {
                @Override public ActivityResult onStartActivity(Intent intent) {
                    sent = intent;
                    return new ActivityResult(Activity.RESULT_CANCELED, null);
                }
            });
            verify(Payloads.encode(1, "example.org"), "Open link", "فتح الرابط", Intent.ACTION_VIEW);
            check("https://example.org".equals(sent.getDataString()));
            verify(PHONE, "Dial number", "الاتصال بالرقم", Intent.ACTION_DIAL);
            check(PHONE.equals(sent.getData().getSchemeSpecificPart()));
            verify(Payloads.encode(7, "Demo", PHONE, MAIL), "Save contact", "حفظ جهة الاتصال", Intent.ACTION_INSERT);
            check(android.provider.ContactsContract.Contacts.CONTENT_TYPE.equals(sent.getType())
                    && "Demo".equals(sent.getStringExtra(Insert.NAME)) && PHONE.equals(sent.getStringExtra(Insert.PHONE))
                    && MAIL.equals(sent.getStringExtra(Insert.EMAIL)));
            verify(Payloads.encode(5, PHONE, "مرحبا"), "Compose SMS", "كتابة رسالة نصية", Intent.ACTION_SENDTO);
            check("مرحبا".equals(sent.getStringExtra("sms_body")) && PHONE.equals(sent.getData().getSchemeSpecificPart()));
            verify(Payloads.encode(3, MAIL, "Hello", "A + B"), "Compose email", "كتابة بريد إلكتروني", Intent.ACTION_SENDTO);
            check("A + B".equals(sent.getStringExtra(Intent.EXTRA_TEXT)) && MAIL.equals(sent.getStringArrayExtra(Intent.EXTRA_EMAIL)[0]));
            verify("geo:30,-100", "Open in maps", "فتح في الخرائط", Intent.ACTION_VIEW);
            check("geo".equals(sent.getScheme()));
            verify("BEGIN:VEVENT\nDTSTART:20271215T110000Z\nSUMMARY:Demo\nEND:VEVENT", "Add to calendar", "إضافة إلى التقويم", Intent.ACTION_INSERT);
            check("Demo".equals(sent.getStringExtra(android.provider.CalendarContract.Events.TITLE)));
            verify("WIFI:S:QRTool-Demo-98641;T:WPA;P:TestOnly98641;H:false;;", "Add network in Android",
                    "إضافة الشبكة عبر أندرويد", android.provider.Settings.ACTION_WIFI_ADD_NETWORKS);
            report.putString("passed", passed);
            finish(Activity.RESULT_OK, report);
        } catch (Throwable error) {
            report.putString("failedAfter", passed);
            report.putString("failure", android.util.Log.getStackTraceString(error));
            finish(Activity.RESULT_CANCELED, report);
        }
    }

    private void verify(String raw, String en, String ar, String action) throws Exception {
        int[] pixels = QrEngine.create(raw, 0xff132e36, 0xffffffff, null, 18).pixels();
        List<String> decoded = QrEngine.read(pixels, 1024, 1024);
        check(decoded.size() == 1 && raw.equals(decoded.get(0)));
        var display = MainActivity.class.getDeclaredMethod("display", List.class);
        display.setAccessible(true);
        sent = null;
        runOnMainSync(() -> {
            try {
                display.invoke(activity, decoded);
                click(activity.getWindow().getDecorView(), en, ar);
            } catch (ReflectiveOperationException error) { throw new AssertionError(error); }
        });
        check(sent != null && action.equals(sent.getAction()));
        passed += en + " / ";
    }

    private boolean click(View v, String en, String ar) {
        if (v instanceof Button b && (en.contentEquals(b.getText()) || ar.contentEquals(b.getText()))) return b.performClick();
        if (v instanceof ViewGroup g)
            for (int i = 0; i < g.getChildCount(); i++) if (click(g.getChildAt(i), en, ar)) return true;
        return false;
    }

    private void check(boolean ok) { if (!ok) throw new AssertionError("Device check failed"); }
}
