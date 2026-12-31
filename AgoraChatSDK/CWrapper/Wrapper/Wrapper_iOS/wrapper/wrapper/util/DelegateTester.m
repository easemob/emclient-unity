//
//  DelegateTester.m
//  wrapper
//
//  Created by 杜洁鹏 on 2022/12/28.
//

#import "DelegateTester.h"
#import "EMClientWrapper.h"

@implementation DelegateTester {
    EMChatroom *_room;
    EMGroup *_group;
}

+ (DelegateTester *)shared {
    static DelegateTester *tester_;
    static dispatch_once_t onceToken;
    dispatch_once(&onceToken, ^{
        tester_ = [[DelegateTester alloc] init];
    });
    return tester_;
}


- (void)startTest {
    [self connnectDelegateTest];
    [self multiDeviceDelegateTest];
    [self contactDelegateTest];
    [self chatManagerDelegateTest];
    NSArray<EMGroup *> *groups = [EMClient.sharedClient.groupManager getJoinedGroups];
    _group = groups.firstObject ?: [EMGroup groupWithId:@"test_group"];
    [self groupManagerDelegateTest];
    EMPageResult *pages = [EMClient.sharedClient.roomManager getChatroomsFromServerWithPage:0 pageSize:10 error:nil];
    _room = pages.list.firstObject ?: [EMChatroom chatroomWithId:@"test_room"];
    [self roomManagerDelegateTest];
    [self presenceManagerTest];
    [self threadManagerTest];
    [self userInfoManagerTest];
}


- (void)connnectDelegateTest {
    [EMClientWrapper.shared connectionStateDidChange:EMConnectionConnected];
    [EMClientWrapper.shared connectionStateDidChange:EMConnectionDisconnected];
    EMLoginExtensionInfo *loginInfo = [[EMLoginExtensionInfo alloc] init];
    [EMClientWrapper.shared userAccountDidLoginFromOtherDeviceWithInfo:loginInfo];
    [EMClientWrapper.shared userAccountDidRemoveFromServer];
    [EMClientWrapper.shared userDidForbidByServer];
    [EMClientWrapper.shared userAccountDidForcedToLogout:[EMError errorWithDescription:@"" code:EMErrorUserKickedByChangePassword]];
    [EMClientWrapper.shared userAccountDidForcedToLogout:[EMError errorWithDescription:@"" code:EMErrorUserLoginTooManyDevices]];
    [EMClientWrapper.shared userAccountDidForcedToLogout:[EMError errorWithDescription:@"" code:EMErrorUserKickedByOtherDevice]];
    [EMClientWrapper.shared userAccountDidForcedToLogout:[EMError errorWithDescription:@"" code:EMErrorUserAuthenticationFailed]];
    [EMClientWrapper.shared tokenWillExpire:EMErrorTokeWillExpire];
    [EMClientWrapper.shared tokenDidExpire:EMErrorTokenExpire];
    [EMClientWrapper.shared onOfflineMessageSyncStart];
    [EMClientWrapper.shared onOfflineMessageSyncFinish];
    [EMClientWrapper.shared syncDataStartWithType:EMDataSyncTypeConversations];
    [EMClientWrapper.shared syncDataFinished:nil type:EMDataSyncTypeConversations];
    [EMClientWrapper.shared onDatabaseOpened:nil username:@"test_user"];
}

- (void)multiDeviceDelegateTest {
    [EMClientWrapper.shared multiDevicesContactEventDidReceive:EMMultiDevicesEventContactAccept username:@"username" ext:@"ext"];
    [EMClientWrapper.shared multiDevicesGroupEventDidReceive:EMMultiDevicesEventGroupInviteAccept groupId:@"groupId" ext:@[@"userId1", @"userId2"]];
    [EMClientWrapper.shared multiDevicesChatThreadEventDidReceive:EMMultiDevicesEventChatThreadJoin threadId:@"threadId" ext:@[@"userId", @"userId2"]];
}

