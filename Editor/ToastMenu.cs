using System;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Hanli.UI.Editor
{
    /// <summary>
    /// 在编辑器菜单中创建可直接使用的 Toast 层级，不依赖包内 Prefab。
    /// </summary>
    internal static class ToastMenu
    {
        private const string MenuPath = "GameObject/UI/Hanli/Toast";
        private const string LegacyMenuPath = "GameObject/UI/Hanli/Toast - Legacy";
        private const string ResourceRoot = "Packages/com.hanli.ugui.components/Package Resources/";
        private const string BackgroundSpritePath = "UI/Skin/Background.psd";

        private static readonly Vector2 MessageSize = new Vector2(640f, 80f);
        private static readonly Color BackgroundColor = new Color32(67, 67, 67, 200);
        private static readonly Color TimerColor = new Color32(255, 255, 255, 100);

        [MenuItem(MenuPath, false, 2100)]
        private static void CreateToast(MenuCommand menuCommand)
        {
            CreateToast(menuCommand, false);
        }

        [MenuItem(LegacyMenuPath, false, 2101)]
        private static void CreateLegacyToast(MenuCommand menuCommand)
        {
            CreateToast(menuCommand, true);
        }

        private static void CreateToast(MenuCommand menuCommand, bool useLegacyText)
        {
            GameObject root = CreateRoot(useLegacyText);
            GameObject template = CreateMessageTemplate(root.transform, useLegacyText);

            Toast toast = root.GetComponent<Toast>();
            toast.messagePrefab = template.transform;
            template.SetActive(false);

            PlaceUnderCanvas(root, menuCommand.context as GameObject);
            Undo.RegisterFullObjectHierarchyUndo(root, "Create Toast");
            Selection.activeGameObject = root;
        }

        private static GameObject CreateRoot(bool useLegacyText)
        {
            GameObject root = ObjectFactory.CreateGameObject(
                useLegacyText ? "Toast - Legacy" : "Toast",
                typeof(RectTransform),
                typeof(CanvasGroup),
                typeof(Toast));

            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = MessageSize;
            return root;
        }

        private static GameObject CreateMessageTemplate(Transform parent, bool useLegacyText)
        {
            Sprite backgroundSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>(BackgroundSpritePath);

            GameObject template = CreateUIObject("Message Template", parent, typeof(ToastMessage));
            SetRect(template, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, MessageSize);

            GameObject background = CreateUIObject("Background", template.transform, typeof(Image));
            SetRect(background, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.zero, MessageSize);
            ConfigureImage(background, backgroundSprite, BackgroundColor, Image.Type.Sliced);

            GameObject textObject = CreateUIObject(
                "Text",
                template.transform,
                useLegacyText ? typeof(Text) : typeof(TextMeshProUGUI));
            SetRect(textObject, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(40f, 0f), new Vector2(540f, 60f));
            ConfigureText(textObject, useLegacyText);

            GameObject icons = CreateUIObject("Icons", template.transform);
            SetRect(icons, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.zero, new Vector2(100f, 100f));
            CreateIcon("Warning", "alert.png", icons.transform);
            CreateIcon("Info", "info.png", icons.transform);
            CreateIcon("Error", "error.png", icons.transform);
            CreateIcon("Success", "success.png", icons.transform);

            GameObject timer = CreateUIObject("Timer", template.transform, typeof(Image));
            SetRect(timer, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.one * 0.5f, new Vector2(0f, -12f), new Vector2(640f, 4f));
            ConfigureImage(timer, backgroundSprite, TimerColor, Image.Type.Sliced);

            return template;
        }

        private static void CreateIcon(string objectName, string fileName, Transform parent)
        {
            GameObject iconObject = CreateUIObject(objectName, parent, typeof(Image));
            SetRect(iconObject, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(-270f, 0f), new Vector2(40f, 40f));

            Image image = iconObject.GetComponent<Image>();
            image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ResourceRoot + fileName);
            image.enabled = false;
        }

        private static GameObject CreateUIObject(string name, Transform parent, params Type[] components)
        {
            Type[] componentTypes = new Type[components.Length + 1];
            componentTypes[0] = typeof(RectTransform);
            Array.Copy(components, 0, componentTypes, 1, components.Length);

            GameObject gameObject = ObjectFactory.CreateGameObject(name, componentTypes);
            gameObject.transform.SetParent(parent, false);
            gameObject.layer = parent.gameObject.layer;
            return gameObject;
        }

        private static void ConfigureImage(GameObject gameObject, Sprite sprite, Color color, Image.Type type)
        {
            Image image = gameObject.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.type = type;
        }

        private static void ConfigureText(GameObject gameObject, bool useLegacyText)
        {
            if (useLegacyText)
            {
                Text text = gameObject.GetComponent<Text>();
                text.text = "Toast message";
                text.fontSize = 24;
                text.color = Color.white;
                text.alignment = TextAnchor.MiddleLeft;
                return;
            }

            TextMeshProUGUI tmpText = gameObject.GetComponent<TextMeshProUGUI>();
            tmpText.text = "Toast message";
            tmpText.fontSize = 24f;
            tmpText.color = Color.white;
            tmpText.alignment = TextAlignmentOptions.Left;
        }

        private static void SetRect(
            GameObject gameObject,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 sizeDelta)
        {
            RectTransform rect = gameObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
            rect.localRotation = Quaternion.identity;
            rect.localScale = Vector3.one;
        }

        private static void PlaceUnderCanvas(GameObject root, GameObject context)
        {
            GameObject parent = GetCanvasParent(context);
            GameObjectUtility.EnsureUniqueNameForSibling(root);
            Undo.SetTransformParent(root.transform, parent.transform, "Create Toast");

            RectTransform rect = root.GetComponent<RectTransform>();
            rect.anchoredPosition = Vector2.zero;
            rect.localRotation = Quaternion.identity;
            rect.localScale = Vector3.one;
            root.layer = parent.layer;
        }

        private static GameObject GetCanvasParent(GameObject context)
        {
            if (context != null && context.GetComponentInParent<Canvas>(true) != null)
                return context;

            Canvas canvas = StageUtility.GetCurrentStageHandle().FindComponentOfType<Canvas>();
            if (canvas != null)
                return canvas.gameObject;

            GameObject previousSelection = Selection.activeGameObject;
            Selection.activeGameObject = null;
            bool created = EditorApplication.ExecuteMenuItem("GameObject/UI/Canvas");
            GameObject canvasObject = Selection.activeGameObject;

            if (!created || canvasObject == null || canvasObject.GetComponent<Canvas>() == null)
            {
                Selection.activeGameObject = previousSelection;
                Object.DestroyImmediate(canvasObject);
                throw new InvalidOperationException("无法创建 Toast：当前场景中没有可用的 Canvas。");
            }

            return canvasObject;
        }
    }
}
