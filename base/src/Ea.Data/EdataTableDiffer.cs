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

namespace Ea.Data
{
    /// <summary>
    /// 比较器，根据比较结果来对当前数据进行新增、修改和删除动作
    /// </summary>
    public class EdataTableDiffer
    {
        private readonly Entity entity;
        private readonly EdataTable targetTable;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetTable"></param>
        public EdataTableDiffer(EdataTable targetTable)
        {
            ArgumentValidation.CheckNull(nameof(targetTable), targetTable);
            this.targetTable = targetTable;
            entity = targetTable.Entity;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sources"></param>
        /// <param name="fields"></param>
        public void Diff(IRunningContext runningContext, IEnumerable<Edata> sources, IList<EntityField> fields)
        {
            // 来源多字段键
            HashSet<EdataWrapper> sourceHashSet = new HashSet<EdataWrapper>();
            foreach (Edata source in sources)
            {
                sourceHashSet.Add(new EdataWrapper(source, fields));
            }

            int index = 0;
            while (index < targetTable.Count)
            {
                Edata targetData = targetTable[index];

                // 目标数据在来源中不存在，设置为删除
                if (!sourceHashSet.Contains(new EdataWrapper(targetData, fields)))
                {
                    if (targetData.Status == DataStatus.New)
                    {
                        // 直接删除
                        targetTable.RemoveAt(index);
                        continue;
                    }

                    targetData.Status = DataStatus.Deleting;
                }

                index++;
            }

            // 目标多字段键
            Dictionary<EdataWrapper, Edata> targetDictionary = new Dictionary<EdataWrapper, Edata>();
            foreach(Edata target in targetTable)
            {
                targetDictionary[new EdataWrapper(target, fields)] = target;
            }
            // 
            foreach (Edata sourceData in sources)
            {
                Edata targetData;
                if (targetDictionary.TryGetValue(new EdataWrapper(sourceData, fields), out targetData))
                {
                    targetData.SetValues(sourceData);
                    if (targetData.Status == DataStatus.Deleting)
                    {
                        targetData.Status = DataStatus.Existing;
                    }
                }
                else
                {
                    // 新增
                    targetTable.Add(sourceData.Clone().SetStatus(DataStatus.New));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sources"></param>
        public void Diff(IRunningContext runningContext, IEnumerable<Edata> sources)
        {
            EdataIdList sourceIdList = new EdataIdList(sources);

            int index = 0;
            while(index < targetTable.Count)
            {
                Edata targetData = targetTable[index];

                // 目标数据在来源中不存在，设置为删除
                if (!sourceIdList.Contains(targetData.Id))
                {
                    if (targetData.Status == DataStatus.New)
                    {
                        // 直接删除
                        targetTable.RemoveAt(index);
                        continue;
                    }

                    targetData.Status = DataStatus.Deleting;
                }

                index++;
            }

            EdataIdList targetIdList = new EdataIdList(targetTable);
            foreach (Edata sourceData in sourceIdList.GetValues())
            {
                Edata targetData;
                if (targetIdList.TryGet(sourceData.Id, out targetData))
                {
                    targetData.SetValues(sourceData);
                    if (targetData.Status == DataStatus.Deleting)
                    {
                        targetData.Status = DataStatus.Existing;
                    }
                }
                else
                {
                    // 新增
                    targetTable.Add(sourceData.Clone().SetStatus(DataStatus.New));
                }
            }
        }

        #region 标识集合 - 用于快速查找

        /// <summary>
        /// 
        /// </summary>
        private sealed class EdataIdList
        {
            private readonly Dictionary<Comb, Edata> idMap;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="enumerable"></param>
            public EdataIdList(IEnumerable<Edata> enumerable)
            {
                idMap = new Dictionary<Comb, Edata>();
                foreach (Edata data in enumerable)
                {
                    idMap.Add(data.Id, data);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="id"></param>
            /// <param name="data"></param>
            /// <returns></returns>
            public bool TryGet(Comb id, out Edata data)
            {
                return idMap.TryGetValue(id, out data);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            public bool Contains(Comb id)
            {
                return idMap.ContainsKey(id);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public ICollection<Edata> GetValues()
            {
                return idMap.Values;
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        private sealed class EdataWrapper
        {
            readonly IList<EntityField> fields;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="data"></param>
            /// <param name="fields"></param>
            public EdataWrapper(Edata data, IList<EntityField> fields)
            {
                Data = data;
                this.fields = fields;
            }

            /// <summary>
            /// 
            /// </summary>
            public Edata Data
            {
                get;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="obj"></param>
            /// <returns></returns>
            public override bool Equals(object obj)
            {
                return Data.Equals(obj as Edata, fields);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public override int GetHashCode()
            {
                return Data.GetHashCode(fields);
            }
        }
    }
}
