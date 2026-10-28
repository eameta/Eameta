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
using System.Diagnostics;
using System.Text;

namespace Ea.Data.Graphic
{
    /// <summary>
    /// 图
    /// </summary>
    /// <typeparam name="TKey">节点标识类型</typeparam>
    public sealed class Graph<TKey>
    {
        private readonly bool permitSelfArc;
        private NodeCollection<TKey> nodes;
        private ArcCollection<TKey> arcs;

        /// <summary>
        /// 图（默认排除指向自身的连接符）
        /// </summary>
        public Graph()
            : this( false )
        {
        }

        /// <summary>
        /// 图
        /// </summary>
        /// <param name="permitSelfArc">是否允许指向自身</param>
        public Graph( bool permitSelfArc )
        {
            this.permitSelfArc = permitSelfArc;
        }

        /// <summary>
        /// 允许指向自身
        /// </summary>
        public bool PermitSelfArc
        {
            get { return permitSelfArc; }
        }

        /// <summary>
        /// 连接弧集合
        /// </summary>
        public NodeCollection<TKey> Nodes
        {
            get
            {
                if ( nodes == null )
                {
                    nodes = new NodeCollection<TKey>( this );
                }
                return nodes;
            }
        }

        /// <summary>
        /// 连接弧集合
        /// </summary>
        public ArcCollection<TKey> Arcs
        {
            get
            {
                if ( arcs == null )
                {
                    arcs = new ArcCollection<TKey>( this );
                }
                return arcs;
            }
        }

        /// <summary>
        /// 弹出不存在入弧的节点，为空或找不到时返回空
        /// </summary>
        /// <returns></returns>
        public Node<TKey> PopNonafferent()
        {
            if ( Nodes.Count == 0 )
            {
                return null;
            }

            Node<TKey> node = Nodes.FindNonafferent();
            if ( node != null )
            {
                Nodes.Remove( node.Key );
            }
            return node;
        }

        /// <summary>
        /// 弹出当前所有不存在入弧的节点，为空或找不到时返回空集合
        /// </summary>
        /// <returns></returns>
        public List<Node<TKey>> PopNonafferents()
        {
            if ( Nodes.Count == 0 )
            {
                return new List<Node<TKey>>();
            }

            List<Node<TKey>> results = Nodes.FindNonafferents();
            foreach ( Node<TKey> node in results )
            {
                Nodes.Remove( node.Key );
            }
            return results;
        }

        /// <summary>
        /// 循环弹出不存在入弧的节点，直到无法找到符合条件的节点为止
        /// </summary>
        public List<Node<TKey>> PopNonafferentsUntilNotFound()
        {
            return PopNonafferentsUntilNotFound( false );
        }

