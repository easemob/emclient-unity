package com.hyphenate.wrapper;

import com.hyphenate.EMCallBack;
import com.hyphenate.EMError;
import com.hyphenate.chat.EMAudioParams;
import com.hyphenate.chat.EMClient;
import com.hyphenate.chat.EMConversation;
import com.hyphenate.chat.EMCursorResult;
import com.hyphenate.chat.EMFetchMessageOption;
import com.hyphenate.chat.EMGroupReadReceipt;
import com.hyphenate.chat.EMLanguage;
import com.hyphenate.chat.EMMessage;
import com.hyphenate.chat.EMMessageBody;
import com.hyphenate.chat.EMMessageReaction;
import com.hyphenate.chat.EMMessageReadReceipt;
import com.hyphenate.chat.EMMessageSearchOption;
import com.hyphenate.chat.EMPageResult;
import com.hyphenate.chat.EMSearchServerMessageResult;
import com.hyphenate.exceptions.HyphenateException;
import com.hyphenate.wrapper.callback.EMCommonCallback;
import com.hyphenate.wrapper.callback.EMCommonValueCallback;
import com.hyphenate.wrapper.callback.EMWrapperCallback;
import com.hyphenate.wrapper.helper.EMAudioParamsHelper;
import com.hyphenate.wrapper.helper.EMConversationHelper;
import com.hyphenate.wrapper.helper.EMCursorResultHelper;
import com.hyphenate.wrapper.helper.EMFetchMessageOptionHelper;
import com.hyphenate.wrapper.helper.EMLanguageHelper;
import com.hyphenate.wrapper.helper.EMMessageBodyHelper;
import com.hyphenate.wrapper.helper.EMMessageHelper;
import com.hyphenate.wrapper.helper.EMMessageReactionHelper;
import com.hyphenate.wrapper.helper.EMMessageReceiptHelper;
import com.hyphenate.wrapper.helper.EMMessageSearchOptionHelper;
import com.hyphenate.wrapper.helper.EMPageResultHelper;
import com.hyphenate.wrapper.helper.HyphenateExceptionHelper;
import com.hyphenate.wrapper.listeners.EMWrapperMessageListener;
import com.hyphenate.wrapper.util.EMHelper;
import com.hyphenate.wrapper.util.EMSDKMethod;

import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;

public class EMChatManagerWrapper extends EMBaseWrapper {

    public EMWrapperMessageListener emWrapperMessageListener;

    EMChatManagerWrapper() {
        registerEaseListener();
    }

