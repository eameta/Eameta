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

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    public class WorkflowVersionHistory
    {
        /// <summary>
        /// 
        /// </summary>
        internal WorkflowVersionHistory(Comb originalId)
        {
            OriginalId = originalId;
            Versions = new WorkflowVersions(this);
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb OriginalId
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public WorkflowVersions Versions
        {
            get;
        }

        /// <summary>
        /// 已发布的流程
        /// </summary>
        public Workflow Released
        {
            get;
            internal set;
        }

        /// <summary>
        /// 修订中的流程
        /// </summary>
        public Workflow Revising
        {
            get;
            internal set;
        }

        /// <summary>
        /// 已废弃的流程（已废弃中的最新版本）
        /// </summary>
        public Workflow Obsolete
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        internal void Initialize()
        {
            Versions.Initialize();
        }
    }
}
