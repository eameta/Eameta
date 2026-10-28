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

using Ea.Data;
using Ea.Data.Command;
using Ea.Data.Triggering;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization
{
    /// <summary>
    /// 新增角色时，同步新增角色关系（及自身指向自身的关系）
    /// </summary>
    sealed class RoleAddingTrigger : AbstractDataTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        internal RoleAddingTrigger(Entity entity)
            : base(entity.Id.Xor(Plain.DeserializeComb("037a2200c1a9f24bb597554b6728c17f")), entity.Name, DataStatus.New, null, DataTriggerStage.After)
        {
            SourceMetaModel = entity;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            RoleInheritBentitySpec bentitySpec = RoleInheritBentitySpec.Get<RoleInheritBentitySpec>(runningContext);

            Edata adding = bentitySpec.Bentity.CreateNew(runningContext);
            adding.SetDataKey(bentitySpec.FromBfield.EntityBicite, data.DataKey);
            adding.SetDataKey(bentitySpec.ToBfield.EntityBicite, data.DataKey);

            if (bentitySpec.Bentity.Entity.HasIdField)
            {
                // 有Id表
                EdataAddCommand.Execute(runningContext, adding);
            }
            else
            {
                // 无Id表
                runningContext.Actuator<IDao>().Save(adding);
            }
        }
    }
}
