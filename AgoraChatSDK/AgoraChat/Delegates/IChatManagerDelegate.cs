using System;
using System.Collections.Generic;

namespace AgoraChat
{
    /**
     * \~chinese
     * 聊天管理器回调接口。
     *
     * \~english
     * The chat manager callback interface.
     */
    public interface IChatManagerDelegate
    {
        /**
         * \~chinese
         * 收到消息回调。
         *
         * @param messages 收到的消息列表。
         *
         * \~english
         * Occurs when messages are received.
         *
         * @param messages The received message(s).
         */
        void OnMessagesReceived(List<Message> messages);

        /**
         * \~chinese
         * 收到命令消息。
         *
         * @param messages 收到的命令消息列表。
         *
         * \~english
         * Occurs when command messages are received.
         *
         * @param messages The received command message(s).
         */
        void OnCmdMessagesReceived(List<Message> messages);

        /**
         * \~chinese
         * 收到消息已读回执回调（5.x 单聊与群聊统一回调）。
         *
         * @param receipts 已读回执列表。
         *
         * \~english
         * Occurs when message read receipts are received (5.x unified for 1-to-1 and group chats).
         *
         * @param receipts The read receipt list.
         */
        void OnMessageReadReceipts(List<MessageReceipt> receipts);

        /**
         * \~chinese
         * 收到消息的送达回执回调。
         *
         * @param messages 已送达的消息列表。
         *
         * \~english
         * Occurs when delivery receipts are received for messages.
         *
         * @param messages The delivered message(s).
         */
        void OnMessagesDelivered(List<Message> messages);

        /**
         * \~chinese
         * 撤回收到消息的回调。
         *
         * @param recallMessagesInfo 被撤回的信息列表。
         *
         * \~english
         * Occurs when received messages are recalled.
         *
         * @param recallMessagesInfo The recalled information list.
         */
        void OnMessagesRecalled(List<RecallMessageInfo> recallMessagesInfo);

        /**
         * \~chinese
         * 会话列表数量变化回调。
         *
         * \~english
         * Occurs when the number of conversations changes.
         */
        void OnConversationsUpdate();

        /**
         * \~chinese
         * Reaction V1 发生变化。
         *
         * @param list 改变的 Reaction 列表。
         *
         * \~english
         * Occurs when legacy Reaction V1 changes.
         *
         * @param list The changed Reaction list.
         */
        void MessageReactionDidChange(List<MessageReactionChange> list);

        /**
         * \~chinese
         * 消息内容被修改回调。
         *
         * @param msg           修改后的消息对象。
         * @param operatorId    最后一次修改消息的用户 ID。
         * @param operationTime 最后一次修改时间戳（毫秒）。
         *
         * \~english
         * Occurs when a message is modified.
         *
         * @param msg           The modified message object.
         * @param operatorId    The user ID of the last operator.
         * @param operationTime The last modification Unix timestamp in milliseconds.
         */
        void OnMessageContentChanged(Message msg, string operatorId, long operationTime);

        /**
         * \~chinese
         * 消息置顶回调。
         *
         * @param messageId      置顶状态发生改变的消息 ID。
         * @param conversationId 消息所属的会话 ID。
         * @param isPinned       是否置顶。
         * @param operatorId     操作者的用户 ID。
         * @param operationTime  最后一次置顶操作的时间戳（毫秒）。
         *
         * \~english
         * Occurs when a message is pinned or unpinned.
         *
         * @param messageId      The message ID.
         * @param conversationId The conversation ID.
         * @param isPinned       Whether pinned.
         * @param operatorId     The operator user ID.
         * @param operationTime  The operation timestamp in milliseconds.
         */
        void OnMessagePinChanged(string messageId, string conversationId, bool isPinned, string operatorId, long operationTime);

        /**
         * \~chinese
         * 收到流式消息分片回调（5.x AI/流式消息支持）。
         *
         * @param messages 收到的流式消息列表，详见 {@link Message#StreamChunk}。
         *
         * \~english
         * Occurs when stream message chunks are received.
         *
         * @param messages The received stream message(s). See {@link Message#StreamChunk}.
         */
        void OnStreamMessagesReceived(List<Message> messages);

        /**
         * \~chinese
         * 消息 Reaction V2 发生变更回调（5.3.0 Reaction V2）。
         *
         * @param changes 发生变更的 Reaction V2 事件列表。
         *
         * \~english
         * Occurs when Reaction V2 changes on one or more messages (5.3.0).
         *
         * @param changes The list of Reaction V2 change events.
         */
        void OnReactionChangedV2(List<MessageReactionChangeV2> changes);
    }
}
