//
//  EMChatManagerWrapper.h
//  wrapper
//
//  Created by 杜洁鹏 on 2022/11/15.
//

#import <Foundation/Foundation.h>
#import "EMBaseManager.h"

NS_ASSUME_NONNULL_BEGIN

@interface EMChatManagerWrapper : EMBaseManager <EMChatManagerDelegate, EMConversationDelegate>

@end

NS_ASSUME_NONNULL_END
