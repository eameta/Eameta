using System.Runtime.InteropServices;
using Ea.Authorization;
using Ea.Web.Authorization;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 首页（移动设备）
    /// </summary>
    [Presence]
    [ModuleCheckSkip]
    [XmlSerializable]
    [PageType(PageType.Mdi, FormType.None, PageStyle = PageStyle.None)]
    [ResponderExtension(typeof (DefaultMobileResponderExtension), Category = ResponderCategory.Other)]
    [GuidAttribute("b0499f03-687e-456e-858f-cf5569d672aa")] //039f49b07e686e45858fcf5569d672aa
    public sealed class DefaultMobile : AbstractDesignablePageControl<DefaultMobileResponderExtension>
    {
    }
}