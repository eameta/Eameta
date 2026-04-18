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

using Ea.Web;
using Ea.Web.Css;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    [EnumCssGroup]
    [GuidAttribute("ee2d9d03-5e98-4c89-be6d-64ca744287e6")] //039d2dee985e894cbe6d64ca744287e6
    public enum WorkflowCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(typeof(WorkflowGraph))]
        [EnumCssName(EnumCssType.Meta, "039d2df0087f6d49941f77cb31ab1a74", FixedName = "ea-workflow-graph")]
        Graph
    }
}
