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
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Graphic;
using Ea.Expressive;
using Ea.Organization;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class RoleInheritCalculator : AbstractOrgCalculator
    {
        /// <summary>
        /// 计算
        /// </summary>
        /// <param name="runningContext"></param>
        public void Calculate(IRunningContext runningContext)
        {
            RoleInheritBentitySpec roleInheritSpec = BentitySpec.Get<RoleInheritBentitySpec>(runningContext);

            IDao dao = runningContext.Actuator<IDao>();

            // 写入直接传递关系以及扩展传递关系
            Reachability<DataKey> reachability = new Reachability<DataKey>();
            foreach (RoleInheritItem rii in roleInheritSpec.Items)
            {
                AddTo(dao, reachability, rii);
            }
            reachability.Calculate();

            // 清空关系表
            dao.ClearUp(roleInheritSpec.EntityName);

            // 保存所有传递关系
            Save(runningContext, dao, reachability, roleInheritSpec);

            // 写入自己传递自己的关系
            foreach (string roleEntityName in runningContext.Service<IEntityService>().Configurator.TagManager.GetEntityNames(RoleEntityTag.NAME))
            {
                Entity roleEntity = dao.EntityConfigurator.Get(roleEntityName);
                InsertSelfJoin(dao, roleInheritSpec.FromBfield.EntityBicite, roleInheritSpec.ToBfield.EntityBicite, null, roleEntity, null);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="reachability"></param>
        /// <param name="rii"></param>
        internal static void AddTo(IDao dao, Reachability<DataKey> reachability, RoleInheritItem rii)
        {
            ICriteria criteria = dao.CreateCriteria(rii.EntityName);
            AddCiteSelects(criteria, rii.Entity, rii.FromJoinSequence);
            AddCiteSelects(criteria, rii.Entity, rii.ToJoinSequence);

            SimpleTable st = criteria.GetSimpleTable();
            string fromIdName = st.Define.GetField(0).Name;
            string fromSnName = st.Define.GetField(1).Name;
            string toIdName = st.Define.GetField(2).Name;
            string toSnName = st.Define.GetField(3).Name;
            foreach (SimpleTableRow row in st.Rows)
            {
                DataKey from = new DataKey(row.Get<int>(fromSnName), row.Get<Comb>(fromIdName));
                DataKey to = new DataKey(row.Get<int>(toSnName), row.Get<Comb>(toIdName));
                if (from.IsEmpty || to.IsEmpty)
                {
                    continue;
                }
                reachability.Add(from, to);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="fromTo"></param>
        /// <param name="joinSequence"></param>
        private static void AddCiteSelects(ICriteria criteria, Entity fromTo, JoinSequence joinSequence)
        {
            if (joinSequence == null || joinSequence.IsEmpty)
            {
                criteria.AddSelect(fromTo.IdField.ToExpression())
                    .AddSelect(new Int32Expression(fromTo.Sn));
                return;
            }

            JoinSequence joins = joinSequence.TrimEnd();
            EntityIdCite idCite = joinSequence.Last.IdCiting;
            EntityBicite bicite = idCite as EntityBicite;
            if (bicite != null)
            {

                criteria.AddSelect(new VariableName(null, joins?.ToString(), bicite.LocalIdFieldName).CreateVariable())
                    .AddSelect(new VariableName(null, joins.ToString(), bicite.LocalTargetFieldName).CreateVariable());
            }
            else
            {
                EntitySicite sicite = (EntitySicite)idCite;
                criteria.AddSelect(new VariableName(null, joins?.ToString(), sicite.LocalIdFieldName).CreateVariable())
                    .AddSelect(new Int32Expression(sicite.TargetEntity.Sn));
            }
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dao"></param>
        /// <param name="reachability"></param>
        /// <param name="roleInheritSpec"></param>
        private void Save(IRunningContext runningContext, IDao dao, Reachability<DataKey> reachability, RoleInheritBentitySpec roleInheritSpec)
        {
            EdataTable dt = new EdataTable(roleInheritSpec.Bentity.Entity);
            foreach(KeyValuePair<DataKey, DataKey> fromTo in reachability.GetVectors())
            {
                Edata data = roleInheritSpec.Bentity.CreateNew(runningContext);
                data.SetDataKey(roleInheritSpec.FromBfield.EntityBicite, fromTo.Key);
                data.SetDataKey(roleInheritSpec.ToBfield.EntityBicite, fromTo.Value);
                dt.Add(data);
            }
            dao.Insert(dt);
        }
    }
}
