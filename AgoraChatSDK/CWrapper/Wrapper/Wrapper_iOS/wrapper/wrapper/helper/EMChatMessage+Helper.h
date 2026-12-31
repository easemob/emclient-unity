//
//  EMChatMessage+Helper.h
//  Pods
//
//  Created by 杜洁鹏 on 2020/9/11.
//

#import "ChatHeaders.h"
#import "EaseModeToJson.h"

NS_ASSUME_NONNULL_BEGIN

@interface EMChatMessage (Helper) <EaseModeToJson>
+ (nullable EMChatMessage *)fromJson:(NSDictionary *)aJson;
+ (nullable NSDictionary *)extFromJson:(NSDictionary *)aJson;
+ (nullable NSDictionary *)extToJson:(nullable NSDictionary *)aExt;
- (NSDictionary *)toJson;

+ (EMChatType)chatTypeFromInt:(int)aType;
+ (int)chatTypeToInt:(EMChatType)aType;
@end

@interface EMMessageBody (Helper) <EaseModeToJson>
+ (nullable EMMessageBody *)fromJson:(NSDictionary *)aJson;
+ (EMMessageBodyType)bodyTypeFromInt:(int)aType;
+ (int)bodyTypeToInt:(EMMessageBodyType)aType;
- (NSDictionary *)toJson;
@end

@interface EMTextMessageBody (Helper)
+ (EMMessageBody *)fromJson:(NSDictionary *)aJson;
- (NSDictionary *)toJson;
@end

@interface EMMessageReadReceipt (Helper) <EaseModeToJson>
- (NSDictionary *)toJson;
@end

@interface EMMessageSenderInfo (Helper) <EaseModeToJson>
- (NSDictionary *)toJson;
@end

@interface EMStreamChunk (Helper) <EaseModeToJson>
- (NSDictionary *)toJson;
@end

@interface EMVoiceParam (Helper)
+ (nullable EMVoiceParam *)fromJson:(nullable NSDictionary *)aJson;
@end

@interface EMMessageSearchOption (Helper)
+ (EMMessageSearchOption *)fromJson:(nullable NSDictionary *)aJson;
@end

@interface EMSearchServerMessageResult (Helper) <EaseModeToJson>
- (NSDictionary *)toJson;
@end

NS_ASSUME_NONNULL_END
