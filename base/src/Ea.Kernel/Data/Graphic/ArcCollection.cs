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
using System.Text;

namespace Ea.Data.Graphic
{
    /// <summary>
    /// 连接弧集合
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    public sealed class ArcCollection<TKey> : IEnumerable<Arc<TKey>>
    {
        private readonly Graph<TKey> graph;
        private readonly List<Arc<TKey>> list = new List<Arc<TKey>>();
        // 传入某节点的所有弧
        private Dictionary<TKey, List<Arc<TKey>>> afferents;
        // 从某节点传出的所有弧
        private Dictionary<TKey, List<Arc<TKey>>> efferents;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="graph"></param>
        internal ArcCollection( Graph<TKey> graph )
        {
            this.graph = graph;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="arc"></param>
        public void Add( Arc<TKey> arc )
        {
            ArgumentValidation.CheckNull( nameof(arc), arc );
            if ( !graph.PermitSelfArc && Equals( arc.From, arc.To ) )
            {
                // 排除掉指向自身的链接符
                return;
            }
            list.Add( arc );
            afferents = null;
            efferents = null;
        }

        /// <summary>
        /// 弧数量
        /// </summary>
        public int Count
        {
            get => list.Count;
        }

        /// <summary>
        /// 传入某节点的所有弧
        /// </summary>
        private Dictionary<TKey, List<Arc<TKey>>> Afferents
        {
            get { return afferents ??= CUtil.ToDictList<TKey, Arc<TKey>>(list, delegate(Arc<TKey> arc) { return arc.To; }); }
        }

        /// <summary>
        /// 从某节点传出的所有弧
        /// </summary>
        private Dictionary<TKey, List<Arc<TKey>>> Efferents
        {
            get { return efferents ??= CUtil.ToDictList<TKey, Arc<TKey>>(list, delegate(Arc<TKey> arc) { return arc.From; }); }
        }

        /// <summary>
        /// 是否存在传入指定节点的弧
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool ExistsAfferent( TKey key )
        {
            return Afferents.ContainsKey( key );
        }

        /// <summary>
        /// 获取传入指定节点的所有弧
        /// </summary>
        /// <param name="key"></param>
        public IList<Arc<TKey>> GetAfferents( TKey key )
        {
            List<Arc<TKey>> results;
            if ( Afferents.TryGetValue( key, out results ) )
            {
                return results.AsReadOnly();
            }
            return new List<Arc<TKey>>().AsReadOnly();
        }

        /// <summary>
        /// 获取传入指定节点弧的数量
        /// </summary>
        /// <param name="key"></param>
        public int GetAfferentCount( TKey key )
        {
            List<Arc<TKey>> results;
            if ( Afferents.TryGetValue( key, out results ) )
            {
                return results.Count;
            }
            return 0;
        }

        /// <summary>
        /// 是否存在从指定节点传出的弧
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool ExistsEfferent( TKey key )
        {
            return Efferents.ContainsKey( key );
        }

        /// <summary>
        /// 获取从指定节点传出的所有弧
        /// </summary>
        /// <param name="key"></param>
        public IList<Arc<TKey>> GetEfferents( TKey key )
        {
            List<Arc<TKey>> results;
            if ( Efferents.TryGetValue( key, out results ) )
            {
                return results.AsReadOnly();
            }
            return new List<Arc<TKey>>().AsReadOnly();
        }

        /// <summary>
        /// 获取从指定节点传出弧数量
        /// </summary>
        /// <param name="key"></param>
        public int GetEfferentCount( TKey key )
        {
            List<Arc<TKey>> results;
            if ( Efferents.TryGetValue( key, out results ) )
            {
                return results.Count;
            }
            return 0;
        }

        /// <summary>
        /// 删除与指定节点相关的所有弧（传入和传出）
        /// </summary>
        /// <param name="key"></param>
        public void RemoveArcs( TKey key )
        {
            List<Arc<TKey>> results;

            if ( Efferents.TryGetValue( key, out results ) )
            {
                foreach ( Arc<TKey> arc in results )
                {
                    list.Remove( arc );
                }
            }

            if ( Afferents.TryGetValue( key, out results ) )
            {
                foreach ( Arc<TKey> arc in results )
                {
                    list.Remove( arc );
                }
            }

            efferents = null;
            afferents = null;
        }

        IEnumerator<Arc<TKey>> IEnumerable<Arc<TKey>>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }
}