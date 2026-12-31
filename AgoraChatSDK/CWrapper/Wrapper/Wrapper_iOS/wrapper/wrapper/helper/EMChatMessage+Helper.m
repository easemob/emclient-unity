//
//  EMChatMessage+Helper.m
//  Pods
//
//  Created by 杜洁鹏 on 2020/9/11.
//

#import "EMChatMessage+Helper.h"
#import "EMChatThread+Helper.h"
#import "NSDictionary+Category.h"
#import "NSArray+Category.h"
#import "Mode.h"

@implementation EMChatMessage (Helper)

+ (nullable EMChatMessage *)fromJson:(NSDictionary *)aJson
{
    if (![aJson isKindOfClass:[NSDictionary class]]) {
        return nil;
    }

    NSString *from = aJson[@"from"];
    if (from.length == 0) {
        from = EMClient.sharedClient.currentUsername ?: @"";
    }

    NSString *to = aJson[@"to"] ?: @"";
    NSString *conversationId = aJson[@"convId"] ?: to;

    NSMutableArray<EMMessageBody *> *parsedBodies = [NSMutableArray array];
    NSArray *bodiesJson = aJson[@"bodies"];
    if ([bodiesJson isKindOfClass:[NSArray class]] && bodiesJson.count > 0) {
        for (id item in bodiesJson) {
            if ([item isKindOfClass:[NSDictionary class]]) {
                EMMessageBody *b = [EMMessageBody fromJson:item];
                if (b) {
                    [parsedBodies addObject:b];
                }
            }
        }
    }

    EMChatMessage *msg = nil;
    if (parsedBodies.count > 1) {
        msg = [[EMChatMessage alloc] initWithConversationID:conversationId
                                                     bodies:parsedBodies
                                                        ext:nil];
        msg.from = from;
        msg.to = to;
    } else {
        EMMessageBody *body = parsedBodies.firstObject ?: [EMMessageBody fromJson:aJson[@"body"]];
        if (!body) {
            return nil;
        }
        msg = [[EMChatMessage alloc] initWithConversationID:conversationId
                                                       from:from
                                                         to:to
                                                       body:body
                                                        ext:nil];
    }

    if (!msg) {
        return nil;
    }

    if (aJson[@"msgId"]) {
        msg.messageId = aJson[@"msgId"];
    }

    msg.direction = ([aJson[@"direction"] intValue] == 0 ? EMMessageDirectionSend : EMMessageDirectionReceive);
    msg.chatType = [EMChatMessage chatTypeFromInt:[aJson[@"chatType"] intValue]];
    msg.status = [msg statusFromInt:[aJson[@"status"] intValue]];
    if (aJson[@"localTime"] != nil) {
        msg.localTime = [aJson[@"localTime"] longLongValue];
    }
    if (aJson[@"serverTime"] != nil) {
        msg.timestamp = [aJson[@"serverTime"] longLongValue];
    }
    if (aJson[@"hasDeliverAck"] != nil) {
        msg.isDeliverAcked = [aJson[@"hasDeliverAck"] boolValue];
    }
    if (aJson[@"isNeedReadReceipt"] != nil) {
        msg.isNeedReadReceipt = [aJson[@"isNeedReadReceipt"] boolValue];
    }
    if (aJson[@"priority"] != nil) {
        msg.priority = [aJson[@"priority"] integerValue];
    }
    if (aJson[@"deliverOnlineOnly"] != nil) {
        msg.deliverOnlineOnly = [aJson[@"deliverOnlineOnly"] boolValue];
    }
    if (aJson[@"conversationUpdateEnabled"] != nil) {
        msg.conversationUpdateEnabled = [aJson[@"conversationUpdateEnabled"] boolValue];
    }
    if (aJson[@"unreadEnabled"] != nil) {
        msg.unreadEnabled = [aJson[@"unreadEnabled"] boolValue];
    }
    if (aJson[@"historyStorageEnabled"] != nil) {
        msg.historyStorageEnabled = [aJson[@"historyStorageEnabled"] boolValue];
    }
    msg.isChatThreadMessage = [aJson[@"isThread"] boolValue];
    if ([aJson[@"attr"] isKindOfClass:[NSDictionary class]]) {
        msg.ext = [EMChatMessage extFromJson:aJson[@"attr"]];
    }
    if ([aJson[@"receiverList"] isKindOfClass:[NSArray class]]) {
        msg.receiverList = aJson[@"receiverList"];
    }
    return msg;
}

