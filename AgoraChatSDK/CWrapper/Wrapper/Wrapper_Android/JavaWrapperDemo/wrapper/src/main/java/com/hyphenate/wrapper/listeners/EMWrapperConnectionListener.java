package com.hyphenate.wrapper.listeners;

import com.hyphenate.EMConnectionListener;
import com.hyphenate.chat.EMLoginExtensionInfo;
import com.hyphenate.chat.EMOptions;
import com.hyphenate.wrapper.EMWrapperHelper;
import com.hyphenate.wrapper.util.EMSDKMethod;
import com.hyphenate.wrapper.util.EMWrapperThreadUtil;

import org.json.JSONException;
import org.json.JSONObject;

public class EMWrapperConnectionListener implements EMConnectionListener {

    @Override
    public void onConnected() {
        post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onConnected, null));
    }

    @Override
    public void onDisconnected(int errorCode) {
        if (errorCode == 216) {
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onChangedImPwd, null));
        } else if (errorCode == 214) {
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onLoginTooManyDevice, null));
        } else if (errorCode == 217) {
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onKickedByOtherDevice, null));
        } else if (errorCode == 202) {
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onAuthFailed, null));
        } else if (errorCode == 220 || errorCode == 206) {
            // Handled in onLogout with EMLoginExtensionInfo
        } else if (errorCode == 207) {
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onRemovedFromServer, null));
        } else if (errorCode == 305) {
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onForbidByServer, null));
        } else if (errorCode == 8) {
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onAppActiveNumberReachLimitation, null));
        } else {
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onDisconnected, null));
        }
    }

    @Override
    public void onDatabaseOpened(String username) {
        try {
            JSONObject jo = new JSONObject();
            jo.put("username", username != null ? username : "");
            jo.put("code", 0);
            jo.put("desc", "");
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onDatabaseOpened, jo.toString()));
        } catch (JSONException ignored) {
        }
    }

    @Override
    public void onTokenExpired() {
        post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onTokenExpired, null));
    }

    @Override
    public void onTokenWillExpire() {
        post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onTokenWillExpire, null));
    }

    @Override
    public void onOfflineMessageSyncStart() {
        post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onOfflineMessageSyncStart, null));
    }

    @Override
    public void onOfflineMessageSyncFinish() {
        post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onOfflineMessageSyncFinish, null));
    }

    @Override
    public void onDataSyncStart(EMOptions.EMDataSyncType type) {
        try {
            JSONObject jo = new JSONObject();
            jo.put("type", type != null ? type.getValue() : 0);
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onSyncDataStart, jo.toString()));
        } catch (JSONException ignored) {
        }
    }

    @Override
    public void onDataSyncFinish(EMOptions.EMDataSyncType type, int errorCode) {
        try {
            JSONObject jo = new JSONObject();
            jo.put("type", type != null ? type.getValue() : 0);
            jo.put("code", errorCode);
            jo.put("desc", "");
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onSyncDataFinished, jo.toString()));
        } catch (JSONException ignored) {
        }
    }

    @Override
    public void onLogout(int code, EMLoginExtensionInfo info) {
        if (code == 206 || code == 220) {
            try {
                JSONObject jo = new JSONObject();
                jo.put("deviceName", info != null ? info.getDeviceInfo() : "");
                jo.put("ext", info != null ? info.getDeviceExt() : "");
                post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.connectionListener, EMSDKMethod.onLoggedOtherDevice, jo.toString()));
            } catch (JSONException ignored) {
            }
        }
    }

    public void post(Runnable runnable) {
        EMWrapperThreadUtil.mainThreadExecute(runnable);
    }
}
