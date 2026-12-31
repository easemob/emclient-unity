package com.hyphenate.wrapper.helper;

import com.hyphenate.chat.EMMessage;
import com.hyphenate.chat.EMMessageBody;
import com.hyphenate.chat.EMSenderInfo;
import com.hyphenate.chat.EMStreamChunk;
import com.hyphenate.wrapper.util.EMHelper;

import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.Iterator;
import java.util.List;
import java.util.Map;

public class EMMessageHelper {
    public static EMMessage fromJson(JSONObject json) throws JSONException {
        List<EMMessageBody> parsedBodies = new ArrayList<>();
        int firstType = 0;

        if (json.has("bodies") && !json.isNull("bodies")) {
            JSONArray bodiesArr = json.optJSONArray("bodies");
            if (bodiesArr != null && bodiesArr.length() > 0) {
                for (int i = 0; i < bodiesArr.length(); i++) {
                    JSONObject bObj = bodiesArr.optJSONObject(i);
                    if (bObj != null) {
                        if (parsedBodies.isEmpty()) {
                            firstType = bObj.optInt("type", 0);
                        }
                        EMMessageBody b = EMMessageBodyHelper.bodyFromJson(bObj);
                        if (b != null) {
                            parsedBodies.add(b);
                        }
                    }
                }
            }
        }

        if (parsedBodies.isEmpty() && json.has("body") && !json.isNull("body")) {
            JSONObject bodyJson = json.getJSONObject("body");
            firstType = bodyJson.optInt("type", 0);
            EMMessageBody b = EMMessageBodyHelper.bodyFromJson(bodyJson);
            if (b != null) {
                parsedBodies.add(b);
            }
        }

        EMMessage.Type msgType = messageTypeFromInt(firstType);
        EMMessage message;
        if (json.optInt("direction", 0) == 0) {
            message = EMMessage.createSendMessage(msgType);
            message.setDirection(EMMessage.Direct.SEND);
        } else {
            message = EMMessage.createReceiveMessage(msgType);
            message.setDirection(EMMessage.Direct.RECEIVE);
        }

        for (EMMessageBody b : parsedBodies) {
            message.addBody(b);
        }

        if (json.has("to")) {
            message.setTo(json.getString("to"));
        }

        if (json.has("from")) {
            message.setFrom(json.getString("from"));
        }

        if (json.has("hasDeliverAck")) {
            message.setDeliverAcked(json.getBoolean("hasDeliverAck"));
        }

        if (json.has("isNeedReadReceipt")) {
            message.setIsNeedReadReceipt(json.getBoolean("isNeedReadReceipt"));
        }

        if (json.has("conversationUpdateEnabled")) {
            message.setConversationUpdateEnabled(json.getBoolean("conversationUpdateEnabled"));
        }

        if (json.has("unreadEnabled")) {
            message.setUnreadEnabled(json.getBoolean("unreadEnabled"));
        }

        if (json.has("historyStorageEnabled")) {
            message.setHistoryStorageEnabled(json.getBoolean("historyStorageEnabled"));
        }

        if (json.has("receiverList") && !json.isNull("receiverList")) {
            message.setReceiverList(EMHelper.stringListFromJsonArray(json.getJSONArray("receiverList")));
        }

        if (json.has("isThread")) {
            message.setIsChatThreadMessage(json.getBoolean("isThread"));
        }

        if (json.has("localTime")) {
            message.setLocalTime(json.getLong("localTime"));
        }
        if (json.has("serverTime")) {
            message.setMsgTime(json.getLong("serverTime"));
        }
        if (json.has("status")) {
            message.setStatus(statusFromInt(json.getInt("status")));
        }
        if (json.has("chatType")) {
            message.setChatType(chatTypeFromInt(json.getInt("chatType")));
        }
        if (json.has("msgId")) {
            message.setMsgId(json.getString("msgId"));
        }

        if (json.has("priority")) {
            int intPriority = json.getInt("priority");
            if (intPriority == 0) {
                message.setPriority(EMMessage.EMChatRoomMessagePriority.PriorityHigh);
            } else if (intPriority == 1) {
                message.setPriority(EMMessage.EMChatRoomMessagePriority.PriorityNormal);
            } else if (intPriority == 2) {
                message.setPriority(EMMessage.EMChatRoomMessagePriority.PriorityLow);
            }
        }

        if (json.has("deliverOnlineOnly")) {
            message.deliverOnlineOnly(json.getBoolean("deliverOnlineOnly"));
        }

        if (json.has("attr") && !json.isNull("attr")) {
            Map<String, Object> ext = extFromJson(json.getJSONObject("attr"));
            for (Map.Entry<String, Object> entry : ext.entrySet()) {
                setMessageAttribute(message, entry.getKey(), entry.getValue());
            }
        }
        return message;
    }

