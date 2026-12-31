package com.hyphenate.wrapper.helper;

import com.hyphenate.chat.EMMessageReadReceipt;

import org.json.JSONException;
import org.json.JSONObject;

public class EMMessageReceiptHelper {
    public static JSONObject toJson(EMMessageReadReceipt receipt) throws JSONException {
        if (receipt == null) return null;
        JSONObject data = new JSONObject();
        data.put("msgId", receipt.getMessageId() != null ? receipt.getMessageId() : "");
        data.put("convId", receipt.getConversationId() != null ? receipt.getConversationId() : "");
        data.put("isPeerReceipt", receipt.isPeerReceipt());
        data.put("readCount", receipt.getReadCount());
        return data;
    }
}
