using UnityEngine;

namespace Hanli.UI
{
    /// <summary>在消息显示指定时长后触发淡出。</summary>
    public class ToastMessage : MonoBehaviour
    {
        /// <summary>消息显示秒数，零表示常驻。</summary>
        [HideInInspector] public float messageTime;

        private float elapsed;

        private void Update()
        {
            if (messageTime == 0 || Toast.isStoped)
                return;

            elapsed += Time.deltaTime;
            if (elapsed >= messageTime)
            {
                enabled = false;
                Toast.StartHiding();
            }
        }
    }
}
