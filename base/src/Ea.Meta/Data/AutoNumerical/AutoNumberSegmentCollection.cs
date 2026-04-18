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

using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.AutoNumerical
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(AutoNumberSegment), true)]
    public sealed class AutoNumberSegmentCollection: IEnumerable<AutoNumberSegment>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly List<AutoNumberSegment> list = new List<AutoNumberSegment>();
        private readonly Dictionary<Comb, AutoNumberSegment> dictionary = new Dictionary<Comb, AutoNumberSegment>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        public AutoNumberSegmentCollection(AutoNumber owner)
        {
            Owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public AutoNumber Owner
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="segment"></param>
        public void Add(AutoNumberSegment segment)
        {
            ArgumentValidation.CheckNull(nameof(segment), segment);
            dictionary.Add(segment.Id, segment);
            list.Add(segment);
            segment.Parent = Owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        void IXmlEnumerable.Add(object value)
        {
            Add((AutoNumberSegment)value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public AutoNumberSegment Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(Comb id)
        {
            AutoNumberSegment segment;
            if (dictionary.TryGetValue(id, out segment))
            {
                dictionary.Remove(id);
                list.Remove(segment);
                return true;
            }
            return false;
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

        #region IEnumerator 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<AutoNumberSegment> IEnumerable<AutoNumberSegment>.GetEnumerator()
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
            if (!CUtil.Move(list, start, count, target))
            {
                return false;
            }
            return true;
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