+ (nullable NSDictionary *)extFromJson:(NSDictionary *)aJson
{
    if (![aJson isKindOfClass:[NSDictionary class]]) {
        return nil;
    }

    NSMutableDictionary *extDict = [NSMutableDictionary dictionary];
    NSArray *keys = aJson.allKeys;
    for (NSString *key in keys) {
        NSDictionary *valueDict = aJson[key];
        if (![valueDict isKindOfClass:[NSDictionary class]]) {
            continue;
        }
        NSString *type = valueDict[@"type"];
        id rawValue = valueDict[@"value"];
        if ([type isEqualToString:@"b"]) {
            if ([rawValue isKindOfClass:[NSString class]]) {
                extDict[key] = @(!([[((NSString *)rawValue) lowercaseString] isEqualToString:@"false"]));
            } else {
                extDict[key] = @([rawValue boolValue]);
            }
        } else if ([type isEqualToString:@"i"]) {
            extDict[key] = @([rawValue intValue]);
        } else if ([type isEqualToString:@"l"]) {
            extDict[key] = @([rawValue longLongValue]);
        } else if ([type isEqualToString:@"f"]) {
            extDict[key] = @([rawValue floatValue]);
        } else if ([type isEqualToString:@"d"]) {
            extDict[key] = @([rawValue doubleValue]);
        } else if ([type isEqualToString:@"str"]) {
            extDict[key] = rawValue;
        } else if ([type isEqualToString:@"jstr"]) {
            if ([rawValue isKindOfClass:[NSDictionary class]] || [rawValue isKindOfClass:[NSArray class]]) {
                extDict[key] = rawValue;
            } else if ([rawValue isKindOfClass:[NSString class]]) {
                NSString *jsonText = (NSString *)rawValue;
                id parsed = nil;
                if (jsonText.length > 0) {
                    NSData *data = [jsonText dataUsingEncoding:NSUTF8StringEncoding];
                    parsed = [NSJSONSerialization JSONObjectWithData:data options:0 error:nil];
                }
                if ([parsed isKindOfClass:[NSDictionary class]] || [parsed isKindOfClass:[NSArray class]]) {
                    extDict[key] = parsed;
                } else {
                    extDict[key] = jsonText;
                }
            }
        }
    }
    return extDict;
}

+ (nullable NSDictionary *)extToJson:(nullable NSDictionary *)aExt
{
    if (!aExt || aExt.count == 0) {
        return nil;
    }
    NSMutableDictionary *dict = [NSMutableDictionary dictionary];
    for (NSString *key in aExt.allKeys) {
        id value = aExt[key];
        if ([value isKindOfClass:[NSNumber class]]) {
            const char *objCType = [((NSNumber *)value) objCType];
            if (strcmp(objCType, @encode(float)) == 0) {
                dict[key] = @{@"type": @"f", @"value": value};
            } else if (strcmp(objCType, @encode(double)) == 0) {
                dict[key] = @{@"type": @"d", @"value": value};
            } else if (strcmp(objCType, @encode(int)) == 0) {
                dict[key] = @{@"type": @"i", @"value": value};
            } else if (strcmp(objCType, @encode(long)) == 0 || strcmp(objCType, @encode(long long)) == 0) {
                dict[key] = @{@"type": @"l", @"value": value};
            } else {
                dict[key] = @{@"type": @"b", @"value": [value boolValue] ? @"True" : @"False"};
            }
        } else if ([value isKindOfClass:[NSDictionary class]] || [value isKindOfClass:[NSArray class]]) {
            dict[key] = @{@"type": @"jstr", @"value": value};
        } else if ([value isKindOfClass:[NSString class]]) {
            dict[key] = @{@"type": @"str", @"value": value};
        }
    }
    return dict;
}

