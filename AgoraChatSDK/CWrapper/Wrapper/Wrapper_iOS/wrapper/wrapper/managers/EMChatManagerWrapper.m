//
//  EMChatManagerWrapper.m
//  wrapper
//
//  Created by 杜洁鹏 on 2022/11/15.
//

#import "EMChatManagerWrapper.h"
#import "EMChatMessage+Helper.h"
#import "EMConversation+Helper.h"
#import "EMMessageReaction+Helper.h"
#import "EMCursorResult+Helper.h"
#import "EMPageResult+Helper.h"
#import "EMTranslateLanguage+Helper.h"
#import "EMGroupMessageAck+Helper.h"
#import "EMMessageReactionChange+Helper.h"
#import "EMFetchServerMessagesOption+Helper.h"
#import "EMRecallMessageInfo+Helper.h"
#import "EMError+Helper.h"
#import "EMUtil.h"
#import "EMHelper.h"
#import "EMWrapperCallback.h"
#import "Mode.h"


@interface EMChatManagerWrapper ()

@end

@implementation EMChatManagerWrapper

- (instancetype)init {
    if (self = [super init]) {
        [self registerEaseListener];
    }

    return self;
}

- (NSString *)onMethodCall:(NSString *)method
                    params:(NSDictionary *)params
                  callback:(EMWrapperCallback *)callback {
    NSString *ret = nil;
    if ([method isEqualToString:sendMessage]) {
        ret = [self sendMessage:params callback:callback];
    } else if ([method isEqualToString:resendMessage]) {
        ret = [self resendMessage:params callback:callback];
    } else if ([method isEqualToString:recallMessage]) {
        ret = [self recallMessage:params callback:callback];
    } else if ([method isEqualToString:getConversation]) {
        ret = [self getConversation:params callback:callback];
    } else if ([method isEqualToString:getThreadConversation]) {
        ret = [self getThreadConversation:params callback:callback];
    } else if ([method isEqualToString:getUnreadMessageCount]) {
        ret = [self getUnreadMessageCount:params callback:callback];
    } else if ([method isEqualToString:getMessagesCount]) {
        ret = [self getMessageCount:params callback:callback];
    } else if ([method isEqualToString:updateChatMessage]) {
        ret = [self updateChatMessage:params callback:callback];
    } else if ([method isEqualToString:downloadAttachment]) {
        ret = [self downloadAttachment:params callback:callback];
    } else if ([method isEqualToString:downloadThumbnail]) {
        ret = [self downloadThumbnail:params callback:callback];
    } else if ([method isEqualToString:downloadMessageAttachment]) {
        ret = [self downloadMessageAttachment:params callback:callback];
    } else if ([method isEqualToString:importMessages]) {
        ret = [self importMessages:params callback:callback];
    } else if ([method isEqualToString:deleteConversation]) {
        ret = [self deleteConversation:params callback:callback];
    } else if ([method isEqualToString:deleteConversations]) {
        ret = [self deleteConversations:params callback:callback];
    } else if ([method isEqualToString:fetchHistoryMessagesBy]) {
        ret = [self fetchHistoryMessagesBy:params callback:callback];
    } else if ([method isEqualToString:searchChatMsgFromDBWithScope]) {
        ret = [self searchChatMsgFromDBWithScope:params callback:callback];
    } else if ([method isEqualToString:getMessage]) {
        ret = [self getMessage:params callback:callback];
    } else if ([method isEqualToString:fetchGroupMessageReadReceipts]) {
        ret = [self fetchGroupMessageReadReceipts:params callback:callback];
    } else if ([method isEqualToString:sendMessageReadReceipts]) {
        ret = [self sendMessageReadReceipts:params callback:callback];
    } else if ([method isEqualToString:clearConversationUnreadMessageCount]) {
        ret = [self clearConversationUnreadMessageCount:params callback:callback];
    } else if ([method isEqualToString:clearAllConversationUnreadMessageCount]) {
        ret = [self clearAllConversationUnreadMessageCount:params callback:callback];
    } else if ([method isEqualToString:getGroupMessageReadReceipts]) {
        ret = [self getGroupMessageReadReceipts:params callback:callback];
    } else if ([method isEqualToString:deleteRemoteConversation]) {
        ret = [self deleteRemoteConversation:params callback:callback];
    } else if ([method isEqualToString:deleteMessagesBeforeTimestamp]) {
        ret = [self deleteMessagesBeforeTimestamp:params callback:callback];
    } else if ([method isEqualToString:translateMessage]) {
        ret = [self translateMessage:params callback:callback];
    } else if ([method isEqualToString:fetchSupportedLanguages]) {
        ret = [self fetchSupportLanguages:params callback:callback];
    } else if ([method isEqualToString:addReaction]) {
        ret = [self addReaction:params callback:callback];
    } else if ([method isEqualToString:removeReaction]) {
        ret = [self removeReaction:params callback:callback];
    } else if ([method isEqualToString:fetchReactionList]) {
        ret = [self fetchReactionList:params callback:callback];
    } else if ([method isEqualToString:fetchReactionDetail]) {
        ret = [self fetchReactionDetail:params callback:callback];
    } else if ([method isEqualToString:loadConversationMessagesWithKeyword]) {
        ret = [self loadConversationMessagesWithKeyword:params callback:callback];
    } else if ([method isEqualToString:removeMessagesFromServerWithMsgIds]) {
        ret = [self removeMessagesFromServerWithMsgIds:params callback:callback];
    } else if ([method isEqualToString:removeMessagesFromServerWithTs]) {
        ret = [self removeMessagesFromServerWithTs:params callback:callback];
    } else if ([method isEqualToString:pinConversation]) {
        ret = [self pinConversation:params callback:callback];
    } else if ([method isEqualToString:removeEarlierHistoryMessages]) {
        ret = [self removeEarlierHistoryMessages:params callback:callback];
    } else if ([method isEqualToString:modifyMessage]) {
        ret = [self modifyMessage:params callback:callback];
    } else if ([method isEqualToString:modifyMessageWithExt]) {
        ret = [self modifyMessageWithExt:params callback:callback];
    } else if ([method isEqualToString:downloadCombineMessages]) {
        ret = [self downloadCombineMessages:params callback:callback];
    } else if ([method isEqualToString:markConversations]) {
        ret = [self markConversations:params callback:callback];
    } else if ([method isEqualToString:deleteAllMessagesAndConversations]) {
        ret = [self deleteAllMessagesAndConversations:params callback:callback];
    } else if ([method isEqualToString:pinMessage]) {
        ret = [self pinMessage:params callback:callback];
    } else if ([method isEqualToString:getPinnedMessagesFromServer]) {
        ret = [self getPinnedMessagesFromServer:params callback:callback];
    } else if ([method isEqualToString:loadMessages]) {
        ret = [self loadMessages:params callback:callback];
    } else if ([method isEqualToString:getConversationsFromDB]) {
        ret = [self getConversationsFromDB:params callback:callback];
    } else if ([method isEqualToString:voiceMessageToText]) {
        ret = [self voiceMessageToText:params callback:callback];
    } else if ([method isEqualToString:voiceFileToText]) {
        ret = [self voiceFileToText:params callback:callback];
    } else if ([method isEqualToString:searchServerMessages]) {
        ret = [self searchServerMessages:params callback:callback];
    } else if ([method isEqualToString:cleanConversationsMemoryCache]) {
        ret = [self cleanConversationsMemoryCache:params callback:callback];
    } else if ([method isEqualToString:addReactionV2]) {
        ret = [self addReactionV2:params callback:callback];
    } else if ([method isEqualToString:updateReactionV2]) {
        ret = [self updateReactionV2:params callback:callback];
    } else if ([method isEqualToString:removeReactionV2]) {
        ret = [self removeReactionV2:params callback:callback];
    } else if ([method isEqualToString:fetchReactionListV2]) {
        ret = [self fetchReactionListV2:params callback:callback];
    } else if ([method isEqualToString:fetchReactionLatestUsersV2]) {
        ret = [self fetchReactionLatestUsersV2:params callback:callback];
    } else if ([method isEqualToString:fetchReactionDetailV2]) {
        ret = [self fetchReactionDetailV2:params callback:callback];
    } else if ([method isEqualToString:getLocalReactionSummaryV2]) {
        ret = [self getLocalReactionSummaryV2:params callback:callback];
    } else if ([method isEqualToString:getLocalOwnReactionsV2]) {
        ret = [self getLocalOwnReactionsV2:params callback:callback];
    } else if ([method isEqualToString:getOwnReactionStateV2]) {
        ret = [self getOwnReactionStateV2:params callback:callback];
    } else {
        ret = [super onMethodCall:method params:params callback:callback];
    }
    return ret;
}


