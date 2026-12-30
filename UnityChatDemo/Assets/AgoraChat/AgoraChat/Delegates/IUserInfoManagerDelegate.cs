using System.Collections.Generic;

namespace AgoraChat
{
    /**
     * \~chinese
     * 用户信息管理器回调接口。
     *
     * \~english
     * The user information manager callback interface.
     */
    public interface IUserInfoManagerDelegate
    {
        /**
         * \~chinese
         * 当前用户的属性发生变更回调。
         *
         * @param userInfo 更新后的当前用户信息。
         *
         * \~english
         * Occurs when the current user's own attributes are updated.
         *
         * @param userInfo The updated user information of the current user.
         */
        void OnSelfUserInfoUpdate(UserInfo userInfo);

        /**
         * \~chinese
         * 订阅用户的属性发生变更回调。
         *
         * @param userInfoList 更新后的用户信息列表。
         *
         * \~english
         * Occurs when subscribed users' attributes are updated.
         *
         * @param userInfoList The list of updated user information.
         */
        void OnUserInfoUpdate(List<UserInfo> userInfoList);
    }
}
