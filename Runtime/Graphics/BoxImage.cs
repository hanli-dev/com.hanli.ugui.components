using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace Hanli.UI
{
    /// <summary>绘制带独立圆角、背景图片和描边的矩形。</summary>
    [AddComponentMenu("UI/Hanli/Box Image")]
    [RequireComponent(typeof(CanvasRenderer))]
    public class BoxImage : MaskableGraphic
    {
        private static Material sharedMaterial;
        [SerializeField] private bool uniform = true;
        [SerializeField] private CornerRadius corners = new CornerRadius(8, 8, 8, 8);
        [SerializeField] private Sprite sprite;
        [SerializeField] private ImageFit imageFit;
        [SerializeField] private RadiusUnit radiusUnit;
        [SerializeField] private bool borderEnabled;
        [SerializeField] private Color borderColor = Color.white;
        [SerializeField, Min(0)] private float borderWidth = 1f;
        [SerializeField] private BorderAlignment borderAlignment;
        [SerializeField] private RaycastShape raycastShape;

        /// <summary>获取或设置统一半径，独立模式下读取左上角。</summary>
        public float Radius
        {
            get => corners.TopLeft;
            set
            {
                value = Mathf.Max(0, value);
                if (uniform && value == Radius) return;
                uniform = true;
                corners = new CornerRadius(value, value, value, value);
                SetVerticesDirty();
            }
        }

        /// <summary>获取或独立设置四角半径。</summary>
        public CornerRadius CornerRadius
        {
            get => uniform ? new CornerRadius(Radius, Radius, Radius, Radius) : corners;
            set
            {
                uniform = false;
                corners = value;
                SetVerticesDirty();
            }
        }

        /// <summary>背景图片。</summary>
        public Sprite Sprite
        {
            get => sprite;
            set
            {
                if (sprite == value) return;
                sprite = value;
                SetVerticesDirty();
                SetMaterialDirty();
            }
        }

        /// <summary>背景图片的适配方式。</summary>
        public ImageFit ImageFit
        {
            get => imageFit;
            set
            {
                if (imageFit == value) return;
                imageFit = value;
                SetVerticesDirty();
            }
        }

        /// <summary>圆角的计量单位。</summary>
        public RadiusUnit RadiusUnit
        {
            get => radiusUnit;
            set
            {
                if (radiusUnit == value) return;
                radiusUnit = value;
                SetVerticesDirty();
            }
        }

        /// <summary>是否绘制描边。</summary>
        public bool BorderEnabled
        {
            get => borderEnabled;
            set
            {
                if (borderEnabled == value) return;
                borderEnabled = value;
                SetVerticesDirty();
            }
        }

        /// <summary>描边颜色。</summary>
        public Color BorderColor
        {
            get => borderColor;
            set
            {
                if (borderColor == value) return;
                borderColor = value;
                SetVerticesDirty();
            }
        }

        /// <summary>描边宽度。</summary>
        public float BorderWidth
        {
            get => borderWidth;
            set
            {
                value = Mathf.Max(0, value);
                if (borderWidth == value) return;
                borderWidth = value;
                SetVerticesDirty();
            }
        }

        /// <summary>描边相对于矩形边界的位置。</summary>
        public BorderAlignment BorderAlignment
        {
            get => borderAlignment;
            set
            {
                if (borderAlignment == value) return;
                borderAlignment = value;
                SetVerticesDirty();
            }
        }

        /// <summary>射线检测使用的轮廓。</summary>
        public RaycastShape RaycastShape
        {
            get => raycastShape;
            set => raycastShape = value;
        }

        /// <summary>获取组件共用的圆角材质。</summary>
        public override Material defaultMaterial
        {
            get
            {
                if (!sharedMaterial)
                    sharedMaterial = Resources.Load<Material>("Hanli/BoxImage");
                return sharedMaterial;
            }
        }

        /// <summary>获取背景纹理或纯色绘制用的白色纹理。</summary>
        public override Texture mainTexture => sprite && sprite.texture ? sprite.texture : Texture2D.whiteTexture;

        protected override void OnEnable()
        {
            base.OnEnable();
            EnsureChannels();
        }

        protected override void OnTransformParentChanged()
        {
            base.OnTransformParentChanged();
            if (isActiveAndEnabled) EnsureChannels();
        }

        protected override void OnCanvasHierarchyChanged()
        {
            base.OnCanvasHierarchyChanged();
            if (isActiveAndEnabled) EnsureChannels();
        }

        private void EnsureChannels()
        {
            const AdditionalCanvasShaderChannels channels = AdditionalCanvasShaderChannels.TexCoord1 |
                AdditionalCanvasShaderChannels.TexCoord2 | AdditionalCanvasShaderChannels.TexCoord3;
            if (canvas && (canvas.additionalShaderChannels & channels) != channels)
                canvas.additionalShaderChannels |= channels;
        }

        private float Outset => !borderEnabled || borderAlignment == BorderAlignment.Inside
            ? 0 : borderWidth * (borderAlignment == BorderAlignment.Center ? 0.5f : 1f);

        private Vector4 OuterRadii(Vector2 size)
        {
            Vector4 r = CornerRadius.Resolve(size, radiusUnit);
            float offset = Outset;
            for (int i = 0; i < 4; i++)
                if (r[i] > 0) r[i] += offset;
            return r;
        }

        /// <summary>判断屏幕点是否命中图形并通过父级过滤。</summary>
        /// <param name="sp">屏幕坐标。</param>
        /// <param name="eventCamera">事件相机。</param>
        /// <returns>是否命中图形。</returns>
        public override bool Raycast(Vector2 sp, Camera eventCamera)
        {
            if (!base.Raycast(sp, eventCamera)) return false;
            if (raycastShape == RaycastShape.Rectangle) return true;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, sp, eventCamera, out Vector2 p))
                return false;
            Rect rect = GetPixelAdjustedRect();
            if (!rect.Contains(p)) return false;
            Vector4 r = OuterRadii(rect.size);
            float left = p.x - rect.xMin + Outset, right = rect.xMax - p.x + Outset;
            float top = rect.yMax - p.y + Outset, bottom = p.y - rect.yMin + Outset;
            return InsideCorner(left, top, r.x) && InsideCorner(right, top, r.y)
                && InsideCorner(right, bottom, r.z) && InsideCorner(left, bottom, r.w);
        }

        private static bool InsideCorner(float x, float y, float r)
        {
            return x >= r || y >= r || (x - r) * (x - r) + (y - r) * (y - r) <= r * r;
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect rect = GetPixelAdjustedRect();
            if (rect.width <= 0 || rect.height <= 0) return;

            Vector2 half = rect.size * 0.5f + Vector2.one * Outset;
            Vector2 imageSize = rect.size;
            float limit = 0;
            Vector4 uv = new Vector4(0, 0, 1, 1);
            if (sprite)
            {
                uv = DataUtility.GetOuterUV(sprite);
                if (imageFit != ImageFit.Stretch)
                {
                    Vector2 native = sprite.rect.size;
                    float x = rect.width / native.x, y = rect.height / native.y;
                    imageSize = native * (imageFit == ImageFit.Contain ? Mathf.Min(x, y) : Mathf.Max(x, y));
                    // 正值限制横向显示范围，负值限制纵向显示范围。
                    if (imageFit == ImageFit.Contain)
                        limit = x > y ? imageSize.x * 0.5f : -imageSize.y * 0.5f;
                }
            }

            UIVertex v = UIVertex.simpleVert;
            v.uv1 = new Vector4(half.x, half.y, borderEnabled ? borderWidth : 0, limit);
            v.uv2 = OuterRadii(rect.size);
            // 留出顶点色给 CanvasRenderer 的整体着色及透明度，背景和描边分别编码。
            Color32 fill = color, stroke = borderColor;
            v.uv3 = new Vector4(fill.r * 256 + fill.g, fill.b * 256 + fill.a,
                stroke.r * 256 + stroke.g, stroke.b * 256 + stroke.a);

            for (int i = 0; i < 4; i++)
            {
                Vector2 p = new Vector2(i < 2 ? -half.x : half.x, i == 0 || i == 3 ? -half.y : half.y);
                v.position = rect.center + p;
                v.uv0 = new Vector4(
                    Mathf.LerpUnclamped(uv.x, uv.z, p.x / imageSize.x + 0.5f),
                    Mathf.LerpUnclamped(uv.y, uv.w, p.y / imageSize.y + 0.5f), p.x, p.y);
                vh.AddVert(v);
            }
            vh.AddTriangle(0, 1, 2);
            vh.AddTriangle(2, 3, 0);
        }
    }
}
