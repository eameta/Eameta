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
    public abstract class AbstractCombIdentifiedReorderableSecondaryMetaModelEnumerable<T> : IEnumerable<T>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable where T : ISecondaryMetaModel, ICombIdentified
    {
        private readonly Dictionary<Comb, T> dictionary = new Dictionary<Comb, T>();
        private readonly List<T> list = new List<T>();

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
        /// <param name="item"></param>
        public void Add(T item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            ArgumentValidation.CheckEmpty($"{nameof(item)}.{nameof(item.Id)}", item.Id);

            try
            {
                dictionary.Add(item.Id, item);
                list.Add(item);
                OnAdded(item);
            }
            finally
            {
                OnMemberChanged();
            }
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
            T item;
            if (dictionary.TryGetValue(id, out item))
            {
                if (dictionary.Remove(id))
                {
                    try
                    {
                        list.Remove(item);
                        return true;
                    }
                    finally
                    {
                        OnMemberChanged();
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            dictionary.Clear();
            list.Clear();
            OnMemberChanged();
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

        #region IEnumerable<T> 接口

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<T> GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        #region 排序

        /// <summary>
        /// 移动位置
        /// </summary>
        /// <param name="start"></param>
        /// <param name="count"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public bool Move(int start, int count, int target)
        {
            try
            {
                return CUtil.Move(list, start, count, target);
            }
            finally
            {
                OnMemberChanged();
            }
        }

        /// <summary>
        /// 重排
        /// </summary>
        /// <param name="originalPositions"></param>
        public void Reorder(int[] originalPositions)
        {
            try
            {
                CUtil.Reorder(list, originalPositions);
            }
            finally
            {
                OnMemberChanged();
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        protected virtual void OnMemberChanged()
        {
        }
    }
}
