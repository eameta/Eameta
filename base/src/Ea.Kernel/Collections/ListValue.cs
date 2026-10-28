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
    /// 字典键列表，值同时存放在列表和字典中，用键方便查询
    /// </summary>
    public class ListValue<TKey, TValue> : IEnumerable<TValue>
    {
        private readonly List<TValue> list = new List<TValue>();
        private readonly Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();

        /// <summary>
        /// 
        /// </summary>
        public ListValue()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="listDictionary"></param>
        public ListValue(ListValue<TKey, TValue> listDictionary)
        {
            ArgumentValidation.CheckNull(nameof(listDictionary), listDictionary);
            dictionary = new Dictionary<TKey, TValue>(listDictionary.dictionary);
            list = new List<TValue>(listDictionary.list);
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
        /// <param name="key"></param>
        /// <returns></returns>
        public bool ContainsKey(TKey key)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            return dictionary.ContainsKey(key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public TValue this[int index]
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
        /// <param name="key"></param>
        /// <returns></returns>
        public TValue Get(TKey key)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            return dictionary[key];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetValue(TKey key, out TValue value)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            return dictionary.TryGetValue(key, out value);
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<TKey> Keys
        {
            get { return dictionary.Keys; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<TValue> Values
        {
            get { return list.AsReadOnly(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Add(TKey key, TValue value)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            AddImpl(key, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        protected void AddImpl(TKey key, TValue value)
        {
#if DEBUG
            Debug.AssertIsNotNull(key);
#endif
            try
            {
                dictionary.Add(key, value);
                list.Add(value);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(Formatter.String(Resources.Ex_Ea_Collections_ListDictionary_KeyArgumentException, key), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Insert(int index, TKey key, TValue value)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            InsertImpl(index, key, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        protected void InsertImpl(int index, TKey key, TValue value)
        {
#if DEBUG
            Debug.AssertIsNotNull(key);
#endif
            try
            {
                dictionary.Add(key, value);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException(Formatter.String(Resources.Ex_Ea_Collections_ListDictionary_KeyArgumentException, key), ex);
            }

            try
            {
                list.Insert(index, value);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                dictionary.Remove(key);
                throw new IndexOutOfRangeException(Formatter.String(Resources.Ex_Ea_Collections_ListDictionary_Insert_ArgumentOutOfRange, index, list.Count), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Set(TKey key, TValue value)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            SetImpl(key, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        private void SetImpl(TKey key, TValue value)
        {
#if DEBUG
            Debug.AssertIsNotNull(key);
#endif
            TValue existedValue;
            if(dictionary.TryGetValue(key, out existedValue))
            {
                list.Remove(existedValue);
            }

            dictionary[key] = value;
            list.Add(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Remove(TKey key)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            TValue value;
            if (dictionary.TryGetValue(key, out value))
            {
                list.Remove(value);
                return dictionary.Remove(key);
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ListValue<TKey, TValue> Clone()
        {
            return new ListValue<TKey, TValue>(this);
        }

        /// <summary>
        /// 排序值字典
        /// </summary>
        /// <param name="comparison"></param>
        public void Sort(Comparison<TValue> comparison)
        {
            list.Sort(comparison);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<TValue> GetEnumerator()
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