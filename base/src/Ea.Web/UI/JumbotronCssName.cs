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
    /// 超大屏幕
    /// </summary>
    [EnumCssTarget(HtmlTag.Div)]
    [EnumCssGroup]
    [GuidAttribute("b4d77403-a69d-4b87-a60a-edea616be209")] //0374d7b49da6874ba60aedea616be209
    public enum JumbotronCssName
    {
        [EnumCssName(EnumCssType.Inbuilt, "jumbotron")]
        Jumbotron,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "jumbotron-fluid")]
        JumbotronFluid
    }
}