        /// <summary>
        /// 循环弹出不存在入弧的节点，直到无法找到符合条件的节点为止
        /// </summary>
        public List<Node<TKey>> PopNonafferentsUntilNotFound( bool breakCyclical )
        {
            List<Node<TKey>> results = new List<Node<TKey>>();
            int max = Nodes.Count + 1;
            int counter = 0;

            do
            {
                counter++;

                Debug.Assert( counter <= max );

                List<Node<TKey>> nonafferents = PopNonafferents();
                if (nonafferents.Count == 0 )
                {
                    if ( breakCyclical )
                    {
                        Node<TKey> node = BreakCyclicalHasMinAfferent();
                        if ( node == null )
                        {
                            break;
                        }
                        else
                        {
                            results.Add(node);
                        }
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    results.AddRange(nonafferents);
                }
            } while ( true );

            return results;
        }

        /// <summary>
        /// 断开发生循环的且出弧数最少的节点，并返回被强制断开的节点
        /// </summary>
        /// <returns></returns>
        public Node<TKey> BreakCyclicalHasMinAfferent()
        {
            if ( Nodes.Count == 0 )
            {
                return null;
            }

            // 以任意节点开始搜索循环
            Stack<Node<TKey>> stack = null;
            bool result = false;
            foreach ( Node<TKey> node in Nodes )
            {
                if ( Arcs.ExistsAfferent( node.Key ) && Arcs.ExistsEfferent( node.Key ) )
                {
                    stack = new Stack<Node<TKey>>();
                    stack.Push( node );
                    if ( result = FindCyclicals( node, stack ) )
                    {
                        break;
                    }
                }
            }

            if ( result )
            {
                Node<TKey> min = null;
                foreach ( Node<TKey> node in stack )
                {
                    int afferentCount = Arcs.GetAfferentCount( node.Key );
                    if ( min == null || Arcs.GetAfferentCount( min.Key ) > afferentCount )
                    {
                        min = node;
                    }
                }
                Debug.Assert( min != null );
                Nodes.Remove( min.Key );
                return min;
            }

            return null;
        }

        /// <summary>
        /// 弹出不存在出弧的节点，为空或找不到时返回空
        /// </summary>
        /// <returns></returns>
        public Node<TKey> PopNonefferent()
        {
            if ( Nodes.Count == 0 )
            {
                return null;
            }

            Node<TKey> node = Nodes.FindNonefferent();
            if ( node != null )
            {
                Nodes.Remove( node.Key );
            }
            return node;
        }

        /// <summary>
        /// 弹出当前所有不存在出弧的节点，为空或找不到时返回空集合
        /// </summary>
        /// <returns></returns>
        public List<Node<TKey>> PopNonefferents()
        {
            if ( Nodes.Count == 0 )
            {
                return new List<Node<TKey>>();
            }

            List<Node<TKey>> results = Nodes.FindNonefferents();
            foreach ( Node<TKey> node in results )
            {
                Nodes.Remove( node.Key );
            }
            return results;
        }

        /// <summary>
        /// 循环弹出不存在出弧的节点，直到无法找到符合条件的节点为止
        /// </summary>
        public List<Node<TKey>> PopNonefferentsUntilNotFound()
        {
            return PopNonefferentsUntilNotFound( false );
        }

        /// <summary>
        /// 循环弹出不存在出弧的节点，直到无法找到符合条件的节点为止
        /// </summary>
        /// <param name="breakCyclical"></param>
        /// <returns></returns>
        public List<Node<TKey>> PopNonefferentsUntilNotFound( bool breakCyclical )
        {
            List<Node<TKey>> results = new List<Node<TKey>>();
            int max = Nodes.Count + 1;
            int counter = 0;

            do
            {
                counter++;
                Debug.Assert( counter <= max );

                List<Node<TKey>> nonefferents = PopNonefferents();
                if (nonefferents.Count == 0 )
                {
                    if ( breakCyclical )
                    {
                        Node<TKey> node = BreakCyclicalHasMinEfferent();
                        if ( node == null )
                        {
                            break;
                        }
                        else
                        {
                            results.Add(node);
                        }
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    results.AddRange(nonefferents);
                }
            } while ( true );

            return results;
        }

        /// <summary>
        /// 断开发生循环的且出弧数最少的节点，并返回被强制断开的节点
        /// </summary>
        /// <returns></returns>
        public Node<TKey> BreakCyclicalHasMinEfferent()
        {
            if ( Nodes.Count == 0 )
            {
                return null;
            }

            // 以任意节点开始搜索循环
            Stack<Node<TKey>> stack = null;
            bool result = false;
            foreach ( Node<TKey> node in Nodes )
            {
                if ( Arcs.ExistsAfferent( node.Key ) && Arcs.ExistsEfferent( node.Key ) )
                {
                    stack = new Stack<Node<TKey>>();
                    stack.Push( node );
                    if ( result = FindCyclicals( node, stack ) )
                    {
                        break;
                    }
                }
            }

            if ( result )
            {
                Node<TKey> min = null;
                foreach ( Node<TKey> node in stack )
                {
                    int efferentCount = Arcs.GetEfferentCount( node.Key );
                    if ( min == null || Arcs.GetEfferentCount( min.Key ) > efferentCount )
                    {
                        min = node;
                    }
                }
                Debug.Assert( min != null );
                Nodes.Remove( min.Key );
                return min;
            }

            return null;
        }

        #region 工具方法 - 查找循环

        /// <summary>
        /// 
        /// </summary>
        /// <param name="first"></param>
        /// <param name="stack"></param>
        private bool FindCyclicals( Node<TKey> first,  Stack<Node<TKey>> stack )
        {
            Node<TKey> current = stack.Peek();

            foreach ( Arc<TKey> efferentArc in Arcs.GetEfferents( current.Key ) )
            {
                if ( Equals( efferentArc.To, first.Key ) )
                {
                    return true;
                }
            }

            // 继续寻找
            foreach ( Arc<TKey> efferentArc in Arcs.GetEfferents( current.Key ) )
            {
                if ( !Contains( stack, efferentArc.To ) )
                {
                    stack.Push( Nodes[efferentArc.To] );
                    if ( FindCyclicals( first, stack ) )
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stack"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private static bool Contains( Stack<Node<TKey>> stack, TKey key )
        {
            foreach ( Node<TKey> node in stack )
            {
                if ( Equals( node.Key, key ) )
                {
                    return true;
                }
            }
            return false;
        }

        #endregion
    }
}