- (void)contactDelegateTest {
    [EMClientWrapper.shared.contactManagerWrapper friendRequestDidApproveByUser:@"test"];
    [EMClientWrapper.shared.contactManagerWrapper friendRequestDidDeclineByUser:@"test"];
    [EMClientWrapper.shared.contactManagerWrapper friendshipDidRemoveByUser:@"test"];
    [EMClientWrapper.shared.contactManagerWrapper friendshipDidAddByUser:@"test"];
    [EMClientWrapper.shared.contactManagerWrapper friendRequestDidReceiveFromUser:@"test" message:@"message"];
    EMContact *contact = [[EMContact alloc] initWithUserId:@"test" remark:@"remark" createAt:1000];
    [EMClientWrapper.shared.contactManagerWrapper onFriendInfoChanged:contact];
}

- (void)chatManagerDelegateTest {
    EMConversation *conv1 = [EMClient.sharedClient.chatManager getConversation:@"chat" type:EMConversationTypeChat createIfNotExist:YES];
    EMConversation *conv2 = [EMClient.sharedClient.chatManager getConversation:@"group" type:EMConversationTypeGroupChat createIfNotExist:YES];
    EMConversation *conv3 = [EMClient.sharedClient.chatManager getConversation:@"room" type:EMConversationTypeChatRoom createIfNotExist:YES];
    [EMClientWrapper.shared.chatManager conversationListDidUpdate:@[conv1, conv2, conv3]];

    EMTextMessageBody *body = [[EMTextMessageBody alloc] initWithText:@"hello"];
    EMChatMessage *msg1 = [[EMChatMessage alloc] initWithConversationID:@"chat" body:body ext:@{@"key": @"value"}];
    EMChatMessage *msg2 = [[EMChatMessage alloc] initWithConversationID:@"group" body:body ext:@{@"key": @"value"}];
    EMChatMessage *msg3 = [[EMChatMessage alloc] initWithConversationID:@"room" body:body ext:@{@"key": @"value"}];
    [EMClientWrapper.shared.chatManager messagesDidReceive:@[msg1, msg2, msg3]];
    [EMClientWrapper.shared.chatManager onStreamMessagesReceived:@[msg1]];
    EMCmdMessageBody *cmdBody = [[EMCmdMessageBody alloc] initWithAction:@"action"];
    cmdBody.isDeliverOnlineOnly = YES;
    EMChatMessage *cmdMsg = [[EMChatMessage alloc] initWithConversationID:@"cmd" body:cmdBody ext:@{@"key": @"value"}];
    [EMClientWrapper.shared.chatManager cmdMessagesDidReceive:@[cmdMsg]];

    EMMessageReadReceipt *receipt = [[EMMessageReadReceipt alloc] init];
    [EMClientWrapper.shared.chatManager onMessageReadReceipts:@[receipt]];
    [EMClientWrapper.shared.chatManager messagesDidDeliver:@[msg1, msg2, msg3]];

    EMRecallMessageInfo *recall = [[EMRecallMessageInfo alloc] init];
    recall.recallBy = @"recallBy";
    recall.recallMessageId = @"messageId";
    recall.ext = @"ext";
    recall.recallMessage = msg1;
    recall.conversationId = @"conversationId";
    [EMClientWrapper.shared.chatManager messagesInfoDidRecall:@[recall]];

    [EMClientWrapper.shared.chatManager messageStatusDidChange:msg1 error:[EMError errorWithDescription:@"status change" code:EMErrorGeneral]];
    [EMClientWrapper.shared.chatManager messageAttachmentStatusDidChange:msg1 error:[EMError errorWithDescription:@"status change" code:EMErrorGeneral]];
}

