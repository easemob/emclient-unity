using System;
using AgoraChat.SimpleJSON;
#if !_WIN32
using UnityEngine;
using UnityEngine.Scripting;
#endif

namespace AgoraChat
{
    /**
     * \~chinese
     * 聊天设置类，用于定义 SDK 的各种参数和选项，例如，是否自动接受加好友邀请以及是否自动下载缩略图。
     *
     * \~english
     * The chat setting class that defines parameters and options of the SDK, including whether to automatically accept friend invitations and whether to automatically download the thumbnail.
     */
    [Preserve]
    public class Options : BaseModel
    {
        /**
        * \~chinese
        * 使用Appkey构造Options。
        *
        * @param appKey      App Key。
        * @param return      返回Options对象。
        *
        * \~english
        * Construct Options with AppKey.
        *
        * @param appKey      App Key.
        * @param return      return a object of Options.
        *
        */
        public static Options InitOptionsWithAppKey(string appKey)
        {
            Options options = new Options();
            options.AppKey = appKey;
            options.AppId = "";
            return options;
        }

        /**
        * \~chinese
        * 使用AppId构造Options。
        *
        * @param appId       App Id。
        * @param return      返回Options对象。
        *
        * \~english
        * Construct Options with AppId.
        *
        * @param appId       App Id.
        * @param return      return a object of Options.
        *
        */
        public static Options InitOptionsWithAppId(string appId)
        {
            Options options = new Options();
            options.AppId = appId;
            options.AppKey = "";
            return options;
        }

        /**
        * \~chinese
        * 创建 App 时在 console 后台上注册的 App 唯一识别符，即 App Key。不能和AppId同时使用。
        *
        * \~english
        * The App Key you get from the console when creating a chat app. It is the unique identifier of your app. Can not be used with AppId.
        */
        public string AppKey { get; internal set; } = "";

        /**
        * \~chinese
        * 创建 App 时在 console 后台上注册的 App 唯一识别符，即 App Id。不能和AppKey同时使用。
        *
        * \~english
        * The App Id you get from the console when creating a chat app. It is the unique identifier of your app. Can not be used with AppKey.
        */
        public string AppId { get; internal set; } = "";

        /**
	     * \~chinese
	     * DNS 服务器的地址。
	     *
	     * \~english
	     * The URL of the DNS server.
	     */
        public string DNSURL = "";

        /**
	     * \~chinese
	     * IM 消息服务器地址。
         *
         * 该地址在进行私有部署时实现数据隔离和数据安全时使用。
         *
         * 如有需求，请联系商务。
         *
	     *
	     * \~english
	     * The address of the IM server.
         *
         * This address is used when you implement data isolation and data security during private deployment.
         *
         * If you need the address, contact our business manager.
         *
	     */
        public string IMServer = "";

        /**
	     * \~chinese
	     * REST 服务器地址。
         *
         * 该地址在进行私有部署时实现数据隔离和数据安全时使用。
         *
         * 如有需求，请联系商务。
	     *
	     * \~english
	     * The address of the REST server.
         *
         * This address is used when you implement data isolation and data security during private deployment.
         *
         * If you need the address, contact our business manager.
	     */
        public string RestServer = "";

        /**
	     * \~chinese
	     * IM 消息服务器的自定义端口号。
         *
         * 该端口在进行私有部署时实现数据隔离和数据安全时使用。
         *
         * 如有需求，请联系商务。
	     *
	     * \~english
	     * The custom port of the IM server.
         *
         * This port is used when you implement data isolation and data security during private deployment.
         *
         * If you need the port, contact our business manager.
	     */
        public int IMPort = 0;

        /**
         * \~chinese
         * WebSocket 消息服务器地址（私有部署或 WSS 直连时使用）。
         *
         * \~english
         * The custom WebSocket IM server address.
         */
        public string WebSocketServer = "";

        /**
         * \~chinese
         * WebSocket 消息服务器端口（如 443）。
         *
         * \~english
         * The custom WebSocket IM server port.
         */
        public int WebSocketPort = 0;

        /**
         * \~chinese
         * 是否启用 TLS 加密连接（如 WSS 443）。默认 `false`。
         *
         * \~english
         * Whether to enable TLS connection (e.g. for WSS on port 443). Default is `false`.
         */
        public bool EnableTLSConnection = false;

