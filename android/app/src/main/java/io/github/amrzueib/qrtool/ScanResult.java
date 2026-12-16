package io.github.amrzueib.qrtool;

import com.google.zxing.BarcodeFormat;
import com.google.zxing.Result;
import com.google.zxing.client.result.*;
import java.net.URI;
import java.util.Locale;

record ScanResult(Kind kind, String display, ParsedResult parsed) {
    enum Kind { TEXT, WEB, PHONE, SMS, EMAIL, MAP, CONTACT, EVENT }

    static ScanResult parse(String raw) {
        String s = raw.trim();
        ScanResult plain = new ScanResult(Kind.TEXT, raw, null);
        try {
            boolean telephone = s.regionMatches(true, 0, "tel:", 0, 4);
            String number = telephone ? s.substring(4).trim() : s;
            if (number.matches("\\+?[0-9() .-]+") && (telephone ||
                    (!number.matches("[0-9]{4}-[0-9]{1,2}-[0-9]{1,2}") &&
                     !number.matches("[0-9]+(?:\\.[0-9]+)+")))) {
                String digits = number.replaceAll("[() .-]", "");
                if (digits.matches(telephone ? "\\+?[0-9]{3,20}" : "\\+?[0-9]{3,15}"))
                    return new ScanResult(Kind.PHONE, digits, null);
            }
            ParsedResult p = ResultParser.parseResult(new Result(s, null, null, BarcodeFormat.QR_CODE));
            if (p instanceof AddressBookParsedResult) return new ScanResult(Kind.CONTACT, p.getDisplayResult(), p);
            if (p instanceof CalendarParsedResult) return new ScanResult(Kind.EVENT, p.getDisplayResult(), p);
            if (p instanceof GeoParsedResult) return new ScanResult(Kind.MAP, p.getDisplayResult(), p);
            if (p instanceof SMSParsedResult sms && sms.getNumbers().length == 1 &&
                    sms.getNumbers()[0].matches("\\+?[0-9() -]{3,30}"))
                return new ScanResult(Kind.SMS, p.getDisplayResult(), p);
            if (p instanceof EmailAddressParsedResult email && email.getTos() != null &&
                    email.getTos().length == 1 && email.getTos()[0].matches("[^@\\s?,;#&]+@[^@\\s?,;#&]+\\.[^@\\s?,;#&]+")
                    && email.getCCs() == null && email.getBCCs() == null)
                return new ScanResult(Kind.EMAIL, p.getDisplayResult(), p);
            if (p instanceof URIParsedResult || s.matches("(?i)[a-z0-9.-]+\\.[a-z]{2,63}(/\\S*)?")) {
                String url = s.contains("://") ? s : "https://" + s;
                URI uri = URI.create(url);
                String scheme = uri.getScheme().toLowerCase(Locale.ROOT);
                if ((scheme.equals("https") || scheme.equals("http")) && uri.getHost() != null
                        && uri.getUserInfo() == null && uri.getPort() <= 65535
                        && (s.contains("://") || uri.getHost().contains(".")))
                    return new ScanResult(Kind.WEB, scheme + url.substring(url.indexOf(':')), p);
            }
        } catch (RuntimeException malformed) {
            // Malformed codes remain available as plain text.
        }
        return plain;
    }
}
