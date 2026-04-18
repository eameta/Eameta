// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
    [GuidAttribute("d3d57403-615a-4305-94e0-0f21afc39132")] //0374d5d35a61054394e00f21afc39132
    public enum CardCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "card")]
        Card,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.H1)]
        [EnumCssTarget(HtmlTag.H2)]
        [EnumCssTarget(HtmlTag.H3)]
        [EnumCssTarget(HtmlTag.H4)]
        [EnumCssTarget(HtmlTag.H5)]
        [EnumCssTarget(HtmlTag.H6)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "card-header")]
        CardHeader,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "card-footer")]
        CardFooter,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Img)]
        [EnumCssName(EnumCssType.Inbuilt, "card-img")]
        CardImg,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Img)]
        [EnumCssName(EnumCssType.Inbuilt, "card-img-top")]
        CardImgTop,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Img)]
        [EnumCssName(EnumCssType.Inbuilt, "card-img-bottom")]
        CardImgBottom,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "card-img-overlay")]
        CardImgOverlay,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.H1)]
        [EnumCssTarget(HtmlTag.H2)]
        [EnumCssTarget(HtmlTag.H3)]
        [EnumCssTarget(HtmlTag.H4)]
        [EnumCssTarget(HtmlTag.H5)]
        [EnumCssTarget(HtmlTag.H6)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "card-title")]
        CardTitle,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.H2)]
        [EnumCssTarget(HtmlTag.H3)]
        [EnumCssTarget(HtmlTag.H4)]
        [EnumCssTarget(HtmlTag.H5)]
        [EnumCssTarget(HtmlTag.H6)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "card-subtitle")]
        CardSubtitle,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "card-body")]
        CardBody,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.P)]
        [EnumCssName(EnumCssType.Inbuilt, "card-text")]
        CardText,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssName(EnumCssType.Inbuilt, "card-link")]
        CardLink,
        /// <summary>
        /// 多个Card并排显示，无间隔
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "card-group")]
        CardGroup,
        /// <summary>
        /// 多个Card并排显示，有间隔
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "card-deck")]
        [Obsolete]
        CardDeck,
        /// <summary>
        /// 多个Card分栏显示
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "card-columns")]
        [Obsolete]
        CardColumns,
        /// <summary>
        /// 仪表盘
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Meta, "039d8067b753a546b7085b678ad80f60", FixedName = "ea-dashboard")]
        Dashboard

    }
}
