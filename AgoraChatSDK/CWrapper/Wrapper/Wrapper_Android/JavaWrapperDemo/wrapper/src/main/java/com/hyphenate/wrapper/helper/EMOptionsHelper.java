package com.hyphenate.wrapper.helper;

import android.content.Context;

import com.hyphenate.chat.EMOptions;
import com.hyphenate.chat.EMOptions.EMSDKPlatform;
import com.hyphenate.push.EMPushConfig;
import com.hyphenate.wrapper.BuildConfig;
import com.hyphenate.wrapper.util.EMHelper;

import org.json.JSONException;
import org.json.JSONObject;

import java.util.List;

public class EMOptionsHelper {
    public static EMOptions fromJson(JSONObject json, Context context) throws JSONException {
        EMOptions options = new EMOptions();
        String appKey = json.optString("appKey", "");
        if (!appKey.isEmpty()) {
            options.setAppKey(appKey);
        }
        String appId = json.optString("appId", "");
        if (!appId.isEmpty()) {
            options.setAppId(appId);
        }

        if (json.has("useAgoraChatDomain")) {
            options.setUseAgoraChatDomain(json.optBoolean("useAgoraChatDomain") || BuildConfig.UseAgoraChatDomain);
        } else if (BuildConfig.UseAgoraChatDomain) {
            options.setUseAgoraChatDomain(true);
        }

        options.setSDKPlatform(EMSDKPlatform.EMSDKPlatformUnity);

        if (json.has("requireDeliveryAck")) {
            options.setRequireDeliveryAck(json.optBoolean("requireDeliveryAck"));
        }
        if (json.has("sortMessageByServerTime")) {
            options.setSortMessageByServerTime(json.optBoolean("sortMessageByServerTime", true));
        }
        if (json.has("acceptInvitationAlways")) {
            options.setAcceptInvitationAlways(json.optBoolean("acceptInvitationAlways"));
        }
        if (json.has("autoAcceptGroupInvitation")) {
            options.setAutoAcceptGroupInvitation(json.optBoolean("autoAcceptGroupInvitation"));
        }
        if (json.has("deleteMessagesAsExitGroup")) {
            options.setDeleteMessagesAsExitGroup(json.optBoolean("deleteMessagesAsExitGroup", true));
        }
        if (json.has("deleteMessagesAsExitRoom")) {
            options.setDeleteMessagesAsExitChatRoom(json.optBoolean("deleteMessagesAsExitRoom", true));
        }
        if (json.has("isAutoDownload")) {
            options.setAutoDownloadThumbnail(json.optBoolean("isAutoDownload", true));
        }
        if (json.has("isRoomOwnerLeaveAllowed")) {
            options.allowChatroomOwnerLeave(json.optBoolean("isRoomOwnerLeaveAllowed", true));
        }
        if (json.has("serverTransfer")) {
            options.setAutoTransferMessageAttachments(json.optBoolean("serverTransfer", true));
        }
        if (json.has("areaCode")) {
            options.setAreaCode(areaCodeFromInt(json.optInt("areaCode", -1)));
        }
        if (json.has("usingHttpsOnly")) {
            options.setUsingHttpsOnly(json.optBoolean("usingHttpsOnly", true));
        }

        boolean enableDnsConfig = json.optBoolean("enableDnsConfig", true);
        options.enableDNSConfig(enableDnsConfig);
        if (!enableDnsConfig) {
            if (json.has("imPort") && json.optInt("imPort", 0) != 0) {
                options.setImPort(json.optInt("imPort"));
            }
            if (json.has("imServer") && !json.optString("imServer", "").isEmpty()) {
                options.setIMServer(json.optString("imServer"));
            }
            if (json.has("restServer") && !json.optString("restServer", "").isEmpty()) {
                options.setRestServer(json.optString("restServer"));
            }
            if (json.has("dnsUrl") && !json.optString("dnsUrl", "").isEmpty()) {
                options.setDnsUrl(json.optString("dnsUrl"));
            }
        }

        if (json.has("webSocketServer") && !json.optString("webSocketServer", "").isEmpty()) {
            options.setWebSocketServer(json.optString("webSocketServer"));
        }
        if (json.has("webSocketPort") && json.optInt("webSocketPort", 0) != 0) {
            options.setWebSocketPort(json.optInt("webSocketPort"));
        }
        if (json.has("enableTLSConnection")) {
            options.setEnableTLSConnection(json.optBoolean("enableTLSConnection", false));
        }
        if (json.has("dedicatedDomain") && !json.optString("dedicatedDomain", "").isEmpty()) {
            options.setDedicatedDomain(json.optString("dedicatedDomain"));
        }
        if (json.has("enableEmptyConversation")) {
            options.setLoadEmptyConversations(json.optBoolean("enableEmptyConversation"));
        }
        if (json.has("useReplacedMessageContents")) {
            options.setUseReplacedMessageContents(json.optBoolean("useReplacedMessageContents"));
        }
        String customDeviceName = json.has("customDeviceName")
                ? json.optString("customDeviceName", "")
                : json.optString("deviceName", "");
        if (!customDeviceName.isEmpty()) {
            options.setCustomDeviceName(customDeviceName);
        }
        if (json.has("customOSType")) {
            int customOSType = json.optInt("customOSType", -1);
            if (customOSType >= 1 && customOSType <= 100) {
                options.setCustomOSPlatform(customOSType);
            }
        }
        if (json.has("regardImportMsgAsRead")) {
            options.setRegardImportedMsgAsRead(json.optBoolean("regardImportMsgAsRead"));
        }
        if (json.has("includeSendMessageInMessageListener")) {
            options.setIncludeSendMessageInMessageListener(json.optBoolean("includeSendMessageInMessageListener"));
        }
        if (json.has("loginCustomExt")) {
            String loginCustomExt = json.optString("loginCustomExt", "");
            if (!loginCustomExt.isEmpty()) {
                options.setLoginCustomExt(loginCustomExt);
            }
        }
        if (json.has("enableChatroomConversation")) {
            options.setEnableChatroomConversation(json.optBoolean("enableChatroomConversation", false));
        }
        if (json.has("enableUserInfo")) {
            options.setEnableUserInfo(json.optBoolean("enableUserInfo", false));
        }
        if (json.has("dataSyncType")) {
            int syncMask = json.optInt("dataSyncType", EMOptions.EMDataSyncType.CONVERSATIONS.getValue());
            options.setDataSyncType(EMOptions.EMDataSyncType.fromNativeMask(syncMask));
        }
        if (json.has("dohVendor")) {
            options.setDohVendor(json.optInt("dohVendor", 0));
        }
        if (json.has("userNtpServers") && !json.isNull("userNtpServers")) {
            List<String> ntpServers = EMHelper.stringListFromJsonArray(json.getJSONArray("userNtpServers"));
            if (!ntpServers.isEmpty()) {
                options.setNtpServers(ntpServers);
            }
        }
        if (json.has("disconnectNotifyThreshold")) {
            options.setDisconnectNotifyThreshold(json.optInt("disconnectNotifyThreshold", 10));
        }
        // TODO(HIM-24453): autoFetchReactionLatestUsers requires Android SDK 5.3.0 Reaction V2 support.

        if (json.has("pushConfig")) {
            EMPushConfig.Builder builder = new EMPushConfig.Builder(context);
            JSONObject pushConfig = json.getJSONObject("pushConfig");
            if (pushConfig.optBoolean("enableMiPush")) {
                builder.enableMiPush(pushConfig.getString("miAppId"), pushConfig.getString("miAppKey"));
            }
            if (pushConfig.optBoolean("enableFCM")) {
                builder.enableFCM(pushConfig.getString("fcmId"));
            }
            if (pushConfig.optBoolean("enableOppoPush")) {
                builder.enableOppoPush(pushConfig.getString("oppoAppKey"), pushConfig.getString("oppoAppSecret"));
            }
            if (pushConfig.optBoolean("enableHWPush")) {
                builder.enableHWPush();
            }
            if (pushConfig.optBoolean("enableMeiZuPush")) {
                builder.enableMeiZuPush(pushConfig.getString("mzAppId"), pushConfig.getString("mzAppKey"));
            }
            if (pushConfig.optBoolean("enableVivoPush")) {
                builder.enableVivoPush(false);
            }
            options.setPushConfig(builder.build());
        }
        return options;
    }

    private static EMOptions.AreaCode areaCodeFromInt(int code) {
        switch (code) {
            case 1: return EMOptions.AreaCode.CN;
            case 2: return EMOptions.AreaCode.NA;
            case 4: return EMOptions.AreaCode.EU;
            case 8: return EMOptions.AreaCode.AS;
            case 16: return EMOptions.AreaCode.JP;
            case 32: return EMOptions.AreaCode.IN;
            case -1:
            default:
                return EMOptions.AreaCode.GLOB;
        }
    }
}