- (NSDictionary *)toJson
{
    NSMutableDictionary *ret = [NSMutableDictionary dictionary];
    ret[@"from"] = self.from;
    ret[@"msgId"] = self.messageId;
    ret[@"to"] = self.to;
    ret[@"convId"] = self.conversationId;
    ret[@"isRead"] = @(self.isRead);
    ret[@"hasDeliverAck"] = @(self.isDeliverAcked);
    ret[@"isNeedReadReceipt"] = @(self.isNeedReadReceipt);
    ret[@"isPeerRead"] = @(self.isPeerRead);
    ret[@"readReceiptCount"] = @(self.groupReadReceiptCount);
    ret[@"serverTime"] = @(self.timestamp);
    ret[@"localTime"] = @(self.localTime);
    ret[@"status"] = @([self statusToInt:self.status]);
    ret[@"chatType"] = @([EMChatMessage chatTypeToInt:self.chatType]);
    ret[@"isThread"] = @(self.isChatThreadMessage);
    ret[@"direction"] = self.direction == EMMessageDirectionSend ? @(0) : @(1);
    ret[@"body"] = [self.body toJson];
    if (self.bodies.count > 0) {
        NSMutableArray *bodiesArr = [NSMutableArray arrayWithCapacity:self.bodies.count];
        for (EMMessageBody *b in self.bodies) {
            NSDictionary *bJson = [b toJson];
            if (bJson) {
                [bodiesArr addObject:bJson];
            }
        }
        ret[@"bodies"] = bodiesArr;
    }
    ret[@"messageOnlineState"] = @(self.onlineState);
    ret[@"deliverOnlineOnly"] = @(self.deliverOnlineOnly);
    ret[@"broadcast"] = @(self.broadcast);
    ret[@"isContentReplaced"] = @(self.isContentReplaced);
    ret[@"conversationUpdateEnabled"] = @(self.conversationUpdateEnabled);
    ret[@"unreadEnabled"] = @(self.unreadEnabled);
    ret[@"historyStorageEnabled"] = @(self.historyStorageEnabled);
    if (self.senderInfo) {
        ret[@"senderInfo"] = [self.senderInfo toJson];
    }
    if (self.streamChunk) {
        ret[@"streamChunk"] = [self.streamChunk toJson];
    }
    NSDictionary *attrDict = [EMChatMessage extToJson:self.ext];
    if (attrDict) {
        ret[@"attr"] = attrDict;
    }
    return ret;
}

- (EMMessageStatus)statusFromInt:(int)aStatus {
    EMMessageStatus status = EMMessageStatusPending;
    switch (aStatus) {
        case 0:
            status = EMMessageStatusPending;
            break;
        case 1:
            status = EMMessageStatusDelivering;
            break;
        case 2:
            status = EMMessageStatusSucceed;
            break;
        case 3:
            status = EMMessageStatusFailed;
            break;
        default:
            break;
    }
    return status;
}

- (int)statusToInt:(EMMessageStatus)aStatus {
    int status = 0;
    switch (aStatus) {
        case EMMessageStatusPending:
            status = 0;
            break;
        case EMMessageStatusDelivering:
            status = 1;
            break;
        case EMMessageStatusSucceed:
            status = 2;
            break;
        case EMMessageStatusFailed:
            status = 3;
            break;
    }
    return status;
}

+ (EMChatType)chatTypeFromInt:(int)aType {
    EMChatType type = EMChatTypeChat;
    switch (aType) {
        case 0:
            type = EMChatTypeChat;
            break;
        case 1:
            type = EMChatTypeGroupChat;
            break;
        case 2:
            type = EMChatTypeChatRoom;
            break;
        default:
            break;
    }
    return type;
}

+ (int)chatTypeToInt:(EMChatType)aType {
    int type = 0;
    switch (aType) {
        case EMChatTypeChat:
            type = 0;
            break;
        case EMChatTypeGroupChat:
            type = 1;
            break;
        case EMChatTypeChatRoom:
            type = 2;
            break;
    }
    return type;
}

@end

@implementation EMMessageBody (Helper)

+ (EMMessageBodyType)bodyTypeFromInt:(int)aType {
    switch (aType) {
        case 0: return EMMessageBodyTypeText;
        case 1: return EMMessageBodyTypeImage;
        case 2: return EMMessageBodyTypeVideo;
        case 3: return EMMessageBodyTypeLocation;
        case 4: return EMMessageBodyTypeVoice;
        case 5: return EMMessageBodyTypeFile;
        case 6: return EMMessageBodyTypeCmd;
        case 7: return EMMessageBodyTypeCustom;
        case 8: return EMMessageBodyTypeCombine;
        default: return EMMessageBodyTypeText;
    }
}

+ (int)bodyTypeToInt:(EMMessageBodyType)aType {
    switch (aType) {
        case EMMessageBodyTypeText: return 0;
        case EMMessageBodyTypeImage: return 1;
        case EMMessageBodyTypeVideo: return 2;
        case EMMessageBodyTypeLocation: return 3;
        case EMMessageBodyTypeVoice: return 4;
        case EMMessageBodyTypeFile: return 5;
        case EMMessageBodyTypeCmd: return 6;
        case EMMessageBodyTypeCustom: return 7;
        case EMMessageBodyTypeCombine: return 8;
        default: return 0;
    }
}

