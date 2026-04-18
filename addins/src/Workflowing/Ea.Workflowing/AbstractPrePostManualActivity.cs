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

using Ea.Globalization;
using Ea.Workflowing.Runtime;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 前后加签人工节点基类
    /// </summary>
    public abstract class AbstractPrePostManualActivity : AbstractManualActivity
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override ManualType GetManualType(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return instance.RootActivity.ManualType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override ManualWorkType GetWorkType(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return instance.RootActivity.WorkType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override ManualWorkOrder GetWorkOrder(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return instance.RootActivity.WorkOrder;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override bool GetRefuseFirst(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return instance.RootActivity.RefuseFirst;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override decimal GetEndBoundRatio(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return instance.RootActivity.EndBoundRatio;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override int GetEndBound(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return instance.RootActivity.EndBound;
        }
    }
}
