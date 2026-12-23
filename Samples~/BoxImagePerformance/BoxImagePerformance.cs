using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

namespace Hanli.UI.Samples
{
    /// <summary>展示 100 个圆角图形并统计静态和动画模式下的帧耗时。</summary>
    public sealed class BoxImagePerformance : MonoBehaviour
    {
        [SerializeField] private BoxImage[] boxes;
        [SerializeField] private Button animationButton;
        [SerializeField] private Text animationLabel;
        [SerializeField] private Text titleLabel;
        [SerializeField] private Text statsLabel;
        private float[] initialRadii;
        private bool animate;
        private float elapsed;
        private int frames;

        private void Awake()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            // 仅启用新版输入系统时，替换示例场景自带的旧输入模块。
            var legacy = FindObjectOfType<StandaloneInputModule>();
            if (legacy && legacy.gameObject.scene == gameObject.scene)
            {
                legacy.enabled = false;
                legacy.gameObject.AddComponent<InputSystemUIInputModule>();
            }
#endif
            titleLabel.text = $"Box Image    /    {boxes.Length} visible";
            initialRadii = new float[boxes.Length];
            for (int i = 0; i < boxes.Length; i++)
                initialRadii[i] = boxes[i].Radius;
        }

        private void OnEnable() => animationButton.onClick.AddListener(ToggleAnimation);

        private void OnDisable() => animationButton.onClick.RemoveListener(ToggleAnimation);

        private void ToggleAnimation()
        {
            animate = !animate;
            animationLabel.text = animate ? "Stop animation    [Space]" : "Animate radius    [Space]";
            if (!animate)
                for (int i = 0; i < boxes.Length; i++)
                    boxes[i].Radius = initialRadii[i];
            frames = 0;
            elapsed = 0;
            statsLabel.text = "Sampling...";
        }

        private void Update()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Space)) ToggleAnimation();
#elif ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) ToggleAnimation();
#endif
            if (animate)
            {
                float phase = Time.unscaledTime * 2;
                for (int i = 0; i < boxes.Length; i++)
                    boxes[i].Radius = 17 + 13 * Mathf.Sin(phase + i * 0.24f);
            }
            frames++;
            elapsed += Time.unscaledDeltaTime;
            if (elapsed < 0.5f) return;
            float averageMs = 1000 * elapsed / frames;
            statsLabel.text = $"{averageMs:F2} ms    {1000 / averageMs:F0} FPS";
            frames = 0;
            elapsed = 0;
        }
    }
}
