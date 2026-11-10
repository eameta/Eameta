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
using System.Text;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 
    /// </summary>
    [EnumBfieldAttribute]
    public enum ActivityInstanceStatus
    {
        /// <summary>
        /// 未激活
        /// </summary>
        Inactive = 0,
        /// <summary>
        /// 待分派
        /// </summary>
        Unallocated = 100,
        /// <summary>
        /// 逾期
        /// </summary>
        Overdue = 120,
        /// <summary>
        /// 前加签
        /// </summary>
        Pre = 140,
        /// <summary>
        /// 后加签
        /// </summary>
        Post = 160,
        /// <summary>
        /// 已转交
        /// </summary>
        Forwarded = 180,
        /// <summary>
        /// 活动执行中
        /// </summary>
        Active = 200,
        /// <summary>
        /// 退回（将流程打回给发起人修改，修改后再继续审批）
        /// </summary>
        Returned = 300,
        /// <summary>
        /// 撤回（用于发起节点）
        /// </summary>
        Withdrawn = 400,
        /// <summary>
        /// 拒绝
        /// </summary>
        Refuse = 500,
        /// <summary>
        /// 同意
        /// </summary>
        Agree = 600,
        /// <summary>
        /// 完成
        /// </summary>
        Done = 700
    }
}
