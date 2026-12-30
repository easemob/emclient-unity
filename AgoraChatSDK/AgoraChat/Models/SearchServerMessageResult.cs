using System.Collections.Generic;
using AgoraChat.SimpleJSON;
#if !_WIN32
using UnityEngine.Scripting;
#endif

namespace AgoraChat
{
    /**
     * \~chinese
     * 服务端消息搜索结果条目。
     *
     * \~english
     * A single item returned from server message search.
     */
    [Preserve]
    public class SearchServerMessageResult : BaseModel
    {
        public string MsgId { get; internal set; } = "";
        public string From { get; internal set; } = "";
        public string To { get; internal set; } = "";
        public string ConversationId { get; internal set; } = "";
        public MessageType MessageType { get; internal set; }
        public long Timestamp { get; internal set; }
        public IMessageBody Body { get; internal set; }
        public List<string> HighlightTexts { get; internal set; }
        public Dictionary<string, AttributeValue> Attributes { get; internal set; }

        [Preserve]
        internal SearchServerMessageResult() { }

        [Preserve]
        internal SearchServerMessageResult(string jsonString) : base(jsonString) { }

        [Preserve]
        internal SearchServerMessageResult(JSONObject jsonObject) : base(jsonObject) { }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["msgId"].IsNull) MsgId = jo["msgId"].Value;
            if (!jo["from"].IsNull) From = jo["from"].Value;
            if (!jo["to"].IsNull) To = jo["to"].Value;
            if (!jo["convId"].IsNull) ConversationId = jo["convId"].Value;
            if (!jo["chatType"].IsNull) MessageType = jo["chatType"].AsInt.ToMessageType();
            if (!jo["timestamp"].IsNull) Timestamp = (long)jo["timestamp"].AsDouble;
            if (!jo["body"].IsNull && jo["body"].IsObject) Body = ModelHelper.CreateBodyWithJsonObject(jo["body"]);
            if (!jo["highlightTexts"].IsNull) HighlightTexts = List.StringListFromJsonArray(jo["highlightTexts"]);
            if (!jo["attr"].IsNull && jo["attr"].IsObject) Attributes = AttributeValue.DictFromJsonObject(jo["attr"].AsObject);
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("msgId", MsgId);
            jo.AddWithoutNull("from", From);
            jo.AddWithoutNull("to", To);
            jo.AddWithoutNull("convId", ConversationId);
            jo.AddWithoutNull("chatType", MessageType.ToInt());
            jo.AddWithoutNull("timestamp", Timestamp);
            if (Body != null) jo.AddWithoutNull("body", Body.ToJsonObject());
            if (HighlightTexts != null) jo.AddWithoutNull("highlightTexts", JsonObject.JsonArrayFromStringList(HighlightTexts));
            JSONNode attrNode = JsonObject.JsonObjectFromAttributes(Attributes);
            if (attrNode != null) jo.AddWithoutNull("attr", attrNode);
            return jo;
        }
    }
}
