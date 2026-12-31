using System.Collections.Generic;
using ApeFree.ApeDialogs.Core;
using ApeFree.ApeDialogs.Settings;
using ApeFree.ApeDialogs.Theme;
using Xunit;

namespace ApeFree.ApeDialogs.Tests
{
    public class DialogSettingsTests
    {
        [Fact]
        public void MessageDialog_DefaultOptions()
        {
            var settings = new MessageDialogSettings();
            Assert.Single(settings.DefaultOptions);
            Assert.Equal("Confirm", settings.DefaultOptions[0].Text);
            Assert.Equal(DialogOptionTag.Positive, settings.DefaultOptions[0].Tag);
        }

        [Fact]
        public void PromptDialog_DefaultOptions()
        {
            var settings = new PromptDialogSettings();
            Assert.Equal(2, settings.DefaultOptions.Count);
            Assert.Equal("Yes", settings.DefaultOptions[0].Text);
            Assert.Equal("No", settings.DefaultOptions[1].Text);
        }

        [Fact]
        public void InputDialog_CancelOption_CancelsDialog()
        {
            var settings = new InputDialogSettings();
            Assert.NotNull(settings.CancelOption.Action);
            var dialog = new TestDialog<string>(settings);
            settings.CancelOption.Action(dialog);
            Assert.True(dialog.DismissHandlerCalled);
        }

        [Fact]
        public void PasswordDialog_InheritsInputDefaults()
        {
            var settings = new PasswordDialogSettings();
            Assert.NotNull(settings.CancelOption);
            Assert.Equal('●', settings.PasswordChar);
        }

        [Fact]
        public void DateTimeDialog_FormatIs24Hour()
        {
            var settings = new DateTimeDialogSettings();
            Assert.Contains("HH", settings.DateTimeFormat);
            Assert.DoesNotContain("hh", settings.DateTimeFormat);
        }

        [Fact]
        public void OpenFileDialog_HasDefaultSearchPattern()
        {
            var settings = new OpenFileDialogSettings();
            Assert.Equal("*", settings.SearchPattern);
        }

        [Fact]
        public void SelectionDialog_UsesItemDisplayConverter()
        {
            var settings = new SelectionDialogSettings<int>();
            Assert.Equal("123", settings.ItemDisplayConverter(123));
            Assert.Equal(1, settings.Columns);
            Assert.Null(settings.ItemPresenter);
        }

        [Fact]
        public void MultipleSelectionDialog_DefaultsAndItemPresenter()
        {
            var presenter = new DummyItemPresenter();
            var single = new SelectionDialogSettings<string> { Columns = 2, ItemPresenter = presenter };
            var multi = new MultipleSelectionDialogSettings<string>();

            Assert.Equal(2, single.Columns);
            Assert.Same(presenter, single.ItemPresenter);
            Assert.Equal(1, multi.Columns);
            Assert.Null(multi.ItemPresenter);

            multi.Columns = 3;
            multi.ItemPresenter = presenter;
            Assert.Equal(3, multi.Columns);
            Assert.Same(presenter, multi.ItemPresenter);
        }

        private sealed class DummyItemPresenter : IDialogItemPresenter
        {
        }

        [Fact]
        public void CancelOption_Factory()
        {
            var option = DialogOption.CreateCancelOption("Cancel");
            Assert.NotNull(option.Action);
            Assert.Equal(DialogOptionTag.Negative, option.Tag);
            Assert.True(option.IsEnabled);
        }

        [Fact]
        public void DialogOption_RecordSemantics()
        {
            var a = new DialogOption("OK");
            var b = new DialogOption("OK");
            var c = a with { Text = "Cancel" };

            Assert.Equal(a, b);
            Assert.NotEqual(a, c);
        }

        [Fact]
        public void OptionSelectedEventArgs_CarriesDialog()
        {
            var settings = new MessageDialogSettings();
            var dialog = new TestDialog<bool>(settings);
            var option = settings.ConfirmOption;
            var args = new OptionSelectedEventArgs(dialog, option);

            Assert.Same(dialog, args.Dialog);
            Assert.Same(option, args.Option);
        }

        [Fact]
        public void Settings_Defaults()
        {
#pragma warning disable CS0618
            var settings = new MessageDialogSettings { Title = "T", Content = "C" };
            Assert.Equal("T", settings.Title);
            Assert.Equal("C", settings.Content);
#pragma warning restore CS0618
            Assert.True(settings.Cancelable);
            Assert.Null(settings.Theme);
        }

        [Fact]
        public void MessageDialog_Lines_And_ObsoleteContent_Sync()
        {
            var settings = new MessageDialogSettings();
            Assert.Empty(settings.Lines);
#pragma warning disable CS0618
            Assert.Null(settings.Content);

            settings.Content = "First";
            Assert.Single(settings.Lines);
            Assert.Equal("First", settings.Lines[0]);
            Assert.Equal("First", ((DialogSettings)settings).Content);

            settings.Lines = new object[] { "A", "B", "C" };
            Assert.Equal(3, settings.Lines.Count);
            Assert.Equal("A", settings.Content);
            Assert.Equal("A", ((DialogSettings)settings).Content);

            settings.Content = "UpdatedA";
            Assert.Equal("UpdatedA", settings.Lines[0]);
            Assert.Equal("B", settings.Lines[1]);
            Assert.Equal("UpdatedA", ((DialogSettings)settings).Content);

            settings.Content = null;
            Assert.Equal(3, settings.Lines.Count);
            Assert.Equal(string.Empty, settings.Content);
            Assert.Equal(string.Empty, ((DialogSettings)settings).Content);

            settings.Lines = new object[] { "Only" };
            settings.Content = null;
            Assert.Empty(settings.Lines);
            Assert.Null(settings.Content);
            Assert.Null(((DialogSettings)settings).Content);
#pragma warning restore CS0618
        }

        [Fact]
        public void MessageDialog_LineDisplayConverter_And_LinePresenter()
        {
            var presenter = new DummyItemPresenter();
            var settings = new MessageDialogSettings
            {
                LineDisplayConverter = obj => $"[{obj}]",
                LinePresenter = presenter,
                Lines = new object[] { 10, 20 }
            };

            Assert.Same(presenter, settings.LinePresenter);
#pragma warning disable CS0618
            Assert.Equal("[10]", settings.Content);
#pragma warning restore CS0618
            Assert.Equal("[10]", ((DialogSettings)settings).Content);
        }
    }
}
