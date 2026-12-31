package com.hyphenate.wrapper;

import com.hyphenate.EMError;
import com.hyphenate.chat.EMClient;
import com.hyphenate.chat.EMConnectionState;
import com.hyphenate.chat.EMDeviceInfo;
import com.hyphenate.chat.EMOptions;
import com.hyphenate.exceptions.HyphenateException;
import com.hyphenate.wrapper.callback.EMCommonCallback;
import com.hyphenate.wrapper.callback.EMCommonValueCallback;
import com.hyphenate.wrapper.callback.EMWrapperCallback;
import com.hyphenate.wrapper.helper.EMDeviceInfoHelper;
import com.hyphenate.wrapper.helper.EMOptionsHelper;
import com.hyphenate.wrapper.listeners.EMWrapperConnectionListener;
import com.hyphenate.wrapper.listeners.EMWrapperMultiDeviceListener;
import com.hyphenate.wrapper.util.DelegateTester;
import com.hyphenate.wrapper.util.EMHelper;
import com.hyphenate.wrapper.util.EMSDKMethod;

import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

import java.lang.reflect.Method;
import java.util.List;

public class EMClientWrapper extends EMBaseWrapper {

    public EMChatManagerWrapper chatManagerWrapper;
    public EMContactManagerWrapper contactManagerWrapper;
    public EMRoomManagerWrapper roomManagerWrapper;
    public EMGroupManagerWrapper groupManagerWrapper;
    public EMUserInfoManagerWrapper userInfoManagerWrapper;
    public EMPresenceManagerWrapper presenceManagerWrapper;
    public EMChatThreadManagerWrapper chatThreadManagerWrapper;
    public EMPushManagerWrapper pushManagerWrapper;
    public EMMessageManager messageManager;
    public EMConversationWrapper conversationWrapper;

    static EMClientWrapper clientWrapper;

    public EMWrapperConnectionListener wrapperConnectionListener;
    public EMWrapperMultiDeviceListener wrapperMultiDeviceListener;

    public static EMClientWrapper shared() {
        if (clientWrapper == null) {
            clientWrapper = new EMClientWrapper();
        }
        return clientWrapper;
    }

    public String onMethodCall(String method, JSONObject jsonObject, EMWrapperCallback callback) throws JSONException {
        String str = null;
        switch (method) {
            case EMSDKMethod.runDelegateTester:
                str = runDelegateTester();
                break;
            case EMSDKMethod.init:
                str = init(jsonObject, callback);
                break;
            case EMSDKMethod.loginWithToken:
                str = loginWithToken(jsonObject, callback);
                break;
            case EMSDKMethod.logout:
                str = logout(jsonObject, callback);
                break;
            case EMSDKMethod.changeAppKey:
                str = changeAppKey(jsonObject, callback);
                break;
            case EMSDKMethod.changeAppId:
                str = changeAppId(jsonObject, callback);
                break;
            case EMSDKMethod.uploadLog:
                str = uploadLog(callback);
                break;
            case EMSDKMethod.compressLogs:
                str = compressLogs(callback);
                break;
            case EMSDKMethod.getCurrentUser:
                str = getCurrentUser();
                break;
            case EMSDKMethod.getToken:
                str = getToken();
                break;
            case EMSDKMethod.isConnected:
                str = isConnected();
                break;
            case EMSDKMethod.connectionState:
                str = connectionState();
                break;
            case EMSDKMethod.getCorrectedTimestampMs:
                str = getCorrectedTimestampMs();
                break;
            case EMSDKMethod.renewToken:
                str = renewToken(jsonObject, callback);
                break;
            case EMSDKMethod.startCallback:
                break;
            case EMSDKMethod.kickDeviceWithToken:
                str = kickDeviceWithToken(jsonObject, callback);
                break;
            case EMSDKMethod.kickAllDevicesWithToken:
                str = kickAllDevicesWithToken(jsonObject, callback);
                break;
            case EMSDKMethod.getLoggedInDevicesFromServerWithToken:
                str = getLoggedInDevicesFromServerWithToken(jsonObject, callback);
                break;
            case "clearResource":
                break;
            default:
                super.onMethodCall(method, jsonObject, callback);
                break;
        }
        return str;
    }

