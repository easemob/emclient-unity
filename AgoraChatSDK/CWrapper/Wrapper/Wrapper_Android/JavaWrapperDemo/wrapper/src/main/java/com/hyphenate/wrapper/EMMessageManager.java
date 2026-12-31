package com.hyphenate.wrapper;

import com.hyphenate.chat.EMClient;
import com.hyphenate.chat.EMMessage;
import com.hyphenate.chat.EMMessagePinInfo;
import com.hyphenate.chat.EMMessageReaction;
import com.hyphenate.wrapper.callback.EMWrapperCallback;
import com.hyphenate.wrapper.helper.EMChatThreadHelper;
import com.hyphenate.wrapper.helper.EMMessageReactionHelper;
import com.hyphenate.wrapper.helper.EMPinnedInfoHelper;
import com.hyphenate.wrapper.util.EMHelper;
import com.hyphenate.wrapper.util.EMSDKMethod;

import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

import java.util.List;

public class EMMessageManager extends EMBaseWrapper {
    public String onMethodCall(String method, JSONObject jsonObject, EMWrapperCallback callback) throws JSONException {
        String ret = null;
        if (EMSDKMethod.getReactionList.equals(method)) {
            ret = reactionList(jsonObject, callback);
        } else if (EMSDKMethod.getHasDeliverAck.equals(method)) {
            ret = getHasDeliverAck(jsonObject, callback);
        } else if (EMSDKMethod.getChatThread.equals(method)) {
            ret = getChatThread(jsonObject, callback);
        } else if (EMSDKMethod.pinnedInfo.equals(method)) {
            ret = getPinnedInfo(jsonObject, callback);
        } else {
            ret = super.onMethodCall(method, jsonObject, callback);
        }
        return ret;
    }

    private String reactionList(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String msgId = params.getString("msgId");
        EMMessage msg = getMessageWithId(msgId);
        JSONArray jsonArray = new JSONArray();
        if (msg != null) {
            List<EMMessageReaction> reactions = msg.getMessageReaction();
            if (reactions != null) {
                for (int i = 0; i < reactions.size(); i++) {
                    jsonArray.put(EMMessageReactionHelper.toJson(reactions.get(i)));
                }
            }
        }
        return EMHelper.getReturnJsonObject(jsonArray).toString();
    }

    private String getHasDeliverAck(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String msgId = params.getString("msgId");
        EMMessage msg = getMessageWithId(msgId);
        return EMHelper.getReturnJsonObject(msg != null && msg.isDelivered()).toString();
    }

    private String getChatThread(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String msgId = params.getString("msgId");
        EMMessage msg = getMessageWithId(msgId);
        return EMHelper.getReturnJsonObject(msg != null ? EMChatThreadHelper.toJson(msg.getChatThread()) : null).toString();
    }

    private EMMessage getMessageWithId(String msgId) {
        return EMClient.getInstance().chatManager().getMessage(msgId);
    }

    private String getPinnedInfo(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String msgId = params.getString("msgId");
        final EMMessage msg = EMClient.getInstance().chatManager().getMessage(msgId);
        String ret = "";
        if (null != msg) {
            EMMessagePinInfo pinnedInfo = msg.pinnedInfo();
            if (null != pinnedInfo) {
                ret = EMHelper.getReturnJsonObject(EMPinnedInfoHelper.toJson(pinnedInfo)).toString();
            }
        }
        return ret;
    }
}
