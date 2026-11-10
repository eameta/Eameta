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

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 片段集合的宿主：切片与状态机只需要"表名 + 周期 + 如何重算"三件事。
    /// 抽成接口后，切片逻辑可以不依赖元模型与数据库被验证。
    /// </summary>
    public interface IDigestOwner
    {
        /// <summary>
        /// 摘要表名
        /// </summary>
        string EntityName { get; }

        /// <summary>
        /// 摘要周期
        /// </summary>
        DigestPeriod DigestPeriod { get; }

        /// <summary>
        /// 重算一个时间段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="segment"></param>
        /// <returns>写入目标表的行数</returns>
        int Merge(IRunningContext runningContext, DateTimeSegment segment);
    }
}
