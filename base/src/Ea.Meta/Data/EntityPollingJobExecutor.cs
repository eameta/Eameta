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

using Ea.Authentication.Configuration;
using Ea.Authorization;
using Ea.Data;
using Ea.Scheduling;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 实体数据库任务轮询，比如唯一约束及索引等
    /// TODO：考虑设计成异步执行，不轮询，启动时一次性运行
    /// </summary>
    [PollingJobDescription(Seconds = 1)]
    [GuidAttribute("904f8a03-c296-43d3-ac78-9ea3d108fe72")] //038a4f9096c2d343ac789ea3d108fe72
    sealed class EntityPollingJobExecutor : IPollingJobExecutor
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task Execute()
        {
            using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(EntityPollingJobExecutor)))
            {
                // 先执行唯一索引
                EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
                if (entityConfigurator.ExecuteOneSchemaUniqueAddition(runningContext, null))
                {
                    // 还有未执行
                    return;
                }

                // 继续执行普通索引
                if (((EntityIndexService)runningContext.Service<IEntityIndexService>()).TryPopUnchecked(out EntityIndex entityIndex))
                {
                    entityIndex.EnsureBuild(runningContext);
                }

                // 清理索引
                if (((EntityIndexService)runningContext.Service<IEntityIndexService>()).TryPopUncheckedEntity(out string entityName))
                {
                    EntityIndex.EnsureClear(runningContext, entityName);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Task OnEnd()
        {
            Principal.Clear();
            return Task.CompletedTask;
        }
    }
}