    private String runDelegateTester() {
        DelegateTester.shared().startTest();
        return null;
    }

    private String init(JSONObject param, EMWrapperCallback callback) throws JSONException {
        JSONObject jo = param.getJSONObject("options");
        EMOptions options = EMOptionsHelper.fromJson(jo, EMWrapperHelper.context);
        EMClient.getInstance().init(EMWrapperHelper.context, options);
        EMClient.getInstance().setDebugMode(jo.optBoolean("debugMode", false));
        bindingManagers();
        registerEaseListener();
        onSuccess(null, callback);
        return EMHelper.getReturnJsonObject(0).toString();
    }

    private String changeAppKey(JSONObject param, EMWrapperCallback callback) throws JSONException {
        String appKey = param.getString("appKey");
        if (!isValidAppKey(appKey)) {
            onErrorCode(EMError.INVALID_PARAM, "App key is invalid", callback);
            return null;
        }
        asyncRunnable(() -> {
            try {
                EMClient.getInstance().changeAppkey(appKey);
                onSuccess(null, callback);
            } catch (HyphenateException e) {
                onError(e, callback);
            }
        });
        return null;
    }

    private String changeAppId(JSONObject param, EMWrapperCallback callback) throws JSONException {
        String appId = param.getString("appId");
        if (appId == null || appId.length() == 0) {
            onErrorCode(EMError.INVALID_PARAM, "AppId is invalid", callback);
            return null;
        }
        asyncRunnable(() -> {
            try {
                EMClient.getInstance().changeAppId(appId);
                onSuccess(null, callback);
            } catch (HyphenateException e) {
                onError(e, callback);
            }
        });
        return null;
    }

    // Same rule as desktop CheckAppKey: non-empty, '#' not at either end.
    private boolean isValidAppKey(String appKey) {
        if (appKey == null || appKey.length() == 0) {
            return false;
        }
        int pos = appKey.indexOf('#');
        return pos > 0 && pos < appKey.length() - 1;
    }

    private String loginWithToken(JSONObject param, EMWrapperCallback callback) throws JSONException {
        String username = param.optString("userId", "");
        String token = param.optString("token", "");
        EMClient.getInstance().loginWithToken(username, token, new EMCommonCallback(callback));
        return null;
    }

    private String logout(JSONObject param, EMWrapperCallback callback) throws JSONException {
        boolean unbindToken = param.optBoolean("unbindDeviceToken", false);
        // Note: Android SDK 5.3.0 public logout only takes (unbindToken, callback); waitServerAck is internal on doLogout.
        EMClient.getInstance().logout(unbindToken, new EMCommonCallback(callback));
        return null;
    }

    private String getCurrentUser() throws JSONException {
        return EMHelper.getReturnJsonObject(EMClient.getInstance().getCurrentUser()).toString();
    }

    private String getToken() throws JSONException {
        return EMHelper.getReturnJsonObject(EMClient.getInstance().getAccessToken()).toString();
    }

    private String isConnected() throws JSONException {
        return EMHelper.getReturnJsonObject(EMClient.getInstance().isConnected()).toString();
    }

    private String connectionState() throws JSONException {
        EMConnectionState state = EMClient.getInstance().getConnectionState();
        int value = state != null ? state.ordinal() : 0;
        return EMHelper.getReturnJsonObject(value).toString();
    }

