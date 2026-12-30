namespace AgoraChat
{
    /**
     * \~chinese
     * 连接回调接口。
     *
     * \~english
     * The connection callback interface.
     */
    public interface IConnectionDelegate
    {
        /**
         * \~chinese
         * SDK 成功连接到 chat 服务器时触发的回调。
         *
         * \~english
         * Occurs when the SDK successfully connects to the chat server.
         */
        void OnConnected();

        /**
         * \~chinese
         * SDK 与 chat 服务器断开连接时触发的回调。
         *
         * 断开连接的原因可能是你主动退出登录或网络中断。
         * 
         * \~english
         * Occurs when the SDK disconnects from the chat server.
         * 
         * The SDK disconnects from the chat server when you log out of the app or a network interruption occurs.
         * 
         */
        void OnDisconnected();

        /**
         *  \~chinese
         *  当前登录账号在其它设备登录时会接收到此回调。
         *
         *  @param deviceName 另一个设备的名称。
         *  @param info 设备 B 登录时，将设备 A 踢下线携带的扩展信息。
         *
         *  \~english
         *  Occurs when the user logs in to another device with the current account.
         *
         *  @param deviceName The name of another device.
         *  @param info When device B logs in, it kicks device A offline along with the associated extended information.
         */
        void OnLoggedOtherDevice(string deviceName, string info);

        /**
         *  \~chinese
         *  当前登录账号已经被从服务器端删除时会收到该回调。
         *
         *  \~english
         *  Occurs when the current user account is removed from the server.
         */
        void OnRemovedFromServer();

        /**
         *  \~chinese
         *  当前用户账号被禁用时会收到该回调。
         *
         *  \~english
         *  Occurs when the current user account is banned.
         */
        void OnForbidByServer();

        /**
         *  \~chinese
         *  当前登录账号因密码被修改被强制退出。
         *
         *  \~english
         *  Occurs when the user is forced to log out of the current account because the login password is changed.
         */
        void OnChangedIMPwd();

        /**
         *  \~chinese
         *  当前登录账号因达到登录设备数量上限被强制退出。
         *
         *  \~english
         *  Occurs when the user is forced to log out of the current account because he or she reaches the maximum number of devices that the user can log in to with the current account.
         */
        void OnLoginTooManyDevice();

        /**
         *  \~chinese
         *  当前登录设备账号被登录其他设备的同账号踢下线。
         *
         *  \~english
         *  Occurs when the user is forced to log out of the current account from the current device due to login to another device.
         */
        void OnKickedByOtherDevice();

        /**
         *  \~chinese
         *  当前登录设备账号因鉴权失败强制退出。
         *
         *  \~english
         *  Occurs when the user is forced to log out of the current account due to an authentication failure.
         */
        void OnAuthFailed();


        /**
         * \~chinese
         * Token 过期回调。
         *  
         * \~english
         * Occurs when the token has expired.
         */
        void OnTokenExpired();

        /**
         * \~chinese
         * Token 即将过期回调。
         *  
         * \~english
         * Occurs when the token is about to expire.
         */
        void OnTokenWillExpire();

        /**
         * \~chinese
         * App 激活数量已达到上限值。
         *
         * \~english
         * The number of active apps has reached the upper limit.
         */
        void OnAppActiveNumberReachLimitation();

        /**
         * \~chinese
         * 离线消息同步开始回调。
         *
         * \~english
         * Occurs when the client begin to receive offline messages from the server.
         */
        void OnOfflineMessageSyncStart();

        /**
         * \~chinese
         * 离线消息同步结束回调。
         *
         * \~english
         * Occurs when the client finishes receiving offline messages from the server.
         */
        void OnOfflineMessageSyncFinish();

        /**
         * \~chinese
         * 登录后自动数据同步开始回调。
         *
         * @param type 正在同步的数据类型（位掩码，详见 {@link DataSyncType}）。
         *
         * \~english
         * Occurs when post-login data synchronization starts.
         *
         * @param type The data sync type flags. See {@link DataSyncType}.
         */
        void OnSyncDataStart(DataSyncType type);

        /**
         * \~chinese
         * 登录后自动数据同步完成回调。
         *
         * @param type  完成同步的数据类型（位掩码，详见 {@link DataSyncType}）。
         * @param error 同步结果错误对象；成功时 `error.Code == 0`。
         *
         * \~english
         * Occurs when post-login data synchronization finishes.
         *
         * @param type  The data sync type flags. See {@link DataSyncType}.
         * @param error The result error (`error.Code == 0` indicates success).
         */
        void OnSyncDataFinished(DataSyncType type, Error error);

        /**
         * \~chinese
         * 登录后本地数据库打开完成时触发。
         *
         * @param username 数据库所属用户 ID。
         * @param error    错误信息；打开成功时 `error.Code == 0`。
         *
         * \~english
         * Occurs when the local database is opened after login.
         *
         * @param username The user ID that owns the opened database.
         * @param error    The error info (`error.Code == 0` indicates success).
         */
        void OnDatabaseOpened(string username, Error error);
    }

}