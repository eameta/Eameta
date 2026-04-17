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
    /// 
    /// </summary>
    public abstract class ArithmeticExpression : Expression, ISimpleEvaluatable
    {
        ArithmeticExpressionOperatorDisplayText operatorDisplayText;

        /// <summary>
        /// 
        /// </summary>
        protected ArithmeticExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        protected ArithmeticExpression(params Expression[] children)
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
        public Expression Right
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected abstract ArithmeticOperator EnumOperator
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        protected abstract string Operator { get; }

        /// <summary>
        /// 
        /// </summary>
        protected ArithmeticExpressionOperatorDisplayText OperatorDisplayText
        {
            get => operatorDisplayText ??= new(EnumOperator, Operator);
        }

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

            object left = Left.Evaluate(expressionContext, resultType);
            object right = Right.Evaluate(expressionContext, resultType);
            return SimpleEvaluate(resultType, expressionContext, left, right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resultType"></param>
        /// <param name="expressionContext"></param>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        protected virtual object SimpleEvaluate(Type resultType, ExpressionContext expressionContext, object left, object right)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected override sealed void InnerSerialize(StringBuilder builder)
        {
            if (Left.Priority != OperatorPriority.None && Priority > Left.Priority)
            {
                builder.Append(Formatter.LEFT_BRACKET);
                Left.Serialize(builder);
                builder.Append(Formatter.RIGHT_BRACKET);
            }
            else
            {
                Left.Serialize(builder);
            }

            builder.Append(Operator);

            if (Right.Priority != OperatorPriority.None && Priority >= Right.Priority)
            {
                builder.Append(Formatter.LEFT_BRACKET);
                Right.Serialize(builder);
                builder.Append(Formatter.RIGHT_BRACKET);
            }
            else
            {
                Right.Serialize(builder);
            }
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            object leftValue = Left.EvaluateInternal(runningContext, expressionContext, resultType);
            if (leftValue == null)
            {
                return null;
            }

            object rightValue = Right.EvaluateInternal(runningContext, expressionContext, resultType);
            if (rightValue == null)
            {
                return null;
            }
            return Evaluate(runningContext, resultType, leftValue, rightValue);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runnningContext"></param>
        /// <param name="resultType"></param>
        /// <param name="leftValue"></param>
        /// <param name="rightValue"></param>
        /// <returns></returns>
        protected abstract object Evaluate(IRunningContext runnningContext, Type resultType, object leftValue, object rightValue);
    }
}