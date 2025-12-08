using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [EnumCssGroup]
    [GuidAttribute("80fa9c03-9887-4880-a1ff-dd15edc34d33")] //039cfa8087988048a1ffdd15edc34d33
    public enum BiciteBfieldHtmlCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(typeof(BiciteBfieldHtml))]
        [EnumCssName(EnumCssType.Meta, "039cfaa7c373db4a96b84a7b297aaf4e", FixedName = "ea-bicitebfieldhtml-normal")]
        Normal,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Span)]
        [EnumCssName(EnumCssType.Inbuilt, "entity-part")]
        EntityPart,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Span)]
        [EnumCssName(EnumCssType.Inbuilt, "token-part")]
        TokenPart
    }
}
