using UnityEditor;
using UnityEngine;

namespace Hanli.UI.Editor
{
    /// <summary>编辑圆角图形的背景、轮廓和交互属性。</summary>
    [CustomEditor(typeof(BoxImage), true), CanEditMultipleObjects]
    internal sealed class BoxImageEditor : UnityEditor.Editor
    {
        private bool advanced;

        private SerializedProperty Field(string name, string label)
        {
            SerializedProperty property = serializedObject.FindProperty(name);
            EditorGUILayout.PropertyField(property, new GUIContent(label));
            return property;
        }

        /// <summary>绘制圆角图形的属性面板。</summary>
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            SerializedProperty sprite = Field("sprite", "Source Image");
            Field("m_Color", "Color");
            if (sprite.objectReferenceValue || sprite.hasMultipleDifferentValues)
                Field("imageFit", "Image Fit");
            if (sprite.objectReferenceValue is Sprite image && image.packed &&
                (image.packingMode == SpritePackingMode.Tight || image.packingRotation != SpritePackingRotation.None))
                EditorGUILayout.HelpBox("请关闭图集的紧密打包和旋转，以保持矩形采样区域。", MessageType.Warning);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Corner Radius", EditorStyles.boldLabel);
            SerializedProperty unit = Field("radiusUnit", "Unit");
            bool percent = !unit.hasMultipleDifferentValues && unit.enumValueIndex == (int)RadiusUnit.Percent;
            SerializedProperty uniform = Field("uniform", "Uniform");
            if (!uniform.hasMultipleDifferentValues)
            {
                if (uniform.boolValue)
                    Field("corners.TopLeft", percent ? "Radius (%)" : "Radius");
                else
                {
                    DrawRow("TopLeft", "TopRight", percent);
                    DrawRow("BottomLeft", "BottomRight", percent);
                }
            }

            EditorGUILayout.Space();
            SerializedProperty border = Field("borderEnabled", "Border");
            if (border.boolValue || border.hasMultipleDifferentValues)
            {
                EditorGUI.indentLevel++;
                Field("borderColor", "Color");
                Field("borderWidth", "Width");
                Field("borderAlignment", "Alignment");
                EditorGUI.indentLevel--;
            }

            EditorGUILayout.Space();
            advanced = EditorGUILayout.Foldout(advanced, "Advanced", true);
            if (advanced)
            {
                SerializedProperty raycast = Field("m_RaycastTarget", "Raycast Target");
                if (raycast.boolValue || raycast.hasMultipleDifferentValues)
                    Field("raycastShape", "Raycast Shape");
                Field("m_Maskable", "Maskable");
            }
            serializedObject.ApplyModifiedProperties();
        }

        private void DrawRow(string left, string right, bool percent)
        {
            float previous = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = 42;
            using (new EditorGUILayout.HorizontalScope())
            {
                Field("corners." + left, left[0] + "L" + (percent ? " %" : ""));
                Field("corners." + right, right[0] + "R" + (percent ? " %" : ""));
            }
            EditorGUIUtility.labelWidth = previous;
        }
    }
}
