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
    /// 表单区域
    /// </summary>
    [EnumCssTarget(typeof(HtmlFieldset))]
    [EnumCssGroup]
    [GuidAttribute("a4d77403-0dcf-424d-b3ec-422001bd254c")] //0374d7a4cf0d4d42b3ec422001bd254c
    public enum FieldsetCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "036c87fd17ad254b8d07ae64e1cc7c87", FixedName = "ea-fieldset")]
        Normal
    }
}
