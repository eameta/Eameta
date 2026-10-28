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
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(BfieldIntercomputationItem))]
    public sealed class BfieldIntercomputationItemCollection : IEnumerable<BfieldIntercomputationItem>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly IBfieldIntercomputationSource owner;
        private readonly string propertyName;
        private readonly List<BfieldIntercomputationItem> list = new List<BfieldIntercomputationItem>();
        private readonly Dictionary<Comb, BfieldIntercomputationItem> dictionary = new Dictionary<Comb, BfieldIntercomputationItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="propertyName"></param>
        internal BfieldIntercomputationItemCollection(IBfieldIntercomputationSource owner, string propertyName)
        {
            this.owner = owner;
            this.propertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public IBfieldIntercomputationSource Owner
        {
            get { return owner; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get { return propertyName; }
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
        /// <param name="item"></param>
        public void Add(BfieldIntercomputationItem item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            item.Parent = owner;
            item.Container = this;
            dictionary.Add(item.Id, item);
            list.Add(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(Comb id)
        {
            BfieldIntercomputationItem item;
            if (dictionary.TryGetValue(id, out item))
            {
                dictionary.Remove(id);
                return list.Remove(item);
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public BfieldIntercomputationItem Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out BfieldIntercomputationItem item)
        {
            return dictionary.TryGetValue(id, out item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((BfieldIntercomputationItem)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        internal BfieldIntercomputationItem InternalMatchItem(IRunningContext runningContext, Edata current)
        {
            if (Count == 0)
            {
                return null;
            }

            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, Owner.ExpressionResource);
            expressionContext.VariableSources.Set(Owner.Intercomputation.HostSourcePrefix, current);
            foreach (BfieldIntercomputationItem item in this)
            {
                if (Expression.IsNullOrEmpty(item.Precondition) || item.Precondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    return item;
                }
            }
            return null;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            foreach (BfieldIntercomputationItem item in this)
            {
                item.InternalInitialize(runningContext);
            }
        }

        #endregion

        #region IEnumerator

        IEnumerator<BfieldIntercomputationItem> IEnumerable<BfieldIntercomputationItem>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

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
