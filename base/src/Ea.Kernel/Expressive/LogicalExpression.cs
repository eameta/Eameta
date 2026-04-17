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
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 逻辑表达式基类
    /// </summary>
    public abstract class LogicalExpression : Expression, ISimpleEvaluatable
    {
        /// <summary>
        /// 
        /// </summary>
        protected LogicalExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        protected LogicalExpression(params Expression[] children)
            : base(children)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Left
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual Expression Right
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected abstract string Operator { get; }

        /// <summary>
        /// 
        /// </summary>
        public abstract LogicalExpressionOperatorDisplayText OperatorDisplayText { get; }

        #region 简单估值

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        object ISimpleEvaluatable.Evaluate(ExpressionContext expressionContext, Type resultType)
        {
            Debug.Assert(resultType != null);
            Debug.Assert(expressionContext != null);

            return SimpleEvaluate(resultType, expressionContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resultType"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected abstract object SimpleEvaluate(Type resultType, ExpressionContext expressionContext);

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected override void InnerSerialize(StringBuilder builder)
        {
            builder.Append(Formatter.LEFT_BRACKET);
            Left.Serialize(builder);

            builder.Append(Operator);

            Right.Serialize(builder);
            builder.Append(Formatter.RIGHT_BRACKET);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            if (Left.Priority != OperatorPriority.None && Priority > Left.Priority)
            {
                builder.Append(ExpressionBracketDisplayText.Left);
                Left.WriteDisplayText(builder, options);
                builder.Append(ExpressionBracketDisplayText.Right);
            }
            else
            {
                Left.WriteDisplayText(builder, options);
            }

            builder.Append(OperatorDisplayText);

            if (Right.Priority != OperatorPriority.None && Priority > Right.Priority)
            {
                builder.Append(ExpressionBracketDisplayText.Left);
                Right.WriteDisplayText(builder, options);
                builder.Append(ExpressionBracketDisplayText.Right);
            }
            else
            {
                Right.WriteDisplayText(builder, options);
            }
        }
    }
}