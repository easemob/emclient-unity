using AgoraChat.SimpleJSON;
#if !_WIN32
using UnityEngine.Scripting;
#endif

namespace AgoraChat
{
    [Preserve]
    public class GroupOptions : BaseModel
    {
        /**
         * \~chinese
         * 是否为公开群（5.x 替代原 `GroupStyle`）。
         *
         * \~english
         * Whether the group is public (replaces `GroupStyle` in 5.x).
         */
        public bool IsPublic;

        /**
         * \~chinese
         * 加入群组是否需要审批。
         *
         * \~english
         * Whether joining the group requires approval.
         */
        public bool JoinApprovalRequired;

        /**
         * \~chinese
         * 是否允许群成员邀请他人入群。
         *
         * \~english
         * Whether group members are allowed to invite others.
         */
        public bool AllowInvites;

        /**
         * \~chinese
         * 群组的最大成员数。
         *
         * \~english
         * The maximum number of members allowed in a group.
         */
        public int MaxCount;

        /**
         * \~chinese
         * 邀请用户进群是否需要对方同意。
         *
         * \~english
         * Whether to ask for consent when inviting a user to join a group.
         */
        public bool InviteNeedConfirm;

        /**
         * \~chinese
         * 群组详情扩展，可以采用 JSON 格式，以包含更多群信息。
         *
         * \~english
         * The group detail extensions which can be in JSON format.
         */
        public string Ext;

        /**
         * \~chinese
         * 群组选项类的构造方法（5.x 独立配置字段模型）。
         *
         * \~english
         * The group option class constructor (5.x independent fields model).
         */
        [Preserve]
        public GroupOptions(bool isPublic = false, bool joinApprovalRequired = false, bool allowInvites = false, int maxCount = 200, bool inviteNeedConfirm = false, string ext = null)
        {
            IsPublic = isPublic;
            JoinApprovalRequired = joinApprovalRequired;
            AllowInvites = allowInvites;
            MaxCount = maxCount;
            InviteNeedConfirm = inviteNeedConfirm;
            Ext = ext;
        }

        [Preserve]
        internal GroupOptions(string jsonString) : base(jsonString) { }

        [Preserve]
        internal GroupOptions(JSONObject jsonObject) : base(jsonObject) { }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jsonObject = new JSONObject();
            jsonObject.AddWithoutNull("isPublic", IsPublic);
            jsonObject.AddWithoutNull("joinApprovalRequired", JoinApprovalRequired);
            jsonObject.AddWithoutNull("allowInvites", AllowInvites);
            jsonObject.AddWithoutNull("maxCount", MaxCount);
            jsonObject.AddWithoutNull("inviteNeedConfirm", InviteNeedConfirm);
            if (null != Ext)
            {
                jsonObject.AddWithoutNull("ext", Ext);
            }
            return jsonObject;
        }

        internal override void FromJsonObject(JSONObject jsonObject)
        {
            if (!jsonObject["isPublic"].IsNull) IsPublic = jsonObject["isPublic"].AsBool;
            if (!jsonObject["joinApprovalRequired"].IsNull) JoinApprovalRequired = jsonObject["joinApprovalRequired"].AsBool;
            if (!jsonObject["allowInvites"].IsNull) AllowInvites = jsonObject["allowInvites"].AsBool;
            MaxCount = jsonObject["maxCount"].AsInt;
            InviteNeedConfirm = jsonObject["inviteNeedConfirm"].AsBool;
            if (!jsonObject["ext"].IsNull)
            {
                Ext = jsonObject["ext"];
            }
        }
    }
}