    public String onMethodCall(String method, JSONObject jsonObject, EMWrapperCallback callback) throws JSONException {
        String ret = null;
        if (EMSDKMethod.sendMessage.equals(method)) {
            ret = sendMessage(jsonObject, callback);
        } else if (EMSDKMethod.resendMessage.equals(method)) {
            ret = resendMessage(jsonObject, callback);
        } else if (EMSDKMethod.recallMessage.equals(method)) {
            ret = recallMessage(jsonObject, callback);
        } else if (EMSDKMethod.getConversation.equals(method)) {
            ret = getConversation(jsonObject, callback);
        } else if (EMSDKMethod.getThreadConversation.equals(method)) {
            ret = getThreadConversation(jsonObject, callback);
        } else if (EMSDKMethod.getUnreadMessageCount.equals(method)) {
            ret = getUnreadMessageCount(jsonObject, callback);
        } else if (EMSDKMethod.getMessagesCount.equals(method)) {
            ret = getMessageCount(jsonObject, callback);
        } else if (EMSDKMethod.updateChatMessage.equals(method)) {
            ret = updateChatMessage(jsonObject, callback);
        } else if (EMSDKMethod.downloadAttachment.equals(method)) {
            ret = downloadAttachment(jsonObject, callback);
        } else if (EMSDKMethod.downloadThumbnail.equals(method)) {
            ret = downloadThumbnail(jsonObject, callback);
        } else if (EMSDKMethod.downloadMessageAttachment.equals(method)) {
            ret = downloadMessageAttachment(jsonObject, callback);
        } else if (EMSDKMethod.importMessages.equals(method)) {
            ret = importMessages(jsonObject, callback);
        } else if (EMSDKMethod.getConversationsFromDB.equals(method)) {
            ret = getConversationsFromDB(jsonObject, callback);
        } else if (EMSDKMethod.pinConversation.equals(method)) {
            ret = pinConversation(jsonObject, callback);
        } else if (EMSDKMethod.deleteConversation.equals(method)) {
            ret = deleteConversation(jsonObject, callback);
        } else if (EMSDKMethod.deleteConversations.equals(method)) {
            ret = deleteConversations(jsonObject, callback);
        } else if (EMSDKMethod.searchChatMsgFromDBWithScope.equals(method)) {
            ret = searchChatMsgFromDBWithScope(jsonObject, callback);
        } else if (EMSDKMethod.getMessage.equals(method)) {
            ret = getMessage(jsonObject, callback);
        } else if (EMSDKMethod.sendMessageReadReceipts.equals(method)) {
            ret = sendMessageReadReceipts(jsonObject, callback);
        } else if (EMSDKMethod.clearConversationUnreadMessageCount.equals(method)) {
            ret = clearConversationUnreadMessageCount(jsonObject, callback);
        } else if (EMSDKMethod.clearAllConversationUnreadMessageCount.equals(method)) {
            ret = clearAllConversationUnreadMessageCount(callback);
        } else if (EMSDKMethod.getGroupMessageReadReceipts.equals(method)) {
            ret = getGroupMessageReadReceipts(jsonObject, callback);
        } else if (EMSDKMethod.fetchGroupMessageReadReceipts.equals(method)) {
            ret = fetchGroupMessageReadReceipts(jsonObject, callback);
        } else if (EMSDKMethod.deleteRemoteConversation.equals(method)) {
            ret = deleteRemoteConversation(jsonObject, callback);
        } else if (EMSDKMethod.deleteMessagesBeforeTimestamp.equals(method)) {
            ret = deleteMessagesBefore(jsonObject, callback);
        } else if (EMSDKMethod.removeEarlierHistoryMessages.equals(method)) {
            ret = removeEarlierHistoryMessages(jsonObject, callback);
        } else if (EMSDKMethod.translateMessage.equals(method)) {
            ret = translateMessage(jsonObject, callback);
        } else if (EMSDKMethod.fetchSupportedLanguages.equals(method)) {
            ret = fetchSupportedLanguages(jsonObject, callback);
        } else if (EMSDKMethod.voiceMessageToText.equals(method)) {
            ret = voiceMessageToText(jsonObject, callback);
        } else if (EMSDKMethod.voiceFileToText.equals(method)) {
            ret = voiceFileToText(jsonObject, callback);
        } else if (EMSDKMethod.searchServerMessages.equals(method)) {
            ret = searchServerMessages(jsonObject, callback);
        } else if (EMSDKMethod.cleanConversationsMemoryCache.equals(method)) {
            ret = cleanConversationsMemoryCache();
        } else if (EMSDKMethod.addReaction.equals(method)) {
            ret = addReaction(jsonObject, callback);
        } else if (EMSDKMethod.removeReaction.equals(method)) {
            ret = removeReaction(jsonObject, callback);
        } else if (EMSDKMethod.fetchReactionList.equals(method)) {
            ret = fetchReactionList(jsonObject, callback);
        } else if (EMSDKMethod.fetchReactionDetail.equals(method)) {
            ret = fetchReactionDetail(jsonObject, callback);
        } else if (EMSDKMethod.loadConversationMessagesWithKeyword.equals(method)) {
            ret = loadConversationMessagesWithKeyword(jsonObject, callback);
        } else if (EMSDKMethod.removeMessagesFromServerWithMsgIds.equals(method)) {
            ret = removeMessagesFromServerWithMsgIds(jsonObject, callback);
        } else if (EMSDKMethod.removeMessagesFromServerWithTs.equals(method)) {
            ret = removeMessagesFromServerWithTs(jsonObject, callback);
        } else if (EMSDKMethod.fetchHistoryMessagesBy.equals(method)) {
            ret = fetchHistoryMessagesBy(jsonObject, callback);
        } else if (EMSDKMethod.modifyMessage.equals(method)) {
            ret = modifyMessage(jsonObject, callback);
        } else if (EMSDKMethod.modifyMessageWithExt.equals(method)) {
            ret = modifyMessageWithExt(jsonObject, callback);
        } else if (EMSDKMethod.downloadCombineMessages.equals(method)) {
            ret = downloadCombineMessages(jsonObject, callback);
        } else if (EMSDKMethod.markConversations.equals(method)) {
            ret = markConversations(jsonObject, callback);
        } else if (EMSDKMethod.deleteAllMessagesAndConversations.equals(method)) {
            ret = deleteAllMessagesAndConversations(jsonObject, callback);
        } else if (EMSDKMethod.pinMessage.equals(method)) {
            ret = pinMessage(jsonObject, callback);
        } else if (EMSDKMethod.getPinnedMessagesFromServer.equals(method)) {
            ret = getPinnedMessagesFromServer(jsonObject, callback);
        } else if (EMSDKMethod.loadMessages.equals(method)) {
            ret = loadMessages(jsonObject, callback);
        } else if (EMSDKMethod.addReactionV2.equals(method)
                || EMSDKMethod.updateReactionV2.equals(method)
                || EMSDKMethod.removeReactionV2.equals(method)
                || EMSDKMethod.fetchReactionListV2.equals(method)
                || EMSDKMethod.fetchReactionLatestUsersV2.equals(method)
                || EMSDKMethod.fetchReactionDetailV2.equals(method)) {
            // TODO(HIM-24453): Wire to Android SDK 5.3.0 Reaction V2 APIs when available.
            onErrorCode(EMError.GENERAL_ERROR, "Reaction V2 requires Android SDK 5.3.0 Reaction V2 support", callback);
        } else if (EMSDKMethod.getLocalReactionSummaryV2.equals(method)) {
            // TODO(HIM-24453): Wire to Android SDK 5.3.0 Reaction V2 local summary API when available.
            JSONObject jo = new JSONObject();
            jo.put("ret", JSONObject.NULL);
            ret = jo.toString();
        } else if (EMSDKMethod.getLocalOwnReactionsV2.equals(method)) {
            // TODO(HIM-24453): Wire to Android SDK 5.3.0 Reaction V2 local own reactions API when available.
            JSONObject jo = new JSONObject();
            jo.put("known", false);
            jo.put("ret", new JSONArray());
            ret = jo.toString();
        } else if (EMSDKMethod.getOwnReactionStateV2.equals(method)) {
            // TODO(HIM-24453): Wire to Android SDK 5.3.0 Reaction V2 local own state API when available.
            ret = EMHelper.getReturnJsonObject(0).toString();
        } else {
            super.onMethodCall(method, jsonObject, callback);
        }
        return ret;
    }

