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
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 多键字典，存储为层次结构，方便按不同层次检索
    /// </summary>
    /// <typeparam name="TK"></typeparam>
    /// <typeparam name="TV"></typeparam>
    public sealed class MultiKeyDictionary<TK, TV> where TV: class
    {
        private readonly Node root = new Node();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="keys"></param>
        public void Add(TV value, params TK[] keys)
        {
            root.Add(value, keys, 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="creator"></param>
        /// <param name="handler"></param>
        /// <param name="keys"></param>
        public void Ensure(Func<TV> creator, Action<TV> handler, params TK[] keys)
        {
            root.Ensure(creator, handler, keys, 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="keys"></param>
        /// <returns></returns>
        public bool TryGetLast(out TV value, params TK[] keys)
        {
            return root.TryGetLast(out value, keys, 0);
        }

        #region 内嵌类 - 节点

        /// <summary>
        /// 
        /// </summary>
        private sealed class Node
        {
            private TV value;
            private readonly Dictionary<TK, Node> dictionary = new Dictionary<TK, Node>();

            /// <summary>
            /// 
            /// </summary>
            /// <param name="_value"></param>
            /// <param name="keys"></param>
            /// <param name="index"></param>
            public void Add(TV _value, IList<TK> keys, int index)
            {
                if (index >= keys.Count)
                {
                    value = _value;
                    return;
                }

                TK _key = keys[index];
                Node child;
                if (!dictionary.TryGetValue(_key, out child))
                {
                    dictionary.Add(_key, child = new Node());
                }
                child.Add(_value, keys, ++index);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="creator"></param>
            /// <param name="handler"></param>
            /// <param name="keys"></param>
            /// <param name="index"></param>
            public void Ensure(Func<TV> creator, Action<TV> handler, IList<TK> keys, int index)
            {
                if (index >= keys.Count)
                {
                    handler(value ?? (value = creator()));
                    return;
                }

                TK _key = keys[index];
                Node child;
                if (!dictionary.TryGetValue(_key, out child))
                {
                    dictionary.Add(_key, child = new Node());
                }
                child.Ensure(creator, handler, keys, ++index);
            }

            /// <summary>
            /// 找到最后一个与给定键值组吻合的值
            /// </summary>
            /// <param name="_value"></param>
            /// <param name="keys"></param>
            /// <param name="index"></param>
            /// <returns></returns>
            public bool TryGetLast(out TV _value, IList<TK> keys, int index)
            {
                if (index >= keys.Count)
                {
                    return (_value = value) != null;
                }

                TK _key = keys[index];
                Node child;
                if (dictionary.TryGetValue(_key, out child))
                {
                    return child.TryGetLast(out _value, keys, ++index);
                }

                return (_value = value) != null;
            }
        }

        #endregion
    }
}
