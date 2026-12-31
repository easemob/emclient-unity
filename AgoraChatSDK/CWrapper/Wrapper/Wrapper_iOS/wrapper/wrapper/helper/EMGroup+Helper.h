//
//  EMGroup+Helper.h
//  im_flutter_sdk
//
//  Created by 杜洁鹏 on 2020/9/28.
//

#import "ChatHeaders.h"
#import "EaseModeToJson.h"

NS_ASSUME_NONNULL_BEGIN

@interface EMGroup (Helper) <EaseModeToJson>
- (NSDictionary *)toJson;
+ (EMGroupPermissionType)premissionTypeFromInt:(int)type;
+ (int)premissionTypeToInt:(EMGroupPermissionType)type;
@end

@interface EMGroupConfigs (Helper) <EaseModeToJson>
+ (EMGroupConfigs *)fromJson:(nullable NSDictionary *)dict;
+ (EMGroupConfigsType)configsTypeFromMask:(int)optionsMask;
- (NSDictionary *)toJson;
@end

@interface EMGroupSharedFile (Helper) <EaseModeToJson>
- (NSDictionary *)toJson;

@end

@interface EMGroupMemberInfo (Helper) <EaseModeToJson>
- (NSDictionary *)toJson;

@end

NS_ASSUME_NONNULL_END