        /**
	     * \~chinese
	     * 设置是否开启 DNS。
	     * - （默认） `true`：开启。
	     * - `false`：关闭。私有部署时需要关闭。
	     *
	     * \~english
	     * Whether to enable DNS.
	     * - (Default) `true`: Yes.
	     * - `false`: No. DNS should be disabled for private deployment.
	     */
        public bool EnableDNSConfig = true;

        /**
         * \~chinese
         * 是否输出调试信息。
         * - `true`: SDK 会在日志里输出调试信息。
         * - （默认） `false`: SDK 不输出调试信息。
         *
         * \~english
         * Whether to output the debug information as logs.
         * - `true`: Yes.
         * - (Default) `false`: No.
         */
        public bool DebugMode = false;

        /**
	     * \~chinese
	     * 是否自动接受加好友邀请。
         * - `true`：是。
	     * - （默认） `false`：否。
         *
	     * \~english
	     * Whether to automatically accept friend invitations from other users.
         * - `true`: Yes.
	     * - (Default) `false`: No.
	     */
        public bool AcceptInvitationAlways = false;

        /**
	     * \~chinese
	     * 是否自动接受群组邀请。
         * - （默认） `true`：是。
	     * - `false`：否。
	     *
	     * \~english
	     * Whether to accept group invitations automatically.
         * - (Default) `true`: Yes.
	     * - `false`: No.
	     */
        public bool AutoAcceptGroupInvitation = false;

        /**
	     * \~chinese
	     * 是否需要接收方发送送达回执。
	     * -（默认）`true`：是；
	     * - `false`：否。
	     *
	     * \~english
	     * Whether to require the delivery receipt.
	     * - (Default) `true`: Yes;
	     * - `false`: No.
	     */
        public bool RequireDeliveryAck = false;

        /**
	     * \~chinese
         * 是否在退出（主动或被动）群组时删除该群组中在内存和本地数据库中的历史消息。
	     * - （默认） `true`: 是；
         * - `false`: 否
         *
         * \~english
	     * Whether to delete the historical group messages in the memory and local database when leaving the group (either voluntarily or passively).
	     * - (Default) `true`: Yes;
	     * - `false`: No.
         */
        public bool DeleteMessagesAsExitGroup = true;

        /**
	     * \~chinese
         * 是否在退出（主动或被动）聊天室时删除该聊天室在内存和本地数据库中的历史消息。
	     * - （默认） `true`: 是；
         * - `false`：否
         *
         * \~english
	     * Whether to delete the historical messages of the chat room in the memory and local database when leaving the chat room (either voluntarily or passively).
	     * - (Default) `true`: Yes.
	     * - `false`: No.
         */
        public bool DeleteMessagesAsExitRoom = true;

        /**
	     * \~chinese
         * 是否允许聊天室所有者离开聊天室。
	     * - （默认） `true`: 允许。离开聊天室后，聊天室所有者除了接收不到该聊天室的消息，其他权限不变。
         * - `false`: 不允许。
         *
         * \~english
	     * Whether to allow the chat room owner to leave the chat room.
	     * - (Default) `true`: Yes. When leaving the chat room, the chat room owner still has all privileges, except for receiving messages in the chat room.
	     * - `false`: No.
         */
        public bool IsRoomOwnerLeaveAllowed = true;

        /**
	     * \~chinese
	     * 是否按服务器收到消息时间的倒序对消息排序。
	     * - （默认） `true`：是；
	     * - `false`：否。按消息创建时间的倒序排序。
	     *
	     * \~english
	     * Whether to sort the messages in the reverse chronological order of the time when they are received by the server.
	     * - (Default) `true`: Yes;
	     * - `false`: No. Messages are sorted in the reverse chronological order of the time when they are created.
	     */
        public bool SortMessageByServerTime = true;

        /**
	     * \~chinese
	     * 是否只通过 HTTPS 进行 REST 操作。
	     * - （默认） `true`：是；
	     * - `false`：否。支持 HTTPS 和 HTTP。
	     *
	     * \~english
	     * Whether only HTTPS is used for REST operations.
	     * - (Default) `true`: Only HTTPS is supported.
	     * - `false`: Both HTTP and HTTPS are allowed.
	     */
        public bool UsingHttpsOnly = true;

        /**
	     * \~chinese
	     * 是否自动将消息附件上传到聊天服务器。
	     * -（默认）`true`：是；
	     * - `false`：否。。
	     *
	     * \~english
	     * Whether to upload the message attachments automatically to the chat server.
	     * - (Default) `true`: Yes;
	     * - `false`: No.
	     */
        public bool ServerTransfer = true;

