//
//  EMClientWrapper.m
//  wrapper
//
//  Created by 杜洁鹏 on 2022/11/15.
//

#import "EMClientWrapper.h"
#import "ChatHeaders.h"
#import "EMOptions+Helper.h"
#import "EMWrapperHelper.h"
#import "EMDeviceConfig+Helper.h"
#import "EMConversation+Helper.h"
#import "EMHelper.h"
#import "EMUtil.h"

#import "DelegateTester.h"


@interface EMClientWrapper ()

@end

@implementation EMClientWrapper

+ (EMClientWrapper *)shared {
    static EMClientWrapper *wrapper_;
    static dispatch_once_t onceToken;
    dispatch_once(&onceToken, ^{
        wrapper_ = [[EMClientWrapper alloc] init];
    });

    return wrapper_;
}


- (instancetype)init {
    if (self = [super init]) {

    }

    return self;
}

- (NSString *)onMethodCall:(NSString *)method
                    params:(NSDictionary *)params
                  callback:(EMWrapperCallback *)callback
{
    NSString *ret = nil;
    if ([method isEqualToString:runDelegateTester]) {
        return [self runDelegateTester];
    } else if ([method isEqualToString:init]) {
        return [self sdkInit:params callback:callback];
    } else if ([method isEqualToString:loginWithToken]) {
        return [self loginWithToken:params callback:callback];
    } else if ([method isEqualToString:logout]) {
        return [self logout:params callback:callback];
    } else if ([method isEqualToString:changeAppKey]) {
        return [self changeAppKey:params callback:callback];
    } else if ([method isEqualToString:changeAppId]) {
        return [self changeAppId:params callback:callback];
    } else if ([method isEqualToString:uploadLog]) {
        return [self uploadLog:params callback:callback];
    } else if ([method isEqualToString:compressLogs]) {
        return [self compressLogs:params callback:callback];
    } else if ([method isEqualToString:getCurrentUser]) {
        return [self getCurrentUser:params callback:callback];
    } else if ([method isEqualToString:getToken]) {
        return [self getToken:params callback:callback];
    } else if ([method isEqualToString:isConnected]) {
        return [self isConnected:params callback:callback];
    } else if ([method isEqualToString:connectionState]) {
        return [self connectionState:params callback:callback];
    } else if ([method isEqualToString:getCorrectedTimestampMs]) {
        return [self getCorrectedTimestampMs:params callback:callback];
    } else if ([method isEqualToString:renewToken]) {
        return [self renewToken:params callback:callback];
    } else if ([method isEqualToString:startCallback]) {
        return nil;
    } else if ([method isEqualToString:clearResource]) {
        return nil;
    } else if ([method isEqualToString:kickDeviceWithToken]) {
        return [self kickDeviceWithToken:params callback:callback];
    } else if ([method isEqualToString:kickAllDevicesWithToken]) {
        return [self kickAllDevicesWithToken:params callback:callback];
    } else if ([method isEqualToString:getLoggedInDevicesFromServerWithToken]) {
        return [self getLoggedInDevicesFromServerWithToken:params callback:callback];
    } else {
        [super onMethodCall:method params:params callback:callback];
    }

    return ret;
}


- (NSString *)runDelegateTester {
    [DelegateTester.shared startTest];
    return nil;
}

- (NSString *)sdkInit:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    NSDictionary *jo = params[@"options"];
    EMOptions *options = [EMOptions fromJson:jo];
    EMError *err = [EMClient.sharedClient initializeSDKWithOptions:options];
    if (err != nil) {
        return [[EMHelper getReturnJsonObject:@(err.code)] toJsonString];
    }
    [self bindingManagers];
    [self registerEaseListener];
    [self wrapperCallback:callback error:nil object:nil];
    return [[EMHelper getReturnJsonObject:@(0)] toJsonString];
}

- (NSString *)changeAppKey:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    NSString *appKey = params[@"appKey"];
    EMError *e = [EMClient.sharedClient changeAppkey:appKey];
    [self wrapperCallback:callback error:e object:nil];
    return nil;
}

- (NSString *)changeAppId:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    NSString *appId = params[@"appId"];
    EMError *e = [EMClient.sharedClient changeAppId:appId];
    [self wrapperCallback:callback error:e object:nil];
    return nil;
}

