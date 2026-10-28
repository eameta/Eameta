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
using System.Diagnostics;
using Ea.Expressive;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExtensionExpressionContextProvider : IExpressionContextIdentifiedProvider
    {
        private readonly Type type;
        private VariableSourceProvider variable;
        private ParameterProvider parameter;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public ExtensionExpressionContextProvider(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            this.type = type;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return type; }
        }

        string IExpressionContextIdentifiedProvider.Key
        {
            get { return string.Empty; }
        }

        IVariableSourceProvider IExpressionContextProvider.VariableSources
        {
            get { return variable ?? (variable = new VariableSourceProvider()); }
        }

        IParameterProvider IExpressionContextProvider.Parameters
        {
            get { return parameter ?? (parameter = new ParameterProvider()); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        internal static ExpressionContext CreateExpressionContext(Type type)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
#endif

            ExpressionContext expressionContext = new ExpressionContext(new ExpressionResource());
            expressionContext.Providers.Add(new ExtensionExpressionContextProvider(type));
            return expressionContext;
        }

        private sealed class VariableSourceProvider : IVariableSourceProvider
        {
            public bool TryGet(IRunningContext runningContext, string sourcePrefix, out IVariableSource variableSource)
            {
                variableSource = null;
                return false;
            }
        }

        private sealed class ParameterProvider : IParameterProvider
        {
            public bool TryGet(IRunningContext runningContext, string name, out object value)
            {
                value = null;
                return false;
            }
        }
    }
}