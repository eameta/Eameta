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
using System.Reflection;
using System.Text;
using Ea.Data;
using Ea.Data.Triggering;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class RoleTriggerProvider : AbstractDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            List<IDataTrigger> triggers = new List<IDataTrigger>();

            // 自身对应自身的关系
            foreach(string entityName in runningContext.Service<IEntityService>().Configurator.TagManager.GetEntityNames(RoleEntityTag.NAME))
            {
                Entity entity = runningContext.Service<IEntityService>().Get(entityName);
                triggers.Add(new RoleAddingTrigger(entity));
                triggers.Add(new RoleDeletingTrigger(entity));
                triggers.Add(new RoleDeletedTrigger(entity));
            }

            RoleInheritBentitySpec bentitySpec = BentitySpec.Get<RoleInheritBentitySpec>(runningContext);
            foreach (RoleInheritItem roleInheritItem in bentitySpec.Items)
            {
                triggers.Add(new RoleInheritItemAddingTrigger(bentitySpec, roleInheritItem));
                triggers.Add(new RoleInheritItemModifyingTrigger(bentitySpec, roleInheritItem));
                triggers.Add(new RoleInheritItemDeletingTrigger(bentitySpec, roleInheritItem));
            }

            return triggers;
        }
    }
}
