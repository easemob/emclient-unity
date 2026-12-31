package com.hyphenate.wrapper.listeners;

import com.hyphenate.chat.EMUserInfo;
import com.hyphenate.chat.EMUserInfoManagerListener;
import com.hyphenate.wrapper.EMWrapperHelper;
import com.hyphenate.wrapper.helper.EMUserInfoHelper;
import com.hyphenate.wrapper.util.EMSDKMethod;
import com.hyphenate.wrapper.util.EMWrapperThreadUtil;

import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

import java.util.List;

public class EMWrapperUserInfoListener implements EMUserInfoManagerListener {
    @Override
    public void onSelfUserInfoUpdate(EMUserInfo userInfo) {
        if (userInfo == null) return;
        try {
            JSONObject data = EMUserInfoHelper.toJson(userInfo);
            if (data != null) {
                post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.userInfoListener, EMSDKMethod.onSelfUserInfoUpdate, data.toString()));
            }
        } catch (JSONException e) {
            e.printStackTrace();
        }
    }

    @Override
    public void onUserInfoUpdate(List<EMUserInfo> userInfoList) {
        if (userInfoList == null) return;
        JSONArray jsonArray = new JSONArray();
        try {
            for (EMUserInfo userInfo : userInfoList) {
                JSONObject item = EMUserInfoHelper.toJson(userInfo);
                if (item != null) {
                    jsonArray.put(item);
                }
            }
            post(() -> EMWrapperHelper.listener.onReceive(EMSDKMethod.userInfoListener, EMSDKMethod.onUserInfoUpdate, jsonArray.toString()));
        } catch (JSONException e) {
            e.printStackTrace();
        }
    }

    public void post(Runnable runnable) {
        EMWrapperThreadUtil.mainThreadExecute(runnable);
    }
}
