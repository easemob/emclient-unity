package com.hyphenate.wrapper.helper;

import com.hyphenate.chat.EMMessageBody;
import com.hyphenate.chat.EMSearchServerMessageResult;
import com.hyphenate.wrapper.util.EMHelper;

import org.json.JSONException;
import org.json.JSONObject;

import java.util.List;
import java.util.Map;

public class EMSearchServerMessageResultHelper {
    public static JSONObject toJson(EMSearchServerMessageResult result) throws JSONException {
        if (result == null) return null;
        JSONObject data = new JSONObject();
        data.put("msgId", result.getMessageId() != null ? result.getMessageId() : "");
        data.put("from", result.getFrom() != null ? result.getFrom() : "");
        data.put("to", result.getTo() != null ? result.getTo() : "");
        data.put("convId", result.getConversationId() != null ? result.getConversationId() : "");
        data.put("chatType", EMMessageHelper.chatTypeToInt(result.getChatType()));
        data.put("timestamp", result.getTimestamp());

        EMMessageBody body = result.getBody();
        if (body != null) {
            JSONObject bodyJson = EMMessageBodyHelper.bodyToWrapperJson(body);
            if (bodyJson != null) {
                data.put("body", bodyJson);
            }
        }

        List<String> highlights = result.getHighlightTexts();
        if (highlights != null) {
            data.put("highlightTexts", EMHelper.stringListToJsonArray(highlights));
        }

        Map<String, Object> ext = result.getExt();
        if (ext != null && !ext.isEmpty()) {
            data.put("attr", EMMessageHelper.extToJson(ext));
        }

        return data;
    }
}
