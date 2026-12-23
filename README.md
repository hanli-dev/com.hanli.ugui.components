# Hanli UGUI Components

通用 UGUI 组件库，可作为 Unity Package 引用，也可以作为 Git submodule 集成到项目中。

## 已有组件

- 圆角图形 Box Image
- 数字调节器
- 支持长按的按钮
- Toast 消息提示
- UI 可见性控制
- 响应式网格布局

## 运行 Box Image Performance 示例

1. 在 Unity 的 Package Manager 中选中 **Hanli UGUI Components**。
2. 展开 **Samples**，点击 **Box Image Performance** 旁的 **Import**。
3. 在 `Assets/Samples/Hanli UGUI Components/<版本号>/Box Image Performance/` 下打开 `BoxImagePerformance.unity`，进入 Play 模式。

示例使用 100 个 BoxImage 展示不同的圆角、颜色和描边。点击右上角按钮或按空格键切换圆角动画。顶部每半秒刷新一次平均帧耗时和 FPS，统计范围包含整个场景。

## 创建 Box Image

通过 `GameObject > UI > Hanli > Box Image` 创建 100 × 100 的白色矩形，初始圆角为 8。也可以直接在空的 UI 节点上添加 `BoxImage`。组件继承 `MaskableGraphic`，能作为按钮的 Target Graphic，不创建内容节点，也不管理布局。

- **Source Image** 留空时绘制纯色。指定 Sprite 后可选拉伸（Stretch）、完整显示（Contain，留白透明）或居中裁剪（Cover）。图集请使用矩形打包并关闭旋转。
- **Corner Radius** 勾选 Uniform 统一设置半径，取消后可分别设置左上、右上、左下、右下。Percent 以短边为基准，50 表示圆形或胶囊形。相邻圆角过大时会等比例缩小。
- **Border** 支持内描边、居中描边和外描边。将 Color 的透明度设为零即可得到空心轮廓。向外绘制的部分不改变 RectTransform，也不扩展点击区域。
- **Advanced** 中的 Rounded 按圆角外轮廓检测点击，保留透明中心的点击区域。Maskable 控制是否接受父级 Mask 和 RectMask2D 裁剪。组件本身不裁剪子对象。

```csharp
box.color = new Color32(32, 32, 32, 200);
box.Radius = 12f;
box.BorderEnabled = true;
box.BorderWidth = 2f;
box.BorderColor = Color.white;
box.BorderAlignment = BorderAlignment.Inside;
box.RaycastShape = RaycastShape.Rounded;
```

设置 `box.CornerRadius = new CornerRadius(16, 16, 4, 4)` 可按左上、右上、右下、左下的顺序独立指定四角。再次设置 `Radius` 会恢复联动。

所有实例共用 `Resources/Hanli/BoxImage.mat`。组件自动为所在 Canvas 启用 TexCoord1、TexCoord2、TexCoord3，增加该画布的顶点数据量。移除组件时保留这些通道，避免影响其他图形。

## 创建 Toast

- `GameObject > UI > Hanli > Toast`：TextMeshPro 版本。
- `GameObject > UI > Hanli > Toast - Legacy`：`UnityEngine.UI.Text` 版本。

选中 Toast，在 Inspector 的 **Message Position** 中直接点击七个方形锚点按钮之一。当前方位高亮显示，悬停可查看方位提示。新建组件默认右上，Toast Demo 设为顶部居中。Margin 使用默认的 Vector2 输入框，X 和 Y 均可编辑。消息相对于父容器定位，运行时忽略居中方向的边距。开启 Scene 视图的 Gizmos 后，选中 Toast 可预览带图标消息的轮廓。运行时可用 `Toast.Anchor` 设置后续消息的位置。

状态图标来自 [Lucide](https://lucide.dev/icons/) 的 `lucide-static@1.96.0`（circle-check、info、circle-alert、circle-x），授权见 [Lucide-LICENSE.txt](Package%20Resources/Lucide-LICENSE.txt)。

两种模板都使用 BoxImage 圆角背景。可在 `Message Template/Background` 调整背景色、圆角和描边，在 `Icons` 调整各状态颜色。消息默认显示 3 秒，悬停暂停，点击关闭，新消息会替换当前消息。

```csharp
Toast.Show("保存成功", Toast.MessageType.Success);
Toast.Show("点击关闭", 0f, Toast.MessageType.Info);
Toast.Hide();
```

升级旧场景时，建议通过菜单重新创建 Toast 并迁移自定义配置。保留旧模板时请手动删除 `Timer` 子对象，并移除对 `showTimerRender` 和 `timerRectTransform` 的引用。旧版 Image 背景仍可使用。

## 运行 Toast Demo 示例

在 Package Manager 的 **Hanli UGUI Components > Samples** 中导入 **Toast Demo**，打开 `Assets/Samples/Hanli UGUI Components/<版本号>/Toast Demo/ToastDemo.unity` 并进入 Play 模式。点击第一排按钮切换成功、信息、警告、错误和无图标消息。点击 **Persistent** 显示常驻消息，点击消息或 **Dismiss** 关闭。

## 创建数字调节器

- `GameObject > UI > Hanli > Number Adjuster`：包含普通与精细两组调节按钮。
- `GameObject > UI > Hanli > Number Adjuster - Simple`：仅包含普通调节按钮。

两个菜单均创建 Legacy UGUI 版本，控件层级、引用和按钮事件由编辑器代码生成。

## 包标识

- Package name: `com.hanli.ugui.components`
- Assembly: `Hanli.UGUI.Components`
- Namespace: `Hanli.UI`
