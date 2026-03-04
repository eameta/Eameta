using Ea.Web.Css;
using Ea.Web.Mold;
using System.Runtime.InteropServices;

namespace Ea.Web.UI;

/// <summary>
/// 
/// </summary>
[EnumCssGroup]
[GuidAttribute("53889d03-83b4-49ff-ad5f-75805395d1e0")] //039d8853b483ff49ad5f75805395d1e0
public enum DashboardCssName
{
    /// <summary>
    /// 页面
    /// </summary>
    [EnumCssTarget(typeof(Dashboard))]
    [EnumCssName(EnumCssType.Meta, "039d8855de6f94408f6f2d5e3e963882", FixedName = "ea-dhbd-page")]
    Page,
    /// <summary>
    /// 
    /// </summary>
    [EnumCssTarget(typeof(DashboardPanel))]
    [EnumCssName(EnumCssType.Meta, "039d88570fdf1844b5a7c3015654f7cb", FixedName = "ea-dhbd-panel")]
    Panel
}
