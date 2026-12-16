package io.github.amrzueib.qrtool;

import android.content.res.ColorStateList;
import android.graphics.*;
import android.graphics.drawable.*;
import android.view.*;
import android.widget.*;
import androidx.activity.ComponentActivity;
import androidx.core.graphics.Insets;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;

abstract class Screen extends ComponentActivity {
    static final int INK = 0xff132e36, SUB = 0xff4b646b, TEAL = 0xff00685d,
            MINT = 0xffdcf3ec, PAPER = 0xfff3f7f6, WHITE = Color.WHITE;
    boolean ar;
    String t(String en, String arabic) { return ar ? arabic : en; }
    int dp(int n) { return Math.round(n * getResources().getDisplayMetrics().density); }

    void mount(View root) {
        root.setLayoutDirection(ar ? View.LAYOUT_DIRECTION_RTL : View.LAYOUT_DIRECTION_LTR);
        ViewCompat.setOnApplyWindowInsetsListener(root, (v, wi) -> {
            Insets edges = wi.getInsets(WindowInsetsCompat.Type.systemBars() |
                    WindowInsetsCompat.Type.displayCutout() | WindowInsetsCompat.Type.ime());
            v.setPadding(edges.left, edges.top, edges.right, edges.bottom);
            return wi;
        });
        setContentView(root);
    }

    LinearLayout box(boolean row) {
        LinearLayout layout = new LinearLayout(this);
        layout.setOrientation(row ? LinearLayout.HORIZONTAL : LinearLayout.VERTICAL);
        if (row) layout.setGravity(Gravity.CENTER_VERTICAL);
        return layout;
    }

    GradientDrawable surface(int color, int radius) {
        GradientDrawable d = new GradientDrawable();
        d.setColor(color);
        d.setCornerRadius(dp(radius));
        return d;
    }

    void add(LinearLayout parent, View child, int top) {
        LinearLayout.LayoutParams params = new LinearLayout.LayoutParams(-1, -2);
        params.topMargin = dp(top);
        parent.addView(child, params);
    }

    void flex(LinearLayout row, View v, int gap) {
        LinearLayout.LayoutParams params = new LinearLayout.LayoutParams(0, -2, 1);
        params.setMarginStart(dp(gap));
        row.addView(v, params);
    }

    TextView label(String text, int size, int color, boolean bold) {
        TextView v = new TextView(this);
        v.setText(text);
        v.setTextColor(color);
        v.setTextSize(size);
        if (bold) v.setTypeface(Typeface.DEFAULT_BOLD);
        return v;
    }

    Button action(int icon, String text, boolean primary, View.OnClickListener listener) {
        Button b = button(text, primary, listener);
        Drawable drawable = getDrawable(icon).mutate();
        drawable.setTint(primary ? WHITE : TEAL);
        b.setCompoundDrawablesRelativeWithIntrinsicBounds(drawable, null, null, null);
        b.setCompoundDrawablePadding(dp(4));
        return b;
    }

    Button button(String text, boolean primary, View.OnClickListener listener) {
        Button b = new Button(this);
        b.setAllCaps(false);
        b.setText(text);
        b.setTextSize(15);
        b.setTypeface(Typeface.DEFAULT_BOLD);
        b.setTextColor(primary ? WHITE : TEAL);
        b.setMinHeight(dp(48));
        b.setMinWidth(0);
        b.setPadding(dp(12), dp(8), dp(12), dp(8));
        b.setStateListAnimator(null);
        b.setBackground(new RippleDrawable(ColorStateList.valueOf(0x22112222),
                surface(primary ? TEAL : MINT, 13), null));
        b.setOnClickListener(listener);
        return b;
    }
}
