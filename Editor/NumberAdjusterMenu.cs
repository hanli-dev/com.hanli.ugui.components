using System;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Hanli.UI.Editor
{
    /// <summary>
    /// 在编辑器菜单中创建完整的数字调节器，不依赖包内 Prefab。
    /// </summary>
    internal static class NumberAdjusterMenu
    {
        private const string MenuPath = "GameObject/UI/Hanli/Number Adjuster";
        private const string SimpleMenuPath = "GameObject/UI/Hanli/Number Adjuster - Simple";
        private const string BackgroundSpritePath = "UI/Skin/Background.psd";
        private const float DefaultStep = 0.001f;

        private static readonly Color TextColor = new Color32(50, 50, 50, 255);
        private static readonly Vector2 FullRootSize = new Vector2(650f, 40f);
        private static readonly Vector2 SimpleRootSize = new Vector2(480f, 40f);
        private static readonly Vector2 GroupSize = new Vector2(160f, 40f);
        private static readonly Vector2 StepLabelSize = new Vector2(90f, 30f);

        [MenuItem(MenuPath, false, 2102)]
        private static void CreateFull(MenuCommand menuCommand)
        {
            Create(menuCommand, true);
        }

        [MenuItem(SimpleMenuPath, false, 2103)]
        private static void CreateSimple(MenuCommand menuCommand)
        {
            Create(menuCommand, false);
        }

        private static void Create(MenuCommand menuCommand, bool includeFineGroup)
        {
            Sprite backgroundSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>(BackgroundSpritePath);
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject root = ObjectFactory.CreateGameObject(
                includeFineGroup ? "Number Adjuster" : "Number Adjuster - Simple",
                typeof(RectTransform),
                typeof(HorizontalLayoutGroup),
                typeof(NumberAdjuster));
            root.layer = LayerMask.NameToLayer("UI");

            Vector2 rootSize = includeFineGroup ? FullRootSize : SimpleRootSize;
            SetRect(root, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.zero, rootSize);
            ConfigureLayout(root.GetComponent<HorizontalLayoutGroup>());

            CreateText("Label", root.transform, "Value", 24, TextAnchor.MiddleRight, TextColor, new Vector2(100f, 40f), font);
            InputField inputField = CreateInputField(root.transform, backgroundSprite, font);
            CreateButtonGroup(
                "Group",
                root.transform,
                DefaultStep.ToString(),
                backgroundSprite,
                font,
                out HoldableButton decreaseButton,
                out Text stepLabel,
                out HoldableButton increaseButton);

            Text fineStepLabel = null;
            HoldableButton decreaseFineButton = null;
            HoldableButton increaseFineButton = null;
            if (includeFineGroup)
            {
                CreateButtonGroup(
                    "Group Fine",
                    root.transform,
                    (DefaultStep * 0.1f).ToString(),
                    backgroundSprite,
                    font,
                    out decreaseFineButton,
                    out fineStepLabel,
                    out increaseFineButton);
            }

            NumberAdjuster numberAdjuster = root.GetComponent<NumberAdjuster>();
            AssignReferences(numberAdjuster, inputField, decreaseButton, increaseButton, stepLabel, fineStepLabel);
            if (includeFineGroup)
            {
                UnityEventTools.AddPersistentListener(decreaseFineButton.onClick, numberAdjuster.SubtractStep10Percent);
                UnityEventTools.AddPersistentListener(increaseFineButton.onClick, numberAdjuster.AddStep10Percent);
            }

            PlaceUnderCanvas(root, menuCommand.context as GameObject);
            Undo.RegisterFullObjectHierarchyUndo(root, "Create Number Adjuster");
            Selection.activeGameObject = root;
        }

        private static void ConfigureLayout(HorizontalLayoutGroup layout)
        {
            layout.spacing = 10f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;
        }

        private static InputField CreateInputField(Transform parent, Sprite backgroundSprite, Font font)
        {
            GameObject inputObject = CreateUIObject("Value Input", parent, typeof(Image), typeof(InputField));
            SetRect(inputObject, Vector2.zero, Vector2.zero, Vector2.one * 0.5f, Vector2.zero, new Vector2(200f, 40f));
            ConfigureImage(inputObject.GetComponent<Image>(), backgroundSprite);

            Text placeholder = CreateText("Placeholder", inputObject.transform, "Enter value...", 20, TextAnchor.MiddleLeft, new Color32(50, 50, 50, 128), Vector2.zero, font);
            StretchInputText(placeholder.rectTransform);

            Text valueText = CreateText("Text", inputObject.transform, string.Empty, 20, TextAnchor.MiddleLeft, TextColor, Vector2.zero, font);
            StretchInputText(valueText.rectTransform);

            InputField inputField = inputObject.GetComponent<InputField>();
            inputField.targetGraphic = inputObject.GetComponent<Image>();
            inputField.textComponent = valueText;
            inputField.placeholder = placeholder;
            inputField.contentType = InputField.ContentType.DecimalNumber;
            return inputField;
        }

        private static void CreateButtonGroup(
            string name,
            Transform parent,
            string stepText,
            Sprite backgroundSprite,
            Font font,
            out HoldableButton decreaseButton,
            out Text stepLabel,
            out HoldableButton increaseButton)
        {
            GameObject group = CreateUIObject(name, parent, typeof(Image), typeof(HorizontalLayoutGroup));
            SetRect(group, Vector2.zero, Vector2.zero, Vector2.one * 0.5f, Vector2.zero, GroupSize);
            ConfigureImage(group.GetComponent<Image>(), backgroundSprite);

            HorizontalLayoutGroup layout = group.GetComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(5, 5, 5, 5);
            layout.spacing = 0f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            decreaseButton = CreateButton("Decrease", group.transform, "-", backgroundSprite, font);
            stepLabel = CreateText("Step", group.transform, stepText, 20, TextAnchor.MiddleCenter, TextColor, StepLabelSize, font);
            increaseButton = CreateButton("Increase", group.transform, "+", backgroundSprite, font);
        }

        private static HoldableButton CreateButton(string name, Transform parent, string label, Sprite backgroundSprite, Font font)
        {
            GameObject buttonObject = CreateUIObject(name, parent, typeof(Image), typeof(HoldableButton));
            SetRect(buttonObject, Vector2.zero, Vector2.zero, Vector2.one * 0.5f, Vector2.zero, new Vector2(30f, 30f));

            Image image = buttonObject.GetComponent<Image>();
            ConfigureImage(image, backgroundSprite);

            HoldableButton button = buttonObject.GetComponent<HoldableButton>();
            button.targetGraphic = image;

            Text text = CreateText("Text", buttonObject.transform, label, 24, TextAnchor.MiddleCenter, TextColor, Vector2.zero, font);
            SetRect(text.gameObject, Vector2.zero, Vector2.one, Vector2.one * 0.5f, new Vector2(0f, 1f), new Vector2(0f, -2f));
            return button;
        }

        private static Text CreateText(
            string name,
            Transform parent,
            string value,
            int fontSize,
            TextAnchor alignment,
            Color color,
            Vector2 size,
            Font font)
        {
            GameObject textObject = CreateUIObject(name, parent, typeof(Text));
            SetRect(textObject, Vector2.zero, Vector2.zero, Vector2.one * 0.5f, Vector2.zero, size);

            Text text = textObject.GetComponent<Text>();
            text.text = value;
            text.font = font;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            return text;
        }

        private static void AssignReferences(
            NumberAdjuster numberAdjuster,
            InputField inputField,
            Button decreaseButton,
            Button increaseButton,
            Text stepLabel,
            Text fineStepLabel)
        {
            SerializedObject serializedObject = new SerializedObject(numberAdjuster);
            serializedObject.FindProperty("inputField").objectReferenceValue = inputField;
            serializedObject.FindProperty("decreaseButton").objectReferenceValue = decreaseButton;
            serializedObject.FindProperty("increaseButton").objectReferenceValue = increaseButton;
            serializedObject.FindProperty("step").floatValue = DefaultStep;
            serializedObject.FindProperty("stepLabel").objectReferenceValue = stepLabel;
            serializedObject.FindProperty("step10PercentLabel").objectReferenceValue = fineStepLabel;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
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

        private static void ConfigureImage(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            image.color = Color.white;
        }

        private static void StretchInputText(RectTransform rect)
        {
            SetRect(rect.gameObject, Vector2.zero, Vector2.one, Vector2.one * 0.5f, new Vector2(0f, -0.5f), new Vector2(-20f, -13f));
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
            Undo.SetTransformParent(root.transform, parent.transform, "Create Number Adjuster");

            RectTransform rect = root.GetComponent<RectTransform>();
            rect.anchoredPosition3D = Vector3.zero;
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
                throw new InvalidOperationException("无法创建数字调节器：当前场景中没有可用的 Canvas。");
            }

            return canvasObject;
        }
    }
}