+ (nullable EMMessageBody *)fromJson:(NSDictionary *)json {
    if (![json isKindOfClass:[NSDictionary class]]) {
        return nil;
    }
    EMMessageBody *ret = nil;
    NSDictionary *bodyJson = json[@"body"];
    int type = [json[@"type"] intValue];
    switch (type) {
        case 0:
            ret = [EMTextMessageBody fromJson:bodyJson];
            break;
        case 1:
            ret = [EMImageMessageBody fromJson:bodyJson];
            break;
        case 2:
            ret = [EMVideoMessageBody fromJson:bodyJson];
            break;
        case 3:
            ret = [EMLocationMessageBody fromJson:bodyJson];
            break;
        case 4:
            ret = [EMVoiceMessageBody fromJson:bodyJson];
            break;
        case 5:
            ret = [EMFileMessageBody fromJson:bodyJson];
            break;
        case 6:
            ret = [EMCmdMessageBody fromJson:bodyJson];
            break;
        case 7:
            ret = [EMCustomMessageBody fromJson:bodyJson];
            break;
        case 8:
            ret = [EMCombineMessageBody fromJson:bodyJson];
            break;
        default:
            break;
    }
    return ret;
}

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [NSMutableDictionary dictionary];
    ret[@"type"] = @([EMMessageBody bodyTypeToInt:self.type]);
    ret[@"operationTime"] = @(self.operationTime);
    ret[@"operationCount"] = @(self.operatorCount);
    ret[@"operatorId"] = self.operatorId ?: @"";
    return ret;
}

@end

#pragma mark - txt

@implementation EMTextMessageBody (Helper)

+ (EMMessageBody *)fromJson:(NSDictionary *)aJson {
    EMTextMessageBody *body = [[EMTextMessageBody alloc] initWithText:aJson[@"content"]];
    body.targetLanguages = aJson[@"targetLanguages"];
    return body;
}

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [[super toJson] mutableCopy];
    NSMutableDictionary *bodyDict = [NSMutableDictionary dictionary];
    bodyDict[@"content"] = self.text;
    bodyDict[@"targetLanguages"] = self.targetLanguages;
    bodyDict[@"translations"] = self.translations;
    ret[@"body"] = bodyDict;
    ret[@"type"] = @(0);
    return ret;
}

@end

#pragma mark - loc

@interface EMLocationMessageBody (Helper)
+ (EMMessageBody *)fromJson:(NSDictionary *)aJson;
- (NSDictionary *)toJson;
@end

@implementation EMLocationMessageBody (Helper)

+ (EMMessageBody *)fromJson:(NSDictionary *)aJson {
    double latitude = [aJson[@"latitude"] doubleValue];
    double longitude = [aJson[@"longitude"] doubleValue];
    NSString *address = aJson[@"address"];
    NSString *buildingName = aJson[@"buildingName"];

    EMLocationMessageBody *ret = [[EMLocationMessageBody alloc] initWithLatitude:latitude
                                                                       longitude:longitude
                                                                         address:address
                                                                    buildingName:buildingName];
    return ret;
}

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [[super toJson] mutableCopy];
    NSMutableDictionary *bodyDict = [NSMutableDictionary dictionary];
    bodyDict[@"address"] = self.address;
    bodyDict[@"latitude"] = @(self.latitude);
    bodyDict[@"longitude"] = @(self.longitude);
    bodyDict[@"buildingName"] = self.buildingName;
    ret[@"body"] = bodyDict;
    ret[@"type"] = @(3);
    return ret;
}

@end

#pragma mark - cmd

@interface EMCmdMessageBody (Helper)
+ (EMCmdMessageBody *)fromJson:(NSDictionary *)aJson;
- (NSDictionary *)toJson;
@end

@implementation EMCmdMessageBody (Helper)

+ (EMCmdMessageBody *)fromJson:(NSDictionary *)aJson {
    EMCmdMessageBody *ret = [[EMCmdMessageBody alloc] initWithAction:aJson[@"action"]];
    ret.isDeliverOnlineOnly = [aJson[@"deliverOnlineOnly"] boolValue];
    return ret;
}

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [[super toJson] mutableCopy];
    NSMutableDictionary *bodyDict = [NSMutableDictionary dictionary];
    bodyDict[@"action"] = self.action;
    bodyDict[@"deliverOnlineOnly"] = @(self.isDeliverOnlineOnly);
    ret[@"body"] = bodyDict;
    ret[@"type"] = @(6);
    return ret;
}

@end

#pragma mark - custom

@interface EMCustomMessageBody (Helper)
+ (EMCustomMessageBody *)fromJson:(NSDictionary *)aJson;
- (NSDictionary *)toJson;
@end

@implementation EMCustomMessageBody (Helper)

+ (EMCustomMessageBody *)fromJson:(NSDictionary *)aJson {
    NSDictionary *dic = aJson[@"params"];
    EMCustomMessageBody *ret = [[EMCustomMessageBody alloc] initWithEvent:aJson[@"event"]
                                                                customExt:dic];
    return ret;
}

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [[super toJson] mutableCopy];
    NSMutableDictionary *bodyDict = [NSMutableDictionary dictionary];
    bodyDict[@"event"] = self.event;
    bodyDict[@"params"] = self.customExt;
    ret[@"body"] = bodyDict;
    ret[@"type"] = @(7);
    return ret;
}

