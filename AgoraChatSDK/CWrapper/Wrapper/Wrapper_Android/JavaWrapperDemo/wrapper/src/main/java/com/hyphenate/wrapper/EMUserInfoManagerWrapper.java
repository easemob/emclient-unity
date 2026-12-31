package com.hyphenate.wrapper;

import com.hyphenate.EMError;
import com.hyphenate.chat.EMClient;
import com.hyphenate.chat.EMUserInfo;
import com.hyphenate.exceptions.HyphenateException;
import com.hyphenate.wrapper.callback.EMCommonCallback;
import com.hyphenate.wrapper.callback.EMCommonValueCallback;
import com.hyphenate.wrapper.callback.EMWrapperCallback;
import com.hyphenate.wrapper.helper.EMUserInfoHelper;
import com.hyphenate.wrapper.listeners.EMWrapperUserInfoListener;
import com.hyphenate.wrapper.util.EMSDKMethod;

import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

import java.util.List;
import java.util.Map;

public class EMUserInfoManagerWrapper extends EMBaseWrapper {

    public EMWrapperUserInfoListener wrapperUserInfoListener;

    EMUserInfoManagerWrapper() {
        registerEaseListener();
    }

    public String onMethodCall(String method, JSONObject jsonObject, EMWrapperCallback callback) throws JSONException {
        String ret = null;
        if (EMSDKMethod.updateOwnUserInfo.equals(method)) {
            ret = updateOwnUserInfo(jsonObject, callback);
        } else if (EMSDKMethod.updateOwnUserInfoWithType.equals(method)) {
            ret = updateOwnUserInfoWithType(jsonObject, callback);
        } else if (EMSDKMethod.fetchUserInfoById.equals(method)) {
            ret = fetchUserInfoByUserId(jsonObject, callback);
        } else if (EMSDKMethod.fetchUserInfoByIdWithType.equals(method)) {
            ret = fetchUserInfoByIdWithType(jsonObject, callback);
        } else if (EMSDKMethod.subscribeUserInfo.equals(method)) {
            ret = subscribeUserInfo(jsonObject, callback);
        } else if (EMSDKMethod.unsubscribeUserInfo.equals(method)) {
            ret = unsubscribeUserInfo(jsonObject, callback);
        } else if (EMSDKMethod.fetchSubscribedUsers.equals(method)) {
            ret = fetchSubscribedUsers(callback);
        } else if (EMSDKMethod.getUserInfoFromLocal.equals(method)) {
            ret = getUserInfoFromLocal(jsonObject, callback);
        } else {
            ret = super.onMethodCall(method, jsonObject, callback);
        }
        return ret;
    }

    private String updateOwnUserInfo(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String username = EMClient.getInstance().getCurrentUser();
        if (username == null) {
            HyphenateException e = new HyphenateException(EMError.USER_NOT_LOGIN, "User not login");
            onError(e, callback);
            return null;
        }
        EMUserInfo userInfo = EMUserInfoHelper.fromJson(params.getJSONObject("userInfo"));
        userInfo.setUserId(username);
        asyncRunnable(() -> EMClient.getInstance().userInfoManager().updateOwnInfo(userInfo, new EMCommonValueCallback<>(callback)));
        return null;
    }

    private String updateOwnUserInfoWithType(JSONObject params, EMWrapperCallback callback) throws JSONException {
        int userInfoTypeInt = params.getInt("userInfoType");
        String userInfoTypeValue = params.getString("userInfoValue");
        EMUserInfo.EMUserInfoType userInfoType = getUserInfoTypeFromInt(userInfoTypeInt);

        asyncRunnable(() -> EMClient.getInstance().userInfoManager().updateOwnInfoByAttribute(userInfoType, userInfoTypeValue, new EMCommonValueCallback<>(callback)));
        return null;
    }

    private String fetchUserInfoByUserId(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String[] userIds = stringArrayFromJson(params.optJSONArray("userIds"));

        asyncRunnable(() -> {
            EMCommonValueCallback<Map<String, EMUserInfo>> callBack = new EMCommonValueCallback<Map<String, EMUserInfo>>(callback) {
                @Override
                public void onSuccess(Map<String, EMUserInfo> object) {
                    JSONObject jo = null;
                    try {
                        jo = generateMapFromMap(object);
                    } catch (JSONException e) {
                        e.printStackTrace();
                    } finally {
                        updateObject(jo);
                    }
                }
            };

            EMClient.getInstance().userInfoManager().fetchUserInfoByUserId(userIds, callBack);
        });
        return null;
    }

