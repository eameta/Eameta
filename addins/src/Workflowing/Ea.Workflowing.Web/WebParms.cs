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
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    internal static class WebParms
    {
        /// <summary>
        /// 流程实例ID
        /// </summary>
        public const string WORKFLOW_INSTANCE = "wi";

        /// <summary>
        /// 流程ID
        /// </summary>
        public const string WORKFLOW = "w";

        /// <summary>
        /// 节点实例ID
        /// </summary>
        public const string ACTIVITY_INSTANCE = "ai";

        /// <summary>
        /// 节点ID
        /// </summary>
        public const string ACTIVITY = "a";

        /// <summary>
        /// 工作项ID
        /// </summary>
        public const string WORK_ITEM = "wit";

        /// <summary>
        /// 数据全键
        /// </summary>
        public const string DATA_KEY = "dk";
    }
}
