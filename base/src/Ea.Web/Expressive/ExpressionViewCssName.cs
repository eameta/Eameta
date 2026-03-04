using Ea.Web.Css;
using Ea.Web.Data.Grouping;
using System.Runtime.InteropServices;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [EnumCssTarget(typeof(AbstractExpressionView))]
    [EnumCssGroup]
    [GuidAttribute("eda19503-84c8-4826-acd4-2ca5e3214671")] //0395a1edc8842648acd42ca5e3214671
    public enum ExpressionViewCssName
    {
        /// <summary>
        /// 常规样式
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0395a1ee05b7bc448fb97c2b3c9b2ad8", FixedName = "ea-expression-view")]
        Normal
    }
}