    private String sendMessage(JSONObject params, EMWrapperCallback callback) throws JSONException {
        final EMMessage msg = EMMessageHelper.fromJson(params);
        msg.setMessageStatusCallback(new EMCallBack() {
            @Override
            public void onSuccess() {
                JSONObject jo = new JSONObject();
                try {
                    jo.put("ret", EMMessageHelper.toJson(msg));
                    callback.onSuccess(jo.toString());
                } catch (JSONException e) {
                    e.printStackTrace();
                }
            }

            @Override
            public void onError(int code, String error) {
                HyphenateException e = new HyphenateException(code, error);
                callback.onError(HyphenateExceptionHelper.toJson(e));
            }

            @Override
            public void onProgress(int progress, String status) {
                callback.onProgress(progress);
            }
        });
        asyncRunnable(() -> EMClient.getInstance().chatManager().sendMessage(msg));
        return EMHelper.getReturnJsonObject(EMMessageHelper.toJson(msg)).toString();
    }

    private String resendMessage(JSONObject params, EMWrapperCallback callback) throws JSONException {
        EMMessage tempMsg = EMMessageHelper.fromJson(params);
        EMMessage msg = EMClient.getInstance().chatManager().getMessage(tempMsg.getMsgId());
        if (msg == null) {
            onErrorCode(EMError.MESSAGE_INVALID, "Message not found", callback);
            return null;
        }
        msg.setMessageStatusCallback(new EMCallBack() {
            @Override
            public void onSuccess() {
                JSONObject jo = new JSONObject();
                try {
                    jo.put("ret", EMMessageHelper.toJson(msg));
                    callback.onSuccess(jo.toString());
                } catch (JSONException e) {
                    e.printStackTrace();
                }
            }

            @Override
            public void onError(int code, String error) {
                HyphenateException e = new HyphenateException(code, error);
                callback.onError(HyphenateExceptionHelper.toJson(e));
            }

            @Override
            public void onProgress(int progress, String status) {
                callback.onProgress(progress);
            }
        });
        asyncRunnable(() -> EMClient.getInstance().chatManager().sendMessage(msg));
        return EMHelper.getReturnJsonObject(EMMessageHelper.toJson(msg)).toString();
    }

    private String sendMessageReadReceipts(JSONObject params, EMWrapperCallback callback) throws JSONException {
        List<String> msgIds = EMHelper.stringListFromJsonArray(params.optJSONArray("msgIds"));
        List<EMMessage> messages = new ArrayList<>();
        for (String msgId : msgIds) {
            EMMessage msg = EMClient.getInstance().chatManager().getMessage(msgId);
            if (msg != null) {
                messages.add(msg);
            }
        }
        if (messages.isEmpty()) {
            onErrorCode(EMError.MESSAGE_INVALID, "No valid messages found", callback);
            return null;
        }
        EMClient.getInstance().chatManager().asyncSendMessageReadReceipts(messages, new EMCommonCallback(callback));
        return null;
    }

    private String clearConversationUnreadMessageCount(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String convId = params.getString("convId");
        EMClient.getInstance().chatManager().asyncClearConversationUnreadMessageCount(convId, new EMCommonCallback(callback));
        return null;
    }

    private String clearAllConversationUnreadMessageCount(EMWrapperCallback callback) {
        EMClient.getInstance().chatManager().asyncClearAllConversationUnreadMessageCount(new EMCommonCallback(callback));
        return null;
    }

    private String getGroupMessageReadReceipts(JSONObject params, EMWrapperCallback callback) throws JSONException {
        List<String> msgIds = EMHelper.stringListFromJsonArray(params.optJSONArray("msgIds"));
        List<EMMessage> messages = new ArrayList<>();
        for (String msgId : msgIds) {
            EMMessage msg = EMClient.getInstance().chatManager().getMessage(msgId);
            if (msg != null) {
                messages.add(msg);
            }
        }
        if (messages.isEmpty()) {
            onErrorCode(EMError.MESSAGE_INVALID, "No valid messages found", callback);
            return null;
        }
        EMClient.getInstance().chatManager().asyncGetGroupMessageReadReceipts(messages,
                new EMCommonValueCallback<List<EMMessageReadReceipt>>(callback) {
                    @Override
                    public void onSuccess(List<EMMessageReadReceipt> receipts) {
                        JSONArray jsonArray = new JSONArray();
                        try {
                            if (receipts != null) {
                                for (EMMessageReadReceipt receipt : receipts) {
                                    jsonArray.put(EMMessageReceiptHelper.toJson(receipt));
                                }
                            }
                        } catch (JSONException e) {
                            e.printStackTrace();
                        } finally {
                            updateObject(jsonArray);
                        }
                    }
                });
        return null;
    }

