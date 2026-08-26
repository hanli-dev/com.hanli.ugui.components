using UnityEngine;

namespace Hanli.UI
{
    /// <summary>
    /// 在 Toast 层次结构中创建的消息的控件。
    /// 可以访问此类的控件, 但建议不要这样做, 因为它是直接由类 Toast 操作的。
    /// </summary>
    public class ToastMessage : MonoBehaviour
    {
        [HideInInspector]
        public float messageTime; // 接收此消息应在屏幕上显示的时间
        [HideInInspector]
        public RectTransform timerRectTransform; // 接收计时器渲染组件

        // 此类中用于使一切正常工作的变量
        private float initialWidth;
        private float timeElapsed;


        void Start()
        {
            messageTime = messageTime <= -1 ? Toast.MinimumShowTime : messageTime;

            RectTransform messageRect = transform.parent.GetComponent<RectTransform>();
            timerRectTransform.sizeDelta = new Vector2(messageRect.sizeDelta.x, messageRect.sizeDelta.y * 0.07f);

            // 重置消息在画布上的位置, 以使其正确定位在应在的位置
            timerRectTransform.anchorMin = new Vector2(1, 1);
            timerRectTransform.anchorMax = new Vector2(1, 1);
            timerRectTransform.pivot = new Vector2(1, 1);
            timerRectTransform.anchoredPosition = Vector3.zero;

            initialWidth = timerRectTransform.sizeDelta.x;
        }


        // 您可以将 FixedUpdate 更改为 Update。但我建议保持这种方式以减少处理消耗
        void FixedUpdate()
        {

            // FixedUpdate 在这里基本上通过检查消息是否超时来工作,
            // 然后调用 Toast Hide 命令

            if (Toast.isStoped == true)
                return;

            // 检查无限消息
            if (messageTime != 0)
            {
                if (timeElapsed > messageTime)
                {
                    Toast.StartHiding();
                }

                timeElapsed += Time.deltaTime;

                RenderTimer();
            }

        }

        /// <summary>
        /// 在消息上方的屏幕上渲染递减的计时器矩形
        /// </summary>
        void RenderTimer()
        {
            // 计算剩余时间相对于总时间的百分比
            float remainingTimePercentage = Mathf.Clamp01(1f - (timeElapsed / messageTime));

            // 根据剩余时间的百分比计算新的计时器宽度
            float newWidth = initialWidth * remainingTimePercentage;
            timerRectTransform.sizeDelta = new Vector2(newWidth, timerRectTransform.sizeDelta.y);
        }

    }
}
