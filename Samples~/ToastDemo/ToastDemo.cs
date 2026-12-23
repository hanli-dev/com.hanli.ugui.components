using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem.UI;
#endif

namespace Hanli.UI.Samples
{
    /// <summary>演示不同类型和显示时长的提示消息。</summary>
    public sealed class ToastDemo : MonoBehaviour
    {
        private void Awake()
        {
            var events = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            events.AddComponent<InputSystemUIInputModule>();
#else
            events.AddComponent<StandaloneInputModule>();
#endif
        }

        private void Start()
        {
            Toast.Show("Your changes have been saved.", Toast.MessageType.Success);
        }

        /// <summary>根据按钮名称展示对应的消息。</summary>
        /// <param name="action">按钮名称。</param>
        public void Preview(string action)
        {
            switch (action)
            {
                case "Success": Toast.Show("Your changes have been saved.", Toast.MessageType.Success); break;
                case "Info": Toast.Show("A new version is available."); break;
                case "Warning": Toast.Show("Storage is almost full.", Toast.MessageType.Warning); break;
                case "Error": Toast.Show("Upload failed. Please try again.", Toast.MessageType.Error); break;
                case "Plain": Toast.Show("Link copied to clipboard.", Toast.MessageType.None); break;
                case "Persistent": Toast.Show("Click this message to dismiss it.", 0f, Toast.MessageType.Info); break;
                case "Dismiss": Toast.Hide(); break;
            }
        }
    }
}
