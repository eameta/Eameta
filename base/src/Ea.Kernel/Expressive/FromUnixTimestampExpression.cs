using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 从Unix时间戳转为日期时间
    /// </summary>
    [FunctionExpression(TOKEN, typeof(DateTime), Category = FunctionCategory.DateTime, ArgCount = 1)]
    public sealed class FromUnixTimestampExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "FromUnixTimestamp";

        /// <summary>
        /// 
        /// </summary>
        public FromUnixTimestampExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="timestamp"></param>
        public FromUnixTimestampExpression(Expression timestamp) : base(timestamp)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Timestamp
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
            return new FromUnixTimestampExpression();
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
            long timestamp = Timestamp.EvaluateInternal<long>(runningContext, expressionContext);
            return DateTimeUtil.FromUnixTimestamp(timestamp);
        }
    }
}
