using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [EnumCssGroup]
    [GuidAttribute("bad77403-17c3-4080-8dfe-8f59f68cb70a")] //0374d7bac31780408dfe8f59f68cb70a
    public enum PaginationCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssName(EnumCssType.Inbuilt, "pagination")]
        Pagination,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssName(EnumCssType.Inbuilt, "pagination-lg")]
        PaginationLg,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssName(EnumCssType.Inbuilt, "pagination-sm")]
        PaginationSm,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssName(EnumCssType.Inbuilt, "page-item")]
        PageItem,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(typeof(HtmlSpan))]
        [EnumCssName(EnumCssType.Inbuilt, "page-link")]
        PageLink,
        /// <summary>
        /// 普通文本（扩展）
        /// </summary>
        [EnumCssTarget(typeof(HtmlSpan))]
        [EnumCssName(EnumCssType.Inbuilt, "page-text")]
        PageText,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(typeof(Pagination))]
        [EnumCssName(EnumCssType.Meta, "0374d7ee00c817439fb4ed6bfecf4bb7", FixedName = "ea-pager")]
        Pager
    }
}
