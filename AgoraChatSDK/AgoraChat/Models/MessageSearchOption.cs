using System.Collections.Generic;
using AgoraChat.SimpleJSON;
#if !_WIN32
using UnityEngine.Scripting;
#endif

namespace AgoraChat
{
    /**
     * \~chinese
     * 服务端消息搜索参数配置类。
     *
     * \~english
     * Configuration options for searching messages on the server.
     */
    [Preserve]
    public class MessageSearchOption : BaseModel
    {
        public List<string> KeywordList;
        public KeywordListMatchType KeywordMatchType = KeywordListMatchType.OR;
        public string ConversationId = "";
        public List<MessageBodyType> MsgTypes;
        public long StartTime = -1;
        public long EndTime = -1;
        public MessageSearchScope SearchScope = MessageSearchScope.CONTENT;

        [Preserve]
        public MessageSearchOption() { }

        [Preserve]
        internal MessageSearchOption(string jsonString) : base(jsonString) { }

        [Preserve]
        internal MessageSearchOption(JSONObject jsonObject) : base(jsonObject) { }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["keywordList"].IsNull) KeywordList = List.StringListFromJsonArray(jo["keywordList"]);
            if (!jo["keywordMatchType"].IsNull) KeywordMatchType = (KeywordListMatchType)jo["keywordMatchType"].AsInt;
            if (!jo["convId"].IsNull) ConversationId = jo["convId"].Value;
            if (!jo["startTime"].IsNull) StartTime = (long)jo["startTime"].AsDouble;
            if (!jo["endTime"].IsNull) EndTime = (long)jo["endTime"].AsDouble;
            if (!jo["searchScope"].IsNull) SearchScope = jo["searchScope"].AsInt.ToMessageSearchScope();
            if (!jo["msgTypes"].IsNull && jo["msgTypes"].IsArray)
            {
                MsgTypes = new List<MessageBodyType>();
                foreach (JSONNode item in jo["msgTypes"].AsArray)
                {
                    if (item.IsNumber) MsgTypes.Add(item.AsInt.ToMessageBodyType());
                }
            }
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            if (KeywordList != null && KeywordList.Count > 0)
            {
                jo.AddWithoutNull("keywordList", JsonObject.JsonArrayFromStringList(KeywordList));
            }
            jo.AddWithoutNull("keywordMatchType", (int)KeywordMatchType);
            if (!string.IsNullOrEmpty(ConversationId))
            {
                jo.AddWithoutNull("convId", ConversationId);
            }
            if (MsgTypes != null && MsgTypes.Count > 0)
            {
                jo.AddWithoutNull("msgTypes", JsonObject.JsonArrayFromEnumList(MsgTypes));
            }
            if (StartTime >= 0)
            {
                jo.AddWithoutNull("startTime", StartTime);
            }
            if (EndTime >= 0)
            {
                jo.AddWithoutNull("endTime", EndTime);
            }
            jo.AddWithoutNull("searchScope", SearchScope.ToInt());
            return jo;
        }
    }
}