@end

#pragma mark - file

@interface EMFileMessageBody (Helper)
+ (EMMessageBody *)fromJson:(NSDictionary *)aJson;
- (NSDictionary *)toJson;
- (EMDownloadStatus)downloadStatusFromInt:(int)aStatus;
- (int)downloadStatusToInt:(EMDownloadStatus)aStatus;
@end

@implementation EMFileMessageBody (Helper)

+ (EMMessageBody *)fromJson:(NSDictionary *)aJson {
    NSString *path = aJson[@"localPath"] ?: @"";
    NSString *displayName = aJson[@"displayName"] ?: @"";
    EMFileMessageBody *ret = [[EMFileMessageBody alloc] initWithLocalPath:path
                                                              displayName:displayName];
    ret.secretKey = aJson[@"secret"];
    ret.remotePath = aJson[@"remotePath"];
    ret.fileLength = [aJson[@"fileSize"] longLongValue];
    ret.downloadStatus = [ret downloadStatusFromInt:[aJson[@"fileStatus"] intValue]];
    return ret;
}

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [[super toJson] mutableCopy];
    NSMutableDictionary *bodyDict = [NSMutableDictionary dictionary];
    bodyDict[@"localPath"] = self.localPath;
    bodyDict[@"displayName"] = self.displayName;
    bodyDict[@"secret"] = self.secretKey;
    bodyDict[@"remotePath"] = self.remotePath;
    bodyDict[@"fileSize"] = @(self.fileLength);
    bodyDict[@"fileStatus"] = @([self downloadStatusToInt:self.downloadStatus]);
    ret[@"body"] = bodyDict;
    ret[@"type"] = @(5);
    return ret;
}

- (EMDownloadStatus)downloadStatusFromInt:(int)aStatus {
    EMDownloadStatus ret = EMDownloadStatusPending;
    switch (aStatus) {
        case 0:
            ret = EMDownloadStatusDownloading;
            break;
        case 1:
            ret = EMDownloadStatusSucceed;
            break;
        case 2:
            ret = EMDownloadStatusFailed;
            break;
        case 3:
            ret = EMDownloadStatusPending;
            break;
        default:
            break;
    }
    return ret;
}

- (int)downloadStatusToInt:(EMDownloadStatus)aStatus {
    int ret = 0;
    switch (aStatus) {
        case EMDownloadStatusDownloading:
            ret = 0;
            break;
        case EMDownloadStatusSucceed:
            ret = 1;
            break;
        case EMDownloadStatusFailed:
            ret = 2;
            break;
        case EMDownloadStatusPending:
            ret = 3;
            break;
        default:
            break;
    }
    return ret;
}

@end

#pragma mark - img

@interface EMImageMessageBody (Helper)
+ (EMMessageBody *)fromJson:(NSDictionary *)aJson;
- (NSDictionary *)toJson;
@end

@implementation EMImageMessageBody (Helper)

+ (EMMessageBody *)fromJson:(NSDictionary *)aJson {
    NSString *path = aJson[@"localPath"] ?: @"";
    NSString *displayName = aJson[@"displayName"] ?: @"";
    BOOL isGif = [aJson[@"isGif"] boolValue];
    EMImageMessageBody *ret = nil;
    if (isGif) {
        ret = [[EMImageMessageBody alloc] initWithGifFilePath:path displayName:displayName];
        ret.isGif = YES;
    } else {
        ret = [[EMImageMessageBody alloc] initWithLocalPath:path displayName:displayName];
    }
    ret.secretKey = aJson[@"secret"];
    ret.remotePath = aJson[@"remotePath"];
    ret.fileLength = [aJson[@"fileSize"] longLongValue];
    ret.downloadStatus = [ret downloadStatusFromInt:[aJson[@"fileStatus"] intValue]];
    ret.thumbnailLocalPath = aJson[@"thumbnailLocalPath"];
    ret.thumbnailRemotePath = aJson[@"thumbnailRemotePath"];
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wdeprecated-declarations"
    ret.thumbnailSecretKey = aJson[@"thumbnailSecret"];
#pragma clang diagnostic pop
    ret.thumbnailDownloadStatus = [ret downloadStatusFromInt:[aJson[@"thumbnailStatus"] intValue]];
    ret.size = CGSizeMake([aJson[@"width"] floatValue], [aJson[@"height"] floatValue]);
    ret.thumbnailSize = CGSizeMake([aJson[@"thumbnailWidth"] floatValue], [aJson[@"thumbnailHeight"] floatValue]);
    BOOL sendOriginal = [aJson[@"sendOriginalImage"] boolValue];
    ret.isOriginalImage = sendOriginal;
    ret.compressionRatio = sendOriginal ? 1.0 : 0.6;
    if ([aJson[@"bigImageLocalPath"] isKindOfClass:[NSString class]] && [aJson[@"bigImageLocalPath"] length] > 0) {
        ret.bigImageLocalPath = aJson[@"bigImageLocalPath"];
    }
    if (aJson[@"bigImageStatus"] != nil) {
        ret.bigImageDownloadStatus = [ret downloadStatusFromInt:[aJson[@"bigImageStatus"] intValue]];
    }
    return ret;
}

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [[super toJson] mutableCopy];
    NSMutableDictionary *bodyDict = [NSMutableDictionary dictionary];
    bodyDict[@"thumbnailLocalPath"] = self.thumbnailLocalPath;
    bodyDict[@"thumbnailRemotePath"] = self.thumbnailRemotePath;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wdeprecated-declarations"
    bodyDict[@"thumbnailSecret"] = self.thumbnailSecretKey;
