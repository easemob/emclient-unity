using AgoraChat.SimpleJSON;
#if !_WIN32
using UnityEngine.Scripting;
#endif

namespace AgoraChat
{
    /**
     * \~chinese
     * 音频文件转文字的参数配置。
     *
     * \~english
     * Audio parameters for voice-file-to-text conversion.
     */
    [Preserve]
    public class AudioParams : BaseModel
    {
        /**
         * \~chinese
         * 音频格式（如 "amr"、"wav"、"pcm"、"mp3"）。
         *
         * \~english
         * Audio format (e.g., "amr", "wav", "pcm", "mp3").
         */
        public string Format = "";

        /**
         * \~chinese
         * 采样率（单位 Hz，如 8000、16000）。
         *
         * \~english
         * Sample rate in Hz (e.g., 8000, 16000).
         */
        public int SampleRate = 0;

        /**
         * \~chinese
         * 位深度（如 16）。
         *
         * \~english
         * Bits per sample (e.g., 16).
         */
        public int BitsPerSample = 0;

        /**
         * \~chinese
         * 声道数（如 1、2）。
         *
         * \~english
         * Number of audio channels (e.g., 1, 2).
         */
        public int Channels = 0;

        [Preserve]
        public AudioParams(string format = "", int sampleRate = 0, int bitsPerSample = 0, int channels = 0)
        {
            Format = format ?? "";
            SampleRate = sampleRate;
            BitsPerSample = bitsPerSample;
            Channels = channels;
        }

        [Preserve]
        internal AudioParams(string jsonString) : base(jsonString) { }

        [Preserve]
        internal AudioParams(JSONObject jsonObject) : base(jsonObject) { }

        internal override void FromJsonObject(JSONObject jo)
        {
            if (jo == null || jo.IsNull) return;
            if (!jo["format"].IsNull) Format = jo["format"].Value;
            if (!jo["sampleRate"].IsNull) SampleRate = jo["sampleRate"].AsInt;
            if (!jo["bitsPerSample"].IsNull) BitsPerSample = jo["bitsPerSample"].AsInt;
            if (!jo["channels"].IsNull) Channels = jo["channels"].AsInt;
        }

        internal override JSONObject ToJsonObject()
        {
            JSONObject jo = new JSONObject();
            jo.AddWithoutNull("format", Format ?? "");
            jo.AddWithoutNull("sampleRate", SampleRate);
            jo.AddWithoutNull("bitsPerSample", BitsPerSample);
            jo.AddWithoutNull("channels", Channels);
            return jo;
        }
    }
}
