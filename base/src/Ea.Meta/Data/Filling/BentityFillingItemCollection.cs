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
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(BentityFillingItem), true)]
    public sealed class BentityFillingItemCollection : IEnumerable<BentityFillingItem>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly BentityFilling owner;
        private readonly List<BentityFillingItem> list = new List<BentityFillingItem>();
        private readonly Dictionary<Comb, BentityFillingItem> dictionary = new Dictionary<Comb, BentityFillingItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal BentityFillingItemCollection(BentityFilling owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public BentityFillingItem Get(Comb id)
        {
            return dictionary[id];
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
        /// <param name="fillingItem"></param>
        public void Add(BentityFillingItem fillingItem)
        {
            ArgumentValidation.CheckNull(nameof(fillingItem), fillingItem);
            fillingItem.Parent = owner;
            dictionary.Add(fillingItem.Id, fillingItem);
            list.Add(fillingItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((BentityFillingItem) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(Comb id)
        {
            BentityFillingItem fillingItem;
            if (dictionary.TryGetValue(id, out fillingItem))
            {
                dictionary.Remove(id);
                list.Remove(fillingItem);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<BentityFillingItem> IEnumerable<BentityFillingItem>.GetEnumerator()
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

        #region ISecondaryMetaModelEnumerable

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return Get(Plain.DeserializeComb(index));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void ISecondaryMetaModelEnumerable.Remove(string index)
        {
            Remove(Plain.DeserializeComb(index));
        }

        #endregion

        #region IReorderable 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="count"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        bool IReorderable.Move(int start, int count, int target)
        {
            return CUtil.Move<BentityFillingItem>(list, start, count, target);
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