- (NSString *)loginWithToken:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    NSString *userId = params[@"userId"] ?: @"";
    NSString *token = params[@"token"] ?: @"";
    __weak EMBaseManager *weakSelf = self;
    [EMClient.sharedClient loginWithUsername:userId
                                       token:token
                                  completion:^(NSString * _Nonnull aUsername, EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];
    return nil;
}

- (NSString *)logout:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    BOOL unbind = [params[@"unbindDeviceToken"] boolValue];
    __weak EMBaseManager *weakSelf = self;
    [EMClient.sharedClient logout:unbind completion:^(EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];
    return nil;
}

- (NSString *)getCurrentUser:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    return [[EMHelper getReturnJsonObject:EMClient.sharedClient.currentUsername] toJsonString];
}

- (NSString *)getToken:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    return [[EMHelper getReturnJsonObject:EMClient.sharedClient.accessUserToken] toJsonString];
}

- (NSString *)isConnected:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    BOOL connected = (EMClient.sharedClient.connectionState == EMConnectionConnected);
    return [[EMHelper getReturnJsonObject:@(connected)] toJsonString];
}

- (NSString *)connectionState:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    // C# ConnectionState: Disconnected = 0, Connecting = 1, Connected = 2
    // iOS EMConnectionState: EMConnectionConnected = 0, EMConnectionDisconnected = 1, EMConnectionConnecting = 2
    int state = 0;
    switch (EMClient.sharedClient.connectionState) {
        case EMConnectionConnected:
            state = 2;
            break;
        case EMConnectionConnecting:
            state = 1;
            break;
        case EMConnectionDisconnected:
        default:
            state = 0;
            break;
    }
    return [[EMHelper getReturnJsonObject:@(state)] toJsonString];
}

- (NSString *)getCorrectedTimestampMs:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    // TODO(iOS 5.3.0): replace with EMClient NTP corrected timestamp API once exposed in iOS SDK.
    long long nowMs = (long long)([[NSDate date] timeIntervalSince1970] * 1000.0);
    return [[EMHelper getReturnJsonObject:@(nowMs)] toJsonString];
}

- (NSString *)uploadLog:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    __weak EMBaseManager *weakSelf = self;
    [EMClient.sharedClient uploadDebugLogToServerWithCompletion:^(EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];
    return nil;
}

- (NSString *)compressLogs:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    __weak EMBaseManager *weakSelf = self;
    [EMClient.sharedClient getLogFilesPathWithCompletion:^(NSString * _Nullable aPath, EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:aPath];
    }];
    return nil;
}

- (NSString *)renewToken:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    NSString *token = params[@"token"] ?: @"";
    __weak EMBaseManager *weakSelf = self;
    [EMClient.sharedClient renewToken:token completion:^(EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];
    return nil;
}

- (NSString *)kickDeviceWithToken:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    NSString *userId = params[@"userId"];
    NSString *token = params[@"token"];
    NSString *resource = params[@"resource"];
    __weak EMBaseManager *weakSelf = self;
    [EMClient.sharedClient kickDeviceWithUserId:userId
                                          token:token
                                       resource:resource
                                     completion:^(EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];
    return nil;
}

- (NSString *)kickAllDevicesWithToken:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    NSString *userId = params[@"userId"];
    NSString *token = params[@"token"];
    __weak EMBaseManager *weakSelf = self;
    [EMClient.sharedClient kickAllDevicesWithUserId:userId
                                              token:token
                                         completion:^(EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];

    return nil;
}

- (NSString *)getLoggedInDevicesFromServerWithToken:(NSDictionary *)params callback:(EMWrapperCallback *)callback {
    NSString *userId = params[@"userId"];
    NSString *token = params[@"token"];
    __weak EMBaseManager *weakSelf = self;
    [EMClient.sharedClient getLoggedInDevicesFromServerWithUserId:userId
                                                            token:token
                                                       completion:^(NSArray<EMDeviceConfig *> * _Nullable aList, EMError * _Nullable aError) {
        NSMutableArray *list = [NSMutableArray array];
        for (EMDeviceConfig *deviceInfo in aList) {
            [list addObject:[deviceInfo toJson]];
        }

        [weakSelf wrapperCallback:callback error:aError object:list];
    }];

    return nil;
}