#pragma clang diagnostic pop
    bodyDict[@"thumbnailStatus"] = @([self downloadStatusToInt:self.thumbnailDownloadStatus]);
    bodyDict[@"fileStatus"] = @([self downloadStatusToInt:self.downloadStatus]);
    bodyDict[@"width"] = @(self.size.width);
    bodyDict[@"height"] = @(self.size.height);
    bodyDict[@"thumbnailWidth"] = @(self.thumbnailSize.width);
    bodyDict[@"thumbnailHeight"] = @(self.thumbnailSize.height);
    bodyDict[@"fileSize"] = @(self.fileLength);
    bodyDict[@"remotePath"] = self.remotePath;
    bodyDict[@"secret"] = self.secretKey;
    bodyDict[@"displayName"] = self.displayName;
    bodyDict[@"localPath"] = self.localPath;
    bodyDict[@"sendOriginalImage"] = @(self.isOriginalImage);
    bodyDict[@"isGif"] = @(self.isGif);
    bodyDict[@"bigImageLocalPath"] = self.bigImageLocalPath ?: @"";
    bodyDict[@"bigImageRemotePath"] = self.bigImageRemotePath ?: @"";
    bodyDict[@"bigImageStatus"] = @([self downloadStatusToInt:self.bigImageDownloadStatus]);
    int imageType = 0;
    if (self.isOriginalImage) {
        imageType = 1; // ImageType.Original
    } else if (self.bigImageRemotePath.length > 0 || self.remotePath.length > 0) {
        imageType = 2; // ImageType.Big
    }
    bodyDict[@"imageType"] = @(imageType);
    ret[@"body"] = bodyDict;
    ret[@"type"] = @(1);
    return ret;
}
@end

#pragma mark - video

@interface EMVideoMessageBody (Helper)
+ (EMVideoMessageBody *)fromJson:(NSDictionary *)aJson;
- (NSDictionary *)toJson;
@end

@implementation EMVideoMessageBody (Helper)
+ (EMVideoMessageBody *)fromJson:(NSDictionary *)aJson {
    NSString *path = aJson[@"localPath"] ?: @"";
    NSString *displayName = aJson[@"displayName"] ?: @"";
    EMVideoMessageBody *ret = [[EMVideoMessageBody alloc] initWithLocalPath:path displayName:displayName];
    ret.duration = [aJson[@"duration"] intValue];
    ret.secretKey = aJson[@"secret"];
    ret.remotePath = aJson[@"remotePath"];
    ret.fileLength = [aJson[@"fileSize"] longLongValue];
    ret.downloadStatus = [ret downloadStatusFromInt:[aJson[@"fileStatus"] intValue]];
    ret.thumbnailLocalPath = aJson[@"thumbnailLocalPath"];
    ret.thumbnailRemotePath = aJson[@"thumbnailRemotePath"];
    ret.thumbnailSecretKey = aJson[@"thumbnailSecret"];
    ret.thumbnailDownloadStatus = [ret downloadStatusFromInt:[aJson[@"thumbnailStatus"] intValue]];
    ret.thumbnailSize = CGSizeMake([aJson[@"width"] floatValue], [aJson[@"height"] floatValue]);
    return ret;
}

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [[super toJson] mutableCopy];
    NSMutableDictionary *bodyDict = [NSMutableDictionary dictionary];
    bodyDict[@"localPath"] = self.localPath;
    bodyDict[@"duration"] = @(self.duration);
    bodyDict[@"thumbnailLocalPath"] = self.thumbnailLocalPath;
    bodyDict[@"secret"] = self.secretKey;
    bodyDict[@"remotePath"] = self.remotePath;
    bodyDict[@"thumbnailRemotePath"] = self.thumbnailRemotePath;
    bodyDict[@"thumbnailSecret"] = self.thumbnailSecretKey;
    bodyDict[@"thumbnailStatus"] = @([self downloadStatusToInt:self.thumbnailDownloadStatus]);
    bodyDict[@"fileStatus"] = @([self downloadStatusToInt:self.downloadStatus]);
    bodyDict[@"width"] = @(self.thumbnailSize.width);
    bodyDict[@"height"] = @(self.thumbnailSize.height);
    bodyDict[@"fileSize"] = @(self.fileLength);
    bodyDict[@"displayName"] = self.displayName;
    ret[@"body"] = bodyDict;
    ret[@"type"] = @(2);
    return ret;
}
@end

