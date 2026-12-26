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
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Computing.Dependent
{
    /// <summary>
    /// 补充线索字段集合
    /// </summary>
    [XmlEnumerable(typeof(DependentClueItem), true)]
    public sealed class DependentClueItemCollection : IEnumerable<DependentClueItem>, IXmlEnumerable, ISecondaryMetaModelEnumerable
    {
        private readonly DependentComputing owner;
        private readonly Dictionary<Comb, DependentClueItem> idDictionary;
        private Expression targetCondition;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal DependentClueItemCollection(DependentComputing owner)
        {
            this.owner = owner;
            idDictionary = new Dictionary<Comb, DependentClueItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((DependentClueItem) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(DependentClueItem item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            idDictionary.Add(item.Id, item);
            item.Parent = owner;
            targetCondition = null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DependentClueItem Get(Comb id)
        {
            return idDictionary[id];
        }

        /// <summary>
        /// 线索项数量
        /// </summary>
        public int Count
        {
            get { return idDictionary.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(Comb id)
        {
            if (!idDictionary.Remove(id))
            {
                return false;
            }

            targetCondition = null;
            return true;
        }

        /// <summary>
        /// 创建全部补充线索字段的合并匹配条件
        /// </summary>
        /// <returns></returns>
        public Expression CreateTargetCondition()
        {
            if (targetCondition != null)
            {
                return targetCondition;
            }

            Expression condition = null;
            foreach (DependentClueItem item in this)
            {
                condition = Expression.And(item.CreateTargetCondition(), condition);
            }
            return (targetCondition = condition);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<DependentClueItem> IEnumerable<DependentClueItem>.GetEnumerator()
        {
            return idDictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return idDictionary.Values.GetEnumerator();
        }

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
    }
}