- (NSString *)sendMessage:(NSDictionary *)param
                 callback:(EMWrapperCallback *)callback {

    __block EMChatMessage *msg = [EMChatMessage fromJson:param];
    if (!msg) {
        [callback onError:[[EMError errorWithDescription:@"Invalid message" code:EMErrorMessageInvalid] toJson]];
        return nil;
    }

    [EMClient.sharedClient.chatManager sendMessage:msg
                                          progress:^(int progress) {
        [callback onProgress:progress];
    } completion:^(EMChatMessage *message, EMError *error) {
        if (error) {
            [callback onError:[error toJson]];
        } else {
            [callback onSuccess:[@{@"ret": [message toJson]} toJsonString]];
        }
    }];

    return [[EMHelper getReturnJsonObject:[msg toJson]] toJsonString];
}

- (NSString *)resendMessage:(NSDictionary *)param
                   callback:(EMWrapperCallback *)callback {
    return [self sendMessage:param callback:callback];
}

- (NSString *)recallMessage:(NSDictionary *)param
                   callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    NSString *msgId = param[@"msgId"];
    NSString *ext = param[@"ext"];
    EMChatMessage *msg = [EMClient.sharedClient.chatManager getMessageWithMessageId:msgId];
    if (!msg) {
        EMError *error = [EMError errorWithDescription:@"The message was not found" code:EMErrorMessageInvalid];
        [weakSelf wrapperCallback:callback error:error object:nil];
        return nil;
    }
    [EMClient.sharedClient.chatManager recallMessageWithMessageId:msgId
                                                              ext:ext
                                                       completion:^(EMError *aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];

    return nil;
}

- (NSString *)getMessage:(NSDictionary *)param
                callback:(EMWrapperCallback *)callback {
    NSString *msgId = param[@"msgId"];
    EMChatMessage *msg = [EMClient.sharedClient.chatManager getMessageWithMessageId:msgId];
    return [[EMHelper getReturnJsonObject:[msg toJson]] toJsonString];
}

- (NSString *)getConversation:(NSDictionary *)param
                     callback:(EMWrapperCallback *)callback {
    NSString *conId = param[@"convId"];
    id rawType = param[@"convType"] ?: param[@"type"];
    EMConversationType type = [EMConversation typeFromInt:[rawType intValue]];
    BOOL needCreate = [param[@"createIfNeed"] boolValue];
    EMConversation *conv = [EMClient.sharedClient.chatManager getConversation:conId
                                                                         type:type
                                                             createIfNotExist:needCreate];

    return [[EMHelper getReturnJsonObject:[conv toJson]] toJsonString];
}

- (NSString *)getThreadConversation:(NSDictionary *)param
                           callback:(EMWrapperCallback *)callback {
    NSString *conId = param[@"convId"];
    EMConversation *conv = [EMClient.sharedClient.chatManager getConversation:conId
                                                                         type:EMConversationTypeGroupChat
                                                             createIfNotExist:YES
                                                                     isThread:YES];
    return [[EMHelper getReturnJsonObject:[conv toJson]] toJsonString];
}

- (NSString *)getUnreadMessageCount:(NSDictionary *)param
                           callback:(EMWrapperCallback *)callback {
    NSInteger unreadCount = [EMClient.sharedClient.chatManager getUnreadMessageCount];
    return [[EMHelper getReturnJsonObject:@(unreadCount)] toJsonString];
}

- (NSString *)getMessageCount:(NSDictionary *)param
                     callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    [EMClient.sharedClient.chatManager getMessageCountWithCompletion:^(NSInteger count, EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:@{@"ret": @(count)}];
    }];

    return nil;
}