        /**
	     * \~chinese
	     * 是否自动下载缩略图。
	     * - （默认） `true`：是；
	     * - `false`：否。
	     *
	     * \~english
	     * Whether to automatically download the thumbnail.
	     * - (Default) `true`: Yes;
	     * - `false`: No.
	     *
	     */
        public bool IsAutoDownload = true;

        /**
	     * \~chinese
	     * 从数据库加载会话时，是否允许加载空会话。
	     * - `true`：是；
	     * - （默认）`false`：否。
	     *
	     * \~english
	     * Whether to include empty conversations while loading conversations from the database.
	     * -`true`: Yes;
	     * -(Default) `false`: No.
	     *
	     */
        public bool EnableEmptyConversation = false;

        /**
        * \~chinese
        * 是否在文本审核时，返回给发送者被替换内容的文本消息。
        * - `true`：将内容替换后的消息返回给发送方。
        * - （默认）`false`：将原消息返回给发送方。
        *
        * \~english
        * Whether the server returns the sender the text message with the content replaced during text moderation.
        * - `true`: Yes.
	    * - (Default) `false`: No. The server returns the original message to the sender.
        *
        */
        public bool UseReplacedMessageContents = false;

        /**
        * \~chinese
        * 设置发送成功的消息是否在 {@link IChatManagerDelegate#OnMessagesReceived} 中回调给用户。
        * - `true`：是；
        * - （默认）`false`：否。
        *
        * \~english
        * Sets whether to include the sent message in {@link IChatManagerDelegate#OnMessagesReceived}.
        * - `true`: Yes;
        * - (Default) `false`: No.
        *
        */
        public bool IncludeSendMessageInMessageListener = false;

        /**
         *  \~chinese
         *  自定义系统类型。
         *
         *  \~english
         *  The custom system type.
         */
        public int CustomOSType = -1;

        /**
         *  \~chinese
         *  自定义设备名称。
         *
         *  \~english
         *  The custom device name.
         *
         */
        public string CustomDeviceName = "";


        /**
         *  \~chinese
         *  自定义扩展消息，用于多设备登录时，通知被踢设备。
         *
         *  \~english
         *  Custom extended message for notifying kicked devices during multi-device login.
         *
         */
        public string LoginCustomExt = "";

        /**
	     * \~chinese
	     * 设置区域代号，使用边缘节点时遵循区域限制。
	     *
	     * （默认）`GLOB`: 不限制区域。
	     *
	     * \~english
	     * The area code.
         *
         * Restrictions of the area should be followed when edge nodes are used.
         *
	     * (Default) `GLOB`: No restrictions will be applied when you try to access the server node.
	     */
        public AreaCode AreaCode = AreaCode.GLOB;

        /**
        * \~chinese
        * 当前设备的 UUID。
        *
        * \~english
        * The UUID for the current device.
        */
        public string MyUUID = "";

        /**
        * \~chinese
        * 是否将导入的消息视为已读。
        * - `true`：是；
        * - （默认）`false`：否。
        *
        * \~english
        * Whether to regard import messages as read.
        * -`true`: Yes;
        * -(Default) `false`: No.
        */
        public bool RegardImportMsgAsRead = false;

        /**
         * \~chinese
         * 是否启用聊天室会话持久化。默认 `false`。
         *
         * \~english
         * Whether to enable chatroom conversation persistence. Default is `false`.
         */
        public bool EnableChatroomConversation = false;

        /**
         * \~chinese
         * 是否启用本地用户信息缓存与托管。默认 `false`。
         *
         * \~english
         * Whether to enable local user info caching and management. Default is `false`.
         */
        public bool EnableUserInfo = false;

        /**
         * \~chinese
         * 登录后自动同步的数据类型（位掩码，详见 {@link DataSyncType}）。
         *
         * \~english
         * Data types to synchronize automatically after login (bitmask, see {@link DataSyncType}).
         */
        public DataSyncType DataSyncType = DataSyncType.Conversations;

        /**
         * \~chinese
         * DoH (DNS over HTTPS) 服务提供商编号。默认 `0`。
         *
         * \~english
         * DoH (DNS over HTTPS) vendor ID. Default is `0`.
         */
        public int DohVendor = 0;

        /**
         * \~chinese
         * 自定义 NTP 时间同步服务器列表。
         *
         * \~english
         * Custom NTP server addresses for time synchronization.
         */
        public System.Collections.Generic.List<string> UserNtpServers;

