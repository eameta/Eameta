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
using Ea.Confluences.Conversions;
using Ea.Data;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Confluences
{
    /// <summary>
    /// 汇合转换集合
    /// </summary>
    [XmlEnumerable(typeof(AbstractConfluentConversion), true)]
    public sealed class ConfluentConversionCollection
        : IEnumerable<AbstractConfluentConversion>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly List<AbstractConfluentConversion> list = new List<AbstractConfluentConversion>();

        private ConfluentSource owner;

        /// <summary>
        /// 设置所属数据源（元模型反序列化后由 <see cref="ConfluentSource.Initialize"/> 调用）
        /// </summary>
        /// <param name="owner"></param>
        internal void SetOwner(ConfluentSource owner)
        {
            this.owner = owner;

            foreach (AbstractConfluentConversion conversion in this.list)
            {
                this.Attach(conversion);
            }
        }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count
        {
            get { return this.list.Count; }
        }

        /// <summary>
        /// 加入一条转换
        /// </summary>
        /// <param name="conversion"></param>
        public void Add(AbstractConfluentConversion conversion)
        {
            ArgumentValidation.CheckNull(nameof(conversion), conversion);

            if (conversion.Id.IsEmpty)
            {
                conversion.Id = Comb.NewComb();
            }

            this.Attach(conversion);
            this.list.Add(conversion);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            this.Add((AbstractConfluentConversion)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return this.Get(Plain.DeserializeComb(index));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void ISecondaryMetaModelEnumerable.Remove(string index)
        {
            this.Remove(Plain.DeserializeComb(index));
        }

        /// <summary>
        /// 按标识查找转换（找不到返回 null）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public AbstractConfluentConversion Get(Comb id)
        {
            foreach (AbstractConfluentConversion conversion in this.list)
            {
                if (conversion.Id == id)
                {
                    return conversion;
                }
            }

            return null;
        }

        /// <summary>
        /// 按业务标识（默认是目标字段名）查找转换（找不到返回 null）
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public AbstractConfluentConversion GetByKey(string key)
        {
            foreach (AbstractConfluentConversion conversion in this.list)
            {
                if (string.Equals(conversion.Key, key, StringComparison.OrdinalIgnoreCase))
                {
                    return conversion;
                }
            }

            return null;
        }

        /// <summary>
        /// 按标识移除转换
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(Comb id)
        {
            AbstractConfluentConversion conversion = this.Get(id);
            return conversion != null && this.list.Remove(conversion);
        }

        /// <summary>
        /// 复制为数组（便于在遍历中安全删除）
        /// </summary>
        /// <returns></returns>
        public AbstractConfluentConversion[] ToArray()
        {
            return this.list.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="count"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        bool IReorderable.Move(int start, int count, int target)
        {
            return CUtil.Move(this.list, start, count, target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="originalPositions"></param>
        void IReorderable.Reorder(int[] originalPositions)
        {
            CUtil.Reorder(this.list, originalPositions);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<AbstractConfluentConversion> GetEnumerator()
        {
            return this.list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.list.GetEnumerator();
        }

        private void Attach(AbstractConfluentConversion conversion)
        {
            conversion.Source = this.owner;

            if (this.owner != null)
            {
                conversion.SetParentMetaModel(this.owner);
            }
        }
    }
}
