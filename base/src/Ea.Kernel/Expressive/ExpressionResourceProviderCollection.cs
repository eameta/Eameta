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
using Ea.Properties;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExpressionResourceProviderCollection: IEnumerable<IExpressionResourceProvider>
    {
        private readonly ExpressionResource owner;
        private readonly Stack<IExpressionResourceProvider> providers = new ();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal ExpressionResourceProviderCollection(ExpressionResource owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="provider"></param>
        public void Add(IExpressionResourceProvider provider)
        {
            ArgumentValidation.CheckNull(nameof(provider), provider);
            if (!owner.IsDeserializing && owner.Initialized && !provider.Initialized)
            {
                throw new ArgumentException(Formatter.String(Resources.Ex_Ea_Expressive_ExpressionResourceProviderCollection_ProviderMustBeInitialized, provider.GetType()), "provider");
            }
            if (owner.ReadOnly)
            {
                throw new ArgumentException("表达式资源只读，不允许添加资源补充器！");
            }
            providers.Push(provider);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<IExpressionResourceProvider> IEnumerable<IExpressionResourceProvider>.GetEnumerator()
        {
            return providers.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return providers.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal string PlainSerialize(Kernel kernel)
        {
            List<string> strings = new List<string>(providers.Count);
            foreach(IExpressionResourceProvider provider in providers)
            {
                strings.Add(kernel.Plain.Serialize(provider));
            }
            return Plain.Serialize(strings.ToArray());
        }
    }
}
