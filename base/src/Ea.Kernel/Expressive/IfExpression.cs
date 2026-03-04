using System;
using Ea.Expressive;

namespace Ea.Expressive
{
    /// <summary>
    /// 条件执行函数
    /// </summary>
    [FunctionExpression(TOKEN, Category = FunctionCategory.Usual, ArgCount = 3)]
    public sealed class IfExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "If";

        /// <summary>
        /// 
        /// </summary>
        public IfExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="trueExpression"></param>
        /// <param name="falseExpression"></param>
        public IfExpression(Expression condition, Expression trueExpression, Expression falseExpression ) : base( condition, trueExpression, falseExpression )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Condition
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression TrueExpression
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression FalseExpression
        {
            get { return Children[2]; }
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
        /// <returns></returns>
        protected override Expression Create()
        {
            return new IfExpression();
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
            if (Condition.EvaluateInternal<bool>(runningContext, expressionContext))
            {
                return TrueExpression.EvaluateInternal(runningContext, expressionContext, resultType);
            }
            else
            {
                return FalseExpression.EvaluateInternal(runningContext, expressionContext, resultType);
            }
        }
    }
}