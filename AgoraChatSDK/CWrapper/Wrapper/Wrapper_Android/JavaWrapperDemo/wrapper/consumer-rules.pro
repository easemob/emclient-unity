# Keep package-private EMClient.getCorrectedTimestampMs() accessed reflectively by EMClientWrapper
-keepclassmembers class com.hyphenate.chat.EMClient {
    long getCorrectedTimestampMs();
}
