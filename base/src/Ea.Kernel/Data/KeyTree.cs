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
using System.Diagnostics;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="K"></typeparam>
    /// <typeparam name="V"></typeparam>
    public sealed class KeyTree<K, V> : IEnumerable<KeyTree<K, V>>
    {
        private readonly KeyTreeCollection<K, V> children;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        public KeyTree(K key)
        {
            Key = key;
            children = new KeyTreeCollection<K, V>(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="key"></param>
        internal KeyTree(KeyTree<K, V> parent, K key)
            : this(key)
        {
            Parent = parent;
        }

        /// <summary>
        /// 
        /// </summary>
        public K Key
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public V Value
        {
            get;
            set;
        }

        /// <summary>
        /// 父节点
        /// </summary>
        public KeyTree<K, V> Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public KeyTreeCollection<K, V> Children
        {
            get { return children; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int GetLevel()
        {
            KeyTree<K, V> p = Parent;
            if (p == null)
            {
                return 0;
            }
            else
            {
                return p.GetLevel() + 1;
            }
        }

        /// <summary>
        /// 获取本节点以下符合条件的全部节点数量
        /// </summary>
        public int GetTotal(Predicate<KeyTree<K, V>> predicate)
        {
            if (predicate == null || predicate(this))
            {
                return 1 + Children.GetTotal(predicate);
            }
            else
            {
                return Children.GetTotal(predicate);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public KeyTree<K, V> Get(K key)
        {
            return Children.Get(key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        public KeyTree<K, V> Get(params K[] keys)
        {
            KeyTree<K, V> result;
            if (TryGet(keys, out result))
            {
                return result;
            }
            throw new ArgumentException(String.Format("找不到标识为“{0}”的节点。", Util.ToString(keys)));
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="value"></param>
        /// <param name="keys"></param>
        public void Add(V value, params K[] keys)
        {
            ArgumentValidation.CheckNull(nameof(keys), keys);

            if (keys.Length == 0)
            {
                Value = value;
                return;
            }

            // 确保节点生成
            EnsureGet(keys).Value = value;
        }

        /// <summary>
        /// 删除指定标识的节点
        /// </summary>
        /// <param name="keys"></param>
        public void Remove(params K[] keys)
        {
            Remove((IEnumerable<K>)keys);
        }

        /// <summary>
        /// 删除指定标识的节点
        /// </summary>
        /// <param name="keys"></param>
        public void Remove(IEnumerable<K> keys)
        {
            ArgumentValidation.CheckNull(nameof(keys), keys);

            if (CUtil.Has(keys))
            {
                KeyTree<K, V> p = Parent;
                if (p != null)
                {
                    p.Children.Remove(Key);
                }
                return;
            }

            KeyTree<K, V> current;
            if (TryGet(keys, out current))
            {
                current.Remove();
            }
        }

        /// <summary>
        /// 获取指定路径的节点，找不到时自动创建
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        private KeyTree<K, V> EnsureGet(IEnumerable<K> keys)
        {
            Debug.Assert(keys != null);

            KeyTree<K, V> current = this;
            foreach (K key in keys)
            {
                current = current.Children.EnsureGet(key);
            }
            return current;
        }

        /// <summary>
        /// 尝试获取指定路径的节点
        /// </summary>
        /// <param name="keys"></param>
        /// <param name="tree"></param>
        /// <returns></returns>
        public bool TryGet(IEnumerable<K> keys, out KeyTree<K, V> tree)
        {
            ArgumentValidation.CheckNull(nameof(keys), keys);

            KeyTree<K, V> current = this;
            foreach (K key in keys)
            {
                if (!current.Children.TryGet(key, out current))
                {
                    tree = null;
                    return false;
                }
            }

            tree = current;
            return true;
        }

        #region IEnumerable<KeyTree<K,V>> 成员

        IEnumerator<KeyTree<K, V>> IEnumerable<KeyTree<K, V>>.GetEnumerator()
        {
            return new Enumerator(this);
        }

        #endregion

        #region IEnumerable 成员

        IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(this);
        }

        #endregion

        #region 树的中序遍历器

        /// <summary>
        /// 树的中序遍历器
        /// </summary>
        private sealed class Enumerator : IEnumerator<KeyTree<K, V>>
        {
            private readonly KeyTree<K, V> root;
            private KeyTree<K, V> current;

            private readonly Stack<KeyValuePair<int, List<KeyTree<K, V>>>> stack = new Stack<KeyValuePair<int, List<KeyTree<K, V>>>>();

            public Enumerator(KeyTree<K, V> root)
            {
                this.root = root;
            }

            KeyTree<K, V> IEnumerator<KeyTree<K, V>>.Current
            {
                get { return current; }
            }

            public void Dispose()
            {
            }

            public bool MoveNext()
            {
                if (current == null)
                {
                    current = root;
                    if (root.Children.Count > 0)
                    {
                        List<KeyTree<K, V>> list = new List<KeyTree<K, V>>(root.Children);
                        stack.Push(new KeyValuePair<int, List<KeyTree<K, V>>>(0, list));
                    }
                    return true;
                }

                if (stack.Count == 0)
                {
                    current = null;
                    return false;
                }

                while (stack.Count > 0)
                {
                    KeyValuePair<int, List<KeyTree<K, V>>> pair = stack.Pop();
                    if (pair.Key < pair.Value.Count)
                    {
                        current = pair.Value[pair.Key];
                        stack.Push(new KeyValuePair<int, List<KeyTree<K, V>>>(pair.Key + 1, pair.Value));
                        if (current.Children.Count > 0)
                        {
                            List<KeyTree<K, V>> list = new List<KeyTree<K, V>>(current.Children);
                            stack.Push(new KeyValuePair<int, List<KeyTree<K, V>>>(0, list));
                        }
                        return true;
                    }
                }

                current = null;
                return false;
            }

            public void Reset()
            {
                stack.Clear();
                current = null;
            }

            public object Current
            {
                get { return current; }
            }
        }

        #endregion
    }
}
