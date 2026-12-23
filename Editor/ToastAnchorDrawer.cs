using UnityEditor;
using UnityEngine;

namespace Hanli.UI.Editor
{
    /// <summary>按照消息在画布上的实际方位绘制位置选择器。</summary>
    [CustomPropertyDrawer(typeof(Toast.MessageAnchor))]
    internal sealed class ToastAnchorDrawer : PropertyDrawer
    {
        private static readonly string[] Labels = { "左上", "上中", "右上", "居中", "左下", "下中", "右下" };
        private static readonly int[] Cells = { 0, 1, 2, 4, 6, 7, 8 };
        private const float Gap = 3f;

        /// <summary>计算标题和三行按钮占用的高度。</summary>
        /// <param name="property">位置字段。</param>
        /// <param name="label">字段标签。</param>
        /// <returns>选择器高度。</returns>
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight * 4 + Gap * 3;
        }

        /// <summary>突出显示当前方位并保存新的选择。</summary>
        /// <param name="position">绘制区域。</param>
        /// <param name="property">位置字段。</param>
        /// <param name="label">字段标签。</param>
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);
            float height = EditorGUIUtility.singleLineHeight;
            EditorGUI.LabelField(new Rect(position.x, position.y, position.width, height),
                new GUIContent("默认显示位置", label.tooltip));
            position = EditorGUI.IndentedRect(position);
            float width = (position.width - 2 * Gap) / 3;
            for (int i = 0; i < Cells.Length; i++)
            {
                int cell = Cells[i];
                var rect = new Rect(position.x + cell % 3 * (width + Gap),
                    position.y + (1 + cell / 3) * (height + Gap), width, height);
                bool selected = !property.hasMultipleDifferentValues && property.enumValueIndex == i;
                if (GUI.Toggle(rect, selected, Labels[i], EditorStyles.miniButton) && !selected)
                {
                    property.enumValueIndex = i;
                    SceneView.RepaintAll();
                }
            }
            EditorGUI.EndProperty();
        }
    }
}
