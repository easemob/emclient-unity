//
//  EMOptions+Helper.m
//  im_flutter_sdk
//
//  Created by 杜洁鹏 on 2020/10/12.
//

#import "EMOptions+Helper.h"
#import "ChatHeaders.h"

@implementation EMOptions (Helper)
- (NSDictionary *)toJson {
    NSMutableDictionary *data = [NSMutableDictionary dictionary];
    data[@"appKey"] = self.appkey;
    data[@"appId"] = self.appId;
    data[@"debugMode"] = @(self.enableConsoleLog);
    data[@"requireDeliveryAck"] = @(self.enableDeliveryAck);
    data[@"sortMessageByServerTime"] = @(self.sortMessageByServerTime);
    data[@"acceptInvitationAlways"] = @(self.autoAcceptFriendInvitation);
    data[@"autoAcceptGroupInvitation"] = @(self.autoAcceptGroupInvitation);
    data[@"deleteMessagesAsExitGroup"] = @(self.deleteMessagesOnLeaveGroup);
    data[@"deleteMessagesAsExitRoom"] = @(self.deleteMessagesOnLeaveChatroom);
    data[@"isAutoDownload"] = @(self.autoDownloadThumbnail);
    data[@"isRoomOwnerLeaveAllowed"] = @(self.canChatroomOwnerLeave);
    data[@"serverTransfer"] = @(self.isAutoTransferMessageAttachments);
    data[@"usingHttpsOnly"] = @(self.usingHttpsOnly);
    data[@"pushConfig"] = @{@"pushConfig": @{@"apnsCertName": self.apnsCertName ?: @""}};
    data[@"enableDnsConfig"] = @(self.enableDnsConfig);
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wdeprecated-declarations"
    data[@"imPort"] = @(self.chatPort);
    data[@"imServer"] = self.chatServer;
#pragma clang diagnostic pop
    data[@"restServer"] = self.restServer;
    data[@"webSocketServer"] = self.webSocketServer;
    data[@"webSocketPort"] = @(self.webSocketPort);
    data[@"enableTLSConnection"] = @(self.enableTLSConnection);
    data[@"dnsUrl"] = self.dnsURL;
    data[@"areaCode"] = @(self.area);
    data[@"enableEmptyConversation"] = @(self.loadEmptyConversations);
    data[@"customOSType"] = @(self.customOSType);
    data[@"customDeviceName"] = self.customDeviceName;
    data[@"useReplacedMessageContents"] = @(self.useReplacedMessageContents);
    data[@"regardImportMsgAsRead"] = @(self.regardImportMessagesAsRead);
    data[@"includeSendMessageInMessageListener"] = @(self.includeSendMessageInMessageListener);
    data[@"loginCustomExt"] = self.loginExtensionInfo;
    data[@"enableChatroomConversation"] = @(self.enableChatroomConversation);
    data[@"enableUserInfo"] = @(self.enableUserInfo);
    data[@"dataSyncType"] = @((NSInteger)self.dataSyncType);
    data[@"dohVendor"] = @(self.dohVendor);
    data[@"userNtpServers"] = self.ntpServers;
    data[@"disconnectNotifyThreshold"] = @(self.disconnectNotifyThreshold);
    data[@"useAgoraChatDomain"] = @(self.useAgoraChatDomain);
    data[@"dedicatedDomain"] = self.dedicatedDomain;

    return data;
}