    private String fetchGroupMessageReadReceipts(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String msgId = params.getString("msgId");
        String ackId = params.optString("ackId", "");
        int pageSize = params.optInt("pageSize", 20);

        EMCommonValueCallback<EMCursorResult<EMGroupReadReceipt>> callBack = new EMCommonValueCallback<EMCursorResult<EMGroupReadReceipt>>(callback) {
            @Override
            public void onSuccess(EMCursorResult<EMGroupReadReceipt> result) {
                JSONObject jsonObject = null;
                try {
                    jsonObject = EMCursorResultHelper.toJson(result);
                } catch (JSONException e) {
                    e.printStackTrace();
                } finally {
                    updateObject(jsonObject);
                }
            }
        };

        EMClient.getInstance().chatManager().asyncFetchGroupMessageReadReceipts(msgId, pageSize, ackId, callBack);
        return null;
    }

    private String recallMessage(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String msgId = params.getString("msgId");
        String ext = params.optString("ext", "");

        asyncRunnable(() -> {
            try {
                EMMessage msg = EMClient.getInstance().chatManager().getMessage(msgId);
                if (msg != null) {
                    EMClient.getInstance().chatManager().recallMessage(msg, ext);
                    onSuccess(null, callback);
                } else {
                    onError(new HyphenateException(EMError.MESSAGE_INVALID, "The message was not found"), callback);
                }
            } catch (HyphenateException e) {
                onError(e, callback);
            }
        });

        return null;
    }

    private String getMessage(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String msgId = params.getString("msgId");
        EMMessage msg = EMClient.getInstance().chatManager().getMessage(msgId);
        return EMHelper.getReturnJsonObject(EMMessageHelper.toJson(msg)).toString();
    }

    private String getConversation(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String conId = params.getString("convId");
        boolean createIfNeed = params.optBoolean("createIfNeed", true);
        EMConversation.EMConversationType type = EMConversationHelper.typeFromInt(params.getInt("convType"));

        EMConversation conversation = EMClient.getInstance().chatManager().getConversation(conId, type, createIfNeed);
        return EMHelper.getReturnJsonObject(EMConversationHelper.toJson(conversation)).toString();
    }

    private String getThreadConversation(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String conId = params.getString("convId");
        EMConversation conversation = EMClient.getInstance().chatManager().getConversation(conId, EMConversation.EMConversationType.GroupChat, true, true);
        return EMHelper.getReturnJsonObject(EMConversationHelper.toJson(conversation)).toString();
    }

    private String getUnreadMessageCount(JSONObject params, EMWrapperCallback callback) throws JSONException {
        int count = EMClient.getInstance().chatManager().getUnreadMessageCount();
        return EMHelper.getReturnJsonObject(count).toString();
    }

    private String getMessageCount(JSONObject params, EMWrapperCallback callback) throws JSONException {
        EMClient.getInstance().chatManager().asyncGetMessageCount(new EMCommonValueCallback<Integer>(callback) {
            @Override
            public void onSuccess(Integer object) {
                JSONObject jo = new JSONObject();
                try {
                    jo.put("ret", object);
                    super.updateObject(jo);
                } catch (JSONException e) {
                    e.printStackTrace();
                }
            }
        });
        return null;
    }

    private String updateChatMessage(JSONObject params, EMWrapperCallback callback) throws JSONException {
        JSONObject msgJson = params.has("message") ? params.getJSONObject("message") : params;
        EMMessage msg = EMMessageHelper.fromJson(msgJson);
        boolean ret = EMClient.getInstance().chatManager().updateMessage(msg);
        return EMHelper.getReturnJsonObject(ret).toString();
    }

    private String importMessages(JSONObject params, EMWrapperCallback callback) throws JSONException {
        JSONArray ary = params.getJSONArray("list");
        List<EMMessage> messages = new ArrayList<>();
        for (int i = 0; i < ary.length(); i++) {
            JSONObject obj = ary.getJSONObject(i);
            messages.add(EMMessageHelper.fromJson(obj));
        }
        asyncRunnable(() -> {
            EMClient.getInstance().chatManager().importMessages(messages);
            onSuccess(null, callback);
        });

        return null;
    }

    private String downloadAttachment(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String msgId = params.getString("msgId");
        final EMMessage msg = EMClient.getInstance().chatManager().getMessage(msgId);
        if (msg == null) {
            onErrorCode(EMError.MESSAGE_INVALID, "Message not found", callback);
            return null;
        }
        EMClient.getInstance().chatManager().downloadAttachment(msg, new EMCommonCallback(callback));
        return null;
    }

    private String downloadThumbnail(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String msgId = params.getString("msgId");
        final EMMessage msg = EMClient.getInstance().chatManager().getMessage(msgId);
        if (msg == null) {
            onErrorCode(EMError.MESSAGE_INVALID, "Message not found", callback);
            return null;
        }
        EMClient.getInstance().chatManager().downloadThumbnail(msg, new EMCommonCallback(callback));
        return null;
    }