    private static EMMessage.Type messageTypeFromInt(int type) {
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
            default: return EMMessage.Type.TXT;
        }
    }

    private static void setMessageAttribute(EMMessage message, String key, Object value) {
        if (value instanceof Boolean) {
            message.setAttribute(key, (Boolean) value);
        } else if (value instanceof Integer) {
            message.setAttribute(key, (Integer) value);
        } else if (value instanceof Long) {
            message.setAttribute(key, (Long) value);
        } else if (value instanceof Float) {
            message.setAttribute(key, (Float) value);
        } else if (value instanceof Double) {
            message.setAttribute(key, (Double) value);
        } else if (value instanceof JSONObject) {
            message.setAttribute(key, (JSONObject) value);
        } else if (value instanceof JSONArray) {
            message.setAttribute(key, (JSONArray) value);
        } else if (value instanceof String) {
            message.setAttribute(key, (String) value);
        }
    }

    public static Map<String, Object> extFromJson(JSONObject data) throws JSONException {
        Map<String, Object> ext = new HashMap<>();
        if (data == null) return ext;

        Iterator<String> iterator = data.keys();
        while (iterator.hasNext()) {
            String key = iterator.next();
            JSONObject result = data.getJSONObject(key);
            String valueType = result.getString("type");
            String value = result.getString("value");
            if (valueType.equals("b")) {
                ext.put(key, !value.equalsIgnoreCase("false"));
            } else if (valueType.equals("l")) {
                ext.put(key, Long.valueOf(value));
            } else if (valueType.equals("f")) {
                ext.put(key, Float.valueOf(value));
            } else if (valueType.equals("d")) {
                ext.put(key, Double.valueOf(value));
            } else if (valueType.equals("i")) {
                ext.put(key, Integer.valueOf(value));
            } else if (valueType.equals("str")) {
                ext.put(key, value);
            } else if (valueType.equals("jstr")) {
                try {
                    ext.put(key, new JSONObject(value));
                } catch (JSONException ignored) {
                    try {
                        ext.put(key, new JSONArray(value));
                    } catch (JSONException ignoredAgain) {}
                }
            }
        }
        return ext;
    }

    public static JSONObject extToJson(Map<String, Object> ext) throws JSONException {
        JSONObject jo = new JSONObject();
        if (ext == null) return jo;
        for (Map.Entry<String, Object> enter : ext.entrySet()) {
            String key = enter.getKey();
            Object value = enter.getValue();
            JSONObject js = new JSONObject();
            if (value instanceof String) {
                js.put("type", "str");
                js.put("value", value);
            } else if (value instanceof Integer) {
                js.put("type", "i");
                js.put("value", value);
            } else if (value instanceof Float) {
                js.put("type", "f");
                js.put("value", value);
            } else if (value instanceof Double) {
                js.put("type", "d");
                js.put("value", value);
            } else if (value instanceof Long) {
                js.put("type", "l");
                js.put("value", value);
            } else if (value instanceof Boolean) {
                js.put("type", "b");
                Boolean b = (Boolean) value;
                js.put("value", b ? "True" : "False");
            } else if (value instanceof JSONArray || value instanceof JSONObject) {
                js.put("type", "jstr");
                js.put("value", value.toString());
            } else {
                continue;
            }
            jo.put(key, js);
        }
        return jo;
    }

    public static JSONObject toJson(EMMessage message) throws JSONException {
        if (message == null) return null;
        JSONObject data = new JSONObject();

        List<EMMessageBody> bodies = message.getBodies();
        JSONArray bodiesArray = new JSONArray();
        JSONObject firstBodyData = null;

        if (bodies != null && !bodies.isEmpty()) {
            for (EMMessageBody b : bodies) {
                JSONObject wrapped = EMMessageBodyHelper.bodyToWrapperJson(b);
                if (wrapped != null) {
                    if (firstBodyData == null) {
                        firstBodyData = wrapped;
                    }
                    bodiesArray.put(wrapped);
                }
            }
        } else if (message.getBody() != null) {
            firstBodyData = EMMessageBodyHelper.bodyToWrapperJson(message.getBody());
            if (firstBodyData != null) {
                bodiesArray.put(firstBodyData);
            }
        }

        if (firstBodyData != null) {
            data.put("body", firstBodyData);
        }
        if (bodiesArray.length() > 0) {
            data.put("bodies", bodiesArray);
        }

        Map<String, Object> ext = message.ext();
        if (ext != null && ext.size() > 0) {
            data.put("attr", extToJson(ext));
        }

        data.put("from", message.getFrom());
        data.put("to", message.getTo());
        data.put("hasDeliverAck", message.isDelivered());
        data.put("isNeedReadReceipt", message.isNeedReadReceipt());
        data.put("isPeerRead", message.isPeerRead());
        data.put("readReceiptCount", message.readReceiptCount());
        data.put("localTime", message.localTime());
        data.put("serverTime", message.getMsgTime());
        data.put("status", statusToInt(message.status()));
        data.put("chatType", chatTypeToInt(message.getChatType()));
        data.put("direction", message.direct() == EMMessage.Direct.SEND ? 0 : 1);
        data.put("convId", message.conversationId());
        data.put("msgId", message.getMsgId());
        data.put("isRead", message.isRead());
        data.put("messageOnlineState", message.isOnlineState());
        data.put("isThread", message.isChatThreadMessage());
        data.put("deliverOnlineOnly", message.isDeliverOnlineOnly());
        data.put("broadcast", message.isBroadcast());
        data.put("isContentReplaced", message.isContentReplaced());
        data.put("conversationUpdateEnabled", message.isConversationUpdateEnabled());
        data.put("unreadEnabled", message.isUnreadEnabled());
        data.put("historyStorageEnabled", message.isHistoryStorageEnabled());

        EMSenderInfo senderInfo = message.getSenderInfo();
        if (senderInfo != null) {
            data.put("senderInfo", EMSenderInfoHelper.toJson(senderInfo));
        }

        EMStreamChunk streamChunk = message.getStreamChunk();
        if (streamChunk != null) {
            data.put("streamChunk", EMStreamChunkHelper.toJson(streamChunk));
        }

        return data;
    }

    public static EMMessage.ChatType chatTypeFromInt(int type) {
        switch (type) {
            case 0:
                return EMMessage.ChatType.Chat;
            case 1:
                return EMMessage.ChatType.GroupChat;
            case 2:
                return EMMessage.ChatType.ChatRoom;
        }
        return EMMessage.ChatType.Chat;
    }

    public static int chatTypeToInt(EMMessage.ChatType type) {
        if (type == null) return 0;
        switch (type) {
            case Chat:
                return 0;
            case GroupChat:
                return 1;
            case ChatRoom:
                return 2;
        }
        return 0;
    }

    public static EMMessage.Status statusFromInt(int status) {
        switch (status) {
            case 0:
                return EMMessage.Status.CREATE;
            case 1:
                return EMMessage.Status.INPROGRESS;
            case 2:
                return EMMessage.Status.SUCCESS;
            case 3:
                return EMMessage.Status.FAIL;
        }
        return EMMessage.Status.CREATE;
    }

    public static int statusToInt(EMMessage.Status status) {
        if (status == null) return 0;
        switch (status) {
            case CREATE:
                return 0;
            case INPROGRESS:
                return 1;
            case SUCCESS:
                return 2;
            case FAIL:
                return 3;
        }
        return 0;
    }
}
