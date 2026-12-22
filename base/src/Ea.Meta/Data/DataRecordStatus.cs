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

namespace Ea.Data;

/// <summary>
/// 数据记录状态（记录生命周期/审批状态）：草稿、审批中、已退回、已否决、已撤销、已批准、已作废。
/// 无论是否挂接审批流程，数据记录的状态都可以使用这个枚举值来表示。
/// </summary>
[EnumBfield]
public enum DataRecordStatus
{
    /// <summary>
    /// 草稿
    /// </summary>
    Draft = 0,
    /// <summary>
    /// 审批中
    /// </summary>
    InApproval = 10,
    /// <summary>
    /// 已退回 - 流程没结束，修改后从原节点继续，前面已通过的节点不重走。
    /// </summary>
    Returned = 20,
    /// <summary>
    /// 已否决
    /// </summary>
    Rejected = 30,
    /// <summary>
    /// 已撤销 - 发起人自己终止：不是审批人拒绝，流程结束；是否允许再提交看制度。
    /// </summary>
    Withdrawn = 40,
    /// <summary>
    /// 已批准
    /// </summary>
    Approved = 50,
    /// <summary>
    /// 已作废 - 单据无效：不是审批意见，是管理动作，通常终态，不能当有效单据使用。
    /// </summary>
    Invalidated = 60
}
