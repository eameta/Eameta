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

namespace Ea.Data.Graphic
{
    /// <summary>
    /// 节点集合
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    public sealed class NodeCollection<TKey> : IEnumerable<Node<TKey>>
    {
        private readonly Graph<TKey> graph;
        private readonly Dictionary<TKey, Node<TKey>> dictionary = new Dictionary<TKey, Node<TKey>>();

        /// <summary>
        /// 节点集合
        /// </summary>
        /// <param name="graph"></param>
        public NodeCollection(Graph<TKey> graph)
        {
            this.graph = graph;
        }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count
        {
            get { return dictionary.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public Node<TKey> this[TKey key]
        {
            get { return dictionary[key]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="node"></param>
        public void Add( Node<TKey> node )
        {
            ArgumentValidation.CheckNull( "node", node );
            try
            {
                dictionary.Add(node.Key, node);
            }
            catch(ArgumentException ex)
            {
                throw new ArgumentException(Formatter.String(Resources.Ex_Ea_Data_Graphic_NodeCollection__G_NodeIsExisted, node.Key), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        public void Remove( TKey key )
        {
            Node<TKey> node;
            if (dictionary.TryGetValue(key, out node))
            {
                dictionary.Remove( key );
                graph.Arcs.RemoveArcs( key );
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Contains(TKey key)
        {
            return dictionary.ContainsKey( key );
        }

        /// <summary>
        /// 找出不存在入弧的节点，找不到时返回空值
        /// </summary>
        /// <returns></returns>
        public Node<TKey> FindNonafferent()
        {
            foreach(Node<TKey> node in this)
            {
                if ( !node.IsFixed && !graph.Arcs.ExistsAfferent(node.Key))
                {
                    return node;
                }
            }
            return null;
        }

        /// <summary>
        /// 找出所有不存在入弧的节点
        /// </summary>
        /// <returns></returns>
        public List<Node<TKey>> FindNonafferents()
        {
            List<Node<TKey>> results = new List<Node<TKey>>();
            foreach ( Node<TKey> node in this )
            {
                if ( !node.IsFixed && !graph.Arcs.ExistsAfferent( node.Key ) )
                {
                    results.Add( node );
                }
            }
            return results;
        }

        /// <summary>
        /// 找出不存在出弧的节点，找不到时返回空值
        /// </summary>
        /// <returns></returns>
        public Node<TKey> FindNonefferent()
        {
            foreach ( Node<TKey> node in this )
            {
                if ( !node.IsFixed && !graph.Arcs.ExistsEfferent( node.Key ) )
                {
                    return node;
                }
            }
            return null;
        }

        /// <summary>
        /// 找出所有不存在出弧的节点
        /// </summary>
        /// <returns></returns>
        public List<Node<TKey>> FindNonefferents()
        {
            List<Node<TKey>> results = new List<Node<TKey>>();
            foreach ( Node<TKey> node in this )
            {
                if ( !node.IsFixed && !graph.Arcs.ExistsEfferent( node.Key ) )
                {
                    results.Add( node );
                }
            }
            return results;
        }

        IEnumerator<Node<TKey>> IEnumerable<Node<TKey>>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
