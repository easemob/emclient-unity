using AgoraChat.SimpleJSON;
using System;
using System.Collections.Generic;

namespace AgoraChat
{
    public class ChatManager : BaseManager
    {
        internal List<IChatManagerDelegate> delegater;

        Object msgMapLocker;
        Dictionary<string, Message> msgMap;

        internal ChatManager(NativeListener listener) : base(listener, SDKMethod.chatManager)
        {
            listener.ChatManagerEvent += NativeEventHandle;
            delegater = new List<IChatManagerDelegate>();
            msgMapLocker = new Object();
            msgMap = new Dictionary<string, Message>();
        }

        private void AddMsgMap(string cbid, Message msg)
        {
            lock (msgMapLocker)
            {
                msgMap.Add(cbid, msg);
            }
        }

        private void UpdatedMsg(string cbid, JSONNode jsonNode)
        {
            lock (msgMapLocker)
            {
                if (msgMap.ContainsKey(cbid))
                {
                    var msg = msgMap[cbid];
                    if (jsonNode != null && jsonNode.IsObject)
                    {
                        msg.FromJsonObject(jsonNode.AsObject);
                    }
                }
            }
        }

        private void DeleteFromMsgMap(string cbid)
        {
            lock (msgMapLocker)
            {
                if (msgMap.ContainsKey(cbid))
                {
                    msgMap.Remove(cbid);
                }
            }
        }



        /**
        * \~chinese
        * 删除本地数据库中的指定会话及其历史消息。
        * 
        * 若将 `deleteMessages` 设置为 `true`，删除会话的同时也会删除该会话的本地历史消息。
        *
        * @param conversationId 会话 ID。
        * @param deleteMessages 是否同时删除本地历史消息：
        *                       - `true` ：是；
        *                       - `false` ：否。
        * @param isThread       删除会话是否是子区会话。
        *                       - `true` 是子区会话；
        *                       - `false` 不是子区会话。
        *
        * @return               会话是否成功删除：
        *                       - `true` ：是；
        *                       - `false` ：否。
        *
        * \~english
        * Deletes a conversation from the local database.
        * 
        * If you set `deleteMessages` to `true`, local historical messages will be deleted with the conversation.
        *
        * @param conversationId     The conversation ID.
        * @param deleteMessages 	Whether to delete local historical messages with the conversation.
        *                           - `true`: Yes.
        *                           - `false`: No.
        *
        * @return 					Whether the conversation is successfully deleted:
        *                           - `true`: Yes. 
        *                           - `false`: No.
        */
        public bool DeleteConversation(string conversationId, bool deleteMessages = true)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("convId", conversationId);
            jo_param.AddWithoutNull("deleteMessages", deleteMessages);
            NativeCall(SDKMethod.deleteConversation, jo_param);
            return true;
        }

        /**
         * \~chinese
         * 批量删除本地数据库中的多个会话（5.x 新增）。
         *
         * @param conversationIds  要删除的会话 ID 列表。
         * @param isDeleteMessages 是否同时删除对应的本地历史消息，默认 `true`。
         * @param callback         操作结果回调，详见 {@link CallBack}。
         *
         * \~english
         * Deletes multiple conversations from the local database (5.x).
         *
         * @param conversationIds  The list of conversation IDs to delete.
         * @param isDeleteMessages Whether to also delete local messages in those conversations. Default is `true`.
         * @param callback         The operation callback. See {@link CallBack}.
         */
        public void DeleteConversations(List<string> conversationIds, bool isDeleteMessages = true, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("convIds", JsonObject.JsonArrayFromStringList(conversationIds));
            jo_param.AddWithoutNull("isDeleteMessages", isDeleteMessages);
            NativeCall(SDKMethod.deleteConversations, jo_param, callback);
        }

        /**
	     * \~chinese
	     * 下载消息的附件。
	     * 
	     * 若附件自动下载失败，也可以调用此方法下载。
	     *
	     * @param messageId	要下载附件的消息 ID。
	     * @param callback  下载结果回调，详见 {@link CallBack}。
	     *
	     * \~english
	     * Downloads the message attachment.
	     * 
	     * You can also call this method if the attachment fails to be downloaded automatically.
	     *
	     * @param messageId The ID of the message with the attachment to be downloaded.
	     * @param callback  The download status callback. See {@link CallBack}.
	     */
        public void DownloadAttachment(string messageId, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            NativeCall(SDKMethod.downloadAttachment, jo_param, callback);
        }

        /**
	     * \~chinese
	     * 下载消息的缩略图。
		 * 
		 * 若消息缩略图自动下载失败，也可以调用该方法下载。
	     *
	     * @param messageId 要下载缩略图的消息 ID，一般图片消息和视频消息有缩略图。
	     * @param callback  下载结果回调，详见 {@link CallBack}。
	     *
	     * \~english
	     * Downloads the message thumbnail.
		 * 
	     * You can also call this method if the message thumbnail fails to be downloaded automatically.
		 * 
	     * @param messageId The ID of the message with the thumbnail to be downloaded.
	     * @param callback  The download status callback. See {@link CallBack}.
	     */
        public void DownloadThumbnail(string messageId, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            NativeCall(SDKMethod.downloadThumbnail, jo_param, callback);
        }

        /**
	     * \~chinese
	     * 根据根据消息拉取参数配置类 `FetchServerMessagesOption` 从服务器分页获取历史消息。
	     *
         * 分页获取历史消息。
	     *
	     * 异步方法。
	     *
	     * @param conversationId 		会话 ID。
	     * @param type 					会话类型，详见 {@link ConversationType}。
	     * @param cursor                查询的起始游标位置。
	     * @param pageSize              每页期望获取的消息条数。取值范围为 [1,50]。
	     * @param option                查询历史消息的参数配置接口，详见 {@link FetchServerMessagesOption}。
	     * @param callback              结果回调，返回消息列表。
	     *
	     * \~english
	     * Gets historical messages of a conversation from the server according to the parameter configuration class for pulling historical messages `FetchServerMessagesOption`.
	     *
	     * Historical messages of a conversation can be obtained with pagination.
	     *
	     * This is an asynchronous method.
	     *
	     * @param conversationId 		The conversation ID.
	     * @param type 					The conversation type. See {@link ConversationType}.
	     * @param cursor                The cursor position from which to start querying data.
	     * @param pageSize              The number of messages that you expect to get on each page. The value range is [1,50].
	     * @param option                The parameter configuration class for pulling historical messages from the server. See {@link FetchServerMessagesOption}.
	     * @param callback				The result callback. The SDK returns the list of obtained messages.
	     */
        public void FetchHistoryMessagesFromServerBy(string conversationId, ConversationType type = ConversationType.Chat, string cursor = null, int pageSize = 10, FetchServerMessagesOption option = null, ValueCallBack<CursorResult<Message>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("convId", conversationId);
            jo_param.AddWithoutNull("convType", type.ToInt());
            jo_param.AddWithoutNull("cursor", cursor ?? "");
            jo_param.AddWithoutNull("pageSize", pageSize);
            if (null != option) jo_param.AddWithoutNull("options", option.ToJsonObject());

            Process process = (_, jsonNode) =>
            {
                CursorResult<Message> cursor_msg = new CursorResult<Message>(_, (jn) =>
                {
                    return ModelHelper.CreateWithJsonObject<Message>(jn);
                });

                cursor_msg.FromJsonObject(jsonNode.AsObject);
                return cursor_msg;

            };

            NativeCall<CursorResult<Message>>(SDKMethod.fetchHistoryMessagesBy, jo_param, callback, process);
        }

        /**
	     * \~chinese
	     * 获取本地指定会话对象。
	     * 
	     * @param conversationId    会话 ID。
	     * @param type              会话类型，详见 {@link ConversationType}。
	     * @param createIfNeed      本地数据库中未找到相应会话时是否自动创建。
	     *                          - `true`：是；
	     *                          - `false`：否。
	     * @param isThread       获取会话是否是子区会话。
	     *                       - `true` 是子区会话；
	     *                       - `false` 不是子区会话。
	     * @return                  根据指定会话 ID 找到的会话对象。未找到会话会返回空值。
	     *
	     * \~english
	     * Gets the local conversation object.
	     * 
	     * The SDK wil return `null` if the conversation is not found.
	     *
	     * @param conversationId 	The conversation ID.
	     * @param type              The conversation type. See {@link ConversationType}.
	     * @param createIfNeed      Whether to automatically create a conversation if the conversation is not found. 
	     *                          - `true`: Yes.
	     *                          - `false`: No.
	     * @return 		            The conversation found. Returns `null` if the conversation is not found.
	     */
        public Conversation GetConversation(string conversationId, ConversationType type = ConversationType.Chat, bool createIfNeed = true)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("convId", conversationId);
            jo_param.AddWithoutNull("convType", type.ToInt());
            jo_param.AddWithoutNull("createIfNeed", createIfNeed);
            jo_param.AddWithoutNull("isThread", false);

