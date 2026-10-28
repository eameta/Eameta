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

namespace Ea.Meta
{
    /// <summary>
    /// 元数据变更事务状态
    /// </summary>
    public enum MetaTransactionStatus
    {
        /// <summary>
        /// 活跃（尚未提交，暂存区内容可见）
        /// </summary>
        Active = 0,

        /// <summary>
        /// 已提交
        /// </summary>
        Committed = 1,

        /// <summary>
        /// 已放弃
        /// </summary>
        Abandoned = 2
    }
}
