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

using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 
    /// </summary>
    [EnumBfieldAttribute]
    public enum WorkflowInstanceStatus
    {
        /// <summary>
        /// 初始化
        /// </summary>
        Initiated = 0,
        /// <summary>
        /// 运行中
        /// </summary>
        Running = 100,
        /// <summary>
        /// 退回，优先级3（将流程打回给发起人修改）
        /// </summary>
        Returned = 120,
        /// <summary>
        /// 逾期，优先级5
        /// </summary>
        Overdue = 140,
        /// <summary>
        /// 加签，优先级6
        /// </summary>
        Additional = 160,
        /// <summary>
        /// 已转交，优先级7
        /// </summary>
        Forwarded = 180,
        /// <summary>
        /// 审批中（(100,200]范围都是审批中，流程正常运行）
        /// </summary>
        Active = 200,

        /// <summary>
        /// 待分派，优先级2（如需要指定审批人，需要人工干预）
        /// </summary>
        Unallocated = 400,

        /// <summary>
        /// 撤销，优先级2（发起人主动终止）
        /// </summary>
        Withdrawn = 500,
        /// <summary>
        /// 拒绝，优先级1
        /// </summary>
        Refused = 550,
        /// <summary>
        /// 通过，优先级1
        /// </summary>
        Agreed = 600
    }

    /// <summary>
    /// 流程实例状态辅助方法
    /// </summary>
    public static class WorkflowInstanceStatusUtil
    {
        /// <summary>
        /// 是否为进行中的状态（需要处理或可处理）
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static bool IsProcessing(WorkflowInstanceStatus status)
        {
            return status == WorkflowInstanceStatus.Running
                || status == WorkflowInstanceStatus.Returned
                || status == WorkflowInstanceStatus.Overdue
                || status == WorkflowInstanceStatus.Additional
                || status == WorkflowInstanceStatus.Forwarded
                || status == WorkflowInstanceStatus.Active
                || status == WorkflowInstanceStatus.Unallocated;
        }
    }
}
