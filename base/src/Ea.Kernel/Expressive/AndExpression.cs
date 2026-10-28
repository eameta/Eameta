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

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class AndExpression : LogicalExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string OPERATOR = "&&";

        /// <summary>
        /// 
        /// </summary>
        public AndExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        public AndExpression(Expression left, Expression right)
            : base(new Expression[] {left, right})
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string Operator
        {
            get { return OPERATOR; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override LogicalExpressionOperatorDisplayText OperatorDisplayText
        {
            get { return LogicalExpressionOperatorDisplayText.And; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal override OperatorPriority Priority
        {
            get { return OperatorPriority.Seventh; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resultType"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override object SimpleEvaluate(Type resultType, ExpressionContext expressionContext)
        {
            bool left = (bool) Left.Evaluate(expressionContext, typeof (bool));
            return left && (bool) Right.Evaluate(expressionContext, typeof (bool));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new AndExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override Expression InnerReduce(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Expression reducedLeft = Left.Reduce(runningContext, expressionContext);

            if (reducedLeft.IsEvaluable(expressionContext.Resource))
            {
                bool leftValue = reducedLeft.EvaluateInternal<bool>(runningContext, expressionContext);
                if (!leftValue)
                {
                    return FalseExpression.Instance;
                }

                Expression reducedRight = Right.Reduce(runningContext, expressionContext);
                if (reducedRight.IsEvaluable(expressionContext.Resource))
                {
                    bool rightValue = reducedRight.EvaluateInternal<bool>(runningContext, expressionContext);
                    return rightValue ? (Expression) TrueExpression.Instance : FalseExpression.Instance;
                }
                return reducedRight;
            }
            else
            {
                Expression reducedRight = Right.Reduce(runningContext, expressionContext);

                if (reducedRight.IsEvaluable(expressionContext.Resource))
                {
                    bool rightValue = reducedRight.EvaluateInternal<bool>(runningContext, expressionContext);
                    return rightValue ? reducedLeft : FalseExpression.Instance;
                }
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
            return Left.EvaluateInternal<bool>(runningContext, expressionContext)
                     && Right.EvaluateInternal<bool>(runningContext, expressionContext);
        }
    }
}