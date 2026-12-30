using AgoraChat.SimpleJSON;
#if !_WIN32
using UnityEngine.Scripting;
#endif

namespace AgoraChat
{
    /**
     * \~chinese
     * 消息已读回执信息。
     *
     * \~english
     * Message read receipt information.
     */
    [Preserve]
    public class MessageReceipt : BaseModel
    {
        public string MsgId { get; internal set; } = "";
        public string ConversationId { get; internal set; } = "";
        public bool IsPeerReceipt { get; internal set; }
        public int ReadCount { get; internal set; }

        [Preserve]
        internal MessageReceipt() { }

        [Preserve]
        internal MessageReceipt(string jsonString) : base(jsonString) { }

        [Preserve]
        internal MessageReceipt(JSONObject jsonObject) : base(jsonObject) { }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["msgId"].IsNull) MsgId = jo["msgId"].Value;
            if (!jo["convId"].IsNull) ConversationId = jo["convId"].Value;
            if (!jo["isPeerReceipt"].IsNull) IsPeerReceipt = jo["isPeerReceipt"].AsBool;
            if (!jo["readCount"].IsNull) ReadCount = jo["readCount"].AsInt;
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("msgId", MsgId);
            jo.AddWithoutNull("convId", ConversationId);
            jo.AddWithoutNull("isPeerReceipt", IsPeerReceipt);
            jo.AddWithoutNull("readCount", ReadCount);
            return jo;
        }
    }
}
