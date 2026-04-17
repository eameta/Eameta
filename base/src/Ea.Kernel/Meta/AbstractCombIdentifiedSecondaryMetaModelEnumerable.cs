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

using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractCombIdentifiedSecondaryMetaModelEnumerable<T> : IEnumerable<T>, IXmlEnumerable, ISecondaryMetaModelEnumerable where T : ISecondaryMetaModel, ICombIdentified
    {
        private readonly Dictionary<Comb, T> dictionary = new Dictionary<Comb, T>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public T Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out T item)
        {
            return dictionary.TryGetValue(id, out item);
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
        /// <returns></returns>
        public T GetFirst()
        {
            return dictionary.Values.First();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public T GetLast()
        {
            return dictionary.Values.Last();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(T item)
        {
            ArgumentValidation.CheckNull("item", item);
            dictionary.Add(item.Id, item);
            OnAdded(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected virtual void OnAdded(T item)
        {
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
        public bool Remove(Comb id)
        {
            return dictionary.Remove(id);
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            dictionary.Clear();
        }

        #region IXmlEnumerable 接口成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((T)item);
        }

        #endregion

        #region ISecondaryMetaModelEnumerable 接口成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return dictionary[Plain.DeserializeComb(index)];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void ISecondaryMetaModelEnumerable.Remove(string index)
        {
            dictionary.Remove(Plain.DeserializeComb(index));
        }

        #endregion

        #region IEnumerable<T> 接口

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<T> GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        #endregion
    }
}
