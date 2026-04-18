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
    [EnumCssTarget(HtmlTag.Div)]
    [EnumCssGroup]
    [GuidAttribute("b7d77403-4bec-4134-92ef-7395a05e2eae")] //0374d7b7ec4b344192ef7395a05e2eae
    public enum MdiPartCssName
    {
        /// <summary>
        /// 页头
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0374d7b81aa4854ba8087653c6d780e1", FixedName = "ea-mdipart-head")]
        Head,
        /// <summary>
        /// 查询区
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0374d7b83f1ccf4089bf8b0a051712c0", FixedName = "ea-mdipart-query")]
        Query,
        /// <summary>
        /// 主体
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0374d7b89618774bbaa059d56b57b81f", FixedName = "ea-mdipart-body")]
        Body,
        /// <summary>
        /// 表格区
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0388d6c7aa09924485aefdfb0d0b9f09", FixedName = "ea-mdipart-table")]
        Table,
        /// <summary>
        /// 分页条区
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0388d6c8e34ca340b95369139dece6d2", FixedName = "ea-mdipart-pagination")]
        Pagination,
        /// <summary>
        /// 其它信息区
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "039be2d42f421f429179ee6fecd195e1", FixedName = "ea-mdipart-pagination-others")]
        PaginationOthers,
        /// <summary>
        /// 主体表单区
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0374d7b8b6e5ea43a83439c164a5362f", FixedName = "ea-mdipart-bodysheet")]
        BodySheet,
        /// <summary>
        /// 页脚
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0374d7b8d5e5dd4c9f8ce021398345ec", FixedName = "ea-mdipart-foot")]
        Foot
    }
}
