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
using System.Text;
using Ea.PlainSerialization;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ExpressionResourceProviderPlainSerializer : AbstractPlainSerializer<AbstractExpressionResourceProvider>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, AbstractExpressionResourceProvider value)
        {
            List<string> arguments = new List<string>();
            value.InternalAppendArguments(kernel, arguments);
            return Plain.Serialize(arguments.ToArray());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override AbstractExpressionResourceProvider Deserialize(Kernel kernel, string text)
        {
            string[] strings = kernel.Plain.Deserialize<string[]>(text);
            Type type = kernel.Plain.Deserialize<Type>(strings[0]);
            AbstractExpressionResourceProvider provider = kernel.CreateInstance<AbstractExpressionResourceProvider>(type);
            provider.InternalPostDeserialize(kernel, strings);
            return provider;
        }
    }
}
