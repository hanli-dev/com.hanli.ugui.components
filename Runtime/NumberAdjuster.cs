using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Hanli.UI
{
    /// <summary>
    /// 提供输入框、步长按钮和数值变化事件的数字调节组件。
    /// </summary>
    public class NumberAdjuster : MonoBehaviour
    {
        [SerializeField]
        private float value = 0f;
        [SerializeField]
        private InputField inputField;
        [SerializeField]
        private Button decreaseButton;
        [SerializeField]
        private Button increaseButton;
        [SerializeField]
        private float step = 0.0001f;
        [SerializeField]
        private Text stepLabel;
        [SerializeField]
        private Text step10PercentLabel;
        public UnityEvent<float> onValueChanged;
        public float Value
        {
            get => value;
            set
            {
                this.value = value;
                if (inputField != null)
                {
                    inputField.text = value.ToString("F6");
                }
                onValueChanged?.Invoke(value);
            }
        }

        public float Step
        {
            get => step;
            set
            {
                step = value;
                if (stepLabel != null)
                {
                    stepLabel.text = value.ToString();
                }
                if (step10PercentLabel != null)
                {
                    step10PercentLabel.text = (value * 0.1f).ToString();
                }
            }
        }

        void Start()
        {
            if (inputField == null)
            {
                inputField = GetComponent<InputField>();
            }
            if (inputField == null)
            {
                Debug.LogError("NumberAdjuster: InputField not assigned!");
                return;
            }
            inputField.text = value.ToString("F6");
            inputField.contentType = InputField.ContentType.DecimalNumber;
            inputField.onEndEdit.AddListener((string text) =>
            {
                if (float.TryParse(text, out float newValue))
                {
                    Value = newValue;
                }
                else
                {
                    // 如果解析失败，恢复为当前值
                    inputField.text = value.ToString("F6");
                }
            });

            decreaseButton.onClick.AddListener(() =>
            {
                AddValue(-step);
            });
            increaseButton.onClick.AddListener(() =>
            {
                AddValue(step);
            });

            Step = step; // 初始化步长标签
        }

        /// <summary>
        /// 增加指定的浮点数值，如果按下 Shift 键，则增加的值delta会乘以10，如果按下 Ctrl 键，则增加的值delta会除以10
        /// </summary>
        /// <param name="delta">要增加的浮点数值</param>
        public void AddValue(float delta)
        {
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            {
                delta *= 10f;
            }
            else if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
            {
                delta *= 0.1f;
            }
            Value += delta;
        }

        /// <summary>
        /// 加十分之一步长
        /// </summary>
        public void AddStep10Percent()
        {
            AddValue(step * 0.1f);
        }

        /// <summary>
        /// 减十分之一步长
        /// </summary>
        public void SubtractStep10Percent()
        {
            AddValue(-step * 0.1f);
        }
    }
}
