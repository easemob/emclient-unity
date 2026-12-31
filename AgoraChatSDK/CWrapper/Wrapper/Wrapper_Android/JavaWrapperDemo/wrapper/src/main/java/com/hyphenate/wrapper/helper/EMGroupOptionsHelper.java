package com.hyphenate.wrapper.helper;

import com.hyphenate.chat.EMGroupConfigs;
import com.hyphenate.chat.EMGroupManager;

import org.json.JSONException;
import org.json.JSONObject;

import java.util.EnumSet;

public class EMGroupOptionsHelper {
    public static EMGroupConfigs fromJson(JSONObject json) throws JSONException {
        EMGroupConfigs configs = new EMGroupConfigs();
        if (json == null) return configs;
        configs.isPublic = json.optBoolean("isPublic", false);
        configs.joinApprovalRequired = json.optBoolean("joinApprovalRequired", false);
        configs.allowInvites = json.optBoolean("allowInvites", false);
        configs.maxUsers = json.optInt("maxCount", 200);
        configs.inviteNeedConfirm = json.optBoolean("inviteNeedConfirm", false);
        if (json.has("ext") && !json.isNull("ext")) {
            configs.extField = json.optString("ext", null);
        }
        return configs;
    }

    public static JSONObject toJson(EMGroupConfigs configs) throws JSONException {
        if (configs == null) return null;
        JSONObject data = new JSONObject();
        data.put("isPublic", configs.isPublic);
        data.put("joinApprovalRequired", configs.joinApprovalRequired);
        data.put("allowInvites", configs.allowInvites);
        data.put("maxCount", configs.maxUsers);
        data.put("inviteNeedConfirm", configs.inviteNeedConfirm);
        data.put("ext", configs.extField);
        return data;
    }

    public static EnumSet<EMGroupManager.EMGroupConfigsType> configTypesFromMask(int mask) {
        EnumSet<EMGroupManager.EMGroupConfigsType> types = EnumSet.noneOf(EMGroupManager.EMGroupConfigsType.class);
        if ((mask & EMGroupManager.EMGroupConfigsType.IS_PUBLIC.getValue()) != 0) {
            types.add(EMGroupManager.EMGroupConfigsType.IS_PUBLIC);
        }
        if ((mask & EMGroupManager.EMGroupConfigsType.JOIN_APPROVAL_REQUIRED.getValue()) != 0) {
            types.add(EMGroupManager.EMGroupConfigsType.JOIN_APPROVAL_REQUIRED);
        }
        if ((mask & EMGroupManager.EMGroupConfigsType.ALLOW_INVITES.getValue()) != 0) {
            types.add(EMGroupManager.EMGroupConfigsType.ALLOW_INVITES);
        }
        if ((mask & EMGroupManager.EMGroupConfigsType.MAX_USERS.getValue()) != 0) {
            types.add(EMGroupManager.EMGroupConfigsType.MAX_USERS);
        }
        if ((mask & EMGroupManager.EMGroupConfigsType.INVITE_NEED_CONFIRM.getValue()) != 0) {
            types.add(EMGroupManager.EMGroupConfigsType.INVITE_NEED_CONFIRM);
        }
        if ((mask & EMGroupManager.EMGroupConfigsType.EXT.getValue()) != 0) {
            types.add(EMGroupManager.EMGroupConfigsType.EXT);
        }
        return types;
    }
}