- (NSString *)updateChatMessage:(NSDictionary *)param
                       callback:(EMWrapperCallback *)callback {
    NSDictionary *msgDict = param[@"message"] ?: param;
    EMChatMessage *msg = [EMChatMessage fromJson:msgDict];
    if (!msg) {
        return [[EMHelper getReturnJsonObject:@(NO)] toJsonString];
    }
    EMConversationType convType = (EMConversationType)msg.chatType;
    EMConversation *conv = [EMClient.sharedClient.chatManager getConversation:msg.conversationId
                                                                         type:convType
                                                             createIfNotExist:NO];
    if (conv) {
        EMError *err = nil;
        [conv updateMessageChange:msg error:&err];
        return [[EMHelper getReturnJsonObject:@(err == nil)] toJsonString];
    }
    [EMClient.sharedClient.chatManager updateMessage:msg completion:nil];
    return [[EMHelper getReturnJsonObject:@(YES)] toJsonString];
}

- (NSString *)importMessages:(NSDictionary *)param
                    callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    NSArray *dictAry = param[@"list"];
    NSMutableArray *messages = [NSMutableArray array];
    for (NSDictionary *dict in dictAry) {
        EMChatMessage *msg = [EMChatMessage fromJson:dict];
        if (msg) {
            [messages addObject:msg];
        }
    }
    [[EMClient sharedClient].chatManager importMessages:messages
                                             completion:^(EMError *aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];
    return nil;
}

- (NSString *)downloadAttachment:(NSDictionary *)param
                        callback:(EMWrapperCallback *)callback {
    EMChatMessage *needDownMsg = [EMClient.sharedClient.chatManager getMessageWithMessageId:param[@"msgId"]];
    if (!needDownMsg) {
        [self wrapperCallback:callback error:[EMError errorWithDescription:@"Invalid message" code:EMErrorMessageInvalid] object:nil];
        return nil;
    }
    [EMClient.sharedClient.chatManager downloadMessageAttachment:needDownMsg
                                                        progress:^(int progress) {
        [callback onProgress:progress];
    } completion:^(EMChatMessage *message, EMError *error) {
        if (error) {
            [callback onError:[error toJson]];
        } else {
            [callback onSuccess:[@{@"ret": [message toJson]} toJsonString]];
        }
    }];

    return nil;
}

- (NSString *)downloadThumbnail:(NSDictionary *)param
                       callback:(EMWrapperCallback *)callback {
    EMChatMessage *needDownMsg = [EMClient.sharedClient.chatManager getMessageWithMessageId:param[@"msgId"]];
    if (!needDownMsg) {
        [self wrapperCallback:callback error:[EMError errorWithDescription:@"Invalid message" code:EMErrorMessageInvalid] object:nil];
        return nil;
    }
    [EMClient.sharedClient.chatManager downloadMessageThumbnail:needDownMsg
                                                       progress:^(int progress) {
        [callback onProgress:progress];
    } completion:^(EMChatMessage *message, EMError *error) {
        if (error) {
            [callback onError:[error toJson]];
        } else {
            [callback onSuccess:[@{@"ret": [message toJson]} toJsonString]];
        }
    }];

    return nil;
}

- (NSString *)downloadMessageAttachment:(NSDictionary *)param
                               callback:(EMWrapperCallback *)callback {
    EMChatMessage *needDownMsg = [EMClient.sharedClient.chatManager getMessageWithMessageId:param[@"msgId"]];
    if (!needDownMsg) {
        [self wrapperCallback:callback error:[EMError errorWithDescription:@"Invalid message" code:EMErrorMessageInvalid] object:nil];
        return nil;
    }
    int downloadType = [param[@"downloadType"] intValue];
    void (^progressBlock)(int) = ^(int progress) {
        [callback onProgress:progress];
    };
    void (^completionBlock)(EMChatMessage *, EMError *) = ^(EMChatMessage *message, EMError *error) {
        [self wrapperCallback:callback error:error object:nil];
    };
    if (downloadType == 1) {
        // AttachmentDownloadType.Big
        [EMClient.sharedClient.chatManager downloadBigImageAttachment:needDownMsg
                                                             progress:progressBlock
                                                           completion:completionBlock];
    } else if (downloadType == 2) {
        // AttachmentDownloadType.Thumbnail
        [EMClient.sharedClient.chatManager downloadMessageThumbnail:needDownMsg
                                                           progress:progressBlock
                                                         completion:completionBlock];
    } else {
        // AttachmentDownloadType.Original
        [EMClient.sharedClient.chatManager downloadMessageAttachment:needDownMsg
                                                            progress:progressBlock
                                                          completion:completionBlock];
    }
    return nil;
}

- (NSString *)deleteConversation:(NSDictionary *)param
                        callback:(EMWrapperCallback *)callback {
    NSString *conversationId = param[@"convId"];
    BOOL isDeleteMsgs = [param[@"deleteMessages"] boolValue];
    [EMClient.sharedClient.chatManager deleteConversation:conversationId
                                         isDeleteMessages:isDeleteMsgs
                                               completion:nil];
    return nil;
}

- (NSString *)deleteConversations:(NSDictionary *)param
                         callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    NSArray<NSString *> *convIds = param[@"convIds"];
    BOOL isDeleteMessages = param[@"isDeleteMessages"] != nil ? [param[@"isDeleteMessages"] boolValue] : YES;
    NSMutableArray<EMConversation *> *convs = [NSMutableArray array];
    for (NSString *cid in convIds) {
        EMConversation *conv = [EMClient.sharedClient.chatManager getConversationWithConvId:cid];
        if (conv) {
            [convs addObject:conv];
        }
    }
    if (convs.count == 0) {
        [weakSelf wrapperCallback:callback error:nil object:nil];
        return nil;
    }
    [EMClient.sharedClient.chatManager deleteConversations:convs
                                          isDeleteMessages:isDeleteMessages
                                                completion:^(EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];
    return nil;
}

- (NSString *)fetchHistoryMessagesBy:(NSDictionary *)param
                            callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    NSString *conversationId = param[@"convId"];
    EMConversationType type = (EMConversationType)[param[@"convType"] intValue];
    NSString *cursor = param[@"cursor"];
    int pageSize = [param[@"pageSize"] intValue];
    EMFetchServerMessagesOption *options = nil;
    if (param[@"options"] != [NSNull null] && param[@"options"] != nil) {
        options = [EMFetchServerMessagesOption fromJson:param[@"options"]];
    }
    [EMClient.sharedClient.chatManager fetchMessagesFromServerBy:conversationId
                                                conversationType:type
                                                          cursor:cursor
                                                        pageSize:pageSize
                                                          option:options
                                                      completion:^(EMCursorResult<EMChatMessage *> * _Nullable aResult, EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:[aResult toJson]];
    }];

    return nil;
}