- (void)groupManagerDelegateTest {
    [EMClientWrapper.shared.groupManagerWrapper groupInvitationDidReceive:@"groupId" groupName:@"groupName" inviter:@"inviter" message:@"message"];
    [EMClientWrapper.shared.groupManagerWrapper groupInvitationDidAccept:_group invitee:@"invitee"];
    [EMClientWrapper.shared.groupManagerWrapper groupInvitationDidDecline:_group invitee:@"invitee" reason:@"reason"];
    [EMClientWrapper.shared.groupManagerWrapper didJoinGroup:_group inviter:@"inviter" message:@"message"];
    [EMClientWrapper.shared.groupManagerWrapper didLeaveGroup:_group reason:EMGroupLeaveReasonDestroyed];
    [EMClientWrapper.shared.groupManagerWrapper didLeaveGroup:_group reason:EMGroupLeaveReasonBeRemoved];
    [EMClientWrapper.shared.groupManagerWrapper joinGroupRequestDidReceive:_group user:@"user" reason:@"reason"];
    [EMClientWrapper.shared.groupManagerWrapper joinGroupRequestDidDecline:_group.groupId reason:@"reason" decliner:@"decliner" applicant:@"applicant"];
    [EMClientWrapper.shared.groupManagerWrapper joinGroupRequestDidApprove:_group];
    [EMClientWrapper.shared.groupManagerWrapper groupListDidUpdate:@[_group]];
    [EMClientWrapper.shared.groupManagerWrapper groupMuteListDidUpdate:_group addedMutedMembers:@[@"user"] muteExpire:1000000];
    [EMClientWrapper.shared.groupManagerWrapper groupMuteListDidUpdate:_group removedMutedMembers:@[@"user"]];
    [EMClientWrapper.shared.groupManagerWrapper groupWhiteListDidUpdate:_group addedWhiteListMembers:@[@"user"]];
    [EMClientWrapper.shared.groupManagerWrapper groupWhiteListDidUpdate:_group removedWhiteListMembers:@[@"user"]];
    [EMClientWrapper.shared.groupManagerWrapper groupAllMemberMuteChanged:_group isAllMemberMuted:YES];
    [EMClientWrapper.shared.groupManagerWrapper groupAdminListDidUpdate:_group addedAdmin:@"addedAdmin"];
    [EMClientWrapper.shared.groupManagerWrapper groupAdminListDidUpdate:_group removedAdmin:@"removedAdmin"];
    [EMClientWrapper.shared.groupManagerWrapper groupOwnerDidUpdate:_group newOwner:@"newOwner" oldOwner:@"oldOwner"];
    [EMClientWrapper.shared.groupManagerWrapper userDidJoinGroup:_group users:@[@"user1", @"user2"]];
    [EMClientWrapper.shared.groupManagerWrapper userDidLeaveGroup:_group users:@[@"user1", @"user2"]];
    [EMClientWrapper.shared.groupManagerWrapper groupAnnouncementDidUpdate:_group announcement:@"announcement"];

    EMGroupSharedFile *file = [[EMGroupSharedFile alloc] init];
    [EMClientWrapper.shared.groupManagerWrapper groupFileListDidUpdate:_group addedSharedFile:file];
    [EMClientWrapper.shared.groupManagerWrapper groupFileListDidUpdate:_group removedSharedFile:@"fileId"];
    [EMClientWrapper.shared.groupManagerWrapper groupStateChanged:_group isDisabled:YES];
    [EMClientWrapper.shared.groupManagerWrapper groupSpecificationDidUpdate:_group];
    [EMClientWrapper.shared.groupManagerWrapper onUserGroupNamecardChanged:_group.groupId userId:@"user1" namecard:@"nick1"];
}

