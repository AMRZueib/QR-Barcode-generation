package io.github.amrzueib.qrtool;

import com.google.zxing.RGBLuminanceSource;
import org.junit.Test;
import java.util.Arrays;
import static org.junit.Assert.*;

public class QrEngineTest {
    @Test public void allKindsRoundTrip() throws Exception {
        String[][] input = {
            {"مرحبا 🌍"}, {"example.org"}, {"shop:guest", "p;ass"},
            {"hello@example.com", "مرحبا", "A + B"}, {"+963 12345"},
            {"+963 12345", "موعد"}, {"30.00", "-100.00"}, {"نورا", "+123456", ""}
        };
        for (int i = 0; i < input.length; i++) {
            String text = Payloads.encode(i, input[i]);
            var code = QrEngine.create(text, 0xff132e36, 0xffffffff, null, 18);
            assertEquals(text, QrEngine.read(code.pixels(), 1024, 1024).get(0));
        }
    }

    @Test public void structuredText() {
        assertEquals("https://example.org", Payloads.encode(1, "example.org"));
        assertEquals("WIFI:T:WPA;S:shop\\:guest;P:p\\;ass;H:false;;", Payloads.encode(2, "shop:guest", "p;ass"));
        assertEquals("WIFI:T:nopass;S:public;P:;H:false;;", Payloads.encode(2, "public", ""));
        assertEquals("mailto:a@b.io?subject=A%20%2B%20B&body=%26", Payloads.encode(3, "a@b.io", "A + B", "&"));
        assertEquals("geo:30,-100", Payloads.encode(6, "30.00", "-100.00"));
        assertTrue(Payloads.encode(7, "أحمد,علي", "", "").contains("FN:أحمد\\,علي\r\n"));
    }

    @Test public void invalidDataIsRejected() {
        assertThrows(IllegalArgumentException.class, () -> Payloads.encode(0, "   "));
        assertThrows(IllegalArgumentException.class, () -> Payloads.encode(1, "ftp://example.org"));
        assertThrows(IllegalArgumentException.class, () -> Payloads.encode(6, "91", "0"));
        assertThrows(IllegalArgumentException.class, () -> Payloads.encode(6, "0", "NaN"));
        assertThrows(IllegalArgumentException.class, () -> Payloads.encode(4, "abc"));
        assertThrows(IllegalArgumentException.class, () -> Payloads.encode(3, "a@b.io?cc=x", "", ""));
    }

    @Test public void stylesAreReadable() throws Exception {
        int[] pixels = new int[150 * 90];
        Arrays.fill(pixels, 0xffff7000);
        for (int size : new int[]{10,18,24}) {
            var result = QrEngine.create("مرحبا", 0xff00685d, 0xffddf2ff,
                    new QrEngine.Logo(pixels, 150, 90), size);
            assertTrue(result.logoPercent() <= size);
            if (size == 10) assertTrue(result.logoPercent() > 0);
            assertEquals("مرحبا", QrEngine.single(new RGBLuminanceSource(1024, 1024, result.pixels())));
        }
        assertThrows(IllegalArgumentException.class, () -> QrEngine.create("abc", -1, -1, null, 10));
    }

    @Test public void emptyImageAndMultipleCodes() throws Exception {
        int[] canvas = new int[2048 * 1024];
        assertTrue(QrEngine.read(canvas, 2048, 1024).isEmpty());
        for (int i = 0; i < 2; i++) {
            int[] pixels = QrEngine.create("test" + i, 0xff000000, -1, null, 10).pixels();
            for (int y = 0; y < 1024; y++) System.arraycopy(pixels, y * 1024, canvas, y * 2048 + i * 1024, 1024);
        }
        assertEquals(2, QrEngine.read(canvas, 2048, 1024).size());
    }
}
