using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Hanli.UI
{
    /// <summary>
    /// 用于微调Slider值的组件
    /// </summary>
    [RequireComponent(typeof(Slider))]
    public class FineTuneSlider : MonoBehaviour, IPointerClickHandler
    {
        [Header("Fine Tune Settings")]
        [SerializeField]
        private int stepIndex = 0; // 步长索引
        public float fineTuneStep => Mathf.Pow(10, stepIndex);
        [SerializeField] private Button decreaseButton;
        [SerializeField] private Button increaseButton;
        [SerializeField] private Text text;

        private Slider slider;

        private static FineTuneSlider current;

        private void Awake()
        {
            slider = GetComponent<Slider>();

            // 确保按钮已分配
            if (decreaseButton == null || increaseButton == null)
            {
                Debug.LogError("FineTuneSlider: Decrease or Increase button not assigned!");
                return;
            }

            // 添加按钮点击事件
            decreaseButton.onClick.AddListener(DecreaseStep);
            increaseButton.onClick.AddListener(IncreaseStep);
        }

        private void OnDestroy()
        {
            // 移除事件监听
            if (decreaseButton != null)
                decreaseButton.onClick.RemoveListener(DecreaseStep);
            if (increaseButton != null)
                increaseButton.onClick.RemoveListener(IncreaseStep);
        }

        IEnumerator Start()
        {
            yield return new WaitForEndOfFrame(); // 等待一帧以确保Slider已初始化
            UpdateMinMaxValues();
            UpdateLabel();
        }

        void Update()
        {
            if (current == this && slider.interactable)
            {
                if (Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.KeypadPlus))
                {
                    slider.value += fineTuneStep / 10;
                }
                else if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus))
                {
                    slider.value -= fineTuneStep / 10;
                }
            }
        }

        public void DecreaseStep()
        {
            stepIndex = Mathf.Clamp(stepIndex + 1, -6, 6);
            UpdateMinMaxValues();
            current = this; // 更新当前实例
            UpdateLabel();
        }

        public void IncreaseStep()
        {
            stepIndex = Mathf.Clamp(stepIndex - 1, -6, 6);
            UpdateMinMaxValues();
            current = this; // 更新当前实例
            UpdateLabel();
        }

        private void UpdateMinMaxValues()
        {
            slider.minValue = slider.value - fineTuneStep;
            slider.maxValue = slider.value + fineTuneStep;
        }

        private void UpdateLabel()
        {
            decreaseButton.GetComponentInChildren<Text>().text = $"e{stepIndex + 1:+#;-#;0}";
            increaseButton.GetComponentInChildren<Text>().text = $"e{stepIndex - 1:+#;-#;0}";
            if (text != null)
            {
                text.text = $"[{slider.minValue}-{slider.maxValue}] Step: e{stepIndex:+#;-#;0}";
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            current = this; // 设置当前实例为被点击的实例
        }

    }
}