    private String downloadMessageAttachment(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String msgId = params.getString("msgId");
        int downloadType = params.optInt("downloadType", 0);
        final EMMessage msg = EMClient.getInstance().chatManager().getMessage(msgId);
        if (msg == null) {
            onErrorCode(EMError.MESSAGE_INVALID, "Message not found", callback);
            return null;
        }
        EMCommonCallback commonCallback = new EMCommonCallback(callback);
        if (downloadType == 1) {
            EMClient.getInstance().chatManager().downloadBigImage(msg, commonCallback);
        } else if (downloadType == 2) {
            EMClient.getInstance().chatManager().downloadThumbnail(msg, commonCallback);
        } else {
            EMClient.getInstance().chatManager().downloadAttachment(msg, commonCallback);
        }
        return null;
    }

    private String getConversationsFromDB(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String cursor = params != null ? params.optString("cursor", "") : "";
        int count = params != null ? params.optInt("count", 20) : 20;
        EMClient.getInstance().chatManager().asyncGetConversationsFromDB(cursor, count,
                new EMCommonValueCallback<EMCursorResult<EMConversation>>(callback) {
                    @Override
                    public void onSuccess(EMCursorResult<EMConversation> object) {
                        JSONObject jo = null;
                        try {
                            jo = EMCursorResultHelper.toJson(object);
                        } catch (JSONException e) {
                            e.printStackTrace();
                        } finally {
                            updateObject(jo);
                        }
                    }
                });
        return null;
    }

    private String pinConversation(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String convId = params.optString("convId");
        boolean isPin = params.optBoolean("isPinned");
        EMClient.getInstance().chatManager().asyncPinConversation(convId, isPin, new EMCommonCallback(callback));
        return null;
    }

    private String deleteConversation(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String conId = params.getString("convId");
        boolean isDelete = params.optBoolean("deleteMessages", true);
        EMClient.getInstance().chatManager().deleteConversation(conId, isDelete);
        return null;
    }

    private String deleteConversations(JSONObject params, EMWrapperCallback callback) throws JSONException {
        List<String> convIds = EMHelper.stringListFromJsonArray(params.optJSONArray("convIds"));
        boolean isDeleteMessages = params.optBoolean("isDeleteMessages", true);
        EMClient.getInstance().chatManager().asyncDeleteConversations(convIds, isDeleteMessages, new EMCommonCallback(callback));
        return null;
    }

    private String searchChatMsgFromDBWithScope(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String keywords = params.getString("keywords");
        long timeStamp = params.getLong("timestamp");
        int count = params.getInt("count");
        String from = params.optString("from", "");
        EMConversation.EMSearchDirection direction = searchDirectionFromInt(params.getInt("direction"));
        EMConversation.EMMessageSearchScope scope = EMMode.searchScopeFromInt(params.getInt("scope"));
        asyncRunnable(() -> {
            List<EMMessage> msgList = EMClient.getInstance().chatManager().searchMsgFromDB(keywords, timeStamp, count,
                    from, direction, scope);
            JSONArray messages = new JSONArray();
            try {
                if (msgList != null) {
                    for (EMMessage msg : msgList) {
                        messages.put(EMMessageHelper.toJson(msg));
                    }
                }
            } catch (JSONException e) {
                e.printStackTrace();
            } finally {
                onSuccess(messages, callback);
            }
        });
        return null;
    }

    private String deleteRemoteConversation(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String conversationId = params.has("convId") ? params.getString("convId") : params.getString("conversationId");
        int convTypeInt = params.has("convType") ? params.getInt("convType") : params.getInt("conversationType");
        boolean isDeleteRemoteMessage = params.has("isDeleteServerMessages")
                ? params.getBoolean("isDeleteServerMessages")
                : params.optBoolean("isDeleteRemoteMessage", false);
        EMConversation.EMConversationType type = typeFromInt(convTypeInt);
        EMClient.getInstance().chatManager().deleteConversationFromServer(conversationId, type, isDeleteRemoteMessage, new EMCommonCallback(callback));
        return null;
    }

    private String deleteMessagesBefore(JSONObject params, EMWrapperCallback callback) throws JSONException {
        long timestamp = params.getLong("timestamp");
        EMClient.getInstance().chatManager().deleteMessagesBeforeTimestamp(timestamp, new EMCommonCallback(callback));
        return null;
    }

    private String removeEarlierHistoryMessages(JSONObject params, EMWrapperCallback callback) {
        onErrorCode(EMError.OPERATION_UNSUPPORTED, "removeEarlierHistoryMessages is not supported in Android SDK 5.3.0", callback);
        return null;
    }

    private String translateMessage(JSONObject params, EMWrapperCallback callback) throws JSONException {
        EMMessage msg = EMMessageHelper.fromJson(params.getJSONObject("message"));
        List<String> list = new ArrayList<>();
        if (params.has("languages")) {
            JSONArray array = params.getJSONArray("languages");
            for (int i = 0; i < array.length(); i++) {
                list.add(array.getString(i));
            }
        }
        EMClient.getInstance().chatManager().translateMessage(msg, list, new EMCommonValueCallback<EMMessage>(callback) {
            @Override
            public void onSuccess(EMMessage object) {
                JSONObject jsonObject = null;
                try {
                    jsonObject = EMMessageHelper.toJson(object);
                } catch (JSONException e) {
                    e.printStackTrace();
                } finally {
                    updateObject(jsonObject);
                }
            }
        });
        return null;
    }

