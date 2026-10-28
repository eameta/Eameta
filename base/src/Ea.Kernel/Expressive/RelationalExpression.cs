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
    public abstract class RelationalExpression : Expression
    {
        /// <summary>
        /// 
        /// </summary>
        protected RelationalExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        protected RelationalExpression(params Expression[] children)
            : base(children)
        {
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
        protected abstract string Operator { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public abstract RelationalOperator GetRelationalOperator();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_parent"></param>
        /// <param name="_children"></param>
        protected override void InitializeCheckParentAndChildren(Expression _parent, IList<Expression> _children)
        {
            base.InitializeCheckParentAndChildren(_parent, _children);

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

            if (Right.Priority != OperatorPriority.None && Priority > Right.Priority)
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
        protected abstract RelationalExpressionOperatorDisplayText OperatorDisplayText { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override Expression InnerReduce(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (Left.IsEvaluable(expressionContext.Resource) && Right.IsEvaluable(expressionContext.Resource))
            {
                return EvaluateInternal<bool>(runningContext, expressionContext) ? (Expression)TrueExpression.Instance : FalseExpression.Instance;
            }
            return this;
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
            object leftValue = Left.EvaluateInternal(runningContext, expressionContext, BaseTypeUtil.TypeObject);
            object rightValue = Right.EvaluateInternal(runningContext, expressionContext, BaseTypeUtil.TypeObject);
            if (leftValue == null)
            {

            }
            return Evaluate(runningContext, leftValue, rightValue);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="leftValue"></param>
        /// <param name="rightValue"></param>
        /// <returns></returns>
        protected abstract bool Evaluate(IRunningContext runningContext, object leftValue, object rightValue);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operator"></param>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static RelationalExpression Create(RelationalOperator @operator, Expression left, Expression right)
        {
            switch(@operator)
            {
                case RelationalOperator.Eq:
                    return new EqExpression(left, right);

                case RelationalOperator.Ge:
                    return new GeExpression(left, right);

                case RelationalOperator.Gt:
                    return new GtExpression(left, right);

                case RelationalOperator.Le:
                    return new LeExpression(left, right);

                case RelationalOperator.Lt:
                    return new LtExpression(left, right);

                case RelationalOperator.Ne:
                    return new NeExpression(left, right);

                default:
                    throw new NotSupportedException(@operator.ToString());
            }
        }
    }
}