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
using Ea.Properties;

namespace Ea.Expressive
{
    /// <summary>
    /// 查询量源资源集合，查询量仅当前表达式资源有效，不向上级追溯
    /// </summary>
    public sealed class QueriableSourceResourceCollection : IEnumerable<DataItemResource>
    {
        private readonly Dictionary<string, QueriableSourceResource> dictionary = new Dictionary<string, QueriableSourceResource>();

        /// <summary>
        /// 查询量源资源集合
        /// </summary>
        /// <param name="owner"></param>
        internal QueriableSourceResourceCollection(ExpressionResource owner)
        {
            Owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public ExpressionResource Owner
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => dictionary.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<string> SourcePrefixes
        {
            get => dictionary.Keys;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        public bool Contains(string sourcePrefix)
        {
            ArgumentValidation.CheckNull(nameof(sourcePrefix), sourcePrefix);
            return ContainsImpl(sourcePrefix);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        internal bool ContainsImpl(string sourcePrefix)
        {
            if (dictionary.ContainsKey(sourcePrefix))
            {
                return true;
            }

            // 特殊处理空，空是默认的唯一查询量
            if (string.IsNullOrEmpty(sourcePrefix) && dictionary.Count == 1)
            {
                // TODO: 这里考虑去掉
                return true;
            }

            DataItemResource dataItemResource;
            if (Owner.Variables.TryGet(sourcePrefix, out dataItemResource))
            {
                return dictionary.ContainsKey(dataItemResource.GlobalName)
                    || (dataItemResource.HasAlias && dictionary.ContainsKey(dataItemResource.Alias));
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="source"></param>
        internal void Set(QueriableSourceResource source)
        {
            ArgumentValidation.CheckNull(nameof(source), source);
            Set(source.Name);
        }

        /// <summary>
        /// 设置指定前缀的查询源
        /// </summary>
        /// <param name="sourcePrefix"></param>
        public void Set(string sourcePrefix)
        {
            ArgumentValidation.CheckNull(nameof(sourcePrefix), sourcePrefix);
            QueriableSourceResource item = new QueriableSourceResource(sourcePrefix);
            dictionary[item.Name] = item;
        }

        /// <summary>
        /// 注册新变量源，别名以及设置查询源（仅用于查询时动态产生的变量源）
        /// </summary>
        /// <param name="dataItemResource"></param>
        public void Set(DataItemResource dataItemResource)
        {
            ArgumentValidation.CheckNull(nameof(dataItemResource), dataItemResource);
            Owner.Variables.Add(dataItemResource);
            Set(dataItemResource.GlobalName);
        }

        /// <summary>
        /// 去掉指定来源前缀或别名的查询量
        /// </summary>
        /// <param name="sourcePrefixOrAlias"></param>
        public void Remove(string sourcePrefixOrAlias)
        {
            ArgumentValidation.CheckNull(nameof(sourcePrefixOrAlias), sourcePrefixOrAlias);

            string sourcePrefix = Owner.EnsureGetSourcePrefix(sourcePrefixOrAlias);
            dictionary.Remove(sourcePrefix);
        }

        /// <summary>
        /// 获取指定数据源前缀或别名的查询量
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        public DataItemResource Get(string sourcePrefix)
        {
            ArgumentValidation.CheckNull(nameof(sourcePrefix), sourcePrefix);

            QueriableSourceResource item;
            if (dictionary.TryGetValue(sourcePrefix, out item))
            {
                return Owner.Variables.Get(item.Name);
            }

            if (sourcePrefix == string.Empty && Count == 1)
            {
                return First();
            }

            // 按别名查询
            DataItemResource dataItemResource;
            if (Owner.Variables.TryGet(sourcePrefix, out dataItemResource))
            {
                if (dictionary.ContainsKey(dataItemResource.GlobalName))
                {
                    return dataItemResource;
                }
            }

            throw new ExpressiveException(Formatter.String(Resources.Ex_Ea_Expressive_QueribleSourceResourceCollection_NotFoundBySourcePrefix, sourcePrefix));
        }

        /// <summary>
        /// 获取第一个查询量，没有则抛出异常
        /// </summary>
        /// <returns></returns>
        public DataItemResource First()
        {
            QueriableSourceResource first = null;
            foreach (QueriableSourceResource item in dictionary.Values)
            {
                first = item;
                break;
            }

            if (first == null)
            {
                throw new ExpressiveException("Haven't any queriable source.");
            }

            return Owner.Variables.Get(first.Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        internal void CopyTo(QueriableSourceResourceCollection target)
        {
            foreach(KeyValuePair<string, QueriableSourceResource> pair in dictionary)
            {
                target.dictionary.Add(pair.Key, pair.Value);
            }
        }

        #region IEnumerable<DataItemResource> 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<DataItemResource> GetEnumerator()
        {
            return new Enumerator(dictionary.Values.GetEnumerator(), Owner);
        }

        #endregion

        #region IEnumerable 成员

        IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(dictionary.Values.GetEnumerator(), Owner);
        }

        #endregion

        #region 内嵌类 - 枚举器

        /// <summary>
        /// 
        /// </summary>
        private sealed class Enumerator : IEnumerator<DataItemResource>
        {
            private readonly IEnumerator<QueriableSourceResource> itemEnumerator;
            private readonly ExpressionResource expressionResource;

            internal Enumerator(IEnumerator<QueriableSourceResource> itemEnumerator, ExpressionResource expressionResource)
            {
                this.itemEnumerator = itemEnumerator;
                this.expressionResource = expressionResource;
            }

            public bool MoveNext()
            {
                return itemEnumerator.MoveNext();
            }

            public void Reset()
            {
                itemEnumerator.Reset();
            }

            public DataItemResource Current
            {
                get { return itemEnumerator.Current != null ? expressionResource.Variables.Get(itemEnumerator.Current.Name) : null; }
            }

            object IEnumerator.Current
            {
                get { return Current; }
            }

            public void Dispose()
            {
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal string PlainSerialize(Kernel kernel)
        {
            return kernel.Plain.Serialize(new List<QueriableSourceResource>(dictionary.Values).ToArray());
        }
    }
}