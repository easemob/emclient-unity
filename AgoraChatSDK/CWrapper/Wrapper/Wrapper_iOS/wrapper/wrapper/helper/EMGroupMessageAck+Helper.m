//
//  EMGroupMessageAck+Helper.m
//  im_flutter_sdk
//
//  Created by 杜洁鹏 on 2021/11/25.
//

#import "EMGroupMessageAck+Helper.h"
#import "EMGroup+Helper.h"

@implementation EMGroupReadReceipt (Helper)
- (NSDictionary *)toJson {
    NSMutableDictionary *data = [NSMutableDictionary dictionary];
    data[@"msgId"] = self.messageId ?: @"";
    data[@"ackId"] = self.readReceiptId ?: @"";
    data[@"from"] = self.from.userId ?: @"";
    data[@"count"] = @(self.readCount);
    data[@"timestamp"] = @(self.timestamp);
    if (self.from) {
        data[@"fromMember"] = [self.from toJson];
    }
    return data;
}
@end
