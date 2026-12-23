using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Hanli.UI
{
    /// <summary>管理场景中的单条提示消息。</summary>
    public class Toast : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        /// <summary>
        /// 声明消息在屏幕上的位置
        /// </summary>
        public enum MessageAnchor
        {
            /// <summary>左上。</summary>
            TopLeft,
            /// <summary>顶部居中。</summary>
            TopCenter,
            /// <summary>右上。</summary>
            TopRight,
            /// <summary>居中。</summary>
            Center,
            /// <summary>左下。</summary>
            BottomLeft,
            /// <summary>底部居中。</summary>
            BottomCenter,
            /// <summary>右下。</summary>
            BottomRight
        }

        /// <summary>
        /// 消息类型
        /// </summary>
        public enum MessageType
        {
            /// <summary>无图标。</summary>
            None,
            /// <summary>成功。</summary>
            Success,
            /// <summary>信息。</summary>
            Info,
            /// <summary>警告。</summary>
            Warning,
            /// <summary>错误。</summary>
            Error
        }

        #region Singleton Instance
        private static Toast _instance;
        internal static Toast Instance
        {
            get
            {
                if (_instance == null)
                {
                    Debug.LogError("Toast instance not found in the scene. Please add a Toast object to your scene.");
                }
                return _instance;
            }
        }
        #endregion

        // 可在 Unity 编辑器中配置的默认消息模板
        /// <summary>场景内的消息模板。</summary>
        [Header("默认的消息配置")]
        [Tooltip("用于生成消息的场景内模板。通过 GameObject/UI/Hanli/Toast 创建时会自动配置。")]
        public Transform messagePrefab;

        /// <summary>默认显示秒数。</summary>
        [Tooltip("默认显示秒数，零表示常驻。")]
        public float defaultShowTime = 3;

        [SerializeField, Tooltip("消息相对于父容器的默认位置。")]
        private MessageAnchor anchor = MessageAnchor.TopRight;

        /// <summary>消息与画布边缘的间距。</summary>
        [Tooltip("相对父容器边缘的距离，居中的方向忽略边距。")]
        public Vector2 margin = new Vector2(20, 20);

        /// <summary>悬停时暂停自动关闭。</summary>
        [Tooltip("当鼠标光标悬停在 Toast 对象上时停止自动关闭倒计时")]
        public bool stopOnOver = true;

        /// <summary>点击时关闭消息。</summary>
        [Tooltip("单击时隐藏/关闭消息")]
        public bool hideOnClick = true;

        // 运行时状态
        private bool _isStopped = false;
        private bool _isHiding = false;
        private int _messageCounter = 0;
        private Transform _currentMessage;
        private CanvasGroup _canvasGroup;
        private RectTransform _rectTransform;

        // 公共属性
        /// <summary>备用显示时长。</summary>
        public const float MinimumShowTime = 2;
        /// <summary>是否支持淡入淡出。</summary>
        public bool HasCanvasGroup => _instance && _instance._canvasGroup != null;
        /// <summary>是否暂停自动关闭。</summary>
        public static bool isStoped => _instance ? _instance._isStopped : true;

        /// <summary>
        /// 获取或设置后续消息的显示位置。
        /// </summary>
        public static MessageAnchor Anchor { get => _instance.anchor; set => _instance.anchor = value; }

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;

            // 初始化组件引用
            _rectTransform = GetComponent<RectTransform>();
            _canvasGroup = GetComponent<CanvasGroup>();

            // 设置 toastNotification 对象以在任何环境中正常工作
            SetupToastObject();
        }

        private void OnDestroy()
        {
            if (_instance == this)
                _instance = null;
        }

        private void SetupToastObject()
        {
            // 设置 RectTransform 的定位属性
            _rectTransform.anchorMin = Vector2.zero;
            _rectTransform.anchorMax = Vector2.zero;
            _rectTransform.pivot = Vector2.zero;
            _rectTransform.anchoredPosition = Vector2.zero;
        }

        private void FixedUpdate()
        {
            // FixedUpdate 仅用于以淡入淡出的动画方式显示/隐藏消息。
            if (_canvasGroup == null)
                return;

            // 隐藏效果过程
            if (_isHiding)
            {
                _canvasGroup.alpha -= 0.08f;
                if (_canvasGroup.alpha < 0.01f)
                {
                    // 完全隐藏后, 调用 Hide 函数以关闭消息
                    Hide();
                    _isHiding = false;
                }
            }
            // 显示消息过程
            else if (_canvasGroup.alpha < 1)
            {
                _canvasGroup.alpha += 0.05f;
            }
        }

        /// <summary>悬停时暂停自动关闭。</summary>
        /// <param name="eventData">指针事件。</param>
        public void OnPointerEnter(PointerEventData eventData)
        {
            // 如果启用了 stopOnOver, 则停止自动关闭倒计时
            if (stopOnOver)
                _isStopped = true;
        }

        /// <summary>离开时恢复自动关闭。</summary>
        /// <param name="eventData">指针事件。</param>
        public void OnPointerExit(PointerEventData eventData)
        {
            // 如果启用了 stopOnOver, 则恢复自动关闭倒计时
            if (stopOnOver)
                _isStopped = false;
        }

        /// <summary>按配置处理点击关闭。</summary>
        /// <param name="eventData">指针事件。</param>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (hideOnClick)
                HideInternal();
        }

        #region Public Show Methods
        /// <summary>显示默认提示。</summary>
        /// <param name="messageText">提示文本。</param>
        public static void Show(string messageText)
        {
            Instance?.ShowInternal(messageText, Instance.defaultShowTime, MessageType.Info);
        }

        /// <summary>按指定时长显示提示。</summary>
        /// <param name="messageText">提示文本。</param>
        /// <param name="timerInSeconds">显示秒数。</param>
        public static void Show(string messageText, float timerInSeconds)
        {
            Instance?.ShowInternal(messageText, timerInSeconds, MessageType.Info);
        }

        /// <summary>显示指定类型的提示。</summary>
        /// <param name="messageText">提示文本。</param>
        /// <param name="type">消息类型。</param>
        public static void Show(string messageText, MessageType type)
        {
            Instance?.ShowInternal(messageText, Instance.defaultShowTime, type);
        }

        /// <summary>按指定类型和时长显示提示。</summary>
        /// <param name="messageText">提示文本。</param>
        /// <param name="timerInSeconds">显示秒数。</param>
        /// <param name="type">消息类型。</param>
        public static void Show(string messageText, float timerInSeconds, MessageType type)
        {
            Instance?.ShowInternal(messageText, timerInSeconds, type);
        }
        #endregion

        private void ShowInternal(string messageText, float timerInSeconds, MessageType type)
        {
            if (messagePrefab == null)
            {
                Debug.LogError("Toast: 未配置消息模板。请通过 GameObject/UI/Hanli/Toast 创建组件，或手动指定 messagePrefab。");
                return;
            }

            // 隐藏任何现有消息
            HideInternal();

            if (timerInSeconds <= -1)
                timerInSeconds = defaultShowTime;

            // 实例化场景内消息模板并进行配置
            Transform message = Instantiate(messagePrefab, transform);
            _currentMessage = message;
            message.gameObject.SetActive(true);
            message.name = $"Message {_messageCounter++}";

            if (_canvasGroup != null)
                _canvasGroup.alpha = 0; // 使用零 alpha (不可见) 进行实例化

            // 获取文本组件（支持 TextMeshProUGUI 和 UnityEngine.UI.Text）
            Component textComponent = GetTextComponent(message.Find("Text"));
            if (textComponent == null)
            {
                Debug.LogError("Toast: No text component found on message prefab. Make sure there is a TextMeshProUGUI or Text component.");
                Destroy(message.gameObject);
                return;
            }

            RectTransform background = message.Find("Background") as RectTransform;
            Transform icons = message.Find("Icons");
            if (background == null)
            {
                Debug.LogError("Toast: No Background found on message prefab.");
                Destroy(message.gameObject);
                return;
            }

            // 在屏幕上配置新消息
            SetText(textComponent, messageText);
            SetMessageIcon(icons, type, background, textComponent);
            if (message.TryGetComponent(out ToastMessage notification))
                notification.messageTime = timerInSeconds < 0 ? MinimumShowTime : timerInSeconds;
            SetMessagePositionOnScreen(background, message);
        }

        private Component GetTextComponent(Transform textTransform)
        {
            if (textTransform == null)
                return null;

            // 首先尝试获取 TextMeshProUGUI
            var tmpText = textTransform.GetComponent<TextMeshProUGUI>();
            if (tmpText != null)
                return tmpText;

            // 如果找不到，尝试获取 UnityEngine.UI.Text
            var uiText = textTransform.GetComponent<Text>();
            if (uiText != null)
                return uiText;

            return null;
        }

        private void SetText(Component textComponent, string messageText)
        {
            if (textComponent is TextMeshProUGUI tmpText)
            {
                tmpText.text = messageText;
                tmpText.alignment = anchor == MessageAnchor.Center ?
                    TextAlignmentOptions.Center : TextAlignmentOptions.MidlineLeft;
            }
            else if (textComponent is Text uiText)
            {
                uiText.text = messageText;
                uiText.alignment = anchor == MessageAnchor.Center ?
                    TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            }
        }

        private void SetMessageIcon(Transform icons, MessageType type, RectTransform background, Component textComponent)
        {
            Transform icon = type == MessageType.None ? null : icons?.Find(type.ToString());
            if (icon != null && icon.TryGetComponent(out Image image))
            {
                image.enabled = true;
                return;
            }

            if (icons == null || icons.childCount == 0)
                return;

            RectTransform text = (RectTransform)textComponent.transform;
            background.sizeDelta -= new Vector2(text.anchoredPosition.x * 2f, 0f);
            text.anchoredPosition = new Vector2(0f, text.anchoredPosition.y);
        }

        private void SetMessagePositionOnScreen(RectTransform background, Transform message)
        {
            Vector2 backgroundSize = background.sizeDelta;
            _rectTransform.sizeDelta = backgroundSize;
            message.GetComponent<RectTransform>().sizeDelta = backgroundSize;

            _rectTransform.anchorMin = _rectTransform.anchorMax = AnchorPoint;
            _rectTransform.anchoredPosition = GetOffset(backgroundSize);
        }

        private Vector2 AnchorPoint => anchor switch
        {
            MessageAnchor.TopLeft => Vector2.up,
            MessageAnchor.TopCenter => new Vector2(0.5f, 1),
            MessageAnchor.TopRight => Vector2.one,
            MessageAnchor.BottomLeft => Vector2.zero,
            MessageAnchor.BottomCenter => new Vector2(0.5f, 0),
            MessageAnchor.BottomRight => Vector2.right,
            _ => Vector2.one * 0.5f
        };

        private Vector2 GetOffset(Vector2 size)
        {
            // 根节点以左下角为轴心，居中方向不应用边距。
            return Vector2.Scale(Vector2.one - 2f * AnchorPoint, margin)
                - Vector2.Scale(AnchorPoint, size);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (Application.isPlaying || !messagePrefab || !(transform.parent is RectTransform parent)
                || !(messagePrefab.Find("Background") is RectTransform background))
                return;

            Vector2 size = background.sizeDelta;
            Vector2 center = Rect.NormalizedToPoint(parent.rect, AnchorPoint) + GetOffset(size) + size * 0.5f;
            Matrix4x4 matrix = Gizmos.matrix;
            Color color = Gizmos.color;
            Gizmos.matrix = parent.localToWorldMatrix;
            Gizmos.color = new Color(0.3f, 0.8f, 1f);
            Gizmos.DrawWireCube(center, size);
            Gizmos.color = color;
            Gizmos.matrix = matrix;
        }
#endif

        /// <summary>立即关闭当前消息。</summary>
        public static void Hide()
        {
            Instance?.HideInternal();
        }

        private void HideInternal()
        {
            _isHiding = false;
            _isStopped = false;
            if (_currentMessage != null)
            {
                _currentMessage.gameObject.SetActive(false);
                Destroy(_currentMessage.gameObject);
                _currentMessage = null;
            }
        }

        /// <summary>
        /// 用于淡出效果的公共方法
        /// </summary>
        public static void StartHiding()
        {
            if (!Instance) return;
            if (Instance.HasCanvasGroup)
                Instance._isHiding = true;
            else
                Hide();
        }

    }
}