+ (EMOptions *)fromJson:(NSDictionary *)aJson {
    EMOptions *options = nil;
    if (aJson[@"appKey"] != nil && [aJson[@"appKey"] isKindOfClass:[NSString class]] && [aJson[@"appKey"] length] > 0) {
        options = [EMOptions optionsWithAppkey:aJson[@"appKey"]];
    } else {
        options = [EMOptions optionsWithAppId:aJson[@"appId"]];
    }

#if defined(USE_AGORACHAT_DOMAIN)
    options.useAgoraChatDomain = true;
#endif

    options.platform = EMSDKPlatformUnity;  // Unity platform = 3

    options.enableConsoleLog = [aJson[@"debugMode"] boolValue];
    options.enableDeliveryAck = [aJson[@"requireDeliveryAck"] boolValue];
    if (aJson[@"sortMessageByServerTime"] != nil) {
        options.sortMessageByServerTime = [aJson[@"sortMessageByServerTime"] boolValue];
    }
    options.autoAcceptFriendInvitation = [aJson[@"acceptInvitationAlways"] boolValue];
    options.autoAcceptGroupInvitation = [aJson[@"autoAcceptGroupInvitation"] boolValue];
    if (aJson[@"deleteMessagesAsExitGroup"] != nil) {
        options.deleteMessagesOnLeaveGroup = [aJson[@"deleteMessagesAsExitGroup"] boolValue];
    }
    if (aJson[@"deleteMessagesAsExitRoom"] != nil) {
        options.deleteMessagesOnLeaveChatroom = [aJson[@"deleteMessagesAsExitRoom"] boolValue];
    }
    if (aJson[@"isAutoDownload"] != nil) {
        options.autoDownloadThumbnail = [aJson[@"isAutoDownload"] boolValue];
    }
    if (aJson[@"isRoomOwnerLeaveAllowed"] != nil) {
        options.canChatroomOwnerLeave = [aJson[@"isRoomOwnerLeaveAllowed"] boolValue];
    }
    if (aJson[@"serverTransfer"] != nil) {
        options.isAutoTransferMessageAttachments = [aJson[@"serverTransfer"] boolValue];
    }
    if (aJson[@"usingHttpsOnly"] != nil) {
        options.usingHttpsOnly = [aJson[@"usingHttpsOnly"] boolValue];
    }
    if ([aJson[@"pushConfig"] isKindOfClass:[NSDictionary class]]) {
        options.apnsCertName = aJson[@"pushConfig"][@"apnsCertName"];
    }
    if (aJson[@"enableDnsConfig"] != nil) {
        options.enableDnsConfig = [aJson[@"enableDnsConfig"] boolValue];
    }
    if (!options.enableDnsConfig) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wdeprecated-declarations"
        if (aJson[@"imPort"] != nil && [aJson[@"imPort"] intValue] != 0) {
            options.chatPort = [aJson[@"imPort"] intValue];
        }
        if ([aJson[@"imServer"] isKindOfClass:[NSString class]] && [aJson[@"imServer"] length] > 0) {
            options.chatServer = aJson[@"imServer"];
        }
#pragma clang diagnostic pop
        if ([aJson[@"restServer"] isKindOfClass:[NSString class]] && [aJson[@"restServer"] length] > 0) {
            options.restServer = aJson[@"restServer"];
        }
        if ([aJson[@"webSocketServer"] isKindOfClass:[NSString class]] && [aJson[@"webSocketServer"] length] > 0) {
            options.webSocketServer = aJson[@"webSocketServer"];
        }
        if (aJson[@"webSocketPort"] != nil && [aJson[@"webSocketPort"] intValue] != 0) {
            options.webSocketPort = [aJson[@"webSocketPort"] intValue];
        }
        if (aJson[@"enableTLSConnection"] != nil) {
            options.enableTLSConnection = [aJson[@"enableTLSConnection"] boolValue];
        }
    } else {
        NSString *dnsUrl = aJson[@"dnsUrl"] ?: aJson[@"dnsURL"];
        if ([dnsUrl isKindOfClass:[NSString class]] && dnsUrl.length > 0) {
            options.dnsURL = dnsUrl;
        }
    }
    if (aJson[@"areaCode"] != nil) {
        options.area = [aJson[@"areaCode"] intValue];
    }
    if (aJson[@"enableEmptyConversation"] != nil) {
        options.loadEmptyConversations = [aJson[@"enableEmptyConversation"] boolValue];
    }
    NSString *deviceName = aJson[@"customDeviceName"] ?: aJson[@"deviceName"];
    if ([deviceName isKindOfClass:[NSString class]] && deviceName.length > 0) {
        options.customDeviceName = deviceName;
    }
    if (aJson[@"customOSType"] != nil) {
        options.customOSType = [aJson[@"customOSType"] intValue];
    }
    if (aJson[@"useReplacedMessageContents"] != nil) {
        options.useReplacedMessageContents = [aJson[@"useReplacedMessageContents"] boolValue];
    }
    if (aJson[@"regardImportMsgAsRead"] != nil) {
        options.regardImportMessagesAsRead = [aJson[@"regardImportMsgAsRead"] boolValue];
    }
    if (aJson[@"includeSendMessageInMessageListener"] != nil) {
        options.includeSendMessageInMessageListener = [aJson[@"includeSendMessageInMessageListener"] boolValue];
    }
    if ([aJson[@"loginCustomExt"] isKindOfClass:[NSString class]]) {
        options.loginExtensionInfo = aJson[@"loginCustomExt"];
    }
    if (aJson[@"enableChatroomConversation"] != nil) {
        options.enableChatroomConversation = [aJson[@"enableChatroomConversation"] boolValue];
    }
    if (aJson[@"enableUserInfo"] != nil) {
        options.enableUserInfo = [aJson[@"enableUserInfo"] boolValue];
    }
    if (aJson[@"dataSyncType"] != nil) {
        options.dataSyncType = (EMDataSyncType)[aJson[@"dataSyncType"] integerValue];
    }
    if (aJson[@"dohVendor"] != nil) {
        options.dohVendor = [aJson[@"dohVendor"] integerValue];
    }
    if ([aJson[@"userNtpServers"] isKindOfClass:[NSArray class]]) {
        options.ntpServers = aJson[@"userNtpServers"];
    }
    if (aJson[@"disconnectNotifyThreshold"] != nil) {
        options.disconnectNotifyThreshold = [aJson[@"disconnectNotifyThreshold"] integerValue];
    }
    if (aJson[@"useAgoraChatDomain"] != nil) {
        options.useAgoraChatDomain = [aJson[@"useAgoraChatDomain"] boolValue];
    }
    if ([aJson[@"dedicatedDomain"] isKindOfClass:[NSString class]] && [aJson[@"dedicatedDomain"] length] > 0) {
        options.dedicatedDomain = aJson[@"dedicatedDomain"];
    }
    // TODO(HIM-24453): wire autoFetchReactionLatestUsers once exposed on iOS EMOptions.

    return options;
}
@end
