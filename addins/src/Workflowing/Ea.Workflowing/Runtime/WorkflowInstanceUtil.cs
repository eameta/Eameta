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
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Spec;
using Ea.Workflowing.Persistent;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 流程实例辅助方法
    /// </summary>
    public static class WorkflowInstanceUtil
    {
        /// <summary>
        /// 尝试获取当前用户可处理的流程实例（优先工作项，其次待分派）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="instanceDataList">流程实例数据（建议按最近在前排序）</param>
        /// <param name="instanceData">命中的流程实例数据</param>
        /// <param name="workItem">命中的工作项</param>
        /// <param name="unallocated">是否命中待分派</param>
        /// <returns></returns>
        public static bool TryGetProcessing(IRunningContext runningContext, IEnumerable<Edata> instanceDataList,
            out Edata instanceData, out ActivityWorkItem workItem, out bool unallocated)
        {
            ArgumentNullException.ThrowIfNull(runningContext);
            ArgumentNullException.ThrowIfNull(instanceDataList);

            instanceData = null;
            workItem = null;
            unallocated = false;

            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(runningContext);
            DataKey userKey = Principal.Current.Identity.UserKey;

            foreach (Edata data in instanceDataList)
            {
                WorkflowInstanceStatus status = data.GetEnum<WorkflowInstanceStatus>(bentitySpec.StatusBfield.EntityFieldName);
                if (!WorkflowInstanceStatusUtil.IsProcessing(status))
                {
                    continue;
                }

                try
                {
                    WorkflowInstance workflowInstance = WorkflowPersistence.Get(runningContext, data);

                    ActivityWorkItem activityWorkItem = workflowInstance.GetActivedUnfiredWorkItem(userKey);
                    if (activityWorkItem != null)
                    {
                        instanceData = data;
                        workItem = activityWorkItem;
                        return true;
                    }

                    if (workflowInstance.Activities.FindUnallocated(userKey) != null)
                    {
                        instanceData = data;
                        unallocated = true;
                        return true;
                    }
                }
                catch
                {
                    // 单个实例加载失败时跳过，不影响其它实例或详情页展示
                }
            }

            return false;
        }
    }
}