- (void)bindingManagers {
    if (self.chatManager != nil) {
        return;
    }
    self.chatManager = [[EMChatManagerWrapper alloc] init];
    self.contactManagerWrapper = [[EMContactManagerWrapper alloc] init];
    self.roomManagerWrapper = [[EMRoomManagerWrapper alloc] init];
    self.groupManagerWrapper = [[EMGroupManagerWrapper alloc] init];
    self.userInfoManagerWrapper = [[EMUserInfoManagerWrapper alloc] init];
    self.presenceManagerWrapper = [[EMPresenceManagerWrapper alloc] init];
    self.chatThreadManagerWrapper = [[EMChatThreadManagerWrapper alloc] init];
    self.pushManagerWrapper = [[EMPushManagerWrapper alloc] init];
    self.conversationWrapper = [[EMConversationWrapper alloc] init];
    self.messageManager = [[EMMessageManager alloc] init];
}

- (void)registerEaseListener {
    [EMClient.sharedClient removeDelegate:self];
    [EMClient.sharedClient removeMultiDevicesDelegate:self];
    [EMClient.sharedClient addDelegate:self delegateQueue:nil];
    [EMClient.sharedClient addMultiDevicesDelegate:self delegateQueue:nil];
}

- (void)connectionStateDidChange:(EMConnectionState)aConnectionState {
    if (aConnectionState == EMConnectionConnected) {
        [EMWrapperHelper.shared.listener onReceive:connectionListener method:onConnected info:nil];
    } else if (aConnectionState == EMConnectionDisconnected) {
        [EMWrapperHelper.shared.listener onReceive:connectionListener method:onDisconnected info:nil];
    }
}

- (void)onAppActiveNumberReachLimitation {
    [EMWrapperHelper.shared.listener onReceive:connectionListener method:onAppActiveNumberReachLimitation info:nil];
}

- (void)userAccountDidLoginFromOtherDeviceWithInfo:(EMLoginExtensionInfo *)info {
    NSMutableDictionary *jo = [NSMutableDictionary dictionary];
    jo[@"deviceName"] = info.deviceName ?: @"";
    jo[@"ext"] = info.extensionInfo ?: @"";

    [EMWrapperHelper.shared.listener onReceive:connectionListener method:onLoggedOtherDevice info:[jo toJsonString]];
}

- (void)userAccountDidRemoveFromServer {
    [EMWrapperHelper.shared.listener onReceive:connectionListener method:onRemovedFromServer info:nil];
}

- (void)userDidForbidByServer {
    [EMWrapperHelper.shared.listener onReceive:connectionListener method:onForbidByServer info:nil];
}

- (void)userAccountDidForcedToLogout:(EMError *)aError {
    if (aError.code == EMErrorUserKickedByChangePassword) {
        [EMWrapperHelper.shared.listener onReceive:connectionListener method:onChangedImPwd info:nil];
    } else if (aError.code == EMErrorUserLoginTooManyDevices) {
        [EMWrapperHelper.shared.listener onReceive:connectionListener method:onLoginTooManyDevice info:nil];
    } else if (aError.code == EMErrorUserKickedByOtherDevice) {
        [EMWrapperHelper.shared.listener onReceive:connectionListener method:onKickedByOtherDevice info:nil];
    } else if (aError.code == EMErrorUserAuthenticationFailed) {
        [EMWrapperHelper.shared.listener onReceive:connectionListener method:onAuthFailed info:nil];
    } else if (aError.code == EMErrorAppActiveNumbersReachLimitation) {
        [EMWrapperHelper.shared.listener onReceive:connectionListener method:onAppActiveNumberReachLimitation info:nil];
    }
}

- (void)tokenWillExpire:(EMErrorCode)aErrorCode {
    [EMWrapperHelper.shared.listener onReceive:connectionListener method:onTokenWillExpire info:nil];
}

- (void)tokenDidExpire:(EMErrorCode)aErrorCode {
    [EMWrapperHelper.shared.listener onReceive:connectionListener method:onTokenExpired info:nil];
}

