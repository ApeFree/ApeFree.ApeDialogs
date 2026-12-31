using System;
using System.Windows;
using System.Windows.Controls;
using ApeFree.ApeDialogs.Settings;
using ApeFree.ApeDialogs.Theme;
using ApeFree.ApeDialogs.WPF.Controls;
using ApeFree.ApeDialogs.WPF.Interop;

namespace ApeFree.ApeDialogs.WPF.Dialogs
{
    /// <summary>
    /// 消息对话框（WPF 实现）。
    /// </summary>
    public class WpfMessageDialog : WpfDialogBase<bool>
    {
        private readonly MessageDialogSettings _settings;

        public WpfMessageDialog(MessageDialogSettings settings, IWin32Owner? owner, IDialogTheme theme)
            : base(settings, owner, theme)
        {
            _settings = settings;

            object content;
            if (settings.Lines.Count > 1)
            {
                var panel = new StackPanel();
                for (int i = 0; i < settings.Lines.Count; i++)
                {
                    var text = settings.LineDisplayConverter(settings.Lines[i]);
                    var row = new TextBlock
                    {
                        Text = text,
                        TextWrapping = TextWrapping.Wrap,
                        FontSize = ContentTextBlock.FontSize,
                        Margin = new Thickness(0, 0, 0, i < settings.Lines.Count - 1 ? 8 : 0),
                    };
                    row.SetResourceReference(TextBlock.ForegroundProperty, "ApeTextFillPrimary");
                    panel.Children.Add(row);
                }
                content = panel;
            }
            else
            {
                content = ContentTextBlock;
            }

            var scroll = new ScrollViewer
            {
                Content = content,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Focusable = false,
            };
            Host.SetDialogContent(scroll);

            AddDefaultOptions();
        }

        /// <inheritdoc/>
        public override ApeButton AddOption(DialogOption dialogOption)
        {
            var button = base.AddOption(dialogOption);

            if (ReferenceEquals(dialogOption, _settings.ConfirmOption))
            {
                button.Click += (_, _) => TrySubmit(true);
            }

            return button;
        }

        /// <inheritdoc/>
        protected override void OnConfirmRequested() => TrySubmit(true);
    }
}