        /**
         * \~chinese
         * 断连回调通知阈值（单位：秒）。默认 `10`。
         *
         * \~english
         * Disconnection notification threshold in seconds. Default is `10`.
         */
        public int DisconnectNotifyThreshold = 10;

        /**
         * \~chinese
         * 是否使用 Agora Chat 域名。默认 `false`。
         *
         * \~english
         * Whether to use Agora Chat domain. Default is `false`.
         */
        public bool UseAgoraChatDomain = false;

        /**
         * \~chinese
         * 专属域名（必须以 `api-` 开头的合法域名，支持可选 `https://` 前缀，不支持自定义端口）。
         *
         * \~english
         * Dedicated domain (valid hostname starting with `api-`, optional `https://` scheme, no custom port).
         */
        public string DedicatedDomain = "";

        /**
         * \~chinese
         * 读取 Reaction V2 本地缓存时是否自动拉取最近操作用户列表。默认 `false`。
         *
         * \~english
         * Whether to automatically fetch latest users when reading local Reaction V2 cache. Default is `false`.
         */
        public bool AutoFetchReactionLatestUsers = false;

        /**
        * \~chinese
        * 设置 SDK 底层数据存储路径。仅用于 MacOS 和 Windows 平台端。
        *
        * 如果未设置，则由 SDK 设置为缺省路径。
        *
        * 注意：
        * 对于 Unity SDK，在 1.1.2 版本之前，SDKDataPath 为当前路径，即 "."，从 1.1.2 开始变更为持久化目录 Application.persistentDataPath，
        * 若从 1.1.2 之前的 SDK 版本进行升级，而且需要保留本地历史消息，可使用以下两种方式：
        * - 方式一：将 SDKDataPath 设置为当前路径，即 "."；
        * - 方式二：将原来当前路径下的 sdkdata 文件夹拷贝到 Application.persistentDataPath 中。
        * 对于 Windows SDK，SDKDataPath 仍使用缺省的当前路径，即 "."。
        *
        *
        * 举例如下:
        * MacOS: /Users/UserName/Library/Application Support/DefaultCompany/xxx
        * Windows: C:/Users/UserName/AppData/LocalLow/DefaultCompany/xxx
        *
        * 若数据存储路径以文件夹结尾，无需添加 “/”。
        *
        * 注意: 在 MacOS 下，如果使用相对路径设置 `SDKDatapath`，必须使用"."开头，例如: "./sdkdatapath"。
        *
        * \~english
        * The underlying storage path for SDK data. The storage path is used only for MacOS and Windows platforms.
        *
        * If this parameter is not set, the SDK will set the default value.
        *
        * Note:
        * For the Unity SDK, prior to v1.1.2, SDKDataPath was set to the current path ".".
        * Starting from v1.1.2, this path has been changed to the persistent directory Application.persistentDataPath.
        * If you are upgrading from an SDK version earlier than v1.1.2 and need to retain the local historical messages, there are two methods:
        * - Method 1: Set SDKDataPath to the current path ".".
        * - Method 2: Copy the sdkdata folder in the original current path to the persistent directory Application.persistentDataPath.
        * For the Windows SDK, SDKDataPath still uses the current path ".".
        *
        * For example:
        * MacOS: /Users/UserName/Library/Application Support/DefaultCompany/xxx
        * Windows: C:/Users/UserName/AppData/LocalLow/DefaultCompany/xxx
        *
        * If the data storage path ends with a folder name, it is unnecessary to appended "/" to the end of the path.
        *
        * Note: For MacOS, if you set `SDKDatapath` to a relative path, the path must start with ".", for example "./sdkdatapath".
        */
        public string SDKDataPath = "";

        [Preserve]
        internal Options() { }

        [Preserve]
        internal Options(bool is_json, string json) : base(json) { }

        [Preserve]
        internal Options(JSONObject jo) : base(jo) { }

