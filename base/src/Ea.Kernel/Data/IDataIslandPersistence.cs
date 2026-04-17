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
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 数据岛持久化器接口
    /// </summary>
    public interface IDataIslandPersistence
    {
        /// <summary>
        /// 尝试获取
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="dataIsland"></param>
        /// <returns></returns>
        bool TryGet(IRunningContext runningContext, Comb id, out IDataIsland dataIsland);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns>找到返回DataIsland，未找到返回null</returns>
        Task<IDataIsland?> TryGetAsync([DisallowNull] IRunningContext runningContext, Comb id, CancellationToken cancellationToken = default);

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIsland"></param>
        void Save(IRunningContext runningContext, IDataIsland dataIsland);

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIsland"></param>
        Task SaveAsync(IRunningContext runningContext, IDataIsland dataIsland);
    }
}
