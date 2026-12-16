package io.github.amrzueib.qrtool;

import com.google.zxing.*;
import com.google.zxing.common.HybridBinarizer;
import com.google.zxing.multi.qrcode.QRCodeMultiReader;
import com.google.zxing.qrcode.QRCodeReader;
import com.google.zxing.qrcode.decoder.ErrorCorrectionLevel;

import java.util.*;

final class QrEngine {
    static final int SIZE = 1024;
    record Logo(int[] pixels, int width, int height) {}
    record Code(int[] pixels, int logoPercent) {}

    static Code create(String text, int ink, int paper, Logo logo, int percent) throws WriterException {
        if (contrast(ink, paper) < 4.5) throw new IllegalArgumentException("contrast");
        var hints = new EnumMap<EncodeHintType, Object>(EncodeHintType.class);
        hints.put(EncodeHintType.CHARACTER_SET, "UTF-8");
        hints.put(EncodeHintType.ERROR_CORRECTION, logo == null ? ErrorCorrectionLevel.M : ErrorCorrectionLevel.H);
        hints.put(EncodeHintType.MARGIN, 4);
        var matrix = new com.google.zxing.qrcode.QRCodeWriter().encode(text, BarcodeFormat.QR_CODE, SIZE, SIZE, hints);
        int[] base = new int[SIZE * SIZE];
        for (int y = 0; y < SIZE; y++)
            for (int x = 0; x < SIZE; x++)
                base[y * SIZE + x] = matrix.get(x, y) ? ink : paper;

        if (logo != null) {
            for (int p = Math.min(24, percent); p >= 10; p -= 2) {
                int[] candidate = base.clone();
                stamp(candidate, logo, p, paper);
                if (text.equals(single(new RGBLuminanceSource(SIZE, SIZE, candidate))))
                    return new Code(candidate, p);
            }
        }
        if (!text.equals(single(new RGBLuminanceSource(SIZE, SIZE, base)))) throw new WriterException();
        return new Code(base, 0);
    }

    private static void stamp(int[] pixels, Logo logo, int percent, int background) {
        int side = SIZE * percent / 100;
        int left = (SIZE - side) / 2;
        int radius = side / 7;
        for (int y = 0; y < side; y++) {
            for (int x = 0; x < side; x++) {
                int dx = Math.max(0, radius - Math.min(x, side - 1 - x));
                int dy = Math.max(0, radius - Math.min(y, side - 1 - y));
                if (dx * dx + dy * dy <= radius * radius)
                    pixels[(left + y) * SIZE + left + x] = background;
            }
        }
        double scale = side * .84 / Math.max(logo.width, logo.height);
        int w = Math.max(1, (int)(logo.width * scale)), h = Math.max(1, (int)(logo.height * scale));
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++) {
                int color = logo.pixels[(y * logo.height / h) * logo.width + x * logo.width / w];
                int alpha = color >>> 24;
                int result = 0xff000000;
                for (int shift = 0; shift <= 16; shift += 8) {
                    int c = ((color >>> shift & 255) * alpha + (background >>> shift & 255) * (255 - alpha)) / 255;
                    result |= c << shift;
                }
                pixels[((SIZE - h) / 2 + y) * SIZE + (SIZE - w) / 2 + x] = result;
            }
    }

    static double contrast(int ink, int paper) {
        return (luminance(paper) + .05) / (luminance(ink) + .05);
    }

    private static double luminance(int color) {
        return .2126 * channel(color >> 16) + .7152 * channel(color >> 8) + .0722 * channel(color);
    }

    private static double channel(int value) {
        double v = (value & 255) / 255.0;
        return v <= .04045 ? v / 12.92 : Math.pow((v + .055) / 1.055, 2.4);
    }

    static String single(LuminanceSource source) {
        try {
            return new QRCodeReader().decode(new BinaryBitmap(new HybridBinarizer(source))).getText();
        } catch (ReaderException ignored) {
            return null;
        }
    }

    static List<String> read(int[] pixels, int width, int height) {
        var source = new RGBLuminanceSource(width, height, pixels);
        var codes = new LinkedHashSet<String>();
        for (LuminanceSource layer : new LuminanceSource[]{source, source.invert()}) {
            try {
                var bitmap = new BinaryBitmap(new HybridBinarizer(layer));
                for (Result result : new QRCodeMultiReader().decodeMultiple(bitmap,
                        Collections.singletonMap(DecodeHintType.TRY_HARDER, true))) codes.add(result.getText());
            } catch (NotFoundException ignored) {
                String text = single(layer);
                if (text != null) codes.add(text);
            }
            if (!codes.isEmpty()) break;
        }
        return new ArrayList<>(codes);
    }
}
