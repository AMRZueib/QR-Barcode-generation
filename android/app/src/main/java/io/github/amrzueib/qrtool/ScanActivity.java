package io.github.amrzueib.qrtool;

import android.content.Intent;
import android.graphics.*;
import android.os.*;
import android.view.*;
import android.widget.*;
import androidx.camera.core.*;
import androidx.camera.view.*;
import com.google.zxing.PlanarYUVLuminanceSource;

import java.nio.ByteBuffer;
import java.util.concurrent.*;
import java.util.concurrent.atomic.AtomicBoolean;

public final class ScanActivity extends Screen {
    private final ExecutorService worker = Executors.newSingleThreadExecutor();
    private final AtomicBoolean finished = new AtomicBoolean();
    private LifecycleCameraController camera;
    private long lastFrame;
    private byte[] luma;
    private boolean torch;

    @Override protected void onCreate(Bundle state) {
        super.onCreate(state);
        ar = getIntent().getBooleanExtra("ar", false);
        FrameLayout screen = new FrameLayout(this);
        screen.setBackgroundColor(Color.BLACK);
        PreviewView view = new PreviewView(this);
        view.setImplementationMode(PreviewView.ImplementationMode.COMPATIBLE);
        screen.addView(view);
        screen.addView(new View(this) {
            final Paint paint = new Paint(Paint.ANTI_ALIAS_FLAG);
            final Path hole = new Path();
            @Override protected void onDraw(Canvas canvas) {
                float side = Math.min(getWidth() * .78f, getHeight() * .62f);
                float left = (getWidth() - side) / 2, top = (getHeight() - side) / 2;
                hole.rewind();
                hole.addRoundRect(left, top, left + side, top + side, dp(20), dp(20), Path.Direction.CW);
                canvas.save();
                canvas.clipOutPath(hole);
                canvas.drawColor(0x77000000);
                canvas.restore();
                paint.setColor(0xff67edbe);
                paint.setStyle(Paint.Style.STROKE);
                paint.setStrokeWidth(dp(3));
                canvas.drawPath(hole, paint);
            }
        });
        TextView hint = label(t("Point at a QR code", "وجّه الكاميرا إلى رمز QR"), 19, WHITE, true);
        hint.setGravity(Gravity.CENTER);
        hint.setPadding(0, dp(22), 0, dp(8));
        screen.addView(hint, new FrameLayout.LayoutParams(-1, -2, Gravity.TOP));
        LinearLayout controls = box(true);
        controls.setPadding(dp(20), 0, dp(20), dp(18));
        flex(controls, button(t("Close", "إغلاق"), false, v -> finish()), 0);
        Button flash = button(t("Flash on", "تشغيل الفلاش"), true, v -> {
            camera.enableTorch(torch = !torch);
            ((Button) v).setText(torch ? t("Flash off", "إطفاء الفلاش") : t("Flash on", "تشغيل الفلاش"));
        });
        flash.setVisibility(View.GONE);
        flex(controls, flash, 12);
        screen.addView(controls, new FrameLayout.LayoutParams(-1, -2, Gravity.BOTTOM));
        mount(screen);
        try {
            camera = new LifecycleCameraController(this);
            camera.setEnabledUseCases(CameraController.IMAGE_ANALYSIS);
            camera.setImageAnalysisBackpressureStrategy(ImageAnalysis.STRATEGY_KEEP_ONLY_LATEST);
            camera.setImageAnalysisAnalyzer(worker, this::analyze);
            camera.getInitializationFuture().addListener(() -> {
                if (isDestroyed() || isFinishing()) return;
                try {
                    camera.getInitializationFuture().get();
                    if (!camera.hasCamera(CameraSelector.DEFAULT_BACK_CAMERA))
                        camera.setCameraSelector(CameraSelector.DEFAULT_FRONT_CAMERA);
                    view.setController(camera);
                    camera.bindToLifecycle(this);
                    if (camera.getCameraInfo() != null && camera.getCameraInfo().hasFlashUnit())
                        flash.setVisibility(View.VISIBLE);
                } catch (Exception unavailable) { fail(); }
            }, androidx.core.content.ContextCompat.getMainExecutor(this));
        } catch (RuntimeException unavailable) { fail(); }
    }

    private void fail() {
        setResult(RESULT_FIRST_USER);
        finish();
    }

    private void analyze(ImageProxy frame) {
        try {
            long now = SystemClock.elapsedRealtime();
            if (finished.get() || now - lastFrame < 220) return;
            lastFrame = now;
            int w = frame.getWidth(), h = frame.getHeight();
            ImageProxy.PlaneProxy plane = frame.getPlanes()[0];
            ByteBuffer buffer = plane.getBuffer().duplicate();
            int start = buffer.position();
            if (luma == null || luma.length != w * h) luma = new byte[w * h];
            for (int y = 0; y < h; y++) {
                buffer.position(start + y * plane.getRowStride());
                buffer.get(luma, y * w, w);
            }
            var source = new PlanarYUVLuminanceSource(luma, w, h, 0, 0, w, h, false);
            String text = QrEngine.single(source);
            if (text != null && finished.compareAndSet(false, true)) {
                runOnUiThread(() -> {
                    if (isFinishing() || isDestroyed()) return;
                    setResult(RESULT_OK, new Intent().putExtra("text", text));
                    finish();
                });
            }
        } finally { frame.close(); }
    }

    @Override protected void onDestroy() {
        finished.set(true);
        if (camera != null) {
            camera.clearImageAnalysisAnalyzer();
            camera.unbind();
        }
        worker.shutdown();
        super.onDestroy();
    }
}
