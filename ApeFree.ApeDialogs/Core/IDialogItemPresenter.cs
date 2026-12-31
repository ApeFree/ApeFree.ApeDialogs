namespace ApeFree.ApeDialogs.Core
{
    /// <summary>
    /// 跨平台选项自定义呈现器契约标记接口。
    /// 各 UI 实现库提供对应的平台泛型基类（如 ApedroidItemPresenter&lt;TItem&gt;）；
    /// 当呈现器为空或与当前平台不匹配时，实现方应静默回退至 ItemDisplayConverter 文本呈现。
    /// </summary>
    public interface IDialogItemPresenter
    {
    }
}
