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

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CastExpression : Expression
    {
        /// <summary>
        /// 
        /// </summary>
        internal CastExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="argument"></param>
        public CastExpression( Expression type, Expression argument )
            : base( type, argument )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Type
        {
            get => Children[0];
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Argument
        {
            get => Children[1];
        }

        /// <summary>
        /// 
        /// </summary>
        internal override OperatorPriority Priority
        {
            get { return OperatorPriority.Fifth; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new CastExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            Type type = Type.EvaluateInternal<Type>(runningContext, expressionContext);
            object value = Argument.EvaluateInternal(runningContext, expressionContext, resultType);
            return Convert.ChangeType(value, type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected override void InnerSerialize(StringBuilder builder)
        {
            builder.Append(Formatter.LEFT_BRACKET);
            Type.Serialize(builder);
            builder.Append(Formatter.RIGHT_BRACKET);
            Argument.Serialize(builder);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(ExpressionBracketDisplayText.Left);
            Type.WriteDisplayText(builder, options);
            builder.Append(ExpressionBracketDisplayText.Right);
            Argument.WriteDisplayText(builder, options);
        }
    }
}
