package io.github.amrzueib.qrtool;

import org.junit.Test;
import static org.junit.Assert.*;

public class WifiCodeTest {
    @Test public void readsSamsungOrder() {
        WifiCode w = WifiCode.parse("WIFI:S:Demo;T:WPA;P:TestOnly98641;H:false;;");
        assertEquals("Demo", w.ssid());
        assertEquals("TestOnly98641", w.password());
        assertTrue(w.supported());
        assertFalse(w.hidden());
    }
    @Test public void escapedAndHidden() {
        WifiCode w = WifiCode.parse("WIFI:T:SAE;S:بيت\\;1;P:a\\:b\\\\c;H:true;;");
        assertEquals("بيت;1", w.ssid());
        assertEquals("a:b\\c", w.password());
        assertTrue(w.hidden());
    }
    @Test public void distinguishesNetworkTypes() {
        assertEquals("Demo", WifiCode.parse(" \uFEFF WIFI:S:Demo;P:private;;\n").ssid());
        assertNull(WifiCode.parse("hello"));
        assertTrue(WifiCode.parse("WIFI:S:Free;T:nopass;;").supported());
        assertFalse(WifiCode.parse("WIFI:S:Demo;T:WEP;P:12345;;").supported());
        assertFalse(WifiCode.parse("WIFI:P:secret;;").supported());
    }
}