    private String getCorrectedTimestampMs() throws JSONException {
        long ts = System.currentTimeMillis();
        try {
            Method method = EMClient.class.getDeclaredMethod("getCorrectedTimestampMs");
            method.setAccessible(true);
            Object ret = method.invoke(EMClient.getInstance());
            if (ret instanceof Long) {
                ts = (Long) ret;
            }
        } catch (Exception ignored) {
            // Fallback to local wall-clock timestamp if package-private method is inaccessible.
        }
        return EMHelper.getReturnJsonObject(ts).toString();
    }

    private String uploadLog(EMWrapperCallback callback) {
        EMClient.getInstance().uploadLog(new EMCommonCallback(callback));
        return null;
    }

    private String compressLogs(EMWrapperCallback callback) {
        asyncRunnable(() -> {
            try {
                String path = EMClient.getInstance().compressLogs();
                onSuccess(path, callback);
            } catch (HyphenateException e) {
                onError(e, callback);
            }
        });
        return null;
    }

    private String renewToken(JSONObject param, EMWrapperCallback callback) throws JSONException {
        String token = param.getString("token");
        EMClient.getInstance().renewToken(token, new EMCommonCallback(callback));
        return null;
    }

    private String kickDeviceWithToken(JSONObject param, EMWrapperCallback callback) throws JSONException {
        String userId = param.getString("userId");
        String token = param.getString("token");
        String resource = param.getString("resource");
        asyncRunnable(() -> {
            try {
                EMClient.getInstance().kickDeviceWithToken(userId, token, resource);
                onSuccess(null, callback);
            } catch (HyphenateException e) {
                onError(e, callback);
            }
        });
        return null;
    }

    private String kickAllDevicesWithToken(JSONObject param, EMWrapperCallback callback) throws JSONException {
        String username = param.getString("userId");
        String token = param.getString("token");

        asyncRunnable(() -> {
            try {
                EMClient.getInstance().kickAllDevicesWithToken(username, token);
                onSuccess(null, callback);
            } catch (HyphenateException e) {
                onError(e, callback);
            }
        });
        return null;
    }

    private String getLoggedInDevicesFromServerWithToken(JSONObject param, EMWrapperCallback callback) throws JSONException {
        String username = param.getString("userId");
        String token = param.getString("token");
        EMClient.getInstance().fetchLoggedInDevicesFromServerWithToken(username, token,
                new EMCommonValueCallback<List<EMDeviceInfo>>(callback) {
                    @Override
                    public void onSuccess(List<EMDeviceInfo> devices) {
                        JSONArray jsonArray = new JSONArray();
                        try {
                            if (devices != null) {
                                for (EMDeviceInfo info : devices) {
                                    jsonArray.put(EMDeviceInfoHelper.toJson(info));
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

    private void registerEaseListener() {
        if (wrapperConnectionListener != null) {
            EMClient.getInstance().removeConnectionListener(wrapperConnectionListener);
        }
        if (wrapperMultiDeviceListener != null) {
            EMClient.getInstance().removeMultiDeviceListener(wrapperMultiDeviceListener);
        }
        wrapperConnectionListener = new EMWrapperConnectionListener();
        wrapperMultiDeviceListener = new EMWrapperMultiDeviceListener();
        EMClient.getInstance().addConnectionListener(wrapperConnectionListener);
        EMClient.getInstance().addMultiDeviceListener(wrapperMultiDeviceListener);
    }

    private void bindingManagers() {
        if (chatManagerWrapper != null) {
            return;
        }
        chatManagerWrapper = new EMChatManagerWrapper();
        contactManagerWrapper = new EMContactManagerWrapper();
        roomManagerWrapper = new EMRoomManagerWrapper();
        groupManagerWrapper = new EMGroupManagerWrapper();
        userInfoManagerWrapper = new EMUserInfoManagerWrapper();
        presenceManagerWrapper = new EMPresenceManagerWrapper();
        chatThreadManagerWrapper = new EMChatThreadManagerWrapper();
        pushManagerWrapper = new EMPushManagerWrapper();
        messageManager = new EMMessageManager();
        conversationWrapper = new EMConversationWrapper();
    }
}