- (NSString *)sendMessageReadReceipts:(NSDictionary *)param
                             callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    NSArray<NSString *> *msgIds = param[@"msgIds"];
    NSMutableArray<EMChatMessage *> *msgs = [NSMutableArray array];
    for (NSString *msgId in msgIds) {
        EMChatMessage *msg = [EMClient.sharedClient.chatManager getMessageWithMessageId:msgId];
        if (msg) {
            [msgs addObject:msg];
        }
    }
    [EMClient.sharedClient.chatManager sendMessageReadReceipts:msgs
                                                    completion:^(EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];
    return nil;
}

- (NSString *)clearConversationUnreadMessageCount:(NSDictionary *)param
                                         callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    NSString *convId = param[@"convId"] ?: @"";
    [EMClient.sharedClient.chatManager clearConversationUnreadMessageCount:convId
                                                                completion:^(EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];
    return nil;
}

- (NSString *)clearAllConversationUnreadMessageCount:(NSDictionary *)param
                                            callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    [EMClient.sharedClient.chatManager clearAllConversationUnreadMessageCount:^(EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];
    return nil;
}

- (NSString *)getGroupMessageReadReceipts:(NSDictionary *)param
                                 callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    NSArray<NSString *> *msgIds = param[@"msgIds"];
    NSMutableArray<EMChatMessage *> *msgs = [NSMutableArray array];
    for (NSString *msgId in msgIds) {
        EMChatMessage *msg = [EMClient.sharedClient.chatManager getMessageWithMessageId:msgId];
        if (msg) {
            [msgs addObject:msg];
        }
    }
    [EMClient.sharedClient.chatManager getGroupMessageReadReceipts:msgs
                                                        completion:^(NSArray<EMMessageReadReceipt *> * _Nullable aReceipts, EMError * _Nullable aError) {
        if (aError) {
            [weakSelf wrapperCallback:callback error:aError object:nil];
            return;
        }
        NSMutableArray *list = [NSMutableArray array];
        for (EMMessageReadReceipt *receipt in aReceipts) {
            [list addObject:[receipt toJson]];
        }
        [weakSelf wrapperCallback:callback error:nil object:list];
    }];
    return nil;
}

- (NSString *)fetchGroupMessageReadReceipts:(NSDictionary *)param
                                   callback:(EMWrapperCallback *)callback {
    NSString *msgId = param[@"msgId"];
    NSString *groupId = param[@"groupId"];
    int pageSize = [param[@"pageSize"] intValue];
    NSString *ackId = param[@"ackId"] ?: @"";
    __weak EMChatManagerWrapper *weakSelf = self;
    if (groupId.length == 0) {
        EMChatMessage *msg = [EMClient.sharedClient.chatManager getMessageWithMessageId:msgId];
        groupId = msg.conversationId;
    }
    if (msgId.length == 0 || groupId.length == 0) {
        EMError *e = [EMError errorWithDescription:@"Invalid message" code:EMErrorMessageInvalid];
        [weakSelf wrapperCallback:callback error:e object:nil];
        return nil;
    }
    [EMClient.sharedClient.chatManager asyncFetchGroupMessageReadUsersFromServer:msgId
                                                                         groupId:groupId
                                                                   readReceiptId:ackId
                                                                        pageSize:pageSize
                                                                      completion:^(EMCursorResult<EMGroupReadReceipt *> * _Nullable aResult, EMError * _Nullable aError, int totalCount) {
        if (aError) {
            [weakSelf wrapperCallback:callback error:aError object:nil];
            return;
        }
        [weakSelf wrapperCallback:callback error:nil object:[aResult toJson]];
    }];

    return nil;
}

- (NSString *)searchChatMsgFromDBWithScope:(NSDictionary *)param
                                  callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    NSString *keywords = param[@"keywords"];
    long long timestamp = [param[@"timestamp"] longLongValue];
    int maxCount = [param[@"count"] intValue];
    NSString *from = param[@"from"];
    EMMessageSearchDirection direction = [param[@"direction"] intValue] == 0 ? EMMessageSearchDirectionUp : EMMessageSearchDirectionDown;
    EMMessageSearchScope scope = [Mode searchScopeFromInt:[param[@"scope"] intValue]];

    [EMClient.sharedClient.chatManager loadMessagesWithKeyword:keywords
                                                     timestamp:timestamp
                                                         count:maxCount
                                                      fromUser:from
                                               searchDirection:direction
                                                         scope:scope
                                                    completion:^(NSArray *aMessages, EMError *aError) {
        if (aError) {
            [weakSelf wrapperCallback:callback error:aError object:nil];
            return;
        }
        NSMutableArray *msgList = [NSMutableArray array];
        for (EMChatMessage *msg in aMessages) {
            [msgList addObject:[msg toJson]];
        }

        [weakSelf wrapperCallback:callback error:nil object:msgList];
    }];

    return nil;
}

- (NSString *)deleteRemoteConversation:(NSDictionary *)param
                              callback:(EMWrapperCallback *)callback
{
    __weak EMChatManagerWrapper *weakSelf = self;
    NSString *conversationId = param[@"convId"];
    EMConversationType type = [EMConversation typeFromInt:[param[@"convType"] intValue]];
    BOOL isDeleteRemoteMessage = [param[@"isDeleteServerMessages"] boolValue];

    [EMClient.sharedClient.chatManager deleteServerConversation:conversationId
                                               conversationType:type
                                         isDeleteServerMessages:isDeleteRemoteMessage
                                                     completion:^(NSString *aConversationId, EMError *aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];

    return nil;
}

- (NSString *)deleteMessagesBeforeTimestamp:(NSDictionary *)param
                                   callback:(EMWrapperCallback *)callback
{
    NSUInteger timestamp = (NSUInteger)[param[@"timestamp"] longLongValue];
    __weak EMChatManagerWrapper *weakSelf = self;
    [EMClient.sharedClient.chatManager deleteMessagesBefore:timestamp completion:^(EMError *error) {
        [weakSelf wrapperCallback:callback error:error object:nil];
    }];

    return nil;
}

- (NSString *)translateMessage:(NSDictionary *)param
                      callback:(EMWrapperCallback *)callback {
    EMChatMessage *msg = [EMChatMessage fromJson:param[@"message"]];
    NSArray *languages = param[@"languages"];

    __weak EMChatManagerWrapper *weakSelf = self;
    [EMClient.sharedClient.chatManager translateMessage:msg
                                        targetLanguages:languages
                                             completion:^(EMChatMessage *message, EMError *error) {
        [weakSelf wrapperCallback:callback error:error object:[message toJson]];
    }];

    return nil;
}

- (NSString *)fetchSupportLanguages:(NSDictionary *)param
                           callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    [EMClient.sharedClient.chatManager fetchSupportedLanguages:^(NSArray<EMTranslateLanguage *> * _Nullable languages, EMError * _Nullable error) {
        if (error) {
            [weakSelf wrapperCallback:callback error:error object:nil];
            return;
        }

        NSMutableArray *list = [NSMutableArray array];
        for (EMTranslateLanguage *language in languages) {
            [list addObject:[language toJson]];
        }

        [weakSelf wrapperCallback:callback error:nil object:list];
    }];

    return nil;
}

