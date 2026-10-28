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
using System.Runtime.InteropServices;
using Ea.Data.Filling;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof (HtmlAttributeItem))]
    [GuidAttribute("abd77403-1ece-4e02-8d46-dfd8d2204e46")] //0374d7abce1e024e8d46dfd8d2204e46
    public sealed class HtmlAttributeItemCollection : IEnumerable<HtmlAttributeItem>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly Dictionary<Comb, HtmlAttributeItem> dict = new();
        private readonly List<HtmlAttributeItem> list = new List<HtmlAttributeItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal HtmlAttributeItemCollection(HtmlAttributes owner)
        {
            Owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public HtmlAttributes Owner
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((HtmlAttributeItem) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributeItem"></param>
        public void Add(HtmlAttributeItem attributeItem)
        {
            ArgumentValidation.CheckNull(nameof(attributeItem), attributeItem);
            InnerAdd(attributeItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributeItem"></param>
        private void InnerAdd(HtmlAttributeItem attributeItem)
        {
            dict.Add(attributeItem.Id, attributeItem);
            list.Add(attributeItem);
            attributeItem.Container = this;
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
        /// <returns></returns>
        public HtmlAttributeItem Get(Comb id)
        {
            return dict[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out HtmlAttributeItem item)
        {
            return dict.TryGetValue(id, out item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(Comb id)
        {
            if (dict.TryGetValue(id, out HtmlAttributeItem item))
            {
                list.Remove(item);
                return true;
            }
            return false;
        }

        #region IEnumerable<HtmlAttributeItem> 成员

        IEnumerator<HtmlAttributeItem> IEnumerable<HtmlAttributeItem>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        #region IEnumerable 成员

        IEnumerator IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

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
            return CUtil.Move<HtmlAttributeItem>(list, start, count, target);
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