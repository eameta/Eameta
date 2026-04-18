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
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PurviewPointCollection : IEnumerable<PurviewPoint>, ITreeCollection
    {
        readonly List<PurviewPoint> list = new List<PurviewPoint>();
        readonly Dictionary<Comb, PurviewPoint> dict = new Dictionary<Comb, PurviewPoint>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        public PurviewPointCollection(PurviewPoint owner)
        {
            Owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public PurviewPoint Owner
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => list.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="purviewPoint"></param>
        public void Add(PurviewPoint purviewPoint)
        {
            dict.Add(purviewPoint.Id, purviewPoint);

            int index = list.FindIndex(pp => pp.Ordinal > purviewPoint.Ordinal);
            if (index == -1)
            {
                index = list.FindIndex(pp => Comparer<Comb>.Default.Compare(pp.Id, purviewPoint.Id) > 0);
            }
            if (index >= 0)
            {
                list.Insert(index, purviewPoint);
            }
            else
            {
                list.Add(purviewPoint);
            }

            purviewPoint.Parent = Owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public int GetIndex(Comb id)
        {
            return list.FindIndex(pp => pp.Id == id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public PurviewPoint Get(int index)
        {
            return list[index];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ITree ITreeCollection.Get(int index)
        {
            return Get(index);
        }

        /// <summary>
        /// 获取最高项（即最后一项），没有时返回空
        /// </summary>
        /// <returns></returns>
        public PurviewPoint NullsafeGetHighest()
        {
            return list.Count == 0 ? null : list[^1];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<PurviewPoint> IEnumerable<PurviewPoint>.GetEnumerator()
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
