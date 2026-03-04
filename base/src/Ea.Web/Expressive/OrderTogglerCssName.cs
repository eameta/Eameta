using Ea.Web.Css;
using Ea.Web.Data.Grouping;
using System.Runtime.InteropServices;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [EnumCssTarget(typeof(BfieldOrderToggler))]
    [EnumCssTarget(typeof(GroupBySectionOrderToggler))]
    [EnumCssGroup]
    [GuidAttribute("ab637f03-325b-42d3-8063-db3d7d4e829c")] //037f63ab5b32d3428063db3d7d4e829c
    public enum OrderTogglerCssName
    {
        /// <summary>
        /// 常规样式
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "037f63abb8dcb246b31deaf0b262936b", FixedName = "ea-order-toggler")]
        Normal,
        /// <summary>
        /// order-toggler-none
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-toggler-none")]
        OrderTogglerNone,
        /// <summary>
        /// order-toggler-asc
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-toggler-asc")]
        OrderTogglerAsc,
        /// <summary>
        /// order-toggler-desc
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-toggler-desc")]
        OrderTogglerDesc
    }
}
