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