    private String fetchUserInfoByIdWithType(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String[] userIds = stringArrayFromJson(params.optJSONArray("userIds"));
        JSONArray userInfoTypeArray = params.getJSONArray("userInfoTypes");

        EMUserInfo.EMUserInfoType[] infoTypes = new EMUserInfo.EMUserInfoType[userInfoTypeArray.length()];
        for (int i = 0; i < userInfoTypeArray.length(); i++) {
            infoTypes[i] = getUserInfoTypeFromInt(userInfoTypeArray.getInt(i));
        }

        asyncRunnable(() -> {
            EMCommonValueCallback<Map<String, EMUserInfo>> callBack = new EMCommonValueCallback<Map<String, EMUserInfo>>(callback) {
                @Override
                public void onSuccess(Map<String, EMUserInfo> object) {
                    JSONObject jo = null;
                    try {
                        jo = generateMapFromMap(object);
                    } catch (JSONException e) {
                        e.printStackTrace();
                    } finally {
                        updateObject(jo);
                    }
                }
            };

            EMClient.getInstance().userInfoManager().fetchUserInfoByAttribute(userIds, infoTypes, callBack);
        });
        return null;
    }

    private String subscribeUserInfo(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String[] userIds = stringArrayFromJson(params.optJSONArray("userIds"));
        EMClient.getInstance().userInfoManager().subscribeUsersInfo(userIds, new EMCommonCallback(callback));
        return null;
    }

    private String unsubscribeUserInfo(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String[] userIds = stringArrayFromJson(params.optJSONArray("userIds"));
        EMClient.getInstance().userInfoManager().unsubscribeUsersInfo(userIds, new EMCommonCallback(callback));
        return null;
    }

    private String fetchSubscribedUsers(EMWrapperCallback callback) {
        EMClient.getInstance().userInfoManager().fetchSubscribedUsers(new EMCommonValueCallback<List<EMUserInfo>>(callback) {
            @Override
            public void onSuccess(List<EMUserInfo> object) {
                JSONArray jsonArray = new JSONArray();
                try {
                    if (object != null) {
                        for (EMUserInfo info : object) {
                            jsonArray.put(EMUserInfoHelper.toJson(info));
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

    private String getUserInfoFromLocal(JSONObject params, EMWrapperCallback callback) throws JSONException {
        String[] userIds = stringArrayFromJson(params.optJSONArray("userIds"));
        EMClient.getInstance().userInfoManager().getUserInfoWithUserIds(userIds, new EMCommonValueCallback<Map<String, EMUserInfo>>(callback) {
            @Override
            public void onSuccess(Map<String, EMUserInfo> object) {
                JSONObject jo = null;
                try {
                    jo = generateMapFromMap(object);
                } catch (JSONException e) {
                    e.printStackTrace();
                } finally {
                    updateObject(jo);
                }
            }
        });
        return null;
    }

    private String[] stringArrayFromJson(JSONArray array) throws JSONException {
        if (array == null) return new String[0];
        String[] result = new String[array.length()];
        for (int i = 0; i < array.length(); i++) {
            result[i] = array.getString(i);
        }
        return result;
    }

    JSONObject generateMapFromMap(Map<String, EMUserInfo> aMap) throws JSONException {
        JSONObject jsonObject = new JSONObject();
        if (aMap != null) {
            for (Map.Entry<String, EMUserInfo> entry : aMap.entrySet()) {
                jsonObject.put(entry.getKey(), EMUserInfoHelper.toJson(entry.getValue()));
            }
        }
        return jsonObject;
    }

    private EMUserInfo.EMUserInfoType getUserInfoTypeFromInt(int value) {
        switch (value) {
            case 0:
                return EMUserInfo.EMUserInfoType.NICKNAME;
            case 1:
                return EMUserInfo.EMUserInfoType.AVATAR_URL;
            case 2:
                return EMUserInfo.EMUserInfoType.EMAIL;
            case 3:
                return EMUserInfo.EMUserInfoType.PHONE;
            case 4:
                return EMUserInfo.EMUserInfoType.GENDER;
            case 5:
                return EMUserInfo.EMUserInfoType.SIGN;
            case 6:
                return EMUserInfo.EMUserInfoType.BIRTH;
            case 100:
                return EMUserInfo.EMUserInfoType.EXT;
            default:
                throw new IllegalStateException("Unexpected value: " + value);
        }
    }

    private void registerEaseListener() {
        wrapperUserInfoListener = new EMWrapperUserInfoListener();
        EMClient.getInstance().userInfoManager().addUserInfoManagerListener(wrapperUserInfoListener);
    }
}
