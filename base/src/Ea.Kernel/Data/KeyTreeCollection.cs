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
using System.Collections;
using System.Diagnostics;
using System.Text;
using System.Collections.Concurrent;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class KeyTreeCollection<K, V> : IEnumerable<KeyTree<K, V>>
    {
        private readonly KeyTree<K, V> owner;
        private readonly SortedDictionary<K, KeyTree<K, V>> dictionary = new SortedDictionary<K, KeyTree<K, V>>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal KeyTreeCollection(KeyTree<K, V> owner)
        {
            Debug.Assert(owner != null);
            this.owner = owner;
        }

        /// <summary>
        /// 直接子节点数
        /// </summary>
        public int Count
        {
            get { return dictionary.Count; }
        }

        /// <summary>
        /// 获取符合条件的后代节点数
        /// </summary>
        public int GetTotal(Predicate<KeyTree<K, V>> predicate)
        {
            if (Count == 0)
            {
                return 0;
            }

            int total = 0;
            foreach (KeyTree<K, V> child in this)
            {
                total += child.GetTotal(predicate);
            }
            return total;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public KeyTree<K, V> Get(K key)
        {
            return dictionary[key];
        }

        /// <summary>
        /// 确保获得指定标识的子节点
        /// </summary>
        /// <param name="key"></param>
        internal KeyTree<K, V> EnsureGet(K key)
        {
            KeyTree<K, V> value;
            if (!dictionary.TryGetValue(key, out value))
            {
                dictionary.Add(key, value = new KeyTree<K, V>(owner, key));
            }
            return value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="tree"></param>
        /// <returns></returns>
        internal bool TryGet(K key, out KeyTree<K, V> tree)
        {
            return dictionary.TryGetValue(key, out tree);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tree"></param>
        public void Add(KeyTree<K, V> tree)
        {
            ArgumentValidation.CheckNull(nameof(tree), tree);
            dictionary.TryAdd(tree.Key, tree);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tree"></param>
        public void Set(KeyTree<K, V> tree)
        {
            ArgumentValidation.CheckNull(nameof(tree), tree);
            dictionary[tree.Key] = tree;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        public void Remove(K key)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            dictionary.Remove(key);
        }

        #region IEnumerable<KeyTree<K,V>> 成员

        IEnumerator<KeyTree<K, V>> IEnumerable<KeyTree<K, V>>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        #endregion

        #region IEnumerable 成员

        IEnumerator IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        #endregion
    }
}
