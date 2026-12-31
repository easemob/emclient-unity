package com.hyphenate.wrapper.helper;

import com.hyphenate.chat.EMGroupMemberInfo;
import com.hyphenate.chat.EMGroupReadReceipt;

import org.json.JSONException;
import org.json.JSONObject;

public class EMGroupAckHelper {
    public static JSONObject toJson(EMGroupReadReceipt receipt) throws JSONException {
        if (receipt == null) return null;
        JSONObject data = new JSONObject();
        data.put("msgId", receipt.getMsgId());
        data.put("ackId", receipt.getAckId());
        EMGroupMemberInfo fromMember = receipt.getFrom();
        if (fromMember != null) {
            data.put("from", fromMember.getUserId());
            data.put("fromMember", EMGroupMemberInfoHelper.toJson(fromMember));
        } else {
            data.put("from", "");
        }
        data.put("count", receipt.getCount());
        data.put("timestamp", receipt.getTimestamp());
        return data;
    }
}
