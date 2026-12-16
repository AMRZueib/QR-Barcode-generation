package io.github.amrzueib.qrtool;

import android.content.Intent;
import android.net.Uri;
import android.provider.CalendarContract;
import android.provider.ContactsContract;
import android.provider.ContactsContract.Intents.Insert;
import com.google.zxing.client.result.*;

final class ScanActions {
    private ScanActions() {}

    static Intent intent(ScanResult r) {
        switch (r.kind()) {
            case PHONE: return new Intent(Intent.ACTION_DIAL, Uri.fromParts("tel", r.display(), null));
            case WEB: return new Intent(Intent.ACTION_VIEW, Uri.parse(r.display())).addCategory(Intent.CATEGORY_BROWSABLE);
            case MAP:
                GeoParsedResult geo = (GeoParsedResult) r.parsed();
                return new Intent(Intent.ACTION_VIEW, Uri.parse(geo.getGeoURI()));
            case SMS:
                SMSParsedResult sms = (SMSParsedResult) r.parsed();
                return new Intent(Intent.ACTION_SENDTO, Uri.fromParts("smsto", sms.getNumbers()[0], null))
                        .putExtra("sms_body", sms.getBody());
            case EMAIL:
                EmailAddressParsedResult mail = (EmailAddressParsedResult) r.parsed();
                String address = "mailto:" + Uri.encode(mail.getTos()[0], "@");
                String query = "?subject=" + Uri.encode(orEmpty(mail.getSubject())) + "&body=" + Uri.encode(orEmpty(mail.getBody()));
                return new Intent(Intent.ACTION_SENDTO, Uri.parse(address + query))
                        .putExtra(Intent.EXTRA_EMAIL, mail.getTos()).putExtra(Intent.EXTRA_SUBJECT, mail.getSubject())
                        .putExtra(Intent.EXTRA_TEXT, mail.getBody());
            case CONTACT:
                AddressBookParsedResult c = (AddressBookParsedResult) r.parsed();
                Intent contact = new Intent(Intent.ACTION_INSERT).setType(ContactsContract.Contacts.CONTENT_TYPE)
                        .putExtra(Insert.NAME, first(c.getNames())).putExtra(Insert.COMPANY, c.getOrg())
                        .putExtra(Insert.JOB_TITLE, c.getTitle()).putExtra(Insert.POSTAL, first(c.getAddresses()))
                        .putExtra(Insert.NOTES, c.getNote());
                fill(contact, c.getPhoneNumbers(), Insert.PHONE, Insert.SECONDARY_PHONE, Insert.TERTIARY_PHONE);
                fill(contact, c.getEmails(), Insert.EMAIL, Insert.SECONDARY_EMAIL, Insert.TERTIARY_EMAIL);
                return contact;
            case EVENT:
                CalendarParsedResult event = (CalendarParsedResult) r.parsed();
                Intent calendar = new Intent(Intent.ACTION_INSERT, CalendarContract.Events.CONTENT_URI)
                        .putExtra(CalendarContract.Events.TITLE, event.getSummary())
                        .putExtra(CalendarContract.Events.EVENT_LOCATION, event.getLocation())
                        .putExtra(CalendarContract.Events.DESCRIPTION, event.getDescription())
                        .putExtra(CalendarContract.EXTRA_EVENT_ALL_DAY, event.isStartAllDay())
                        .putExtra(CalendarContract.EXTRA_EVENT_BEGIN_TIME, event.getStartTimestamp());
                if (event.getEndTimestamp() >= event.getStartTimestamp())
                    calendar.putExtra(CalendarContract.EXTRA_EVENT_END_TIME, event.getEndTimestamp());
                return calendar;
            default: throw new IllegalArgumentException();
        }
    }

    private static String orEmpty(String value) { return value == null ? "" : value; }
    private static String first(String[] values) { return values == null || values.length == 0 ? null : values[0]; }
    private static void fill(Intent intent, String[] values, String... keys) {
        if (values != null) for (int i = 0; i < Math.min(values.length, keys.length); i++)
            intent.putExtra(keys[i], values[i]);
    }
}
