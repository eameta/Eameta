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
using Ea.Data;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Confluences
{
    /// <summary>
    /// 汇合数据源集合
    /// </summary>
    [XmlEnumerable(typeof(ConfluentSource), false)]
    public sealed class ConfluentSourceCollection
        : IEnumerable<ConfluentSource>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly List<ConfluentSource> list = new List<ConfluentSource>();

        private Confluence owner;

        /// <summary>
        /// 设置所属汇合定义（元模型反序列化后由 <see cref="Confluence.Initialize"/> 调用）
        /// </summary>
        /// <param name="owner"></param>
        internal void SetOwner(Confluence owner)
        {
            this.owner = owner;

            foreach (ConfluentSource source in this.list)
            {
                this.Attach(source);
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
        /// 加入一个数据源
        /// </summary>
        /// <param name="source"></param>
        public void Add(ConfluentSource source)
        {
            ArgumentValidation.CheckNull(nameof(source), source);

            if (source.Id.IsEmpty)
            {
                source.Id = Comb.NewComb();
            }

            this.Attach(source);
            this.list.Add(source);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            this.Add((ConfluentSource)item);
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
        /// 按标识查找数据源（找不到返回 null）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ConfluentSource Get(Comb id)
        {
            foreach (ConfluentSource source in this.list)
            {
                if (source.Id == id)
                {
                    return source;
                }
            }

            return null;
        }

        /// <summary>
        /// 按标识移除数据源
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(Comb id)
        {
            ConfluentSource source = this.Get(id);
            return source != null && this.list.Remove(source);
        }

        /// <summary>
        /// 复制为数组（便于在遍历中安全删除）
        /// </summary>
        /// <returns></returns>
        public ConfluentSource[] ToArray()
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
        public IEnumerator<ConfluentSource> GetEnumerator()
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

        private void Attach(ConfluentSource source)
        {
            source.Confluence = this.owner;

            if (this.owner != null)
            {
                source.SetParentMetaModel(this.owner);
            }
        }
    }
}
