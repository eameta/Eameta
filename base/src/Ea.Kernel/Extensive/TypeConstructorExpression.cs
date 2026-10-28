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
using Ea.Expressive;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), ArgCount = -1)]
    public sealed class TypeConstructorExpression: ExtensionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "TypeConstructor";

        private Type[] parameterTypes;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameterTypes"></param>
        public TypeConstructorExpression(params Type[] parameterTypes)
            : base(GetParameterTypes(parameterTypes))
        {
            this.parameterTypes = parameterTypes;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameterTypes"></param>
        /// <returns></returns>
        private static Expression[] GetParameterTypes( Type[] parameterTypes )
        {
            Expression[] expressions = new Expression[parameterTypes.Length];
            for ( int i = 0; i < parameterTypes.Length; i++ )
            {
                expressions[i] = new StringExpression( Plain.Serialize( parameterTypes[i] ) );
            }
            return expressions;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string Token
        {
            get { return TOKEN; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        protected override bool Evaluate( Type type )
        {
            return type.GetConstructor( parameterTypes ) != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            TypeConstructorExpression expression = new TypeConstructorExpression();
            expression.parameterTypes = parameterTypes;
            return expression;
        }
    }
}
