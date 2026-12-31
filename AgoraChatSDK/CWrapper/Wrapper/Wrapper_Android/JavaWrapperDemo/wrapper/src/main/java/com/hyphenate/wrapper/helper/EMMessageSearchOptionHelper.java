package com.hyphenate.wrapper.helper;

import com.hyphenate.chat.EMKeywordListMatchType;
import com.hyphenate.chat.EMMessage;
import com.hyphenate.chat.EMMessageSearchOption;
import com.hyphenate.wrapper.EMMode;
import com.hyphenate.wrapper.util.EMHelper;

import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

import java.util.ArrayList;
import java.util.List;

public class EMMessageSearchOptionHelper {
    public static EMMessageSearchOption fromJson(JSONObject json) throws JSONException {
        EMMessageSearchOption option = new EMMessageSearchOption();
        if (json == null) return option;

        if (json.has("keywordList") && !json.isNull("keywordList")) {
            option.setKeywordList(EMHelper.stringListFromJsonArray(json.getJSONArray("keywordList")));
        }

        if (json.has("keywordMatchType")) {
            // C# KeywordListMatchType: AND = 0, OR = 1
            int matchType = json.optInt("keywordMatchType", 1);
            option.setKeywordMatchType(matchType == 0 ? EMKeywordListMatchType.AND : EMKeywordListMatchType.OR);
        }

        if (json.has("convId") && !json.isNull("convId")) {
            String convId = json.optString("convId", "");
            if (!convId.isEmpty()) {
                option.setConversationId(convId);
            }
        }

        if (json.has("msgTypes") && !json.isNull("msgTypes")) {
            JSONArray array = json.getJSONArray("msgTypes");
            List<EMMessage.Type> types = new ArrayList<>();
            for (int i = 0; i < array.length(); i++) {
                EMMessage.Type type = msgTypeFromInt(array.optInt(i, -1));
                if (type != null) {
                    types.add(type);
                }
            }
            if (!types.isEmpty()) {
                option.setMsgTypes(types);
            }
        }

        if (json.has("startTime")) {
            option.setStartTime(json.optLong("startTime", -1L));
        }

        if (json.has("endTime")) {
            option.setEndTime(json.optLong("endTime", -1L));
        }

        if (json.has("searchScope")) {
            option.setSearchScope(EMMode.searchScopeFromInt(json.optInt("searchScope", 0)));
        }

        return option;
    }

    private static EMMessage.Type msgTypeFromInt(int type) {
        switch (type) {
            case 0: return EMMessage.Type.TXT;
            case 1: return EMMessage.Type.IMAGE;
            case 2: return EMMessage.Type.VIDEO;
            case 3: return EMMessage.Type.LOCATION;
            case 4: return EMMessage.Type.VOICE;
            case 5: return EMMessage.Type.FILE;
            case 6: return EMMessage.Type.CMD;
            case 7: return EMMessage.Type.CUSTOM;
            case 8: return EMMessage.Type.COMBINE;
            default: return null;
        }
    }
}