#pragma mark - voice

@interface EMVoiceMessageBody (Helper)
+ (EMVoiceMessageBody *)fromJson:(NSDictionary *)aJson;
- (NSDictionary *)toJson;
@end

@implementation EMVoiceMessageBody (Helper)
+ (EMVoiceMessageBody *)fromJson:(NSDictionary *)aJson {
    NSString *path = aJson[@"localPath"] ?: @"";
    NSString *displayName = aJson[@"displayName"] ?: @"";
    EMVoiceMessageBody *ret = [[EMVoiceMessageBody alloc] initWithLocalPath:path displayName:displayName];
    ret.secretKey = aJson[@"secret"];
    ret.remotePath = aJson[@"remotePath"];
    ret.duration = [aJson[@"duration"] intValue];
    ret.downloadStatus = [ret downloadStatusFromInt:[aJson[@"fileStatus"] intValue]];
    return ret;
}

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [[super toJson] mutableCopy];
    NSMutableDictionary *bodyDict = [NSMutableDictionary dictionary];
    bodyDict[@"duration"] = @(self.duration);
    bodyDict[@"displayName"] = self.displayName;
    bodyDict[@"localPath"] = self.localPath;
    bodyDict[@"fileSize"] = @(self.fileLength);
    bodyDict[@"secret"] = self.secretKey;
    bodyDict[@"remotePath"] = self.remotePath;
    bodyDict[@"fileStatus"] = @([self downloadStatusToInt:self.downloadStatus]);
    bodyDict[@"text"] = self.text ?: @"";
    ret[@"body"] = bodyDict;
    ret[@"type"] = @(4);
    return ret;
}

@end


#pragma mark - combine

@interface EMCombineMessageBody (Helper)
+ (EMCombineMessageBody *)fromJson:(NSDictionary *)aJson;
- (NSDictionary *)toJson;
@end

@implementation EMCombineMessageBody (Helper)
+ (EMCombineMessageBody *)fromJson:(NSDictionary *)aJson {
    NSString *title = aJson[@"title"];
    NSString *summary = aJson[@"summary"];
    NSString *compatibleText = aJson[@"compatibleText"];
    NSArray *msgList = aJson[@"messageList"] ?: @[];
    EMCombineMessageBody *ret = [[EMCombineMessageBody alloc] initWithTitle:title
                                                                    summary:summary
                                                             compatibleText:compatibleText
                                                              messageIdList:msgList];
    ret.remotePath = aJson[@"remotePath"];
    ret.secretKey = aJson[@"secret"];
    ret.localPath = aJson[@"localPath"];
    return ret;
}

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [[super toJson] mutableCopy];
    NSMutableDictionary *bodyDict = [NSMutableDictionary dictionary];
    bodyDict[@"remotePath"] = self.remotePath;
    bodyDict[@"secret"] = self.secretKey;
    bodyDict[@"localPath"] = self.localPath;
    bodyDict[@"title"] = self.title;
    bodyDict[@"summary"] = self.summary;
    bodyDict[@"compatibleText"] = self.compatibleText;
    bodyDict[@"messageList"] = self.messageIdList;
    ret[@"body"] = bodyDict;
    ret[@"type"] = @(8);
    return ret;
}

@end

#pragma mark - 5.x Message Helpers

@implementation EMMessageReadReceipt (Helper)

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [NSMutableDictionary dictionary];
    ret[@"msgId"] = self.messageId ?: @"";
    ret[@"convId"] = self.conversationId ?: @"";
    ret[@"isPeerReceipt"] = @(self.isPeerReceipt);
    ret[@"readCount"] = @(self.readCount);
    return ret;
}

@end

