package com.hyphenate.wrapper.listeners;

import com.hyphenate.EMConversationListener;
import com.hyphenate.EMMessageListener;
import com.hyphenate.chat.EMMessage;
import com.hyphenate.chat.EMMessagePinInfo;
import com.hyphenate.chat.EMMessageReactionChange;
import com.hyphenate.chat.EMMessageReadReceipt;
import com.hyphenate.chat.EMRecallMessageInfo;
import com.hyphenate.wrapper.EMWrapperHelper;
import com.hyphenate.wrapper.helper.EMMessageHelper;
import com.hyphenate.wrapper.helper.EMMessageReactionChangeHelper;
import com.hyphenate.wrapper.helper.EMMessageReceiptHelper;
import com.hyphenate.wrapper.helper.EMRecallMessageInfoHelper;
import com.hyphenate.wrapper.util.EMSDKMethod;
import com.hyphenate.wrapper.util.EMWrapperThreadUtil;

import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

import java.util.List;

public class EMWrapperMessageListener implements EMMessageListener, EMConversationListener {
    @Override
    public void onMessageReceived(List<EMMessage> messages) {
        JSONArray jsonArray = new JSONArray();
        try {
            if (messages != null) {
                for (EMMessage msg : messages) {
                    jsonArray.put(EMMessageHelper.toJson(msg));
                }
            }
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.chatListener, EMSDKMethod.onMessagesReceived, jsonArray.toString()));
        } catch (JSONException e) {
            e.printStackTrace();
        }
    }

    @Override
    public void onStreamMessageReceived(List<EMMessage> messages) {
        JSONArray jsonArray = new JSONArray();
        try {
            if (messages != null) {
                for (EMMessage msg : messages) {
                    jsonArray.put(EMMessageHelper.toJson(msg));
                }
            }
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.chatListener, EMSDKMethod.onStreamMessagesReceived, jsonArray.toString()));
        } catch (JSONException e) {
            e.printStackTrace();
        }
    }

    @Override
    public void onCmdMessageReceived(List<EMMessage> messages) {
        JSONArray jsonArray = new JSONArray();
        try {
            if (messages != null) {
                for (EMMessage msg : messages) {
                    jsonArray.put(EMMessageHelper.toJson(msg));
                }
            }
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.chatListener, EMSDKMethod.onCmdMessagesReceived, jsonArray.toString()));
        } catch (JSONException e) {
            e.printStackTrace();
        }
    }

    @Override
    public void onMessageReadReceipts(List<EMMessageReadReceipt> receipts) {
        JSONArray jsonArray = new JSONArray();
        try {
            if (receipts != null) {
                for (EMMessageReadReceipt receipt : receipts) {
                    jsonArray.put(EMMessageReceiptHelper.toJson(receipt));
                }
            }
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.chatListener, EMSDKMethod.onMessageReadReceipts, jsonArray.toString()));
        } catch (JSONException e) {
            e.printStackTrace();
        }
    }

    @Override
    public void onMessageDelivered(List<EMMessage> messages) {
        JSONArray jsonArray = new JSONArray();
        try {
            if (messages != null) {
                for (EMMessage msg : messages) {
                    jsonArray.put(EMMessageHelper.toJson(msg));
                }
            }
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.chatListener, EMSDKMethod.onMessagesDelivered, jsonArray.toString()));
        } catch (JSONException e) {
            e.printStackTrace();
        }
    }

    @Override
    public void onMessageRecalledWithExt(List<EMRecallMessageInfo> recallMessageInfo) {
        JSONArray jsonArray = new JSONArray();
        try {
            if (recallMessageInfo != null) {
                for (EMRecallMessageInfo info : recallMessageInfo) {
                    jsonArray.put(EMRecallMessageInfoHelper.toJson(info));
                }
            }
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.chatListener, EMSDKMethod.onMessagesRecalledByExt, jsonArray.toString()));
        } catch (JSONException e) {
            e.printStackTrace();
        }
    }

    @Override
    public void onReactionChanged(List<EMMessageReactionChange> messageReactionChangeList) {
        JSONArray jsonArray = new JSONArray();
        try {
            if (messageReactionChangeList != null) {
                for (EMMessageReactionChange change : messageReactionChangeList) {
                    jsonArray.put(EMMessageReactionChangeHelper.toJson(change));
                }
            }
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.chatListener, EMSDKMethod.onMessageReactionDidChange, jsonArray.toString()));
        } catch (JSONException e) {
            e.printStackTrace();
        }
    }

    // TODO(HIM-24453): Wire onReactionChangedV2 -> EMSDKMethod.onReactionChangedV2 once Android 5.3.0 Reaction V2 listener is available.

    @Override
    public void onMessageContentChanged(EMMessage messageModified, String operatorId, long operationTime) {
        JSONObject jo = new JSONObject();
        try {
            jo.put("msg", EMMessageHelper.toJson(messageModified));
            jo.put("operatorId", operatorId);
            jo.put("operationTime", operationTime);
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.chatListener, EMSDKMethod.onMessageContentChanged, jo.toString()));
        } catch (JSONException e) {
            e.printStackTrace();
        }
    }

    @Override
    public void onMessagePinChanged(String messageId, String conversationId, EMMessagePinInfo.PinOperation pinOperation, EMMessagePinInfo pinInfo) {
        JSONObject jo = new JSONObject();
        try {
            jo.put("msgId", messageId);
            jo.put("convId", conversationId);
            jo.put("isPinned", pinOperation == EMMessagePinInfo.PinOperation.PIN);
            jo.put("operatorId", pinInfo.operatorId());
            jo.put("ts", pinInfo.pinTime());
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.chatListener, EMSDKMethod.onMessagePinChanged, jo.toString()));
        } catch (JSONException e) {
            e.printStackTrace();
        }
    }

    @Override
    public void onConversationUpdate() {
        post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.chatListener, EMSDKMethod.onConversationsUpdate, null));
    }

    public void onTestReactionChanged(JSONArray jsonArray) {
        post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.chatListener, EMSDKMethod.onMessageReactionDidChange, jsonArray.toString()));
    }

    public void post(Runnable runnable) {
        EMWrapperThreadUtil.mainThreadExecute(runnable);
    }
}
