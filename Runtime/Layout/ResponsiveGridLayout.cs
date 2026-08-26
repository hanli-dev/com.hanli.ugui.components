using UnityEngine;
using UnityEngine.UI;

namespace Hanli.UI
{
    /// <summary>
    /// 根据容器宽度自动计算网格的列数与单元格尺寸。
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform), typeof(GridLayoutGroup))]
    public sealed class ResponsiveGridLayout : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float minimumCellWidth = 230f;
        [SerializeField, Min(0.1f)] private float thumbnailAspectRatio = 4f / 3f;
        [SerializeField, Min(0f)] private float footerHeight = 52f;
        [SerializeField] private Vector2 spacing = new Vector2(16f, 16f);
        [SerializeField] private RectOffset padding;

        public int ColumnCount { get; private set; } = 1;

        private RectTransform rectTransform;
        private GridLayoutGroup gridLayout;

        private void OnEnable()
        {
            CacheComponents();
            UpdateLayout();
        }

        private void OnRectTransformDimensionsChange()
        {
            if (isActiveAndEnabled)
            {
                UpdateLayout();
            }
        }

        private void OnValidate()
        {
            CacheComponents();
            UpdateLayout();
        }

        private void CacheComponents()
        {
            rectTransform ??= GetComponent<RectTransform>();
            gridLayout ??= GetComponent<GridLayoutGroup>();
            padding ??= new RectOffset(16, 16, 16, 16);
        }

        private void UpdateLayout()
        {
            if (rectTransform == null || gridLayout == null || rectTransform.rect.width <= 0f)
            {
                return;
            }

            float availableWidth = Mathf.Max(1f, rectTransform.rect.width - padding.horizontal);
            int columns = Mathf.Max(
                1,
                Mathf.FloorToInt((availableWidth + spacing.x) / (minimumCellWidth + spacing.x)));
            float cellWidth = (availableWidth - spacing.x * (columns - 1)) / columns;
            float cellHeight = cellWidth / thumbnailAspectRatio + footerHeight;
            Vector2 cellSize = new Vector2(cellWidth, cellHeight);

            ColumnCount = columns;
            gridLayout.padding = padding;
            gridLayout.spacing = spacing;
            gridLayout.startCorner = GridLayoutGroup.Corner.UpperLeft;
            gridLayout.startAxis = GridLayoutGroup.Axis.Horizontal;
            gridLayout.childAlignment = TextAnchor.UpperLeft;
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = columns;

            if ((gridLayout.cellSize - cellSize).sqrMagnitude > 0.01f)
            {
                gridLayout.cellSize = cellSize;
                LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
            }
        }
    }
}
