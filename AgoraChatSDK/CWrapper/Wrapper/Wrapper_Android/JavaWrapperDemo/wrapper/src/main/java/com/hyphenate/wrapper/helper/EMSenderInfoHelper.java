package com.hyphenate.wrapper.helper;

import com.hyphenate.chat.EMSenderInfo;

import org.json.JSONException;
import org.json.JSONObject;

public class EMSenderInfoHelper {
    public static JSONObject toJson(EMSenderInfo info) throws JSONException {
        if (info == null) return null;
        JSONObject data = new JSONObject();
        data.put("userId", info.getUserId() != null ? info.getUserId() : "");
        data.put("nickname", info.getNickname() != null ? info.getNickname() : "");
        data.put("avatar", info.getAvatar() != null ? info.getAvatar() : "");
        data.put("namecard", info.getNamecard() != null ? info.getNamecard() : "");
        data.put("remark", info.getRemark() != null ? info.getRemark() : "");
        return data;
    }
}
