using UnityEngine;

namespace Hanli.UI
{
    /// <summary>
    /// UI显示控制脚本，允许通过快捷键切换UI的可见性。
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    public class UIVisibleCtrl : MonoBehaviour
    {
        private Canvas canvas;
        void Start()
        {
            canvas = GetComponent<Canvas>();
        }

        void Update()
        {
            // 按下 Ctrl + H 切换UI显示状态
            if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.H))
            {
                canvas.enabled = !canvas.enabled;
            }
        }
    }
}
