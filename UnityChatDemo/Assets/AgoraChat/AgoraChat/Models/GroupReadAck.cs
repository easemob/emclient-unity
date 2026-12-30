using AgoraChat.SimpleJSON;
#if !_WIN32
using UnityEngine.Scripting;
#endif

namespace AgoraChat
{
    /**
     * \~chinese
     * 群组消息的已读回执类。
     * 
     * \~english
     * The class for read receipts of group messages.
     * 
     */
    [Preserve]
    public class GroupReadAck : BaseModel
    {
        /**
         * \~chinese
         * 群组消息的已读回执 ID。
         * 
         * \~english
         * The ID of the read receipt of a group message.
         */
        public string AckId { get; internal set; }

        /**
         * \~chinese
         * 群组消息 ID。
         *
         * \~english
         * The ID of the group message.
         */
        public string MsgId { get; internal set; }

        /**
         * \~chinese
         * 发送已读回执的用户 ID。
         *
         * \~english
         * The ID of the user who sends the read receipt.
         */
        public string From { get; internal set; }

        /**
         * \~chinese
         * 发送的已读回执的数量。
         *
         * \~english
         * The number of read receipts that are sent for group messages.
         */
        public int Count { get; internal set; }

        /**
         * \~chinese
         * 发送已读回执的 Unix 时间戳。
         *
         * \~english
         * The Unix timestamp of sending the read receipt of a group message.
         */
        public long Timestamp { get; internal set; }

        /**
         * \~chinese
         * 发送已读回执的群成员详细信息（5.x 包含头像、昵称、群名片等）。
         *
         * \~english
         * Detailed member info of the user who sent the read receipt (5.x).
         */
        public GroupMemberInfo FromMember { get; internal set; }

        [Preserve]
        internal GroupReadAck() { }

        [Preserve]
        internal GroupReadAck(string jsonString) : base(jsonString) { }

        [Preserve]
        internal GroupReadAck(JSONObject jsonObject) : base(jsonObject) { }

        internal override void FromJsonObject(JSONObject jsonObject)
        {
            AckId = jsonObject["ackId"];
            MsgId = jsonObject["msgId"];
            From = jsonObject["from"];
            Count = jsonObject["count"];
            Timestamp = (long)jsonObject["timestamp"].AsDouble;
            if (!jsonObject["fromMember"].IsNull && jsonObject["fromMember"].IsObject)
            {
                FromMember = ModelHelper.CreateWithJsonObject<GroupMemberInfo>(jsonObject["fromMember"]);
            }
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("ackId", AckId);
            jo.AddWithoutNull("msgId", MsgId);
            jo.AddWithoutNull("from", From);
            jo.AddWithoutNull("count", Count);
            jo.AddWithoutNull("timestamp", Timestamp);
            return jo;
        }
    }
}