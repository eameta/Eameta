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
    [EnumCssTarget(typeof(OneDimCellPanel))]
    [EnumCssGroup]
    [GuidAttribute("bad77403-d325-4a75-91cd-7bc52344474a")] //0374d7ba25d3754a91cd7bc52344474a
    public enum OneDimCellPanelCssName
    {
        /// <summary>
        /// 表单
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0374d7ba4405f348847ecb715b51bcfa", FixedName = "ea-1dcellpanel-form")]
        Form
    }
}
