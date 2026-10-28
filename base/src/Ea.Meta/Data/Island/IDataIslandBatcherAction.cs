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

namespace Ea.Data.Island
{
    /// <summary>
    /// 数据岛批处理器动作，用于在执行过程中生成动作，比如：遇到子表变化时为主表生成聚合动作
    /// </summary>
    public interface IDataIslandBatcherAction
    {
        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="batcher"></param>
        void Execute(IRunningContext runningContext, DataIslandBatcher batcher);
    }
}