- (void)roomManagerDelegateTest {
    [EMClientWrapper.shared.roomManagerWrapper userDidJoinChatroom:_room user:@"user" ext:@"ext"];
    [EMClientWrapper.shared.roomManagerWrapper userDidLeaveChatroom:_room user:@"user"];
    [EMClientWrapper.shared.roomManagerWrapper didDismissFromChatroom:_room reason:EMChatroomBeKickedReasonOffline];
    [EMClientWrapper.shared.roomManagerWrapper didDismissFromChatroom:_room reason:EMChatroomBeKickedReasonDestroyed];
    [EMClientWrapper.shared.roomManagerWrapper didDismissFromChatroom:_room reason:EMChatroomBeKickedReasonBeRemoved];
    [EMClientWrapper.shared.roomManagerWrapper chatroomSpecificationDidUpdate:_room];

    NSMutableDictionary<NSString *, NSNumber *> *mutedMembersDict = [NSMutableDictionary dictionary];
    mutedMembersDict[@"user1"] = @(123456789);
    mutedMembersDict[@"user2"] = @(987654321);
    [EMClientWrapper.shared.roomManagerWrapper chatroomMuteListDidUpdate:_room addedMutedMembers:mutedMembersDict];

    [EMClientWrapper.shared.roomManagerWrapper chatroomMuteListDidUpdate:_room removedMutedMembers:@[@"user1", @"user2"]];
    [EMClientWrapper.shared.roomManagerWrapper chatroomWhiteListDidUpdate:_room addedWhiteListMembers:@[@"user1", @"user2"]];
    [EMClientWrapper.shared.roomManagerWrapper chatroomWhiteListDidUpdate:_room removedWhiteListMembers:@[@"user1", @"user2"]];
    [EMClientWrapper.shared.roomManagerWrapper chatroomAllMemberMuteChanged:_room isAllMemberMuted:YES];
    [EMClientWrapper.shared.roomManagerWrapper chatroomAdminListDidUpdate:_room addedAdmin:@"addedAdmin"];
    [EMClientWrapper.shared.roomManagerWrapper chatroomAdminListDidUpdate:_room removedAdmin:@"addedAdmin"];
    [EMClientWrapper.shared.roomManagerWrapper chatroomOwnerDidUpdate:_room newOwner:@"newOwner" oldOwner:@"oldOwner"];
    [EMClientWrapper.shared.roomManagerWrapper chatroomAnnouncementDidUpdate:_room announcement:@"announcement"];
    [EMClientWrapper.shared.roomManagerWrapper chatroomAttributesDidUpdated:_room.chatroomId attributeMap:@{@"key": @"value"} from:@"from"];
    [EMClientWrapper.shared.roomManagerWrapper chatroomAttributesDidRemoved:_room.chatroomId attributes:@[@"key"] from:@"from"];
}

- (void)presenceManagerTest {
    EMPresence *presence = [[EMPresence alloc] init];
    presence.publisher = @"publisher";

    EMPresenceStatusDetail *detail = [[EMPresenceStatusDetail alloc] init];
    detail.status = 10;
    detail.device = @"android";

    presence.statusDetails = @[detail];
    presence.statusDescription = @"hahaha";
    [EMClientWrapper.shared.presenceManagerWrapper presenceStatusDidChanged:@[presence]];
}

- (void)threadManagerTest {
    EMChatThreadEvent *event = [[EMChatThreadEvent alloc] init];
    [EMClientWrapper.shared.chatThreadManagerWrapper onChatThreadCreate:event];
    [EMClientWrapper.shared.chatThreadManagerWrapper onChatThreadUpdate:event];
    [EMClientWrapper.shared.chatThreadManagerWrapper onChatThreadDestroy:event];
    [EMClientWrapper.shared.chatThreadManagerWrapper onUserKickOutOfChatThread:event];
}

- (void)userInfoManagerTest {
    EMUserInfo *info = [[EMUserInfo alloc] init];
    info.userId = @"user1";
    info.nickname = @"nick1";
    [EMClientWrapper.shared.userInfoManagerWrapper onSelfUserInfoUpdate:info];
    [EMClientWrapper.shared.userInfoManagerWrapper onUserInfoUpdate:@{@"user1": info}];
}

@end
