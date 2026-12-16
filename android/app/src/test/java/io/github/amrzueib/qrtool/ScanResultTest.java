package io.github.amrzueib.qrtool;

import org.junit.Test;
import static org.junit.Assert.*;
import static io.github.amrzueib.qrtool.ScanResult.Kind.*;

public class ScanResultTest {
    @Test public void actionsForGeneratedCodes() {
        assertEquals(WEB, ScanResult.parse(Payloads.encode(1, "example.org")).kind());
        assertEquals(PHONE, ScanResult.parse(Payloads.encode(4, "+123456")).kind());
        assertEquals(SMS, ScanResult.parse(Payloads.encode(5, "+123456", "مرحبا")).kind());
        assertEquals(EMAIL, ScanResult.parse(Payloads.encode(3, "a@example.org", "Hi", "A + B")).kind());
        assertEquals(MAP, ScanResult.parse(Payloads.encode(6, "30", "-100")).kind());
        assertEquals(CONTACT, ScanResult.parse(Payloads.encode(7, "أحمد", "+123456", "a@example.org")).kind());
    }
    @Test public void commonVariants() {
        assertEquals(TEXT, ScanResult.parse("2026-12-16").kind());
        assertEquals(TEXT, ScanResult.parse("19.99").kind());
        assertNotEquals(PHONE, ScanResult.parse("192.168.1.1").kind());
        assertEquals(PHONE, ScanResult.parse(Payloads.encode(4, "1234567890123456")).kind());
        assertEquals("+12025550123", ScanResult.parse("+1 (202) 555-0123").display());
        assertEquals(EMAIL, ScanResult.parse("a@example.org").kind());
        assertEquals(WEB, ScanResult.parse("example.org").kind());
        assertEquals(SMS, ScanResult.parse("sms:+12025550123?body=Hi").kind());
        assertEquals(CONTACT, ScanResult.parse("MECARD:N:Sam;TEL:123456;;").kind());
        assertEquals(EVENT, ScanResult.parse("BEGIN:VEVENT\nDTSTART:20271215T110000Z\nSUMMARY:Test\nEND:VEVENT").kind());
    }
    @Test public void untrustedIntentsStayPlain() {
        for (String s : new String[]{"Hello", "javascript:alert(1)", "intent://example.org", "file:///tmp/a",
                "https://foo@example.org", "tel:*123#", "tel:123;456", "geo:130,100", "content://example.org"})
            assertEquals(s, TEXT, ScanResult.parse(s).kind());
    }
}