    private String fetchSupportedLanguages(JSONObject params, EMWrapperCallback callback) throws JSONException {
        EMClient.getInstance().chatManager().fetchSupportLanguages(new EMCommonValueCallback<List<EMLanguage>>(callback) {
            @Override
            public void onSuccess(List<EMLanguage> object) {
                JSONArray list = new JSONArray();
                try {
                    if (object != null) {
                        for (EMLanguage language : object) {
                            list.put(EMLanguageHelper.toJson(language));
                        }
                    }
                } catch (JSONException e) {
                    e.printStackTrace();
                } finally {
                    updateObject(list);
                }
            }
        });
        return null;
    }

    private String voiceMessageToText(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String msgId = params.getString("msgId");
        EMMessage msg = EMClient.getInstance().chatManager().getMessage(msgId);
        if (msg == null) {
            onErrorCode(EMError.MESSAGE_INVALID, "Message not found", callback);
            return null;
        }
        EMClient.getInstance().chatManager().voiceMessageToText(msg, new EMCommonValueCallback<>(callback));
        return null;
    }

    private String voiceFileToText(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String filePath = params.optString("filePath", "");
        EMAudioParams audioParams = null;
        if (params.has("audioParams") && !params.isNull("audioParams")) {
            audioParams = EMAudioParamsHelper.fromJson(params.getJSONObject("audioParams"));
        }
        EMClient.getInstance().chatManager().voiceFileToText(filePath, audioParams, new EMCommonValueCallback<>(callback));
        return null;
    }

    private String searchServerMessages(JSONObject params, EMWrapperCallback callback) throws JSONException {
        JSONObject optionJson = params.optJSONObject("option");
        EMMessageSearchOption option = EMMessageSearchOptionHelper.fromJson(optionJson);
        int pageSize = params.optInt("pageSize", 20);
        int pageNum = params.optInt("pageNum", 1);

        EMClient.getInstance().chatManager().asyncSearchMessagesFromServer(option, pageSize, pageNum,
                new EMCommonValueCallback<EMPageResult<EMSearchServerMessageResult>>(callback) {
                    @Override
                    public void onSuccess(EMPageResult<EMSearchServerMessageResult> object) {
                        JSONObject jsonObject = null;
                        try {
                            jsonObject = EMPageResultHelper.toJson(object);
                        } catch (JSONException e) {
                            e.printStackTrace();
                        } finally {
                            updateObject(jsonObject);
                        }
                    }
                });
        return null;
    }

    private String cleanConversationsMemoryCache() {
        EMClient.getInstance().chatManager().cleanConversationsMemoryCache();
        return null;
    }

    private String addReaction(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String reaction = params.getString("reaction");
        String msgId = params.getString("msgId");
        EMClient.getInstance().chatManager().asyncAddReaction(msgId, reaction, new EMCommonCallback(callback));
        return null;
    }

    private String removeReaction(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String reaction = params.getString("reaction");
        String msgId = params.getString("msgId");
        EMClient.getInstance().chatManager().asyncRemoveReaction(msgId, reaction, new EMCommonCallback(callback));
        return null;
    }

    private String fetchReactionList(JSONObject params, EMWrapperCallback callback) throws JSONException {
        List<String> msgIds = new ArrayList<>();
        JSONArray ja = params.getJSONArray("msgIds");
        for (int i = 0; i < ja.length(); i++) {
            msgIds.add(ja.getString(i));
        }
        String groupId = null;
        if (params.has("groupId")) {
            groupId = params.getString("groupId");
        }
        EMMessage.ChatType type = EMMessage.ChatType.Chat;
        String sType = params.getString("type");
        if (sType.equals("chat")) {
            type = EMMessage.ChatType.Chat;
        } else {
            type = EMMessage.ChatType.GroupChat;
        }
        EMClient.getInstance().chatManager().asyncGetReactionList(msgIds, type, groupId, new EMCommonValueCallback<Map<String, List<EMMessageReaction>>>(callback) {
            @Override
            public void onSuccess(Map<String, List<EMMessageReaction>> object) {
                JSONObject jo = new JSONObject();
                try {
                    if (object != null) {
                        for (Map.Entry<String, List<EMMessageReaction>> entry : object.entrySet()) {
                            List<EMMessageReaction> list = entry.getValue();
                            JSONArray jsonArray = new JSONArray();
                            for (int i = 0; i < list.size(); i++) {
                                jsonArray.put(EMMessageReactionHelper.toJson(list.get(i)));
                            }
                            jo.put(entry.getKey(), jsonArray);
                        }
                    }
                } catch (JSONException e) {
                    e.printStackTrace();
                } finally {
                    updateObject(jo);
                }
            }
        });
        return null;
    }

