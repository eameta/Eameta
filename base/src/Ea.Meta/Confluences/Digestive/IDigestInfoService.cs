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

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 摘要信息服务：持有所有摘要表的 <see cref="DigestInfo"/>。
    /// </summary>
    public interface IDigestInfoService : IService
    {
        /// <summary>
        /// 全部摘要信息
        /// </summary>
        /// <returns></returns>
        ICollection<DigestInfo> GetAll();

        /// <summary>
        /// 取指定摘要表的摘要信息；不存在时返回 null
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        DigestInfo Get(string entityName);

        /// <summary>
        /// 状态表是否可用（不可用时摘要功能关闭，但不影响其它功能）
        /// </summary>
        bool IsAvailable { get; }
    }
}
