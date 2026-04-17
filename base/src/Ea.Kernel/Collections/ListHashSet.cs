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
using System.Collections;
using System.Collections.Generic;
using Ea.Properties;

namespace Ea.Collections
{
    /// <summary>
    /// 有序HashSet
    /// </summary>
    public class ListHashSet<T> : IEnumerable<T>
    {
        private readonly List<T> list = new List<T>();
        private readonly HashSet<T> hashSet = new HashSet<T>();

        /// <summary>
        /// 
        /// </summary>
        public ListHashSet()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="listHashSet"></param>
        public ListHashSet(ListHashSet<T> listHashSet)
        {
            if (listHashSet != null)
            {
                hashSet = new HashSet<T>(listHashSet.hashSet);
                list = new List<T>(listHashSet.list);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Contains(T item)
        {
            return hashSet.Contains(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public T this[int index]
        {
            get
            {
                try
                {
                    return list[index];
                }
                catch (IndexOutOfRangeException ex)
                {
                    throw new IndexOutOfRangeException(Formatter.String(Resources.Ex_Ea_Collections_ListDictionary_IndexOutOfRange, index, list.Count), ex);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Add(T item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            return AddImpl(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private bool AddImpl(T item)
        {
#if DEBUG
            Debug.AssertIsNotNull(item);
#endif
            if (hashSet.Add(item))
            {
                list.Add(item);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerable"></param>
        public void BatchAdd(IEnumerable<T> enumerable)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);

            foreach (T item in enumerable)
            {
                if (item != null)
                {
                    AddImpl(item);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Remove(T item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            if (hashSet.Remove(item))
            {
                list.Remove(item);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ListHashSet<T> Clone()
        {
            return new ListHashSet<T>(this);
        }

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
    }
}