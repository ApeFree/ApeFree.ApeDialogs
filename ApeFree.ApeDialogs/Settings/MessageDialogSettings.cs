using System;
using System.Collections.Generic;
using ApeFree.ApeDialogs.Core;
using ApeFree.ApeDialogs.Theme;

namespace ApeFree.ApeDialogs.Settings
{
    /// <summary>
    /// 消息对话框配置。
    /// </summary>
    public class MessageDialogSettings : DialogSettings<bool>
    {
        private List<object> _lines = new List<object>();
        private Func<object?, string> _lineDisplayConverter = line => line?.ToString() ?? string.Empty;

        /// <summary>
        /// 过时：请改用 <see cref="Lines"/> 属性。
        /// 直接读写 <see cref="Lines"/>[0]，并在每次变更时同步维护基类 <see cref="DialogSettings.Content"/> 以避免多态引用不一致。
        /// </summary>
        [Obsolete("请改用 Lines 属性以支持多行独立容器与自定义 LinePresenter 呈现。")]
        public new string? Content
        {
            get => _lines.Count > 0 ? ConvertLine(_lines[0]) : null;
            set
            {
                if (value is null)
                {
                    if (_lines.Count == 1)
                    {
                        _lines.Clear();
                    }
                    else if (_lines.Count > 1)
                    {
                        _lines[0] = string.Empty;
                    }
                }
                else
                {
                    if (_lines.Count == 0)
                    {
                        _lines.Add(value);
                    }
                    else
                    {
                        _lines[0] = value;
                    }
                }

                SyncBaseContent();
            }
        }

        /// <summary>
        /// 消息行集合（支持纯文本或任意业务对象；多行时各端按每项独立行容器渲染）。
        /// </summary>
        public IReadOnlyList<object> Lines
        {
            get => _lines;
            set
            {
                _lines = value is null ? new List<object>() : new List<object>(value);
                SyncBaseContent();
            }
        }

        /// <summary>
        /// 行显示文本转换器（用于默认文本呈现、无障碍语义与跨平台回退）。
        /// </summary>
        public Func<object?, string> LineDisplayConverter
        {
            get => _lineDisplayConverter;
            set
            {
                _lineDisplayConverter = value ?? (line => line?.ToString() ?? string.Empty);
                SyncBaseContent();
            }
        }

        /// <summary>
        /// 可选的平台自定义行呈现器；为空或与当前平台不匹配时静默回退至 <see cref="LineDisplayConverter"/>。
        /// </summary>
        public IDialogItemPresenter? LinePresenter { get; set; }

        /// <summary>
        /// 确认选项。
        /// </summary>
        public DialogOption ConfirmOption { get; set; } = new("Confirm", DialogOptionTag.Positive);

        /// <inheritdoc/>
        public override IReadOnlyList<DialogOption> DefaultOptions => new[] { ConfirmOption };

        private string ConvertLine(object? line) => _lineDisplayConverter(line);

        private void SyncBaseContent()
        {
            base.Content = _lines.Count > 0 ? ConvertLine(_lines[0]) : null;
        }
    }
}
