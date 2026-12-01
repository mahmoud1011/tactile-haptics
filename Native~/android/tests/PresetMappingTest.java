import com.tactilefoundry.haptics.PresetMapping;
import java.util.Arrays;

public final class PresetMappingTest {
    private static void check(boolean condition, String message) {
        if (!condition) throw new AssertionError(message);
    }
    public static void main(String[] args) {
        check(!PresetMapping.valid(-1) && !PresetMapping.valid(7), "ABI bounds");
        for (int preset = 0; preset < 7; preset++) {
            long[] rhythm = PresetMapping.rhythm(preset);
            check(rhythm[0] == 0 && rhythm.length % 2 == 0, "off/on alternating rhythm");
            long total = 0;
            for (int i = 1; i < rhythm.length; i++) {
                check(rhythm[i] > 0, "positive intervals"); total += rhythm[i];
            }
            check(total < 500, "bounded one-shot duration");
            long saved = rhythm[1]; rhythm[1] = 999;
            check(PresetMapping.rhythm(preset)[1] == saved, "immutable preset data");
        }
        check(PresetMapping.predefined(0) == 2, "selection tick");
        check(PresetMapping.predefined(1) == 0 && PresetMapping.predefined(2) == 0, "click mapping");
        check(PresetMapping.predefined(3) == 5, "heavy click mapping");
        check(PresetMapping.predefined(4) == -1, "success rhythm");
        check(!Arrays.equals(PresetMapping.rhythm(4), PresetMapping.rhythm(5)), "distinct notifications");
        boolean rejected = false;
        try { PresetMapping.rhythm(7); } catch (IllegalArgumentException expected) { rejected = true; }
        check(rejected, "invalid ID rejected");
        System.out.println("PresetMappingTest: all checks passed");
    }
}
