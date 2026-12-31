using System;
using System.IO;

namespace UnityEngine
{
    public class Object { public static void DontDestroyOnLoad(Object target) { } }
    public class Component : Object { }
    public class Behaviour : Component { }
    public class MonoBehaviour : Behaviour { }
    public class GameObject : Object
    {
        public GameObject(string name) { }
        public T AddComponent<T>() where T : Component, new() => new T();
    }
    public static class Debug
    {
        public static void Log(object msg) { Console.WriteLine("[UNITY] " + msg); }
        public static void LogWarning(object msg) { Console.WriteLine("[UNITY-WARN] " + msg); }
        public static void LogError(object msg) { Console.WriteLine("[UNITY-ERR] " + msg); }
    }
    public static class Application
    {
        public static string persistentDataPath => Path.Combine(Path.GetTempPath(), "unity-530-demo-data");
    }
    namespace Scripting
    {
        public class PreserveAttribute : Attribute { }
    }
}

namespace UnityEditor
{
    public enum PlayModeStateChange { EnteredEditMode, ExitingEditMode, EnteredPlayMode, ExitingPlayMode }
    public static class EditorApplication
    {
        public static event Action<PlayModeStateChange> playModeStateChanged;
        public static event Func<bool> wantsToQuit;
        public static void LockReloadAssemblies() { }
        public static void UnlockReloadAssemblies() { }
    }
}

namespace AOT
{
    public class MonoPInvokeCallbackAttribute : Attribute
    {
        public MonoPInvokeCallbackAttribute(Type type) { }
    }
}

namespace AgoraChat
{
    public static class DemoBridge
    {
        public static void PumpCallbacks()
        {
#if !_WIN32
            while (CallbackQueue_UnityMode.Instance().DeQueue() is Action action)
            {
                action();
            }
#endif
        }

        public static void ShutdownNative()
        {
            SDKClient.Instance.ClearResource();
            CWrapperNative.UnInit();
        }
    }
}
