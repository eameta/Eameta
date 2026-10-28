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
using System.Reflection;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DataSchemaPreparation : IDataSchemaPreparation
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Execute(IRunningContext runningContext)
        {
            // 配置了跳过数据架构同步时不做同步，便于元数据有错误时进入平台修复
            if (DataConfigurationSection.GetCurrent().SkipSchemaSynchronization)
            {
                Logger.Warn("配置了跳过数据架构同步（Ea.Data 配置节的 SkipSchemaSynchronization 为真），本步骤不做数据库架构同步。");
                return;
            }

            EntityConfigurator configurator = runningContext.Service<IEntityService>().Configurator;
            configurator.SynchronizeSchema(runningContext, null, false);
        }
    }
}
