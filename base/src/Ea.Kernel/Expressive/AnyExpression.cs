using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(object), Category = FunctionCategory.Usual, ArgCount = -1)]
    public sealed class AnyExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Any";

        /// <summary>
        /// 
        /// </summary>
        public AnyExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="args"></param>
        public AnyExpression(params Expression[] args) : base(args)
        {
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
            return new AnyExpression();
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
            foreach (Expression child in Children)
            {
                if (child is CaseExpression _case)
                {
                    // 条件分支，符合条件则采用
                    if (_case.Condition.Evaluate<bool>(runningContext, expressionContext))
                    {
                        return _case.Expression.Evaluate(runningContext, expressionContext, resultType);
                    }
                }
                else
                {
                    // 无条件分支，建议放在最后
                    return child.Evaluate(runningContext, expressionContext, resultType);
                }
            }
            return null;
        }
    }
}
