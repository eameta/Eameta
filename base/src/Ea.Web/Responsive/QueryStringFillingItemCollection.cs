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

using Ea.Acting;
using Ea.Meta;
using Ea.Web.Mold.Entitic;
using Ea.Xml;
using System.Collections.Generic;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(QueryStringFillingItem), true)]
    public sealed class QueryStringFillingItemCollection : IEnumerable<QueryStringFillingItem>, IXmlEnumerable, ISecondaryMetaModelEnumerable
    {
        private readonly QueryStringFilling owner;
        private readonly Dictionary<Comb, QueryStringFillingItem> dictionary = new();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal QueryStringFillingItemCollection(QueryStringFilling owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fillingItem"></param>
        void IXmlEnumerable.Add(object fillingItem)
        {
            Add((QueryStringFillingItem)fillingItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fillingItem"></param>
        public void Add(QueryStringFillingItem fillingItem)
        {
            ArgumentValidation.CheckNull(nameof(fillingItem), fillingItem);
            ArgumentValidation.CheckEmpty(nameof(fillingItem.Id), fillingItem.Id);
            fillingItem.Parent = owner;
            dictionary.Add(fillingItem.Id, fillingItem);
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => dictionary.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public QueryStringFillingItem Get(Comb id)
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet<T>(Comb id, out T item) where T: QueryStringFillingItem
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);

            if (dictionary.TryGetValue(id, out QueryStringFillingItem _item))
            {
                item = (T)_item;
                return true;
            }

            item = default(T);
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(Comb id)
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);
            return dictionary.Remove(id);
        }

        #region IEnumerator 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<QueryStringFillingItem> IEnumerable<QueryStringFillingItem>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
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

    }
}
