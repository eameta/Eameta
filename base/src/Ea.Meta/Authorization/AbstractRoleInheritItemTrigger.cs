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
    /// 角色继承项对应的表数据增删改基类，重算相关的角色继承数据
    /// </summary>
    abstract class AbstractRoleInheritItemTrigger : AbstractDataTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="template"></param>
        /// <param name="roleInheritBentitySpec"></param>
        /// <param name="roleInheritItem"></param>
        /// <param name="dataStatus"></param>
        /// <param name="triggerStage"></param>
        protected AbstractRoleInheritItemTrigger(Comb template, RoleInheritBentitySpec roleInheritBentitySpec, RoleInheritItem roleInheritItem, DataStatus dataStatus, DataTriggerStage triggerStage)
            : base(roleInheritItem.Id.Xor(template), roleInheritItem.EntityName, dataStatus, roleInheritItem.ListenFields, triggerStage)
        {
            RoleInheritBentitySpec = roleInheritBentitySpec;
            RoleInheritItem = roleInheritItem;
            SourceMetaModel = roleInheritBentitySpec;
        }

        /// <summary>
        /// 
        /// </summary>
        protected RoleInheritBentitySpec RoleInheritBentitySpec
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected RoleInheritItem RoleInheritItem
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fromDataKey"></param>
        /// <param name="toDataKey"></param>
        protected void Save(IRunningContext runningContext, DataKey fromDataKey, DataKey toDataKey)
        {
            if (fromDataKey.IsEmpty || toDataKey.IsEmpty)
            {
                return;
            }

            Edata adding = RoleInheritBentitySpec.Bentity.CreateNew(runningContext);
            adding.SetDataKey(RoleInheritBentitySpec.FromBfield.EntityBicite, fromDataKey);
            adding.SetDataKey(RoleInheritBentitySpec.ToBfield.EntityBicite, toDataKey);

            if (RoleInheritBentitySpec.Bentity.Entity.HasIdField)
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fromDataKey"></param>
        /// <param name="toDataKey"></param>
        protected void Delete(IRunningContext runningContext, DataKey fromDataKey, DataKey toDataKey)
        {
            if (fromDataKey.IsEmpty || toDataKey.IsEmpty)
            {
                return;
            }

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(RoleInheritBentitySpec.EntityName)
                .Add(RoleInheritBentitySpec.FromBfield.EntityBicite.BuildEq(fromDataKey))
                .Add(RoleInheritBentitySpec.ToBfield.EntityBicite.BuildEq(toDataKey));

            if (RoleInheritBentitySpec.Bentity.Entity.HasIdField)
            {
                // 有Id表
                foreach(Edata data in criteria.List())
                {
                    EdataDeleteCommand.Execute(runningContext, data.DataKey);
                }
            }
            else
            {
                // 无Id表
                criteria.Delete();
            }
        }
    }
}
