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
using Ea.Json;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("6d937603-18e9-4de9-b7ce-5258df1d9b19")] //0376936de918e94db7ce5258df1d9b19
    public class EmlData
    {
        /// <summary>
        /// 数据状态
        /// </summary>
        public DataStatus Status
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EmlFields Fields
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EmlJoins Joins
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <param name="joinBentity"></param>
        internal void Simulate(IRunningContext runningContext, Bentity bentity, JoinBentity joinBentity)
        {
            Fields = new EmlFields();
            foreach (Bfield bfield in bentity.Fields)
            {
                if (!joinBentity.Fields.IsInclude(bfield.Name) || !bfield.GetIsInputable(runningContext))
                {
                    continue;
                }

                foreach (EntityField field in bfield.EntityFields)
                {
                    Fields.Add(field.Name, field.DataType.DefaultValue);
                }
            }

            foreach (AbstractChildBfield childBfield in bentity.GetFields<AbstractChildBfield>())
            {
                if (Joins == null)
                {
                    Joins = new EmlJoins();
                }

                EmlDataTable dataTable = new EmlDataTable();
                string joinPrefix = childBfield.EntityChild.ChildSicite.CreateNegativeJoinSegment().ToString();
                Joins.Add(joinPrefix, dataTable);

                EmlData emlData = new EmlData();
                emlData.Simulate(runningContext, runningContext.Service<IBentityService>().Get(childBfield.EntityChild.ChildEntityName), joinBentity.Joins.Get(joinPrefix));
                dataTable.Add(emlData);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIslandTransaction"></param>
        /// <param name="entity"></param>
        /// <param name="defaultDataStatus">默认数据状态</param>
        /// <returns></returns>
        internal DataKey AddToIsland(IRunningContext runningContext, IDataIslandTransaction dataIslandTransaction, Entity entity, DataStatus defaultDataStatus)
        {
            DataKey dataKey;
            object dataId;
            if (Fields.TryGet(entity.IdField.Name, out dataId))
            {
                dataKey = new DataKey(entity.Sn, Plain.DeserializeComb((string)dataId));
            }
            else
            {
                if (defaultDataStatus != DataStatus.New)
                {
                    throw new ArgumentException(string.Format("Not found data id at {0}.", entity.Name));
                }
                dataKey = new DataKey(entity.Sn, Comb.NewComb());
            }

            DataStatus actualStatus = (Status == 0 ? defaultDataStatus : Status);
            switch (actualStatus)
            {
                case DataStatus.New:
                    dataIslandTransaction.Create(dataKey);
                    Fields.AddToIsland(dataIslandTransaction, dataKey);
                    break;

                case DataStatus.Existing:
                    Fields.AddToIsland(dataIslandTransaction, dataKey);
                    break;

                case DataStatus.Deleting:
                    dataIslandTransaction.Delete(dataKey);
                    break;

            }

            if (Joins != null && Joins.Count > 0)
            {
                Joins.AddToIsland(runningContext, dataIslandTransaction, dataKey, defaultDataStatus);
            }

            return dataKey;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        internal DataKey GetDataKey(Entity entity)
        {
            return new DataKey(entity.Sn, (Comb)Fields[entity.IntIdField.Name]);
        }
    }
}
