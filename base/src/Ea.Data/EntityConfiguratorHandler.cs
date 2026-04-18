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

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class EntityConfiguratorHandler : IEntityConfiguratorHandler
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurationSection"></param>
        /// <param name="entities"></param>
        /// <param name="enableCache"></param>
        /// <returns></returns>
        public IEnumerable<Entity> OnBeforeAdding(IRunningContext runningContext, DataConfigurationSection configurationSection, IEnumerable<Entity> entities, bool enableCache)
        {
            List<Entity> results = new List<Entity>();

            foreach (Entity entity in entities)
            {
                if (entity.Tree != null && entity.Tree.GetSpread())
                {
                    results.Add(entity.Tree.CreateSpread());
                }
            }

            return results;
        }
    }
}
