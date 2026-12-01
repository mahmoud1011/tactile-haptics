# JNI calls are invisible to R8's call graph.
-keep class com.tactilefoundry.haptics.HapticsBridge { public static *; }
