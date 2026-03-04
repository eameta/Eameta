using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 获取日期时间1到日期时间2的秒数（返回值为32位整数）
    /// </summary>
    [FunctionExpression(TOKEN, typeof(int), Category = FunctionCategory.DateTime, ArgCount = 2)]
    public sealed class SecondSpanExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "SecondSpan";

        /// <summary>
        /// 
        /// </summary>
        public SecondSpanExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="datetime1"></param>
        /// <param name="datetime2"></param>
        public SecondSpanExpression(Expression datetime1, Expression datetime2) : base(datetime1, datetime2)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression DateTime1
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression DateTime2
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
            return new SecondSpanExpression();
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
            DateTime dateTime1 = DateTime1.EvaluateInternal<DateTime>(runningContext, expressionContext);
            DateTime dateTime2 = DateTime2.EvaluateInternal<DateTime>(runningContext, expressionContext);
            double totalSeconds = Math.Floor((dateTime2 - dateTime1).TotalSeconds);

            if (totalSeconds >= int.MaxValue)
            {
                return int.MaxValue;
            }
            else if (totalSeconds <= int.MinValue)
            {
                return int.MinValue;
            }

            return Convert.ToInt32(totalSeconds);
        }
    }
}
