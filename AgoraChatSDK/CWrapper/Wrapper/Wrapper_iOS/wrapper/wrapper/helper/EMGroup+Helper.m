//
//  EMGroup+Helper.m
//  im_flutter_sdk
//
//  Created by 杜洁鹏 on 2020/9/28.
//

#import "EMGroup+Helper.h"

@implementation EMGroup (Helper)

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [NSMutableDictionary dictionary];
    ret[@"groupId"] = self.groupId;
    ret[@"name"] = self.groupName;
    ret[@"desc"] = self.description;
    ret[@"owner"] = self.owner;
    ret[@"announcement"] = self.announcement;
    ret[@"memberCount"] = @(self.occupantsCount);
    ret[@"memberList"] = self.memberList;
    ret[@"adminList"] = self.adminList;
    ret[@"blockList"] = self.blacklist;
    ret[@"muteList"] = self.muteList;
    ret[@"block"] = @(self.isBlocked);
    ret[@"isMuteAll"] = @(self.isMuteAllMembers);
    ret[@"isDisabled"] = @(self.isDisabled);
    ret[@"permissionType"] = @([EMGroup premissionTypeToInt:self.permissionType]);

    if (self.settings != nil) {
        ret[@"maxUserCount"] = @(self.settings.maxUsers);
        ret[@"ext"] = self.settings.ext;
        ret[@"isPublic"] = @(self.settings.isPublic);
        ret[@"joinApprovalRequired"] = @(self.settings.joinApprovalRequired);
        ret[@"allowInvites"] = @(self.settings.allowInvites);
    } else {
        ret[@"isPublic"] = @(self.isPublic);
    }

    ret[@"avatar"] = self.groupAvatar;

    return ret;
}

+ (int)premissionTypeToInt:(EMGroupPermissionType)type {
    int ret = -1;
    switch (type) {
        case EMGroupPermissionTypeNone:
            ret = -1;
            break;
        case EMGroupPermissionTypeMember:
            ret = 0;
            break;
        case EMGroupPermissionTypeAdmin:
            ret = 1;
            break;
        case EMGroupPermissionTypeOwner:
            ret = 2;
            break;
        default:
            break;
    }
    return ret;
}

+ (EMGroupPermissionType)premissionTypeFromInt:(int)type {
    EMGroupPermissionType ret = EMGroupPermissionTypeMember;
    switch (type) {
        case -1:
            ret = EMGroupPermissionTypeNone;
            break;
        case 0:
            ret = EMGroupPermissionTypeMember;
            break;
        case 1:
            ret = EMGroupPermissionTypeAdmin;
            break;
        case 2:
            ret = EMGroupPermissionTypeOwner;
            break;
        default:
            break;
    }
    return ret;
}

@end

@implementation EMGroupConfigs (Helper)

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [NSMutableDictionary dictionary];
    ret[@"isPublic"] = @(self.isPublic);
    ret[@"joinApprovalRequired"] = @(self.joinApprovalRequired);
    ret[@"allowInvites"] = @(self.allowInvites);
    ret[@"maxCount"] = @(self.maxUsers);
    ret[@"inviteNeedConfirm"] = @(self.IsInviteNeedConfirm);
    ret[@"ext"] = self.ext;
    return ret;
}

+ (EMGroupConfigs *)fromJson:(nullable NSDictionary *)dict {
    EMGroupConfigs *configs = [[EMGroupConfigs alloc] init];
    if (![dict isKindOfClass:[NSDictionary class]]) {
        return configs;
    }
    if (dict[@"isPublic"] != nil) {
        configs.isPublic = [dict[@"isPublic"] boolValue];
    }
    if (dict[@"joinApprovalRequired"] != nil) {
        configs.joinApprovalRequired = [dict[@"joinApprovalRequired"] boolValue];
    }
    if (dict[@"allowInvites"] != nil) {
        configs.allowInvites = [dict[@"allowInvites"] boolValue];
    }
    if (dict[@"maxCount"] != nil) {
        configs.maxUsers = [dict[@"maxCount"] integerValue];
    }
    if (dict[@"inviteNeedConfirm"] != nil) {
        configs.IsInviteNeedConfirm = [dict[@"inviteNeedConfirm"] boolValue];
    }
    if ([dict[@"ext"] isKindOfClass:[NSString class]]) {
        configs.ext = dict[@"ext"];
    }
    return configs;
}

+ (EMGroupConfigsType)configsTypeFromMask:(int)optionsMask {
    // C# GroupOptionChangeType:
    //   IsPublic = 1 << 0, JoinApprovalRequired = 1 << 1, AllowInvites = 1 << 2,
    //   MaxUsers = 1 << 3, InviteNeedConfirm = 1 << 4, Extension = 1 << 5
    // iOS EMGroupConfigsType:
    //   AllowInvites = 1 << 0, MaxUsers = 1 << 1, InviteNeedConfirm = 1 << 2,
    //   JoinApprovalRequired = 1 << 3, IsPublic = 1 << 4, Ext = 1 << 5
    EMGroupConfigsType types = 0;
    if (optionsMask & (1 << 0)) types |= EMGroupConfigsTypeIsPublic;
    if (optionsMask & (1 << 1)) types |= EMGroupConfigsTypeJoinApprovalRequired;
    if (optionsMask & (1 << 2)) types |= EMGroupConfigsTypeAllowInvites;
    if (optionsMask & (1 << 3)) types |= EMGroupConfigsTypeMaxUsers;
    if (optionsMask & (1 << 4)) types |= EMGroupConfigsTypeInviteNeedConfirm;
    if (optionsMask & (1 << 5)) types |= EMGroupConfigsTypeExt;
    return types;
}

@end


@implementation EMGroupSharedFile (Helper)
- (NSDictionary *)toJson {
    NSMutableDictionary *data = [NSMutableDictionary dictionary];
    data[@"fileId"] = self.fileId;
    data[@"name"] = self.fileName;
    data[@"owner"] = self.fileOwner;
    data[@"createTime"] = @(self.createdAt);
    data[@"fileSize"] = @(self.fileSize);
    return data;
}

@end


@implementation EMGroupMemberInfo (Helper)
- (NSDictionary *)toJson {
    NSMutableDictionary *data = [NSMutableDictionary dictionary];
    data[@"memberId"] = self.userId ?: @"";
    data[@"joinedTimestamp"] = @(self.joinedTimestamp);
    data[@"role"] = @([EMGroup premissionTypeToInt:self.role]);
    data[@"namecard"] = self.namecard ?: @"";
    data[@"avatar"] = self.avatarUrl ?: @"";
    data[@"nickname"] = self.nickname ?: @"";
    data[@"updateTime"] = @(0);
    return data;
}

@end