- (NSString *)addReaction:(NSDictionary *)param
                 callback:(EMWrapperCallback *)callback {
    NSString *reaction = param[@"reaction"];
    NSString *msgId = param[@"msgId"];
    __weak EMChatManagerWrapper *weakSelf = self;
    [EMClient.sharedClient.chatManager addReaction:reaction
                                         toMessage:msgId
                                        completion:^(EMError *error) {
        [weakSelf wrapperCallback:callback error:error object:nil];
    }];

    return nil;
}

- (NSString *)removeReaction:(NSDictionary *)param
                    callback:(EMWrapperCallback *)callback {
    NSString *reaction = param[@"reaction"];
    NSString *msgId = param[@"msgId"];
    __weak EMChatManagerWrapper *weakSelf = self;
    [EMClient.sharedClient.chatManager removeReaction:reaction
                                          fromMessage:msgId
                                           completion:^(EMError *error) {
        [weakSelf wrapperCallback:callback error:error object:nil];
    }];
    return nil;
}

- (NSString *)fetchReactionList:(NSDictionary *)param
                       callback:(EMWrapperCallback *)callback {
    NSArray *msgIds = param[@"msgIds"];
    NSString *groupId = param[@"groupId"];
    EMChatType type = [param[@"type"] isEqualToString:@"chat"] ? EMChatTypeChat : EMChatTypeGroupChat;
    __weak EMChatManagerWrapper *weakSelf = self;
    [EMClient.sharedClient.chatManager getReactionList:msgIds
                                               groupId:groupId
                                              chatType:type
                                            completion:^(NSDictionary<NSString *, NSArray<EMMessageReaction *> *> *dic, EMError *error) {
        if (error) {
            [weakSelf wrapperCallback:callback error:error object:nil];
            return;
        }
        NSMutableDictionary *dictionary = [NSMutableDictionary dictionary];
        for (NSString *key in dic.allKeys) {
            NSArray *ary = dic[key];
            NSMutableArray *list = [NSMutableArray array];
            for (EMMessageReaction *reaction in ary) {
                [list addObject:[reaction toJson]];
            }
            dictionary[key] = list;
        }

        [weakSelf wrapperCallback:callback error:nil object:dictionary];
    }];

    return nil;
}

- (NSString *)loadConversationMessagesWithKeyword:(NSDictionary *)param
                                         callback:(EMWrapperCallback *)callback {
    NSString *keywords = param[@"keywords"];
    long long timestamp = [param[@"timestamp"] longLongValue];
    NSString *from = param[@"from"];
    int directionInt = [param[@"direction"] intValue];
    int scopeInt = [param[@"scope"] intValue];

    EMMessageSearchDirection direction = directionInt == 0 ? EMMessageSearchDirectionUp : EMMessageSearchDirectionDown;
    EMMessageSearchScope scope = (EMMessageSearchScope)scopeInt;

    __weak EMChatManagerWrapper *weakSelf = self;
    [EMClient.sharedClient.chatManager loadConversationMessagesWithKeyword:keywords
                                                                 timestamp:timestamp
                                                                  fromUser:from
                                                           searchDirection:direction
                                                                     scope:scope
                                                                completion:^(NSDictionary<NSString *, NSArray<NSString *> *> * _Nullable aConversationMessages, EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:aConversationMessages];
    }];

    return nil;
}

- (NSString *)fetchReactionDetail:(NSDictionary *)param
                         callback:(EMWrapperCallback *)callback {
    NSString *msgId = param[@"msgId"];
    NSString *reaction = param[@"reaction"];
    NSString *cursor = param[@"cursor"];
    int pageSize = [param[@"pageSize"] intValue];
    __weak EMChatManagerWrapper *weakSelf = self;
    [EMClient.sharedClient.chatManager getReactionDetail:msgId
                                                reaction:reaction
                                                  cursor:cursor
                                                pageSize:pageSize
                                              completion:^(EMMessageReaction *reactionObj, NSString * _Nullable nextCursor, EMError *error) {
        if (error) {
            [weakSelf wrapperCallback:callback error:error object:nil];
            return;
        }
        EMCursorResult *cursorResult = [EMCursorResult cursorResultWithList:(reactionObj ? @[reactionObj] : @[]) andCursor:nextCursor];
        [weakSelf wrapperCallback:callback error:nil object:[cursorResult toJson]];
    }];

    return nil;
}

- (NSString *)pinConversation:(NSDictionary *)params
                     callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    NSString *conversationId = params[@"convId"];
    BOOL isPin = [params[@"isPinned"] boolValue];

    [EMClient.sharedClient.chatManager pinConversation:conversationId
                                              isPinned:isPin
                                       completionBlock:^(EMError * _Nullable error) {
        [weakSelf wrapperCallback:callback error:error object:nil];
    }];

    return nil;
}

- (NSString *)removeEarlierHistoryMessages:(NSDictionary *)params
                                  callback:(EMWrapperCallback *)callback {
    // TODO(iOS 5.3.0): wire once removeEarlierHistoryMessages is exposed on IEMChatManager.
    EMError *err = [EMError errorWithDescription:@"removeEarlierHistoryMessages is not exposed in iOS SDK 5.3.0"
                                            code:EMErrorOperationUnsupported];
    [self wrapperCallback:callback error:err object:nil];
    return nil;
}

