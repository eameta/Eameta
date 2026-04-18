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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(QueryItem), true)]
    public sealed class QueryItemCollection : IEnumerable<QueryItem>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly BentityQuery owner;
        private readonly Dictionary<Comb, QueryItem> dictionary = new ();
        private readonly List<QueryItem> list = new ();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal QueryItemCollection(BentityQuery owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryItem"></param>
        void IXmlEnumerable.Add(object queryItem)
        {
            Add((QueryItem)queryItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryItem"></param>
        public void Add(QueryItem queryItem)
        {
            ArgumentValidation.CheckNull(nameof(queryItem), queryItem);
            ArgumentValidation.CheckEmpty(nameof(queryItem.Id), queryItem.Id);

            queryItem.Parent = owner;
            dictionary.Add(queryItem.Id, queryItem);
            list.Add(queryItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public bool Remove(Comb id)
        {
            QueryItem queryItem;
            if (dictionary.TryGetValue(id, out queryItem))
            {
                list.Remove(queryItem);
                return dictionary.Remove(id);
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return dictionary.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Contains(Comb id)
        {
            return dictionary.ContainsKey(id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public QueryItem Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public QueryItem NullSafeGet(Comb id)
        {
            QueryItem queryItem;
            return dictionary.TryGetValue(id, out queryItem) ? queryItem : null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="queryItem"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out QueryItem queryItem)
        {
            return dictionary.TryGetValue(id, out queryItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="queryItem"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public bool TryGet<T>(Comb id, out T queryItem) where T : QueryItem
        {
            QueryItem obj;
            if (dictionary.TryGetValue(id, out obj))
            {
                queryItem = (T)obj;
                return true;
            }
            queryItem = default(T);
            return false;
        }

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            foreach (QueryItem queryItem in this)
            {
                queryItem.InternalInitialize(runningContext);
            }
        }

        #endregion

        #region IEnumerator 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<QueryItem> IEnumerable<QueryItem>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        #region ISecondaryMetaModelEnumerable

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return Get(Plain.DeserializeComb(index));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void ISecondaryMetaModelEnumerable.Remove(string index)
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
        bool IReorderable.Move(int start, int count, int target)
        {
            if (!CUtil.Move(list, start, count, target))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="originalPositions"></param>
        void IReorderable.Reorder(int[] originalPositions)
        {
            CUtil.Reorder(list, originalPositions);
        }

        #endregion
    }
}