    private String loadConversationMessagesWithKeyword(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String keywords = params.getString("keywords");
        long timestamp = params.getLong("timestamp");
        String from = null;
        if (params.has("from")) {
            from = params.getString("from");
        }
        int directionInt = params.getInt("direction");
        int scopeInt = params.getInt("scope");

        EMConversation.EMSearchDirection direction = directionInt == 0
                ? EMConversation.EMSearchDirection.UP : EMConversation.EMSearchDirection.DOWN;
        EMConversation.EMMessageSearchScope scope = EMMode.searchScopeFromInt(scopeInt);

        EMClient.getInstance().chatManager().asyncLoadConversationMessagesWithKeyword(
                keywords, timestamp, from, direction, scope,
                new EMCommonValueCallback<Map<String, List<String>>>(callback) {
                    @Override
                    public void onSuccess(Map<String, List<String>> object) {
                        JSONObject jo = new JSONObject();
                        try {
                            if (object != null) {
                                for (Map.Entry<String, List<String>> entry : object.entrySet()) {
                                    JSONArray jsonArray = new JSONArray();
                                    for (String msgId : entry.getValue()) {
                                        jsonArray.put(msgId);
                                    }
                                    jo.put(entry.getKey(), jsonArray);
                                }
                            }
                        } catch (JSONException e) {
                            e.printStackTrace();
                        } finally {
                            updateObject(jo);
                        }
                    }

                    @Override
                    public void onError(int code, String error) {
                        HyphenateException e = new HyphenateException(code, error);
                        callback.onError(HyphenateExceptionHelper.toJson(e));
                    }
                });
        return null;
    }

    private String fetchReactionDetail(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String msgId = params.getString("msgId");
        String reaction = params.getString("reaction");
        String cursor = null;
        if (params.has("cursor")) {
            cursor = params.getString("cursor");
        }
        int pageSize = params.getInt("pageSize");
        EMClient.getInstance().chatManager().asyncGetReactionDetail(msgId, reaction, cursor, pageSize, new EMCommonValueCallback<EMCursorResult<EMMessageReaction>>(callback) {
            @Override
            public void onSuccess(EMCursorResult<EMMessageReaction> object) {
                JSONObject jsonObject = null;
                try {
                    jsonObject = EMCursorResultHelper.toJson(object);
                } catch (JSONException e) {
                    e.printStackTrace();
                } finally {
                    updateObject(jsonObject);
                }
            }
        });
        return null;
    }

    private String removeMessagesFromServerWithMsgIds(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String conversationId = params.getString("convId");
        EMConversation.EMConversationType type = EMConversationHelper.typeFromInt(params.getInt("convType"));
        EMConversation conversation = EMClient.getInstance().chatManager().getConversation(conversationId, type, true);

        JSONArray jsonArray = params.getJSONArray("msgIds");
        ArrayList<String> msgIds = new ArrayList<>();
        for (int i = 0; i < jsonArray.length(); i++) {
            msgIds.add(jsonArray.getString(i));
        }

        conversation.removeMessagesFromServer(msgIds, new EMCommonCallback(callback));
        return null;
    }

    private String removeMessagesFromServerWithTs(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String conversationId = params.getString("convId");
        EMConversation.EMConversationType type = EMConversationHelper.typeFromInt(params.getInt("convType"));
        EMConversation conversation = EMClient.getInstance().chatManager().getConversation(conversationId, type, true);
        long timestamp = params.optLong("timestamp", 0);
        conversation.removeMessagesFromServer(timestamp, new EMCommonCallback(callback));
        return null;
    }

    private String fetchHistoryMessagesBy(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String conversationId = params.getString("convId");
        EMConversation.EMConversationType type = EMConversationHelper.typeFromInt(params.getInt("convType"));
        String cursor = params.optString("cursor");
        int pageSize = params.optInt("pageSize");
        EMFetchMessageOption option = null;
        if (params.has("options")) {
            option = EMFetchMessageOptionHelper.fromJson(params.getJSONObject("options"));
        }

        EMClient.getInstance().chatManager().asyncFetchHistoryMessages(conversationId, type, pageSize, cursor, option, new EMCommonValueCallback<EMCursorResult<EMMessage>>(callback) {
            @Override
            public void onSuccess(EMCursorResult<EMMessage> object) {
                JSONObject jsonObject = null;
                try {
                    jsonObject = EMCursorResultHelper.toJson(object);
                    updateObject(jsonObject);
                } catch (JSONException e) {
                    e.printStackTrace();
                }
            }
        });
        return null;
    }

    private String modifyMessage(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String msgId = params.optString("msgId");
        JSONObject bodyJson = params.optJSONObject("body");
        EMMessageBody body = EMMessageBodyHelper.bodyFromJson(bodyJson);
        EMClient.getInstance().chatManager().asyncModifyMessage(msgId, body, null, new EMCommonValueCallback<EMMessage>(callback) {
            @Override
            public void onSuccess(EMMessage object) {
                JSONObject jsonObject = null;
                try {
                    jsonObject = EMMessageHelper.toJson(object);
                    updateObject(jsonObject);
                } catch (JSONException e) {
                    e.printStackTrace();
                }
            }
        });
        return null;
    }

