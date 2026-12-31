using System;
using System.Collections.Generic;
using ApeFree.ApeDialogs.Core;
using ApeFree.ApeDialogs.Theme;

namespace ApeFree.ApeDialogs.Settings
{
    /// <summary>
    /// 多选对话框配置。
    /// </summary>
    /// <typeparam name="T">选项数据类型</typeparam>
    public class MultipleSelectionDialogSettings<T> : DialogSettings<IReadOnlyList<T>>
    {
        /// <summary>
        /// 确认选项。
        /// </summary>
        public DialogOption ConfirmOption { get; set; } = new("Confirm", DialogOptionTag.Positive);

        /// <summary>
        /// 取消选项。
        /// </summary>
        public DialogOption CancelOption { get; set; } = DialogOption.CreateCancelOption();

        /// <summary>
        /// 全选选项。
        /// </summary>
        public DialogOption SelectAllOption { get; set; } = new("All", DialogOptionTag.Functional);

        /// <summary>
        /// 反选选项。
        /// </summary>
        public DialogOption ReverseSelectedOption { get; set; } = new("Reverse", DialogOptionTag.Functional);

        /// <summary>
        /// 选项显示文本转换器（用于默认文本呈现、无障碍语义与跨平台回退）。
        /// </summary>
        public Func<T, string> ItemDisplayConverter { get; set; } = item => item?.ToString() ?? string.Empty;

        /// <summary>
        /// 选项网格列数（布局提示，默认为 1；小于 1 按 1 处理，实现方可按屏幕宽度自适应收敛）。
        /// </summary>
        public int Columns { get; set; } = 1;

        /// <summary>
        /// 可选的平台自定义选项呈现器；为空或与当前平台不匹配时静默回退至 <see cref="ItemDisplayConverter"/>。
        /// </summary>
        public IDialogItemPresenter? ItemPresenter { get; set; }

        /// <inheritdoc/>
        public override IReadOnlyList<DialogOption> DefaultOptions => new[] { ConfirmOption, CancelOption, SelectAllOption, ReverseSelectedOption };
    }
}
