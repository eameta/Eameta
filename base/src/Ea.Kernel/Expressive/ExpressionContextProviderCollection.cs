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

using System.Collections;
using System.Collections.Generic;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExpressionContextProviderCollection : IEnumerable<IExpressionContextProvider>
    {
        private readonly Stack<IExpressionContextProvider> stack = new Stack<IExpressionContextProvider>();
        private readonly Dictionary<string, IExpressionContextIdentifiedProvider> keyDictionary = new Dictionary<string, IExpressionContextIdentifiedProvider>();

        /// <summary>
        /// 
        /// </summary>
        internal ExpressionContextProviderCollection()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="provider"></param>
        public void Add(IExpressionContextProvider provider)
        {
            ArgumentValidation.CheckNull(nameof(provider), provider);
            InnerAdd(provider);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="provider"></param>
        private void InnerAdd(IExpressionContextProvider provider)
        {
            stack.Push(provider);
            IExpressionContextIdentifiedProvider identified = provider as IExpressionContextIdentifiedProvider;
            if (identified != null)
            {
                keyDictionary.Add(identified.Key, identified);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public IExpressionContextIdentifiedProvider Get(string key)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            return keyDictionary[key];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<IExpressionContextProvider> IEnumerable<IExpressionContextProvider>.GetEnumerator()
        {
            return stack.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator GetEnumerator()
        {
            return stack.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal string PlainSerialize(Kernel kernel)
        {
            List<string> strings = new List<string>(stack.Count);
            foreach(IExpressionResourceProvider provider in stack)
            {
                strings.Add(kernel.Plain.Serialize(provider));
            }
            return Plain.Serialize(strings.ToArray());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal ExpressionContextProviderCollection Clone()
        {
            ExpressionContextProviderCollection clone = new ExpressionContextProviderCollection();
            foreach(IExpressionContextProvider provider in this)
            {
                clone.InnerAdd(provider);
            }
            return clone;
        }
    }
}