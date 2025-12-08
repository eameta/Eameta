using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(DateTime), Category = FunctionCategory.DateTime, ArgCount = 1)]
    public sealed class NextSecondExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "NextSecond";

        /// <summary>
        /// 
        /// </summary>
        public NextSecondExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime"></param>
        public NextSecondExpression(Expression dateTime): base(dateTime)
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
        public Expression DateTime
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new NextSecondExpression();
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
            DateTime dateTime = DateTime.EvaluateInternal<DateTime>(runningContext, expressionContext);
            return dateTime.AddSeconds(1);
        }
    }
}
