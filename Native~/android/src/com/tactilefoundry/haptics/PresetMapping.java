package com.tactilefoundry.haptics;

/** Pure mapping: native ABI IDs match HapticPreset. Waveforms always start with an off interval. */
public final class PresetMapping {
    private PresetMapping() { }
    private static final long[][] RHYTHMS = {
        {0, 12}, {0, 18}, {0, 28}, {0, 42},
        {0, 18, 60, 28}, {0, 28, 70, 28}, {0, 36, 55, 36, 55, 36}
    };
    public static boolean valid(int preset) { return preset >= 0 && preset < RHYTHMS.length; }
    public static long[] rhythm(int preset) {
        if (!valid(preset)) throw new IllegalArgumentException("Invalid haptic preset");
        return RHYTHMS[preset].clone();
    }
    // Public Android VibrationEffect constants: TICK=2, CLICK=0, HEAVY_CLICK=5.
    public static int predefined(int preset) {
        switch (preset) {
            case 0: return 2;
            case 1: case 2: return 0;
            case 3: return 5;
            default: return -1;
        }
    }
}
