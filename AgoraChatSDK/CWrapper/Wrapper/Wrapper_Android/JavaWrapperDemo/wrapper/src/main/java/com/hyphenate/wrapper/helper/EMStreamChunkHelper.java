package com.hyphenate.wrapper.helper;

import com.hyphenate.chat.EMMessage;
import com.hyphenate.chat.EMStreamChunk;

import org.json.JSONException;
import org.json.JSONObject;

public class EMStreamChunkHelper {
    public static JSONObject toJson(EMStreamChunk chunk) throws JSONException {
        if (chunk == null) return null;
        JSONObject data = new JSONObject();
        data.put("status", streamStatusToInt(chunk.getStatus()));
        data.put("isCompleted", chunk.isCompleted());
        data.put("sequenceNumber", 0);
        data.put("errorCode", chunk.getErrorCode());
        data.put("finishReason", chunk.getFinishReason());
        data.put("chunk", chunk.getText() != null ? chunk.getText() : "");
        data.put("customType", chunk.getCustomType() != null ? chunk.getCustomType() : "");
        return data;
    }

    public static int streamStatusToInt(EMMessage.EMStreamStatus status) {
        if (status == null) return 0;
        switch (status) {
            case START:
                return 0;
            case START_AND_COMPLETE:
                return 1;
            case PROGRESS:
                return 2;
            case COMPLETE:
                return 3;
            case ERROR:
                return 4;
            default:
                return 0;
        }
    }
}
