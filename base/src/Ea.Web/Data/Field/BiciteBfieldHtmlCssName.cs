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
