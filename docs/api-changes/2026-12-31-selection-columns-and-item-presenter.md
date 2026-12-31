# 选择类对话框新增 `Columns` 与 `IDialogItemPresenter`

- **日期**：2026-12-31
- **对应版本**：`1.3.0.0-alpha61231`
- **变更类型**：新增（100% 向前兼容）
- **是否破坏性变更**：否

## 1. 变更摘要与动机

为满足单选/多选对话框在多列网格排版（如主题、标签、预设项选择）以及自定义单项视觉（如双色预览圆点、图标卡片）方面的通用需求，同时避免在核心契约库中引入任何 UI 框架类型或破坏现有 `ItemDisplayConverter`（`Func<T, string>`），新增了正交的网格列数提示 `Columns` 与跨平台项呈现器标记接口 `IDialogItemPresenter`。

## 2. API 签名变更

### 新增接口

```csharp
namespace ApeFree.ApeDialogs.Core
{
    public interface IDialogItemPresenter
    {
    }
}
```

### `SelectionDialogSettings<T>` 新增属性（`ApeFree.ApeDialogs.Settings`）

```csharp
/// <summary>
/// 选项网格列数（布局提示，默认为 1；小于 1 按 1 处理，实现方可按屏幕宽度自适应收敛）。
/// </summary>
public int Columns { get; set; } = 1;

/// <summary>
/// 可选的平台自定义选项呈现器；为空或与当前平台不匹配时静默回退至 ItemDisplayConverter。
/// </summary>
public IDialogItemPresenter? ItemPresenter { get; set; }
```

### `MultipleSelectionDialogSettings<T>` 新增属性（`ApeFree.ApeDialogs.Settings`）

```csharp
public int Columns { get; set; } = 1;

public IDialogItemPresenter? ItemPresenter { get; set; }
```

> **不变更**：`ItemDisplayConverter` 保持 `Func<T, string>` 类型不变，继续承担默认文本呈现、无障碍语义与跨平台回退职责。

## 3. 下游实现要求与回退策略

- **多列布局（`Columns`）**：
  - `Columns <= 1` 时保持原有单列列表渲染；
  - `Columns >= 2` 时按布局提示渲染为多列网格（实现方可依据容器/屏幕宽度适度收敛）；暂未支持多列的实现（如 CLI 或待升级端）可忽略该参数并回退至单列。
- **自定义呈现器（`ItemPresenter`）**：
  - 各 UI 实现库按自身绘制范式定义平台专属子接口与泛型抽象基类（如控件树端提供视图创建与选中态更新方法，GDI+ 自绘端提供测量与绘制方法）；
  - 当 `ItemPresenter` 为 `null` 或**不属于当前平台实现的类型**时，必须**静默回退**至 `ItemDisplayConverter` 默认文本呈现，不得抛出平台不匹配异常；
  - 外层点击交互、最小触控热区、无障碍标签及选中态切换由弹窗宿主统一管理。
- **参考实现**：`ApeFree.Apedroid` 已提供 `IApedroidItemPresenter` 与 `ApedroidItemPresenter<TItem>` 并在 `ApedroidSelectionDialog<T>` / `ApedroidMultipleSelectionDialog<T>` 中完成对齐；`ApeFree.ApeDialogs.WPF` 与 `ApeFree.ApeDialogs.Maui` 暂待同步。

## 4. 验收要点

- [ ] `Columns` 默认为 `1`，`ItemPresenter` 默认为 `null`，现有调用方零改动兼容
- [ ] `Columns >= 2` 时尾行等宽对齐、间距合理，且保留默认文本呈现能力
- [ ] 传入本平台 `ItemPresenter` 子类时正确渲染并在选中态变更（含多选全选/反选）时同步更新视图
- [ ] 传入非本平台 `IDialogItemPresenter` 实现时静默回退至 `ItemDisplayConverter`
