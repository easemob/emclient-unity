using System.Collections.Generic;
using AgoraChat.SimpleJSON;
#if !_WIN32
using UnityEngine.Scripting;
#endif

namespace AgoraChat
{
    /**
     * \~chinese
     * 添加 Reaction V2 的输入参数。
     *
     * \~english
     * Input parameters for adding a Reaction V2.
     */
    [Preserve]
    public class ReactionInputV2 : BaseModel
    {
        public string Reaction = "";
        public int Score = 0;
        public bool HasExt = false;
        public string Ext = "";

        [Preserve]
        public ReactionInputV2(string reaction, int score = 0, string ext = null)
        {
            Reaction = reaction ?? "";
            Score = score;
            if (ext != null)
            {
                HasExt = true;
                Ext = ext;
            }
        }

        [Preserve]
        internal ReactionInputV2() { }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["reaction"].IsNull) Reaction = jo["reaction"].Value;
            if (!jo["score"].IsNull) Score = jo["score"].AsInt;
            if (!jo["hasExt"].IsNull) HasExt = jo["hasExt"].AsBool;
            if (!jo["ext"].IsNull) Ext = jo["ext"].Value;
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("reaction", Reaction ?? "");
            jo.AddWithoutNull("score", Score);
            jo.AddWithoutNull("hasExt", HasExt);
            if (HasExt) jo.AddWithoutNull("ext", Ext ?? "");
            return jo;
        }
    }

    /**
     * \~chinese
     * 更新 Reaction V2 的输入参数。
     *
     * \~english
     * Input parameters for updating a Reaction V2.
     */
    [Preserve]
    public class ReactionUpdateV2 : BaseModel
    {
        public string Reaction = "";
        public bool HasScore = false;
        public int Score = 0;
        public bool HasExt = false;
        public string Ext = "";

        [Preserve]
        public ReactionUpdateV2(string reaction)
        {
            Reaction = reaction ?? "";
        }

        [Preserve]
        internal ReactionUpdateV2() { }

        public ReactionUpdateV2 SetScore(int score)
        {
            HasScore = true;
            Score = score;
            return this;
        }

        public ReactionUpdateV2 SetExt(string ext)
        {
            HasExt = true;
            Ext = ext ?? "";
            return this;
        }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["reaction"].IsNull) Reaction = jo["reaction"].Value;
            if (!jo["hasScore"].IsNull) HasScore = jo["hasScore"].AsBool;
            if (!jo["score"].IsNull) Score = jo["score"].AsInt;
            if (!jo["hasExt"].IsNull) HasExt = jo["hasExt"].AsBool;
            if (!jo["ext"].IsNull) Ext = jo["ext"].Value;
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("reaction", Reaction ?? "");
            jo.AddWithoutNull("hasScore", HasScore);
            if (HasScore) jo.AddWithoutNull("score", Score);
            jo.AddWithoutNull("hasExt", HasExt);
            if (HasExt) jo.AddWithoutNull("ext", Ext ?? "");
            return jo;
        }
    }

    /**
     * \~chinese
     * 添加 Reaction V2 的选项配置。
     *
     * \~english
     * Options for adding a Reaction V2.
     */
    [Preserve]
    public class AddReactionOptionV2 : BaseModel
    {
        public bool EnforceUnique = false;
        public bool OfflinePush = false;

        [Preserve]
        public AddReactionOptionV2(bool enforceUnique = false, bool offlinePush = false)
        {
            EnforceUnique = enforceUnique;
            OfflinePush = offlinePush;
        }

        [Preserve]
        internal AddReactionOptionV2(JSONObject jo) : base(jo) { }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["enforceUnique"].IsNull) EnforceUnique = jo["enforceUnique"].AsBool;
            if (!jo["offlinePush"].IsNull) OfflinePush = jo["offlinePush"].AsBool;
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("enforceUnique", EnforceUnique);
            jo.AddWithoutNull("offlinePush", OfflinePush);
            return jo;
        }
    }

    /**
     * \~chinese
     * 单条 Reaction V2 明细。
     *
     * \~english
     * Detailed record of a single Reaction V2.
     */
    [Preserve]
    public class MessageReactionDetailV2 : BaseModel
    {
        public string MessageId { get; internal set; } = "";
        public string UserId { get; internal set; } = "";
        public string Reaction { get; internal set; } = "";
        public int Score { get; internal set; }
        public string Ext { get; internal set; } = "";
        public long CreatedAt { get; internal set; }
        public long UpdatedAt { get; internal set; }

        [Preserve]
        internal MessageReactionDetailV2() { }

        [Preserve]
        internal MessageReactionDetailV2(string jsonString) : base(jsonString) { }

        [Preserve]
        internal MessageReactionDetailV2(JSONObject jo) : base(jo) { }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["messageId"].IsNull) MessageId = jo["messageId"].Value;
            if (!jo["userId"].IsNull) UserId = jo["userId"].Value;
            if (!jo["reaction"].IsNull) Reaction = jo["reaction"].Value;
            if (!jo["score"].IsNull) Score = jo["score"].AsInt;
            if (!jo["ext"].IsNull) Ext = jo["ext"].Value;
            if (!jo["createdAt"].IsNull) CreatedAt = (long)jo["createdAt"].AsDouble;
            if (!jo["updatedAt"].IsNull) UpdatedAt = (long)jo["updatedAt"].AsDouble;
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("messageId", MessageId);
            jo.AddWithoutNull("userId", UserId);
            jo.AddWithoutNull("reaction", Reaction);
            jo.AddWithoutNull("score", Score);
            jo.AddWithoutNull("ext", Ext);
            jo.AddWithoutNull("createdAt", CreatedAt);
            jo.AddWithoutNull("updatedAt", UpdatedAt);
            return jo;
        }
    }

    /**
     * \~chinese
     * 单类 Reaction V2 聚合信息。
     *
     * \~english
     * Aggregated info for a single Reaction V2 type on a message.
     */
    [Preserve]
    public class MessageReactionV2 : BaseModel
    {
        public string Reaction { get; internal set; } = "";
        public long Count { get; internal set; }
        public long ScoreSum { get; internal set; }
        public long FirstReactionAt { get; internal set; }
        public long LastReactionAt { get; internal set; }
        public bool HasLatestUsers { get; internal set; }
        public List<string> LatestUsers { get; internal set; }

        [Preserve]
        internal MessageReactionV2() { }

        [Preserve]
        internal MessageReactionV2(JSONObject jo) : base(jo) { }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["reaction"].IsNull) Reaction = jo["reaction"].Value;
            if (!jo["count"].IsNull) Count = (long)jo["count"].AsDouble;
            if (!jo["scoreSum"].IsNull) ScoreSum = (long)jo["scoreSum"].AsDouble;
            if (!jo["firstReactionAt"].IsNull) FirstReactionAt = (long)jo["firstReactionAt"].AsDouble;
            if (!jo["lastReactionAt"].IsNull) LastReactionAt = (long)jo["lastReactionAt"].AsDouble;
            if (!jo["hasLatestUsers"].IsNull) HasLatestUsers = jo["hasLatestUsers"].AsBool;
            if (!jo["latestUsers"].IsNull) LatestUsers = List.StringListFromJsonArray(jo["latestUsers"]);
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("reaction", Reaction);
            jo.AddWithoutNull("count", Count);
            jo.AddWithoutNull("scoreSum", ScoreSum);
            jo.AddWithoutNull("firstReactionAt", FirstReactionAt);
            jo.AddWithoutNull("lastReactionAt", LastReactionAt);
            jo.AddWithoutNull("hasLatestUsers", HasLatestUsers);
            if (LatestUsers != null) jo.AddWithoutNull("latestUsers", JsonObject.JsonArrayFromStringList(LatestUsers));
            return jo;
        }
    }

    /**
     * \~chinese
     * 消息 Reaction V2 摘要。
     *
     * \~english
     * Reaction V2 summary of a message.
     */
    [Preserve]
    public class MessageReactionSummaryV2 : BaseModel
    {
        public string MessageId { get; internal set; } = "";
        public List<MessageReactionV2> Reactions { get; internal set; }

        [Preserve]
        internal MessageReactionSummaryV2() { }

        [Preserve]
        internal MessageReactionSummaryV2(JSONObject jo) : base(jo) { }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["messageId"].IsNull) MessageId = jo["messageId"].Value;
            if (!jo["reactions"].IsNull) Reactions = List.BaseModelListFromJsonArray<MessageReactionV2>(jo["reactions"]);
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("messageId", MessageId);
            if (Reactions != null) jo.AddWithoutNull("reactions", JsonObject.JsonArrayFromList(Reactions));
            return jo;
        }
    }

    /**
     * \~chinese
     * 单次 Reaction V2 变更操作。
     *
     * \~english
     * A single Reaction V2 operation from server notification.
     */
    [Preserve]
    public class MessageReactionOperationV2 : BaseModel
    {
        public ReactionOperationV2 Operation { get; internal set; }
        public MessageReactionDetailV2 Detail { get; internal set; }

        [Preserve]
        internal MessageReactionOperationV2() { }

        [Preserve]
        internal MessageReactionOperationV2(JSONObject jo) : base(jo) { }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["operation"].IsNull) Operation = (ReactionOperationV2)jo["operation"].AsInt;
            if (!jo["detail"].IsNull && jo["detail"].IsObject) Detail = ModelHelper.CreateWithJsonObject<MessageReactionDetailV2>(jo["detail"]);
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("operation", (int)Operation);
            if (Detail != null) jo.AddWithoutNull("detail", Detail.ToJsonObject());
            return jo;
        }
    }

    /**
     * \~chinese
     * 消息 Reaction V2 变更事件。
     *
     * \~english
     * Reaction V2 change event for a message.
     */
    [Preserve]
    public class MessageReactionChangeV2 : BaseModel
    {
        public string MessageId { get; internal set; } = "";
        public int ChatType { get; internal set; }
        public string ConversationId { get; internal set; } = "";
        public MessageReactionSummaryV2 Summary { get; internal set; }
        public bool OwnKnown { get; internal set; }
        public List<string> OwnReactions { get; internal set; }
        public List<string> ChangedReactions { get; internal set; }
        public bool HasOperations { get; internal set; }
        public List<MessageReactionOperationV2> Operations { get; internal set; }

        [Preserve]
        internal MessageReactionChangeV2() { }

        [Preserve]
        internal MessageReactionChangeV2(JSONObject jo) : base(jo) { }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["messageId"].IsNull) MessageId = jo["messageId"].Value;
            if (!jo["chatType"].IsNull) ChatType = jo["chatType"].AsInt;
            if (!jo["convId"].IsNull) ConversationId = jo["convId"].Value;
            if (!jo["summary"].IsNull && jo["summary"].IsObject) Summary = ModelHelper.CreateWithJsonObject<MessageReactionSummaryV2>(jo["summary"]);
            if (!jo["ownKnown"].IsNull) OwnKnown = jo["ownKnown"].AsBool;
            if (!jo["ownReactions"].IsNull) OwnReactions = List.StringListFromJsonArray(jo["ownReactions"]);
            if (!jo["changedReactions"].IsNull) ChangedReactions = List.StringListFromJsonArray(jo["changedReactions"]);
            if (!jo["hasOperations"].IsNull) HasOperations = jo["hasOperations"].AsBool;
            if (!jo["operations"].IsNull) Operations = List.BaseModelListFromJsonArray<MessageReactionOperationV2>(jo["operations"]);
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("messageId", MessageId);
            jo.AddWithoutNull("chatType", ChatType);
            jo.AddWithoutNull("convId", ConversationId);
            if (Summary != null) jo.AddWithoutNull("summary", Summary.ToJsonObject());
            jo.AddWithoutNull("ownKnown", OwnKnown);
            if (OwnReactions != null) jo.AddWithoutNull("ownReactions", JsonObject.JsonArrayFromStringList(OwnReactions));
            if (ChangedReactions != null) jo.AddWithoutNull("changedReactions", JsonObject.JsonArrayFromStringList(ChangedReactions));
            jo.AddWithoutNull("hasOperations", HasOperations);
            if (Operations != null) jo.AddWithoutNull("operations", JsonObject.JsonArrayFromList(Operations));
            return jo;
        }
    }

    /**
     * \~chinese
     * 批量获取 Reaction V2 摘要的结果条目。
     *
     * \~english
     * Per-message result for fetching Reaction V2 summaries.
     */
    [Preserve]
    public class FetchReactionResultV2 : BaseModel
    {
        public MessageReactionSummaryV2 Summary { get; internal set; }
        public bool HasOwnReactions { get; internal set; }
        public List<string> OwnReactions { get; internal set; }
        public int ErrorCode { get; internal set; }
        public string ErrorDescription { get; internal set; } = "";

        [Preserve]
        internal FetchReactionResultV2() { }

        [Preserve]
        internal FetchReactionResultV2(JSONObject jo) : base(jo) { }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["summary"].IsNull && jo["summary"].IsObject) Summary = ModelHelper.CreateWithJsonObject<MessageReactionSummaryV2>(jo["summary"]);
            if (!jo["hasOwnReactions"].IsNull) HasOwnReactions = jo["hasOwnReactions"].AsBool;
            if (!jo["ownReactions"].IsNull) OwnReactions = List.StringListFromJsonArray(jo["ownReactions"]);
            if (!jo["errorCode"].IsNull) ErrorCode = jo["errorCode"].AsInt;
            if (!jo["errorDescription"].IsNull) ErrorDescription = jo["errorDescription"].Value;
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            if (Summary != null) jo.AddWithoutNull("summary", Summary.ToJsonObject());
            jo.AddWithoutNull("hasOwnReactions", HasOwnReactions);
            if (OwnReactions != null) jo.AddWithoutNull("ownReactions", JsonObject.JsonArrayFromStringList(OwnReactions));
            jo.AddWithoutNull("errorCode", ErrorCode);
            jo.AddWithoutNull("errorDescription", ErrorDescription);
            return jo;
        }
    }

    /**
     * \~chinese
     * 批量获取 Reaction V2 最近操作用户的结果条目。
     *
     * \~english
     * Per-message result for fetching latest users of Reaction V2.
     */
    [Preserve]
    public class FetchReactionLatestUsersResultV2 : BaseModel
    {
        public bool Success { get; internal set; }
        public Dictionary<string, List<string>> LatestUsers { get; internal set; }
        public int ErrorCode { get; internal set; }
        public string ErrorDescription { get; internal set; } = "";

        [Preserve]
        internal FetchReactionLatestUsersResultV2() { }

        [Preserve]
        internal FetchReactionLatestUsersResultV2(JSONObject jo) : base(jo) { }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["success"].IsNull) Success = jo["success"].AsBool;
            if (!jo["latestUsers"].IsNull && jo["latestUsers"].IsObject) LatestUsers = Dictionary.StringListDictionaryFromJsonObject(jo["latestUsers"]);
            if (!jo["errorCode"].IsNull) ErrorCode = jo["errorCode"].AsInt;
            if (!jo["errorDescription"].IsNull) ErrorDescription = jo["errorDescription"].Value;
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("success", Success);
            jo.AddWithoutNull("errorCode", ErrorCode);
            jo.AddWithoutNull("errorDescription", ErrorDescription);
            return jo;
        }
    }
}
