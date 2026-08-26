using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Hanli.UI
{
    /// <summary>
    /// Hierarchy Toast 对象控件. 使用此类调用 Show (及其重载) 和 Hide 方法.
    /// 您可以处理公共静态变量来自定义消息在屏幕上的显示方式,
    /// 但这样做, 您将覆盖所有后续消息的配置.
    /// </summary>
    public class Toast : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        /// <summary>
        /// 声明消息在屏幕上的位置
        /// </summary>
        public enum MessageAnchor { TopLeft, TopCenter, TopRight, Center, BottomLeft, BottomCenter, BottomRight }

        /// <summary>
        /// 消息类型
        /// </summary>
        public enum MessageType { None, Success, Info, Warning, Error }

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
        [Header("默认的消息配置")]
        [Tooltip("用于生成消息的场景内模板。通过 GameObject/UI/Hanli/Toast 创建时会自动配置。")]
        public Transform messagePrefab;

        [Tooltip("倒计时图像将作为计时器显示在消息上")]
        public bool showTimerRender = true;

        [Tooltip("将显示所有消息的最短时间。")]
        public float defaultShowTime = 3;

        [Tooltip("角落的边距 X 和 Y。边距 X 不适用于居中消息。")]
        public Vector2 margin = new Vector2(20, 20);

        [Tooltip("当鼠标光标悬停在 Toast 对象上时停止计时器")]
        public bool stopOnOver = true;

        [Tooltip("单击时隐藏/关闭消息")]
        public bool hideOnClick = true;

        [Tooltip("屏幕上的消息位置")]
        private MessageAnchor anchor = MessageAnchor.TopRight;

        // 运行时状态
        private bool _isStopped = false;
        private bool _isHiding = false;
        private int _messageCounter = 0;
        private CanvasGroup _canvasGroup;
        private RectTransform _rectTransform;

        // 公共属性
        public const float MinimumShowTime = 2;
        public bool HasCanvasGroup => _instance && _instance._canvasGroup != null;
        public static bool isStoped => _instance ? _instance._isStopped : true;

        /// <summary>
        /// 锚点控制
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

        public void OnPointerEnter(PointerEventData eventData)
        {
            // 如果启用了 stopOnOver, 则停止计时器
            if (stopOnOver)
                _isStopped = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            // 如果启用了 stopOnOver, 则恢复计时器
            if (stopOnOver)
                _isStopped = false;
        }
        
        public void OnPointerClick(PointerEventData eventData)
        {
            if (hideOnClick)
                HideInternal();
        }

        #region Public Show Methods
        // 消息文本
        public static void Show(string messageText)
        {
            Instance?.ShowInternal(messageText, Instance.defaultShowTime, MessageType.Info);
        }

        // 文本和计时器
        public static void Show(string messageText, float timerInSeconds)
        {
            Instance?.ShowInternal(messageText, timerInSeconds, MessageType.Info);
        }

        // 文本和图标
        public static void Show(string messageText, MessageType type)
        {
            Instance?.ShowInternal(messageText, Instance.defaultShowTime, type);
        }

        // 完整参数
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
            Hide();

            // 如果未提供 timerInSeconds, 则将其设置为默认的 minimumMessageTime
            if (timerInSeconds <= -1)
                timerInSeconds = defaultShowTime;

            // 实例化场景内消息模板并进行配置
            Transform message = Instantiate(messagePrefab, transform);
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

            Image background = message.Find("Background")?.GetComponent<Image>();
            Transform icons = message.Find("Icons");
            Image timer = message.Find("Timer")?.GetComponent<Image>();

            if (background == null)
            {
                Debug.LogError("Toast: No Background Image found on message prefab.");
                Destroy(message.gameObject);
                return;
            }

            // 在屏幕上配置新消息
            SetText(textComponent, messageText);
            SetMessageIcon(icons, type, background, textComponent);
            SetupInvokeMessage(message, timer, timerInSeconds);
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

        private void SetMessageIcon(Transform icons, MessageType type, Image background, Component textComponent)
        {
            // 如果类型不为无
            if (type != MessageType.None && icons != null)
            {
                var iconName = type.ToString();
                var iconTransform = icons.Find(iconName);
                if (iconTransform != null)
                {
                    Image selectedIcon = iconTransform.GetComponent<Image>();
                    if (selectedIcon != null)
                        selectedIcon.enabled = true;
                }
            }
            // 如果类型为无, 则需要调整整个消息以删除背景中的多余空间
            else if (icons != null)
            {
                RectTransform iconRect = icons.GetChild(0)?.GetComponent<RectTransform>();
                if (iconRect != null)
                {
                    float iconSize = iconRect.sizeDelta.x;
                    Vector2 backgroundSize = background.rectTransform.sizeDelta;
                    backgroundSize = new Vector2(backgroundSize.x - iconSize - iconSize / 2, backgroundSize.y);
                    background.rectTransform.sizeDelta = backgroundSize;

                    // 调整文本位置
                    if (textComponent is TextMeshProUGUI tmpText)
                    {
                        tmpText.rectTransform.sizeDelta *= 0.90f;
                        tmpText.rectTransform.anchoredPosition = Vector2.zero;
                    }
                    else if (textComponent is Text uiText)
                    {
                        uiText.rectTransform.sizeDelta *= 0.90f;
                        uiText.rectTransform.anchoredPosition = Vector2.zero;
                    }
                }
            }
        }

        private void SetupInvokeMessage(Transform message, Image timer, float timerInSeconds)
        {
            ToastMessage toastNotificationMessage = message.GetComponent<ToastMessage>();
            if (toastNotificationMessage != null && timer != null)
            {
                toastNotificationMessage.timerRectTransform = timer.rectTransform;
                toastNotificationMessage.messageTime = timerInSeconds;

                if (timer != null)
                {
                    timer.enabled = showTimerRender && timerInSeconds > 0;
                }
            }
        }

        private void SetMessagePositionOnScreen(Image background, Transform message)
        {
            Vector2 backgroundSize = background.rectTransform.sizeDelta;
            _rectTransform.sizeDelta = backgroundSize;
            message.GetComponent<RectTransform>().sizeDelta = backgroundSize;

            switch (anchor)
            {
                case MessageAnchor.TopLeft:
                    _rectTransform.anchorMax = new Vector2(0, 1);
                    _rectTransform.anchorMin = new Vector2(0, 1);
                    _rectTransform.anchoredPosition = new Vector2(margin.x, -backgroundSize.y - margin.y);
                    break;
                case MessageAnchor.TopRight:
                    _rectTransform.anchorMax = new Vector2(1, 1);
                    _rectTransform.anchorMin = new Vector2(1, 1);
                    _rectTransform.anchoredPosition = new Vector2(-backgroundSize.x - margin.x, -backgroundSize.y - margin.y);
                    break;
                case MessageAnchor.TopCenter:
                    _rectTransform.anchorMax = new Vector2(0.5f, 1);
                    _rectTransform.anchorMin = new Vector2(0.5f, 1);
                    _rectTransform.anchoredPosition = new Vector2(-backgroundSize.x / 2, -backgroundSize.y - margin.y);
                    break;
                case MessageAnchor.BottomLeft:
                    _rectTransform.anchorMax = new Vector2(0, 0);
                    _rectTransform.anchorMin = new Vector2(0, 0);
                    _rectTransform.anchoredPosition = new Vector2(margin.x, margin.y);
                    break;
                case MessageAnchor.BottomCenter:
                    _rectTransform.anchorMax = new Vector2(0.5f, 0);
                    _rectTransform.anchorMin = new Vector2(0.5f, 0);
                    _rectTransform.anchoredPosition = new Vector2(-backgroundSize.x / 2, margin.y);
                    break;
                case MessageAnchor.BottomRight:
                    _rectTransform.anchorMax = new Vector2(1, 0);
                    _rectTransform.anchorMin = new Vector2(1, 0);
                    _rectTransform.anchoredPosition = new Vector2(-backgroundSize.x - margin.x, margin.y);
                    break;
                default: // 中心
                    _rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                    _rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                    _rectTransform.anchoredPosition = new Vector2(-backgroundSize.x / 2, -backgroundSize.y / 2);
                    break;
            }
        }

        // "HIDE"无非就是销毁屏幕上的对象。此函数可以随时调用
        public static void Hide()
        {
            Instance?.HideInternal();
        }

        private void HideInternal()
        {
            if (transform.childCount <= 0)
                return;

            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Transform child = transform.GetChild(i);
                if (child.gameObject.activeSelf)
                    Destroy(child.gameObject);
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
