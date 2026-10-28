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
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 数据岛服务接口
    /// </summary>
    public interface IDataIslandService
    {
        /// <summary>
        /// 直接创建数据岛
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IDataIsland Create(IRunningContext runningContext);

        /// <summary>
        /// 获取数据岛（找不到时抛出异常）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        IDataIsland Get(IRunningContext runningContext, Comb id);

        /// <summary>
        /// 获取数据岛（没有时自动创建）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        IDataIsland EnsureGet(IRunningContext runningContext, Comb id);

        /// <summary>
        /// 尝试获取数据岛
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="island"></param>
        /// <returns></returns>
        bool TryGet(IRunningContext runningContext, Comb id, out IDataIsland island);

        /// <summary>
        /// 保存数据岛
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIsland"></param>
        void Save(IRunningContext runningContext, IDataIsland dataIsland);

        /// <summary>
        /// 保存数据岛
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIsland"></param>
        Task SaveAsync(IRunningContext runningContext, IDataIsland dataIsland);

    }
}
