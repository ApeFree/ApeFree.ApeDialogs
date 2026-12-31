# 移除 `DialogLocalization` 静态本地化类

- **日期**：2026-12-30
- **对应版本**：`1.1.0.0-alpha61230`（Commit `760fddb`）
- **变更类型**：移除
- **是否破坏性变更**：是（移除了公开静态类 `DialogLocalization`）

## 1. 变更摘要与动机

`ApeFree.ApeDialogs` 定位为零 UI 依赖的跨平台 Dialog 标准契约库，不应将绑定 `CultureInfo.CurrentUICulture` 的中英文业务展示文案下沉到核心库。原有 `DialogLocalization` 不可注入/替换，且全部 `DialogSettings` 默认按钮文案均未接入它。本次彻底剥离该类，将本地化职责交还上层应用或 UI 实现层。

## 2. API 签名变更

- **移除**：`ApeFree.ApeDialogs.DialogLocalization`（原路径 `ApeFree.ApeDialogs/Localization/DialogLocalization.cs`）
  - 移除成员：`IsChinese`、`Confirm`、`Cancel`、`Reset`、`Close`、`RequiredFieldEmpty`、`ValueOutOfRange`、`TextLengthExceeded`、`PasswordLengthExceeded`、`ByteDataEmpty`、`ByteLengthLessThan`、`ByteLengthExceeded`、`InvalidHexFormat`、`HexLengthMustBeEven`、`HexContainsInvalidChars`、`InvalidDateFormat`、`DateFormatExpected`、`InvalidNumberFormat`
- **行为调整**：`ApeFree.ApeDialogs.Settings.SheetField` 中 `TextField`、`PasswordField`、`HexBytesField`、`NumberField` 的内置 `Validate()` 失败消息改为中性英文默认提示：
  - `Text length cannot exceed {MaximumLength} characters.`
  - `Password length cannot exceed {MaximumLength} characters.`
  - `Byte data cannot be empty.`
  - `Byte length cannot be less than {MinimumLength}.`
  - `Byte length cannot exceed {MaximumLength}.`
  - `Value must be between {Minimum} and {Maximum}.`

## 3. 下游实现要求与回退策略

- 移除任何对 `DialogLocalization` 的直接引用，改为各实现库自身的中性英文默认提示或由应用层通过配置/自定义校验覆盖。
- **对齐状态参考**：`ApeFree.ApeDialogs.WPF` 已于提交 `6b6a418` 完成同步；`ApeFree.ApeDialogs.Maui` 与 `ApeFree.Apedroid` 原本无引用，无需额外代码变更（如需统一表单解析提示语言，可在各自库内按需调整）。

## 4. 验收要点

- [ ] 全仓无 `DialogLocalization` 引用且编译通过
- [ ] `SheetField` 内置校验失败时返回中性英文默认提示，不依赖 `CultureInfo.CurrentUICulture`
- [ ] 应用层可通过自定义 `Validator` 与 `DialogOption.Text` 完整控制本地化文案
