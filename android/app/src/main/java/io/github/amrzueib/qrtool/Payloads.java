package io.github.amrzueib.qrtool;

import java.net.URI;
import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.util.Locale;

final class Payloads {
    private Payloads() {}

    static String encode(int kind, String... fields) {
        String first = fields[0].trim();
        if (first.isEmpty()) throw new IllegalArgumentException();
        switch (kind) {
            case 0: return fields[0];
            case 1:
                String url = first.contains("://") ? first : "https://" + first;
                URI uri = URI.create(url);
                if (!("http".equalsIgnoreCase(uri.getScheme()) || "https".equalsIgnoreCase(uri.getScheme()))
                        || uri.getHost() == null || uri.getUserInfo() != null) throw new IllegalArgumentException();
                return url;
            case 2:
                String security = fields[1].isEmpty() ? "nopass" : "WPA";
                return "WIFI:T:" + security + ";S:" + wifi(fields[0]) + ";P:" + wifi(fields[1]) + ";H:false;;";
            case 3:
                return "mailto:" + email(first) + "?subject=" + escape(fields[1]) + "&body=" + escape(fields[2]);
            case 4: return "tel:" + phone(first);
            case 5: return "SMSTO:" + phone(first) + ":" + fields[1];
            case 6:
                return "geo:" + coordinate(first, 90) + "," + coordinate(fields[1], 180);
            case 7:
                return "BEGIN:VCARD\r\nVERSION:3.0\r\nN:;" + card(first) + ";;;\r\nFN:" + card(first)
                        + (fields[1].trim().isEmpty() ? "" : "\r\nTEL:" + phone(fields[1]))
                        + (fields[2].trim().isEmpty() ? "" : "\r\nEMAIL:" + card(email(fields[2].trim())))
                        + "\r\nEND:VCARD";
            default: throw new IllegalArgumentException();
        }
    }

    private static String wifi(String s) {
        return s.replace("\\", "\\\\").replace(";", "\\;").replace(",", "\\,")
                .replace(":", "\\:").replace("\"", "\\\"");
    }

    private static String card(String s) {
        return s.replace("\\", "\\\\").replace(",", "\\,").replace(";", "\\;")
                .replace("\r", "").replace("\n", "\\n");
    }

    private static String phone(String s) {
        String value = s.replaceAll("[\\s()-]", "");
        if (!value.matches("\\+?[0-9]{3,20}")) throw new IllegalArgumentException();
        return value;
    }

    private static String email(String s) {
        if (!s.matches("[^@\\s?#&]+@[^@\\s?#&]+\\.[^@\\s?#&]+")) throw new IllegalArgumentException();
        return s;
    }

    private static String escape(String s) {
        try {
            return URLEncoder.encode(s, StandardCharsets.UTF_8.name()).replace("+", "%20");
        } catch (java.io.UnsupportedEncodingException impossible) {
            throw new AssertionError(impossible);
        }
    }

    private static String coordinate(String s, int limit) {
        String normalized = s.trim().replace(',', '.').replace('٫', '.');
        if (!normalized.matches("[+-]?[0-9]{1,3}(\\.[0-9]+)?")) throw new IllegalArgumentException();
        double value = Double.parseDouble(normalized);
        if (Math.abs(value) > limit) throw new IllegalArgumentException();
        return String.format(Locale.ROOT, "%.7f", value).replaceFirst("\\.?0+$", "");
    }
}
