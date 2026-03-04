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
