using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 获取指定日期时间的当月末时间（类型为DateTime类型）
    /// </summary>
    [FunctionExpression(TOKEN, typeof(DateTime), Category = FunctionCategory.DateTime, ArgCount = 1)]
    public sealed class GetMonthEndExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "GetMonthEnd";

        /// <summary>
        /// 
        /// </summary>
        public GetMonthEndExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="datetime"></param>
        public GetMonthEndExpression(Expression datetime) : base(datetime)
        {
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
            return new GetMonthEndExpression();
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
            return DateTimeRange.CreateMonth(dateTime).End;
        }
    }
}