- (NSString *)modifyMessage:(NSDictionary *)params
                   callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    NSString *msgId = params[@"msgId"];
    EMMessageBody *body = [EMMessageBody fromJson:params[@"body"]];

    [EMClient.sharedClient.chatManager modifyMessage:msgId
                                                body:body
                                                 ext:nil
                                          completion:^(EMError * _Nullable error, EMChatMessage * _Nullable message) {
        if (error) {
            [weakSelf wrapperCallback:callback error:error object:nil];
        } else {
            [weakSelf wrapperCallback:callback error:nil object:message.toJson];
        }
    }];

    return nil;
}

- (NSString *)modifyMessageWithExt:(NSDictionary *)params
                          callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    NSString *msgId = params[@"msgId"];

    EMMessageBody *body = nil;
    if (params[@"body"] != nil && params[@"body"] != [NSNull null]) {
        body = [EMMessageBody fromJson:params[@"body"]];
    }

    NSDictionary *ext = nil;
    if (params[@"attributes"] != nil && params[@"attributes"] != [NSNull null]) {
        ext = [EMChatMessage extFromJson:params[@"attributes"]];
    }

    [EMClient.sharedClient.chatManager modifyMessage:msgId
                                                body:body
                                                 ext:ext
                                          completion:^(EMError * _Nullable error, EMChatMessage * _Nullable message) {
        if (error) {
            [weakSelf wrapperCallback:callback error:error object:nil];
        } else {
            [weakSelf wrapperCallback:callback error:nil object:message.toJson];
        }
    }];

    return nil;
}

- (NSString *)downloadCombineMessages:(NSDictionary *)params
                             callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    EMChatMessage *msg = [EMChatMessage fromJson:params[@"msg"]];

    [EMClient.sharedClient.chatManager downloadAndParseCombineMessage:msg completion:^(NSArray<EMChatMessage *> * _Nullable messages, EMError * _Nullable error) {
        NSMutableArray *jsonMsgs = [NSMutableArray array];
        for (EMChatMessage *m in messages) {
            [jsonMsgs addObject:[m toJson]];
        }
        [weakSelf wrapperCallback:callback error:error object:jsonMsgs];
    }];

    return nil;
}

- (NSString *)removeMessagesFromServerWithMsgIds:(NSDictionary *)param
                                        callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    NSString *convId = param[@"convId"];
    EMConversationType type = [EMConversation typeFromInt:[param[@"convType"] intValue]];
    NSArray *msgIds = param[@"msgIds"];

    if (!EMClient.sharedClient.isLoggedIn) {
        EMError *e = [EMError errorWithDescription:@"Not login" code:EMErrorUserNotLogin];
        [weakSelf wrapperCallback:callback error:e object:nil];
        return nil;
    }

    if (convId == nil || convId.length == 0 || msgIds.count == 0 || type == EMConversationTypeChatRoom) {
        EMError *e = [EMError errorWithDescription:@"Invalid parameter" code:EMErrorInvalidParam];
        [weakSelf wrapperCallback:callback error:e object:nil];
        return nil;
    }

    EMConversation *conversation = [EMClient.sharedClient.chatManager getConversation:convId type:type createIfNotExist:YES];

    [conversation removeMessagesFromServerMessageIds:msgIds completion:^(EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];

    return nil;
}

- (NSString *)removeMessagesFromServerWithTs:(NSDictionary *)param
                                    callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    NSString *convId = param[@"convId"];
    EMConversationType type = [EMConversation typeFromInt:[param[@"convType"] intValue]];
    long long timestamp = [param[@"timestamp"] longLongValue];

    if (!EMClient.sharedClient.isLoggedIn) {
        EMError *e = [EMError errorWithDescription:@"Not login" code:EMErrorUserNotLogin];
        [weakSelf wrapperCallback:callback error:e object:nil];
        return nil;
    }

    if (convId == nil || convId.length == 0 || timestamp <= 0 || type == EMConversationTypeChatRoom) {
        EMError *e = [EMError errorWithDescription:@"Invalid parameter" code:EMErrorInvalidParam];
        [weakSelf wrapperCallback:callback error:e object:nil];
        return nil;
    }

    EMConversation *conversation = [EMClient.sharedClient.chatManager getConversation:convId type:type createIfNotExist:YES];
    [conversation removeMessagesFromServerWithTimeStamp:(NSTimeInterval)timestamp completion:^(EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];

    return nil;
}

- (NSString *)markConversations:(NSDictionary *)param
                       callback:(EMWrapperCallback *)callback
{
    BOOL isMarked = [param[@"isMarked"] boolValue];
    __weak EMChatManagerWrapper *weakSelf = self;

    if (isMarked) {
        [EMClient.sharedClient.chatManager addConversationMark:param[@"convIds"]
                                                          mark:[param[@"mark"] intValue]
                                                    completion:^(EMError *aError) {
            [weakSelf wrapperCallback:callback error:aError object:nil];
        }];
    } else {
        [EMClient.sharedClient.chatManager removeConversationMark:param[@"convIds"]
                                                             mark:[param[@"mark"] intValue]
                                                       completion:^(EMError *aError) {
            [weakSelf wrapperCallback:callback error:aError object:nil];
        }];
    }

    return nil;
}

- (NSString *)deleteAllMessagesAndConversations:(NSDictionary *)param
                                       callback:(EMWrapperCallback *)callback
{
    BOOL clearServerData = [param[@"clearServerData"] boolValue];
    __weak EMChatManagerWrapper *weakSelf = self;

    [EMClient.sharedClient.chatManager deleteAllMessagesAndConversations:clearServerData
                                                              completion:^(EMError *aError) {
        [weakSelf wrapperCallback:callback error:aError object:nil];
    }];

    return nil;
}

- (NSString *)pinMessage:(NSDictionary *)param
                callback:(EMWrapperCallback *)callback
{
    BOOL isPinned = [param[@"isPinned"] boolValue];
    __weak EMChatManagerWrapper *weakSelf = self;

    if (isPinned) {
        [EMClient.sharedClient.chatManager pinMessage:param[@"msgId"]
                                           completion:^(EMChatMessage *message, EMError *aError) {
            [weakSelf wrapperCallback:callback error:aError object:nil];
        }];
    } else {
        [EMClient.sharedClient.chatManager unpinMessage:param[@"msgId"]
                                             completion:^(EMChatMessage *message, EMError *aError) {
            [weakSelf wrapperCallback:callback error:aError object:nil];
        }];
    }

    return nil;
}

