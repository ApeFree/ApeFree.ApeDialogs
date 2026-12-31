# 消息对话框新增 `Lines`、`LineDisplayConverter` 与 `LinePresenter`

- **日期**：2026-12-31
- **对应版本**：`1.3.0.0-alpha61231`
- **变更类型**：新增 / 废弃（`MessageDialogSettings.Content` 标记 `[Obsolete]`）
- **是否破坏性变更**：否（`MessageDialogSettings.Content` 仍保留并直接读写 `Lines[0]`，但未升级的旧版下游实现若仅读取基类 `DialogSettings.Content` 将只看到第 1 行）

## 1. 变更摘要与动机

在实际业务中，消息提示弹窗经常需要将多段信息或一组结构化对象逐项渲染在独立的行容器中（如说明条目、设备/权限清单等）。为延续 `SelectionDialogSettings` / `MultipleSelectionDialogSettings` 已验证的 `IDialogItemPresenter` 设计模式，同时保持 `ApeDialogs` 跨端标准极简，仅在 `MessageDialogSettings` 中引入 `Lines` 集合及对应呈现器与文本转换器。

## 2. API 签名变更

### `MessageDialogSettings`（`ApeFree.ApeDialogs.Settings`）

```csharp
/// <summary>
/// 过时：请改用 <see cref="Lines"/> 属性。
/// 直接读写 <see cref="Lines"/>[0]，并在每次变更时同步维护基类 <see cref="DialogSettings.Content"/>。
/// </summary>
[Obsolete("请改用 Lines 属性以支持多行独立容器与自定义 LinePresenter 呈现。")]
public new string? Content { get; set; }

/// <summary>
/// 消息行集合（支持纯文本或任意业务对象；多行时各端按每项独立行容器渲染）。
/// </summary>
public IReadOnlyList<object> Lines { get; set; }

/// <summary>
/// 行显示文本转换器（用于默认文本呈现、无障碍语义与跨平台回退）。
/// </summary>
public Func<object?, string> LineDisplayConverter { get; set; }

/// <summary>
/// 可选的平台自定义行呈现器；为空或与当前平台不匹配时静默回退至 <see cref="LineDisplayConverter"/>。
/// </summary>
public IDialogItemPresenter? LinePresenter { get; set; }
```

> **多态同步说明**：因 `DialogSettings.Content` 为非虚属性，在每次修改 `MessageDialogSettings.Content`、`Lines` 或 `LineDisplayConverter` 时，内部均会同步刷新基类 `DialogSettings.Content` 为 `Lines[0]` 经 `LineDisplayConverter` 转换后的文本（集合为空时为 `null`）。

## 3. 下游实现要求与回退策略

- **单行且无匹配 `LinePresenter`**：维持各端原有单段文本视觉样式不变；
- **多行（`Lines.Count > 1`）或 `LinePresenter` 匹配当前平台**：
  - 将每项渲染在独立行容器中（如 Android `HigInsetGroupView`、WPF `StackPanel`、WinForms 垂直列表、Console 逐行输出）；
  - 当 `LinePresenter` 为 `null` 或非当前平台类型时，**静默回退**至 `LineDisplayConverter` 默认文本呈现，不得抛异常；
  - 若 `Lines` 为空，回退检查基类 `DialogSettings.Content`（兼顾仅通过基类属性赋值的场景）。
- **同步范围**：`ApeFree.Apedroid`、`ApeFree.ApeDialogs.WPF`、`ApeFree.ApeForms`、`ApeFree.PyramidMenu.Dialogs` 同步对齐。

## 4. 验收要点

- [ ] `MessageDialogSettings.Content` 标记 `[Obsolete]` 且读写直连 `Lines[0]`
- [ ] 通过 `DialogSettings` 基类引用读取 `Content` 与 `MessageDialogSettings.Content` 结果一致
- [ ] `Lines` 为空、`null`、单行、多行及对象集合边界行为正确
- [ ] 传入本平台 `IDialogItemPresenter` 实现时按自定义行视图渲染；不匹配或为空时静默回退至 `LineDisplayConverter`
