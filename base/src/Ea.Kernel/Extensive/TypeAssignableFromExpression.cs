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
using Ea.Expressive;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), ArgCount = 1)]
    public sealed class TypeAssignableFromExpression : ExtensionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "TypeAssignableFrom";

        private Type baseType;

        /// <summary>
        /// 
        /// </summary>
        internal TypeAssignableFromExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="baseType"></param>
        public TypeAssignableFromExpression(Type baseType) : base(new StringExpression(Plain.Serialize(baseType)))
        {
            ArgumentValidation.CheckNull(nameof(baseType), baseType);
            this.baseType = baseType;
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
            return baseType.IsAssignableFrom( type );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            TypeAssignableFromExpression expression = new TypeAssignableFromExpression();
            expression.baseType = baseType;
            return expression;
        }
    }
}