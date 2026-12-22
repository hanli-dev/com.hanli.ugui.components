namespace Hanli.UI
{
    /// <summary>指定背景图片的适配方式。</summary>
    public enum ImageFit
    {
        /// <summary>拉伸填满矩形。</summary>
        Stretch,
        /// <summary>等比显示完整图片。</summary>
        Contain,
        /// <summary>等比覆盖并居中裁剪图片。</summary>
        Cover
    }

    /// <summary>指定圆角半径的计量单位。</summary>
    public enum RadiusUnit
    {
        /// <summary>使用本地 UI 单位。</summary>
        Absolute,
        /// <summary>使用矩形短边的百分比。</summary>
        Percent
    }

    /// <summary>指定描边相对于矩形边界的位置。</summary>
    public enum BorderAlignment
    {
        /// <summary>沿边界向内绘制。</summary>
        Inside,
        /// <summary>沿边界两侧等宽绘制。</summary>
        Center,
        /// <summary>沿边界向外绘制。</summary>
        Outside
    }

    /// <summary>指定射线命中区域的形状。</summary>
    public enum RaycastShape
    {
        /// <summary>使用矩形范围。</summary>
        Rectangle,
        /// <summary>使用圆角轮廓。</summary>
        Rounded
    }
}
