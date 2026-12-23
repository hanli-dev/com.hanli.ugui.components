using UnityEditor;
using UnityEngine;

namespace Hanli.UI.Editor
{
    /// <summary>通过锚点预设选择消息的显示位置。</summary>
    [CustomPropertyDrawer(typeof(Toast.MessageAnchor))]
    internal sealed class ToastAnchorDrawer : PropertyDrawer
    {
        private static readonly GUIContent[] Tips =
        {
            new GUIContent("", "Top left · 左上"), new GUIContent("", "Top center · 顶部居中"),
            new GUIContent("", "Top right · 右上"), new GUIContent("", "Center · 居中"),
            new GUIContent("", "Bottom left · 左下"), new GUIContent("", "Bottom center · 底部居中"),
            new GUIContent("", "Bottom right · 右下")
        };

        private static readonly int[] Cells = { 0, 1, 2, 4, 6, 7, 8 };
        private const float Step = 40f;
        private GUIStyle preset;

        /// <summary>返回三行锚点预设的高度。</summary>
        /// <param name="property">位置字段。</param>
        /// <param name="label">字段标签。</param>
        /// <returns>预设区域高度。</returns>
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) => Step * 3;

        /// <summary>直接绘制七个方位按钮并标记当前锚点。</summary>
        /// <param name="position">绘制区域。</param>
        /// <param name="property">位置字段。</param>
        /// <param name="label">字段标签。</param>
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var title = EditorGUI.BeginProperty(position, new GUIContent("Message Position", label.tooltip), property);
            Rect row = position;
            row.height = EditorGUIUtility.singleLineHeight;
            Rect field = EditorGUI.PrefixLabel(row, title);
            float step = Mathf.Min(Step, Mathf.Floor(field.width / 3f));
            float size = Mathf.Floor(step * 0.28f) * 2f;
            preset ??= new GUIStyle(EditorStyles.miniButton) { fixedHeight = 0 };
            for (int i = 0; i < Cells.Length; i++)
            {
                int cell = Cells[i];
                Rect button = new Rect(field.x + cell % 3 * step, position.y + cell / 3 * step, step - 1, step - 1);
                bool active = !property.hasMultipleDifferentValues && property.enumValueIndex == i;
                if (GUI.Toggle(button, active, Tips[i], preset) && !active)
                    property.enumValueIndex = i;
                DrawAnchor(button, cell, size);
            }
            EditorGUI.EndProperty();
        }

        private static void DrawAnchor(Rect bounds, int cell, float size)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            float x = Mathf.Round(bounds.center.x - size / 2);
            float y = Mathf.Round(bounds.center.y - size / 2);
            Color ink = EditorGUIUtility.isProSkin ? Color.white : Color.black;
            Color frame = new Color(ink.r, ink.g, ink.b, 0.5f);
            EditorGUI.DrawRect(new Rect(x, y, size, 1), frame);
            EditorGUI.DrawRect(new Rect(x, y + size, size, 1), frame);
            EditorGUI.DrawRect(new Rect(x, y, 1, size), frame);
            EditorGUI.DrawRect(new Rect(x + size, y, 1, size + 1), frame);

            float px = x + cell % 3 * size / 2;
            float py = y + cell / 3 * size / 2;
            EditorGUI.DrawRect(new Rect(px - 2, py - 2, 5, 5), ink);
        }
    }
}
