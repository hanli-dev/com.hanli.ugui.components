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
    /// 在编辑器菜单中创建完整的浮点数微调控件，不依赖包内 Prefab。
    /// </summary>
    internal static class FineTuneFloatValueMenu
    {
        private const string MenuPath = "GameObject/UI/Hanli/Fine Tune Float Value";
        private const string BackgroundSpritePath = "UI/Skin/Background.psd";
        private const float DefaultStep = 0.001f;

        private static readonly Color TextColor = new Color32(50, 50, 50, 255);
        private static readonly Vector2 RootSize = new Vector2(690f, 40f);

        [MenuItem(MenuPath, false, 2102)]
        private static void Create(MenuCommand menuCommand)
        {
            Sprite backgroundSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>(BackgroundSpritePath);
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject root = ObjectFactory.CreateGameObject(
                "Fine Tune Float Value",
                typeof(RectTransform),
                typeof(HorizontalLayoutGroup),
                typeof(FineTuneFloatValue));
            root.layer = LayerMask.NameToLayer("UI");

            SetRect(root, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.zero, RootSize);
            ConfigureLayout(root.GetComponent<HorizontalLayoutGroup>());

            CreateText("Label", root.transform, "Value", 24, TextAnchor.MiddleRight, TextColor, new Vector2(100f, 40f), font);
            InputField inputField = CreateInputField(root.transform, backgroundSprite, font);
            HoldableButton decreaseButton = CreateButton("Decrease", root.transform, "-", backgroundSprite, font);
            Text stepLabel = CreateText("Step", root.transform, DefaultStep.ToString(), 20, TextAnchor.MiddleCenter, TextColor, new Vector2(100f, 40f), font);
            HoldableButton increaseButton = CreateButton("Increase", root.transform, "+", backgroundSprite, font);
            HoldableButton decreaseFineButton = CreateButton("Decrease Fine", root.transform, "-", backgroundSprite, font);
            Text fineStepLabel = CreateText("Fine Step", root.transform, (DefaultStep * 0.1f).ToString(), 20, TextAnchor.MiddleCenter, TextColor, new Vector2(100f, 40f), font);
            HoldableButton increaseFineButton = CreateButton("Increase Fine", root.transform, "+", backgroundSprite, font);

            FineTuneFloatValue fineTune = root.GetComponent<FineTuneFloatValue>();
            AssignReferences(fineTune, inputField, decreaseButton, increaseButton, stepLabel, fineStepLabel);
            UnityEventTools.AddPersistentListener(decreaseFineButton.onClick, fineTune.SubtractStep10Percent);
            UnityEventTools.AddPersistentListener(increaseFineButton.onClick, fineTune.AddStep10Percent);

            PlaceUnderCanvas(root, menuCommand.context as GameObject);
            Undo.RegisterFullObjectHierarchyUndo(root, "Create Fine Tune Float Value");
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
            FineTuneFloatValue fineTune,
            InputField inputField,
            Button decreaseButton,
            Button increaseButton,
            Text stepLabel,
            Text fineStepLabel)
        {
            SerializedObject serializedObject = new SerializedObject(fineTune);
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
            Undo.SetTransformParent(root.transform, parent.transform, "Create Fine Tune Float Value");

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
                throw new InvalidOperationException("无法创建浮点数微调控件：当前场景中没有可用的 Canvas。");
            }

            return canvasObject;
        }
    }
}
