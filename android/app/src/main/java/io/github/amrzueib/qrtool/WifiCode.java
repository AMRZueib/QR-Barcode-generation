package io.github.amrzueib.qrtool;

import java.util.*;

record WifiCode(String ssid, String security, String password, boolean hidden) {
    static WifiCode parse(String text) {
        text = text.trim();
        if (text.startsWith("\uFEFF")) text = text.substring(1).trim();
        if (!text.regionMatches(true, 0, "WIFI:", 0, 5)) return null;
        Map<String,String> fields = new HashMap<>();
        StringBuilder field = new StringBuilder();
        for (int i = 5; i <= text.length(); i++) {
            char c = i == text.length() ? ';' : text.charAt(i);
            if (c == '\\' && i + 1 < text.length()) field.append(text.charAt(++i));
            else if (c != ';') field.append(c);
            else {
                int colon = field.indexOf(":");
                if (colon > 0) fields.put(field.substring(0, colon).toUpperCase(Locale.ROOT), field.substring(colon + 1));
                field.setLength(0);
            }
        }
        String name = fields.getOrDefault("S", "");
        String pass = fields.getOrDefault("P", "");
        String type = fields.getOrDefault("T", pass.isEmpty() ? "nopass" : "WPA");
        return new WifiCode(name, type.toUpperCase(Locale.ROOT), pass, Boolean.parseBoolean(fields.get("H")));
    }

    boolean supported() {
        if (ssid.isEmpty()) return false;
        return switch (security) {
            case "NOPASS" -> password.isEmpty();
            case "WPA", "WPA2", "WPA/WPA2", "WPA3", "SAE" -> !password.isEmpty();
            default -> false;
        };
    }
}
