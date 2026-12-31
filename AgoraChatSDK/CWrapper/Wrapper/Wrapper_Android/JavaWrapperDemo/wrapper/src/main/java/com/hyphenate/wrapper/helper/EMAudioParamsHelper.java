package com.hyphenate.wrapper.helper;

import com.hyphenate.chat.EMAudioParams;

import org.json.JSONException;
import org.json.JSONObject;

public class EMAudioParamsHelper {
    public static EMAudioParams fromJson(JSONObject json) throws JSONException {
        if (json == null) return null;
        EMAudioParams params = new EMAudioParams();
        if (json.has("format") && !json.isNull("format")) {
            String fmt = json.optString("format", "");
            if ("pcm".equalsIgnoreCase(fmt)) {
                params.setFormat(EMAudioParams.AudioFormat.PCM);
            } else if ("mp3".equalsIgnoreCase(fmt)) {
                params.setFormat(EMAudioParams.AudioFormat.MP3);
            } else if ("amr".equalsIgnoreCase(fmt)) {
                params.setFormat(EMAudioParams.AudioFormat.AMR);
            }
        }
        if (json.has("sampleRate")) {
            params.setSampleRate(json.optInt("sampleRate", 0));
        }
        if (json.has("bitsPerSample")) {
            params.setBitsPerSample(json.optInt("bitsPerSample", 0));
        }
        if (json.has("channels")) {
            params.setChannels(json.optInt("channels", 0));
        }
        return params;
    }
}
