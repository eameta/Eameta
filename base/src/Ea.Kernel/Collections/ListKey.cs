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
    /// 字典键列表，键值同时存放在列表和字典中，方便查询
    /// </summary>
    public class ListKey<TKey, TValue> : IEnumerable<TKey>
    {
        private readonly List<TKey> keyList = new List<TKey>();
        private readonly Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();

        /// <summary>
        /// 
        /// </summary>
        public ListKey()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="listKey"></param>
        public ListKey(ListKey<TKey, TValue> listKey)
        {
            ArgumentValidation.CheckNull("listDictionary", listKey);
            dictionary = new Dictionary<TKey, TValue>(listKey.dictionary);
            keyList = new List<TKey>(listKey.keyList);
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return keyList.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool ContainsKey(TKey key)
        {
            ArgumentValidation.CheckNull("key", key);
            return dictionary.ContainsKey(key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public TKey this[int index]
        {
            get
            {
                try
                {
                    return keyList[index];
                }
                catch (IndexOutOfRangeException ex)
                {
                    throw new IndexOutOfRangeException(Formatter.String(Resources.Ex_Ea_Collections_ListDictionary_IndexOutOfRange, index, keyList.Count), ex);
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
            ArgumentValidation.CheckNull("key", key);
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
            ArgumentValidation.CheckNull("key", key);
            return dictionary.TryGetValue(key, out value);
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<TKey> Keys
        {
            get { return keyList.AsReadOnly(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<TValue> Values
        {
            get { return dictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Add(TKey key, TValue value)
        {
            ArgumentValidation.CheckNull("key", key);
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
                keyList.Add(key);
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
            ArgumentValidation.CheckNull("key", key);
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
                keyList.Insert(index, key);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                dictionary.Remove(key);
                throw new IndexOutOfRangeException(Formatter.String(Resources.Ex_Ea_Collections_ListDictionary_Insert_ArgumentOutOfRange, index, keyList.Count), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Set(TKey key, TValue value)
        {
            ArgumentValidation.CheckNull("key", key);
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
            bool isKeyExisted = dictionary.ContainsKey(key);
            dictionary[key] = value;
            if (!isKeyExisted)
            {
                keyList.Add(key);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Remove(TKey key)
        {
            ArgumentValidation.CheckNull("key", key);
            if (dictionary.Remove(key))
            {
                keyList.Remove(key);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ListKey<TKey, TValue> Clone()
        {
            return new ListKey<TKey, TValue>(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comparison"></param>
        public void Sort(Comparison<TKey> comparison)
        {
            keyList.Sort(comparison);
        }

        /// <summary>
        /// 获取键值列表（按键顺序排列）
        /// </summary>
        /// <returns></returns>
        public IList<KeyValuePair<TKey, TValue>> GetKeyValues()
        {
            List<KeyValuePair<TKey, TValue>> keyValues = new List<KeyValuePair<TKey, TValue>>();
            foreach(TKey key in Keys)
            {
                keyValues.Add(new KeyValuePair<TKey, TValue>(key, dictionary[key]));
            }
            return keyValues;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<TKey> GetEnumerator()
        {
            return keyList.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return keyList.GetEnumerator();
        }
    }
}