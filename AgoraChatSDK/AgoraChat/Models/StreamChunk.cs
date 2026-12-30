using AgoraChat.SimpleJSON;
#if !_WIN32
using UnityEngine.Scripting;
#endif

namespace AgoraChat
{
    /**
     * \~chinese
     * 流式消息分片信息。
     *
     * \~english
     * Stream message chunk information.
     */
    [Preserve]
    public class StreamChunk : BaseModel
    {
        public StreamStatus Status { get; internal set; } = StreamStatus.Start;
        public bool IsCompleted { get; internal set; }
        public uint SequenceNumber { get; internal set; }
        public uint ErrorCode { get; internal set; }
        public int FinishReason { get; internal set; }
        public string Chunk { get; internal set; } = "";
        public string CustomType { get; internal set; } = "";

        [Preserve]
        internal StreamChunk() { }

        [Preserve]
        internal StreamChunk(string jsonString) : base(jsonString) { }

        [Preserve]
        internal StreamChunk(JSONObject jsonObject) : base(jsonObject) { }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["status"].IsNull) Status = (StreamStatus)jo["status"].AsInt;
            if (!jo["isCompleted"].IsNull) IsCompleted = jo["isCompleted"].AsBool;
            if (!jo["sequenceNumber"].IsNull) SequenceNumber = (uint)jo["sequenceNumber"].AsInt;
            if (!jo["errorCode"].IsNull) ErrorCode = (uint)jo["errorCode"].AsInt;
            if (!jo["finishReason"].IsNull) FinishReason = jo["finishReason"].AsInt;
            if (!jo["chunk"].IsNull) Chunk = jo["chunk"].Value;
            if (!jo["customType"].IsNull) CustomType = jo["customType"].Value;
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("status", (int)Status);
            jo.AddWithoutNull("isCompleted", IsCompleted);
            jo.AddWithoutNull("sequenceNumber", (int)SequenceNumber);
            jo.AddWithoutNull("errorCode", (int)ErrorCode);
            jo.AddWithoutNull("finishReason", FinishReason);
            jo.AddWithoutNull("chunk", Chunk);
            jo.AddWithoutNull("customType", CustomType);
            return jo;
        }
    }
}
