using AgoraChat.SimpleJSON;
#if !_WIN32
using UnityEngine.Scripting;
#endif

namespace AgoraChat
{
    /**
     * \~chinese
     * 消息发送者信息快照。
     *
     * \~english
     * Snapshot of message sender information.
     */
    [Preserve]
    public class SenderInfo : BaseModel
    {
        public string UserId { get; internal set; } = "";
        public string Nickname { get; internal set; } = "";
        public string Avatar { get; internal set; } = "";
        public string Namecard { get; internal set; } = "";
        public string Remark { get; internal set; } = "";

        [Preserve]
        internal SenderInfo() { }

        [Preserve]
        internal SenderInfo(string jsonString) : base(jsonString) { }

        [Preserve]
        internal SenderInfo(JSONObject jsonObject) : base(jsonObject) { }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["userId"].IsNull) UserId = jo["userId"].Value;
            if (!jo["nickname"].IsNull) Nickname = jo["nickname"].Value;
            if (!jo["avatar"].IsNull) Avatar = jo["avatar"].Value;
            if (!jo["namecard"].IsNull) Namecard = jo["namecard"].Value;
            if (!jo["remark"].IsNull) Remark = jo["remark"].Value;
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("userId", UserId);
            jo.AddWithoutNull("nickname", Nickname);
            jo.AddWithoutNull("avatar", Avatar);
            jo.AddWithoutNull("namecard", Namecard);
            jo.AddWithoutNull("remark", Remark);
            return jo;
        }
    }
}
