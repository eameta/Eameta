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
    [FunctionExpression(TOKEN, Category = FunctionCategory.Numeric, ArgCount = 1)]
    public sealed class FloorExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Floor";

        /// <summary>
        /// 
        /// </summary>
        public FloorExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argument"></param>
        public FloorExpression(Expression argument) : base(argument)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Argument
        {
            get { return Children[0]; }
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
            return new FloorExpression();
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
            object argument = Argument.EvaluateInternal<object>(runningContext, expressionContext);
            if (argument is decimal dec)
            {
                return Math.Floor(dec);
            }
            else
            {
                return Math.Floor((double)argument);
            }
        }
    }
}
