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
    /// 变量源资源集合，向上级递归追溯
    /// </summary>
    public sealed class VariableSourceResourceCollection : IEnumerable<DataItemResource>
    {
        private readonly Dictionary<string, DataItemResource> dictionary = new ();
        private readonly Dictionary<string, DataItemResource> aliasMap = new();

        /// <summary>
        /// 变量源资源集合
        /// </summary>
        /// <param name="owner"></param>
        internal VariableSourceResourceCollection(ExpressionResource owner)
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
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        public bool Contains(string sourcePrefix)
        {
            return TryGet(sourcePrefix, out _);
        }

        /// <summary>
        /// 默认不应该直接添加，因为信息不全，比如少规格，应该采用Provider，这里用于动态产生的变量源
        /// </summary>
        /// <param name="source"></param>
        internal void Add(DataItemResource source)
        {
            ArgumentValidation.CheckNull(nameof(source), source);
            if (source.HasAlias)
            {
                aliasMap.Add(source.Alias, source);
            }
            dictionary.Add(source.GlobalName, source);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="dataItemResource"></param>
        /// <returns></returns>
        public bool TryGet(string sourcePrefix, out DataItemResource dataItemResource)
        {
            ArgumentValidation.CheckNull(nameof(sourcePrefix), sourcePrefix);

            if (dictionary.TryGetValue(sourcePrefix, out dataItemResource))
            {
                return true;
            }

            // 按别名查找
            if (aliasMap.TryGetValue(sourcePrefix, out dataItemResource))
            {
                return true;
            }

            foreach (IExpressionResourceProvider provider in Owner.Providers)
            {
                if (provider.VariableSources != null && provider.VariableSources.TryGet(sourcePrefix, out dataItemResource))
                {
                    return true;
                }
            }

            // 递归向上追溯
            if (Owner.Parent != null)
            {
                return Owner.Parent.Variables.TryGet(sourcePrefix, out dataItemResource);
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        public DataItemResource Get(string sourcePrefix)
        {
            ArgumentValidation.CheckNull(nameof(sourcePrefix), sourcePrefix);

            DataItemResource result;
            if (dictionary.TryGetValue(sourcePrefix, out result))
            {
                return result;
            }

            // 按别名查找
            if (aliasMap.TryGetValue(sourcePrefix, out result))
            {
                return result;
            }

            foreach (IExpressionResourceProvider provider in Owner.Providers)
            {
                if (provider.VariableSources != null && provider.VariableSources.TryGet(sourcePrefix, out result))
                {
                    return result;
                }
            }

            // 递归向上追溯
            if (Owner.Parent != null)
            {
                return Owner.Parent.Variables.Get(sourcePrefix);
            }

            throw new ExpressiveException(Formatter.String(Resources.Ex_Ea_Expressive_VariableSourceResourceCollection_NotFoundBySourcePrefix, sourcePrefix));
        }

        #region IEnumerable<DataItemResource> 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<DataItemResource> GetEnumerator()
        {
            return new Enumerator(Owner);
        }

        #endregion

        #region IEnumerable 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(Owner);
        }

        #endregion

        #region 内嵌类 - 枚举器

        /// <summary>
        /// 
        /// </summary>
        private sealed class Enumerator : IEnumerator<DataItemResource>
        {
            private readonly ExpressionResource root;
            private Queue<IExpressionResourceProvider> providers;
            private IEnumerator<DataItemResource> enumerator;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="expressionResource"></param>
            internal Enumerator(ExpressionResource expressionResource)
            {
                root = expressionResource;
                LoadProviders();
            }

            /// <summary>
            /// 
            /// </summary>
            private void LoadProviders()
            {
                providers = new Queue<IExpressionResourceProvider>();
                ExpressionResource current = root;
                while (current != null)
                {
                    foreach (IExpressionResourceProvider provider in current.Providers)
                    {
                        providers.Enqueue(provider);
                    }
                    current = current.Parent;
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public bool MoveNext()
            {
                do
                {
                    if (enumerator == null)
                    {
                        if (providers.Count == 0)
                        {
                            return false;
                        }
                        IVariableSourceResourceProvider vsrp = providers.Dequeue().VariableSources;
                        if (vsrp == null)
                        {
                            continue;
                        }
                        enumerator = vsrp.GetEnumerator();
                    }

                    if (enumerator.MoveNext())
                    {
                        return true;
                    }
                    else
                    {
                       enumerator = null;
                    }
                } while(providers.Count > 0 || enumerator != null);

                return false;
            }

            /// <summary>
            /// 
            /// </summary>
            public void Reset()
            {
                enumerator = null;
                LoadProviders();
            }

            public DataItemResource Current
            {
                get { return enumerator?.Current; }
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
    }
}