        internal override void FromJsonObject(JSONObject jo) { }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("appKey", AppKey);
            jo.AddWithoutNull("appId", AppId);
            jo.AddWithoutNull("debugMode", DebugMode);
            jo.AddWithoutNull("acceptInvitationAlways", AcceptInvitationAlways);
            jo.AddWithoutNull("autoAcceptGroupInvitation", AutoAcceptGroupInvitation);
            jo.AddWithoutNull("requireDeliveryAck", RequireDeliveryAck);
            jo.AddWithoutNull("deleteMessagesAsExitGroup", DeleteMessagesAsExitGroup);
            jo.AddWithoutNull("deleteMessagesAsExitRoom", DeleteMessagesAsExitRoom);
            jo.AddWithoutNull("isRoomOwnerLeaveAllowed", IsRoomOwnerLeaveAllowed);
            jo.AddWithoutNull("sortMessageByServerTime", SortMessageByServerTime);
            jo.AddWithoutNull("usingHttpsOnly", UsingHttpsOnly);
            jo.AddWithoutNull("serverTransfer", ServerTransfer);
            jo.AddWithoutNull("isAutoDownload", IsAutoDownload);
            jo.AddWithoutNull("areaCode", (int)AreaCode);
            jo.AddWithoutNull("enableDnsConfig", EnableDNSConfig);
            jo.AddWithoutNull("myUUID", MyUUID);
            jo.AddWithoutNull("enableEmptyConversation", EnableEmptyConversation);
            jo.AddWithoutNull("useReplacedMessageContents", UseReplacedMessageContents);
            jo.AddWithoutNull("customOSType", CustomOSType);
            jo.AddWithoutNull("customDeviceName", CustomDeviceName);
            jo.AddWithoutNull("loginCustomExt", LoginCustomExt);
            jo.AddWithoutNull("regardImportMsgAsRead", RegardImportMsgAsRead);
            jo.AddWithoutNull("includeSendMessageInMessageListener", IncludeSendMessageInMessageListener);
            jo.AddWithoutNull("enableChatroomConversation", EnableChatroomConversation);
            jo.AddWithoutNull("enableUserInfo", EnableUserInfo);
            jo.AddWithoutNull("dataSyncType", (int)DataSyncType);
            jo.AddWithoutNull("dohVendor", DohVendor);
            if (UserNtpServers != null && UserNtpServers.Count > 0)
            {
                jo.AddWithoutNull("userNtpServers", JsonObject.JsonArrayFromStringList(UserNtpServers));
            }
            jo.AddWithoutNull("disconnectNotifyThreshold", DisconnectNotifyThreshold);
            jo.AddWithoutNull("useAgoraChatDomain", UseAgoraChatDomain);
            if (!string.IsNullOrEmpty(DedicatedDomain))
            {
                jo.AddWithoutNull("dedicatedDomain", DedicatedDomain);
            }
            jo.AddWithoutNull("autoFetchReactionLatestUsers", AutoFetchReactionLatestUsers);


            if (SDKDataPath.Length == 0)
            {
#if !_WIN32
                jo.AddWithoutNull("sdkDataPath", Application.persistentDataPath);
#endif
            }
            else
            {
                jo.AddWithoutNull("sdkDataPath", SDKDataPath);
            }

            if (RestServer != null)
            {
                jo.AddWithoutNull("restServer", RestServer);
            }

            if (IMServer != null)
            {
                jo.AddWithoutNull("imServer", IMServer);
            }

            if (IMPort != 0)
            {
                jo.AddWithoutNull("imPort", IMPort);
            }

            if (!string.IsNullOrEmpty(WebSocketServer))
            {
                jo.AddWithoutNull("webSocketServer", WebSocketServer);
            }

            if (WebSocketPort != 0)
            {
                jo.AddWithoutNull("webSocketPort", WebSocketPort);
            }

            if (EnableTLSConnection)
            {
                jo.AddWithoutNull("enableTLSConnection", EnableTLSConnection);
            }

            if (DNSURL != null)
            {
                jo.AddWithoutNull("dnsUrl", DNSURL);
            }


            /* 暂不支持推送
            JSONObject pushConfig = new JSONObject();
            pushConfig.Add("mzAppId", mZAppId);
            pushConfig.Add("mzAppKey", mZAppKey);
            pushConfig.Add("enableMzPush", enableMZPush);

            pushConfig.Add("oppoAppKey", oPPOAppKey);
            pushConfig.Add("oppoAppSecret", oPPOAppSecret);
            pushConfig.Add("enableOppoPush", enableOPPOPush);

            pushConfig.Add("miAppId", miAppId);
            pushConfig.Add("miAppKey", miAppKey);
            pushConfig.Add("enableMiPush", enableMiPush);

            pushConfig.Add("fcmId", fCMId);
            pushConfig.Add("enableFcmPush", enableFCMPush);

            pushConfig.Add("apnsCerName", aPNsCerName);
            pushConfig.Add("enableApns", enableAPNs);

            pushConfig.Add("enableHwPush", enableHWPush);

            pushConfig.Add("enableVivoPush", enableVivoPush);

            jo.AddWithoutNull("pushConfig", pushConfig);
            */

            return jo;
        }
    }
}