            JSONNode jn = NativeGet(SDKMethod.getConversation, jo_param).GetReturnJsonNode();

            if (null == jn) return null;
            return new Conversation(jn.AsObject);
        }

        /**
	     * \~chinese
	     * 获取本地指定子区会话对象。
	     * 
	     * @param threadId			子区 ID。
	     * 
	     * @return                  根据指定会话 ID 获取子区会话对象。
	     *
	     * \~english
	     * Gets the local thread conversation object.
	     * 
	     * The SDK wil return `null` if the conversation is not found.
	     *
	     * @param threadId 			The thread ID.
	     * 
	     * @return 		            The conversation found. Returns `null` if the conversation is not found.
	     */
        public Conversation GetThreadConversation(string threadId)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("convId", threadId);
            jo_param.AddWithoutNull("convType", ConversationType.Group.ToInt());
            jo_param.AddWithoutNull("createIfNeed", true);
            jo_param.AddWithoutNull("isThread", true);

            string json = NativeGet(SDKMethod.getThreadConversation, jo_param);

            if (null == json || json.Length == 0) return null;
            return new Conversation(json);
        }

        /**
	     * \~chinese
	     * 获取未读消息数。
		 * 
	     * @return		未读消息数。
	     *
	     *
	     * \~english
	     * Gets the unread message count.
	     *
	     * @return		The count of unread messages.
	     *
	     */
        public int GetUnreadMessageCount()
        {
            string json = NativeGet(SDKMethod.getUnreadMessageCount);

            if (null == json || json.Length == 0) return 0;

            JSONObject jo = JSON.Parse(json).AsObject;
            return int.Parse(jo["ret"].Value);
        }

        /**
        * \~chinese
        * 获取数据库中的消息总数。
        *
        * @return           消息总数。
        * @param callback   成功返回消息总数，失败返回-1，详见 {@link ValueCallBack}。
        *
        * \~english
        * Gets the message count in DB.
        *
        * @return           The count of messages in DB.
        * @param callback   Returns the total number of messages on success, -1 on failure. See {@link ValueCallBack}。
        *
        */
        public void GetMessageCount(ValueCallBack<int> callback = null)
        {
            Process process = (_, jsonNode) =>
            {
                return jsonNode["ret"].IsNumber ? jsonNode["ret"].AsInt : -1;
            };

            NativeCall<int>(SDKMethod.getMessagesCount, null, callback, process);
        }

        /**
        * \~chinese
        * 将消息导入本地数据库。
        *
        * 你只能将你发送或接受的消息导入本地数据库。
        *
        * @param messages 要导入数据库的消息。
        * 
        * @return  消息是否成功导入本地数据库。
        *           - `true`: 成功；
        *           - `false`: 失败。

        *
        * \~english
        * Imports messages to the local database.
        * 
        * You can only import messages that you sent or received.
        *
        * @param messages The messages to be imported.
        * 
        * @return Whether messages are successfully imported to the local database.
        *         - `true`: Yes.
        *         - `false`: No.

        */
        public void ImportMessages(List<Message> messages, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("list", JsonObject.JsonArrayFromList(messages));
            NativeCall(SDKMethod.importMessages, jo_param, callback);
        }

        /**
	     * \~chinese
	     *  将本地数据库中的指定消息加载到内存。
	     * 
	     * @param messageId		需加载的消息的 ID。
	     * @return				加载的消息对象。
	     *
	     * \~english
	     * Loads a specified message from the local database into the memory.
	     * 
	     * @param messageId		The ID of the message to be loaded.
	     * @return				The loaded message object.
	     */
        public Message LoadMessage(string messageId)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            JSONNode jn = NativeGet(SDKMethod.getMessage, jo_param).GetReturnJsonNode();

            if (null == jn) return null;
            return new Message(jn.AsObject);
        }

        /**
		 * \~chinese
		 * 撤回已发送的消息。
		 *
		 * 异步方法。
		 *
		 * @param messageId 要撤回消息的 ID。
		 * @param ext       撤回消息时的提示信息。
		 * @param callback  撤回结果回调，详见 {@link CallBack}。
		 *
		 *
		 * \~english
		 * Recalls the message.
		 *
		 * This is an asynchronous method.
		 *
		 * @param message   The ID of the message to be recalled.
		 * @param ext       Prompt information when recalled the message.
		 * @param callback  The recall status callback. See {@link CallBack}.
		 */
        public void RecallMessage(string messageId, string ext, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            jo_param.AddWithoutNull("ext", ext);

            NativeCall(SDKMethod.recallMessage, jo_param, callback);
        }

        /**
        * \~chinese
        * 基于消息范围查询指定数量的本地消息。
        *
        * **注意**
        *
        * 若查询消息数量较大，需考虑内存消耗，每次最多可查询 200 条消息。
        *
        * @param keywords   查找关键字，字符串类型。
        * @param timestamp  查询的起始时间戳，单位为毫秒。
        * @param maxCount   查询的最大消息数。
        * @param from       消息发送方的用户 ID。若不设置该参数，SDK 搜索消息时会忽略该参数。
        * @param direction	查询方向，详见 {@link MessageSearchDirection}。
        * @param scope	    查询范围，详见 {@link MessageSearchScope}。
        * @param callback   成功返回合并消息中的消息列表，失败返回错误原因，详见 {@link ValueCallBack}。
        *
        * \~english
        * Queries local messages based on the message scope.
        *
        * **Note**
        * If you want to query a great number of messages, pay attention to the memory consumption. A maximum number of 200 messages can be retrieved each time.
        *
        * @param keywords   The keyword for query. The data format is String.
        * @param timestamp  The starting Unix timestamp for query, which is in milliseconds.
        * @param maxCount   The maximum number of messages to retrieve.
        * @param from       The user ID of the message sender. If you do not set this parameter, the SDK ignores this parameter when retrieving messages.
        * @param direction	The query direction. See {@link MessageSearchDirection}.
        * @param scope	    The query direction. See {@link MessageSearchScope}.
        * @param callback   If success, a list of original messages included in the combined message are returned; otherwise, an error is returned. See {@link ValueCallBack}.
        */
        public void SearchMsgFromDB(string keywords, long timestamp = 0, int maxCount = 20, string from = null, MessageSearchDirection direction = MessageSearchDirection.UP, MessageSearchScope scope = MessageSearchScope.CONTENT, ValueCallBack<List<Message>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("keywords", keywords);
            jo_param.AddWithoutNull("from", from ?? "");
            jo_param.AddWithoutNull("count", maxCount);
            jo_param.AddWithoutNull("timestamp", timestamp);
            jo_param.AddWithoutNull("direction", direction.ToInt());
            jo_param.AddWithoutNull("scope", scope.ToInt());

            Process process = (_, jsonNode) =>
            {
                return List.BaseModelListFromJsonArray<Message>(jsonNode);
            };

            NativeCall<List<Message>>(SDKMethod.searchChatMsgFromDBWithScope, jo_param, callback, process);
        }

        /**
		 * \~chinese
		 * 发送消息。
		 *
		 * 异步方法。
		 *
		 * 对于语音、图片等带有附件的消息，SDK 在默认情况下会自动上传附件。请参见 {@link Options#ServerTransfer}。
		 *
		 * @param message   要发送的消息对象，必填。
		 * @param callback	发送结果回调，详见 {@link CallBack}。
		 *
		 * \~english
		 * Sends a message。
		 *
		 * This is an asynchronous method.
		 *
		 * For attachment messages such as voice or image, the SDK will automatically upload the attachment by default. See {@link Options#ServerTransfer}.
		 *
		 *
		 * @param msg		 The message object to be sent. Ensure that you set this parameter. 
		 * @param callback	 The result callback. See {@link CallBack}.
		 */
        public void SendMessage(ref Message message, CallBack callback = null)
        {
            Process process = (_cbid, _json) =>
            {
                UpdatedMsg(_cbid, _json["ret"]);
                DeleteFromMsgMap(_cbid);
                return null;
            };

            callbackManager.AddCallbackAction(callback, process);

            AddMsgMap(callback.callbackId, message);

            JSONObject jo_param = message.ToJsonObject();

            JSONNode jn = CWrapperNative.NativeGet(managerName, SDKMethod.sendMessage, jo_param, callback?.callbackId ?? "").GetReturnJsonNode();

            if (null != jn)
            {
                UpdatedMsg(callback.callbackId, jn["ret"]);
            }
        }

        /**
		 * \~chinese
		 * 更新本地消息。
		 * 
		 * 该方法调用后，本地内存和数据库中的消息均更新。
		 *
		 * @param message	要更新的消息对象。
		 * @return			本地消息是否成功更新。
		 *                  - `true`：是；
		 *                  - `false`：否。
		 *
		 * \~english
		 * Updates the local message.
		 * 
		 * After this method is called, messages in both the local memory and local database will be updated.
		 *
		 * @param message	The message object to update.
		 * @return			Whether the local message is successfully updated.	 
		 *                  - `true`: Yes. 
		 *                  - `false`: No.
		 */
        public bool UpdateMessage(Message message)
        {
            JSONObject jo_param = message.ToJsonObject();

            string json = NativeGet(SDKMethod.updateChatMessage, jo_param);

            if (null == json || json.Length == 0) return false;

            JSONObject jsonObject = JSON.Parse(json).AsObject;
            return jsonObject["ret"].AsBool;
        }

        /**
         * \~chinese
         * 修改消息内容。
         *
         * 调用该方法修改消息内容后，本地和服务端的消息均会修改。
         *
         * 调用该方法只能修改单聊和群聊中的文本消息，不能修改聊天室消息。

         * @param messageId 要修改的消息的 ID。
         * @param body      内容修改后的消息体。
         * @param callback 完成的回调，详见 {@link #CallBack()}。
         *
         * \~english
         * Modifies a message.
         *
         * After this method is called to modify a message, both the local message and the message on the server are modified.
         *
         * This method can only modify a text message in one-to-one chats or group chats, but not in chat rooms.
         *
         * @param messageId The ID of the message to modify.
         * @param body      The modified message body.
         * @param callBack The result callback. See {@link #CallBack()}.
         */
        [Obsolete]
        public void ModifyMessage(string messageId, MessageBody.TextBody body, ValueCallBack<Message> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            jo_param.AddWithoutNull("body", body.ToJsonObject());

            Process process = (_, jsonNode) =>
            {
                return ModelHelper.CreateWithJsonObject<Message>(jsonNode);
            };

            NativeCall<Message>(SDKMethod.modifyMessage, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 修改本地以及服务端消息。
         *
         * - 文本/自定义消息：支持修改消息内容（body）和扩展 `ext`。
         * - 文件/视频/音频/图片/位置/合并转发消息：只支持修改消息扩展 `ext`。
         * - 命令消息：不支持修改。
         *
         * 该方法会同时更新服务器和本地的消息，消息 ID 不会更新。
         *
         * @param messageId       要修改的消息 ID。
         * @param body            修改后的消息 body。只有文本消息和自定义消息支持，传 null 表示不修改。
         * @param attributes      修改后的消息扩展信息，将会覆盖之前的扩展信息，传 null 表示不修改。
         * @param callback        该方法完成调用的回调。如果该方法调用失败，会包含调用失败的原因。
         * 如果body和attributes都为null，会返回参数错误。
         *
         * \~english
         * Modifies a message both in the local storage and server.
         *
         * - Text and custom message: Both the message body `body` and extension information `ext` can be modified.
         * - Image/voice/video/file/combined message: Only the message extension field `ext` can be modified.
         * - Command message: This type of message cannot be modified.
         *
         * Note that the message ID cannot be changed.
         *
         * @param messageId       The ID of the message for modification.
         * @param body            The modified message body. You can only modify the body of a text message and a custom message. The value `null` indicates that the message body remains unchanged.
         * @param attributes      The modified message extension information. The new extension information will overwrite the previous. The value `null` indicates that the message extension information remains unchanged.
         * @param callback        The completion block, which contains the error message if the method fails.
         * If both body and attributes are null, the parameter error will be returned.
         */
        public void ModifyMessage(string messageId, IMessageBody body = null, Dictionary<string, AttributeValue> attributes = null, ValueCallBack<Message> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            if (body != null)
            {
                jo_param.AddWithoutNull("body", body.ToJsonObject());
            }
            jo_param.AddWithoutNull("attributes", JsonObject.JsonObjectFromAttributes(attributes));

            Process process = (_, jsonNode) =>
            {
                return ModelHelper.CreateWithJsonObject<Message>(jsonNode);
            };

            NativeCall<Message>(SDKMethod.modifyMessageWithExt, jo_param, callback, process);
        }

        /**
		 * \~chinese
		 * 将指定 Unix 时间戳之前收发的消息从本地内存和数据库中移除。
		 *
		 * @param timeStamp	移除的 Unix 时间戳，单位为毫秒。
		 * @param callback	移除结果回调，详见 {@link CallBack}。
		 *
		 * \~english
		 * Removes messages that are sent and received before the Unix timestamp from the local memory and database.
		 *
		 * @param timeStamp	The starting Unix timestamp for removal.
		 * @param callback	The removal result callback. See {@link CallBack}.
		 */

        public void RemoveMessagesBeforeTimestamp(long timeStamp, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("timestamp", timeStamp);
            NativeCall(SDKMethod.deleteMessagesBeforeTimestamp, jo_param, callback);
        }

        /**
		 * \~chinese
		 * 删除服务端的指定会话及其历史消息。
		 * 
		 * 异步方法。
		 *
		 * @param conversationId 			会话 ID。
		 * @param conversationType          会话类型，详见 {@link ConversationType}。
		 * @param isDeleteServerMessages	是否删除会话时同时删除相应的历史消息。
		 *                                  - `true`：是。
		 *                                  - `false` 是。
		 * @param callback					会话删除成功与否的回调，详见 {@link CallBack}。
		 *
		 * \~english
		 * Deletes the specified conversation and its historical messages from the server.
		 * 
		 * This is an asynchronous method.
		 *
		 * @param conversationId 			The conversation ID.
		 * @param conversationType          The conversation type. See {@link ConversationType}.
		 * @param isDeleteServerMessages 	Whether to delete the historical messages with the conversation.
		 *                                  - `true`: Yes.
		 *                                  - `false`: No.
		 * @param callback					Callback for whether the conversation is deleted. See {@link CallBack}.
		 */
        public void DeleteConversationFromServer(string conversationId, ConversationType conversationType, bool isDeleteServerMessages, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("convId", conversationId);
            jo_param.AddWithoutNull("convType", conversationType.ToInt());
            jo_param.AddWithoutNull("isDeleteServerMessages", isDeleteServerMessages);

            NativeCall(SDKMethod.deleteRemoteConversation, jo_param, callback);
        }

        /**
         * 获取翻译服务支持的语言。
         *
         * @param callBack 完成的回调，详见 {@link #ValueCallBack()}。
         *
         * \~english
         * Gets all languages supported by the translation service.
         *
         * @param callBack The result callback. See {@link #ValueCallBack()}.
         */
        public void FetchSupportLanguages(ValueCallBack<List<SupportLanguage>> callback = null)
        {

            Process process = (_, jsonNode) =>
            {
                return List.BaseModelListFromJsonArray<SupportLanguage>(jsonNode);
            };

            NativeCall<List<SupportLanguage>>(SDKMethod.fetchSupportedLanguages, null, callback, process);
        }

        /**
         * \~chinese
         * 翻译消息。
         * @param message 消息对象。
         * @param languages 要翻译的目标语言 code 列表。
         * @param callback 完成的回调，详见 {@link #CallBack()}。
         *
         * \~english
         * Translates a message.
         * @param message The message object.
         * @param languages The code list of the target languages.
         * @param callBack The result callback. See {@link #CallBack()}.
         */
        public void TranslateMessage(Message message, List<string> targetLanguages, ValueCallBack<Message> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("message", message.ToJsonObject());
            jo_param.AddWithoutNull("languages", JsonObject.JsonArrayFromStringList(targetLanguages));

            Process process = (_, jsonNode) =>
            {
                return ModelHelper.CreateWithJsonObject<Message>(jsonNode);
            };

            NativeCall<Message>(SDKMethod.translateMessage, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 从服务器分页获取群组消息回执详情。
         *
         * 发送群组消息回执，详见 {@link #SendReadAckForGroupMessage}。
         *
         * 异步方法。
         *
         * @param messageId		消息 ID。
		 * @param groupId		群组 ID。
         * @param pageSize		每页获取群消息已读回执的条数。取值范围[1,50]。
         * @param startAckId    已读回执的 ID，如果为空，从最新的回执向前开始获取。
         * @param callBack      结果回调，成功执行 {@link ValueCallBack#onSuccess(Object)}，失败执行 {@link ValueCallBack#onError(int, String)}。
         *
         * \~english
         * Uses the pagination to get read receipts for a group message from the server.
         *
         * To send a read receipt for a group message, you can call {@link #SendReadAckForGroupMessage}.
         *
         * This is an asynchronous method.
         *
         * @param msgId			The message ID.
		 * @param groupId		The group ID。
         * @param pageSize		The number of read receipts for the group message that you expect to get on each page. The value range is [1,50].
         * @param startAckId    The starting read receipt ID for query. After this parameter is set, the SDK retrieves read receipts, from the specified one, in the reverse chronological order of when the server receives them.
         *                      If you set this parameter as null, the SDK will retrieve from the latest read receipt.
         * @param callBack		The result callback. If the call succeeds, the SDK executes {@link ValueCallBack#onSuccess(Object)};
         *                      if the call fails, the SDK executes {@link ValueCallBack#onError(int, String)}.
         */
        public void FetchGroupMessageReadReceipts(string messageId, string groupId, int pageSize = 20, string startAckId = null, ValueCallBack<CursorResult<GroupReadAck>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            jo_param.AddWithoutNull("pageSize", pageSize);
            jo_param.AddWithoutNull("groupId", groupId);
            jo_param.AddWithoutNull("ackId", startAckId ?? "");


            Process process = (_, jsonNode) =>
            {
                CursorResult<GroupReadAck> cursor_msg = new CursorResult<GroupReadAck>(_, (jn) =>
                {
                    return ModelHelper.CreateWithJsonObject<GroupReadAck>(jn);
                });

                cursor_msg.FromJsonObject(jsonNode.AsObject);
                return cursor_msg;
            };
            NativeCall<CursorResult<GroupReadAck>>(SDKMethod.fetchGroupMessageReadReceipts, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 添加 Reaction。
         *
         * 异步方法。
         *
         * @param messageId 消息 ID。
         * @param reaction  消息 Reaction。
         * @param callback  处理结果回调，详见 {@link CallBack}。
         *
         * \~english
         * Adds a Reaction.
         *
         * This is an asynchronous method.
         *
         * @param messageId The message ID.
         * @param reaction  The message Reaction.
         * @param callback  The result callback which contains the error information if the method fails.
         */
        [Obsolete("Use AddReactionV2 instead.")]
        public void AddReaction(string messageId, string reaction, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            jo_param.AddWithoutNull("reaction", reaction);

            NativeCall(SDKMethod.addReaction, jo_param, callback);
        }

        /**
         * \~chinese
         * 删除 Reaction。
         *
         * 异步方法。
         *
         * @param messageId 消息 ID。
         * @param reaction  消息 Reaction。
         * @param callback  处理结果回调，详见 {@link CallBack}。
         *
         * \~english
         * Deletes a Reaction.
         *
         * This is an asynchronous method.
         *
         * @param messageId The message ID.
         * @param reaction  The Reaction content.
         * @param callback  The result callback which contains the error information if the method fails.
         */

        [Obsolete("Use RemoveReactionV2 instead.")]
        public void RemoveReaction(string messageId, string reaction, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            jo_param.AddWithoutNull("reaction", reaction);

            NativeCall(SDKMethod.removeReaction, jo_param, callback);
        }

        /**
        * \~chinese
        * 获取 Reaction 列表。
        *
        * 异步方法。
        *
        * @param messageIdList 消息 ID。
        * @param chatType      会话类型，仅支持单聊（ {@link ConversationType.Chat} ）和群聊（{@link ConversationType.Group}）。
        * @param groupId       群组 ID，该参数只在群聊生效。
        * @param callback      处理结果回调，包含消息 ID 对应的 Reaction 列表（EMMessageReaction 的用户列表为概要数据，只包含前三个用户信息）。
        *
        * \~english
        * Gets the list of Reactions.
        *
        * This is an asynchronous method.
        *
        * @param messageIdList  The message ID.
        * @param chatType       The chat type. Only one-to-one chat ({@link ConversationType.Chat} and group chat ({@link ConversationType.Group}) are allowed.
        * @param groupId        The group ID, which is valid only when the chat type is group chat.
        * @param callback       The result callback, which contains the Reaction list under the specified message ID（The user list of EMMessageReaction is the summary data, which only contains the information of the first three users）.
        */
        [Obsolete("Use FetchReactionListV2 instead.")]
        public void GetReactionList(List<string> messageIdList, MessageType chatType, string groupId, ValueCallBack<Dictionary<string, List<MessageReaction>>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgIds", JsonObject.JsonArrayFromStringList(messageIdList));
            jo_param.AddWithoutNull("groupId", groupId);
            //TODO: need to check
            jo_param.AddWithoutNull("type", chatType == MessageType.Group ? "groupchat" : "chat");
            Process process = (_, jsonNode) =>
            {
                return Dictionary.ListBaseModelDictionaryFromJsonObject<MessageReaction>(jsonNode);
            };

            NativeCall<Dictionary<string, List<MessageReaction>>>(SDKMethod.fetchReactionList, jo_param, callback, process);
        }

        /**
        * \~chinese
        * 通过关键词从本地数据库中获取消息，返回会话 ID 及消息 ID 数组。
        * SDK 返回的消息按时间顺序排列。
        *
        * 异步方法。
        *
        * @param keywords      搜索关键词，设为 `null` 表示忽略该参数。
        * @param timestamp     搜索开始的 Unix 时间戳。单位为毫秒。如果该参数设置的时间戳为负数，则从最新消息向前获取。
        * @param from          消息发送方。设为 `null` 表示忽略该参数。
        * @param direction     消息搜索方向，详见 {@link MessageSearchDirection}。
        *                      - `UP`：按消息时间戳的逆序获取。
        *                      - `DOWN`：按消息时间戳的顺序获取。
        * @param scope         消息搜索范围，详见 {@link MessageSearchScope}。
        * @param callback      处理结果回调，包含会话 ID 及对应的消息 ID 列表。
        *
        * \~english
        * Loads messages with the specified keyword from the local database, returning a dictionary containing conversation IDs and message ID arrays.
        * The SDK returns messages in chronological order.
        *
        * This is an asynchronous method.
        *
        * @param keywords      The keyword for message search. If you set this parameter as `null`, the SDK ignores this parameter when retrieving messages.
        * @param timestamp     The Unix timestamp threshold for message search. The unit is millisecond. If you set this parameter as a negative value, the SDK loads messages from the latest one.
        * @param from          The sender of the message. If you set this parameter as `null`, the SDK ignores this parameter when retrieving messages.
        * @param direction     The message search direction. See {@link MessageSearchDirection}.
        *                      - `UP`: The SDK retrieves messages in the descending order of the timestamp included in them.
        *                      - `DOWN`：The SDK retrieves messages in the ascending order of the timestamp included in them.
        * @param scope         The message search scope. See {@link MessageSearchScope}.
        * @param callback      The result callback, which contains the conversation IDs and corresponding message ID lists.
        */
        public void LoadConversationMessagesWithKeyword(string keywords, long timestamp = -1, string from = null, MessageSearchDirection direction = MessageSearchDirection.UP, MessageSearchScope scope = MessageSearchScope.CONTENT, ValueCallBack<Dictionary<string, List<string>>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("keywords", keywords);
            jo_param.AddWithoutNull("timestamp", timestamp);
            jo_param.AddWithoutNull("from", from);
            jo_param.AddWithoutNull("direction", direction == MessageSearchDirection.UP ? 0 : 1);
            jo_param.AddWithoutNull("scope", (int)scope);

            Process process = (_, jsonNode) =>
            {
                return Dictionary.StringListDictionaryFromJsonObject(jsonNode);
            };

            NativeCall<Dictionary<string, List<string>>>(SDKMethod.loadConversationMessagesWithKeyword, jo_param, callback, process);
        }

        /**
        * \~chinese
        * 获取 Reaction 详细信息。
        *
        * 异步方法。
        *
        * @param messageId   消息 ID。
        * @param reaction    消息 Reaction。
        * @param cursor      查询 cursor。
        * @param pageSize    每页获取的 Reaction 条数。
        * @param callback    处理结果回调，包含 cursor 和 MessageReaction 列表（仅使用该列表第一个数据即可）。
        *
        * \~english
        * Gets the Reaction details.
        *
        * This is an asynchronous method. 
        *
        * @param messageId    The message ID.
        * @param reaction     The Reaction content.
        * @param cursor       The query cursor.
        * @param pageSize     The number of Reactions you expect to get on each page.
        * @param callback     The result callback, which contains the reaction list obtained from the server and the cursor for the next query. Returns null if all the data is fetched.
        */
        [Obsolete("Use FetchReactionDetailV2 instead.")]
        public void GetReactionDetail(string messageId, string reaction, string cursor = null, int pageSize = 20, ValueCallBack<CursorResult<MessageReaction>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            jo_param.AddWithoutNull("reaction", reaction);
            jo_param.AddWithoutNull("cursor", cursor ?? "");
            jo_param.AddWithoutNull("pageSize", pageSize);


            Process process = (_, jsonNode) =>
            {
                CursorResult<MessageReaction> cursor_msg = new CursorResult<MessageReaction>(_, (jn) =>
                {
                    return ModelHelper.CreateWithJsonObject<MessageReaction>(jn);
                });

                cursor_msg.FromJsonObject(jsonNode.AsObject);
                return cursor_msg;
            };

            NativeCall<CursorResult<MessageReaction>>(SDKMethod.fetchReactionDetail, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 从会话中删除消息（包括本地存储和服务器存储）。
         *
         * 异步方法。
         *
         * @param conversationId    会话 ID。
         * @param conversationType  会话类型，详见 {@link ConversationType}。
         * @param messageIdList     要移除的消息的 ID 列表。
         * @param callback          处理结果回调，详见 {@link CallBack}。
         *
         * \~english
         * Removes messages in a conversation (from both local storage and the server).
         *
         * This is an asynchronous method.
         *
         * @param conversationId     The conversation ID.
         * @param conversationType   The conversation type. See {@link ConversationType}.
         * @param messageIdList      The list of IDs of messages to be removed.
         * @param callback           Callback for the operation. See {@link CallBack}.
         */

        public void RemoveMessagesFromServer(string conversationId, ConversationType conversationType, List<string> messageIdList, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("convId", conversationId);
            jo_param.AddWithoutNull("convType", conversationType.ToInt());
            jo_param.AddWithoutNull("msgIds", JsonObject.JsonArrayFromStringList(messageIdList));

            NativeCall(SDKMethod.removeMessagesFromServerWithMsgIds, jo_param, callback);
        }

        /**
         * \~chinese
         * 从会话中删除消息（包括本地存储和服务器存储）。
         *
         * 异步方法。
         *
         * @param conversationId    会话 ID。
         * @param conversationType  会话类型，详见 {@link ConversationType}。
         * @param timeStamp	        指定的时间戳, 单位为毫秒。该时间戳之前的消息会被删除。
         * @param callback          处理结果回调，详见 {@link CallBack}。
         *
         * \~english
         * Removes messages in a conversation (from both local storage and the server).
         *
         * This is an asynchronous method.
         *
         * @param conversationId     The conversation ID.
         * @param conversationType   The conversation type. See {@link ConversationType}.
         * @param timeStamp          The specified Unix timestamp in milliseconds. Messages with a timestamp before the specified one will be removed from the conversation.
         * @param callback           Callback for the operation. See {@link CallBack}.
         */

        public void RemoveMessagesFromServer(string conversationId, ConversationType conversationType, long timeStamp, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("convId", conversationId);
            jo_param.AddWithoutNull("convType", conversationType.ToInt());
            jo_param.AddWithoutNull("timestamp", timeStamp);

            NativeCall(SDKMethod.removeMessagesFromServerWithTs, jo_param, callback);
        }

        /**
         * \~chinese
         * 设置会话是否置顶。
         *
         * 异步方法。
         *
         * @param conversationId    会话 ID。
         * @param isPinned          是否将会话设置为置顶。
         * @param callback          处理结果回调，详见 {@link CallBack}。
         *
         * \~english
         * Sets whether to pin a conversation.
         *
         * This is an asynchronous method.
         *
         * @param conversationId     The conversation ID.
         * @param isPinned           Whether to pin the conversation:
         *                           - `true`: Yes.
         *                           - `false`: No.
         * @param callback           Callback for the operation. See {@link CallBack}.
         */

        public void PinConversation(string conversationId, bool isPinned, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("convId", conversationId);
            jo_param.AddWithoutNull("isPinned", isPinned);

            NativeCall(SDKMethod.pinConversation, jo_param, callback);
        }

        /**
         * \~chinese
         * 获取并解析合并消息。
         *
         * @param msg               需要获取和解析的合并消息。
         * @param callback          成功返回合并消息中的消息列表，失败返回错误原因，详见 {@link ValueCallBack}。
         *
         * \~english
         * Gets and parses the combined message.
         *
         * @param msg               The combined message to get and parse.
         * @param callback          If success, a list of original messages included in the combined message are returned; otherwise, an error is returned. See {@link ValueCallBack}.
         */
        public void FetchCombineMessageDetail(Message msg, ValueCallBack<List<Message>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msg", msg.ToJsonObject());

            Process process = (_, jsonNode) =>
            {
                return List.BaseModelListFromJsonArray<Message>(jsonNode);
            };

            NativeCall<List<Message>>(SDKMethod.downloadCombineMessages, jo_param, callback, process);
        }

        /**
        * \~chinese
        * 标记会话或移除会话标记。
        *
        * 异步方法。
        * 
        * 调用该方法会同时为本地和服务器端的会话添加标记。
        *
        * @param conversationIds   会话 ID 列表。
        * @param isMarked          添加或者移除标记：
        *                          - `true`：添加；
        *                          - `false`：移除。
        * @param mark              添加或移除的会话标记。
        * @param callback          处理结果回调，详见 {@link CallBack}。
        *
        * \~english
        * Marks or unmarks conversations.
        *
        * This is an asynchronous method.
        *
        * This method marks conversations both locally and on the server.
        *
        * @param conversationIds    The list of conversation IDs.
        * @param isMarked           Whether to add or remove the mark for the conversations.
        *                           - `true`: add. 
        *                           - `false`: remove.
        * @param mark               The conversation mark to add or remove.
        * @param callback           Callback for the operation. See {@link CallBack}.
        */
        public void MarkConversations(List<string> conversationIds, bool isMarked, MarkType mark, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("convIds", JsonObject.JsonArrayFromStringList(conversationIds));
            jo_param.AddWithoutNull("isMarked", isMarked);
            jo_param.AddWithoutNull("mark", (int)mark);

            NativeCall(SDKMethod.markConversations, jo_param, callback);
        }

        /**
        * \~chinese
        * 清空所有会话及其消息。
        *
        * 异步方法。
        *
        * @param clearServerData   是否删除服务端所有会话及其消息： 
        *                       - `true`：是。服务端的所有会话及其消息会被清除，当前用户无法再从服务端拉取消息和会话，其他用户不受影响。
        *                       - （默认）`false`：否。只清除本地所有会话及其消息，服务端的会话及其消息仍保留。
        * @param callback          处理结果回调，详见 {@link CallBack}。
        *
        * \~english
        * Clears all conversations and all messages in them.
        *
        * This is an asynchronous method.
        *
        * @param clearServerData   Whether to clear all conversations and all messages in them on the server. 
        *   - `true`：Yes. All conversations and all messages in them will be cleared on the server side. 
            The current user cannot retrieve messages and conversations from the server, while this has no impact on other users.
        *  - (Default) `false`：No. All local conversations and all messages in them will be cleared, while those on the server remain.
        * @param callback           Callback for the operation. See {@link CallBack}.
        */
        public void DeleteAllMessagesAndConversations(bool clearServerData, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("clearServerData", clearServerData);

            NativeCall(SDKMethod.deleteAllMessagesAndConversations, jo_param, callback);
        }

        /**
        * \~chinese
        * 消息置顶或取消置顶。
        *
        * 异步方法。
        *
        * @param messageId         置顶或取消置顶的消息 ID。
        * @param isPinned          是否置顶消息：
        * - `true`: 置顶；
        * - `false`：取消置顶。
        * @param callback          处理结果回调，详见 {@link CallBack}。
        *
        * \~english
        * Pins or unpins a message.
        *
        * This is an asynchronous method.
        *
        * @param messageId          The message ID to be pinned or unpinned.
        * @param isPinned           Whether to pin the message:
        *   - `true`: pin.
        *   - `false`: unpin.
        * @param callback           Callback for the operation. See {@link CallBack}.
        */
        public void PinMessage(string messageId, bool isPinned, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            jo_param.AddWithoutNull("isPinned", isPinned);

            NativeCall(SDKMethod.pinMessage, jo_param, callback);
        }

        /**
         * \~chinese
         * 从服务端获取指定会话的置顶消息列表。
         *
         * @param conversationId    会话 ID。
         * @param callback          成功返回合并消息中的消息列表，失败返回错误原因，详见 {@link ValueCallBack}。
         *
         * \~english
         * Gets the list of pinned messages in the conversation from the server.
         *
         * @param msg               The conversation ID.
         * @param callback          If success, the list of pined messages in the conversation are returned; otherwise, an error is returned. See {@link ValueCallBack}.
         */
        public void GetPinnedMessagesFromServer(string conversationId, ValueCallBack<List<Message>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("convId", conversationId);

            Process process = (_, jsonNode) =>
            {
                return List.BaseModelListFromJsonArray<Message>(jsonNode);
            };

            NativeCall<List<Message>>(SDKMethod.getPinnedMessagesFromServer, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 从 SDK 本地数据库获取指定 ID 的消息，一次最多获取 20 条消息，返回的消息按照时间倒序排列。
         *
         * @param messageIdList     消息 ID 列表。
         * @param conversationId    消息 ID 所在的会话 ID。
         * @param callback          成功返回消息列表，失败返回错误原因，详见 {@link ValueCallBack}。
         *
         * \~english
         * Gets messages with the specified IDs from the local database. A maximum of 20 messages can be retrieved at a time, and the returned messages are sorted in reverse chronological order.
         *
         * @param messageIdList     The message ID list.
         * @param conversationId    The conversation ID which messages in.
         * @param callback          If success, the list of messages are returned; otherwise, an error is returned. See {@link ValueCallBack}.
         */
        public void LoadMessages(List<string> messageIdList, string conversationId, ValueCallBack<List<Message>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgIds", JsonObject.JsonArrayFromStringList(messageIdList));
            jo_param.AddWithoutNull("convId", conversationId);

            Process process = (_, jsonNode) =>
            {
                return List.BaseModelListFromJsonArray<Message>(jsonNode);
            };

            NativeCall<List<Message>>(SDKMethod.loadMessages, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 批量发送消息已读回执（5.x 统一已读回执接口，支持单聊与群聊）。
         *
         * @param messageIds 需要发送已读回执的消息 ID 列表。
         * @param callback   操作结果回调，详见 {@link CallBack}。
         *
         * \~english
         * Sends read receipts for multiple messages (5.x unified API for 1-to-1 and group chats).
         *
         * @param messageIds The list of message IDs.
         * @param callback   The operation callback. See {@link CallBack}.
         */
        public void SendMessageReadReceipts(List<string> messageIds, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgIds", JsonObject.JsonArrayFromStringList(messageIds));
            NativeCall(SDKMethod.sendMessageReadReceipts, jo_param, callback);
        }

        /**
         * \~chinese
         * 清零指定会话的未读消息数（5.x 服务端与本地同步清零）。
         *
         * @param conversationId 会话 ID。
         * @param callback       操作结果回调，详见 {@link CallBack}。
         *
         * \~english
         * Clears the unread message count of a conversation (synced with server in 5.x).
         *
         * @param conversationId The conversation ID.
         * @param callback       The operation callback. See {@link CallBack}.
         */
        public void ClearConversationUnreadMessageCount(string conversationId, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("convId", conversationId);
            NativeCall(SDKMethod.clearConversationUnreadMessageCount, jo_param, callback);
        }

        /**
         * \~chinese
         * 清零所有会话的未读消息数（5.x 服务端与本地同步清零）。
         *
         * @param callback 操作结果回调，详见 {@link CallBack}。
         *
         * \~english
         * Clears the unread message count of all conversations (synced with server in 5.x).
         *
         * @param callback The operation callback. See {@link CallBack}.
         */
        public void ClearAllConversationUnreadMessageCount(CallBack callback = null)
        {
            NativeCall(SDKMethod.clearAllConversationUnreadMessageCount, null, callback);
        }

        /**
         * \~chinese
         * 批量拉取群组消息的已读回执计数。
         *
         * @param messageIds 消息 ID 列表。
         * @param callback   操作结果回调，成功返回 {@link MessageReceipt} 列表。
         *
         * \~english
         * Fetches read receipt counts for group messages.
         *
         * @param messageIds The list of message IDs.
         * @param callback   The operation callback returning a list of {@link MessageReceipt}.
         */
        public void GetGroupMessageReadReceipts(List<string> messageIds, ValueCallBack<List<MessageReceipt>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgIds", JsonObject.JsonArrayFromStringList(messageIds));

            Process process = (_, jsonNode) =>
            {
                return List.BaseModelListFromJsonArray<MessageReceipt>(jsonNode);
            };

            NativeCall<List<MessageReceipt>>(SDKMethod.getGroupMessageReadReceipts, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 按附件类型下载消息附件（支持原图/大图/缩略图）。
         *
         * @param messageId    消息 ID。
         * @param downloadType 下载类型，详见 {@link AttachmentDownloadType}。
         * @param callback     下载进度与结果回调，详见 {@link CallBack}。
         *
         * \~english
         * Downloads a message attachment by download type (Original / Big / Thumbnail).
         *
         * @param messageId    The message ID.
         * @param downloadType The attachment download type. See {@link AttachmentDownloadType}.
         * @param callback     The progress and result callback. See {@link CallBack}.
         */
        public void DownloadMessageAttachment(string messageId, AttachmentDownloadType downloadType = AttachmentDownloadType.Original, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            jo_param.AddWithoutNull("downloadType", (int)downloadType);
            NativeCall(SDKMethod.downloadMessageAttachment, jo_param, callback);
        }

        /**
         * \~chinese
         * 从本地数据库分页游标拉取会话列表。
         *
         * @param cursor   起始游标，首次传空字符串或 `null`。
         * @param count    每页期望返回的会话数量，默认 20。
         * @param callback 操作结果回调，成功返回 {@link CursorResult<Conversation>}。
         *
         * \~english
         * Fetches conversations from the local database with cursor pagination.
         *
         * @param cursor   The starting cursor (empty string or `null` for the first page).
         * @param count    The number of conversations per page. Default is 20.
         * @param callback The operation callback returning {@link CursorResult<Conversation>}.
         */
        public void GetConversationsFromDB(string cursor = "", int count = 20, ValueCallBack<CursorResult<Conversation>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("cursor", cursor ?? "");
            jo_param.AddWithoutNull("count", count);

            Process process = (_, jsonNode) =>
            {
                CursorResult<Conversation> cursor_conv = new CursorResult<Conversation>(_, (jn) =>
                {
                    return ModelHelper.CreateWithJsonObject<Conversation>(jn);
                });
                cursor_conv.FromJsonObject(jsonNode.AsObject);
                return cursor_conv;
            };

            NativeCall<CursorResult<Conversation>>(SDKMethod.getConversationsFromDB, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 将语音消息转为文本。
         *
         * @param messageId 语音消息 ID。
         * @param callback  操作结果回调，成功返回识别后的文本字符串。
         *
         * \~english
         * Converts a voice message to text.
         *
         * @param messageId The voice message ID.
         * @param callback  The operation callback returning the transcribed text.
         */
        public void VoiceMessageToText(string messageId, ValueCallBack<string> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);

            Process process = (_, jsonNode) =>
            {
                return jsonNode["ret"].IsString ? jsonNode["ret"].Value : "";
            };

            NativeCall<string>(SDKMethod.voiceMessageToText, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 将本地语音文件转为文本。
         *
         * @param filePath    本地语音文件路径。
         * @param audioParams 可选的音频格式参数，详见 {@link AudioParams}。
         * @param callback    操作结果回调，成功返回识别后的文本字符串。
         *
         * \~english
         * Converts a local audio file to text.
         *
         * @param filePath    The local audio file path.
         * @param audioParams Optional audio format parameters. See {@link AudioParams}.
         * @param callback    The operation callback returning the transcribed text.
         */
        public void VoiceFileToText(string filePath, AudioParams audioParams = null, ValueCallBack<string> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("filePath", filePath ?? "");
            if (audioParams != null)
            {
                jo_param.AddWithoutNull("audioParams", audioParams.ToJsonObject());
            }

            Process process = (_, jsonNode) =>
            {
                return jsonNode["ret"].IsString ? jsonNode["ret"].Value : "";
            };

            NativeCall<string>(SDKMethod.voiceFileToText, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 在服务端按条件分页搜索历史消息。
         *
         * @param option   搜索条件配置，详见 {@link MessageSearchOption}。
         * @param pageSize 每页条数，默认 20。
         * @param pageNum  页码（从 1 开始）。
         * @param callback 操作结果回调，成功返回 {@link PageResult<SearchServerMessageResult>}。
         *
         * \~english
         * Searches messages on the server with pagination.
         *
         * @param option   Search options. See {@link MessageSearchOption}.
         * @param pageSize Page size. Default is 20.
         * @param pageNum  Page number starting from 1.
         * @param callback The operation callback returning {@link PageResult<SearchServerMessageResult>}.
         */
        public void SearchServerMessages(MessageSearchOption option, int pageSize = 20, int pageNum = 1, ValueCallBack<PageResult<SearchServerMessageResult>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            if (option != null)
            {
                jo_param.AddWithoutNull("option", option.ToJsonObject());
            }
            jo_param.AddWithoutNull("pageSize", pageSize);
            jo_param.AddWithoutNull("pageNum", pageNum);

            Process process = (_, jsonNode) =>
            {
                PageResult<SearchServerMessageResult> pageResult = new PageResult<SearchServerMessageResult>(_, (jn) =>
                {
                    return ModelHelper.CreateWithJsonObject<SearchServerMessageResult>(jn);
                });
                pageResult.FromJsonObject(jsonNode.AsObject);
                return pageResult;
            };

            NativeCall<PageResult<SearchServerMessageResult>>(SDKMethod.searchServerMessages, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 清理内存中的会话缓存（不影响本地数据库）。
         *
         * \~english
         * Releases the in-memory conversations cache (does not delete local database records).
         */
        public void CleanConversationsMemoryCache()
        {
            NativeCall(SDKMethod.cleanConversationsMemoryCache);
        }

        /**
         * \~chinese
         * 添加 Reaction V2（5.3.0）。
         *
         * @param messageId 消息 ID。
         * @param input     Reaction V2 输入参数（支持 score 和 ext）。
         * @param option    可选配置（如是否唯一约束、离线推送）。
         * @param callback  操作结果回调，详见 {@link CallBack}。
         *
         * \~english
         * Adds a Reaction V2 to a message (5.3.0).
         *
         * @param messageId The message ID.
         * @param input     Reaction V2 input (supports score and ext).
         * @param option    Optional settings (enforceUnique, offlinePush).
         * @param callback  The operation callback. See {@link CallBack}.
         */
        public void AddReactionV2(string messageId, ReactionInputV2 input, AddReactionOptionV2 option = null, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            if (input != null) jo_param.AddWithoutNull("input", input.ToJsonObject());
            if (option != null) jo_param.AddWithoutNull("option", option.ToJsonObject());
            NativeCall(SDKMethod.addReactionV2, jo_param, callback);
        }

        /**
         * \~chinese
         * 更新当前用户在消息上的 Reaction V2（5.3.0）。
         *
         * @param messageId 消息 ID。
         * @param update    要更新的 Reaction V2 字段。
         * @param callback  操作结果回调，成功返回更新后的 {@link MessageReactionDetailV2}。
         *
         * \~english
         * Updates the current user's Reaction V2 on a message (5.3.0).
         *
         * @param messageId The message ID.
         * @param update    The fields to update.
         * @param callback  The operation callback returning {@link MessageReactionDetailV2}.
         */
        public void UpdateReactionV2(string messageId, ReactionUpdateV2 update, ValueCallBack<MessageReactionDetailV2> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            if (update != null) jo_param.AddWithoutNull("update", update.ToJsonObject());

            Process process = (_, jsonNode) =>
            {
                return ModelHelper.CreateWithJsonObject<MessageReactionDetailV2>(jsonNode);
            };

            NativeCall<MessageReactionDetailV2>(SDKMethod.updateReactionV2, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 移除当前用户在消息上的 Reaction V2（5.3.0）。
         *
         * @param messageId 消息 ID。
         * @param reaction  Reaction 标识。
         * @param callback  操作结果回调，成功返回被移除的 {@link MessageReactionDetailV2}。
         *
         * \~english
         * Removes the current user's Reaction V2 from a message (5.3.0).
         *
         * @param messageId The message ID.
         * @param reaction  The reaction key.
         * @param callback  The operation callback returning {@link MessageReactionDetailV2}.
         */
        public void RemoveReactionV2(string messageId, string reaction, ValueCallBack<MessageReactionDetailV2> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            jo_param.AddWithoutNull("reaction", reaction);

            Process process = (_, jsonNode) =>
            {
                return ModelHelper.CreateWithJsonObject<MessageReactionDetailV2>(jsonNode);
            };

            NativeCall<MessageReactionDetailV2>(SDKMethod.removeReactionV2, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 批量从服务端拉取多条消息的 Reaction V2 摘要（5.3.0）。
         *
         * @param messageIds 消息 ID 列表。
         * @param callback   操作结果回调，返回消息 ID 到 {@link FetchReactionResultV2} 的字典。
         *
         * \~english
         * Fetches Reaction V2 summaries for multiple messages from the server (5.3.0).
         *
         * @param messageIds The list of message IDs.
         * @param callback   The operation callback returning a dictionary of message ID to {@link FetchReactionResultV2}.
         */
        public void FetchReactionListV2(List<string> messageIds, ValueCallBack<Dictionary<string, FetchReactionResultV2>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgIds", JsonObject.JsonArrayFromStringList(messageIds));

            Process process = (_, jsonNode) =>
            {
                return Dictionary.BaseModelDictionaryFromJsonObject<FetchReactionResultV2>(jsonNode);
            };

            NativeCall<Dictionary<string, FetchReactionResultV2>>(SDKMethod.fetchReactionListV2, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 批量从服务端拉取多条消息的 Reaction V2 最近操作用户列表（5.3.0）。
         *
         * @param messageIds 消息 ID 列表。
         * @param callback   操作结果回调，返回消息 ID 到 {@link FetchReactionLatestUsersResultV2} 的字典。
         *
         * \~english
         * Fetches latest users of Reaction V2 for multiple messages from the server (5.3.0).
         *
         * @param messageIds The list of message IDs.
         * @param callback   The operation callback returning a dictionary of message ID to {@link FetchReactionLatestUsersResultV2}.
         */
        public void FetchReactionLatestUsersV2(List<string> messageIds, ValueCallBack<Dictionary<string, FetchReactionLatestUsersResultV2>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgIds", JsonObject.JsonArrayFromStringList(messageIds));

            Process process = (_, jsonNode) =>
            {
                return Dictionary.BaseModelDictionaryFromJsonObject<FetchReactionLatestUsersResultV2>(jsonNode);
            };

            NativeCall<Dictionary<string, FetchReactionLatestUsersResultV2>>(SDKMethod.fetchReactionLatestUsersV2, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 分页拉取指定消息、指定 Reaction V2 的详细操作记录列表（5.3.0）。
         *
         * @param messageId 消息 ID。
         * @param reaction  Reaction 标识。
         * @param cursor    分页游标，首次传空字符串。
         * @param pageSize  每页数量，默认 20。
         * @param callback  操作结果回调，返回 {@link CursorResult<MessageReactionDetailV2>}。
         *
         * \~english
         * Fetches paginated Reaction V2 details for a specific reaction on a message (5.3.0).
         *
         * @param messageId The message ID.
         * @param reaction  The reaction key.
         * @param cursor    The cursor for pagination.
         * @param pageSize  The page size. Default is 20.
         * @param callback  The operation callback returning {@link CursorResult<MessageReactionDetailV2>}.
         */
        public void FetchReactionDetailV2(string messageId, string reaction, string cursor = "", int pageSize = 20, ValueCallBack<CursorResult<MessageReactionDetailV2>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            jo_param.AddWithoutNull("reaction", reaction);
            jo_param.AddWithoutNull("cursor", cursor ?? "");
            jo_param.AddWithoutNull("pageSize", pageSize);

            Process process = (_, jsonNode) =>
            {
                CursorResult<MessageReactionDetailV2> cursor_res = new CursorResult<MessageReactionDetailV2>(_, (jn) =>
                {
                    return ModelHelper.CreateWithJsonObject<MessageReactionDetailV2>(jn);
                });
                cursor_res.FromJsonObject(jsonNode.AsObject);
                return cursor_res;
            };

            NativeCall<CursorResult<MessageReactionDetailV2>>(SDKMethod.fetchReactionDetailV2, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 从本地缓存同步读取指定消息的 Reaction V2 摘要（5.3.0）。
         *
         * @param messageId 消息 ID。
         * @return 本地缓存的摘要；未命中则返回 `null`。
         *
         * \~english
         * Gets the cached Reaction V2 summary of a message from the local database (5.3.0).
         *
         * @param messageId The message ID.
         * @return The cached summary, or `null` if not present.
         */
        public MessageReactionSummaryV2 GetLocalReactionSummaryV2(string messageId)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            JSONNode jn = NativeGet(SDKMethod.getLocalReactionSummaryV2, jo_param).GetReturnJsonNode();
            return ModelHelper.CreateWithJsonObject<MessageReactionSummaryV2>(jn);
        }

        /**
         * \~chinese
         * 从本地缓存同步读取当前用户对指定消息已添加的 Reaction V2 标识列表（5.3.0）。
         *
         * @param messageId    消息 ID。
         * @param ownReactions 输出当前用户已添加的 Reaction 列表（当返回 `true` 时有效）。
         * @return 本地是否已知当前用户的 Reaction 状态。
         *
         * \~english
         * Gets the current user's locally cached Reaction V2 keys on a message (5.3.0).
         *
         * @param messageId    The message ID.
         * @param ownReactions Output list of reaction keys added by self (valid when returning `true`).
         * @return Whether the local own-reaction state is known.
         */
        public bool GetLocalOwnReactionsV2(string messageId, out List<string> ownReactions)
        {
            ownReactions = new List<string>();
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            string raw = NativeGet(SDKMethod.getLocalOwnReactionsV2, jo_param);
            if (string.IsNullOrEmpty(raw)) return false;
            JSONNode root = JSON.Parse(raw);
            if (root == null || root.IsNull || !root.IsObject) return false;
            bool known = root["known"].AsBool;
            if (known && !root["ret"].IsNull)
            {
                ownReactions = List.StringListFromJsonArray(root["ret"]);
            }
            return known;
        }

        /**
         * \~chinese
         * 从本地缓存同步查询当前用户对指定消息的指定 Reaction V2 的状态（5.3.0）。
         *
         * @param messageId 消息 ID。
         * @param reaction  Reaction 标识。
         * @return {@link OwnReactionStateV2}（Unknown / Added / NotAdded）。
         *
         * \~english
         * Gets the local cached state of whether the current user added a specific Reaction V2 (5.3.0).
         *
         * @param messageId The message ID.
         * @param reaction  The reaction key.
         * @return {@link OwnReactionStateV2} (Unknown / Added / NotAdded).
         */
        public OwnReactionStateV2 GetOwnReactionStateV2(string messageId, string reaction)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("msgId", messageId);
            jo_param.AddWithoutNull("reaction", reaction);
            JSONNode jn = NativeGet(SDKMethod.getOwnReactionStateV2, jo_param).GetReturnJsonNode();
            return jn != null && jn.IsNumber ? (OwnReactionStateV2)jn.AsInt : OwnReactionStateV2.Unknown;
        }

        /**
		 * \~chinese
		 * 注册聊天管理器的监听器。
		 *
		 * @param chatManagerDelegate 	要注册的聊天管理器的监听器，继承自 {@link IChatManagerDelegate}。
		 *
		 * \~english
		 * Adds a chat manager listener.
		 *
		 * @param chatManagerDelegate 	The chat manager listener to add. It is inherited from {@link IChatManagerDelegate}.
		 *
		 */
        public void AddChatManagerDelegate(IChatManagerDelegate chatManagerDelegate)
        {
            if (!delegater.Contains(chatManagerDelegate))
            {
                delegater.Add(chatManagerDelegate);
            }
        }

        /**
		 * 移除聊天管理器的监听器。
		 *
		 * @param chatManagerDelegate 	要移除的聊天管理器的监听器，继承自 {@link IChatManagerDelegate}。
		 *
		 * \~english
		 * Removes a chat manager listener.
		 * 
		 * @param chatManagerDelegate 	The chat manager listener to remove. It is inherited from {@link IChatManagerDelegate}.
		 *
		 */
        public void RemoveChatManagerDelegate(IChatManagerDelegate chatManagerDelegate)
        {
            if (delegater.Contains(chatManagerDelegate))
            {
                delegater.Remove(chatManagerDelegate);
            }
        }

        internal void ClearDelegates()
        {
            delegater.Clear();
        }

        internal void NativeEventHandle(string method, JSONNode jsonNode)
        {
            if (delegater.Count == 0) return;

            switch (method)
            {
                case SDKMethod.onMessagesReceived:
                    {
                        List<Message> list = List.BaseModelListFromJsonArray<Message>(jsonNode);
                        foreach (IChatManagerDelegate it in delegater)
                        {
                            if (list.Count > 0) it.OnMessagesReceived(list);
                        }
                    }
                    break;
                case SDKMethod.onCmdMessagesReceived:
                    {
                        List<Message> list = List.BaseModelListFromJsonArray<Message>(jsonNode);
                        foreach (IChatManagerDelegate it in delegater)
                        {
                            if (list.Count > 0) it.OnCmdMessagesReceived(list);
                        }
                    }
                    break;
                case SDKMethod.onMessageReadReceipts:
                    {
                        List<MessageReceipt> list = List.BaseModelListFromJsonArray<MessageReceipt>(jsonNode);
                        foreach (IChatManagerDelegate it in delegater)
                        {
                            if (list.Count > 0) it.OnMessageReadReceipts(list);
                        }
                    }
                    break;
                case SDKMethod.onMessagesDelivered:
                    {
                        List<Message> list = List.BaseModelListFromJsonArray<Message>(jsonNode);
                        foreach (IChatManagerDelegate it in delegater)
                        {
                            if (list.Count > 0) it.OnMessagesDelivered(list);
                        }
                    }
                    break;
                case SDKMethod.onMessagesRecalledByExt:
                    {
                        List<RecallMessageInfo> list = List.BaseModelListFromJsonArray<RecallMessageInfo>(jsonNode);
                        foreach (IChatManagerDelegate it in delegater)
                        {
                            if (list.Count > 0) it.OnMessagesRecalled(list);
                        }
                    }
                    break;
                case SDKMethod.onConversationsUpdate:
                    {
                        foreach (IChatManagerDelegate it in delegater)
                        {
                            it.OnConversationsUpdate();
                        }
                    }
                    break;
                case SDKMethod.onMessageReactionDidChange:
                    {
                        List<MessageReactionChange> list = List.BaseModelListFromJsonArray<MessageReactionChange>(jsonNode);
                        foreach (IChatManagerDelegate it in delegater)
                        {
                            if (list.Count > 0) it.MessageReactionDidChange(list);
                        }
                    }
                    break;
                case SDKMethod.onMessageContentChanged:
                    {
                        Message msg = new Message(jsonNode["msg"].AsObject);
                        string operatorId = jsonNode["operatorId"];
                        long operationTime = (long)jsonNode["operationTime"].AsDouble;

                        foreach (IChatManagerDelegate it in delegater)
                        {
                            it.OnMessageContentChanged(msg, operatorId, operationTime);
                        }
                    }
                    break;
                case SDKMethod.onMessagePinChanged:
                    {
                        string messageId = jsonNode["msgId"];
                        string conversationId = jsonNode["convId"];
                        bool isPinned = jsonNode["isPinned"].AsBool;
                        string operatorId = jsonNode["operatorId"];
                        long operationTime = (long)jsonNode["ts"].AsDouble;

                        foreach (IChatManagerDelegate it in delegater)
                        {
                            it.OnMessagePinChanged(messageId, conversationId, isPinned, operatorId, operationTime);
                        }
                    }
                    break;
                case SDKMethod.onStreamMessagesReceived:
                    {
                        List<Message> list = List.BaseModelListFromJsonArray<Message>(jsonNode);
                        foreach (IChatManagerDelegate it in delegater)
                        {
                            if (list.Count > 0) it.OnStreamMessagesReceived(list);
                        }
                    }
                    break;
                case SDKMethod.onReactionChangedV2:
                    {
                        List<MessageReactionChangeV2> list = List.BaseModelListFromJsonArray<MessageReactionChangeV2>(jsonNode);
                        foreach (IChatManagerDelegate it in delegater)
                        {
                            if (list.Count > 0) it.OnReactionChangedV2(list);
                        }
                    }
                    break;
                case SDKMethod.onMessageIdChanged:
                    {
                        /*
                        string conversationId = jsonNode["convId"];
                        string oldMsgId = jsonNode["oldMsgId"];
                        string newMsgId = jsonNode["newMsgId"];
                        foreach (IChatManagerDelegate it in delegater)
                        {
                            it.onMessageIdChanged(conversationId, oldMsgId, newMsgId);
                        }
                        */
                    }
                    break;
            }
        }
    }
}