using AgoraChat.SimpleJSON;
#if !_WIN32
using UnityEngine.Scripting;
#endif

namespace AgoraChat
{
    /**
     * \~chinese
     * 联系人信息。
     *
     * \~english
     * The contactor information class.
     */
    [Preserve]
    public class Contact : BaseModel

    {
        /**
         * \~chinese
         * 联系人ID。
         *
         * \~english
         * The contactor ID.
         *
         */
        public string UserId { get; private set; }

        /**
         * \~chinese
         * 联系人备注。
         *
         * \~english
         * The remark or contactor.
         * 
         */
        public string Remark { get; private set; }

        /**
         * \~chinese
         * 联系人关系创建时间戳（毫秒）。
         *
         * \~english
         * Timestamp when the contact was created, in milliseconds.
         */
        public long CreatedAt { get; private set; }

        /**
         * \~chinese
         * 联系人信息最后更新时间戳（毫秒）。
         *
         * \~english
         * Timestamp when the contact was last updated, in milliseconds.
         */
        public long UpdatedAt { get; private set; }

        [Preserve]
        internal Contact() { }

        [Preserve]
        internal Contact(string jsonString) : base(jsonString) { }

        [Preserve]
        internal Contact(JSONObject jsonObject) : base(jsonObject) { }

        internal override void FromJsonObject(JSONObject jsonObject)
        {
            UserId = jsonObject["userId"];
            Remark = jsonObject["remark"];
            if (!jsonObject["createdAt"].IsNull) CreatedAt = (long)jsonObject["createdAt"].AsDouble;
            if (!jsonObject["updatedAt"].IsNull) UpdatedAt = (long)jsonObject["updatedAt"].AsDouble;
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("userId", UserId);
            jo.AddWithoutNull("remark", Remark);
            jo.AddWithoutNull("createdAt", CreatedAt);
            jo.AddWithoutNull("updatedAt", UpdatedAt);
            return jo;
        }
    }
}