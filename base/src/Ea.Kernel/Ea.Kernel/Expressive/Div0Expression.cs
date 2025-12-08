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
    [FunctionExpression(TOKEN, Category = FunctionCategory.Numeric, ArgCount = 2)]
    public sealed class Div0Expression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Div0";

        /// <summary>
        /// 
        /// </summary>
        public Div0Expression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        public Div0Expression(Expression left, Expression right) : base(left, right)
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
            return new Div0Expression();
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
            decimal left = Left.EvaluateInternal<decimal>(runningContext, expressionContext);
            decimal right = Right.EvaluateInternal<decimal>(runningContext, expressionContext);
            if (right == 0)
            {
                return 0m;
            }
            return left / right;
        }
    }
}
