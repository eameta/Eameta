using Ea.Expressive;
using Ea.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 与<see cref="AnyExpression"/>同用，可以表示<see cref="AnyExpression"/>的成员项，表示一个条件分支。也可以单独使用，表示有先决条件的表达式
    /// </summary>
    [FunctionExpression(TOKEN, typeof(object), Category = FunctionCategory.Usual, ArgCount = 2)]
    public sealed class CaseExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Case";

        /// <summary>
        /// 
        /// </summary>
        public CaseExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="expression"></param>
        public CaseExpression(Expression condition, Expression expression) : base(condition, expression)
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
        public Expression Expression
        {
            get { return Children[1]; }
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
            return new CaseExpression();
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
            if (Condition.Evaluate<bool>(runningContext, expressionContext))
            {
                return Expression.Evaluate(runningContext, expressionContext, resultType);
            }
            return null;
        }
    }
}