- (NSString *)getPinnedMessagesFromServer:(NSDictionary *)param
                                 callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;

    [EMClient.sharedClient.chatManager getPinnedMessagesFromServer:param[@"convId"]
                                                        completion:^(NSArray<EMChatMessage *> * _Nullable messages, EMError * _Nullable error) {
        NSMutableArray *jsonMsgs = [NSMutableArray array];
        for (EMChatMessage *msg in messages) {
            [jsonMsgs addObject:[msg toJson]];
        }
        [weakSelf wrapperCallback:callback error:error object:jsonMsgs];
    }];

    return nil;
}

- (NSString *)loadMessages:(NSDictionary *)param
                  callback:(EMWrapperCallback *)callback {
    NSArray *msgIds = param[@"msgIds"];
    NSString *convId = param[@"convId"];
    __weak EMChatManagerWrapper *weakSelf = self;

    [EMClient.sharedClient.chatManager getMessages:msgIds
                                withConversationId:convId
                                        completion:^(NSArray<EMChatMessage *> * _Nullable aMessages, EMError * _Nullable aError) {
        NSMutableArray *jsonMsgs = [NSMutableArray array];
        for (EMChatMessage *msg in aMessages) {
            [jsonMsgs addObject:[msg toJson]];
        }
        [weakSelf wrapperCallback:callback error:aError object:jsonMsgs];
    }];

    return nil;
}

- (NSString *)getConversationsFromDB:(NSDictionary *)param
                            callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    NSString *cursor = param[@"cursor"];
    NSInteger pageSize = param[@"count"] != nil ? [param[@"count"] integerValue] : 20;
    [EMClient.sharedClient.chatManager getConversationsFromDBWithCursor:cursor
                                                               pageSize:pageSize
                                                             completion:^(EMCursorResult<EMConversation *> * _Nullable result, EMError * _Nullable error) {
        [weakSelf wrapperCallback:callback error:error object:[result toJson]];
    }];
    return nil;
}

- (NSString *)voiceMessageToText:(NSDictionary *)param
                        callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    EMChatMessage *msg = [EMClient.sharedClient.chatManager getMessageWithMessageId:param[@"msgId"]];
    if (!msg) {
        EMError *err = [EMError errorWithDescription:@"Invalid message" code:EMErrorMessageInvalid];
        [weakSelf wrapperCallback:callback error:err object:nil];
        return nil;
    }
    [EMClient.sharedClient.chatManager voiceMessageToText:msg
                                               completion:^(NSString * _Nullable text, EMError * _Nullable error) {
        [weakSelf wrapperCallback:callback error:error object:(text ?: @"")];
    }];
    return nil;
}

- (NSString *)voiceFileToText:(NSDictionary *)param
                     callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    NSString *filePath = param[@"filePath"] ?: @"";
    EMVoiceParam *voiceParam = [EMVoiceParam fromJson:param[@"audioParams"]];
    [EMClient.sharedClient.chatManager voiceFileToText:filePath
                                            voiceParam:voiceParam
                                            completion:^(NSString * _Nullable text, EMError * _Nullable error) {
        [weakSelf wrapperCallback:callback error:error object:(text ?: @"")];
    }];
    return nil;
}

- (NSString *)searchServerMessages:(NSDictionary *)param
                          callback:(EMWrapperCallback *)callback {
    __weak EMChatManagerWrapper *weakSelf = self;
    EMMessageSearchOption *opt = [EMMessageSearchOption fromJson:param[@"option"]];
    NSInteger pageSize = param[@"pageSize"] != nil ? [param[@"pageSize"] integerValue] : 20;
    NSInteger pageNum = param[@"pageNum"] != nil ? [param[@"pageNum"] integerValue] : 1;
    [EMClient.sharedClient.chatManager searchMessagesFromServerWithOption:opt
                                                                 pageSize:pageSize
                                                                  pageNum:pageNum
                                                               completion:^(EMPageResult<EMSearchServerMessageResult *> * _Nullable result, EMError * _Nullable aError) {
        [weakSelf wrapperCallback:callback error:aError object:[result toJson]];
    }];
    return nil;
}

- (NSString *)cleanConversationsMemoryCache:(NSDictionary *)param
                                   callback:(EMWrapperCallback *)callback {
    [EMClient.sharedClient.chatManager cleanConversationsMemoryCache];
    return nil;
}

#pragma mark - Reaction V2 (HIM-24453)

- (NSString *)addReactionV2:(NSDictionary *)param
                   callback:(EMWrapperCallback *)callback {
    // TODO(HIM-24453): wire to iOS Reaction V2 API once exposed in iOS SDK 5.3.0.
    EMError *err = [EMError errorWithDescription:@"Reaction V2 requires iOS SDK 5.3.0 Reaction V2 support"
                                            code:EMErrorGeneral];
    [self wrapperCallback:callback error:err object:nil];
    return nil;
}

- (NSString *)updateReactionV2:(NSDictionary *)param
                      callback:(EMWrapperCallback *)callback {
    // TODO(HIM-24453): wire to iOS Reaction V2 API once exposed in iOS SDK 5.3.0.
    EMError *err = [EMError errorWithDescription:@"Reaction V2 requires iOS SDK 5.3.0 Reaction V2 support"
                                            code:EMErrorGeneral];
    [self wrapperCallback:callback error:err object:nil];
    return nil;
}

- (NSString *)removeReactionV2:(NSDictionary *)param
                      callback:(EMWrapperCallback *)callback {
    // TODO(HIM-24453): wire to iOS Reaction V2 API once exposed in iOS SDK 5.3.0.
    EMError *err = [EMError errorWithDescription:@"Reaction V2 requires iOS SDK 5.3.0 Reaction V2 support"
                                            code:EMErrorGeneral];
    [self wrapperCallback:callback error:err object:nil];
    return nil;
}

- (NSString *)fetchReactionListV2:(NSDictionary *)param
                         callback:(EMWrapperCallback *)callback {
    // TODO(HIM-24453): wire to iOS Reaction V2 API once exposed in iOS SDK 5.3.0.
    EMError *err = [EMError errorWithDescription:@"Reaction V2 requires iOS SDK 5.3.0 Reaction V2 support"
                                            code:EMErrorGeneral];
    [self wrapperCallback:callback error:err object:nil];
    return nil;
}