    private String modifyMessageWithExt(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String msgId = params.optString("msgId");

        EMMessageBody body = null;
        if (params.has("body") && !params.isNull("body")) {
            body = EMMessageBodyHelper.bodyFromJson(params.optJSONObject("body"));
        }

        Map<String, Object> ext = null;
        if (params.has("attributes") && !params.isNull("attributes")) {
            ext = EMMessageHelper.extFromJson(params.optJSONObject("attributes"));
        }

        EMClient.getInstance().chatManager().asyncModifyMessage(msgId, body, ext, new EMCommonValueCallback<EMMessage>(callback) {
            @Override
            public void onSuccess(EMMessage object) {
                JSONObject jsonObject = null;
                try {
                    jsonObject = EMMessageHelper.toJson(object);
                    updateObject(jsonObject);
                } catch (JSONException e) {
                    e.printStackTrace();
                }
            }
        });
        return null;
    }

    private String downloadCombineMessages(JSONObject params, EMWrapperCallback callback) throws JSONException {
        EMMessage msg = EMMessageHelper.fromJson(params.optJSONObject("msg"));
        EMClient.getInstance().chatManager().downloadAndParseCombineMessage(msg, new EMCommonValueCallback<List<EMMessage>>(callback) {
            @Override
            public void onSuccess(List<EMMessage> messages) {
                JSONArray jsonArray = new JSONArray();
                try {
                    if (messages != null) {
                        for (EMMessage m : messages) {
                            jsonArray.put(EMMessageHelper.toJson(m));
                        }
                    }
                    updateObject(jsonArray);
                } catch (JSONException e) {
                    e.printStackTrace();
                }
            }
        });
        return null;
    }

    private String markConversations(JSONObject params, EMWrapperCallback callback) throws JSONException {
        List<String> convIds = EMHelper.stringListFromJsonArray(params.getJSONArray("convIds"));
        boolean isMarked = params.optBoolean("isMarked");
        EMConversation.EMMarkType mark = EMMode.markTypeFromInt(params.optInt("mark"));
        if (isMarked) {
            EMClient.getInstance().chatManager().asyncAddConversationMark(convIds, mark, new EMCommonCallback(callback));
        } else {
            EMClient.getInstance().chatManager().asyncRemoveConversationMark(convIds, mark, new EMCommonCallback(callback));
        }
        return null;
    }

    private String deleteAllMessagesAndConversations(JSONObject params, EMWrapperCallback callback) throws JSONException {
        boolean clearServerData = params.optBoolean("clearServerData");
        EMClient.getInstance().chatManager().asyncDeleteAllMsgsAndConversations(clearServerData, new EMCommonCallback(callback));
        return null;
    }

    private String pinMessage(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String msgId = params.optString("msgId");
        boolean isPinned = params.optBoolean("isPinned");
        if (isPinned) {
            EMClient.getInstance().chatManager().asyncPinMessage(msgId, new EMCommonCallback(callback));
        } else {
            EMClient.getInstance().chatManager().asyncUnPinMessage(msgId, new EMCommonCallback(callback));
        }
        return null;
    }

    private String getPinnedMessagesFromServer(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String convId = params.getString("convId");
        EMClient.getInstance().chatManager().asyncGetPinnedMessagesFromServer(convId, new EMCommonValueCallback<List<EMMessage>>(callback) {
            @Override
            public void onSuccess(List<EMMessage> messages) {
                JSONArray jsonArray = new JSONArray();
                try {
                    if (messages != null) {
                        for (EMMessage msg : messages) {
                            jsonArray.put(EMMessageHelper.toJson(msg));
                        }
                    }
                    updateObject(jsonArray);
                } catch (JSONException e) {
                    e.printStackTrace();
                }
            }
        });
        return null;
    }

    private String loadMessages(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String convId = params.getString("convId");
        List<String> msgIds = EMHelper.stringListFromJsonArray(params.getJSONArray("msgIds"));
        EMClient.getInstance().chatManager().asyncLoadMessages(msgIds, convId, new EMCommonValueCallback<List<EMMessage>>(callback) {
            @Override
            public void onSuccess(List<EMMessage> messages) {
                JSONArray jsonArray = new JSONArray();
                try {
                    if (messages != null) {
                        for (EMMessage msg : messages) {
                            jsonArray.put(EMMessageHelper.toJson(msg));
                        }
                    }
                    updateObject(jsonArray);
                } catch (JSONException e) {
                    e.printStackTrace();
                }
            }

            @Override
            public void onError(int code, String error) {
                HyphenateException e = new HyphenateException(code, error);
                callback.onError(HyphenateExceptionHelper.toJson(e));
            }
        });
        return null;
    }

    private void registerEaseListener() {
        emWrapperMessageListener = new EMWrapperMessageListener();
        EMClient.getInstance().chatManager().addConversationListener(emWrapperMessageListener);
        EMClient.getInstance().chatManager().addMessageListener(emWrapperMessageListener);
    }

    private EMConversation.EMSearchDirection searchDirectionFromInt(int intType) {
        if (intType == 0) {
            return EMConversation.EMSearchDirection.UP;
        } else if (intType == 1) {
            return EMConversation.EMSearchDirection.DOWN;
        } else {
            return EMConversation.EMSearchDirection.UP;
        }
    }

    private EMConversation.EMConversationType typeFromInt(int intType) {
        if (intType == 0) {
            return EMConversation.EMConversationType.Chat;
        } else if (intType == 1) {
            return EMConversation.EMConversationType.GroupChat;
        } else {
            return EMConversation.EMConversationType.ChatRoom;
        }
    }
}
