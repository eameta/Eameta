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
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Json;
using Ea.Web.Css;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.UI;

/// <summary>
/// 页面根容器
/// </summary>
public sealed class PageRoot : AbstractHtmlContainerElementControl, INamingContainer
{
    /// <summary>
    /// 
    /// </summary>
    public PageRoot(): base(HtmlTag.Div)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public override bool IsShowClientId { get => false; set { } }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        AddAttribute("ea-root", null);
    }
}
