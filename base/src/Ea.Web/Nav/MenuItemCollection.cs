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
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.Nav
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(MenuItem), true)]
    public sealed class MenuItemCollection : IEnumerable<MenuItem>, IXmlEnumerable, ITreeCollection, IReorderable
    {
        private readonly MenuItem owner;
        private readonly List<MenuItem> list = new List<MenuItem>();
        private readonly Dictionary<Comb, MenuItem> dictionary = new Dictionary<Comb,MenuItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal MenuItemCollection(MenuItem owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public MenuItem Owner
        {
            get { return owner; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(MenuItem item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            item.Parent = owner;
            dictionary.Add(item.Id, item);
            list.Add(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public MenuItem this[int index]
        {
            get { return list[index]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public MenuItem Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Contains(Comb id)
        {
            return dictionary.ContainsKey(id);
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
        /// <param name="id"></param>
        public bool Remove(Comb id)
        {
            MenuItem menuItem;
            if (dictionary.TryGetValue(id, out menuItem))
            {
                dictionary.Remove(id);
                list.Remove(menuItem);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        internal int IndexOf(MenuItem item)
        {
            return list.IndexOf(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ITree ITreeCollection.Get(int index)
        {
            return list[index];
        }

        void IXmlEnumerable.Add(object item)
        {
            Add((MenuItem) item);
        }

        #region IEnumerator 接口成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<MenuItem> IEnumerable<MenuItem>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        #region IReorderable 接口成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="count"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        bool IReorderable.Move(int start, int count, int target)
        {
            return CUtil.Move(list, start, count, target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="originalPositions"></param>
        void IReorderable.Reorder(int[] originalPositions)
        {
            CUtil.Reorder(list, originalPositions);
        }

        #endregion
    }
}
