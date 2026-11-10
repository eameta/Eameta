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

using Ea.Authorization;
using Ea.Data;
using Ea.Workflowing.Persistent;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("3ef47d03-e4fb-4fa0-8db7-27b24a3776e1")] //037df43efbe4a04f8db727b24a3776e1
    public sealed class ActivityExecutor : ActivityWorkItem
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        /// <param name="data"></param>
        internal override void Load(WorkflowWorkItemBentitySpec bentitySpec, Edata data)
        {
            base.Load(bentitySpec, data);

            Result = data.GetEnum<ActivityWorkItemResult>(bentitySpec.ResultBfield.EntityFieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        public override ActivityWorkItemType Type => ActivityWorkItemType.Executor;

        /// <summary>
        /// 
        /// </summary>
        public ActivityWorkItemResult Result
        {
            get;
            set;
        }

        /// <summary>
        /// 获取结果显示名（后期可能在节点上提供结果自定义名）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string NullsafeGetResultDisplayName(IRunningContext runningContext)
        {
            return runningContext.GetString(Result);
        }

        /// <summary>
        /// 进行操作
        /// </summary>
        internal void Fire()
        {
            CompletedAt = DateTimeUtil.Now();
            IsCompleted = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ActivityExecutor Next()
        {
            return (ActivityExecutor)Container?.GetNext(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public override void FillTo(IRunningContext runningContext, Edata data)
        {
            base.FillTo(runningContext, data);

            WorkflowWorkItemBentitySpec bentitySpec = BentitySpec.Get<WorkflowWorkItemBentitySpec>(runningContext);
            data[bentitySpec.ResultBfield.EntityFieldName] = Result;
        }
    }
}