- (void)onOfflineMessageSyncStart {
    [EMWrapperHelper.shared.listener onReceive:connectionListener method:onOfflineMessageSyncStart info:nil];
}

- (void)onOfflineMessageSyncFinish {
    [EMWrapperHelper.shared.listener onReceive:connectionListener method:onOfflineMessageSyncFinish info:nil];
}

- (void)syncDataStartWithType:(EMDataSyncType)type {
    NSDictionary *dict = @{@"type": @((NSInteger)type)};
    [EMWrapperHelper.shared.listener onReceive:connectionListener method:onSyncDataStart info:[dict toJsonString]];
}

- (void)syncDataFinished:(EMError * _Nullable)error type:(EMDataSyncType)type {
    NSDictionary *dict = @{
        @"type": @((NSInteger)type),
        @"code": @(error ? error.code : 0),
        @"desc": error.errorDescription ?: @""
    };
    [EMWrapperHelper.shared.listener onReceive:connectionListener method:onSyncDataFinished info:[dict toJsonString]];
}

- (void)onDatabaseOpened:(EMError * _Nullable)error username:(NSString * _Nonnull)username {
    NSDictionary *dict = @{
        @"username": username ?: @"",
        @"code": @(error ? error.code : 0),
        @"desc": error.errorDescription ?: @""
    };
    [EMWrapperHelper.shared.listener onReceive:connectionListener method:onDatabaseOpened info:[dict toJsonString]];
}

- (void)multiDevicesContactEventDidReceive:(EMMultiDevicesEvent)aEvent username:(NSString *)aUsername ext:(NSString *)aExt {
    NSMutableDictionary *dict = [NSMutableDictionary dictionary];
    dict[@"operation"] = [NSNumber numberWithInt:(int)aEvent];
    dict[@"target"] = aUsername;
    dict[@"ext"] = aExt;
    [EMWrapperHelper.shared.listener onReceive:multiDeviceListener method:onContactMultiDevicesEvent info:dict.toJsonString];
}

- (void)multiDevicesGroupEventDidReceive:(EMMultiDevicesEvent)aEvent groupId:(NSString *)aGroupId ext:(id)aExt {
    NSMutableDictionary *dict = [NSMutableDictionary dictionary];
    dict[@"operation"] = [NSNumber numberWithInt:(int)aEvent];
    dict[@"target"] = aGroupId;
    dict[@"userIds"] = (NSArray *)aExt;
    [EMWrapperHelper.shared.listener onReceive:multiDeviceListener method:onGroupMultiDevicesEvent info:dict.toJsonString];
}

- (void)multiDevicesChatThreadEventDidReceive:(EMMultiDevicesEvent)aEvent threadId:(NSString *)aThreadId ext:(id)aExt {
    NSMutableDictionary *dict = [NSMutableDictionary dictionary];
    dict[@"operation"] = [NSNumber numberWithInt:(int)aEvent];
    dict[@"target"] = aThreadId;
    dict[@"userIds"] = (NSArray *)aExt;
    [EMWrapperHelper.shared.listener onReceive:multiDeviceListener method:onThreadMultiDevicesEvent info:dict.toJsonString];
}

- (void)multiDevicesMessageBeRemoved:(NSString *)conversationId deviceId:(NSString *)deviceId {
    NSMutableDictionary *dict = [NSMutableDictionary dictionary];
    dict[@"operation"] = @(-1);
    dict[@"convId"] = conversationId;
    dict[@"deviceId"] = deviceId;
    [EMWrapperHelper.shared.listener onReceive:multiDeviceListener method:onRoamDeleteMultiDevicesEvent info:dict.toJsonString];
}

- (void)multiDevicesConversationEvent:(EMMultiDevicesEvent)event
                       conversationId:(NSString *)conversationId
                     conversationType:(EMConversationType)conversationType
{
    NSDictionary *info = @{
        @"operation": [NSNumber numberWithInt:(int)event],
        @"convId": conversationId,
        @"type": @([EMConversation typeToInt:conversationType])
    };
    [EMWrapperHelper.shared.listener onReceive:multiDeviceListener method:onConversationMultiDevicesEvent info:info.toJsonString];
}

@end
