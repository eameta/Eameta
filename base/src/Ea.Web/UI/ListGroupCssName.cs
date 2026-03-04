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
    [GuidAttribute("b6d77403-2ae2-4893-825d-95c17896e354")] //0374d7b6e22a9348825d95c17896e354
    public enum ListGroupCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssTarget(HtmlTag.Ol)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group")]
        ListGroup,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssTarget(HtmlTag.Ol)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-flush")]
        ListGroupFlush,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item")]
        ListGroupItem,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-action")]
        ListGroupItemAction,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-primary")]
        ListGroupItemPrimary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-secondary")]
        ListGroupItemSecondary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-success")]
        ListGroupItemSuccess,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-danger")]
        ListGroupItemDanger,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-warning")]
        ListGroupItemWarning,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-info")]
        ListGroupItemInfo,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-light")]
        ListGroupItemLight,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-dark")]
        ListGroupItemDark
    }
}
