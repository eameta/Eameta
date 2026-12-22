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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    [EnumText]
    [GuidAttribute("071b9103-f902-4d3a-ae0e-331f1d000ae3")] //03911b0702f93a4dae0e331f1d000ae3
    public enum WorkflowUsualText
    {
        /// <summary>
        /// 节点
        /// </summary>
        Activities,
        /// <summary>
        /// 分派
        /// </summary>
        ActivityAllocate,
        /// <summary>
        /// 流程{流程号}:分派
        /// </summary>
        ActivityAllocate0,
        /// <summary>
        /// 抄送
        /// </summary>
        ActivityCc,
        /// <summary>
        /// 流程{流程号}:抄送
        /// </summary>
        ActivityCc0,
        /// <summary>
        /// 完成
        /// </summary>
        ActivityComplete,
        /// <summary>
        /// 主办
        /// </summary>
        ActivityExecute,
        /// <summary>
        /// 流程{流程号}:主办
        /// </summary>
        ActivityExecute0,
        /// <summary>
        /// 仅保存
        /// </summary>
        ActivitySaveOnly,
        /// <summary>
        /// 后加签
        /// </summary>
        AddPostManualActivity,
        /// <summary>
        /// 前加签
        /// </summary>
        AddPreManualActivity,
        /// <summary>
        /// 送审
        /// </summary>
        CreateWorkflow,
        /// <summary>
        /// 办理设置
        /// </summary>
        DoingOptions,
        /// <summary>
        /// 审批设置
        /// </summary>
        ExecutingOptions,
        /// <summary>
        /// 运行过程
        /// </summary>
        RunProcessing,
        /// <summary>
        /// 查看流程{流程号}-{状态}
        /// </summary>
        ViewWorkflow0_1,
        /// <summary>
        /// 工作项
        /// </summary>
        WorkItems
    }
}
