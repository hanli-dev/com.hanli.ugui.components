using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Hanli.UI.Editor
{
    /// <summary>在当前画布中创建圆角图形。</summary>
    internal static class BoxImageMenu
    {
        [MenuItem("GameObject/UI/Hanli/Box Image", false, 2104)]
        private static void Create(MenuCommand command)
        {
            GameObject parent = command.context as GameObject;
            if (!parent || !parent.GetComponentInParent<Canvas>(true))
            {
                Canvas canvas = StageUtility.GetCurrentStageHandle().FindComponentOfType<Canvas>();
                if (!canvas)
                {
                    if (!EditorApplication.ExecuteMenuItem("GameObject/UI/Canvas")) return;
                    canvas = Selection.activeGameObject?.GetComponent<Canvas>();
                    if (!canvas) return;
                }
                parent = canvas.gameObject;
            }

            GameObject root = ObjectFactory.CreateGameObject("Box Image", typeof(RectTransform), typeof(BoxImage));
            Undo.SetTransformParent(root.transform, parent.transform, "Create Box Image");
            GameObjectUtility.EnsureUniqueNameForSibling(root);
            root.layer = parent.layer;
            RectTransform rect = (RectTransform)root.transform;
            rect.localPosition = Vector3.zero;
            rect.localRotation = Quaternion.identity;
            rect.localScale = Vector3.one;
            rect.sizeDelta = new Vector2(100, 100);
            Selection.activeGameObject = root;
        }
    }
}