@implementation EMMessageSenderInfo (Helper)

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [NSMutableDictionary dictionary];
    ret[@"userId"] = self.userId ?: @"";
    ret[@"nickname"] = self.nickname ?: @"";
    ret[@"avatar"] = self.avatarUrl ?: @"";
    ret[@"namecard"] = self.groupNameCard ?: @"";
    ret[@"remark"] = self.remark ?: @"";
    return ret;
}

@end

@implementation EMStreamChunk (Helper)

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [NSMutableDictionary dictionary];
    ret[@"status"] = @((NSInteger)self.status);
    ret[@"isCompleted"] = @(self.isComplete);
    ret[@"sequenceNumber"] = @(0);
    ret[@"errorCode"] = @(self.errorCode);
    ret[@"finishReason"] = @(self.finishReason);
    ret[@"chunk"] = self.text ?: @"";
    ret[@"customType"] = self.customType ?: @"";
    return ret;
}

@end

@implementation EMVoiceParam (Helper)

+ (nullable EMVoiceParam *)fromJson:(nullable NSDictionary *)aJson {
    if (![aJson isKindOfClass:[NSDictionary class]]) {
        return nil;
    }
    EMVoiceParam *param = [[EMVoiceParam alloc] init];
    NSString *fmt = [aJson[@"format"] isKindOfClass:[NSString class]] ? [aJson[@"format"] lowercaseString] : @"";
    if ([fmt isEqualToString:@"pcm"]) {
        param.format = EMVoiceFormatPCM;
    } else if ([fmt isEqualToString:@"mp3"]) {
        param.format = EMVoiceFormatMP3;
    } else {
        param.format = EMVoiceFormatAMR;
    }
    if (aJson[@"sampleRate"] != nil) {
        param.sampleRate = [aJson[@"sampleRate"] integerValue];
    }
    if (aJson[@"bitsPerSample"] != nil) {
        param.bitsPerSample = [aJson[@"bitsPerSample"] integerValue];
    }
    if (aJson[@"channels"] != nil) {
        param.channels = [aJson[@"channels"] integerValue];
    }
    return param;
}

@end

@implementation EMMessageSearchOption (Helper)

+ (EMMessageSearchOption *)fromJson:(nullable NSDictionary *)aJson {
    EMMessageSearchOption *opt = [[EMMessageSearchOption alloc] init];
    if (![aJson isKindOfClass:[NSDictionary class]]) {
        return opt;
    }
    if ([aJson[@"keywordList"] isKindOfClass:[NSArray class]]) {
        opt.keywordList = aJson[@"keywordList"];
    }
    if (aJson[@"keywordMatchType"] != nil) {
        // C# KeywordListMatchType: AND = 0, OR = 1
        // iOS EMKeywordListMatchType: OR = 0, AND = 1
        int csType = [aJson[@"keywordMatchType"] intValue];
        opt.keywordMatchType = (csType == 0) ? EMKeywordListMatchTypeAND : EMKeywordListMatchTypeOR;
    }
    if ([aJson[@"convId"] isKindOfClass:[NSString class]] && [aJson[@"convId"] length] > 0) {
        opt.conversationId = aJson[@"convId"];
    }
    if ([aJson[@"msgTypes"] isKindOfClass:[NSArray class]]) {
        NSMutableArray<NSNumber *> *types = [NSMutableArray array];
        for (NSNumber *n in aJson[@"msgTypes"]) {
            [types addObject:@([EMMessageBody bodyTypeFromInt:[n intValue]])];
        }
        if (types.count > 0) {
            opt.msgTypes = types;
        }
    }
    if (aJson[@"startTime"] != nil) {
        opt.startTime = [aJson[@"startTime"] integerValue];
    }
    if (aJson[@"endTime"] != nil) {
        opt.endTime = [aJson[@"endTime"] integerValue];
    }
    if (aJson[@"searchScope"] != nil) {
        opt.searchScope = [Mode searchScopeFromInt:[aJson[@"searchScope"] intValue]];
    }
    return opt;
}

@end

@implementation EMSearchServerMessageResult (Helper)

- (NSDictionary *)toJson {
    NSMutableDictionary *ret = [NSMutableDictionary dictionary];
    ret[@"msgId"] = self.messageId ?: @"";
    ret[@"from"] = self.from ?: @"";
    ret[@"to"] = self.to ?: @"";
    ret[@"convId"] = self.conversationId ?: @"";
    ret[@"chatType"] = @([EMChatMessage chatTypeToInt:self.chatType]);
    ret[@"timestamp"] = @(self.timestamp);
    if (self.body) {
        ret[@"body"] = [self.body toJson];
    }
    ret[@"highlightTexts"] = self.highlightTexts ?: @[];
    NSDictionary *attr = [EMChatMessage extToJson:self.ext];
    if (attr) {
        ret[@"attr"] = attr;
    }
    return ret;
}

@end
