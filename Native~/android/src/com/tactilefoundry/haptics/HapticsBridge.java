package com.tactilefoundry.haptics;

import android.content.Context;
import android.content.pm.PackageManager;
import android.os.Build;
import android.os.VibrationAttributes;
import android.os.VibrationEffect;
import android.os.Vibrator;
import android.os.VibratorManager;
import android.media.AudioAttributes;

/** JNI entry points. Unity invokes these on its main thread; Vibrator is thread-safe. */
public final class HapticsBridge {
    private static Context context;
    private static Vibrator vibrator;
    private static boolean suspended;
    private HapticsBridge() { }

    public static void initialize(Context supplied) {
        context = supplied == null ? null : supplied.getApplicationContext();
        vibrator = null;
        suspended = false;
        if (context == null) return;
        if (Build.VERSION.SDK_INT >= 31) {
            VibratorManager manager = (VibratorManager)context.getSystemService(Context.VIBRATOR_MANAGER_SERVICE);
            if (manager != null) vibrator = manager.getDefaultVibrator();
        } else {
            vibrator = (Vibrator)context.getSystemService(Context.VIBRATOR_SERVICE);
        }
    }

    public static boolean isAvailable() {
        return context != null && vibrator != null && vibrator.hasVibrator()
            && context.checkCallingOrSelfPermission("android.permission.VIBRATE") == PackageManager.PERMISSION_GRANTED;
    }

    @SuppressWarnings("deprecation")
    public static int play(int preset) {
        if (!PresetMapping.valid(preset)) return 5; // BackendFailure
        if (suspended) return 1; // Disabled
        try {
            if (!isAvailable()) return 3; // Unavailable
            if (Build.VERSION.SDK_INT >= 26) {
                VibrationEffect effect;
                int predefined = PresetMapping.predefined(preset);
                if (Build.VERSION.SDK_INT >= 29 && predefined >= 0) {
                    effect = VibrationEffect.createPredefined(predefined);
                } else {
                    effect = VibrationEffect.createWaveform(PresetMapping.rhythm(preset), -1);
                }
                if (Build.VERSION.SDK_INT >= 33) {
                    vibrator.vibrate(effect, new VibrationAttributes.Builder()
                        .setUsage(VibrationAttributes.USAGE_TOUCH).build());
                } else {
                    vibrator.vibrate(effect, new AudioAttributes.Builder()
                        .setUsage(AudioAttributes.USAGE_ASSISTANCE_SONIFICATION).build());
                }
            } else {
                vibrator.vibrate(PresetMapping.rhythm(preset), -1,
                    new AudioAttributes.Builder().setUsage(AudioAttributes.USAGE_ASSISTANCE_SONIFICATION).build());
            }
            return 0; // Dispatched, NOT confirmation of physical playback.
        } catch (SecurityException error) {
            return 3;
        } catch (RuntimeException error) {
            return 5;
        }
    }

    public static void suspend() {
        suspended = true;
        if (vibrator != null) vibrator.cancel();
    }
    public static void resume() { suspended = false; }
}
