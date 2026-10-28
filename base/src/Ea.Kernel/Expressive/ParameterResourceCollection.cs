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

using Ea.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// <see cref="IParameter"/>集合
    /// </summary>
    public sealed class ParameterResourceCollection: IEnumerable<IParameter>
    {
        private readonly ExpressionResource owner;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal ParameterResourceCollection(ExpressionResource owner)
        {
            Debug.Assert(owner != null);
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public ExpressionResource Owner
        {
            get { return owner; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public IParameter Get(IRunningContext runningContext, string name)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(name), name);

            foreach(IExpressionResourceProvider provider in owner.Providers)
            {
                if (provider.Parameters != null && provider.Parameters.TryGet(name, out IParameter parameter))
                {
                    return parameter;
                }
            }

            if (Owner.Parent != null)
            {
                return Owner.Parent.Parameters.Get(runningContext, name);
            }

            throw new ExpressiveException(Formatter.String("找不到名为{0}的参数资源。", name));
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="name"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, string name, out IParameter parameter)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(name), name);

            foreach (IExpressionResourceProvider provider in owner.Providers)
            {
                if (provider.Parameters != null && provider.Parameters.TryGet(name, out IParameter p))
                {
                    parameter = p;
                    return true;
                }
            }

            if (Owner.Parent != null)
            {
                return Owner.Parent.Parameters.TryGet(runningContext, name, out parameter);
            }

            parameter = null;
            return false;
        }


        /// <summary>
        /// 是否指定参数发源于此
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool IsSourceFrom(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            foreach (IExpressionResourceProvider provider in owner.Providers)
            {
                if (provider.Parameters != null && provider.Parameters.TryGet(name, out _))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<IParameter> IEnumerable<IParameter>.GetEnumerator()
        {
            return new Enumerator(Owner);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(Owner);
        }

        #region 内嵌类 - 枚举器

        /// <summary>
        /// 
        /// </summary>
        private sealed class Enumerator : IEnumerator<IParameter>
        {
            private readonly ExpressionResource root;
            private Queue<IExpressionResourceProvider> providers;
            private IEnumerator<IParameter> enumerator;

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
                        IParameterResourceProvider prp = providers.Dequeue().Parameters;
                        if (prp == null)
                        {
                            continue;
                        }
                        enumerator = prp.GetEnumerator();
                    }

                    if (enumerator.MoveNext())
                    {
                        return true;
                    }
                    else
                    {
                        enumerator = null;
                    }
                } while (providers.Count > 0 || enumerator != null);

                return false;
            }

            public void Reset()
            {
                enumerator = null;
                LoadProviders();
            }

            public IParameter Current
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
