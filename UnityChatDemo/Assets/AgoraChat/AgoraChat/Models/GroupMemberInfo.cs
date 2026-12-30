using AgoraChat.SimpleJSON;
#if !_WIN32
using UnityEngine.Scripting;
#endif

namespace AgoraChat
{
    /**
     * \~chinese
     * 群组成员信息。
     *
     * \~english
     * The group member information.
     */
    [Preserve]
    public class GroupMemberInfo : BaseModel
    {
        /**
         * \~chinese
         * 群成员的用户 ID。
         *
         * \~english
         * The user ID of the group member.
         */
        public string MemberId;

        /**
         * \~chinese
         * 群成员的加群时间。Unix 时间戳，单位为毫秒。
         *
         * \~english
         * The time when the group member joined the group. Unix timestamp in milliseconds.
         */
        public long JoinedTimestamp;

        /**
         * \~chinese
         * 群成员的角色。
         *
         * \~english
         * The role of the group member.
         */
        public GroupPermissionType Role;

        /**
         * \~chinese
         * 群成员在群内的群昵称/名片。
         *
         * \~english
         * The group member's namecard in the group.
         */
        public string Namecard = "";

        /**
         * \~chinese
         * 群成员头像 URL。
         *
         * \~english
         * The avatar URL of the group member.
         */
        public string Avatar = "";

        /**
         * \~chinese
         * 群成员全局用户昵称。
         *
         * \~english
         * The user nickname of the group member.
         */
        public string Nickname = "";

        /**
         * \~chinese
         * 成员信息最后更新时间戳（毫秒）。
         *
         * \~english
         * The timestamp when the member info was last updated, in milliseconds.
         */
        public long UpdateTime = 0;

        [Preserve]
        public GroupMemberInfo()
        {
            MemberId = "";
            JoinedTimestamp = 0;
            Role = GroupPermissionType.None;
        }

        [Preserve]
        internal GroupMemberInfo(string jsonString) : base(jsonString) { }

        [Preserve]
        internal GroupMemberInfo(JSONObject jsonObject) : base(jsonObject) { }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jsonObject = new JSONObject();
            jsonObject.AddWithoutNull("memberId", MemberId);
            jsonObject.AddWithoutNull("joinedTimestamp", JoinedTimestamp);
            jsonObject.AddWithoutNull("role", (int)Role);
            jsonObject.AddWithoutNull("namecard", Namecard);
            jsonObject.AddWithoutNull("avatar", Avatar);
            jsonObject.AddWithoutNull("nickname", Nickname);
            jsonObject.AddWithoutNull("updateTime", UpdateTime);
            return jsonObject;
        }

        internal override void FromJsonObject(JSONObject jsonObject)
        {
            if (!jsonObject.IsNull)
            {
                if (!jsonObject["memberId"].IsNull)
                {
                    MemberId = jsonObject["memberId"];
                }

                if (!jsonObject["joinedTimestamp"].IsNull)
                {
                    JoinedTimestamp = (long)jsonObject["joinedTimestamp"].AsDouble;
                }

                if (!jsonObject["role"].IsNull)
                {
                    Role = (GroupPermissionType)jsonObject["role"].AsInt;
                }

                if (!jsonObject["namecard"].IsNull)
                {
                    Namecard = jsonObject["namecard"].Value;
                }

                if (!jsonObject["avatar"].IsNull)
                {
                    Avatar = jsonObject["avatar"].Value;
                }

                if (!jsonObject["nickname"].IsNull)
                {
                    Nickname = jsonObject["nickname"].Value;
                }

                if (!jsonObject["updateTime"].IsNull)
                {
                    UpdateTime = (long)jsonObject["updateTime"].AsDouble;
                }
            }
        }
    }
}

