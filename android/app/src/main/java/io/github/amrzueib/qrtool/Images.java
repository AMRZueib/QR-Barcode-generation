package io.github.amrzueib.qrtool;

import android.content.*;
import android.graphics.*;
import android.net.Uri;
import androidx.exifinterface.media.ExifInterface;
import java.io.*;

final class Images {
    private Images() {}

    static QrEngine.Logo load(ContentResolver resolver, Uri uri, int limit) throws IOException {
        BitmapFactory.Options opt = new BitmapFactory.Options();
        opt.inJustDecodeBounds = true;
        try (InputStream in = resolver.openInputStream(uri)) {
            BitmapFactory.decodeStream(in, null, opt);
        }
        int side = Math.max(opt.outWidth, opt.outHeight);
        if (side <= 0 || side > 65536) throw new IOException("Invalid dimensions");
        opt.inSampleSize = 1;
        while (side / opt.inSampleSize > limit) opt.inSampleSize *= 2;
        opt.inJustDecodeBounds = false;
        Bitmap image;
        try (InputStream in = resolver.openInputStream(uri)) {
            image = BitmapFactory.decodeStream(in, null, opt);
        }
        if (image == null) throw new IOException("Cannot decode image");
        try (InputStream in = resolver.openInputStream(uri)) {
            ExifInterface info = new ExifInterface(in);
            Matrix matrix = new Matrix();
            if (info.isFlipped()) matrix.postScale(-1, 1);
            matrix.postRotate(info.getRotationDegrees());
            if (!matrix.isIdentity()) {
                Bitmap rotated = Bitmap.createBitmap(image, 0, 0, image.getWidth(), image.getHeight(), matrix, true);
                if (rotated != image) image.recycle();
                image = rotated;
            }
        } catch (IOException ignored) {
            // Some formats do not carry EXIF data.
        }
        int w = image.getWidth(), h = image.getHeight();
        int[] pixels = new int[w * h];
        image.getPixels(pixels, 0, w, 0, 0, w, h);
        image.recycle();
        return new QrEngine.Logo(pixels, w, h);
    }

    static byte[] png(Bitmap bitmap) throws IOException {
        ByteArrayOutputStream bytes = new ByteArrayOutputStream();
        if (!bitmap.compress(Bitmap.CompressFormat.PNG, 100, bytes)) throw new IOException();
        return bytes.toByteArray();
    }

    static File shareFile(Context context, byte[] bytes) throws IOException {
        File dir = new File(context.getCacheDir(), "shared");
        if (!dir.isDirectory() && !dir.mkdirs()) throw new IOException();
        File[] old = dir.listFiles();
        if (old != null) for (File f : old)
            if (System.currentTimeMillis() - f.lastModified() > 3600000L) f.delete();
        File file = File.createTempFile("QR-", ".png", dir);
        try (FileOutputStream stream = new FileOutputStream(file)) {
            stream.write(bytes);
        }
        return file;
    }
}
