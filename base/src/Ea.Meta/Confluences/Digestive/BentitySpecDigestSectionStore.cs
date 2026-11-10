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
using Ea.Expressive;

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 基于 BentitySpec 的状态表实现：字段名全部来自 <see cref="DigestSectionSchema"/>，不硬编码。
    /// </summary>
    internal sealed class BentitySpecDigestSectionStore : IDigestSectionStore
    {
        private readonly DigestSectionSchema schema;

        internal BentitySpecDigestSectionStore(DigestSectionSchema schema)
        {
            ArgumentValidation.CheckNull(nameof(schema), schema);
            this.schema = schema;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get { return this.schema.EntityName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Entity Entity
        {
            get { return this.schema.Entity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string FieldEntityName
        {
            get { return this.schema.FieldEntityName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string FieldStartingTime
        {
            get { return this.schema.FieldStartingTime; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string FieldStatus
        {
            get { return this.schema.FieldStatus; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IList<Edata> LoadAll(IRunningContext runningContext)
        {
            IDao dao = runningContext.Actuator<IDao>();

            // 必须排序：上层依赖"同表记录相邻且按时间递增"来做顺序扫描
            return dao.CreateCriteria(this.EntityName)
                .AddOrder(Order.Asc(this.FieldEntityName))
                .AddOrder(Order.Asc(this.FieldStartingTime))
                .List();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="addings"></param>
        /// <param name="modifies"></param>
        public void Persist(IRunningContext runningContext, IList<Edata> addings, IList<Edata> modifies)
        {
            IDao dao = runningContext.Actuator<IDao>();

            if (modifies != null)
            {
                foreach (Edata modify in modifies)
                {
                    // 状态行是单行语义，逐条更新是最直接且双库一致的做法
                    dao.Update(modify);
                }
            }

            if (addings == null || addings.Count == 0)
            {
                return;
            }

            EdataTable table = new EdataTable(this.Entity, addings.Count);
            foreach (Edata adding in addings)
            {
                table.Add(adding);
            }

            dao.Insert(table);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="datas"></param>
        public void Delete(IRunningContext runningContext, IEnumerable<Edata> datas)
        {
            IDao dao = runningContext.Actuator<IDao>();

            foreach (Edata data in datas)
            {
                dao.Delete(this.EntityName, data.Id);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="digestEntityName"></param>
        public void DeleteAll(IRunningContext runningContext, string digestEntityName)
        {
            IDao dao = runningContext.Actuator<IDao>();

            dao.Delete(dao.CreateCriteria(this.EntityName)
                .Add(VariableExpression.Eq(this.FieldEntityName, digestEntityName)));
        }
    }
}
