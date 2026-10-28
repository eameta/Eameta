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

using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;

namespace Ea.Data.Importable
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(ImportPlanParameterItem), false)]
    public sealed class ImportPlanParameterItemCollection : IEnumerable<ImportPlanParameterItem>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly ImportPlan plan;
        private readonly Dictionary<Comb, ImportPlanParameterItem> idMap = new Dictionary<Comb, ImportPlanParameterItem>();
        private readonly Dictionary<string, ImportPlanParameterItem> parameterNameMap = new Dictionary<string, ImportPlanParameterItem>();
        private readonly List<ImportPlanParameterItem> items = new List<ImportPlanParameterItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="plan"></param>
        internal ImportPlanParameterItemCollection(ImportPlan plan)
        {
            this.plan = plan;
        }

        /// <summary>
        /// 所属计划
        /// </summary>
        public ImportPlan Plan
        {
            get { return plan; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((ImportPlanParameterItem)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(ImportPlanParameterItem item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            InnerAdd(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public void Remove(Comb id)
        {
            ImportPlanParameterItem item;
            if (idMap.TryGetValue(id, out item))
            {
                InnerRemove(item);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public ImportPlanParameterItem this[int index]
        {
            get { return items[index]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public ImportPlanParameterItem Get(Comb id)
        {
            return idMap[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameterName"></param>
        /// <returns></returns>
        public ImportPlanParameterItem GetByParameterName(string parameterName)
        {
            return parameterNameMap[parameterName];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        private void InnerAdd(ImportPlanParameterItem item)
        {
            item.Plan = plan;
            idMap.Add(item.Id, item);
            parameterNameMap.Add(item.ParameterName, item);
            items.Add(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        private void InnerRemove(ImportPlanParameterItem item)
        {
            idMap.Remove(item.Id);
            parameterNameMap.Remove(item.ParameterName);
            items.Remove(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="items"></param>
        public void AddRange(IEnumerable<ImportPlanParameterItem> items)
        {
            foreach (ImportPlanParameterItem item in items)
            {
                InnerAdd(item);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            idMap.Clear();
            parameterNameMap.Clear();
            items.Clear();
        }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count
        {
            get { return idMap.Values.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public int IndexOf(ImportPlanParameterItem item)
        {
            return items.IndexOf(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public ImportPlanParameterItem GetItemByIndex(int index)
        {
            if (index < 0 || index > items.Count - 1)
            {
                return null;
            }
            return items[index];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            foreach(ImportPlanParameterItem item in this)
            {
                item.Initialize(runningContext);
            }
        }

        #region IEnumerable<ImportPlanParameterItem> 成员

        IEnumerator<ImportPlanParameterItem> IEnumerable<ImportPlanParameterItem>.GetEnumerator()
        {
            return items.GetEnumerator();
        }

        #endregion

        #region IEnumerable 成员

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return items.GetEnumerator();
        }

        #endregion

        #region ISecondaryMetaModelEnumerable 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public ISecondaryMetaModel Get(string index)
        {
            return Get(Plain.DeserializeComb(index));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        public void Remove(string index)
        {
            Remove(Plain.DeserializeComb(index));
        }

        #endregion

        #region IReorderable 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="count"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public bool Move(int start, int count, int target)
        {
            return CUtil.Move(items, start, count, target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="originalPositions"></param>
        public void Reorder(int[] originalPositions)
        {
            CUtil.Reorder(items, originalPositions);
        }

        #endregion
    }
}
