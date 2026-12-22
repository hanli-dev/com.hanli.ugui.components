using System;
using UnityEngine;

namespace Hanli.UI
{
    /// <summary>按顺时针顺序保存矩形的四个圆角半径。</summary>
    [Serializable]
    public struct CornerRadius
    {
        /// <summary>左上角半径。</summary>
        [Min(0)] public float TopLeft;
        /// <summary>右上角半径。</summary>
        [Min(0)] public float TopRight;
        /// <summary>右下角半径。</summary>
        [Min(0)] public float BottomRight;
        /// <summary>左下角半径。</summary>
        [Min(0)] public float BottomLeft;

        /// <summary>设置矩形的四个圆角半径。</summary>
        /// <param name="topLeft">左上角半径。</param>
        /// <param name="topRight">右上角半径。</param>
        /// <param name="bottomRight">右下角半径。</param>
        /// <param name="bottomLeft">左下角半径。</param>
        public CornerRadius(float topLeft, float topRight, float bottomRight, float bottomLeft)
        {
            TopLeft = topLeft;
            TopRight = topRight;
            BottomRight = bottomRight;
            BottomLeft = bottomLeft;
        }

        internal Vector4 Resolve(Vector2 size, RadiusUnit unit)
        {
            Vector4 r = Vector4.Max(Vector4.zero, new Vector4(TopLeft, TopRight, BottomRight, BottomLeft));
            if (unit == RadiusUnit.Percent)
                r *= Mathf.Min(size.x, size.y) * 0.01f;

            // 等比例缩小四角，允许单个圆角越过中线。
            float horizontal = Mathf.Max(r.x + r.y, r.z + r.w);
            float vertical = Mathf.Max(r.x + r.w, r.y + r.z);
            float scale = horizontal > size.x ? size.x / horizontal : 1f;
            if (vertical > size.y)
                scale = Mathf.Min(scale, size.y / vertical);
            return r * scale;
        }
    }
}