- (NSString *)fetchReactionLatestUsersV2:(NSDictionary *)param
                                callback:(EMWrapperCallback *)callback {
    // TODO(HIM-24453): wire to iOS Reaction V2 API once exposed in iOS SDK 5.3.0.
    EMError *err = [EMError errorWithDescription:@"Reaction V2 requires iOS SDK 5.3.0 Reaction V2 support"
                                            code:EMErrorGeneral];
    [self wrapperCallback:callback error:err object:nil];
    return nil;
}

- (NSString *)fetchReactionDetailV2:(NSDictionary *)param
                           callback:(EMWrapperCallback *)callback {
    // TODO(HIM-24453): wire to iOS Reaction V2 API once exposed in iOS SDK 5.3.0.
    EMError *err = [EMError errorWithDescription:@"Reaction V2 requires iOS SDK 5.3.0 Reaction V2 support"
                                            code:EMErrorGeneral];
    [self wrapperCallback:callback error:err object:nil];
    return nil;
}

- (NSString *)getLocalReactionSummaryV2:(NSDictionary *)param
                               callback:(EMWrapperCallback *)callback {
    // TODO(HIM-24453): wire to iOS Reaction V2 API once exposed in iOS SDK 5.3.0.
    return [@{} toJsonString];
}

- (NSString *)getLocalOwnReactionsV2:(NSDictionary *)param
                            callback:(EMWrapperCallback *)callback {
    // TODO(HIM-24453): wire to iOS Reaction V2 API once exposed in iOS SDK 5.3.0.
    return [@{@"known": @NO, @"ret": @[]} toJsonString];
}

- (NSString *)getOwnReactionStateV2:(NSDictionary *)param
                           callback:(EMWrapperCallback *)callback {
    // TODO(HIM-24453): wire to iOS Reaction V2 API once exposed in iOS SDK 5.3.0.
    return [@{@"ret": @0} toJsonString];
}

#pragma mark - Listeners

- (void)registerEaseListener {
    [EMClient.sharedClient.chatManager addDelegate:self delegateQueue:nil];
    [EMClient.sharedClient.chatManager addConversationDelegate:self delegateQueue:nil];
}

- (void)conversationListDidUpdate:(NSArray<EMConversation *> *)aConversationList {
    [EMWrapperHelper.shared.listener onReceive:chatListener method:onConversationsUpdate info:nil];
}

- (void)messagesDidReceive:(NSArray<EMChatMessage *> *)aMessages {
    NSMutableArray *ary = [NSMutableArray array];
    for (EMChatMessage *msg in aMessages) {
        [ary addObject:[msg toJson]];
    }

    [EMWrapperHelper.shared.listener onReceive:chatListener method:onMessagesReceived info:[ary toJsonString]];
}

- (void)cmdMessagesDidReceive:(NSArray<EMChatMessage *> *)aCmdMessages {
    NSMutableArray *ary = [NSMutableArray array];
    for (EMChatMessage *msg in aCmdMessages) {
        [ary addObject:[msg toJson]];
    }

    [EMWrapperHelper.shared.listener onReceive:chatListener method:onCmdMessagesReceived info:[ary toJsonString]];
}

- (void)onStreamMessagesReceived:(NSArray<EMChatMessage *> *)messages {
    NSMutableArray *ary = [NSMutableArray array];
    for (EMChatMessage *msg in messages) {
        [ary addObject:[msg toJson]];
    }

    [EMWrapperHelper.shared.listener onReceive:chatListener method:onStreamMessagesReceived info:[ary toJsonString]];
}

- (void)onMessageReadReceipts:(NSArray<EMMessageReadReceipt *> *)aReceipts {
    NSMutableArray *ary = [NSMutableArray array];
    for (EMMessageReadReceipt *receipt in aReceipts) {
        [ary addObject:[receipt toJson]];
    }

    [EMWrapperHelper.shared.listener onReceive:chatListener method:onMessageReadReceipts info:[ary toJsonString]];
}

- (void)messagesDidDeliver:(NSArray<EMChatMessage *> *)aMessages {
    NSMutableArray *ary = [NSMutableArray array];
    for (EMChatMessage *msg in aMessages) {
        [ary addObject:[msg toJson]];
    }

    [EMWrapperHelper.shared.listener onReceive:chatListener method:onMessagesDelivered info:[ary toJsonString]];
}

- (void)messagesInfoDidRecall:(NSArray<EMRecallMessageInfo *> *)aRecallMessagesInfo {
    NSMutableArray *recallMessageInfoArray = [NSMutableArray array];
    for (EMRecallMessageInfo *info in aRecallMessagesInfo) {
        [recallMessageInfoArray addObject:[info toJson]];
    }

    [EMWrapperHelper.shared.listener onReceive:chatListener method:onMessagesRecalledByExt info:[recallMessageInfoArray toJsonString]];
}

- (void)messageStatusDidChange:(EMChatMessage *)aMessage error:(EMError *)aError {

}

- (void)messageAttachmentStatusDidChange:(EMChatMessage *)aMessage error:(EMError *)aError {

}

- (void)messageReactionDidChange:(NSArray<EMMessageReactionChange *> * _Nonnull)changes {
    NSMutableArray *ary = [NSMutableArray array];
    for (EMMessageReactionChange *change in changes) {
        [ary addObject:[change toJson]];
    }

    [EMWrapperHelper.shared.listener onReceive:chatListener method:onMessageReactionDidChange info:[ary toJsonString]];
}

- (void)onMessageContentChanged:(EMChatMessage *)message operatorId:(NSString *)operatorId operationTime:(NSUInteger)operationTime {
    NSDictionary *info = @{
        @"msg": message.toJson,
        @"operatorId": operatorId ?: @"",
        @"operationTime": @(operationTime),
    };
    [EMWrapperHelper.shared.listener onReceive:chatListener method:onMessageContentChanged info:info.toJsonString];
}

- (void)onMessagePinChanged:(NSString * _Nonnull)messageId conversationId:(NSString * _Nonnull)conversationId operation:(EMMessagePinOperation)pinOperation pinInfo:(EMMessagePinInfo * _Nonnull)pinInfo {
    NSDictionary *info = @{
        @"msgId": messageId ?: @"",
        @"convId": conversationId ?: @"",
        @"isPinned": (pinOperation == EMMessagePin) ? @(YES) : @(NO),
        @"operatorId": pinInfo.operatorId ?: @"",
        @"ts": @(pinInfo.pinTime)
    };
    [EMWrapperHelper.shared.listener onReceive:chatListener method:onMessagePinChanged info:info.toJsonString];
}

@end
