# Hanli UGUI Components

通用 UGUI 组件库，可作为 Unity Package 引用，也可以作为 Git submodule 集成到项目中。

## 已有组件

- 数字调节器
- 支持长按的按钮
- Toast 消息提示
- UI 可见性控制
- 响应式网格布局

## 创建 Toast

- `GameObject > UI > Hanli > Toast`：TextMeshPro 版本。
- `GameObject > UI > Hanli > Toast - Legacy`：`UnityEngine.UI.Text` 版本。

## 创建数字调节器

- `GameObject > UI > Hanli > Number Adjuster`：包含普通与精细两组调节按钮。
- `GameObject > UI > Hanli > Number Adjuster - Simple`：仅包含普通调节按钮。

两个菜单均创建 Legacy UGUI 版本，控件层级、引用和按钮事件由编辑器代码生成。

## 包标识

- Package name: `com.hanli.ugui.components`
- Assembly: `Hanli.UGUI.Components`
- Namespace: `Hanli.UI`
