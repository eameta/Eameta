using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 获取Unix时间戳
    /// </summary>
    [FunctionExpression(TOKEN, typeof(long), Category = FunctionCategory.DateTime, ArgCount = 1)]
    public sealed class GetUnixTimestampExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "GetUnixTimestamp";

        /// <summary>
        /// 
        /// </summary>
        public GetUnixTimestampExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="datetime"></param>
        public GetUnixTimestampExpression(Expression datetime) : base(datetime)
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
            return new GetUnixTimestampExpression();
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
            return DateTimeUtil.GetUnixTimestamp(dateTime);
        }
    }
}
