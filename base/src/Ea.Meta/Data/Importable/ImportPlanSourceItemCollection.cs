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
    [XmlEnumerable(typeof(ImportPlanSourceItem), false)]
    public sealed class ImportPlanSourceItemCollection : IEnumerable<ImportPlanSourceItem>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly ImportPlanSource table;
        private readonly Dictionary<Comb, ImportPlanSourceItem> idMap = new Dictionary<Comb, ImportPlanSourceItem>();
        private readonly Dictionary<string, ImportPlanSourceItem> identityNameMap = new Dictionary<string, ImportPlanSourceItem>();
        private readonly Dictionary<string, ImportPlanSourceItem> nameMap = new Dictionary<string, ImportPlanSourceItem>();
        private readonly List<ImportPlanSourceItem> items = new List<ImportPlanSourceItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="table"></param>
        internal ImportPlanSourceItemCollection(ImportPlanSource table)
        {
            this.table = table;
        }

        /// <summary>
        /// 所属表
        /// </summary>
        public ImportPlanSource Table
        {
            get { return table; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((ImportPlanSourceItem)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(ImportPlanSourceItem item)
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
            ImportPlanSourceItem column;
            if (idMap.TryGetValue(id, out column))
            {
                InnerRemove(column);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public ImportPlanSourceItem this[int index]
        {
            get { return items[index]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public ImportPlanSourceItem Get(Comb id)
        {
            return idMap[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="identityName"></param>
        /// <returns></returns>
        public ImportPlanSourceItem GetByIdentityName(string identityName)
        {
            return identityNameMap[identityName];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public ImportPlanSourceItem GetByName(string name)
        {
            return nameMap[name];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGetByName(string name, out ImportPlanSourceItem item)
        {
            return nameMap.TryGetValue(name, out item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool ContainsName(string name)
        {
            return nameMap.ContainsKey(name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        private void InnerAdd(ImportPlanSourceItem item)
        {
            item.Source = table;
            idMap.Add(item.Id, item);
            identityNameMap.Add(item.IdentityName, item);
            nameMap.Add(item.Name, item);
            items.Add(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        private void InnerRemove(ImportPlanSourceItem item)
        {
            idMap.Remove(item.Id);
            identityNameMap.Remove(item.IdentityName);
            nameMap.Remove(item.Name);
            items.Remove(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="items"></param>
        public void AddRange(IEnumerable<ImportPlanSourceItem> items)
        {
            foreach (ImportPlanSourceItem item in items)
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
            identityNameMap.Clear();
            nameMap.Clear();
            items.Clear();
        }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count
        {
            get { return idMap.Values.Count; }
        }

        #region IEnumerable<ImportPlanSourceItem> 成员

        IEnumerator<ImportPlanSourceItem> IEnumerable<ImportPlanSourceItem>.GetEnumerator()
        {
            return items.GetEnumerator();
        }

        #endregion

        #region IEnumerable 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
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
