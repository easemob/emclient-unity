using System.Collections.Generic;
using AgoraChat.SimpleJSON;

namespace AgoraChat
{
    /**
 * \~chinese
 * 用户信息管理类，负责更新及获取用户属性。
 *
 * \~english
 * The user information manager for updating and getting user attributes.
 */
    public class UserInfoManager : BaseManager
    {
        internal List<IUserInfoManagerDelegate> delegater;

        internal UserInfoManager(NativeListener listener) : base(listener, SDKMethod.userInfoManager)
        {
            listener.UserInfoManagerEvent += NativeEventHandle;
            delegater = new List<IUserInfoManagerDelegate>();
        }

        /**
         * \~chinese
         * 修改当前用户的信息。
         *
         * @param userInfo  要修改的用户信息。
         * @param callback    操作结果回调，详见 {@link CallBack}。
         *
         * \~english
         * Modifies the information of the current user.
         *
         * @param userInfo  The user information to be modified.
         * @param callback	The operation callback. See {@link CallBack}.
         */
        public void UpdateOwnInfo(UserInfo userInfo, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("userInfo", userInfo.ToJsonObject());
            NativeCall(SDKMethod.updateOwnUserInfo, jo_param, callback);
        }

        /**
         * \~chinese
         * 根据用户 ID 获取用户信息。
         *
         * @param userIds   用户 ID 列表。
         * @param callback    操作结果回调，成功则返回用户信息字典，失败则返回错误信息，详见 {@link ValueCallBack}。
         *
         * \~english
         * Gets user information by user ID.
         *
         * @param userIds   The list of user IDs.
         * @param callback	The operation callback. If success, the user information dictionary is returned; otherwise, an error is returned. See {@link ValueCallBack}.
         */
        public void FetchUserInfoByUserId(List<string> userIds, ValueCallBack<Dictionary<string, UserInfo>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("userIds", JsonObject.JsonArrayFromStringList(userIds));

            Process process = (_, jsonNode) =>
            {
                return Dictionary.BaseModelDictionaryFromJsonObject<UserInfo>(jsonNode);
            };

            NativeCall<Dictionary<string, UserInfo>>(SDKMethod.fetchUserInfoById, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 订阅指定用户的用户信息变更（需先开启 {@link Options#EnableUserInfo}）。
         *
         * @param userIds  要订阅的用户 ID 列表。
         * @param callback 操作结果回调，详见 {@link CallBack}。
         *
         * \~english
         * Subscribes to user info updates of specified users (requires {@link Options#EnableUserInfo}).
         *
         * @param userIds  The list of user IDs to subscribe to.
         * @param callback The operation callback. See {@link CallBack}.
         */
        public void SubscribeUserInfo(List<string> userIds, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("userIds", JsonObject.JsonArrayFromStringList(userIds));
            NativeCall(SDKMethod.subscribeUserInfo, jo_param, callback);
        }

        /**
         * \~chinese
         * 取消订阅指定用户的用户信息变更。
         *
         * @param userIds  要取消订阅的用户 ID 列表。
         * @param callback 操作结果回调，详见 {@link CallBack}。
         *
         * \~english
         * Unsubscribes from user info updates of specified users.
         *
         * @param userIds  The list of user IDs to unsubscribe from.
         * @param callback The operation callback. See {@link CallBack}.
         */
        public void UnsubscribeUserInfo(List<string> userIds, CallBack callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("userIds", JsonObject.JsonArrayFromStringList(userIds));
            NativeCall(SDKMethod.unsubscribeUserInfo, jo_param, callback);
        }

        /**
         * \~chinese
         * 获取当前已订阅的用户信息列表。
         *
         * @param callback 操作结果回调，详见 {@link ValueCallBack}。
         *
         * \~english
         * Fetches the list of currently subscribed users' info.
         *
         * @param callback The operation callback. See {@link ValueCallBack}.
         */
        public void FetchSubscribedUsers(ValueCallBack<List<UserInfo>> callback = null)
        {
            Process process = (_, jsonNode) =>
            {
                return List.BaseModelListFromJsonArray<UserInfo>(jsonNode);
            };
            NativeCall<List<UserInfo>>(SDKMethod.fetchSubscribedUsers, null, callback, process);
        }

        /**
         * \~chinese
         * 从本地缓存获取指定用户 ID 列表的用户信息。
         *
         * @param userIds  用户 ID 列表。
         * @param callback 操作结果回调，成功返回用户 ID 到 {@link UserInfo} 的字典。
         *
         * \~english
         * Gets cached user information from the local database.
         *
         * @param userIds  The list of user IDs.
         * @param callback The operation callback returning a dictionary of user ID to {@link UserInfo}.
         */
        public void GetUserInfoFromLocal(List<string> userIds, ValueCallBack<Dictionary<string, UserInfo>> callback = null)
        {
            JSONObject jo_param = new JSONObject();
            jo_param.AddWithoutNull("userIds", JsonObject.JsonArrayFromStringList(userIds));

            Process process = (_, jsonNode) =>
            {
                return Dictionary.BaseModelDictionaryFromJsonObject<UserInfo>(jsonNode);
            };

            NativeCall<Dictionary<string, UserInfo>>(SDKMethod.getUserInfoFromLocal, jo_param, callback, process);
        }

        /**
         * \~chinese
         * 注册用户信息监听器。
         *
         * @param userInfoManagerDelegate 用户信息监听器，继承自 {@link IUserInfoManagerDelegate}。
         *
         * \~english
         * Adds a user info manager listener.
         *
         * @param userInfoManagerDelegate The listener implementing {@link IUserInfoManagerDelegate}.
         */
        public void AddUserInfoManagerDelegate(IUserInfoManagerDelegate userInfoManagerDelegate)
        {
            if (userInfoManagerDelegate != null && !delegater.Contains(userInfoManagerDelegate))
            {
                delegater.Add(userInfoManagerDelegate);
            }
        }

        /**
         * \~chinese
         * 移除用户信息监听器。
         *
         * @param userInfoManagerDelegate 要移除的监听器。
         *
         * \~english
         * Removes a user info manager listener.
         *
         * @param userInfoManagerDelegate The listener to remove.
         */
        public void RemoveUserInfoManagerDelegate(IUserInfoManagerDelegate userInfoManagerDelegate)
        {
            delegater.Remove(userInfoManagerDelegate);
        }

        internal void ClearDelegates()
        {
            delegater.Clear();
        }

        internal void NativeEventHandle(string method, JSONNode jsonNode)
        {
            if (delegater.Count == 0 || jsonNode == null) return;

            switch (method)
            {
                case SDKMethod.onSelfUserInfoUpdate:
                    {
                        UserInfo info = ModelHelper.CreateWithJsonObject<UserInfo>(jsonNode);
                        if (info != null)
                        {
                            foreach (IUserInfoManagerDelegate it in delegater)
                            {
                                it.OnSelfUserInfoUpdate(info);
                            }
                        }
                    }
                    break;
                case SDKMethod.onUserInfoUpdate:
                    {
                        List<UserInfo> list = List.BaseModelListFromJsonArray<UserInfo>(jsonNode);
                        foreach (IUserInfoManagerDelegate it in delegater)
                        {
                            it.OnUserInfoUpdate(list);
                        }
                    }
                    break;
                default:
                    break;
            }
        }
    }
}